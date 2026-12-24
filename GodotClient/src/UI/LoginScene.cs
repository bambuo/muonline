// GodotClient/src/UI/LoginScene.cs
// Godot login scene: MU-style dark panel with gold trim. Connects to a
// ConnectServer through the ported S6 stack (MuNetworkClient), lists the
// returned game servers, and hands off to the game scene. A "play offline"
// path keeps the demo runnable without a local server.

using System;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using MuGodotClient.Net;

namespace MuGodotClient.UI
{
    public partial class LoginScene : Control
    {
        private LineEdit _userField;
        private LineEdit _passField;
        private LineEdit _hostField;
        private LineEdit _portField;
        private Button _connectButton;
        private Button _enterButton;
        private ItemList _serverList;
        private Label _status;
        private MuNetworkClient _client;
        private bool _transitioning;

        // Wire-protocol stub mode (MU_SPIKE_LOGIN_STUB=1): spins up the local
        // ConnectServer stub so the full list flow can be verified offline.
        private readonly bool _stubMode = OS.GetEnvironment("MU_SPIKE_LOGIN_STUB") == "1";

        // Unattended live demo (MU_SPIKE_AUTOLOGIN=1): fills the seeded test
        // account and walks the whole flow into the game scene.
        private readonly bool _autoLogin = OS.GetEnvironment("MU_SPIKE_AUTOLOGIN") == "1";

        public override async void _Ready()
        {
            // Entry scene: inject the engine-agnostic runtime before any
            // shared-library code (logging + main-thread marshalling) runs.
            Client.Main.CoreRuntime.AppLoggerFactory ??= Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance;
            Client.Main.CoreRuntime.ScheduleOnMainThread = action => Callable.From(action).CallDeferred();
            GameData.Configure();

            if (OS.GetEnvironment("MU_SPIKE_NET") == "1" || OS.GetEnvironment("MU_SPIKE_LIVE") == "1")
            {
                MuAudio.Init(this);
                await NetSmoke.RunAsync();
                return;
            }

            SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            BuildUi();

            if (_stubMode)
            {
                _ = NetSmoke.RunConnectServerStub(CancellationToken.None);
                // Give the stub listener a moment, then run the flow unattended.
                _ = Task.Delay(800).ContinueWith(_ => Callable.From(OnConnectPressed).CallDeferred());
            }
            else if (_autoLogin)
            {
                _userField.Text = OS.GetEnvironment("MU_LOGIN_USERNAME");
                _passField.Text = OS.GetEnvironment("MU_LOGIN_PASSWORD");
                if (_userField.Text.Length > 0)
                    OnConnectPressed();
            }
        }

        // Self-capture for visual verification (same env switch as the game scene).
        private double _captureTimer;
        private int _captures;
        private readonly bool _captureEnabled = OS.GetEnvironment("MU_SPIKE_CAPTURE") == "1"
            && OS.GetEnvironment("MU_SPIKE_AUTOLOGIN") != "1";

        public override void _Process(double delta)
        {
            if (!_captureEnabled || _captures >= 4)
                return;
            _captureTimer += delta;
            if (_captureTimer < 1.6)
                return;
            _captureTimer = 0;
            var img = GetViewport().GetTexture()?.GetImage();
            if (img == null)
            {
                _captures = 4;
                return;
            }
            img.SavePng($"/tmp/mu_migrate/login_{_captures}.png");
            _captures++;
            if (_captures == 4)
                GetTree().Quit();
        }

        public override void _ExitTree()
        {
            var client = _client;
            _client = null;
            _ = client?.DisposeAsync();
        }

        private void BuildUi()
        {
            // Deep backdrop with a subtle vertical wash.
            var backdrop = new ColorRect { Color = new Color(0.03f, 0.04f, 0.07f) };
            backdrop.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            AddChild(backdrop);

            var title = new Label
            {
                Text = "MU ONLINE",
                HorizontalAlignment = HorizontalAlignment.Center,
            };
            title.SetAnchorsAndOffsetsPreset(LayoutPreset.CenterTop);
            title.OffsetTop = 70;
            title.OffsetBottom = 130;
            title.OffsetLeft = -400;
            title.OffsetRight = 400;
            title.AddThemeFontSizeOverride("font_size", 54);
            title.AddThemeColorOverride("font_color", MuTheme.Gold);
            title.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.9f));
            AddChild(title);

            var subtitle = new Label
            {
                Text = "Godot Rebuild · Season 6",
                HorizontalAlignment = HorizontalAlignment.Center,
            };
            subtitle.SetAnchorsAndOffsetsPreset(LayoutPreset.CenterTop);
            subtitle.OffsetTop = 130;
            subtitle.OffsetBottom = 155;
            subtitle.OffsetLeft = -400;
            subtitle.OffsetRight = 400;
            subtitle.AddThemeFontSizeOverride("font_size", 16);
            subtitle.AddThemeColorOverride("font_color", new Color(0.8f, 0.8f, 0.85f, 0.8f));
            AddChild(subtitle);

            // Centered login card.
            var card = new PanelContainer();
            card.SetAnchorsAndOffsetsPreset(LayoutPreset.Center);
            card.OffsetLeft = -220;
            card.OffsetRight = 220;
            card.OffsetTop = -190;
            card.OffsetBottom = 210;
            card.AddThemeStyleboxOverride("panel", MuTheme.PanelStyle(6));
            AddChild(card);

            var box = new VBoxContainer
            {
                SizeFlagsHorizontal = Control.SizeFlags.Fill,
            };
            box.AddThemeConstantOverride("separation", 10);
            card.AddChild(box);

            box.AddChild(MakeCaption("ACCOUNT", MuTheme.Gold));

            _userField = new LineEdit { Text = "", PlaceholderText = "账号 username", MaxLength = 10 };
            MuTheme.StyleField(_userField);
            box.AddChild(_userField);

            _passField = new LineEdit { Text = "", PlaceholderText = "密码 password", Secret = true, MaxLength = 20 };
            MuTheme.StyleField(_passField);
            box.AddChild(_passField);

            box.AddChild(MakeCaption("CONNECT SERVER", MuTheme.Gold));

            string host = OS.GetEnvironment("MU_CONNECT_HOST");
            _hostField = new LineEdit { Text = string.IsNullOrWhiteSpace(host) ? "127.0.0.1" : host, PlaceholderText = "host" };
            MuTheme.StyleField(_hostField);
            box.AddChild(_hostField);

            string port = OS.GetEnvironment("MU_CONNECT_PORT");
            _portField = new LineEdit { Text = string.IsNullOrWhiteSpace(port) ? "44405" : port, PlaceholderText = "port" };
            MuTheme.StyleField(_portField);
            box.AddChild(_portField);

            _connectButton = new Button { Text = "连接服务器" };
            MuTheme.StyleButton(_connectButton);
            _connectButton.Pressed += OnConnectPressed;
            box.AddChild(_connectButton);

            box.AddChild(MakeCaption("GAME SERVERS", MuTheme.Gold));

            _serverList = new ItemList
            {
                CustomMinimumSize = new Vector2(0, 110),
                SelectMode = ItemList.SelectModeEnum.Single,
            };
            MuTheme.StyleList(_serverList);
            _serverList.AddThemeColorOverride("selected_color", new Color(1.0f, 0.88f, 0.55f));
            _serverList.AddThemeColorOverride("selected_font_color", MuTheme.Gold);
            _serverList.ItemSelected += _ => { _enterButton.Disabled = false; };
            box.AddChild(_serverList);

            _enterButton = new Button { Text = "进入游戏", Disabled = true };
            MuTheme.StyleButton(_enterButton);
            _enterButton.Pressed += OnEnterPressed;
            box.AddChild(_enterButton);

            var offline = new Button { Text = "离线演示（无需服务器）" };
            MuTheme.StyleButton(offline);
            offline.Pressed += () =>
            {
                if (_transitioning)
                    return;
                GameSession.Reset();
                GetTree().ChangeSceneToFile("res://scenes/select_character.tscn");
            };
            box.AddChild(offline);

            _status = new Label { Text = _stubMode ? "stub mode: 本地桩已启动" : "等待连接" };
            _status.AddThemeFontSizeOverride("font_size", 13);
            _status.AddThemeColorOverride("font_color", new Color(0.85f, 0.85f, 0.9f, 0.9f));
            box.AddChild(_status);
        }

        private async void OnConnectPressed()
        {
            if (!IsInsideTree() || _transitioning || _connectButton.Disabled)
                return;

            string host = string.IsNullOrWhiteSpace(_hostField.Text) ? "127.0.0.1" : _hostField.Text.Trim();
            if (!int.TryParse(_portField.Text.Trim(), out int port) || port is < 1 or > 65535)
            {
                _status.Text = "请输入 1 到 65535 之间的端口";
                return;
            }

            _connectButton.Disabled = true;
            _status.Text = "连接中…";
            _serverList.Clear();
            _enterButton.Disabled = true;

            var previousClient = _client;
            var client = new MuNetworkClient();
            _client = client;
            client.ServerListReceived += entries =>
                Callable.From(() =>
                {
                    if (_client == client)
                        FillServerList(entries);
                }).CallDeferred();

            try
            {
                if (previousClient != null)
                    await previousClient.DisposeAsync();
                bool ok = await client.ConnectConnectServerAsync(host, port);
                if (_client == client && !ok)
                    _status.Text = $"无法连接 {host}:{port}，可重试或进入离线演示";
            }
            catch (Exception ex)
            {
                if (_client == client)
                    _status.Text = $"连接服务器失败：{ex.Message}";
            }
            finally
            {
                if (_client == client)
                    _connectButton.Disabled = false;
                else
                    await client.DisposeAsync();
            }
        }

        private async void OnEnterPressed()
        {
            if (!IsInsideTree() || _transitioning)
                return;
            int[] selected = _serverList.GetSelectedItems();
            if (selected.Length == 0 || _client is not { ConnectionManager.IsConnected: true } client)
                return;

            // Resolve the game-server endpoint via the ConnectServer
            // (ConnectionInfo handshake) before handing off to the roster.
            var entry = _lastServers[selected[0]];
            string username = _userField.Text.Trim();
            if (username.Length == 0)
            {
                _status.Text = "请先输入账号（OpenMU 默认账号见服务端配置）";
                return;
            }
            _transitioning = true;
            _client = null;
            _connectButton.Disabled = _enterButton.Disabled = true;
            GameSession.BindClient(client, entry.ServerId);
            GameSession.Username = username;
            GameSession.Password = _passField.Text;

            try
            {
                _status.Text = $"正在解析 Server {entry.ServerId} 的网关地址…";
                await client.RequestGameServerConnectionAsync(entry.ServerId);
                if (IsInstanceValid(this) && IsInsideTree()
                    && GetTree().ChangeSceneToFile("res://scenes/select_character.tscn") == Error.Ok)
                    return;
                GameSession.Reset();
            }
            catch (Exception ex)
            {
                GameSession.Reset();
                if (IsInstanceValid(this) && IsInsideTree())
                    _status.Text = $"无法进入选角：{ex.Message}";
            }
            if (IsInstanceValid(this) && IsInsideTree())
            {
                _transitioning = false;
                _connectButton.Disabled = false;
                _serverList.Clear();
            }
        }

        private System.Collections.Generic.IReadOnlyList<ServerEntry> _lastServers
            = System.Array.Empty<ServerEntry>();

        private void FillServerList(System.Collections.Generic.IReadOnlyList<ServerEntry> entries)
        {
            _serverList.Clear();
            _lastServers = entries;
            foreach (var entry in entries)
                _serverList.AddItem($"Server {entry.ServerId}   —   负载 {entry.LoadPercentage}%");
            _status.Text = $"已获取 {entries.Count} 台游戏服务器";

            if (_autoLogin && entries.Count > 0)
            {
                _serverList.Select(0);
                _enterButton.Disabled = false;
                _ = Task.Delay(500).ContinueWith(_ => Callable.From(OnEnterPressed).CallDeferred());
            }
        }

        private static Label MakeCaption(string text, Color tint)
        {
            var label = new Label { Text = text };
            label.AddThemeFontSizeOverride("font_size", 12);
            label.AddThemeColorOverride("font_color", tint);
            return label;
        }
    }
}
