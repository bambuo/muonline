// GodotClient/src/UI/SelectCharacterScene.cs
// Godot character-selection scene: MU-style golden-trim cards for the roster,
// driven by the engine-agnostic CharacterSelectionState + DoubleClickDetector
// from Client.Core. Single click selects, double click (or the button) enters
// the world. Online flow: wait for the ConnectServer's connection-info answer,
// connect to the GameServer (encrypted pipeline), send the XOR3-credential
// login, then fill the roster from the real CharacterList packet. Offline
// demo keeps a sample roster when the player skipped the server flow.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MuGodotClient.Net;
using CharacterClassNumber = MUnique.OpenMU.Network.Packets.CharacterClassNumber;
using MUnique.OpenMU.Network.Packets.ServerToClient;

namespace MuGodotClient.UI
{
    public partial class SelectCharacterScene : Control
    {
        private readonly Client.Main.Scenes.SelectCharacter.CharacterSelectionState _state = new();
        private readonly Client.Main.Scenes.SelectCharacter.DoubleClickDetector _doubleClick = new();

        private HBoxContainer _roster;
        private Button _enterButton;
        private Label _status;
        private readonly List<PanelContainer> _cards = new();

        // Online login handshake (socket-thread events land in these TCSes).
        private TaskCompletionSource<LoginResponse.LoginResult> _loginTcs;
        private TaskCompletionSource<IReadOnlyList<RosterEntry>> _rosterTcs;
        private IReadOnlyList<RosterEntry> _onlineRoster;
        private string _dataRoot;
        private bool _onlineReady;
        private bool _enteringWorld;
        private bool _offline;

        public override void _Ready()
        {
            // Entry scene: inject the engine-agnostic runtime (the login scene
            // usually did it already; keep it idempotent for direct starts).
            Client.Main.CoreRuntime.AppLoggerFactory ??= Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance;
            Client.Main.CoreRuntime.ScheduleOnMainThread = action => Callable.From(action).CallDeferred();
            _dataRoot = GameData.Configure();

            SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            BuildUi();

            _offline = GameSession.Client == null;
            if (!_offline)
                _ = RunOnlineLoginAsync();
            else
            {
                LoadDemoRoster();
                _status.Text = "离线演示模式 · 示例角色";
            }
        }

        // ───────────────────── online handshake ─────────────────────

        private async Task RunOnlineLoginAsync()
        {
            var client = GameSession.Client;
            void SetStatus(string text)
            {
                if (IsInstanceValid(this) && IsInsideTree())
                    _status.Text = text;
            }
            void ReceiveLogin(LoginResponse.LoginResult result) => _loginTcs?.TrySetResult(result);
            void ReceiveRoster(IReadOnlyList<RosterEntry> roster) => _rosterTcs?.TrySetResult(roster);

            client.LoginResultReceived += ReceiveLogin;
            client.CharacterListReceived += ReceiveRoster;

            try
            {
                SetStatus($"服务器 {GameSession.SelectedServerId} · 正在解析网关地址…");
                if (!await GameSession.WaitForGameServerInfoAsync(5000))
                {
                    SetStatus("网关地址解析失败（ConnectServer 未应答）· 可返回登录重试");
                    return;
                }

                SetStatus($"正在连接 GameServer {GameSession.GameServerHost}:{GameSession.GameServerPort}…");
                if (!await client.ConnectGameServerAsync(GameSession.GameServerHost, GameSession.GameServerPort))
                {
                    SetStatus("无法连接 GameServer · 可返回登录重试");
                    return;
                }

                if (GameSession.Client != client)
                {
                    await client.DisposeAsync();
                    return;
                }

                SetStatus($"正在登录账号 {GameSession.Username}…");
                _loginTcs = new TaskCompletionSource<LoginResponse.LoginResult>(TaskCreationOptions.RunContinuationsAsynchronously);
                string password = GameSession.Password;
                GameSession.Password = string.Empty;
                await client.SendGameServerLoginAsync(GameSession.Username, password);
                var loginDone = await Task.WhenAny(_loginTcs.Task, Task.Delay(8000));
                if (loginDone != _loginTcs.Task)
                {
                    SetStatus("登录超时（GameServer 未应答）");
                    return;
                }
                if (_loginTcs.Task.Result != LoginResponse.LoginResult.Okay)
                {
                    SetStatus($"登录失败：{LoginFailText(_loginTcs.Task.Result)}");
                    return;
                }

                SetStatus("登录成功 · 正在获取角色列表…");
                _rosterTcs = new TaskCompletionSource<IReadOnlyList<RosterEntry>>(TaskCreationOptions.RunContinuationsAsynchronously);
                await client.RequestCharacterListAsync();
                var rosterDone = await Task.WhenAny(_rosterTcs.Task, Task.Delay(8000));
                if (rosterDone != _rosterTcs.Task)
                {
                    SetStatus("角色列表获取超时");
                    return;
                }

                _onlineReady = true;
                var entries = _rosterTcs.Task.Result;
                if (!IsInstanceValid(this) || !IsInsideTree())
                    return;
                ApplyRoster(entries);
                SetStatus(entries.Count > 0
                    ? $"已接收 {entries.Count} 个角色（双击直接进入）"
                    : "账号下没有角色 · 请先在服务端创建");
            }
            catch (Exception ex)
            {
                SetStatus($"在线流程异常：{ex.Message}");
            }
            finally
            {
                client.LoginResultReceived -= ReceiveLogin;
                client.CharacterListReceived -= ReceiveRoster;
                if (!_onlineReady && GameSession.Client == client)
                    GameSession.Reset();
            }
        }

        private void ApplyRoster(IReadOnlyList<RosterEntry> roster)
        {
            _onlineRoster = roster;
            var entries = new List<Client.Main.Scenes.SelectCharacter.CharacterListEntry>(roster.Count);
            foreach (var entry in roster)
                entries.Add(new Client.Main.Scenes.SelectCharacter.CharacterListEntry(
                    entry.Name, entry.Class, entry.Level, entry.Appearance));
            _state.Reset(entries);
            RebuildCards();

            // Unattended live demo: pick the first character and enter.
            if (OS.GetEnvironment("MU_SPIKE_AUTOLOGIN") == "1" && entries.Count > 0)
            {
                _state.TryActivate(0, out _);
                RefreshHighlights();
                Callable.From(EnterWorld).CallDeferred();
            }
        }

        private static string LoginFailText(LoginResponse.LoginResult result) => result switch
        {
            LoginResponse.LoginResult.AccountInvalid => "账号不存在",
            LoginResponse.LoginResult.InvalidPassword => "密码错误",
            LoginResponse.LoginResult.AccountBlocked => "账号被封禁",
            LoginResponse.LoginResult.AccountAlreadyConnected => "账号已在线",
            LoginResponse.LoginResult.ServerIsFull => "服务器已满",
            LoginResponse.LoginResult.WrongVersion => "客户端版本不符",
            _ => result.ToString(),
        };

        // ───────────────────── self-capture for review ─────────────────────

        private double _captureTimer;
        private int _captures;
        private readonly bool _captureEnabled = OS.GetEnvironment("MU_SPIKE_CAPTURE") == "1"
            && OS.GetEnvironment("MU_SPIKE_AUTOLOGIN") != "1";

        public override void _Process(double delta)
        {
            if (!_captureEnabled || _captures >= 3)
                return;
            _captureTimer += delta;
            if (_captureTimer < 1.6)
                return;
            _captureTimer = 0;
            var img = GetViewport().GetTexture()?.GetImage();
            if (img == null)
            {
                _captures = 3;
                return;
            }
            img.SavePng($"/tmp/mu_migrate/select_{_captures}.png");
            _captures++;
            if (_captures == 3)
                GetTree().Quit();
        }

        // ───────────────────── UI construction ─────────────────────

        private void BuildUi()
        {
            var backdrop = new ColorRect { Color = new Color(0.03f, 0.04f, 0.07f) };
            backdrop.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            AddChild(backdrop);

            var title = new Label
            {
                Text = "SELECT CHARACTER",
                HorizontalAlignment = HorizontalAlignment.Center,
            };
            title.SetAnchorsAndOffsetsPreset(LayoutPreset.CenterTop);
            title.OffsetTop = 56;
            title.OffsetBottom = 112;
            title.OffsetLeft = -500;
            title.OffsetRight = 500;
            title.AddThemeFontSizeOverride("font_size", 42);
            title.AddThemeColorOverride("font_color", MuTheme.Gold);
            title.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.9f));
            AddChild(title);

            // Roster strip: one card per character, MU selection frame look.
            _roster = new HBoxContainer();
            _roster.SetAnchorsAndOffsetsPreset(LayoutPreset.Center);
            _roster.OffsetTop = -110;
            _roster.OffsetBottom = 130;
            _roster.OffsetLeft = -430;
            _roster.OffsetRight = 430;
            _roster.AddThemeConstantOverride("separation", 18);
            _roster.Alignment = BoxContainer.AlignmentMode.Center;
            AddChild(_roster);

            // Bottom bar: back / create (placeholder) / enter world.
            var bar = new HBoxContainer();
            bar.SetAnchorsAndOffsetsPreset(LayoutPreset.BottomWide);
            bar.OffsetTop = -78;
            bar.OffsetBottom = -24;
            bar.OffsetLeft = 200;
            bar.OffsetRight = -200;
            bar.AddThemeConstantOverride("separation", 14);
            bar.Alignment = BoxContainer.AlignmentMode.Center;
            AddChild(bar);

            var back = new Button { Text = "返回登录", CustomMinimumSize = new Vector2(150, 0) };
            MuTheme.StyleButton(back);
            back.Pressed += () =>
            {
                GameSession.Reset();
                GetTree().ChangeSceneToFile("res://scenes/login.tscn");
            };
            bar.AddChild(back);

            var create = new Button { Text = "创建角色", CustomMinimumSize = new Vector2(150, 0), Disabled = true };
            MuTheme.StyleButton(create);
            bar.AddChild(create);

            _enterButton = new Button { Text = "进入世界", CustomMinimumSize = new Vector2(170, 0), Disabled = true };
            MuTheme.StyleButton(_enterButton);
            _enterButton.Pressed += EnterWorld;
            bar.AddChild(_enterButton);

            _status = new Label
            {
                Text = "请选择角色（双击直接进入）",
                HorizontalAlignment = HorizontalAlignment.Center,
            };
            _status.SetAnchorsAndOffsetsPreset(LayoutPreset.BottomWide);
            _status.OffsetTop = -22;
            _status.OffsetBottom = -4;
            _status.AddThemeFontSizeOverride("font_size", 13);
            _status.AddThemeColorOverride("font_color", new Color(0.85f, 0.85f, 0.9f, 0.9f));
            AddChild(_status);
        }

        private void LoadDemoRoster()
        {
            var entries = new List<Client.Main.Scenes.SelectCharacter.CharacterListEntry>
            {
                new("DarkKnight", CharacterClassNumber.DarkKnight, 285, []),
                new("FairyElf", CharacterClassNumber.FairyElf, 214, []),
                new("DarkWizard", CharacterClassNumber.DarkWizard, 178, []),
                new("MagicGladiator", CharacterClassNumber.MagicGladiator, 96, []),
            };
            _state.Reset(entries);
            RebuildCards();
        }

        private void RebuildCards()
        {
            foreach (var card in _cards)
                card.QueueFree();
            _cards.Clear();

            for (int i = 0; i < _state.Count; i++)
            {
                int index = i;
                var entry = _state.Entries[i];

                var card = new PanelContainer { CustomMinimumSize = new Vector2(190, 210) };
                card.AddThemeStyleboxOverride("panel", MuTheme.PanelStyle(6));
                card.MouseFilter = MouseFilterEnum.Stop;

                var box = new VBoxContainer();
                box.AddThemeConstantOverride("separation", 6);
                card.AddChild(box);

                var portrait = new Panel
                {
                    CustomMinimumSize = new Vector2(0, 110),
                };
                portrait.AddThemeStyleboxOverride("panel", new StyleBoxFlat
                {
                    BgColor = new Color(0.07f, 0.08f, 0.12f),
                    BorderColor = MuTheme.GoldDim,
                    BorderWidthTop = 1, BorderWidthBottom = 1,
                    BorderWidthLeft = 1, BorderWidthRight = 1,
                    CornerRadiusTopLeft = 4, CornerRadiusTopRight = 4,
                    CornerRadiusBottomLeft = 4, CornerRadiusBottomRight = 4,
                });
                var placeholder = new Label
                {
                    Text = ClassInitials(entry.Class),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                };
                placeholder.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                placeholder.AddThemeFontSizeOverride("font_size", 34);
                placeholder.AddThemeColorOverride("font_color", MuTheme.GoldDim);
                portrait.AddChild(placeholder);
                var preview = new CharacterPreview();
                portrait.AddChild(preview);
                preview.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                preview.Configure(entry, _dataRoot, placeholder);
                box.AddChild(portrait);

                var name = new Label
                {
                    Text = entry.Name,
                    HorizontalAlignment = HorizontalAlignment.Center,
                };
                name.AddThemeFontSizeOverride("font_size", 17);
                name.AddThemeColorOverride("font_color", Colors.White);
                box.AddChild(name);

                var meta = new Label
                {
                    Text = $"{ClassDisplayName(entry.Class)}  ·  Lv {entry.Level}",
                    HorizontalAlignment = HorizontalAlignment.Center,
                };
                meta.AddThemeFontSizeOverride("font_size", 13);
                meta.AddThemeColorOverride("font_color", new Color(0.75f, 0.75f, 0.8f));
                box.AddChild(meta);

                card.GuiInput += @event => OnCardGuiInput(@event, index, entry.Name);
                _roster.AddChild(card);
                _cards.Add(card);
            }
            RefreshHighlights();
        }

        private void OnCardGuiInput(InputEvent @event, int index, string name)
        {
            if (_enteringWorld || @event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
                return;

            if (_state.TryActivate(index, out _))
                RefreshHighlights();

            if (_doubleClick.RegisterClick(name))
                EnterWorld();
        }

        private void RefreshHighlights()
        {
            for (int i = 0; i < _cards.Count; i++)
            {
                var style = MuTheme.PanelStyle(6);
                if (i == _state.ActiveIndex)
                {
                    style.BorderColor = MuTheme.Gold;
                    style.BorderWidthTop = 2; style.BorderWidthBottom = 2;
                    style.BorderWidthLeft = 2; style.BorderWidthRight = 2;
                    style.BgColor = new Color(0.11f, 0.10f, 0.06f, 0.92f);
                }
                _cards[i].AddThemeStyleboxOverride("panel", style);
            }
            _enterButton.Disabled = _enteringWorld || (!_offline && !_onlineReady) || _state.ActiveIndex < 0;
            if (_state.ActiveEntry is { } active)
                _status.Text = $"已选择 {active.Name}（{ClassDisplayName(active.Class)} Lv {active.Level}）";
        }

        private async void EnterWorld()
        {
            if (!IsInsideTree() || _enteringWorld || _state.ActiveEntry is not { } entry)
                return;
            _enteringWorld = true;
            _enterButton.Disabled = true;

            try
            {
                if (!_offline)
                {
                    if (!_onlineReady || GameSession.Client is not { ConnectionManager.IsConnected: true } client)
                        throw new InvalidOperationException("GameServer 连接已断开");

                    _status.Text = $"正在进入世界（{entry.Name}）…";
                    GameSession.State.Name = entry.Name;
                    if (_onlineRoster != null)
                    {
                        foreach (var rosterEntry in _onlineRoster)
                        {
                            if (rosterEntry.Name != entry.Name)
                                continue;
                            GameSession.SelectCharacter(rosterEntry);
                            break;
                        }
                    }
                    await client.SendSelectCharacterAsync(entry.Name);
                    await GameSession.WaitForWorldAsync(TimeSpan.FromSeconds(8));
                    GD.Print($"Entering world with {entry.Name}");
                }

                if (IsInstanceValid(this) && IsInsideTree()
                    && GetTree().ChangeSceneToFile("res://scenes/main.tscn") != Error.Ok)
                    throw new InvalidOperationException("无法加载游戏场景");
            }
            catch (Exception ex)
            {
                if (!IsInstanceValid(this) || !IsInsideTree())
                    return;
                if (!_offline)
                {
                    _onlineReady = false;
                    GameSession.Reset();
                }
                _enteringWorld = false;
                RefreshHighlights();
                _status.Text = ex is TimeoutException
                    ? "进入世界超时，请返回登录后重试"
                    : $"进入世界失败：{ex.Message}";
            }
        }

        private static string ClassDisplayName(CharacterClassNumber @class) => @class switch
        {
            CharacterClassNumber.DarkKnight => "剑士",
            CharacterClassNumber.DarkWizard => "法师",
            CharacterClassNumber.FairyElf => "精灵",
            CharacterClassNumber.MagicGladiator => "魔剑士",
            CharacterClassNumber.DarkLord => "圣导师",
            CharacterClassNumber.Summoner => "召唤师",
            CharacterClassNumber.RageFighter => "格斗家",
            CharacterClassNumber.SoulMaster => "魔导师",
            CharacterClassNumber.BladeKnight => "骑士",
            CharacterClassNumber.MuseElf => "圣射手",
            _ => @class.ToString(),
        };

        private static string ClassInitials(CharacterClassNumber @class) => @class switch
        {
            CharacterClassNumber.DarkKnight => "DK",
            CharacterClassNumber.DarkWizard => "DW",
            CharacterClassNumber.FairyElf => "ELF",
            CharacterClassNumber.MagicGladiator => "MG",
            CharacterClassNumber.DarkLord => "DL",
            CharacterClassNumber.Summoner => "SUM",
            CharacterClassNumber.RageFighter => "RF",
            CharacterClassNumber.SoulMaster => "SM",
            CharacterClassNumber.BladeKnight => "BK",
            CharacterClassNumber.MuseElf => "ME",
            _ => "?",
        };
    }
}
