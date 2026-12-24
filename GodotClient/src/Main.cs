// GodotClient/src/Main.cs
// Game scene: MU-style composite character on Lorencia terrain.
// Static scene scaffolding (environment, sun, camera, HUD layer) lives in
// scenes/main.tscn so it is visible and tweakable in the Godot editor;
// this script loads raw client data and wires the runtime pieces.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Godot;
using CharacterClassNumber = MUnique.OpenMU.Network.Packets.CharacterClassNumber;

namespace MuGodotClient
{
    public partial class Main : Node3D
    {
        [Export]
        public string DataRootOverride { get; set; } = "";

        [Export]
        public int PlayerActionIndex { get; set; } =
            (int)Client.Main.Models.PlayerAction.PlayerStopSword; // 4: idle with sword

        private BmdCompositeCharacter _player;
        private Camera3D _camera;
        private DirectionalLight3D _sun;
        private UI.GameHud _hud;
        private UI.ChatBox _chat;
        private UI.InventoryWindow _inventory;
        private UI.SkillWindow _skills;
        private UI.ShopWindow _shop;
        private CombatEffects _effects;
        private ItemIconViewport _itemIconViewport;
        private ushort _boundSkill = 1;
        private bool _combatActionInProgress;
        private AStarGrid2D _navigation;
        private readonly List<Vector3> _mousePath = new();
        private int _mousePathIndex;
        private ushort? _selectedTargetId;
        private ushort? _pendingAttackTargetId;
        private readonly Dictionary<ushort, float> _pendingTargetHealth = new();
        private readonly Dictionary<ushort, (float Maximum, float Current)> _estimatedTargetHealth = new();
        private readonly HashSet<ushort> _dyingActors = new();
        private static readonly string[] HeroSwingSounds =
            ["eSwingWeapon1.wav", "eSwingWeapon2.wav", "eSwingLightSword.wav"];
        private static readonly string[] HeroHitSounds =
            ["eMeleeHit1.wav", "eMeleeHit2.wav", "eMeleeHit3.wav", "eMeleeHit4.wav", "eMeleeHit5.wav"];
        private Node3D _scopeRoot;
        private double _infoTimer;
        private bool _reframed;
        private int _reframedPartCount = -1;
        private TerrainSpike _terrain;

        // Shared game state from Client.Core: drives the HUD vitals; the network
        // layer will own these values once the OpenMU login flow is wired in.
        private Client.Main.Core.Client.CharacterState _state;
        private Client.Main.Core.Client.ScopeManager _scope;
        private bool _isOnline;

        // Scope entities (players + NPCs) rendered around the local player.
        private readonly System.Collections.Generic.Dictionary<ushort, BmdCompositeCharacter> _scopeActors = new();
        private double _scopeSyncTimer;
        private string _dataRoot;
        private readonly System.Collections.Generic.Dictionary<string, string> _npcAssetPaths =
            new(StringComparer.OrdinalIgnoreCase);
        private double _scopeDemoMoveAt = -1;
        private Vector2I _heroTile;
        private bool _worldLoaded;
        private bool _worldLoadRequested;
        private Task _worldLoader;
        private Task _worldResources;
        private ushort? _loadedMapId;
        private readonly Client.Main.Scenes.WorldChangeState _worldChange = new();
        private bool _leaving;
        private string _equipmentSignature = string.Empty;
        private bool _equipmentRefreshing;
        private bool _equipmentRefreshPending;
        private bool _heroAppearanceReady;

        // Camera follow state: fixed oblique direction, smooth position tracking.
        private float _cameraDistance = 900f;
        private float _defaultCameraDistance = 900f;
        // 默认直接采用最远镜头档位，进图即可看到更大的场景范围。
        private float _cameraZoom = MaximumCameraZoom;
        private Godot.Environment _worldEnvironment;
        private float _baseFogDensity;
        private bool _cameraInitialized;
        private readonly string _skillDemoSpec = OS.GetEnvironment("MU_SPIKE_SKILL_DEMO");
        private readonly float _skillDemoInterval = ReadEnvFloat("MU_SPIKE_SKILL_DEMO_INTERVAL", 1.55f);
        private readonly bool _combatDemoEnabled = OS.GetEnvironment("MU_SPIKE_COMBAT_DEMO") == "1";
        private double _combatDemoTimer = 0.8;
        private readonly bool _attackDemoEnabled = OS.GetEnvironment("MU_SPIKE_ATTACK_DEMO") == "1";
        private double _attackDemoTimer = 0.6;
        private ushort[] _skillDemoIds;
        private float _skillDemoTimer = 0.55f;
        private int _skillDemoIndex;

        public override async void _Ready()
        {
            // Initialize the shared engine-agnostic runtime (Client.Core) before
            // any shared-library code runs: logging + main-thread marshalling.
            Client.Main.CoreRuntime.AppLoggerFactory = Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance;
            Client.Main.CoreRuntime.ScheduleOnMainThread = action => Callable.From(action).CallDeferred();
            _isOnline = Net.GameSession.State != null;
            _state = Net.GameSession.State
                ?? new Client.Main.Core.Client.CharacterState(Client.Main.CoreRuntime.AppLoggerFactory);
            _scope = Net.GameSession.Scope
                ?? new Client.Main.Core.Client.ScopeManager(Client.Main.CoreRuntime.AppLoggerFactory, _state);
            _scopeRoot = new Node3D { Name = "ScopeActors" };
            AddChild(_scopeRoot);

            // Scene nodes come from main.tscn; only the exact light orientation
            // needs code (basis math is clearer than hand-baked tscn numbers).
            _camera = GetNode<Camera3D>("Camera3D");
            _sun = GetNode<DirectionalLight3D>("Sun");
            _sun.Basis = Basis.LookingAt(new Vector3(0.42f, -1f, 0.28f).Normalized(), Vector3.Up);
            _worldEnvironment = GetNode<WorldEnvironment>("WorldEnvironment").Environment;
            if (float.TryParse(OS.GetEnvironment("MU_SPIKE_ZOOM"), System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out float startupZoom))
                _cameraZoom = Mathf.Clamp(startupZoom, MinimumCameraZoom, MaximumCameraZoom);

            _hud = new UI.GameHud();
            GetNode<CanvasLayer>("HudLayer").AddChild(_hud);
            _effects = new CombatEffects { Name = "CombatEffects" };
            AddChild(_effects);

            // Audio: the original layout is Data/Music for the BGM and
            // Data/Sound for effects — both optional in this data set.
            MuAudio.Init(this);
            _itemIconViewport = new ItemIconViewport { Name = "ItemIconViewport" };
            AddChild(_itemIconViewport);

            // Chat log: server messages (0x0D) land here; the offline demo
            // seeds a couple of lines so the visuals can be reviewed too.
            _chat = new UI.ChatBox();
            GetNode<CanvasLayer>("HudLayer").AddChild(_chat);
            _chat.MessageSubmitted += OnChatSubmitted;
            Net.GameSession.ChatMessageReceived += OnChatMessage;

            // Inventory window: hidden until I is pressed (or the demo opens
            // it); server item lists (0xF3 0x10) refresh it live.
            _inventory = new UI.InventoryWindow { Visible = false };
            GetNode<CanvasLayer>("HudLayer").AddChild(_inventory);
            _inventory.ItemMoveRequested += OnInventoryItemMove;

            // Skill window: K toggles it; the server skill list (0xF3 0x11)
            // fills it, clicking a row binds it to the Q quick-slot.
            _skills = new UI.SkillWindow { Visible = false };
            GetNode<CanvasLayer>("HudLayer").AddChild(_skills);
            _skills.QuickSkillPicked += PickQuickSkill;
            Net.GameSession.SkillListReceived += _skills.SetSkills;
            _skills.SetSkills(Net.GameSession.Skills);

            // NPC shop window: wares come from 0x31, buying sends C3 0x32,
            // the Zen caption follows CharacterState.InventoryZen.
            _shop = new UI.ShopWindow { Visible = false };
            GetNode<CanvasLayer>("HudLayer").AddChild(_shop);
            _shop.BuyRequested += OnShopBuy;
            Net.GameSession.StoreListReceived += OnStoreList;
            if (OS.GetEnvironment("MU_SPIKE_HIDE_HUD") == "1")
            {
                _hud.Visible = false;
                _chat.Visible = false;
                _inventory.Visible = false;
                _skills.Visible = false;
                _shop.Visible = false;
            }
            Net.GameSession.InventoryReceived += OnInventoryReceived;
            Net.GameSession.InventoryZenChanged += RefreshZenCaption;
            Net.GameSession.ItemMoveConfirmed += RefreshInventory;
            Net.GameSession.HeroRelocated += OnHeroRelocated;
            Net.GameSession.MapChangeReceived += OnMapChangeReceived;
            Net.GameSession.SkillEffectReceived += OnSkillEffectReceived;
            Net.GameSession.HitEffectReceived += OnHitEffectReceived;
            Net.GameSession.EntityKilledReceived += OnEntityKilledReceived;
            Net.GameSession.BuffEffectReceived += OnBuffEffectReceived;
            Net.GameSession.LevelUpReceived += OnLevelUpReceived;
            Net.GameSession.ExperienceOrbReceived += OnExperienceOrbReceived;
            if (!_isOnline && OS.GetEnvironment("MU_SPIKE_SCOPE_DEMO") == "1")
            {
                _chat.AddMessage("欢迎来到 MU Godot 重建版", UI.ChatBox.MessageType.GoldenCenter);
                _chat.AddMessage("DemoKnight: 大家好，我是外观驱动的演示角色", UI.ChatBox.MessageType.BlueNormal);
            }

            // Protocol smoke test: S6 wire format inside the Godot runtime.
            // MU_SPIKE_LIVE runs the same entry against a real OpenMU server.
            if (OS.GetEnvironment("MU_SPIKE_NET") == "1" || OS.GetEnvironment("MU_SPIKE_LIVE") == "1")
            {
                await NetSmoke.RunAsync();
                return;
            }

            RequestWorldLoad();
        }

        private void RequestWorldLoad()
        {
            _worldLoaded = false;
            _worldLoadRequested = true;
            _worldChange.BeginChange(Client.Main.Core.Utilities.MapDatabase.GetMapName(_state.MapId));
            _hud.SetInfoText($"正在加载 {_worldChange.TargetWorldName}…");
            _chat.CloseInput();
            _shop.Hide();
            _scopeSyncTimer = 0;
            _infoTimer = 0;
            _player?.Hide();
            foreach (var actor in _scopeActors.Values)
            {
                actor.Hide();
                actor.QueueFree();
            }
            _scopeActors.Clear();
            _pendingTargetHealth.Clear();
            _estimatedTargetHealth.Clear();
            _dyingActors.Clear();

            if (_worldLoader == null || _worldLoader.IsCompleted)
                _worldLoader = LoadRequestedWorldsAsync();
        }

        private async Task LoadRequestedWorldsAsync()
        {
            while (_worldLoadRequested && IsInstanceValid(this) && IsInsideTree())
            {
                _worldLoadRequested = false;
                ushort mapId = _state.MapId;
                try
                {
                    _worldResources ??= InitializeWorldResourcesAsync();
                    await _worldResources;
                    if (!_worldLoadRequested && IsInstanceValid(this) && IsInsideTree())
                        await LoadWorldAsync(mapId);
                }
                catch (Exception ex)
                {
                    if (_worldLoadRequested || !IsInstanceValid(this) || !IsInsideTree())
                        continue;

                    _worldChange.Reset();
                    GD.PushError($"World {mapId} loading failed: {ex}");
                    _hud.SetInfoText($"地图加载失败 · {ex.Message} · Esc 返回登录");
                }
            }
        }

        private async Task InitializeWorldResourcesAsync()
        {
            string dataRoot = GameData.Configure(DataRootOverride);
            if (!Directory.Exists(dataRoot))
                throw new DirectoryNotFoundException($"找不到 Data，请设置 MU_DATA_ROOT ({dataRoot})");
            if (!File.Exists(Path.Combine(dataRoot, "Player", "player.bmd")))
                throw new FileNotFoundException($"缺少 Player/player.bmd ({dataRoot})");

            _dataRoot = dataRoot;
            await Client.Main.Core.Utilities.SkillDatabase.Initialize();
            await _effects.InitializeAsync(dataRoot);
            await UI.SkillIconAtlas.InitializeAsync(dataRoot);
            _skills.SetSkills(Net.GameSession.Skills);
            _inventory.DataRoot = dataRoot;
            _inventory.IconRenderer = _itemIconViewport;
            _shop.DataRoot = dataRoot;
            _shop.IconRenderer = _itemIconViewport;
            RefreshInventory();
            RefreshZenCaption();
            MuAudio.PlayBgm(Path.Combine(dataRoot, "Music", "main.mp3"));

            // Offline scope demo: feed two sample entities through the exact
            // same scope→actor path the server packets use, so the rendering
            // can be visually verified without a live OpenMU connection.
            // MU_SPIKE_SCOPE_MOVE adds a timed relocation that exercises the
            // walk interpolation (same code path as an incoming 0xD4).
            if (!_isOnline && OS.GetEnvironment("MU_SPIKE_SCOPE_DEMO") == "1")
            {
                // Keep the demo entities within a couple of tiles of the hero
                // (128,128) so they stay inside the fixed oblique camera view.
                _scope.AddOrUpdatePlayerInScope(0x8001, 0x8001, 130, 129, "DemoKnight");
                _scope.AddOrUpdateNpcInScope(0x8002, 0x8002, 126, 127, 1);
                // DemoKnight wears the Class02..06 set so the appearance-driven
                // parts are visibly distinct from the hero's Class01 armor.
                if (_scope.GetScopeObjectByMaskedId(0x8001) is Client.Main.Core.Models.PlayerScopeObject demo)
                {
                    var appearance = new byte[18];
                    appearance[0] = 1 << 3;
                    appearance[3] = (2 << 4) | 3;
                    appearance[4] = (4 << 4) | 5;
                    appearance[5] = (6 << 4) | (1 << 2); // boots + wing tier 1
                    appearance[1] = 0xFF; appearance[2] = 0xFF;
                    appearance[9] = 2;                     // wing type 2 -> Wing02
                    appearance[12] = 0xF1; appearance[13] = 0xF0; // + Dark Horse helper flag (bit 0)
                    // +7 glow level for helm/armor/pants/gloves/boots (3 bits each).
                    uint levels = 0;
                    for (int slot = 2; slot <= 6; slot++)
                        levels |= 3u << (slot * 3);
                    appearance[6] = (byte)(levels >> 16);
                    appearance[7] = (byte)(levels >> 8);
                    appearance[8] = (byte)levels;
                    appearance[10] = 0xF8;                 // Excellent on the five armor slots
                    demo.AppearanceData = appearance;
                }
                if (OS.GetEnvironment("MU_SPIKE_SCOPE_MOVE") == "1")
                    _scopeDemoMoveAt = 6.0;

                // Demo inventory: a sword, a helm, an armor and a potion, laid
                // out like the server item list would fill them.
                _state.AddOrUpdateInventoryItem(12, MakeDemoItem(0, 1));   // sword group 0 #1
                _state.AddOrUpdateInventoryItem(14, MakeDemoItem(7, 2));   // helm group 7 #2
                _state.AddOrUpdateInventoryItem(15, MakeDemoItem(8, 3));   // armor group 8 #3
                _state.AddOrUpdateInventoryItem(20, MakeDemoItem(14, 0));  // potion group 14
                if (OS.GetEnvironment("MU_SPIKE_ICON_GALLERY") == "1")
                {
                    // 图标联调用：覆盖武器、防具、翅膀、宝石、药水、卷轴等分组。
                    (byte Group, byte Number)[] gallery =
                    [
                        (0, 3), (1, 2), (2, 3), (3, 4), (4, 2), (5, 3), (6, 4),
                        (7, 4), (8, 5), (9, 2), (10, 3), (11, 4), (12, 3),
                        (13, 12), (14, 13), (14, 7), (14, 10), (15, 2),
                    ];
                    byte gallerySlot = 21;
                    foreach (var (group, number) in gallery)
                        _state.AddOrUpdateInventoryItem(gallerySlot++, MakeDemoItem(group, number));
                }
                _inventory.DataRoot = dataRoot;
                _inventory.Visible = true;
                _inventory.RefreshFrom(_state);

                // Demo skills: the classic knight trio, as the wire would
                // deliver them (quick-slot index, number, level).
                var demoSkills = new System.Collections.Generic.List<Net.GameSession.SkillListEntry>
                {
                    new(0, 19, 1),  // Falling Slash
                    new(1, 41, 0),  // Twisting Slash
                    new(2, 43, 2),  // Death Stab
                };
                _skills.Visible = true;
                _skills.SetSkills(demoSkills);
                _boundSkill = 41;
                _hud.SetQuickSkill(0, UI.SkillWindow.SkillDisplayName((byte)_boundSkill),
                    UI.SkillIconAtlas.GetIcon(_boundSkill));

                // Demo shop: a blacksmith's ware list as 0x31 would deliver
                // it, plus a starting Zen balance for the buy flow.
                _demoShopWares = new System.Collections.Generic.List<Net.GameSession.StoreItem>
                {
                    new(0, MakeDemoItem(0, 2)),   // Sword #2
                    new(1, MakeDemoItem(7, 3)),   // Helm #3
                    new(2, MakeDemoItem(14, 0)),  // Apple
                };
                _state.UpdateInventoryZen(12_345);
                _shop.SetWares(_demoShopWares);
                _shop.SetZen(_state.InventoryZen);
                _shop.Visible = true;
            }

            // Offline showcase equipment: a +13 Excellent sword, +9 Excellent
            // armor set, an Ancient helm and a wing so the material effects,
            // wing model and weapon trail can be reviewed without a live server.
            if (!_isOnline && OS.GetEnvironment("MU_SPIKE_EQUIP_DEMO") != "0")
                PopulateOfflineEquipment();

            // Local character defaults until the login flow delivers real data
            // (level-5 sword knight figures, matching the placeholder look).
            // Online mode skips them: the server's CharacterInformation packet
            // (F3 03) fills the state instead.
            if (!_isOnline)
            {
                _state.CurrentHealth = 112;
                _state.MaximumHealth = 156;
                _state.CurrentMana = 38;
                _state.MaximumMana = 52;
                _state.Experience = 28_900;
                _state.ExperienceForNextLevel = 83_400;
            }

            // Composite character (mirrors PlayerObject assembly): shared skeleton
            // player.bmd (60 bones / 380 actions) + body parts aligned by bone name
            // + weapons anchored on the hand bones.
            _player = new BmdCompositeCharacter
            {
                Name = "Hero",
                DataRoot = dataRoot,
                ActionIndex = PlayerActionIndex,
                AutoGroundSnap = true,
                AnimationSpeed = 25f,
                UsePlayerActionSpeeds = true,
                Visible = false,
            };
            AddChild(_player);

            await _player.LoadSkeletonAsync($"{dataRoot}/Player/player.bmd");
            await LoadHeroAppearanceAsync(_player, dataRoot);
            if (_equipmentRefreshPending && _isOnline)
            {
                _equipmentRefreshPending = false;
                RefreshHeroEquipmentIfChanged();
            }

            // All parts on: freeze the ground offset and framing center so
            // the animation never bobs the root/camera.
            _player.SealBounds();

            if (!IsInstanceValid(this) || !IsInsideTree())
                return;
            _player.SetGroundShadow(BuildBlobShadow());
        }

        private async Task LoadHeroAppearanceAsync(BmdCompositeCharacter actor, string dataRoot)
        {
            byte[] appearance = _isOnline
                ? Net.GameSession.SelectedAppearance
                : Array.Empty<byte>();
            var fallbackClass = _isOnline
                ? Net.GameSession.SelectedClass
                : CharacterClassNumber.DarkKnight;
            var inventory = _state.GetInventoryItems();
            bool rebuild = actor.PartCount > 0;
            int wingOverride = !_isOnline && int.TryParse(OS.GetEnvironment("MU_SPIKE_DEMO_WING_INDEX"), out int demoWing)
                ? demoWing
                : -1;
            int vehicleOverride = !_isOnline && int.TryParse(OS.GetEnvironment("MU_SPIKE_DEMO_MOUNT"), out int demoMount)
                ? demoMount
                : -1;
            var loaded = await PlayerAppearanceLoader.LoadAsync(actor, dataRoot, appearance, fallbackClass,
                inventory, fallbackWeapon: !_isOnline, clearExisting: rebuild, wingItemOverride: wingOverride,
                vehicleOverride: vehicleOverride);
            _equipmentSignature = BuildEquipmentSignature(inventory);
            _heroAppearanceReady = true;
            if (rebuild && IsInstanceValid(actor))
                actor.SealBounds();
            GD.Print($"hero appearance: class={loaded.CharacterClassNumber} set={loaded.SetNumber} parts={loaded.Parts} " +
                     $"weapon={loaded.Weapon} left={loaded.LeftHand} wings={loaded.Wings} " +
                     $"mount={loaded.VehicleIndex} follower={loaded.FollowerPet}");
        }

        private async Task LoadWorldAsync(ushort mapId)
        {
            int worldIndex = mapId + 1;
            bool firstWorld = !_loadedMapId.HasValue;
            GD.Print($"Loading World{worldIndex} ({(_isOnline ? "online" : "offline")})");
            if (_loadedMapId != mapId)
            {
                var terrain = new TerrainSpike { Name = $"World{worldIndex}" };
                try
                {
                    await terrain.LoadAsync(_dataRoot, worldIndex);
                    if (!_worldLoadRequested && IsInstanceValid(this) && IsInsideTree())
                        await WorldScenery.PopulateAsync(terrain, _dataRoot, worldIndex, _player);
                }
                catch
                {
                    terrain.Free();
                    throw;
                }

                if (_worldLoadRequested || !IsInstanceValid(this) || !IsInsideTree())
                {
                    terrain.Free();
                    return;
                }

                _terrain?.Hide();
                _terrain?.QueueFree();
                AddChild(terrain);
                _terrain = terrain;
                _loadedMapId = mapId;
                BuildNavigation();
            }

            byte heroX = _isOnline ? _state.PositionX : (byte)Math.Clamp(ReadEnvInt("MU_SPIKE_START_X", 128), 0, 255);
            byte heroY = _isOnline ? _state.PositionY : (byte)Math.Clamp(ReadEnvInt("MU_SPIKE_START_Y", 128), 0, 255);
            _player.SetHeightSampler(_terrain.SampleHeight);
            OnHeroRelocated(heroX, heroY, _isOnline ? _state.Direction : null);
            ApplyWorldLighting(mapId);

            // OpenMU may finish initial entry itself and send the hero as part of scope.
            // Later map changes clear scope and require an explicit ready packet.
            if (_isOnline && (!firstWorld || _scope.GetScopeObjectByMaskedId(_state.Id) == null))
            {
                var client = Net.GameSession.Client
                    ?? throw new InvalidOperationException("GameServer 连接已断开");
                await client.SendClientReadyAfterMapChangeAsync();
                if (_worldLoadRequested || !IsInstanceValid(this) || !IsInsideTree())
                    return;
            }

            _player.Show();
            _worldLoaded = true;
            _worldChange.CompleteChange();
            _infoTimer = 0.25;
            SyncScopeActors();
            GD.Print($"World{worldIndex} ready at ({heroX},{heroY}) ({(_isOnline ? "online" : "offline")})");

            // Ground-reference ruler for visual debugging (MU_SPIKE_DEBUG_SNAP=1):
            // a translucent vertical bar rising from the terrain next to the
            // hero — the mesh bottom should sit exactly at its base.
            if (OS.GetEnvironment("MU_SPIKE_DEBUG_SNAP") == "1" && _terrain.GetNodeOrNull("GroundReference") == null)
            {
                float baseY = _terrain.SampleHeight((float)heroX, (float)heroY);
                var ruler = new MeshInstance3D
                {
                    Name = "GroundReference",
                    Mesh = new BoxMesh { Size = new Vector3(6f, 180f, 6f) },
                    MaterialOverride = new StandardMaterial3D
                    {
                        Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                        AlbedoColor = new Color(1f, 0.2f, 0.2f, 0.45f),
                        ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                    },
                    Position = new Vector3((heroX + 1) * TerrainSpike.TileSize, baseY + 90f, (heroY + 1) * TerrainSpike.TileSize),
                };
                _terrain.AddChild(ruler);
            }
        }

        private void ApplyWorldLighting(ushort mapId)
        {
            bool snow = mapId == 2;
            _worldEnvironment.AmbientLightSource = Godot.Environment.AmbientSource.Color;
            _worldEnvironment.AmbientLightColor = new Color(snow ? "#aebfe3" : "#d4deef");
            _worldEnvironment.AmbientLightEnergy = snow ? 0.64f : 0.40f;
            _worldEnvironment.FogLightColor = new Color(snow ? "#9eafc9" : "#b2a990");
            _baseFogDensity = snow ? 0.00018f : 0.00007f;
            UpdateFogForZoom();
            _sun.LightColor = new Color(snow ? "#dbeaff" : "#fff0db");
            _sun.LightEnergy = snow ? 1.08f : 1.25f;
        }

        private void BuildNavigation()
        {
            _mousePath.Clear();
            _mousePathIndex = 0;
            _pendingAttackTargetId = null;
            _effects?.ClearTarget();
            _navigation = new AStarGrid2D
            {
                Region = new Rect2I(0, 0, TerrainSpike.Size, TerrainSpike.Size),
                CellSize = Vector2.One,
                DiagonalMode = AStarGrid2D.DiagonalModeEnum.OnlyIfNoObstacles,
            };
            _navigation.Update();
            for (int y = 0; y < TerrainSpike.Size; y++)
            {
                for (int x = 0; x < TerrainSpike.Size; x++)
                    _navigation.SetPointSolid(new Vector2I(x, y), !_terrain.IsWalkable(x, y));
            }
        }

        private void UpdateFogForZoom()
        {
            if (_worldEnvironment == null)
                return;

            // Exponential fog accumulates along the longer view ray. Reduce
            // its density as the camera pulls back so maximum zoom stays clear.
            float scale = _cameraZoom > 1f ? 1f / (_cameraZoom * _cameraZoom) : 1f;
            _worldEnvironment.FogDensity = _baseFogDensity * scale;
        }

        public override void _ExitTree()
        {
            Net.GameSession.ChatMessageReceived -= OnChatMessage;
            Net.GameSession.SkillListReceived -= _skills.SetSkills;
            Net.GameSession.StoreListReceived -= OnStoreList;
            Net.GameSession.InventoryReceived -= OnInventoryReceived;
            Net.GameSession.InventoryZenChanged -= RefreshZenCaption;
            Net.GameSession.ItemMoveConfirmed -= RefreshInventory;
            Net.GameSession.HeroRelocated -= OnHeroRelocated;
            Net.GameSession.MapChangeReceived -= OnMapChangeReceived;
            Net.GameSession.SkillEffectReceived -= OnSkillEffectReceived;
            Net.GameSession.HitEffectReceived -= OnHitEffectReceived;
            Net.GameSession.EntityKilledReceived -= OnEntityKilledReceived;
            Net.GameSession.BuffEffectReceived -= OnBuffEffectReceived;
            Net.GameSession.LevelUpReceived -= OnLevelUpReceived;
            Net.GameSession.ExperienceOrbReceived -= OnExperienceOrbReceived;
            if (_isOnline)
                Net.GameSession.Reset();
        }

        private void OnStoreList(System.Collections.Generic.IReadOnlyList<Net.GameSession.StoreItem> wares)
        {
            _shop.SetWares(wares);
            RefreshZenCaption();
            _shop.Visible = true;
        }

        private void OnInventoryReceived(int count)
        {
            RefreshInventory();
            RefreshZenCaption();
        }

        private void RefreshInventory()
        {
            if (_dataRoot != null)
                _inventory.RefreshFrom(_state);
            RefreshHeroEquipmentIfChanged();
        }

        private static string BuildEquipmentSignature(System.Collections.Generic.IReadOnlyDictionary<byte, byte[]> items)
        {
            var sb = new StringBuilder();
            for (byte slot = 0; slot <= 8; slot++)
            {
                sb.Append(slot).Append(':');
                if (items.TryGetValue(slot, out byte[] data) && data != null)
                    sb.Append(Convert.ToHexString(data));
                sb.Append('|');
            }
            return sb.ToString();
        }

        /// <summary>Re-applies equipped items/effects when the server updates equipment.</summary>
        private void RefreshHeroEquipmentIfChanged()
        {
            if (!_isOnline || _player == null || _dataRoot == null
                || !IsInstanceValid(_player) || !IsInsideTree())
                return;
            if (!_heroAppearanceReady)
            {
                _equipmentRefreshPending = true;
                return;
            }
            string signature = BuildEquipmentSignature(_state.GetInventoryItems());
            if (signature == _equipmentSignature)
                return;
            if (_equipmentRefreshing)
            {
                _equipmentRefreshPending = true;
                return;
            }
            _ = ReloadHeroEquipmentAsync();
        }

        private async Task ReloadHeroEquipmentAsync()
        {
            _equipmentRefreshing = true;
            try
            {
                _equipmentRefreshPending = false;
                await LoadHeroAppearanceAsync(_player, _dataRoot);
            }
            catch (Exception ex)
            {
                GD.PushWarning($"hero equipment refresh failed: {ex.Message}");
            }
            finally
            {
                _equipmentRefreshing = false;
                if (_equipmentRefreshPending && IsInstanceValid(_player) && IsInsideTree())
                {
                    _equipmentRefreshPending = false;
                    RefreshHeroEquipmentIfChanged();
                }
            }
        }

        private void OnHeroRelocated(byte x, byte y, byte? direction)
        {
            _heroTile = new Vector2I(x, y);
            if (direction == null && (_moving || _mousePath.Count > 0 || _pendingAttackTargetId != null))
                return;
            if (_player != null)
            {
                PlaceActor(_player, x, y);
                StopMoving();
                if (direction is { } facing)
                    _player.Rotation = new Vector3(0, (1 - (facing & 7)) * Mathf.Pi / 4f, 0);
                _player.SnapToTerrain();
                ReframeCamera();
            }
        }

        /// <summary>
        /// Keeps Godot actors in sync with the shared ScopeManager: spawns a
        /// BMD actor for every player/NPC that appears in scope, moves the
        /// existing ones and removes the ones that left. Runs on the main
        /// thread only (polled from _Process).
        /// </summary>
        private void SyncScopeActors()
        {
            if (_scope == null || _terrain == null || _dataRoot == null || _player == null)
                return;

            var desired = new System.Collections.Generic.Dictionary<ushort, (byte x, byte y, ushort npcType, bool isPlayer, ReadOnlyMemory<byte> appearance)>();
            foreach (var obj in _scope.GetScopeItems(Client.Main.Core.Models.ScopeObjectType.Player).Cast<Client.Main.Core.Models.PlayerScopeObject>())
            {
                if (obj.Id == _state.Id)
                    continue; // the hero is rendered locally already
                desired[obj.Id] = (obj.PositionX, obj.PositionY, (ushort)0, true, obj.AppearanceData);
            }
            foreach (var obj in _scope.GetScopeItems(Client.Main.Core.Models.ScopeObjectType.Npc).Cast<Client.Main.Core.Models.NpcScopeObject>())
                desired[obj.Id] = (obj.PositionX, obj.PositionY, obj.TypeNumber, false, ReadOnlyMemory<byte>.Empty);

            // Remove actors whose objects left the scope.
            foreach (var id in _scopeActors.Keys
                         .Where(id => !desired.ContainsKey(id) && !_dyingActors.Contains(id)).ToList())
            {
                var leavingActor = _scopeActors[id];
                PreserveHealthBar(leavingActor);
                leavingActor.QueueFree();
                _scopeActors.Remove(id);
                _pendingTargetHealth.Remove(id);
                _estimatedTargetHealth.Remove(id);
                GD.Print($"scope: actor {id:X4} removed");
            }

            foreach (var (id, info) in desired)
            {
                if (_dyingActors.Contains(id))
                    continue;
                if (_scopeActors.TryGetValue(id, out var actor))
                {
                    // Logical position changed → glide there instead of snapping
                    // (the hero-facing/walk-action switch lives in the actor).
                    var target = new Vector3(info.x * TerrainSpike.TileSize, 0, info.y * TerrainSpike.TileSize);
                    var flatDelta = new Vector2(actor.Position.X - target.X, actor.Position.Z - target.Z);
                    if (flatDelta.Length() > 40f) // ~0.4 tile
                    {
                        var walkTarget = new Vector3(target.X, actor.Position.Y, target.Z);
                        actor.BeginMoveTo(walkTarget,
                            actor.WalkActionIndex, actor.IdleActionIndex);
                    }
                }
                else
                {
                    _ = SpawnScopeActorAsync(id, info.isPlayer, info.x, info.y, info.npcType, info.appearance);
                }
            }
        }

        private async System.Threading.Tasks.Task SpawnScopeActorAsync(ushort id, bool isPlayer, byte x, byte y, ushort npcType,
            ReadOnlyMemory<byte> appearance = default)
        {
            var actor = new BmdCompositeCharacter
            {
                DataRoot = _dataRoot,
                ActionIndex = isPlayer ? PlayerActionIndex : NpcIdleAction,
                AutoGroundSnap = true,
                AnimationSpeed = isPlayer ? 25f : 6f,
                UsePlayerActionSpeeds = isPlayer,
                IdleActionIndex = isPlayer ? ActionIdleSword : NpcIdleAction,
                WalkActionIndex = isPlayer ? ActionWalkSword : NpcWalkAction,
            };
            PlaceActor(actor, x, y);
            actor.SetHeightSampler(_terrain.SampleHeight);
            _scopeActors.Add(id, actor);
            _scopeRoot.AddChild(actor);

            try
            {
                if (isPlayer)
                    await LoadScopePlayerAsync(actor, AppearanceDecoder.Decode(appearance.Span));
                else
                    await LoadScopeNpcAsync(actor, id, npcType);
            }
            catch (Exception ex)
            {
                GD.PushWarning($"Could not load scope actor {id:X4}: {ex.Message}");
                return;
            }

            if (!IsInstanceValid(actor) || actor.IsQueuedForDeletion())
                return;
            actor.SealBounds();
            actor.SetGroundShadow(BuildBlobShadow());
            if (_pendingTargetHealth.TryGetValue(id, out float healthFraction))
                AttachMonsterHealthBar(id, actor, healthFraction);
            GD.Print($"scope: actor {id:X4} spawned ({(isPlayer ? "player" : $"npc {npcType}")}) at ({x},{y})");
        }

        private async Task LoadScopeNpcAsync(BmdCompositeCharacter actor, ushort id, ushort npcType)
        {
            var definition = NpcModelCatalog.Resolve(npcType);
            if (definition == null)
            {
                string monster = MonsterModelCatalog.TryResolve(npcType, out string monsterName, out string relativePath)
                    ? ResolveNpcAsset(relativePath)
                    : null;
                if (monster == null)
                    monster = ResolveMonsterModel(npcType);
                if (monster == null)
                    return;
                actor.ActionIndex = NpcIdleAction;
                actor.IdleActionIndex = NpcIdleAction;
                actor.WalkActionIndex = NpcWalkAction;
                actor.AnimationSpeed = 6f;
                actor.UsePlayerActionSpeeds = false;
                await actor.LoadSkeletonAsync(monster);
                await actor.AddPartAsync(BmdCompositeCharacter.PartSlot.Body, monster);
                GD.Print($"scope: npc {id:X4} type={npcType} uses {monsterName ?? Path.GetFileName(monster)} ({Path.GetFileName(monster)})");
                return;
            }

            var resolvedParts = new System.Collections.Generic.List<(BmdCompositeCharacter.PartSlot Slot, string Path)>();
            foreach (var part in definition.Parts)
            {
                string path = ResolveNpcAsset(part.Path);
                if (path == null)
                {
                    GD.PushWarning($"NPC {definition.Name} ({npcType}) is missing optional part {part.Path}");
                    continue;
                }
                resolvedParts.Add((part.Slot, path));
            }

            string skeleton = ResolveNpcAsset(definition.SkeletonPath);
            if (skeleton == null || (definition.Parts.Length > 0 && resolvedParts.Count == 0))
            {
                // 自定义 NPC 编号可能指向本地素材包中缺失的内容，
                // 此时使用完整居民模型替代骷髅。
                definition = NpcVisualDefinition.Single("Citizen fallback", "NPC/NpcClerk.bmd");
                skeleton = ResolveNpcAsset(definition.SkeletonPath);
                resolvedParts.Clear();
            }
            if (skeleton == null)
                return;

            actor.ActionIndex = definition.IdleAction;
            actor.IdleActionIndex = definition.IdleAction;
            actor.WalkActionIndex = definition.WalkAction;
            await actor.LoadSkeletonAsync(skeleton);
            if (resolvedParts.Count == 0)
            {
                await actor.AddPartAsync(BmdCompositeCharacter.PartSlot.Body, skeleton);
                GD.Print($"scope: npc {id:X4} type={npcType} uses {definition.Name} ({Path.GetFileName(skeleton)})");
                return;
            }

            foreach (var (slot, path) in resolvedParts)
                await actor.AddPartAsync(slot, path);
            GD.Print($"scope: npc {id:X4} type={npcType} uses {definition.Name} ({Path.GetFileName(skeleton)}, {resolvedParts.Count} parts)");
        }

        private string ResolveNpcAsset(string relativePath)
        {
            if (_npcAssetPaths.TryGetValue(relativePath, out string cached))
                return cached;

            string current = _dataRoot;
            foreach (string segment in relativePath.Split('/'))
            {
                if (!Directory.Exists(current))
                {
                    current = null;
                    break;
                }
                current = Directory.EnumerateFileSystemEntries(current).FirstOrDefault(entry =>
                    string.Equals(Path.GetFileName(entry), segment, StringComparison.OrdinalIgnoreCase));
                if (current == null)
                    break;
            }
            _npcAssetPaths[relativePath] = current;
            return current;
        }

        private async Task LoadScopePlayerAsync(BmdCompositeCharacter actor, DecodedAppearance look)
        {
            var fallbackClass = look.CharacterClassNumber >= 0
                ? (CharacterClassNumber)look.CharacterClassNumber
                : CharacterClassNumber.DarkKnight;
            await PlayerAppearanceLoader.LoadDecodedAsync(actor, _dataRoot, look, fallbackClass);
        }

        /// <summary>把非 NPC 编号的怪物类型映射到模型文件。</summary>
        private string ResolveMonsterModel(ushort npcType)
        {
            var name = Client.Main.Core.Utilities.NpcDatabase.GetNpcName(npcType);
            if (!string.IsNullOrEmpty(name) && !name.StartsWith("Unknown"))
            {
                var candidate = $"{_dataRoot}/Monster/{name.ToLowerInvariant().Replace(' ', '_')}.bmd";
                if (System.IO.File.Exists(candidate))
                    return candidate;
            }
            // Biped skeleton reads clearly as "standing"; Monster01 is a
            // four-legged crawler whose idle pose looks like lying down.
            var fallback = $"{_dataRoot}/Monster/DarkSkeletonWarrior.bmd";
            if (File.Exists(fallback))
                return fallback;
            fallback = $"{_dataRoot}/Monster/Monster01.bmd";
            return File.Exists(fallback) ? fallback : null;
        }

        private void PlaceActor(BmdCompositeCharacter actor, byte x, byte y)
        {
            // Y comes from the actor's ground snapping; XZ from the tile.
            actor.Position = new Vector3(x * TerrainSpike.TileSize, actor.Position.Y, y * TerrainSpike.TileSize);
        }

        /// <summary>Server chat line (already marshalled to the main thread):
        /// renders it and blips a message sound when the file exists.</summary>
        private void OnChatMessage(byte type, string text)
        {
            if (GodotObject.IsInstanceValid(_chat))
                _chat.AddMessage(text, (UI.ChatBox.MessageType)Math.Min((int)type, 2));
            MuAudio.PlaySfx($"{_dataRoot}/Sound/Message.wav");
        }

        private async void OnChatSubmitted(string message)
        {
            if (!_worldLoaded || Net.GameSession.Client is not { } client)
                return;
            if (Encoding.UTF8.GetByteCount(message) > 200)
            {
                _chat.AddMessage("消息过长", UI.ChatBox.MessageType.GoldenCenter);
                return;
            }

            try
            {
                await client.SendPublicChatMessageAsync(_state.Name, message);
            }
            catch (Exception ex)
            {
                if (IsInstanceValid(this) && IsInsideTree())
                    _chat.AddMessage($"发送失败 · {ex.Message}", UI.ChatBox.MessageType.GoldenCenter);
            }
        }

        private void PickQuickSkill(Net.GameSession.SkillListEntry entry)
        {
            _boundSkill = entry.SkillNumber;
            _hud.SetQuickSkill(0, UI.SkillWindow.SkillDisplayName(entry.SkillNumber),
                UI.SkillIconAtlas.GetIcon(entry.SkillNumber));
            _chat.AddMessage($"已绑定技能：{UI.SkillWindow.SkillDisplayName(entry.SkillNumber)}（Q 施放）",
                UI.ChatBox.MessageType.GoldenCenter);
        }

        private async Task CastQuickSkillAsync(Vector3? aimPoint = null, ushort? forcedTargetId = null)
        {
            if (!_worldLoaded || _player == null || _combatActionInProgress)
                return;
            bool isArea = Client.Main.Core.Utilities.SkillDatabase.IsAreaSkill(_boundSkill);
            var target = forcedTargetId is { } forced ? FindTargetById(forced)
                : aimPoint == null ? FindNearestTarget(900f)
                : _selectedTargetId is { } selected ? FindTargetById(selected) : null;
            Vector3 targetPosition = aimPoint ?? target?.Position ?? FacingPoint(240f);
            if (target is { } aimedTarget && aimPoint == null)
                FaceToward(aimedTarget.Position);
            Vector3 origin = _player.GlobalPosition;
            _effects.PlaySkill(_boundSkill, origin, targetPosition, true);

            int animation = Client.Main.Core.Utilities.SkillDatabase.GetSkillAnimation(_boundSkill);
            _ = PlayTemporaryActionAsync(animation > 0 ? animation
                : (int)Client.Main.Models.PlayerAction.PlayerAttackSwordRight1, 0.68f);

            if (!_isOnline || Net.GameSession.Client is not { ConnectionManager.IsConnected: true } client)
                return;
            try
            {
                if (!isArea && target is { } hit)
                {
                    FaceToward(hit.Position);
                    await client.SendSkillRequestAsync(_boundSkill, hit.RawId);
                }
                else
                {
                    byte tileX = (byte)Mathf.Clamp(Mathf.FloorToInt(targetPosition.X / TerrainSpike.TileSize), 0, 255);
                    byte tileY = (byte)Mathf.Clamp(Mathf.FloorToInt(targetPosition.Z / TerrainSpike.TileSize), 0, 255);
                    await client.SendAreaSkillRequestAsync(_boundSkill, tileX, tileY, FacingDirection());
                }
            }
            catch (Exception ex)
            {
                _chat.AddMessage($"技能发送失败：{ex.Message}", UI.ChatBox.MessageType.GoldenCenter);
            }
        }

        private async Task BasicAttackAsync((ushort RawId, ushort MaskedId, Vector3 Position)? forced = null)
        {
            if (!_worldLoaded || _player == null || _combatActionInProgress)
                return;
            var target = forced ?? FindNearestTarget(380f);
            Vector3 hitPosition = target?.Position ?? FacingPoint(120f);
            if (target is { } hit)
                FaceToward(hit.Position);
            PlayHeroSwingSound();
            _effects.PlaySkill(1, _player.GlobalPosition, hitPosition, true);
            _ = PlayTemporaryActionAsync((int)Client.Main.Models.PlayerAction.PlayerAttackSwordRight1, 0.58f);

            if (!_isOnline || target is not { } targetObject
                || Net.GameSession.Client is not { ConnectionManager.IsConnected: true } client)
                return;
            try
            {
                await client.SendHitRequestAsync(targetObject.RawId, 1, FacingDirection());
            }
            catch (Exception ex)
            {
                _chat.AddMessage($"攻击发送失败：{ex.Message}", UI.ChatBox.MessageType.GoldenCenter);
            }
        }

        private async Task PlayTemporaryActionAsync(int actionIndex, float seconds)
        {
            if (_player != null && _player.IsRiding)
            {
                actionIndex = _player.RidingAttackAction;
                _player.PlayMountSkillAnimation(seconds);
            }
            _combatActionInProgress = true;
            _player.ActionIndex = actionIndex;
            await ToSignal(GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
            if (IsInstanceValid(this) && IsInstanceValid(_player))
            {
                if (!_moving && _player.ActionIndex == actionIndex)
                    _player.ActionIndex = HeroIdleAction;
                _combatActionInProgress = false;
            }
        }

        private (ushort RawId, ushort MaskedId, Vector3 Position)? FindNearestTarget(float maxDistance)
        {
            Vector3 hero = _player.GlobalPosition;
            (ushort RawId, ushort MaskedId, Vector3 Position)? nearest = null;
            float nearestDistance = maxDistance * maxDistance;
            foreach (var obj in _scope.GetScopeItems(Client.Main.Core.Models.ScopeObjectType.Npc)
                         .Concat<Client.Main.Core.Models.ScopeObject>(
                             _scope.GetScopeItems(Client.Main.Core.Models.ScopeObjectType.Player)))
            {
                if (obj.Id == _state.Id)
                    continue;
                Vector3 position = _scopeActors.TryGetValue(obj.Id, out var actor) && IsInstanceValid(actor)
                    ? actor.GlobalPosition
                    : new Vector3(obj.PositionX * TerrainSpike.TileSize,
                        _terrain.SampleHeight(obj.PositionX, obj.PositionY), obj.PositionY * TerrainSpike.TileSize);
                float distance = hero.DistanceSquaredTo(position);
                if (distance >= nearestDistance)
                    continue;
                nearestDistance = distance;
                nearest = (obj.RawId, obj.Id, position);
            }
            return nearest;
        }

        private (ushort RawId, ushort MaskedId, Vector3 Position)? FindTargetById(ushort maskedId)
        {
            if (_scope.GetScopeObjectByMaskedId(maskedId) is not { } obj)
                return null;
            Vector3 position = _scopeActors.TryGetValue(maskedId, out var actor) && IsInstanceValid(actor)
                ? actor.GlobalPosition
                : new Vector3(obj.PositionX * TerrainSpike.TileSize,
                    _terrain.SampleHeight(obj.PositionX, obj.PositionY), obj.PositionY * TerrainSpike.TileSize);
            return (obj.RawId, maskedId, position);
        }

        private Vector3 FacingPoint(float distance)
        {
            float angle = _player.Rotation.Y;
            return _player.GlobalPosition + new Vector3(Mathf.Sin(angle), 0, Mathf.Cos(angle)) * distance;
        }

        private byte FacingDirection()
        {
            float angle = Mathf.PosMod(_player.Rotation.Y, Mathf.Tau);
            return (byte)(Mathf.RoundToInt(angle / (Mathf.Pi * 0.25f)) & 7);
        }

        private void FaceToward(Vector3 target)
        {
            Vector3 direction = target - _player.GlobalPosition;
            if (direction.LengthSquared() < 1f)
                return;
            float heading = Mathf.Atan2(direction.X, direction.Z);
            _player.Rotation = new Vector3(0, Mathf.Snapped(heading, Mathf.Pi / 8f) + Mathf.Pi, 0);
        }

        private Vector3 EffectPosition(ushort id)
        {
            ushort masked = (ushort)(id & 0x7FFF);
            if (id == 0 || masked == _state.Id || masked == (_state.Id & 0x7FFF))
                return _player?.GlobalPosition ?? Vector3.Zero;
            if (_scopeActors.TryGetValue(masked, out var actor) && IsInstanceValid(actor))
                return actor.GlobalPosition;
            if (_scope.GetScopeObjectByMaskedId(masked) is { } obj)
                return new Vector3(obj.PositionX * TerrainSpike.TileSize,
                    _terrain.SampleHeight(obj.PositionX, obj.PositionY), obj.PositionY * TerrainSpike.TileSize);
            return _player?.GlobalPosition ?? Vector3.Zero;
        }

        private void OnSkillEffectReceived(Net.GameSession.SkillEffectEvent effect)
        {
            if (effect.CasterId == _state.Id || effect.CasterId == (_state.Id & 0x7FFF))
                return;
            Vector3 origin = EffectPosition(effect.CasterId);
            Vector3 target = effect.Area
                ? new Vector3((effect.TargetX + 0.5f) * TerrainSpike.TileSize,
                    _terrain.SampleHeight(effect.TargetX, effect.TargetY),
                    (effect.TargetY + 0.5f) * TerrainSpike.TileSize)
                : EffectPosition(effect.TargetId);
            _effects.PlaySkill(effect.SkillId, origin, target, false);
        }

        private void OnHitEffectReceived(Net.GameSession.HitEffectEvent effect)
        {
            Vector3 position = EffectPosition(effect.TargetId);
            _effects.PlayHit(position, effect.HealthDamage, effect.ShieldDamage,
                effect.DamageKind, effect.Double || effect.Triple);
            uint totalDamage = effect.HealthDamage + effect.ShieldDamage;
            UpdateMonsterHealthBar(effect.TargetId, effect.HealthFraction, totalDamage);
            if (totalDamage > 0)
                PlayHeroHitSound();
            if (_combatDemoEnabled)
                GD.Print($"combat demo: hit {effect.TargetId:X4} dmg={totalDamage} "
                    + $"hp={_pendingTargetHealth.GetValueOrDefault((ushort)(effect.TargetId & 0x7FFF), 0f):P0}");
        }

        private void OnEntityKilledReceived(Net.GameSession.EntityKilledEvent effect)
        {
            ushort masked = (ushort)(effect.KilledId & 0x7FFF);
            if (masked == _state.Id || masked == (_state.Id & 0x7FFF))
                return;
            if (!_scopeActors.TryGetValue(masked, out var actor) || !IsInstanceValid(actor))
                return;
            if (!_dyingActors.Add(masked))
                return;
            if (_selectedTargetId == masked)
            {
                _selectedTargetId = null;
                _effects?.ClearTarget();
            }
            if (_pendingAttackTargetId == masked)
                _pendingAttackTargetId = null;
            var bar = actor.GetNodeOrNull<MonsterHealthBar3D>("MonsterHealthBar");
            bar?.Dismiss(0.28f);
            int deathAction = actor.UsePlayerActionSpeeds
                ? (int)Client.Main.Models.PlayerAction.PlayerDie1
                : (int)Client.Main.Models.MonsterActionType.Die;
            actor.BeginDeath(deathAction, 1.25f);
            _ = FinishDeathAsync(masked, actor);
        }

        private async Task FinishDeathAsync(ushort maskedId, BmdCompositeCharacter actor)
        {
            await ToSignal(GetTree().CreateTimer(1.3), SceneTreeTimer.SignalName.Timeout);
            if (!IsInstanceValid(this))
                return;
            _dyingActors.Remove(maskedId);
            if (_scopeActors.TryGetValue(maskedId, out var current) && ReferenceEquals(current, actor))
            {
                _scopeActors.Remove(maskedId);
                _pendingTargetHealth.Remove(maskedId);
                _estimatedTargetHealth.Remove(maskedId);
            }
            if (IsInstanceValid(actor))
                actor.QueueFree();
            GD.Print($"scope: dead actor {maskedId:X4} removed");
        }

        private void PlayHeroSwingSound()
        {
            if (string.IsNullOrEmpty(_dataRoot))
                return;
            string file = HeroSwingSounds[Random.Shared.Next(HeroSwingSounds.Length)];
            MuAudio.PlaySfx(Path.Combine(_dataRoot, "Sound", file), -8f);
        }

        private void PlayHeroHitSound()
        {
            if (string.IsNullOrEmpty(_dataRoot))
                return;
            string file = HeroHitSounds[Random.Shared.Next(HeroHitSounds.Length)];
            MuAudio.PlaySfx(Path.Combine(_dataRoot, "Sound", file), -5f);
        }

        private void UpdateMonsterHealthBar(ushort targetId, float? serverFraction, uint damage)
        {
            ushort masked = (ushort)(targetId & 0x7FFF);
            if (masked == _state.Id || masked == (_state.Id & 0x7FFF))
                return;
            float fraction;
            if (serverFraction is { } exact)
            {
                fraction = Mathf.Clamp(exact, 0f, 1f);
                _estimatedTargetHealth[masked] = (1f, fraction);
            }
            else
            {
                if (!_estimatedTargetHealth.TryGetValue(masked, out var state))
                {
                    float maximum = MonsterHealthCatalog.Resolve(ResolveTargetType(masked));
                    if (maximum <= 0f)
                        maximum = Mathf.Clamp(damage * 5f, 300f, 100_000f);
                    state = (maximum, maximum);
                }
                state.Current = Mathf.Max(0f, state.Current - damage);
                _estimatedTargetHealth[masked] = state;
                fraction = Mathf.Clamp(state.Current / Mathf.Max(1f, state.Maximum), 0f, 1f);
            }
            _pendingTargetHealth[masked] = fraction;
            if (_scopeActors.TryGetValue(masked, out var actor)
                && IsInstanceValid(actor) && actor.IsInsideTree())
                AttachMonsterHealthBar(masked, actor, fraction);
        }

        private ushort ResolveTargetType(ushort maskedId)
        {
            return _scope.GetScopeObjectByMaskedId(maskedId) is Client.Main.Core.Models.NpcScopeObject npc
                ? npc.TypeNumber
                : (ushort)0;
        }

        private void PreserveHealthBar(BmdCompositeCharacter actor)
        {
            if (actor == null || !IsInstanceValid(actor) || _effects == null)
                return;
            var bar = actor.GetNodeOrNull<MonsterHealthBar3D>("MonsterHealthBar");
            if (bar == null)
                return;
            Vector3 worldPosition = bar.GlobalPosition;
            actor.RemoveChild(bar);
            _effects.AddChild(bar);
            bar.GlobalPosition = worldPosition;
        }

        private void AttachMonsterHealthBar(ushort maskedId, BmdCompositeCharacter actor, float fraction)
        {
            var bar = actor.GetNodeOrNull<MonsterHealthBar3D>("MonsterHealthBar");
            if (bar == null)
            {
                bar = new MonsterHealthBar3D
                {
                    Name = "MonsterHealthBar",
                    Position = new Vector3(0f, Mathf.Max(165f, actor.FocusOffset.Y + 88f), 0f),
                };
                actor.AddChild(bar);
            }
            bar.ShowHealth(ResolveTargetDisplayName(maskedId), fraction);
        }

        private string ResolveTargetDisplayName(ushort maskedId)
        {
            if (_scope.GetScopeObjectByMaskedId(maskedId) is Client.Main.Core.Models.PlayerScopeObject player)
                return string.IsNullOrWhiteSpace(player.Name) ? $"玩家 {maskedId:X4}" : player.Name;
            if (_scope.GetScopeObjectByMaskedId(maskedId) is Client.Main.Core.Models.NpcScopeObject npc)
            {
                if (!string.IsNullOrWhiteSpace(npc.Name))
                    return npc.Name;
                string databaseName = Client.Main.Core.Utilities.NpcDatabase.GetNpcName(npc.TypeNumber);
                if (!string.IsNullOrWhiteSpace(databaseName)
                    && !databaseName.Contains("Unknown", StringComparison.OrdinalIgnoreCase))
                    return databaseName;
                if (MonsterModelCatalog.TryResolve(npc.TypeNumber, out string monsterName, out _))
                    return monsterName;
                if (NpcModelCatalog.Resolve(npc.TypeNumber) is { } visual)
                    return visual.Name;
                return $"怪物 #{npc.TypeNumber}";
            }
            return $"目标 {maskedId:X4}";
        }

        private void OnBuffEffectReceived(Net.GameSession.BuffEffectEvent effect)
        {
            float hue = Mathf.PosMod(effect.EffectId * 0.17f, 1f);
            Color color = Color.FromHsv(hue, 0.55f, 1f);
            _effects.PlayBuff(EffectPosition(effect.PlayerId), color, effect.Active);
        }

        private void OnLevelUpReceived(ushort level)
        {
            if (_player == null)
                return;
            _effects.PlayLevelUp(_player.GlobalPosition, level);
            _chat.AddMessage($"升级！当前等级 {level}", UI.ChatBox.MessageType.GoldenCenter);
        }

        private void OnExperienceOrbReceived(ushort killedId, uint amount)
        {
            if (_player == null || amount == 0)
                return;
            _effects.PlayExperienceOrb(EffectPosition(killedId), _player.GlobalPosition, amount);
        }

        private void OnMapChangeReceived()
        {
            if (_effects != null && _player != null)
                _effects.PlayTeleport(_player.GlobalPosition);
            RequestWorldLoad();
        }

        private void PopulateOfflineEquipment()
        {
            // Equipment slots: 0 left hand, 1 right hand, 2 helm, 3 armor,
            // 4 pants, 5 gloves, 6 boots, 7 wings, 8 pet.
            _state.AddOrUpdateInventoryItem(1, MakeDemoItem(0, 5, 13, excellent: true)); // Sword 06 +13 Excellent
            _state.AddOrUpdateInventoryItem(2, MakeDemoItem(7, 9, 9, ancient: true));      // HelmMale10 +9 Ancient
            _state.AddOrUpdateInventoryItem(3, MakeDemoItem(8, 9, 9, excellent: true));    // ArmorMale10 +9 Excellent
            _state.AddOrUpdateInventoryItem(4, MakeDemoItem(9, 9, 9, excellent: true));    // PantMale10 +9 Excellent
            _state.AddOrUpdateInventoryItem(5, MakeDemoItem(10, 9, 9, excellent: true));   // GloveMale10 +9 Excellent
            _state.AddOrUpdateInventoryItem(6, MakeDemoItem(11, 9, 9, excellent: true));   // BootMale10 +9 Excellent
            if (OS.GetEnvironment("MU_SPIKE_DEMO_WINGS") != "0")
            {
                byte wingIndex = byte.TryParse(OS.GetEnvironment("MU_SPIKE_DEMO_WING"), out byte customWing)
                    ? customWing
                    : (byte)3;
                _state.AddOrUpdateInventoryItem(7, MakeDemoItem(12, wingIndex, 9));        // Wing04 by default
            }
            if (byte.TryParse(OS.GetEnvironment("MU_SPIKE_DEMO_PET_ITEM"), out byte petItem))
                _state.AddOrUpdateInventoryItem(8, MakeDemoItem(13, petItem));            // helper/mount slot
        }

        /// <summary>12-byte S6 item data: number at [0], level in [1] bits 3..6, excellent [3], ancient [4], group in [5] high nibble.</summary>
        private static byte[] MakeDemoItem(byte group, byte number, byte level = 0, bool excellent = false, bool ancient = false)
        {
            var data = new byte[12];
            data[0] = number;
            if (level > 0)
                data[1] = (byte)((level & 0x0F) << 3);
            if (excellent)
                data[3] = 0x3F;
            if (ancient)
                data[4] = 0x01;
            data[5] = (byte)(group << 4);
            return data;
        }

        /// <summary>Shop row click → C3 0x32 buy request (offline: local).</summary>
        private void OnShopBuy(byte shopSlot)
        {
            if (Net.GameSession.Client is { ConnectionManager.IsConnected: true } client)
            {
                _ = client.SendBuyItemRequestAsync(shopSlot);
            }
            else if (_demoShopWares != null && shopSlot < _demoShopWares.Count)
            {
                // Offline demo: put the ware into a free bag slot directly.
                var items = _state.GetInventoryItems();
                for (byte slot = 12; slot < 76; slot++)
                {
                    if (!items.ContainsKey(slot))
                    {
                        _state.AddOrUpdateInventoryItem(slot, _demoShopWares[shopSlot].ItemData);
                        break;
                    }
                }
                _state.UpdateInventoryZen(_state.InventoryZen >= 500 ? _state.InventoryZen - 500 : 0);
                _inventory.RefreshFrom(_state);
                RefreshZenCaption();
            }
        }

        private void RefreshZenCaption()
        {
            if (GodotObject.IsInstanceValid(_shop))
                _shop.SetZen(_state.InventoryZen);
        }

        private System.Collections.Generic.List<Net.GameSession.StoreItem>? _demoShopWares;

        /// <summary>Drag & drop between inventory slots → C3 0x32 request.</summary>
        private void OnInventoryItemMove(byte fromSlot, byte toSlot, byte[] itemData)
        {
            if (Net.GameSession.Client is { ConnectionManager.IsConnected: true } client)
            {
                _state.StashPendingInventoryMove(fromSlot, toSlot);
                _ = client.SendItemMoveRequestAsync(fromSlot, toSlot, itemData);
            }
            else
            {
                // Offline demo: apply locally for interaction testing.
                _state.RemoveInventoryItem(fromSlot);
                _state.AddOrUpdateInventoryItem(toSlot, itemData);
                _inventory.RefreshFrom(_state);
            }
        }


        /// <summary>
        /// The original client renders a soft dark ellipse under each actor;
        /// replicate that instead of relying on shadow-map resolution.
        /// </summary>
        private static MeshInstance3D BuildBlobShadow()
        {
            var gradient = new Gradient();
            gradient.SetColor(0, new Color(0, 0, 0, 0.45f));
            gradient.SetColor(1, new Color(0, 0, 0, 0));
            var texture = new GradientTexture2D
            {
                Gradient = gradient,
                Width = 128,
                Height = 128,
                Fill = GradientTexture2D.FillEnum.Radial,
                FillFrom = new Vector2(0.5f, 0.5f),
                FillTo = new Vector2(0.5f, 0.0f),
            };

            var shadow = new MeshInstance3D
            {
                Mesh = new QuadMesh { Size = new Vector2(110f, 110f) },
                MaterialOverride = new StandardMaterial3D
                {
                    Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                    AlbedoTexture = texture,
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                    BillboardMode = BaseMaterial3D.BillboardModeEnum.Disabled,
                    DisableReceiveShadows = true,
                },
                RotationDegrees = new Vector3(-90f, 0f, 0f),
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            };
            return shadow;
        }

        // Close-up mode for visual verification (MU_SPIKE_CLOSEUP=1): tight framing
        // on the actor instead of the wide terrain view.
        private readonly bool _closeup = OS.GetEnvironment("MU_SPIKE_CLOSEUP") == "1";

        // Once the model is built, reframe the camera on its bounding box.
        // View direction mirrors the original client: fixed oblique angle,
        // ~45° azimuth and depression, never orbiting with the actor.
        private static readonly Vector3 ViewDirection = new Vector3(0.52f, 0.68f, 0.52f).Normalized();
        private const float MinimumCameraRadius = 220f;
        private const float CameraZoomStep = 0.88f;
        private const float MinimumCameraZoom = 0.45f;
        private const float MaximumCameraZoom = 3.2f;

        private float CalculateDefaultCameraDistance(float boundingSize)
        {
            float radius = _closeup
                ? Mathf.Max(boundingSize * 0.35f, 20f)
                : Mathf.Max(boundingSize * 0.5f, MinimumCameraRadius);
            return radius / Mathf.Tan(Mathf.DegToRad(45f) * 0.5f) * 1.2f;
        }

        private void ReframeCamera()
        {
            if (_player?.Mesh == null)
                return;
            var aabb = _player.GetAabb();
            var center = _player.GlobalPosition + _player.FocusOffset;
            float distance = _cameraInitialized
                ? _cameraDistance
                : CalculateDefaultCameraDistance(aabb.Size.Length()) * _cameraZoom;
            _camera.GlobalPosition = center + ViewDirection * distance;
            _camera.LookAt(center, Vector3.Up);
        }

        // ───────────────────────── movement ─────────────────────────

        // Original client movement: 16-direction quantized facing, walk ~3 tiles/s,
        // run ~5 tiles/s, terrain-following height. MU world units: 1 tile = 100.
        private const float WalkSpeed = 300f;
        private const float RunSpeed = 375f;
        private bool _moving;
        private readonly bool _autoMove = OS.GetEnvironment("MU_SPIKE_AUTOMOVE") == "1";
        private float _elapsed;

        private static readonly int ActionIdleSword = (int)Client.Main.Models.PlayerAction.PlayerStopSword;   // 4
        private static readonly int ActionWalkSword = (int)Client.Main.Models.PlayerAction.PlayerWalkSword;   // 17
        private static readonly int ActionRunSword = (int)Client.Main.Models.PlayerAction.PlayerRunSword;     // 26

        private int HeroIdleAction => _player != null && _player.IsRiding ? _player.RidingIdleAction : ActionIdleSword;
        private int HeroWalkAction => _player != null && _player.IsRiding ? _player.RidingWalkAction : ActionWalkSword;
        private int HeroRunAction => _player != null && _player.IsRiding ? _player.RidingRunAction : ActionRunSword;

        // Monster BMDs keep the classic action order: 0 = idle stance,
        // 1 = walk. (The hero's action indices must NOT leak into NPCs —
        // Monster01 has only 7 actions and index 7 clamps onto the death pose.)
        private const int NpcIdleAction = 0;
        private const int NpcWalkAction = 1;

        private void HandleWorldMouseButton(InputEventMouseButton mouse)
        {
            if (!_worldLoaded || _chat.IsTyping || _player?.Mesh == null
                || !mouse.Pressed)
                return;
            if (mouse.ButtonIndex is not (MouseButton.Left or MouseButton.Right))
                return;
            if (IsPointerOverOverlay(mouse.Position))
                return;

            var actorTarget = PickActorAt(mouse.Position);
            if (mouse.ButtonIndex == MouseButton.Left)
            {
                if (actorTarget is { } target)
                {
                    SelectTarget(target.MaskedId, target.Position);
                    if (_player.GlobalPosition.DistanceTo(target.Position) <= 400f)
                        _ = BasicAttackAsync(target);
                    else
                    {
                        _pendingAttackTargetId = target.MaskedId;
                        StartMousePath(target.Position);
                    }
                }
                else if (TryPickGround(mouse.Position, out Vector3 ground))
                {
                    _pendingAttackTargetId = null;
                    StartMousePath(ground);
                }
                GetViewport().SetInputAsHandled();
                return;
            }

            if (actorTarget is { } skillTarget)
            {
                SelectTarget(skillTarget.MaskedId, skillTarget.Position);
                _ = CastQuickSkillAsync(null, skillTarget.MaskedId);
            }
            else if (TryPickGround(mouse.Position, out Vector3 aim))
            {
                _ = CastQuickSkillAsync(aim, null);
            }
            GetViewport().SetInputAsHandled();
        }

        private bool IsPointerOverOverlay(Vector2 position)
        {
            foreach (Control overlay in new Control[] { _inventory, _skills, _shop })
            {
                if (overlay != null && overlay.Visible && overlay.GetGlobalRect().HasPoint(position))
                    return true;
            }
            return false;
        }

        private (ushort RawId, ushort MaskedId, Vector3 Position)? PickActorAt(Vector2 screenPosition)
        {
            if (_camera == null)
                return null;
            Vector3 rayOrigin = _camera.ProjectRayOrigin(screenPosition);
            Vector3 rayDirection = _camera.ProjectRayNormal(screenPosition);
            (ushort RawId, ushort MaskedId, Vector3 Position)? best = null;
            float nearest = float.MaxValue;
            foreach (var pair in _scopeActors)
            {
                if (_dyingActors.Contains(pair.Key))
                    continue;
                var actor = pair.Value;
                if (!IsInstanceValid(actor) || !actor.Visible)
                    continue;
                Vector3 center = actor.GlobalPosition + Vector3.Up * 82f;
                Vector3 toCenter = center - rayOrigin;
                float projection = toCenter.Dot(rayDirection);
                if (projection <= 0f || projection >= nearest)
                    continue;
                float distanceSq = toCenter.LengthSquared() - projection * projection;
                float radius = 68f;
                if (distanceSq > radius * radius)
                    continue;
                ushort rawId = _scope.GetScopeObjectByMaskedId(pair.Key)?.RawId ?? pair.Key;
                nearest = projection;
                best = (rawId, pair.Key, actor.GlobalPosition);
            }
            return best;
        }

        private bool TryPickGround(Vector2 screenPosition, out Vector3 hit)
        {
            hit = default;
            if (_camera == null || _terrain == null)
                return false;
            Vector3 origin = _camera.ProjectRayOrigin(screenPosition);
            Vector3 direction = _camera.ProjectRayNormal(screenPosition);
            const float maximumDistance = 5000f;
            float previousT = 0f;
            float previousDifference = origin.Y - TerrainAt(origin);
            for (float distance = 20f; distance <= maximumDistance; distance += 20f)
            {
                Vector3 point = origin + direction * distance;
                float difference = point.Y - TerrainAt(point);
                if (previousDifference > 0f && difference <= 0f)
                {
                    float low = previousT, high = distance;
                    for (int i = 0; i < 10; i++)
                    {
                        float mid = (low + high) * 0.5f;
                        Vector3 candidate = origin + direction * mid;
                        if (candidate.Y - TerrainAt(candidate) > 0f)
                            low = mid;
                        else
                            high = mid;
                    }
                    hit = origin + direction * high;
                    hit.Y = TerrainAt(hit);
                    return hit.X >= 0f && hit.Z >= 0f
                        && hit.X < (TerrainSpike.Size - 1) * TerrainSpike.TileSize
                        && hit.Z < (TerrainSpike.Size - 1) * TerrainSpike.TileSize;
                }
                previousT = distance;
                previousDifference = difference;
            }
            return false;
        }

        private float TerrainAt(Vector3 point) =>
            _terrain.SampleHeight(point.X / TerrainSpike.TileSize, point.Z / TerrainSpike.TileSize);

        private void SelectTarget(ushort maskedId, Vector3 position)
        {
            _selectedTargetId = maskedId;
            _effects?.SelectTarget(position);
        }

        private void StartMousePath(Vector3 target)
        {
            _mousePath.Clear();
            _mousePathIndex = 0;
            if (_navigation == null || _player == null)
                return;
            Vector2I start = new(
                Mathf.Clamp(Mathf.FloorToInt(_player.GlobalPosition.X / TerrainSpike.TileSize), 0, TerrainSpike.Size - 1),
                Mathf.Clamp(Mathf.FloorToInt(_player.GlobalPosition.Z / TerrainSpike.TileSize), 0, TerrainSpike.Size - 1));
            Vector2I end = new(
                Mathf.Clamp(Mathf.FloorToInt(target.X / TerrainSpike.TileSize), 0, TerrainSpike.Size - 1),
                Mathf.Clamp(Mathf.FloorToInt(target.Z / TerrainSpike.TileSize), 0, TerrainSpike.Size - 1));
            if (_navigation.IsPointSolid(end))
                end = NearestWalkable(end);
            if (_navigation.IsPointSolid(start))
                start = NearestWalkable(start);
            if (end.X < 0 || start.X < 0)
                return;
            Godot.Collections.Array<Vector2I> path = _navigation.GetIdPath(start, end);
            if (path == null || path.Count == 0)
                return;
            for (int i = 1; i < path.Count; i++)
            {
                Vector2I tile = path[i];
                if (i == path.Count - 1)
                    _mousePath.Add(target);
                else
                    _mousePath.Add(new Vector3((tile.X + 0.5f) * TerrainSpike.TileSize, 0,
                        (tile.Y + 0.5f) * TerrainSpike.TileSize));
            }
        }

        private Vector2I NearestWalkable(Vector2I origin)
        {
            for (int radius = 1; radius <= 4; radius++)
            {
                for (int y = -radius; y <= radius; y++)
                {
                    for (int x = -radius; x <= radius; x++)
                    {
                        var candidate = origin + new Vector2I(x, y);
                        if (candidate.X >= 0 && candidate.Y >= 0 && candidate.X < TerrainSpike.Size
                            && candidate.Y < TerrainSpike.Size && !_navigation.IsPointSolid(candidate))
                            return candidate;
                    }
                }
            }
            return new Vector2I(-1, -1);
        }

        private bool UpdateMousePath(double delta, bool running)
        {
            if (_mousePathIndex >= _mousePath.Count || _player?.Mesh == null)
                return false;
            if (_pendingAttackTargetId is { } pending && FindTargetById(pending) is { } target
                && _player.GlobalPosition.DistanceTo(target.Position) <= 350f)
            {
                _mousePath.Clear();
                _pendingAttackTargetId = null;
                _moving = false;
                _ = BasicAttackAsync(target);
                return true;
            }

            Vector3 position = _player.GlobalPosition;
            while (_mousePathIndex < _mousePath.Count)
            {
                Vector3 candidate = _mousePath[_mousePathIndex] - position;
                candidate.Y = 0;
                if (candidate.LengthSquared() >= 4f)
                    break;
                _mousePathIndex++;
            }
            if (_mousePathIndex >= _mousePath.Count)
            {
                FinishMousePath();
                return true;
            }

            Vector3 point = _mousePath[_mousePathIndex];
            Vector3 difference = point - position;
            difference.Y = 0;
            float distance = difference.Length();
            Vector3 direction = difference / distance;
            float speed = running ? RunSpeed : WalkSpeed;
            float step = speed * Mathf.Min((float)delta, 0.09f);
            if (step >= distance)
            {
                position = new Vector3(point.X, position.Y, point.Z);
                _mousePathIndex++;
            }
            else
                position += direction * step;
            _player.GlobalPosition = position;
            float heading = Mathf.Atan2(direction.X, direction.Z);
            _player.Rotation = new Vector3(0, Mathf.Snapped(heading, Mathf.Pi * 0.125f) + Mathf.Pi, 0);
            int action = running ? HeroRunAction : HeroWalkAction;
            if (_player.ActionIndex != action)
                _player.ActionIndex = action;
            _moving = true;
            Vector2I nextTile = new(Mathf.RoundToInt(position.X / TerrainSpike.TileSize),
                Mathf.RoundToInt(position.Z / TerrainSpike.TileSize));
            if (nextTile != _heroTile)
            {
                if (_isOnline)
                    _ = ReportHeroWalkAsync(_heroTile, nextTile);
                _heroTile = nextTile;
            }
            if (_mousePathIndex >= _mousePath.Count)
                FinishMousePath();
            return true;
        }

        private void FinishMousePath()
        {
            _moving = false;
            if (_player != null)
                _player.ActionIndex = HeroIdleAction;
            _mousePath.Clear();
            _mousePathIndex = 0;
            if (_pendingAttackTargetId is { } pending && FindTargetById(pending) is { } target)
            {
                _pendingAttackTargetId = null;
                _ = BasicAttackAsync(target);
            }
        }

        private void UpdateMovement(double delta)
        {
            if (_player?.Mesh == null || _terrain == null)
                return;
            if (_chat.IsTyping || (_isOnline && Net.GameSession.Client is not { ConnectionManager.IsConnected: true }))
            {
                StopMoving();
                return;
            }

            // Screen-relative input (W = away from camera), rotated into world space
            // by the fixed camera yaw, so movement matches what the player sees.
            float ix = (Input.IsKeyPressed(Godot.Key.D) || Input.IsKeyPressed(Godot.Key.Right) ? 1 : 0)
                     - (Input.IsKeyPressed(Godot.Key.A) || Input.IsKeyPressed(Godot.Key.Left) ? 1 : 0);
            float iy = (Input.IsKeyPressed(Godot.Key.S) || Input.IsKeyPressed(Godot.Key.Down) ? 1 : 0)
                     - (Input.IsKeyPressed(Godot.Key.W) || Input.IsKeyPressed(Godot.Key.Up) ? 1 : 0);
            var input = new Vector2(ix, iy);

            // Automated movement proof (MU_SPIKE_AUTOMOVE=1): walk "north" from
            // t=1.5s, stop at t=5s; captures then show the travelled position.
            if (_autoMove)
            {
                input = _elapsed is >= 1.5f and < 5.0f ? new Vector2(0, -1) : Vector2.Zero;
            }
            _elapsed += (float)delta;

            bool running = Input.IsKeyPressed(Godot.Key.Shift);
            bool wantsMove = input.LengthSquared() > 0.01f;

            if (wantsMove)
            {
                _mousePath.Clear();
                _mousePathIndex = 0;
                _pendingAttackTargetId = null;
                // Camera-space -> world-space on the ground plane. "right" is
                // lookDir × up in Godot's right-handed system — flipping the
                // components the other way mirrored the strafe controls.
                var forward = new Vector3(-ViewDirection.X, 0, -ViewDirection.Z).Normalized();
                var right = new Vector3(-forward.Z, 0, forward.X);
                var moveDir = (forward * -input.Y + right * input.X).Normalized();

                float speed = running ? RunSpeed : WalkSpeed;
                // A delayed frame must not skip an intermediate protocol tile.
                var next = _player.GlobalPosition + moveDir * speed * Mathf.Min((float)delta, 0.09f);

                // Keep inside the 256x256 tile map (Y is handled by the
                // actor's ground snapping).
                const float limit = 255f * TerrainSpike.TileSize;
                next.X = Mathf.Clamp(next.X, 0, limit);
                next.Z = Mathf.Clamp(next.Z, 0, limit);
                var nextTile = new Vector2I(
                    Mathf.RoundToInt(next.X / TerrainSpike.TileSize),
                    Mathf.RoundToInt(next.Z / TerrainSpike.TileSize));
                if (next.IsEqualApprox(_player.GlobalPosition)
                    || (nextTile != _heroTile && !_terrain.IsWalkable(nextTile.X, nextTile.Y)))
                {
                    StopMoving();
                    return;
                }
                _player.GlobalPosition = next;

                // MU quantizes facing to 16 directions (22.5° steps).
                float heading = Mathf.Atan2(moveDir.X, moveDir.Z);
                float snapped = Mathf.Snapped(heading, Mathf.Pi / 8f);
                _player.Rotation = new Vector3(0, snapped + Mathf.Pi, 0);

                var targetAction = running ? HeroRunAction : HeroWalkAction;
                if (_player.ActionIndex != targetAction)
                    _player.ActionIndex = targetAction;
                _moving = true;

                if (nextTile != _heroTile)
                {
                    if (_isOnline)
                        _ = ReportHeroWalkAsync(_heroTile, nextTile);
                    _heroTile = nextTile;
                }
            }
            else if (UpdateMousePath(delta, running))
            {
            }
            else
                StopMoving();
        }

        private void StopMoving()
        {
            _mousePath.Clear();
            _mousePathIndex = 0;
            _pendingAttackTargetId = null;
            if (_moving)
            {
                _moving = false;
                _player.ActionIndex = HeroIdleAction;
            }
        }

        /// <summary>
        /// Sends the tile transition using the same direction mapping as the MonoGame client.
        /// </summary>
        private static async Task ReportHeroWalkAsync(Vector2I source, Vector2I target)
        {
            if (Net.GameSession.Client is not { ConnectionManager.IsConnected: true } client)
                return;
            byte direction = (byte)Client.Main.Models.DirectionExtensions.GetDirectionFromMovementDelta(
                target.X - source.X, target.Y - source.Y);
            try
            {
                await client.SendWalkRequestAsync((byte)source.X, (byte)source.Y, [direction]);
            }
            catch (Exception ex)
            {
                GD.PushWarning($"Could not send walk request: {ex.Message}");
            }
        }

        /// <summary>Camera follows with the fixed MU oblique direction, smoothly.</summary>
        private void UpdateCameraFollow(double delta)
        {
            if (_player?.Mesh == null)
                return;

            var aabb = _player.GetAabb();
            // Follow a frozen local anchor (sealed after the parts load): the
            // live AABB center changes every animation frame and made the
            // camera jitter.
            var center = _player.GlobalPosition + _player.FocusOffset;

            // On the first pass (or after parts change) recompute the framing
            // distance from the bounding box; afterwards keep following only.
            if (!_cameraInitialized || _player.PartCount != _reframedPartCount)
            {
                _reframedPartCount = _player.PartCount;
                _cameraInitialized = true;
                _defaultCameraDistance = CalculateDefaultCameraDistance(aabb.Size.Length());
            }

            _cameraDistance = _defaultCameraDistance * _cameraZoom;
            UpdateFogForZoom();
            _sun.DirectionalShadowMaxDistance = Mathf.Clamp(_cameraDistance * 2f, 1200f, 4800f);
            var target = center + ViewDirection * _cameraDistance;
            _camera.GlobalPosition = _camera.GlobalPosition.Lerp(target, 1f - Mathf.Exp(-8f * (float)delta));
            _camera.LookAt(center, Vector3.Up);
        }

        // Self-capture frames from the viewport (enabled via MU_SPIKE_CAPTURE=1).
        private double _captureTimer;
        private int _captures;
        private readonly bool _captureEnabled = OS.GetEnvironment("MU_SPIKE_CAPTURE") == "1";
        private readonly double _captureInterval = Math.Max(0.15, ReadEnvFloat("MU_SPIKE_CAPTURE_INTERVAL", 1.2f));
        private readonly int _captureLimit = Math.Max(1, ReadEnvInt("MU_SPIKE_CAPTURE_COUNT", 6));

        public override void _Process(double delta)
        {
            if (!_worldLoaded)
                return;
            UpdateMountSafeZones();
            UpdateMovement(delta);
            UpdateCameraFollow(delta);
            UpdateTargetIndicator();
            UpdateSkillDemo(delta);
            UpdateCombatDemo(delta);
            UpdateAttackDemo(delta);

            _captureTimer += delta;
            // Capture only once the composite character mesh exists, so frames
            // actually contain the animated actor (loading takes a few seconds).
            if (_captureEnabled && _player?.Mesh != null && _captures < _captureLimit && _captureTimer >= _captureInterval)
            {
                _captureTimer = 0;
                // Headless runs use the dummy renderer: GetTexture() is null there.
                var tex = GetViewport().GetTexture();
                var img = tex?.GetImage();
                if (img == null)
                {
                    GD.PrintErr("capture unavailable (headless/dummy renderer)");
                    _captures = _captureLimit; // stop retrying every frame
                }
                else
                {
                    img.SavePng($"/tmp/mu_migrate/cap_{_captures}.png");
                    GD.Print($"capture: {_captures} elapsed={_elapsed:0.00}s");
                    _captures++;
                    if (_captures == _captureLimit)
                        GetTree().Quit();
                }
            }

            _infoTimer += delta;
            if (_infoTimer < 0.25)
                return;
            _infoTimer = 0;

            _scopeSyncTimer += 0.25;
            if (_scopeSyncTimer >= 0.5)
            {
                _scopeSyncTimer = 0;
                SyncScopeActors();
            }

            // Timed scope-demo relocation: mimics an incoming ObjectWalked
            // (0xD4) by updating the shared scope state; the actor glide,
            // facing and walk/idle switch are driven by the regular sync.
            if (_scopeDemoMoveAt > 0 && _elapsed >= _scopeDemoMoveAt)
                {
                    _scopeDemoMoveAt = -1;
                    if (_scope.GetScopeObjectByMaskedId(0x8001) is { } demoKnight)
                    {
                        demoKnight.PositionX = 128;
                        demoKnight.PositionY = 130;
                        GD.Print("scope demo: DemoKnight walking to (128,130)");
                    }
                    if (_scope.GetScopeObjectByMaskedId(0x8002) is { } demoNpc)
                    {
                        demoNpc.PositionX = 127;
                        demoNpc.PositionY = 127;
                        GD.Print("scope demo: npc walking to (127,127)");
                    }
            }

            string action = "n/a";
            int frames = 0;
            if (_player != null && _player.HasActionInfo)
            {
                (action, frames) = _player.GetActionInfo();
            }
            string status = _isOnline
                ? Net.GameSession.Client is { ConnectionManager.IsConnected: true }
                    ? $"在线 · ID {_state.Id:X4}"
                    : "连接已断开 · Esc 返回登录"
                : "离线演示";
            string mapName = Client.Main.Core.Utilities.MapDatabase.GetMapName(_state.MapId);
            _hud.SetInfoText($"{mapName} ({_heroTile.X}, {_heroTile.Y}) · {status} | parts={_player?.PartCount} | action={action} frames={frames} | fps={Engine.GetFramesPerSecond()}");
            // Live vitals from the shared CharacterState (Client.Core).
            float expPercent = _state.ExperienceForNextLevel > 0
                ? 100f * _state.Experience / (float)_state.ExperienceForNextLevel
                : 0f;
            _hud.SetVitals(
                hp: _state.CurrentHealth, maxHp: _state.MaximumHealth,
                mp: _state.CurrentMana, maxMp: _state.MaximumMana,
                expPercent: expPercent);
        }

        /// <summary>调试用：通过环境变量按列表循环施放技能，便于截图核对原版资源。</summary>
        private void UpdateSkillDemo(double delta)
        {
            if (string.IsNullOrEmpty(_skillDemoSpec) || _player == null)
                return;
            _skillDemoIds ??= ParseSkillDemoIds(_skillDemoSpec);
            if (_skillDemoIds.Length == 0)
                return;
            _skillDemoTimer -= (float)delta;
            if (_skillDemoTimer > 0f)
                return;
            _skillDemoTimer = _skillDemoInterval;
            ushort skillId = _skillDemoIds[_skillDemoIndex % _skillDemoIds.Length];
            // 镜头从英雄的 +X/+Z 斜后方俯视，朝 +X/-Z 施放可落在画面右侧且避开左下聊天框。
            float angle = 2.32f + ((_skillDemoIndex % 3) - 1) * 0.22f;
            _skillDemoIndex++;
            Vector3 origin = _player.GlobalPosition;
            Vector3 target = origin + new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * 235f;
            _effects.PlaySkill(skillId, origin, target, true);
            GD.Print($"skill demo: cast {skillId}");
        }

        private static ushort[] ParseSkillDemoIds(string spec)
        {
            if (spec.Equals("all", StringComparison.OrdinalIgnoreCase) || spec == "1")
                return [4, 3, 17, 5, 8, 9, 10, 12, 14, 39, 41, 42, 43, 2];
            var ids = new System.Collections.Generic.List<ushort>();
            foreach (string part in spec.Split([',', ';', '+'], StringSplitOptions.RemoveEmptyEntries))
            {
                if (ushort.TryParse(part.Trim(), out ushort id) && id > 0)
                    ids.Add(id);
            }
            return ids.ToArray();
        }

        /// <summary>调试用：不依赖目标反复挥砍，便于截图核对武器拖尾与装备流光。</summary>
        private void UpdateAttackDemo(double delta)
        {
            if (!_attackDemoEnabled || _player == null)
                return;
            _attackDemoTimer -= delta;
            if (_attackDemoTimer > 0 || _combatActionInProgress)
                return;
            _attackDemoTimer = 0.95;
            _ = BasicAttackAsync();
        }

        /// <summary>SafeZone tiles hide mounts and switch rider actions back to ground poses.</summary>
        private void UpdateMountSafeZones()
        {
            if (_terrain == null)
                return;
            if (_player != null && IsInstanceValid(_player))
                _player.SetInSafeZone(_terrain.IsSafeZoneAtWorld(_player.GlobalPosition.X, _player.GlobalPosition.Z));
            foreach (var actor in _scopeActors.Values)
            {
                if (actor != null && IsInstanceValid(actor))
                    actor.SetInSafeZone(_terrain.IsSafeZoneAtWorld(actor.GlobalPosition.X, actor.GlobalPosition.Z));
            }
        }

        /// <summary>调试用：自动接近最近的怪物并连续普攻，验证命中血条与音效链路。</summary>
        private void UpdateCombatDemo(double delta)
        {
            if (!_combatDemoEnabled || _player == null || _terrain == null)
                return;
            _combatDemoTimer -= delta;
            if (_combatDemoTimer > 0)
                return;
            _combatDemoTimer = 0.7;
            if (_combatActionInProgress || _moving || _mousePath.Count > 0)
                return;

            (ushort RawId, ushort MaskedId, Vector3 Position)? nearest = null;
            float nearestDistance = float.MaxValue;
            foreach (var obj in _scope.GetScopeItems(Client.Main.Core.Models.ScopeObjectType.Npc)
                         .Cast<Client.Main.Core.Models.NpcScopeObject>())
            {
                if (obj.TypeNumber >= 223)
                    continue;
                Vector3 position = _scopeActors.TryGetValue(obj.Id, out var actor) && IsInstanceValid(actor)
                    ? actor.GlobalPosition
                    : new Vector3(obj.PositionX * TerrainSpike.TileSize,
                        _terrain.SampleHeight(obj.PositionX, obj.PositionY), obj.PositionY * TerrainSpike.TileSize);
                float distance = _player.GlobalPosition.DistanceSquaredTo(position);
                if (distance >= nearestDistance)
                    continue;
                nearestDistance = distance;
                nearest = (obj.RawId, obj.Id, position);
            }
            if (nearest is not { } target)
            {
                if (_state.MapId == 0 && _mousePath.Count == 0)
                {
                    Vector3 huntingGround = new(186f * TerrainSpike.TileSize,
                        _terrain.SampleHeight(186f, 110f), 110f * TerrainSpike.TileSize);
                    _pendingAttackTargetId = null;
                    StartMousePath(huntingGround);
                }
                return;
            }
            SelectTarget(target.MaskedId, target.Position);
            if (_player.GlobalPosition.DistanceTo(target.Position) <= 360f)
                _ = BasicAttackAsync(target);
            else
            {
                _pendingAttackTargetId = target.MaskedId;
                StartMousePath(target.Position);
            }
        }

        private static float ReadEnvFloat(string name, float fallback)
        {
            return float.TryParse(OS.GetEnvironment(name), System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out float value) ? value : fallback;
        }

        private static int ReadEnvInt(string name, int fallback)
        {
            return int.TryParse(OS.GetEnvironment(name), out int value) ? value : fallback;
        }

        private void UpdateTargetIndicator()
        {
            if (_selectedTargetId is not { } targetId)
                return;
            if (FindTargetById(targetId) is { } target)
                _effects.SelectTarget(target.Position);
            else
            {
                _selectedTargetId = null;
                _effects.ClearTarget();
            }
        }

        public override void _Input(InputEvent @event)
        {
            if (@event is InputEventMouseButton { Pressed: true } mouse
                && mouse.ButtonIndex is MouseButton.Left or MouseButton.Right)
            {
                HandleWorldMouseButton(mouse);
                return;
            }
            if (@event is InputEventMouseButton { Pressed: true } wheel
                && wheel.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown
                && _worldLoaded && !_chat.IsTyping)
            {
                float wheelSteps = wheel.Factor > 0f ? wheel.Factor : 1f;
                float zoomScale = Mathf.Pow(CameraZoomStep, wheelSteps);
                if (wheel.ButtonIndex == MouseButton.WheelDown)
                    zoomScale = 1f / zoomScale;
                _cameraZoom = Mathf.Clamp(_cameraZoom * zoomScale,
                    MinimumCameraZoom, MaximumCameraZoom);
                GetViewport().SetInputAsHandled();
            }

            if (@event is InputEventKey { Pressed: true, Echo: false } key)
            {
                if (_chat.IsTyping)
                {
                    if (key.Keycode == Key.Escape)
                    {
                        _chat.CloseInput();
                        GetViewport().SetInputAsHandled();
                    }
                    return;
                }
                if (key.Keycode == Key.Escape && !_leaving)
                {
                    _leaving = true;
                    GetTree().ChangeSceneToFile("res://scenes/login.tscn");
                    return;
                }
                if (!_worldLoaded)
                    return;
                if (key.Keycode == Key.Enter && _isOnline)
                {
                    _chat.OpenInput();
                    GetViewport().SetInputAsHandled();
                }
                else if (key.Keycode == Key.Q)
                    _ = CastQuickSkillAsync();
                else if (key.Keycode == Key.Space)
                    _ = BasicAttackAsync();
                else if (key.Keycode == Key.B && GodotObject.IsInstanceValid(_shop))
                    _shop.Visible = !_shop.Visible;
                else if (key.Keycode == Key.K && GodotObject.IsInstanceValid(_skills))
                    _skills.Visible = !_skills.Visible;
                else if (key.Keycode == Key.I && GodotObject.IsInstanceValid(_inventory))
                {
                    _inventory.Visible = !_inventory.Visible;
                    if (_inventory.Visible)
                        _inventory.RefreshFrom(_state);
                }
                else if (key.Keycode == Key.F && OS.GetEnvironment("MU_SPIKE_DEBUG_SNAP") == "1")
                    _player?.ToggleFlipV();
            }
        }
    }
}
