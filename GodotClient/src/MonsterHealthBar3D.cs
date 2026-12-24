using System.Collections.Generic;
using Godot;

namespace MuGodotClient
{
    /// <summary>
    /// 挂在受击怪物节点上的头顶血条。血条由几块始终面向摄像机、关闭深度测试的
    /// 纯色面片组成，长期未受击后自动淡出，怪离开视野时随父节点一起释放。
    /// </summary>
    internal partial class MonsterHealthBar3D : Node3D
    {
        private const float OuterWidth = 138f;
        private const float OuterHeight = 18f;
        private const float InnerWidth = 128f;
        private const float InnerHeight = 12f;
        private const float FillPadding = 2f;
        private const float FillHeight = 8f;
        private const float HoldSeconds = 4.5f;
        private const float FadeSeconds = 0.65f;
        private const int SegmentCount = 8;

        private MeshInstance3D _outer;
        private MeshInstance3D _inner;
        private MeshInstance3D _fill;
        private readonly List<MeshInstance3D> _segments = new();
        private Label3D _label;
        private StandardMaterial3D _outerMaterial;
        private StandardMaterial3D _innerMaterial;
        private StandardMaterial3D _fillMaterial;
        private StandardMaterial3D _segmentMaterial;
        private float _fraction = 1f;
        private float _targetFraction = 1f;
        private float _remaining;
        private string _targetName = string.Empty;

        public override void _Ready()
        {
            if (_outer != null)
                return;
            _outerMaterial = CreateMaterial(new Color(0.025f, 0.03f, 0.04f, 0.92f));
            _innerMaterial = CreateMaterial(new Color(0.11f, 0.13f, 0.17f, 0.96f));
            _fillMaterial = CreateMaterial(new Color(0.31f, 0.82f, 0.36f, 1f));
            _segmentMaterial = CreateMaterial(new Color(0.02f, 0.025f, 0.03f, 0.72f));

            _outer = CreateBarMesh("Outer", _outerMaterial);
            _inner = CreateBarMesh("Inner", _innerMaterial);
            _fill = CreateBarMesh("Fill", _fillMaterial);
            for (int i = 0; i < SegmentCount - 1; i++)
                _segments.Add(CreateBarMesh($"Segment{i}", _segmentMaterial));

            _label = new Label3D
            {
                Name = "Name",
                Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
                NoDepthTest = true,
                FontSize = 30,
                PixelSize = 0.42f,
                OutlineSize = 7,
                OutlineModulate = new Color(0.02f, 0.02f, 0.03f, 0.95f),
                Modulate = new Color(1f, 0.96f, 0.86f, 1f),
            };
            AddChild(_label);
            Visible = false;
        }

        public void ShowHealth(string targetName, float fraction)
        {
            _targetName = string.IsNullOrWhiteSpace(targetName) ? "目标" : targetName;
            _targetFraction = Mathf.Clamp(fraction, 0f, 1f);
            if (!Visible)
                _fraction = 1f;
            _remaining = HoldSeconds;
            Visible = true;
            RefreshLabel();
            UpdateLayout(1f);
        }

        /// <summary>目标死亡时缩短血条停留时间，让它随怪物一起迅速消失。</summary>
        public void Dismiss(float seconds = 0.28f)
        {
            if (!Visible)
                return;
            _targetFraction = 0f;
            _remaining = Mathf.Min(_remaining, Mathf.Max(0.05f, seconds));
        }

        public override void _Process(double delta)
        {
            if (!Visible)
                return;
            _remaining -= (float)delta;
            if (_remaining <= 0f)
            {
                Visible = false;
                return;
            }
            // 首次命中时从满格快速扣到服务器值，即使一击秒杀也能看清血条变化。
            _fraction = Mathf.MoveToward(_fraction, _targetFraction, (float)delta * 3.2f);
            RefreshLabel();
            float fade = Mathf.Clamp(_remaining / FadeSeconds, 0f, 1f);
            UpdateLayout(fade);
        }

        private void RefreshLabel()
        {
            if (_label != null)
                _label.Text = $"{_targetName}  {Mathf.RoundToInt(_fraction * 100f)}%";
        }

        private void UpdateLayout(float alpha)
        {
            Camera3D camera = GetViewport()?.GetCamera3D();
            if (camera == null || _outer == null)
                return;
            Basis cameraBasis = camera.GlobalBasis.Orthonormalized();
            Vector3 anchor = GlobalPosition;
            Vector3 right = cameraBasis.X.Normalized();

            ApplyQuad(_outer, cameraBasis, anchor, OuterWidth, OuterHeight);
            ApplyQuad(_inner, cameraBasis, anchor, InnerWidth, InnerHeight);

            float usable = InnerWidth - FillPadding * 2f;
            // 即使目标被一击打到 0%，也保留一小段红色填充，避免血条看起来像空黑框。
            float fillWidth = Mathf.Max(4f, usable * _fraction);
            _fill.Visible = true;
            float fillOffsetX = (fillWidth - usable) * 0.5f;
            ApplyQuad(_fill, cameraBasis, anchor + right * fillOffsetX, fillWidth, FillHeight);

            for (int i = 0; i < _segments.Count; i++)
            {
                float offsetX = -usable * 0.5f + usable * (i + 1) / SegmentCount;
                ApplyQuad(_segments[i], cameraBasis, anchor + right * offsetX, 1.6f, InnerHeight - 2f);
            }

            _outerMaterial.AlbedoColor = new Color(0.025f, 0.03f, 0.04f, 0.92f * alpha);
            _innerMaterial.AlbedoColor = new Color(0.11f, 0.13f, 0.17f, 0.96f * alpha);
            Color fill = _fraction > 0.5f
                ? new Color(0.31f, 0.82f, 0.36f, 1f)
                : _fraction > 0.25f
                    ? new Color(0.96f, 0.70f, 0.22f, 1f)
                    : new Color(0.93f, 0.28f, 0.24f, 1f);
            _fillMaterial.AlbedoColor = new Color(fill.R, fill.G, fill.B, alpha);
            _segmentMaterial.AlbedoColor = new Color(0.02f, 0.025f, 0.03f, 0.72f * alpha);
            _label.GlobalPosition = anchor + cameraBasis.Y.Normalized() * 18f;
            _label.Modulate = new Color(1f, 0.96f, 0.86f, alpha);
        }

        private static void ApplyQuad(MeshInstance3D node, Basis cameraBasis, Vector3 center,
            float width, float height)
        {
            Basis basis = cameraBasis * Basis.Identity.Scaled(new Vector3(width, height, 1f));
            node.GlobalTransform = new Transform3D(basis, center);
        }

        private MeshInstance3D CreateBarMesh(string name, Material material)
        {
            var node = new MeshInstance3D
            {
                Name = name,
                Mesh = new QuadMesh { Size = Vector2.One, Material = material },
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            };
            AddChild(node);
            return node;
        }

        private static StandardMaterial3D CreateMaterial(Color color)
        {
            return new StandardMaterial3D
            {
                AlbedoColor = color,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                NoDepthTest = true,
                DisableReceiveShadows = true,
                RenderPriority = 10,
            };
        }
    }
}
