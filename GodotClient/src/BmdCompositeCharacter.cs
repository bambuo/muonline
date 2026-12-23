// GodotClient/src/BmdCompositeCharacter.cs
// Composite character renderer: multiple part BMDs (body/armor/helm/pants/
// gloves/boots/weapons) driven by ONE shared skeleton file (Player/player.bmd,
// 60 bones / 380 actions), aligned by BONE NAME.
//
// Mirrors the MonoGame client's assembly semantics:
//  - Client.Main/Objects/Player/PlayerObject.cs: the player Model is the shared
//    skeleton ("Player/Player.bmd"); body parts are child ModelObjects with
//    LinkParentAnimation = true, i.e. they reuse the parent's bone transforms.
//    Part BMDs repeat the same Bip01 hierarchy (matched here by name, falling
//    back to the part's own bind pose for part-only bones such as dummies).
//  - Weapons are child ModelObjects with LinkParentAnimation = false and
//    ParentBoneLink = hand bone (PlayerObject.LeftHandBoneIndex = 33,
//    RightHandBoneIndex = 42): world = local(identity) * handBone * parent.
//    Here each weapon vertex is transformed by (weapon bind cascade) *
//    (animated hand bone matrix), then baked into the same CPU-deformed mesh.
//
// Rendering keeps the BmdModel spike strategy: per-frame CPU bone cascade +
// vertex transform into a rebuilt ArrayMesh with one surface per texture.

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Client.Data.BMD;
using Godot;
using SNu = System.Numerics;

namespace MuGodotClient
{
    public partial class BmdCompositeCharacter : MeshInstance3D
    {
        public enum PartSlot { Body, Helm, Pants, Gloves, Boots, Weapon1, Weapon2 }

        // Hand-bone anchors (identical to PlayerObject.cs:59-60 in Client.Main).
        public const int LeftHandBoneIndex = 33;   // 'knife_gdf' under Bip01 R Hand
        public const int RightHandBoneIndex = 42;  // 'hand_bofdgne01' under Bip01 L Hand

        [Export] public string DataRoot { get; set; } = "";
        [Export] public string SkeletonBmdPath { get; set; } = "";
        [Export] public int ActionIndex { get; set; } = 0;

        private BMD _skeleton;
        private readonly Dictionary<string, int> _skeletonBoneIndex = new();
        private SNu.Matrix4x4[] _skeletonWorld = Array.Empty<SNu.Matrix4x4>();
        private readonly List<Part> _parts = new();
        private float _animTime;
        private bool _flipV = true;
        private bool _surfacesDirty = true;
        private bool _aabbLogged;

        public int PartCount => _parts.Count;

        // ─────────────────── MOVEMENT INTERPOLATION (scope entities) ───────────────────
        // The shared scope state carries the logical (target) tile; the actor
        // glides there at walk speed with the MU facing quantization and the
        // walk/idle action switch, mirroring UpdateMovement for the hero.

        private Vector3 _moveTarget;
        private bool _movingBetweenTiles;
        private int _idleActionIndex = -1;
        private Func<int, int, float> _heightSampler;

        public bool IsMoving => _movingBetweenTiles;

        /// <summary>Sets the terrain height lookup (tile x, y) → world Y.</summary>
        public void SetHeightSampler(Func<int, int, float> sampler) => _heightSampler = sampler;

        /// <summary>
        /// Starts an interpolated move to the given world position, switching
        /// to the walk action; arrival restores the idle action.
        /// </summary>
        public void BeginMoveTo(Vector3 worldTarget, int walkActionIndex, int idleActionIndex)
        {
            if (!_movingBetweenTiles)
                _idleActionIndex = idleActionIndex;
            _moveTarget = worldTarget;
            _movingBetweenTiles = true;
            if (walkActionIndex >= 0 && ActionIndex != walkActionIndex)
                ActionIndex = walkActionIndex;
        }

        // ────────────────────────────── LOADING ──────────────────────────────

        public async Task LoadSkeletonAsync(string skeletonPath)
        {
            SkeletonBmdPath = skeletonPath;
            _skeleton = await new BMDReader().Load(skeletonPath);
            _skeletonWorld = new SNu.Matrix4x4[_skeleton.Bones.Length];
            _skeletonBoneIndex.Clear();
            for (int i = 0; i < _skeleton.Bones.Length; i++)
                _skeletonBoneIndex.TryAdd(_skeleton.Bones[i].Name, i);
            if (_skeleton.Actions.Length > 0)
                ActionIndex = Math.Clamp(ActionIndex, 0, _skeleton.Actions.Length - 1);
            GD.Print($"composite skeleton '{Path.GetFileName(skeletonPath)}': bones={_skeleton.Bones.Length} actions={_skeleton.Actions.Length}");
        }

        // Body parts (LinkParentAnimation semantics) and weapons (ParentBoneLink
        // semantics) both come in through here; the slot decides the anchor.
        public async Task AddPartAsync(PartSlot slot, string bmdPath)
        {
            if (_skeleton == null)
                throw new InvalidOperationException("call LoadSkeletonAsync first");

            var part = new Part
            {
                Slot = slot,
                BmdPath = bmdPath,
                ParentBoneLink = slot switch
                {
                    PartSlot.Weapon1 => LeftHandBoneIndex,
                    PartSlot.Weapon2 => RightHandBoneIndex,
                    _ => -1,
                },
            };
            part.Bmd = await new BMDReader().Load(bmdPath);

            // Bone-name alignment: map every part bone onto the shared skeleton.
            part.BoneToSkeleton = new int[part.Bmd.Bones.Length];
            int matched = 0;
            for (int i = 0; i < part.Bmd.Bones.Length; i++)
            {
                part.BoneToSkeleton[i] = _skeletonBoneIndex.TryGetValue(part.Bmd.Bones[i].Name, out int s) ? s : -1;
                if (part.BoneToSkeleton[i] >= 0) matched++;
            }

            ComputeBindLocal(part);

            // Preload all textures asynchronously (sync-waiting async IO on the
            // Godot main thread deadlocks, see BmdModel notes).
            string bmdDir = Path.GetDirectoryName(bmdPath) ?? "";
            foreach (var mesh in part.Bmd.Meshes)
            {
                if (string.IsNullOrEmpty(mesh.TexturePath) || part.Textures.ContainsKey(mesh.TexturePath))
                    continue;
                var tex = await BmdTextureLoader.LoadAsync(mesh.TexturePath, bmdDir, DataRoot);
                part.Textures[mesh.TexturePath] = tex;
            }

            _parts.Add(part);
            _surfacesDirty = true;

            int totalTris = 0;
            foreach (var m in part.Bmd.Meshes) totalTris += m.Triangles.Length;
            GD.Print($"part {slot}: '{Path.GetFileName(bmdPath)}' bones={part.Bmd.Bones.Length} " +
                     $"name-matched={matched} meshes={part.Bmd.Meshes.Length} tris={totalTris} " +
                     $"anchor={(part.ParentBoneLink >= 0 ? $"bone[{part.ParentBoneLink}]" : "skeleton")}");
        }

        // Part's own bind-pose local transforms (frame 0 of its single action).
        // Parts carry one keyframe; the shared skeleton animates the hierarchy.
        private static void ComputeBindLocal(Part part)
        {
            var bones = part.Bmd.Bones;
            part.BindLocal = new SNu.Matrix4x4[bones.Length];
            for (int i = 0; i < bones.Length; i++)
            {
                var bone = bones[i];
                var local = SNu.Matrix4x4.Identity;
                if (bone != BMDTextureBone.Dummy && bone.Matrixes != null && bone.Matrixes.Length > 0)
                {
                    var bm = bone.Matrixes[0];
                    if ((bm.Position?.Length ?? 0) > 0 && (bm.Quaternion?.Length ?? 0) > 0)
                    {
                        local = SNu.Matrix4x4.CreateFromQuaternion(bm.Quaternion[0]);
                        local.Translation = bm.Position[0];
                    }
                }
                part.BindLocal[i] = local;
            }
        }

        // ────────────────────────────── ANIMATION ──────────────────────────────

        public bool HasActionInfo => _skeleton?.Actions.Length > 0;

        public (string name, int frames) GetActionInfo()
        {
            if (_skeleton == null || _skeleton.Actions.Length == 0)
                return ("n/a", 0);
            var action = _skeleton.Actions[Math.Clamp(ActionIndex, 0, _skeleton.Actions.Length - 1)];
            return ($"#{ActionIndex}", action.NumAnimationKeys);
        }

        public void NextAction()
        {
            if (_skeleton == null || _skeleton.Actions.Length == 0) return;
            ActionIndex = (ActionIndex + 1) % _skeleton.Actions.Length;
            _animTime = 0f;
            GD.Print($"action -> {ActionIndex} ({_skeleton.Actions[ActionIndex].NumAnimationKeys} frames)");
        }

        public void PrevAction()
        {
            if (_skeleton == null || _skeleton.Actions.Length == 0) return;
            ActionIndex = (ActionIndex - 1 + _skeleton.Actions.Length) % _skeleton.Actions.Length;
            _animTime = 0f;
            GD.Print($"action -> {ActionIndex} ({_skeleton.Actions[ActionIndex].NumAnimationKeys} frames)");
        }

        public void ToggleFlipV()
        {
            _flipV = !_flipV;
            _surfacesDirty = true;
        }

        public override void _Process(double delta)
        {
            // Glide toward the pending target (same walk speed & facing rules
            // as the hero; terrain-follow via the injected height sampler).
            if (_movingBetweenTiles)
            {
                const float speed = 300f; // WalkSpeed, units/s (1 tile = 100)
                var pos = Position;
                var to = _moveTarget - pos;
                to.Y = 0;
                float step = speed * (float)delta;
                if (to.Length() <= step)
                {
                    Position = _moveTarget;
                    _movingBetweenTiles = false;
                    if (_idleActionIndex >= 0)
                        ActionIndex = _idleActionIndex;
                }
                else
                {
                    var dir = to.Normalized();
                    pos += dir * step;
                    if (_heightSampler != null)
                        pos.Y = _heightSampler((int)(pos.X / 100f), (int)(pos.Z / 100f)) - 87f;
                    Position = pos;
                    float heading = Mathf.Atan2(dir.X, dir.Z);
                    float snapped = Mathf.Snapped(heading, Mathf.Pi / 8f);
                    Rotation = new Vector3(0, snapped + Mathf.Pi, 0);
                }
                _surfacesDirty = true;
            }

            if (_skeleton == null || _skeleton.Actions.Length == 0 || _parts.Count == 0)
                return;

            var action = _skeleton.Actions[Math.Clamp(ActionIndex, 0, _skeleton.Actions.Length - 1)];
            if (action.NumAnimationKeys <= 1 && !_surfacesDirty)
                return;

            // Original client advances frames by play speed; MU actions are ~24fps.
            _animTime += (float)delta * 24f * action.PlaySpeed;
            float frameF = _animTime % action.NumAnimationKeys;
            int frame0 = (int)frameF;
            int frame1 = (frame0 + 1) % action.NumAnimationKeys;
            float t = frameF - frame0;

            BuildSurfaces(frame0, frame1, t);
            _surfacesDirty = false;
        }

        // ────────────────────────────── SKINNING ──────────────────────────────

        // Shared-skeleton bone cascade (same math as BmdModel/ModelObject.Animation:
        // per-bone local transform from keyframes, cascaded with row-vector order).
        private void UpdateSkeletonWorld(int frame0, int frame1, float t)
        {
            var bones = _skeleton.Bones;
            for (int i = 0; i < bones.Length; i++)
            {
                var bone = bones[i];
                if (bone == BMDTextureBone.Dummy || bone.Matrixes == null || ActionIndex >= bone.Matrixes.Length)
                {
                    _skeletonWorld[i] = SNu.Matrix4x4.Identity;
                    continue;
                }

                var bm = bone.Matrixes[ActionIndex];
                int numPos = bm.Position?.Length ?? 0;
                int numQuat = bm.Quaternion?.Length ?? 0;
                if (numPos == 0 || numQuat == 0)
                {
                    _skeletonWorld[i] = SNu.Matrix4x4.Identity;
                    continue;
                }

                int maxFrame = Math.Min(numPos, numQuat) - 1;
                int f0 = Math.Min(frame0, maxFrame);
                int f1 = Math.Min(frame1, maxFrame);
                float boneT = f0 == f1 ? 0f : t;

                SNu.Matrix4x4 local;
                if (boneT == 0f)
                {
                    local = SNu.Matrix4x4.CreateFromQuaternion(bm.Quaternion[f0]);
                    local.Translation = bm.Position[f0];
                }
                else
                {
                    var q = Nlerp(bm.Quaternion[f0], bm.Quaternion[f1], boneT);
                    var p0 = bm.Position[f0];
                    var p1 = bm.Position[f1];
                    local = SNu.Matrix4x4.CreateFromQuaternion(q);
                    local.M41 = p0.X + (p1.X - p0.X) * boneT;
                    local.M42 = p0.Y + (p1.Y - p0.Y) * boneT;
                    local.M43 = p0.Z + (p1.Z - p0.Z) * boneT;
                }

                _skeletonWorld[i] = bone.Parent >= 0 && bone.Parent < bones.Length
                    ? local * _skeletonWorld[bone.Parent]
                    : local;
            }
        }

        // Per-part world matrices. Body parts: bones that exist in the shared
        // skeleton (by name) take the animated skeleton matrix directly; part-only
        // bones cascade their bind local under the (possibly overridden) parent.
        // Weapons: the whole bind cascade roots at the animated hand-bone anchor,
        // matching ModelObject.RecalculateWorldPosition's
        // local * ParentBodyOrigin * parent chain.
        private static void UpdatePartWorld(Part part, SNu.Matrix4x4[] skeletonWorld, SNu.Matrix4x4[] partWorld)
        {
            var anchor = part.ParentBoneLink >= 0 && part.ParentBoneLink < skeletonWorld.Length
                ? skeletonWorld[part.ParentBoneLink]
                : SNu.Matrix4x4.Identity;

            var bones = part.Bmd.Bones;
            for (int i = 0; i < bones.Length; i++)
            {
                if (!part.IsWeapon && part.BoneToSkeleton[i] >= 0 && part.BoneToSkeleton[i] < skeletonWorld.Length)
                {
                    partWorld[i] = skeletonWorld[part.BoneToSkeleton[i]];
                    continue;
                }

                var parent = bones[i].Parent;
                partWorld[i] = parent >= 0 && parent < i && parent < partWorld.Length
                    ? part.BindLocal[i] * partWorld[parent]
                    : part.BindLocal[i] * anchor;
            }
        }

        private static SNu.Quaternion Nlerp(SNu.Quaternion q0, SNu.Quaternion q1, float t)
        {
            float dot = q0.X * q1.X + q0.Y * q1.Y + q0.Z * q1.Z + q0.W * q1.W;
            SNu.Quaternion result;
            if (dot < 0f)
            {
                result = new SNu.Quaternion(q0.X - (q1.X + q0.X) * t, q0.Y - (q1.Y + q0.Y) * t,
                                            q0.Z - (q1.Z + q0.Z) * t, q0.W - (q1.W + q0.W) * t);
            }
            else
            {
                result = new SNu.Quaternion(q0.X + (q1.X - q0.X) * t, q0.Y + (q1.Y - q0.Y) * t,
                                            q0.Z + (q1.Z - q0.Z) * t, q0.W + (q1.W - q0.W) * t);
            }
            return SNu.Quaternion.Normalize(result);
        }

        // ────────────────────────────── MESH BUILD ──────────────────────────────

        public void BuildSurfaces(int frame0, int frame1 = -1, float t = 0f)
        {
            if (frame1 < 0) { frame1 = frame0; t = 0f; }
            UpdateSkeletonWorld(frame0, frame1, t);

            var arrMesh = new ArrayMesh();
            foreach (var part in _parts)
            {
                if (part.WorldScratch == null || part.WorldScratch.Length != part.Bmd.Bones.Length)
                    part.WorldScratch = new SNu.Matrix4x4[part.Bmd.Bones.Length];
                UpdatePartWorld(part, _skeletonWorld, part.WorldScratch);

                string bmdDir = Path.GetDirectoryName(part.BmdPath) ?? "";
                foreach (var mesh in part.Bmd.Meshes)
                {
                    int count = 0;
                    foreach (var tri in mesh.Triangles)
                        count += tri.Polygon;
                    if (count == 0) continue;

                    var positions = new Vector3[count];
                    var normals = new Vector3[count];
                    var uvs = new Vector2[count];
                    var indices = new int[count];

                    int v = 0;
                    foreach (var tri in mesh.Triangles)
                    {
                        for (int j = 0; j < tri.Polygon; j++)
                        {
                            int vi = tri.VertexIndex[j];
                            var vert = mesh.Vertices[vi];
                            var pos = vert.Node >= 0 && vert.Node < part.WorldScratch.Length
                                ? FastTransform(part.WorldScratch[vert.Node], vert.Position)
                                : vert.Position;
                            // MU world is Z-up; Godot is Y-up. Remap (x, y, z) -> (x, z, y).
                            positions[v] = new Vector3(pos.X, pos.Z, pos.Y);

                            int ni = tri.NormalIndex[j];
                            var nrm = mesh.Normals[ni].Normal;
                            normals[v] = new Vector3(nrm.X, nrm.Z, nrm.Y).Normalized();

                            var tc = mesh.TexCoords[tri.TexCoordIndex[j]];
                            uvs[v] = _flipV ? new Vector2(tc.U, 1f - tc.V) : new Vector2(tc.U, tc.V);
                            indices[v] = v;
                            v++;
                        }
                    }

                    var surface = new Godot.Collections.Array();
                    surface.Resize((int)Mesh.ArrayType.Max);
                    surface[(int)Mesh.ArrayType.Vertex] = positions;
                    surface[(int)Mesh.ArrayType.Normal] = normals;
                    surface[(int)Mesh.ArrayType.TexUV] = uvs;
                    surface[(int)Mesh.ArrayType.Index] = indices;
                    arrMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surface);

                    if (!part.Materials.TryGetValue(mesh.TexturePath, out var mat))
                    {
                        mat = new StandardMaterial3D
                        {
                            AlbedoTexture = part.Textures.TryGetValue(mesh.TexturePath, out var tex)
                                ? tex
                                : BmdTextureLoader.FallbackTexture,
                            CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                            ShadingMode = BaseMaterial3D.ShadingModeEnum.PerPixel,
                        };
                        part.Materials[mesh.TexturePath] = mat;
                    }
                    arrMesh.SurfaceSetMaterial(arrMesh.GetSurfaceCount() - 1, mat);
                }
            }
            Mesh = arrMesh;

            if (!_aabbLogged)
            {
                _aabbLogged = true;
                // Diagnostic: hand-computed MU-space bbox of every transformed vertex,
                // so skinned bounds can be checked against the raw data offline.
                var min = new SNu.Vector3(float.MaxValue);
                var max = new SNu.Vector3(float.MinValue);
                foreach (var part in _parts)
                    foreach (var mesh in part.Bmd.Meshes)
                        foreach (var v in mesh.Vertices)
                        {
                            var p = v.Node >= 0 && v.Node < part.WorldScratch.Length
                                ? FastTransform(part.WorldScratch[v.Node], v.Position)
                                : v.Position;
                            min = SNu.Vector3.Min(min, p);
                            max = SNu.Vector3.Max(max, p);
                        }
                GD.Print($"composite skinned aabb: {GetAabb()} (surfaces={arrMesh.GetSurfaceCount()}) " +
                         $"f0={frame0} f1={frame1} t={t:F3} action={ActionIndex} " +
                         $"MU bbox min={min} max={max}");
            }
        }

        private static SNu.Vector3 FastTransform(in SNu.Matrix4x4 m, in SNu.Vector3 p)
        {
            return new SNu.Vector3(
                p.X * m.M11 + p.Y * m.M21 + p.Z * m.M31 + m.M41,
                p.X * m.M12 + p.Y * m.M22 + p.Z * m.M32 + m.M42,
                p.X * m.M13 + p.Y * m.M23 + p.Z * m.M33 + m.M43);
        }

        // ────────────────────────────── PART STATE ──────────────────────────────

        private sealed class Part
        {
            public PartSlot Slot;
            public string BmdPath;
            public BMD Bmd;
            public int ParentBoneLink = -1;      // weapons: skeleton hand-bone index
            public int[] BoneToSkeleton;          // per part bone: skeleton index or -1
            public SNu.Matrix4x4[] BindLocal;     // part's own bind-pose locals
            public SNu.Matrix4x4[] WorldScratch;  // per-frame world matrices
            public readonly Dictionary<string, Texture2D> Textures = new();
            public readonly Dictionary<string, StandardMaterial3D> Materials = new();
            public bool IsWeapon => Slot is PartSlot.Weapon1 or PartSlot.Weapon2;
        }
    }
}
