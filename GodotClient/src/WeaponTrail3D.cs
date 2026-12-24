using System.Collections.Generic;
using Godot;

namespace MuGodotClient
{
    /// <summary>
    /// 武器挥砍拖尾。移植自 Client.Main/Objects/Effects/WeaponTrailEffect.cs：
    /// 记录武器尖端的世界坐标采样点，用 ImmediateMesh 构造加法混合的三角带。
    /// 颜色由装备等级/卓越/古代决定（见 BmdCompositeCharacter.TrailColor）。
    /// </summary>
    internal partial class WeaponTrail3D : MeshInstance3D
    {
        private const int MaxSamples = 24;
        private const float TrailDuration = 0.20f;
        private const float MinDistanceSq = 4.5f * 4.5f;
        private const float MaxSampleInterval = 0.035f;

        private struct TrailSample
        {
            public Vector3 Position;
            public float Width;
            public float Age;
            public float AlphaScale;
        }

        private readonly List<TrailSample> _samples = new(MaxSamples);
        private ImmediateMesh _mesh;
        private Color _color = new(0.8f, 0.9f, 1f);
        private bool _hasLast;
        private Vector3 _lastPosition;
        private float _timeSinceLastSample;

        public override void _Ready()
        {
            TopLevel = true;
            SetProcess(false);
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
            _mesh = new ImmediateMesh();
            Mesh = _mesh;
            MaterialOverride = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                BlendMode = BaseMaterial3D.BlendModeEnum.Add,
                VertexColorUseAsAlbedo = true,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                DisableReceiveShadows = true,
                AlbedoColor = Colors.White,
            };
            Visible = false;
        }

        public void SetColor(Color color) => _color = color;

        public void ResetTrail()
        {
            _samples.Clear();
            _hasLast = false;
            _timeSinceLastSample = 0f;
            _mesh?.ClearSurfaces();
            Visible = false;
        }

        public void Sample(Vector3 tip, float delta, bool emitting)
        {
            if (_mesh == null)
                return;
            if (!emitting)
            {
                ResetTrail();
                return;
            }
            if (delta <= 0f)
                return;

            for (int i = _samples.Count - 1; i >= 0; i--)
            {
                var sample = _samples[i];
                sample.Age += delta;
                if (sample.Age >= TrailDuration)
                {
                    _samples.RemoveAt(i);
                    continue;
                }
                _samples[i] = sample;
            }

            if (!_hasLast)
            {
                AddSample(tip, 0f);
                _lastPosition = tip;
                _hasLast = true;
                _timeSinceLastSample = 0f;
            }
            else
            {
                _timeSinceLastSample += delta;
                Vector3 deltaVec = tip - _lastPosition;
                float distSq = deltaVec.LengthSquared();
                if (distSq >= MinDistanceSq || _timeSinceLastSample >= MaxSampleInterval)
                {
                    float speed = Mathf.Sqrt(distSq) / Mathf.Max(delta, 0.0001f);
                    AddSample(tip, speed);
                    _lastPosition = tip;
                    _timeSinceLastSample = 0f;
                }
            }
            Rebuild();
        }

        private void AddSample(Vector3 position, float speed)
        {
            if (_samples.Count == MaxSamples)
                _samples.RemoveAt(0);
            float lengthScale = Mathf.Clamp(speed / 2400f, 0f, 1f);
            float width = Mathf.Lerp(2.6f, 7.5f, lengthScale);
            float alphaScale = Mathf.Lerp(0.08f, 1f, Mathf.Clamp(speed / 1400f, 0f, 1f));
            _samples.Add(new TrailSample
            {
                Position = position,
                Width = width,
                Age = 0f,
                AlphaScale = alphaScale,
            });
        }

        private void Rebuild()
        {
            _mesh.ClearSurfaces();
            int count = _samples.Count;
            if (count < 2)
            {
                Visible = false;
                return;
            }

            Camera3D camera = GetViewport()?.GetCamera3D();
            Vector3 cameraPosition = camera?.GlobalPosition ?? (_samples[count - 1].Position + new Vector3(0, 900, 700));
            _mesh.SurfaceBegin(Mesh.PrimitiveType.TriangleStrip, MaterialOverride);
            for (int i = 0; i < count; i++)
            {
                TrailSample sample = _samples[i];
                float life = Mathf.Clamp(1f - sample.Age / TrailDuration, 0f, 1f);
                float width = sample.Width * Mathf.Lerp(0.25f, 1f, life);

                Vector3 direction;
                if (i == 0)
                    direction = _samples[i + 1].Position - sample.Position;
                else if (i == count - 1)
                    direction = sample.Position - _samples[i - 1].Position;
                else
                    direction = _samples[i + 1].Position - _samples[i - 1].Position;

                Vector3 view = cameraPosition - sample.Position;
                if (direction.LengthSquared() < 0.0001f)
                    direction = view;
                if (view.LengthSquared() < 0.0001f)
                    view = Vector3.Back;
                direction = direction.Normalized();
                view = view.Normalized();

                Vector3 side = direction.Cross(view);
                if (side.LengthSquared() < 0.0001f)
                    side = Vector3.Up.Cross(view);
                if (side.LengthSquared() < 0.0001f)
                    side = Vector3.Right;
                side = side.Normalized();

                float alpha = 0.34f * life * sample.AlphaScale;
                Color color = new Color(_color.R, _color.G, _color.B, alpha);
                Vector3 offset = side * (width * 0.5f);
                _mesh.SurfaceSetColor(color);
                _mesh.SurfaceAddVertex(sample.Position + offset);
                _mesh.SurfaceSetColor(color);
                _mesh.SurfaceAddVertex(sample.Position - offset);
            }
            _mesh.SurfaceEnd();
            Visible = true;
        }
    }
}

