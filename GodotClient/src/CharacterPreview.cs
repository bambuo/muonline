using System;
using System.Threading.Tasks;
using Client.Main.Models;
using Client.Main.Scenes.SelectCharacter;
using Godot;
using MUnique.OpenMU.Network.Packets;

namespace MuGodotClient
{
    /// <summary>选角卡片中的独立 3D 角色预览。</summary>
    internal partial class CharacterPreview : SubViewportContainer
    {
        private CharacterListEntry _entry;
        private string _dataRoot;
        private Label _placeholder;
        private bool _configured;

        public CharacterPreview()
        {
            Stretch = true;
            StretchShrink = 1;
            MouseFilter = MouseFilterEnum.Ignore;
            Visible = false;
        }

        public void Configure(CharacterListEntry entry, string dataRoot, Label placeholder)
        {
            _entry = entry;
            _dataRoot = dataRoot;
            _placeholder = placeholder;
            _configured = true;
            _ = BuildAsync();
        }

        private async Task BuildAsync()
        {
            try
            {
                var viewport = new SubViewport
                {
                    Size = new Vector2I(320, 180),
                    OwnWorld3D = true,
                    TransparentBg = true,
                    RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
                    Msaa3D = Viewport.Msaa.Msaa2X,
                };
                AddChild(viewport);

                var stage = new Node3D { Name = "PreviewStage" };
                viewport.AddChild(stage);
                stage.AddChild(new WorldEnvironment
                {
                    Environment = new Godot.Environment
                    {
                        BackgroundMode = Godot.Environment.BGMode.Color,
                        BackgroundColor = new Color(0, 0, 0, 0),
                        AmbientLightSource = Godot.Environment.AmbientSource.Color,
                        AmbientLightColor = new Color(0.72f, 0.80f, 1f),
                        AmbientLightEnergy = 0.8f,
                        TonemapMode = Godot.Environment.ToneMapper.Filmic,
                    },
                });
                stage.AddChild(new DirectionalLight3D
                {
                    LightColor = new Color(1f, 0.91f, 0.77f),
                    LightEnergy = 1.55f,
                    ShadowEnabled = true,
                    Basis = Basis.LookingAt(new Vector3(0.45f, -1f, 0.35f).Normalized(), Vector3.Up),
                });
                stage.AddChild(new DirectionalLight3D
                {
                    LightColor = new Color(0.56f, 0.68f, 1f),
                    LightEnergy = 0.42f,
                    ShadowEnabled = false,
                    Basis = Basis.LookingAt(new Vector3(-0.55f, -0.35f, -0.8f).Normalized(), Vector3.Up),
                });

                var actor = new BmdCompositeCharacter
                {
                    Name = "PreviewActor",
                    DataRoot = _dataRoot,
                    ActionIndex = (int)PlayerAction.PlayerStopMale,
                    AnimationSpeed = 25f,
                    UsePlayerActionSpeeds = true,
                };
                stage.AddChild(actor);
                await PlayerAppearanceLoader.LoadAsync(actor, _dataRoot,
                    _entry.Appearance ?? Array.Empty<byte>(), _entry.Class);
                // 自动选角会很快离开选角场景，异步预览不能继续访问已释放节点。
                if (!IsInstanceValid(this) || !IsInsideTree())
                    return;
                actor.SealBounds();
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                if (!IsInstanceValid(this) || !IsInsideTree())
                    return;

                actor.Rotation = new Vector3(0, 0.12f, 0);
                var aabb = actor.GetAabb();
                Vector3 center = actor.FocusOffset;
                float fov = 32f;
                float radius = Mathf.Max(aabb.Size.Length() * 0.5f, 95f);
                float distance = radius / Mathf.Tan(Mathf.DegToRad(fov) * 0.5f) * 1.18f;
                var direction = new Vector3(0.52f, 0.25f, 0.95f).Normalized();
                var camera = new Camera3D
                {
                    Fov = fov,
                    Near = 1f,
                    Far = 3000f,
                    Current = true,
                    Position = center + direction * distance,
                };
                stage.AddChild(camera);
                camera.LookAt(center, Vector3.Up);

                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                if (!IsInstanceValid(this) || !IsInsideTree())
                    return;
                Visible = true;
                if (_placeholder != null && GodotObject.IsInstanceValid(_placeholder))
                    _placeholder.Visible = false;
            }
            catch (Exception ex)
            {
                GD.PushWarning($"角色 {_entry.Name} 的预览加载失败：{ex.Message}");
            }
        }
    }
}
