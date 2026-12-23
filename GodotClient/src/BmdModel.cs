// GodotClient/src/BmdModel.cs
// Spike: renders a BMD model (parsed by Client.Data) inside Godot.
//
// Strategy: replicate the MonoGame client's CPU-side rigid-bone deformation.
// Each frame we recompute the bone matrix cascade and transform vertices on the
// CPU, then rebuild the ArrayMesh. This mirrors the original client's semantics
// (per-frame bone matrices, NLERP between keyframes, fan-unrolled quads) and
// sidesteps any matrix-convention mismatch with Godot's scene graph.

using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Client.Data.BMD;
using Client.Data.Texture;
using Godot;
// Bare Vector2/Vector3/Quaternion below refer to Godot types; numeric math uses SNu.*.
using SNu = System.Numerics;

namespace MuGodotClient
{
    public partial class BmdModel : MeshInstance3D
    {
        [Export] public string BmdPath { get; set; } = "";
        [Export] public string SkeletonBmdPath { get; set; } = "";
        [Export] public string DataRoot { get; set; } = "";
        [Export] public int ActionIndex { get; set; } = 0;

        private BMD _bmd;
        // MU renders characters as part meshes (armor/weapon) driven by a shared
        // skeleton file (player.bmd) that carries the full animation set.
        private BMD _skeleton;
        private SNu.Matrix4x4[] _boneWorld;
        private float _animTime;
        private int _meshVertexCount;
        private bool _flipV = true;

        public override async void _Ready()
        {
            if (!string.IsNullOrEmpty(BmdPath))
                await LoadAsync(BmdPath);
        }

        public async Task LoadAsync(string bmdPath)
        {
            var reader = new BMDReader();
            _bmd = await reader.Load(bmdPath);
            _boneWorld = new SNu.Matrix4x4[_bmd.Bones.Length];

            if (!string.IsNullOrEmpty(SkeletonBmdPath))
            {
                _skeleton = await reader.Load(SkeletonBmdPath);
                GD.Print($"skeleton: {_skeleton.Name}, bones={_skeleton.Bones.Length}, actions={_skeleton.Actions.Length}");
            }

            // Part models (armor, weapons) carry a single bind-pose action:
            // the shared skeleton provides the animation set instead.
            var animationSource = _skeleton ?? _bmd;
            if (animationSource.Actions.Length > 0)
                ActionIndex = Math.Clamp(ActionIndex, 0, animationSource.Actions.Length - 1);

            // Preload all textures asynchronously: sync-waiting async IO on the
            // Godot main thread deadlocks (continuation needs the blocked thread).
            foreach (var mesh in _bmd.Meshes)
            {
                if (string.IsNullOrEmpty(mesh.TexturePath) || _textureCache.ContainsKey(mesh.TexturePath))
                    continue;
                var tex = await LoadTextureUncachedAsync(mesh);
                _textureCache[mesh.TexturePath] = tex;
                GD.Print($"  texture '{mesh.TexturePath}' -> {(tex == _fallbackTexture ? "FALLBACK" : "ok")} size={tex?.GetWidth()}x{tex?.GetHeight()}");
            }

            BuildMeshSurfaces(0);
            var aabb = GetAabb();
            GD.Print($"BMD loaded: {_bmd.Name}, meshes={_bmd.Meshes.Length}, bones={_bmd.Bones.Length}, actions={_bmd.Actions.Length}, aabb={aabb}");
            foreach (var m in _bmd.Meshes)
            {
                var hist = new System.Collections.Generic.Dictionary<int, int>();
                foreach (var t in m.Triangles)
                {
                    hist.TryGetValue(t.Polygon, out int c);
                    hist[t.Polygon] = c + 1;
                }
                GD.Print($"  mesh tex={m.TexturePath} tris={m.Triangles.Length} hist=[{string.Join(",", hist.Select(kv => $"{kv.Key}x{kv.Value}"))}] verts={m.Vertices.Length}");
                var t0 = m.Triangles[0];
                GD.Print($"  tri0 poly={t0.Polygon} vi=[{string.Join(",", t0.VertexIndex)}] ti=[{string.Join(",", t0.TexCoordIndex)}]");
                for (int i = 0; i < 6 && i < m.Vertices.Length; i++)
                {
                    var bv = m.Vertices[i];
                    var world = bv.Node >= 0 && bv.Node < _boneWorld.Length ? FastTransform(_boneWorld[bv.Node], bv.Position) : bv.Position;
                    GD.Print($"  v[{i}] node={bv.Node} local={bv.Position} world={world}");
                }
                for (int i = 0; i < 5 && i < _bmd.Bones.Length; i++)
                {
                    var b = _bmd.Bones[i];
                    var hasData = b.Matrixes != null && b.Matrixes.Length > 0;
                    GD.Print($"  bone[{i}] '{b.Name}' parent={b.Parent} actions={b.Matrixes?.Length ?? 0} pos0={(hasData ? b.Matrixes[0].Position?[0].ToString() : "-")} quat0={(hasData ? b.Matrixes[0].Quaternion?[0].ToString() : "-")}");
                }
            }
        }

        public bool HasActionInfo => _bmd?.Actions.Length > 0;

        public (string name, int frames) GetActionInfo()
        {
            var action = _bmd.Actions[Math.Clamp(ActionIndex, 0, _bmd.Actions.Length - 1)];
            return ($"#{ActionIndex}", action.NumAnimationKeys);
        }

        public void NextAction()
        {
            if (_bmd == null || _bmd.Actions.Length == 0) return;
            ActionIndex = (ActionIndex + 1) % _bmd.Actions.Length;
            _animTime = 0f;
            GD.Print($"action -> {ActionIndex} ({_bmd.Actions[ActionIndex].NumAnimationKeys} frames)");
        }

        public void PrevAction()
        {
            if (_bmd == null || _bmd.Actions.Length == 0) return;
            ActionIndex = (ActionIndex - 1 + _bmd.Actions.Length) % _bmd.Actions.Length;
            _animTime = 0f;
            GD.Print($"action -> {ActionIndex} ({_bmd.Actions[ActionIndex].NumAnimationKeys} frames)");
        }

        public void ToggleFlipV()
        {
            _flipV = !_flipV;
            GD.Print($"flipV -> {_flipV}");
        }

        public override void _Process(double delta)
        {
            if (_bmd == null)
                return;

            var source = _skeleton ?? _bmd;
            if (source.Actions.Length == 0)
                return;

            var action = source.Actions[Math.Clamp(ActionIndex, 0, source.Actions.Length - 1)];
            if (action.NumAnimationKeys <= 1)
                return;

            // Original client advances frames by play speed; MU actions are ~24fps.
            _animTime += (float)delta * 24f * action.PlaySpeed;
            float frameF = _animTime % action.NumAnimationKeys;
            int frame0 = (int)frameF;
            int frame1 = (frame0 + 1) % action.NumAnimationKeys;
            float t = frameF - frame0;

            BuildMeshSurfaces(frame0, frame1, t);
        }

        // Mirrors ModelObject.Animation: per-bone local transform from keyframes,
        // cascaded through parents with row-vector multiplication order.
        // With a shared skeleton, keyframes come from the skeleton file while the
        // bone hierarchy/vertex binding stays with the part mesh (matched by name).
        private System.Collections.Generic.Dictionary<string, int> _skeletonBoneIndex;

        private BMDTextureBone SkeletonBoneFor(BMDTextureBone partBone, int partIndex)
        {
            if (_skeleton == null)
                return partBone;
            _skeletonBoneIndex ??= BuildBoneIndex(_skeleton);
            if (_skeletonBoneIndex.TryGetValue(partBone.Name, out int idx))
                return _skeleton.Bones[idx];
            return partBone; // fall back to the part's own (static) keyframes
        }

        private static System.Collections.Generic.Dictionary<string, int> BuildBoneIndex(BMD bmd)
        {
            var map = new System.Collections.Generic.Dictionary<string, int>();
            for (int i = 0; i < bmd.Bones.Length; i++)
                map.TryAdd(bmd.Bones[i].Name, i);
            return map;
        }

        private void UpdateBoneWorld(int frame0, int frame1, float t)
        {
            var bones = _bmd.Bones;
            for (int i = 0; i < bones.Length; i++)
            {
                var bone = bones[i];
                var animBone = SkeletonBoneFor(bone, i);
                if (bone == BMDTextureBone.Dummy || animBone.Matrixes == null || ActionIndex >= animBone.Matrixes.Length)
                {
                    _boneWorld[i] = SNu.Matrix4x4.Identity;
                    continue;
                }

                var bm = animBone.Matrixes[ActionIndex];
                int numPos = bm.Position?.Length ?? 0;
                int numQuat = bm.Quaternion?.Length ?? 0;
                if (numPos == 0 || numQuat == 0)
                {
                    _boneWorld[i] = SNu.Matrix4x4.Identity;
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

                if (bone.Parent >= 0 && bone.Parent < bones.Length)
                    _boneWorld[i] = local * _boneWorld[bone.Parent];
                else
                    _boneWorld[i] = local;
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
            result = SNu.Quaternion.Normalize(result);
            return result;
        }

        // Per-texture surfaces: one surface per unique texture so each gets a material.
        public void BuildMeshSurfaces(int frame0, int frame1 = -1, float t = 0f)
        {
            if (frame1 < 0) { frame1 = frame0; t = 0f; }
            UpdateBoneWorld(frame0, frame1, t);

            var arrMesh = new ArrayMesh();
            foreach (var mesh in _bmd.Meshes)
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
                        var pos = vert.Node >= 0 && vert.Node < _boneWorld.Length
                            ? FastTransform(_boneWorld[vert.Node], vert.Position)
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

                if (!_materialCache.TryGetValue(mesh.TexturePath, out var mat))
                {
                    mat = new StandardMaterial3D
                    {
                        AlbedoTexture = LoadTextureFor(mesh),
                        CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                        ShadingMode = BaseMaterial3D.ShadingModeEnum.PerPixel,
                    };
                    _materialCache[mesh.TexturePath] = mat;
                }
                arrMesh.SurfaceSetMaterial(arrMesh.GetSurfaceCount() - 1, mat);
            }
            Mesh = arrMesh;
        }

        private static SNu.Vector3 FastTransform(in SNu.Matrix4x4 m, in SNu.Vector3 p)
        {
            return new SNu.Vector3(
                p.X * m.M11 + p.Y * m.M21 + p.Z * m.M31 + m.M41,
                p.X * m.M12 + p.Y * m.M22 + p.Z * m.M32 + m.M42,
                p.X * m.M13 + p.Y * m.M23 + p.Z * m.M33 + m.M43);
        }

        private Texture2D _fallbackTexture;

        private readonly System.Collections.Generic.Dictionary<string, Texture2D> _textureCache = new();
        private readonly System.Collections.Generic.Dictionary<string, StandardMaterial3D> _materialCache = new();

        private Texture2D LoadTextureFor(BMDTextureMesh mesh)
        {
            if (string.IsNullOrEmpty(mesh.TexturePath))
                return GetFallbackTexture();

            // Preloaded by LoadAsync; per-frame access is cache-only.
            return _textureCache.TryGetValue(mesh.TexturePath, out var cached)
                ? cached
                : GetFallbackTexture();
        }

        private async System.Threading.Tasks.Task<Texture2D> LoadTextureUncachedAsync(BMDTextureMesh mesh)
        {
            string baseDir = Path.GetDirectoryName(BmdPath) ?? "";
            string raw = mesh.TexturePath.Replace('\\', '/');

            // BMDs often reference "xxx.jpg" while the packed file is "xxx.ozt"/"xxx.ozj".
            string stem = Path.GetFileNameWithoutExtension(raw);
            string dir = Path.GetDirectoryName(raw);
            string[] extensions = [".ozt", ".ozj", ".ozd", ".tga", ".jpg", ".bmp", ".png"];

            foreach (string ext in extensions)
            {
                string name = stem + ext;
                string tryPath = string.IsNullOrEmpty(dir)
                    ? Path.Combine(baseDir, name)
                    : Path.Combine(DataRoot, dir, name);
                var tex = await TryLoadTextureFileAsync(tryPath);
                if (tex != null)
                    return tex;
            }

            // Also try sibling of the model itself.
            string sibling = Path.Combine(baseDir, stem);
            foreach (string ext in extensions)
            {
                var tex = await TryLoadTextureFileAsync(sibling + ext);
                if (tex != null)
                    return tex;
            }

            return GetFallbackTexture();
        }

        private async System.Threading.Tasks.Task<Texture2D> TryLoadTextureFileAsync(string path)
        {
            if (!File.Exists(path))
                return null;
            try
            {
                TextureData data;
                string ext = Path.GetExtension(path).ToLowerInvariant();
                if (ext == ".ozt") data = await new OZTReader().Load(path);
                else if (ext == ".ozj") data = await new OZJReader().Load(path);
                else if (ext == ".ozd") data = await new OZDReader().Load(path);
                else
                {
                    // Raw image fallback through Godot's own loader.
                    var image = Image.LoadFromFile(path);
                    if (image == null) return null;
                    return ImageTexture.CreateFromImage(image);
                }

                if (data.IsCompressed)
                {
                    GD.Print($"    tex {Path.GetFileName(path)}: compressed {data.Format} {data.Width}x{data.Height} bytes[0..8]={BitConverter.ToString(data.Data, 0, Math.Min(8, data.Data.Length))}");
                    return DecodeCompressed(data);
                }

                GD.Print($"    tex {Path.GetFileName(path)}: raw {data.Width}x{data.Height} comp={data.Components} bytes[0..8]={BitConverter.ToString(data.Data, 0, Math.Min(8, data.Data.Length))}");
                // OZJ readers emit tightly packed RGB24; convert to RGBA8 for Godot.
                byte[] rgba = data.Components == 3
                    ? Rgb24ToRgba(data.Data, data.Width * data.Height)
                    : PadToSize(data.Data, data.Width * data.Height * 4);
                var img = Image.CreateFromData(data.Width, data.Height, false, Image.Format.Rgba8, rgba);
                return ImageTexture.CreateFromImage(img);
            }
            catch (Exception e)
            {
                GD.PrintErr($"texture load failed {path}: {e.Message}");
                return null;
            }
        }

        private static byte[] Rgb24ToRgba(byte[] rgb, int pixelCount)
        {
            var rgba = new byte[pixelCount * 4];
            for (int i = 0; i < pixelCount; i++)
            {
                rgba[i * 4 + 0] = rgb[i * 3 + 0];
                rgba[i * 4 + 1] = rgb[i * 3 + 1];
                rgba[i * 4 + 2] = rgb[i * 3 + 2];
                rgba[i * 4 + 3] = 255;
            }
            return rgba;
        }

        // OZT pads dimensions up to power-of-two but may keep the raw pixel count;
        // Godot requires the buffer to match width*height*4 exactly.
        private static byte[] PadToSize(byte[] src, int required)
        {
            if (src.Length == required)
                return src;
            var dst = new byte[required];
            System.Array.Copy(src, dst, System.Math.Min(src.Length, required));
            return dst;
        }

        private Texture2D DecodeCompressed(TextureData data)
        {
            // Same software DXT decoder the MonoGame client uses (DxtDecoder copy).
            byte[] rgba = data.Format switch
            {
                TextureSurfaceFormat.Dxt1 => DxtDecoder.DecompressDXT1(data.Data, data.Width, data.Height),
                TextureSurfaceFormat.Dxt3 => DxtDecoder.DecompressDXT3(data.Data, data.Width, data.Height),
                _ => DxtDecoder.DecompressDXT5(data.Data, data.Width, data.Height),
            };
            var img = Image.CreateFromData(data.Width, data.Height, false, Image.Format.Rgba8, rgba);
            return ImageTexture.CreateFromImage(img);
        }

        private Texture2D GetFallbackTexture()
        {
            if (_fallbackTexture != null) return _fallbackTexture;
            var img = Image.CreateEmpty(4, 4, false, Image.Format.Rgba8);
            img.Fill(new Color(0.7f, 0.7f, 0.7f, 1f));
            _fallbackTexture = ImageTexture.CreateFromImage(img);
            return _fallbackTexture;
        }
    }
}
