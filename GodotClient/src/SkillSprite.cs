using Godot;

namespace MuGodotClient
{
    /// <summary>
    /// 始终朝向摄像机的技能贴图面片。Godot 的材质公告板会丢弃节点自身的
    /// Z 轴旋转，这里在每帧显式构造摄像机基矩阵，保留原版特效需要的屏幕内旋转。
    /// </summary>
    internal partial class SkillSprite : MeshInstance3D
    {
        private StandardMaterial3D _material;
        private Color _baseColor = Colors.White;
        private Vector3 _worldScale = Vector3.One;

        public float Roll { get; set; }

        public void Initialize(Texture2D texture, Color color, float width, float height, bool additive)
        {
            _material = new StandardMaterial3D
            {
                AlbedoTexture = texture,
                AlbedoColor = color,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                BlendMode = additive ? BaseMaterial3D.BlendModeEnum.Add : BaseMaterial3D.BlendModeEnum.Mix,
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                TextureFilter = BaseMaterial3D.TextureFilterEnum.Linear,
                RenderPriority = 1,
            };
            _baseColor = color;
            _worldScale = new Vector3(Mathf.Max(width, 0.1f), Mathf.Max(height, 0.1f), 1f);
            // 使用显式带 UV 的网格并把材质绑定到表面，避免 QuadMesh 的默认材质
            // 与运行期 AlbedoColor 更新在部分渲染后端下丢失贴图采样。
            Mesh = BuildQuadMesh(_material);
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
        }

        private static ArrayMesh BuildQuadMesh(Material material)
        {
            var surface = new Godot.Collections.Array();
            surface.Resize((int)Mesh.ArrayType.Max);
            surface[(int)Mesh.ArrayType.Vertex] = new[]
            {
                new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f), new Vector3(0.5f, -0.5f, 0f),
                new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, -0.5f, 0f), new Vector3(-0.5f, -0.5f, 0f),
            };
            surface[(int)Mesh.ArrayType.Normal] = new[]
            {
                Vector3.Back, Vector3.Back, Vector3.Back, Vector3.Back, Vector3.Back, Vector3.Back,
            };
            surface[(int)Mesh.ArrayType.TexUV] = new[]
            {
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f),
            };
            var mesh = new ArrayMesh();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surface);
            mesh.SurfaceSetMaterial(0, material);
            return mesh;
        }

        public void SetSize(float width, float height)
        {
            _worldScale = new Vector3(Mathf.Max(width, 0.1f), Mathf.Max(height, 0.1f), 1f);
        }

        public void SetAlpha(float alpha)
        {
            alpha = Mathf.Clamp(alpha, 0f, 1f);
            if (_material != null)
                _material.AlbedoColor = new Color(_baseColor.R, _baseColor.G, _baseColor.B, _baseColor.A * alpha);
        }

        public void SetBrightness(float brightness, float alpha = 1f)
        {
            alpha = Mathf.Clamp(alpha, 0f, 1f);
            brightness = Mathf.Max(0f, brightness);
            if (_material != null)
            {
                _material.AlbedoColor = new Color(
                    Mathf.Min(1f, _baseColor.R * brightness),
                    Mathf.Min(1f, _baseColor.G * brightness),
                    Mathf.Min(1f, _baseColor.B * brightness),
                    _baseColor.A * alpha);
            }
        }

        public void SetTint(Color color)
        {
            _baseColor = color;
            if (_material != null)
                _material.AlbedoColor = color;
        }

        /// <summary>切换为事先切好的序列帧贴图（Explotion01 等）。</summary>
        public void SetTexture(Texture2D texture)
        {
            if (_material == null || texture == null)
                return;
            _material.AlbedoTexture = texture;
        }

        public void FollowCamera(Camera3D camera)
        {
            if (_material == null || camera == null || !GodotObject.IsInstanceValid(camera))
                return;
            Basis basis = camera.GlobalBasis.Orthonormalized()
                * new Basis(Vector3.Back, Roll)
                * Basis.Identity.Scaled(_worldScale);
            GlobalTransform = new Transform3D(basis, GlobalPosition);
        }
    }
}
