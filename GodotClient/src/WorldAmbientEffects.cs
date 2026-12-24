using System.Threading.Tasks;
using Godot;

namespace MuGodotClient
{
    /// <summary>随风飘叶、降雪等地图环境效果，发射范围跟随当前角色。</summary>
    internal partial class WorldAmbientEffects : Node3D
    {
        private readonly BmdCompositeCharacter _hero;
        private readonly Vector3 _followOffset;

        private WorldAmbientEffects(BmdCompositeCharacter hero, Vector3 followOffset)
        {
            _hero = hero;
            _followOffset = followOffset;
        }

        public static async Task<WorldAmbientEffects> CreateAsync(string dataRoot, int worldIndex,
            BmdCompositeCharacter hero)
        {
            if (worldIndex == 1)
            {
                var leaves = new WorldAmbientEffects(hero, new Vector3(0, 340, 0)) { Name = "LorenciaAmbient" };
                var texture = await LoadWorldTextureAsync(dataRoot, "World1", "leaf01.tga");
                leaves.AddChild(CreateLeaves(texture));
                GD.Print("ambient: World1 drifting leaves=140");
                return leaves;
            }

            if (worldIndex == 3)
            {
                var snow = new WorldAmbientEffects(hero, new Vector3(0, 480, 0)) { Name = "DeviasAmbient" };
                var first = await LoadWorldTextureAsync(dataRoot, "World3", "leaf01.ozj");
                var second = await LoadWorldTextureAsync(dataRoot, "World3", "leaf02.ozj");
                snow.AddChild(CreateSnow(first, 140, false));
                snow.AddChild(CreateSnow(second, 110, true));
                GD.Print("ambient: World3 snowfall=250");
                return snow;
            }

            return null;
        }

        public override void _Process(double delta)
        {
            if (_hero != null && GodotObject.IsInstanceValid(_hero))
                GlobalPosition = _hero.GlobalPosition + _followOffset;
        }

        private static async Task<Texture2D> LoadWorldTextureAsync(string dataRoot, string world, string fileName)
        {
            return await BmdTextureLoader.LoadAsync(fileName, $"{dataRoot}/{world}", dataRoot);
        }

        private static CpuParticles3D CreateLeaves(Texture2D texture)
        {
            return new CpuParticles3D
            {
                Name = "FallingLeaves",
                Amount = 140,
                Lifetime = 12,
                Preprocess = 12,
                LifetimeRandomness = 0.45f,
                Randomness = 0.65f,
                FixedFps = 30,
                LocalCoords = false,
                EmissionShape = CpuParticles3D.EmissionShapeEnum.Box,
                EmissionBoxExtents = new Vector3(1500, 260, 1500),
                Direction = new Vector3(0.55f, -0.35f, 0.32f),
                Spread = 42,
                Gravity = new Vector3(22, -18, 10),
                InitialVelocityMin = 45,
                InitialVelocityMax = 95,
                AngularVelocityMin = -55,
                AngularVelocityMax = 55,
                AngleMin = 0,
                AngleMax = 360,
                ScaleAmountMin = 4,
                ScaleAmountMax = 10,
                Color = new Color(0.92f, 0.78f, 0.38f, 0.92f),
                ColorRamp = FadeGradient(new Color(0.78f, 0.47f, 0.16f), new Color(0.96f, 0.84f, 0.46f)),
                VisibilityAabb = new Aabb(new Vector3(-2600, -1400, -2600), new Vector3(5200, 3000, 5200)),
                Mesh = ParticleMesh(texture, new Color(1f, 0.96f, 0.82f, 0.95f)),
            };
        }

        private static CpuParticles3D CreateSnow(Texture2D texture, int amount, bool secondLayer)
        {
            return new CpuParticles3D
            {
                Name = secondLayer ? "SnowLayerB" : "SnowLayerA",
                Amount = amount,
                Lifetime = secondLayer ? 8.5f : 7,
                Preprocess = 7,
                LifetimeRandomness = 0.4f,
                Randomness = 0.72f,
                FixedFps = 30,
                LocalCoords = false,
                EmissionShape = CpuParticles3D.EmissionShapeEnum.Box,
                EmissionBoxExtents = new Vector3(1750, 420, 1750),
                Direction = new Vector3(0.18f, -1f, 0.12f),
                Spread = 24,
                Gravity = new Vector3(24, -32, 12),
                InitialVelocityMin = 105,
                InitialVelocityMax = 185,
                AngularVelocityMin = secondLayer ? -18 : -10,
                AngularVelocityMax = secondLayer ? 18 : 10,
                AngleMin = 0,
                AngleMax = 360,
                ScaleAmountMin = secondLayer ? 2.5f : 3.5f,
                ScaleAmountMax = secondLayer ? 6.5f : 8.5f,
                Color = new Color(0.90f, 0.95f, 1f, 0.82f),
                ColorRamp = FadeGradient(new Color(0.86f, 0.92f, 1f), Colors.White),
                VisibilityAabb = new Aabb(new Vector3(-3000, -1800, -3000), new Vector3(6000, 3800, 6000)),
                Mesh = ParticleMesh(texture, new Color(0.92f, 0.97f, 1f, 0.9f)),
            };
        }

        private static Gradient FadeGradient(Color start, Color peak)
        {
            return new Gradient
            {
                Offsets = [0f, 0.12f, 0.82f, 1f],
                Colors =
                [
                    start with { A = 0f },
                    peak with { A = 0.95f },
                    peak with { A = 0.82f },
                    start with { A = 0f },
                ],
            };
        }

        private static QuadMesh ParticleMesh(Texture2D texture, Color color)
        {
            return new QuadMesh
            {
                Size = Vector2.One,
                Material = new StandardMaterial3D
                {
                    AlbedoTexture = texture,
                    AlbedoColor = color,
                    Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                    VertexColorUseAsAlbedo = true,
                    BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles,
                    CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                },
            };
        }
    }
}
