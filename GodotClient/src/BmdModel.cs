// GodotClient/src/BmdModel.cs
// 试验实现：在 Godot 中渲染由 Client.Data 解析的 BMD 模型。
//
// 策略：复刻 MonoGame 客户端在 CPU 侧的刚性骨骼变形。每帧重新计算骨骼矩阵级联，
// 在 CPU 上变换顶点并重建 ArrayMesh，从而保持原客户端语义（逐帧骨骼矩阵、
// 关键帧间 NLERP、扇形展开四边形），同时规避与 Godot 场景图之间的矩阵约定差异。

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Client.Data.BMD;
using Godot;
// 下方直接使用的 Vector2/Vector3/Quaternion 为 Godot 类型；数值计算使用 SNu.*。
using SNu = System.Numerics;

namespace MuGodotClient
{
    public partial class BmdModel : MeshInstance3D
    {
        [Export] public string BmdPath { get; set; } = "";
        [Export] public string SkeletonBmdPath { get; set; } = "";
        [Export] public string DataRoot { get; set; } = "";
        private int _actionIndex;
        [Export]
        public int ActionIndex
        {
            get => _actionIndex;
            set
            {
                if (_actionIndex == value)
                    return;
                _actionIndex = value;
                _animTime = 0f;
            }
        }
        /// <summary>用于 helper01/02 等黑底发光贴图：加法混合并忽略暗部。</summary>
        public bool ForceAdditiveBlend { get; set; }
        public bool ForceAlphaBlend { get; set; }

        private BMD _bmd;
        // MU 将角色渲染为由共享骨架文件（player.bmd）驱动的部件网格（护甲/武器），
        // 该骨架文件包含完整动画集。
        private BMD _skeleton;
        private SNu.Matrix4x4[] _boneWorld;
        private float _animTime;
        private bool _flipV = true;
        private readonly Dictionary<int, float> _actionPlaySpeedOverrides = new();

        /// <summary>覆盖指定动作的播放速度，用于对齐 VehicleDatabase 中的坐骑速度配置。</summary>
        public void SetActionPlaySpeed(int actionIndex, float playSpeed)
        {
            if (actionIndex >= 0 && playSpeed > 0f)
                _actionPlaySpeedOverrides[actionIndex] = playSpeed;
        }

        public override async void _Ready()
        {
            if (!string.IsNullOrEmpty(BmdPath))
                await LoadAsync(BmdPath);
        }

        private readonly Dictionary<string, StandardMaterial3D> _materials = new(StringComparer.OrdinalIgnoreCase);

        public async Task LoadAsync(string bmdPath)
        {
            await LoadModelAsync(bmdPath, _materials);
            GD.Print($"BMD loaded: {_bmd.Name}, surfaces={Mesh.GetSurfaceCount()}, aabb={GetAabb()}");
        }

        internal static async Task<Mesh> BakeStaticAsync(string path, string dataRoot,
            Dictionary<string, StandardMaterial3D> materials, IReadOnlyDictionary<string, string> siblingFiles)
        {
            // 该节点仅用于构建网格；重复的场景实例共享烘焙资源。
            var model = new BmdModel { DataRoot = dataRoot };
            try
            {
                await model.LoadModelAsync(path, materials, siblingFiles);
                return model.Mesh;
            }
            finally
            {
                model.Free();
            }
        }

        internal static async Task<BmdModel> LoadSceneryAnimatorAsync(string path, string dataRoot,
            Dictionary<string, StandardMaterial3D> materials, IReadOnlyDictionary<string, string> siblingFiles)
        {
            var model = new BmdModel { DataRoot = dataRoot };
            await model.LoadModelAsync(path, materials, siblingFiles);
            return model;
        }

        /// <summary>
        /// 技能特效使用：一次性烘焙一个 BMD 的全部主行动帧，并把材质切到
        /// 无光照混合模式。缓存出的 ArrayMesh 可以被同一技能的多份特效共享。
        /// </summary>
        internal static async Task<BakedBmdEffect> BakeEffectFramesAsync(string path, string dataRoot,
            bool additive, Color tint)
        {
            var materials = new Dictionary<string, StandardMaterial3D>(StringComparer.OrdinalIgnoreCase);
            var model = new BmdModel { DataRoot = dataRoot };
            try
            {
                await model.LoadModelAsync(path, materials);
                int frameCount = model._bmd.Actions.Length > 0
                    ? Math.Max(1, model._bmd.Actions[0].NumAnimationKeys)
                    : 1;
                var frames = new Mesh[frameCount];
                for (int frame = 0; frame < frameCount; frame++)
                {
                    model.BuildMeshSurfaces(frame);
                    frames[frame] = model.Mesh;
                }

                foreach (var material in materials.Values)
                {
                    material.AlbedoColor = tint;
                    material.ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded;
                    material.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
                    material.BlendMode = additive
                        ? BaseMaterial3D.BlendModeEnum.Add
                        : BaseMaterial3D.BlendModeEnum.Mix;
                    material.CullMode = BaseMaterial3D.CullModeEnum.Disabled;
                }
                return new BakedBmdEffect(frames);
            }
            finally
            {
                model.Free();
            }
        }

        internal void AdvanceSceneryAnimation(float delta, float animationSpeed)
        {
            if (_bmd == null || _bmd.Actions.Length == 0)
                return;
            var action = _bmd.Actions[0];
            if (action.NumAnimationKeys <= 1)
                return;

            _animTime += delta * animationSpeed * (action.PlaySpeed == 0f ? 1f : action.PlaySpeed);
            float frame = _animTime % action.NumAnimationKeys;
            int frame0 = (int)frame;
            int frame1 = (frame0 + 1) % action.NumAnimationKeys;
            BuildMeshSurfaces(frame0, frame1, frame - frame0);
        }

        private async Task LoadModelAsync(string bmdPath, Dictionary<string, StandardMaterial3D> sharedMaterials,
            IReadOnlyDictionary<string, string> siblingFiles = null)
        {
            var reader = new BMDReader();
            BMD bmd = await reader.Load(bmdPath);
            BMD skeleton = null;
            if (!string.IsNullOrEmpty(SkeletonBmdPath))
                skeleton = await reader.Load(SkeletonBmdPath);

            var actions = (skeleton ?? bmd).Actions;
            if (actions.Length > 0)
                ActionIndex = Math.Clamp(ActionIndex, 0, actions.Length - 1);

            string directory = Path.GetDirectoryName(bmdPath) ?? "";
            foreach (var mesh in bmd.Meshes)
            {
                string name = mesh.TexturePath;
                if (!sharedMaterials.TryGetValue(name, out var material))
                {
                    var texture = string.IsNullOrEmpty(name)
                        ? BmdTextureLoader.FallbackTexture
                        : await BmdTextureLoader.LoadAsync(name, directory, DataRoot, siblingFiles);
                    using var image = texture.GetImage();
                    material = new StandardMaterial3D
                    {
                        AlbedoTexture = texture,
                        CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                        Transparency = ForceAdditiveBlend || ForceAlphaBlend
                            ? BaseMaterial3D.TransparencyEnum.Alpha
                            : image != null && image.DetectAlpha() != Image.AlphaMode.None
                                ? BaseMaterial3D.TransparencyEnum.AlphaScissor
                                : BaseMaterial3D.TransparencyEnum.Disabled,
                        BlendMode = ForceAdditiveBlend ? BaseMaterial3D.BlendModeEnum.Add : BaseMaterial3D.BlendModeEnum.Mix,
                        ShadingMode = ForceAdditiveBlend ? BaseMaterial3D.ShadingModeEnum.Unshaded : BaseMaterial3D.ShadingModeEnum.PerPixel,
                        DisableReceiveShadows = ForceAdditiveBlend,
                        Roughness = 0.9f,
                    };
                    sharedMaterials.Add(name, material);
                }
                _materials[name] = material;
            }

            // 材质贴图逐个 await 期间节点可能已经在场景树里。此前先给 _bmd
            // 赋值会让 _Process 在 _materials 尚未补齐时重建网格并抛出
            // KeyNotFoundException，这里等全部资源就绪后再一次性启用渲染。
            _bmd = bmd;
            _skeleton = skeleton;
            _boneWorld = new SNu.Matrix4x4[_bmd.Bones.Length];
            BuildMeshSurfaces(0);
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

            // 原客户端按播放速度推进帧；MU 动作帧率约为 24fps。
            float playSpeed = _actionPlaySpeedOverrides.TryGetValue(ActionIndex, out float configuredSpeed)
                ? configuredSpeed
                : action.PlaySpeed == 0f ? 1f : action.PlaySpeed;
            _animTime += (float)delta * 24f * playSpeed;
            float frameF = _animTime % action.NumAnimationKeys;
            int frame0 = (int)frameF;
            int frame1 = (frame0 + 1) % action.NumAnimationKeys;
            float t = frameF - frame0;

            BuildMeshSurfaces(frame0, frame1, t);
        }

        // 与 ModelObject.Animation 保持一致：逐骨骼从关键帧计算局部变换，
        // 按行向量乘法顺序沿父级级联。使用共享骨架时，关键帧来自骨架文件，
        // 而骨骼层级/顶点绑定保留在部件网格中（按名称匹配）。
        private System.Collections.Generic.Dictionary<string, int> _skeletonBoneIndex;

        private BMDTextureBone SkeletonBoneFor(BMDTextureBone partBone, int partIndex)
        {
            if (_skeleton == null)
                return partBone;
            _skeletonBoneIndex ??= BuildBoneIndex(_skeleton);
            if (_skeletonBoneIndex.TryGetValue(partBone.Name, out int idx))
                return _skeleton.Bones[idx];
            return partBone; // 回退到部件自身的（静态）关键帧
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

        public void BuildMeshSurfaces(int frame0, int frame1 = -1, float t = 0f)
        {
            if (frame1 < 0)
                frame1 = frame0;
            UpdateBoneWorld(frame0, frame1, t);

            var result = new ArrayMesh();
            foreach (var mesh in _bmd.Meshes)
            {
                var vertices = new List<Vector3>(mesh.Triangles.Length * 3);
                var normals = new List<Vector3>(vertices.Capacity);
                var uvs = new List<Vector2>(vertices.Capacity);
                foreach (var face in mesh.Triangles)
                {
                    if (face.Polygon < 3 || face.Polygon > face.VertexIndex.Length)
                        continue;

                    for (int corner = 1; corner + 1 < face.Polygon; corner++)
                    {
                        AddCorner(face, 0);
                        AddCorner(face, corner);
                        AddCorner(face, corner + 1);
                    }
                }

                if (vertices.Count == 0)
                    continue;
                using var surface = new Godot.Collections.Array();
                surface.Resize((int)Mesh.ArrayType.Max);
                surface[(int)Mesh.ArrayType.Vertex] = vertices.ToArray();
                surface[(int)Mesh.ArrayType.Normal] = normals.ToArray();
                surface[(int)Mesh.ArrayType.TexUV] = uvs.ToArray();
                result.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surface);
                result.SurfaceSetMaterial(result.GetSurfaceCount() - 1, _materials[mesh.TexturePath]);

                void AddCorner(BMDTriangle face, int corner)
                {
                    var vertex = mesh.Vertices[face.VertexIndex[corner]];
                    var position = vertex.Node >= 0 && vertex.Node < _boneWorld.Length
                        ? SNu.Vector3.Transform(vertex.Position, _boneWorld[vertex.Node])
                        : vertex.Position;
                    vertices.Add(ToGodotAxes(position));

                    var faceNormal = mesh.Normals[face.NormalIndex[corner]];
                    var normal = faceNormal.Node >= 0 && faceNormal.Node < _boneWorld.Length
                        ? SNu.Vector3.TransformNormal(faceNormal.Normal, _boneWorld[faceNormal.Node])
                        : faceNormal.Normal;
                    normals.Add(ToGodotAxes(normal).Normalized());
                    var uv = mesh.TexCoords[face.TexCoordIndex[corner]];
                    uvs.Add(new Vector2(uv.U, _flipV ? 1f - uv.V : uv.V));
                }
            }
            Mesh = result;
        }

        internal static Vector3 ToGodotAxes(SNu.Vector3 vector) => new(vector.X, vector.Z, vector.Y);
    }

    /// <summary>烘焙后的技能模型帧集合。</summary>
    internal sealed class BakedBmdEffect
    {
        public BakedBmdEffect(Mesh[] frames)
        {
            Frames = frames;
        }

        public Mesh[] Frames { get; }

        public Mesh FrameAt(float elapsed, float framesPerSecond)
        {
            if (Frames.Length == 1)
                return Frames[0];
            int index = Mathf.FloorToInt(elapsed * framesPerSecond);
            return Frames[Mathf.PosMod(index, Frames.Length)];
        }
    }
}
