using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

namespace MuGodotClient
{
    /// <summary>火把和篝火的火焰粒子、闪烁光源，仅启用角色附近的火源。</summary>
    internal partial class WorldFireEffects : Node3D
    {
        private const int EmitterCount = 8;
        private const float RefreshInterval = 0.2f;
        private const float VisibilityDistance = 1800f;

        internal readonly record struct FireSource(Vector3 Position, short Type);

        private readonly BmdCompositeCharacter _hero;
        private readonly List<FireSource> _sources;
        private readonly List<FireEmitter> _emitters = new();
        private readonly List<int> _nearest = new(EmitterCount);
        private float _refreshTimer;
        private float _time;

        private WorldFireEffects(BmdCompositeCharacter hero, List<FireSource> sources)
        {
            _hero = hero;
            _sources = sources;
        }

        public static async Task<WorldFireEffects> CreateAsync(string dataRoot, BmdCompositeCharacter hero,
            List<FireSource> sources)
        {
            if (sources.Count == 0)
                return null;
            var texture = await BmdTextureLoader.TryLoadFileAsync(
                System.IO.Path.Combine(dataRoot, "Effect", "firehik03.OZJ"));
            if (texture == null)
                return null;

            var effects = new WorldFireEffects(hero, sources) { Name = "FireEffects" };
            var material = FlameMaterial(texture);
            var mesh = new QuadMesh { Size = new Vector2(34, 48), Material = material };
            for (int i = 0; i < EmitterCount; i++)
            {
                var emitter = new FireEmitter(mesh, i * 1.37f);
                effects.AddChild(emitter.Particles);
                effects.AddChild(emitter.Light);
                effects._emitters.Add(emitter);
            }
            GD.Print($"fire effects: {sources.Count} sources, {EmitterCount} nearby emitters");
            return effects;
        }

        public override void _Process(double delta)
        {
            if (_hero == null || !GodotObject.IsInstanceValid(_hero))
                return;
            _time += (float)delta;
            _refreshTimer -= (float)delta;
            if (_refreshTimer <= 0)
            {
                _refreshTimer = RefreshInterval;
                SelectNearestSources();
            }
            foreach (var emitter in _emitters)
            {
                if (!emitter.Active)
                    continue;
                float flicker = 0.9f + Mathf.Sin(_time * 7.3f + emitter.Phase) * 0.08f
                    + Mathf.Sin(_time * 13.7f + emitter.Phase * 1.9f) * 0.04f;
                emitter.Light.LightEnergy = emitter.BaseEnergy * flicker;
                emitter.Particles.Scale = new Vector3(1, flicker, 1);
            }
        }

        private void SelectNearestSources()
        {
            _nearest.Clear();
            Vector3 hero = _hero.GlobalPosition;
            for (int i = 0; i < _sources.Count; i++)
            {
                float distance = hero.DistanceSquaredTo(_sources[i].Position);
                if (distance > VisibilityDistance * VisibilityDistance)
                    continue;
                int insert = _nearest.Count;
                while (insert > 0 && hero.DistanceSquaredTo(_sources[_nearest[insert - 1]].Position) > distance)
                    insert--;
                _nearest.Insert(insert, i);
                if (_nearest.Count > EmitterCount)
                    _nearest.RemoveAt(_nearest.Count - 1);
            }

            for (int i = 0; i < _emitters.Count; i++)
            {
                var emitter = _emitters[i];
                if (i >= _nearest.Count)
                {
                    emitter.Deactivate();
                    continue;
                }
                int sourceIndex = _nearest[i];
                if (emitter.SourceIndex == sourceIndex)
                    continue;
                emitter.Activate(sourceIndex, _sources[sourceIndex]);
            }
        }

        private static StandardMaterial3D FlameMaterial(Texture2D texture)
        {
            return new StandardMaterial3D
            {
                AlbedoTexture = texture,
                AlbedoColor = new Color(1f, 0.74f, 0.34f, 0.95f),
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                BlendMode = BaseMaterial3D.BlendModeEnum.Add,
                VertexColorUseAsAlbedo = true,
                BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            };
        }

        private sealed class FireEmitter
        {
            public FireEmitter(QuadMesh mesh, float phase)
            {
                Phase = phase;
                Particles = new CpuParticles3D
                {
                    Amount = 14,
                    Lifetime = 0.72f,
                    Preprocess = 0.72f,
                    LifetimeRandomness = 0.35f,
                    Randomness = 0.65f,
                    FixedFps = 30,
                    LocalCoords = false,
                    EmissionShape = CpuParticles3D.EmissionShapeEnum.Sphere,
                    EmissionSphereRadius = 5,
                    Direction = Vector3.Up,
                    Spread = 14,
                    Gravity = new Vector3(0, 85, 0),
                    InitialVelocityMin = 24,
                    InitialVelocityMax = 54,
                    AngularVelocityMin = -30,
                    AngularVelocityMax = 30,
                    AngleMin = 0,
                    AngleMax = 360,
                    ScaleAmountMin = 0.7f,
                    ScaleAmountMax = 1.5f,
                    ColorRamp = new Gradient
                    {
                        Offsets = [0f, 0.2f, 0.7f, 1f],
                        Colors =
                        [
                            new Color(1f, 0.48f, 0.10f, 0f),
                            new Color(1f, 0.72f, 0.24f, 1f),
                            new Color(1f, 0.34f, 0.06f, 0.8f),
                            new Color(0.55f, 0.08f, 0.02f, 0f),
                        ],
                    },
                    VisibilityAabb = new Aabb(new Vector3(-100, -50, -100), new Vector3(200, 240, 200)),
                    Mesh = mesh,
                    Emitting = false,
                };
                Light = new OmniLight3D
                {
                    LightColor = new Color(1f, 0.52f, 0.20f),
                    LightEnergy = 0,
                    OmniRange = 430f,
                    ShadowEnabled = false,
                    Visible = false,
                };
            }

            public float Phase { get; }
            public CpuParticles3D Particles { get; }
            public OmniLight3D Light { get; }
            public bool Active { get; private set; }
            public int SourceIndex { get; private set; } = -1;
            public float BaseEnergy { get; private set; }

            public void Activate(int sourceIndex, FireSource source)
            {
                SourceIndex = sourceIndex;
                Active = true;
                float verticalOffset = source.Type == 52 ? 92f : source.Type == 50 ? 150f : 122f;
                Vector3 position = source.Position + new Vector3(0, verticalOffset, 0);
                Particles.GlobalPosition = position;
                Light.GlobalPosition = position + new Vector3(0, 12, 0);
                BaseEnergy = source.Type == 52 ? 1.65f : 1.05f;
                Light.OmniRange = source.Type == 52 ? 520f : 390f;
                Light.LightEnergy = BaseEnergy;
                Light.Visible = true;
                Particles.Visible = true;
                Particles.Emitting = true;
                Particles.Restart();
            }

            public void Deactivate()
            {
                SourceIndex = -1;
                Active = false;
                Particles.Emitting = false;
                Particles.Visible = false;
                Light.Visible = false;
            }
        }
    }
}
