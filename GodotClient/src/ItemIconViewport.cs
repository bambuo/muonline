using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Godot;

namespace MuGodotClient
{
    /// <summary>
    /// 用独立 SubViewport 将道具的 BMD 模型渲染成 64×64 透明缩略图。
    /// 所有请求串行复用同一个舞台，避免一次打开背包时创建几十个渲染视口。
    /// </summary>
    internal partial class ItemIconViewport : SubViewport
    {
        private readonly SemaphoreSlim _gate = new(1, 1);
        private Node3D _stage;
        private Camera3D _camera;
        private DirectionalLight3D _keyLight;

        public override void _Ready()
        {
            Size = new Vector2I(64, 64);
            OwnWorld3D = true;
            TransparentBg = true;
            RenderTargetUpdateMode = UpdateMode.Always;
            Msaa3D = Viewport.Msaa.Msaa2X;

            _stage = new Node3D { Name = "IconStage" };
            AddChild(_stage);
            _stage.AddChild(new WorldEnvironment
            {
                Environment = new Godot.Environment
                {
                    BackgroundMode = Godot.Environment.BGMode.Color,
                    BackgroundColor = new Color(0, 0, 0, 0),
                    AmbientLightSource = Godot.Environment.AmbientSource.Color,
                    AmbientLightColor = new Color(0.80f, 0.86f, 1f),
                    AmbientLightEnergy = 0.9f,
                    TonemapMode = Godot.Environment.ToneMapper.Filmic,
                },
            });
            _keyLight = new DirectionalLight3D
            {
                LightColor = new Color(1f, 0.92f, 0.78f),
                LightEnergy = 1.65f,
                ShadowEnabled = false,
                Basis = Basis.LookingAt(new Vector3(-0.4f, -1f, -0.65f).Normalized(), Vector3.Up),
            };
            _stage.AddChild(_keyLight);
            _stage.AddChild(new DirectionalLight3D
            {
                LightColor = new Color(0.55f, 0.7f, 1f),
                LightEnergy = 0.48f,
                ShadowEnabled = false,
                Basis = Basis.LookingAt(new Vector3(0.6f, -0.3f, 0.75f).Normalized(), Vector3.Up),
            });
            _camera = new Camera3D
            {
                Current = true,
                Projection = Camera3D.ProjectionType.Orthogonal,
                Near = 0.1f,
                Far = 10000f,
            };
            _stage.AddChild(_camera);
        }

        public async Task<Texture2D> RenderAsync(string modelPath, string dataRoot)
        {
            await _gate.WaitAsync();
            BmdModel model = null;
            try
            {
                if (!IsInsideTree() || string.IsNullOrEmpty(modelPath))
                    return null;
                model = new BmdModel { DataRoot = dataRoot, Name = "IconModel" };
                model.SetProcess(false);
                _stage.AddChild(model);
                await model.LoadAsync(modelPath);
                if (!IsInstanceValid(this) || !IsInstanceValid(model) || model.Mesh == null)
                    return null;

                Aabb bounds = model.Mesh.GetAabb();
                Vector3 center = bounds.GetCenter();
                Vector3 direction = new Vector3(0.62f, 0.55f, 1f).Normalized();
                // 正交相机按包围盒在相机右/上轴上的投影来取景。原先用包围球
                // 半径留 2.15 倍余量，细长武器在 64×64 贴图中只占中间一小条。
                Vector3 forward = -direction;
                Vector3 right = forward.Cross(Vector3.Up).Normalized();
                Vector3 up = right.Cross(forward).Normalized();
                Vector3 half = bounds.Size * 0.5f;
                float halfWidth = Mathf.Abs(right.X) * half.X + Mathf.Abs(right.Y) * half.Y + Mathf.Abs(right.Z) * half.Z;
                float halfHeight = Mathf.Abs(up.X) * half.X + Mathf.Abs(up.Y) * half.Y + Mathf.Abs(up.Z) * half.Z;
                float radius = Mathf.Max(bounds.Size.Length() * 0.5f, 0.5f);
                float fitExtent = Mathf.Max(Mathf.Max(halfWidth, halfHeight), 0.5f);
                _camera.Size = fitExtent * 2f * 1.10f;
                _camera.Position = center + direction * Mathf.Max(radius * 5f, _camera.Size * 3f);
                _camera.LookAt(center, Vector3.Up);

                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                Image image = GetTexture()?.GetImage();
                if (image == null)
                    return null;
                if (OS.GetEnvironment("MU_SPIKE_ICON_DUMP") == "1")
                    DumpIcon(image, modelPath);
                return ImageTexture.CreateFromImage(image);
            }
            catch (Exception ex)
            {
                GD.PushWarning($"item icon render failed: {ex.Message}");
                return null;
            }
            finally
            {
                if (model != null && IsInstanceValid(model))
                {
                    model.GetParent()?.RemoveChild(model);
                    model.Free();
                }
                _gate.Release();
            }
        }

        private static void DumpIcon(Image image, string modelPath)
        {
            try
            {
                const string folder = "/tmp/mu_migrate/icons";
                Directory.CreateDirectory(folder);
                image.SavePng(Path.Combine(folder, Path.GetFileNameWithoutExtension(modelPath) + ".png"));
            }
            catch (Exception ex)
            {
                GD.PushWarning($"item icon dump failed: {ex.Message}");
            }
        }
    }
}
