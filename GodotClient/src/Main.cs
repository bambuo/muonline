// GodotClient/src/Main.cs
// Game scene: MU-style composite character on Lorencia terrain.
// Static scene scaffolding (environment, sun, camera, HUD layer) lives in
// scenes/main.tscn so it is visible and tweakable in the Godot editor;
// this script loads raw client data and wires the runtime pieces.

using System;
using System.Linq;
using Godot;

namespace MuGodotClient
{
    public partial class Main : Node3D
    {
        private const string PreferredDataRoot = "/tmp/mu_data/extracted/Data";

        [Export]
        public string DataRootOverride { get; set; } = "";

        [Export]
        public int PlayerActionIndex { get; set; } = 7;

        private BmdCompositeCharacter _player;
        private Camera3D _camera;
        private UI.GameHud _hud;
        private UI.ChatBox _chat;
        private UI.InventoryWindow _inventory;
        private UI.SkillWindow _skills;
        private UI.ShopWindow _shop;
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
        private double _scopeDemoMoveAt = -1;
        private double _heroWalkReportTimer;

        // Camera follow state: fixed oblique direction, smooth position tracking.
        private float _cameraDistance = 900f;
        private bool _cameraInitialized;

        public override async void _Ready()
        {
            // Initialize the shared engine-agnostic runtime (Client.Core) before
            // any shared-library code runs: logging + main-thread marshalling.
            Client.Main.CoreRuntime.AppLoggerFactory = Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance;
            Client.Main.CoreRuntime.ScheduleOnMainThread = action => Callable.From(action).CallDeferred();
            _state = new Client.Main.Core.Client.CharacterState(Client.Main.CoreRuntime.AppLoggerFactory);

            // Scene nodes come from main.tscn; only the exact light orientation
            // needs code (basis math is clearer than hand-baked tscn numbers).
            _camera = GetNode<Camera3D>("Camera3D");
            var sun = GetNode<DirectionalLight3D>("Sun");
            sun.Basis = Basis.LookingAt(new Vector3(0.42f, -1f, 0.28f).Normalized(), Vector3.Up);

            _hud = new UI.GameHud();
            GetNode<CanvasLayer>("HudLayer").AddChild(_hud);

            // Audio: the original layout is Data/Music for the BGM and
            // Data/Sound for effects — both optional in this data set.
            MuAudio.Init(this);
            MuAudio.PlayBgm($"{(System.IO.Directory.Exists(DataRootOverride) ? DataRootOverride : PreferredDataRoot)}/Music/main.mp3");

            // Chat log: server messages (0x0D) land here; the offline demo
            // seeds a couple of lines so the visuals can be reviewed too.
            _chat = new UI.ChatBox();
            GetNode<CanvasLayer>("HudLayer").AddChild(_chat);
            Net.GameSession.ChatMessageReceived += OnChatMessage;

            // Inventory window: hidden until I is pressed (or the demo opens
            // it); server item lists (0xF3 0x10) refresh it live.
            _inventory = new UI.InventoryWindow { Visible = false };
            GetNode<CanvasLayer>("HudLayer").AddChild(_inventory);
            _inventory.ItemMoveRequested += OnInventoryItemMove;

            // Skill window: S toggles it; the server skill list (0xF3 0x11)
            // fills it, clicking a row binds it to the Q quick-slot.
            _skills = new UI.SkillWindow { Visible = false };
            GetNode<CanvasLayer>("HudLayer").AddChild(_skills);
            _skills.QuickSkillPicked += name => _hud.SetQuickSkill(0, name);
            Net.GameSession.SkillListReceived += entries => Callable.From(() =>
            {
                if (GodotObject.IsInstanceValid(_skills))
                    _skills.SetSkills(entries);
            }).CallDeferred();

            // NPC shop window: wares come from 0x31, buying sends C3 0x32,
            // the Zen caption follows CharacterState.InventoryZen.
            _shop = new UI.ShopWindow { Visible = false };
            GetNode<CanvasLayer>("HudLayer").AddChild(_shop);
            _shop.BuyRequested += OnShopBuy;
            Net.GameSession.StoreListReceived += wares => Callable.From(() =>
            {
                if (GodotObject.IsInstanceValid(_shop))
                {
                    _shop.SetWares(wares);
                    _shop.Visible = true;
                }
            }).CallDeferred();
            Net.GameSession.InventoryReceived += _ => Callable.From(RefreshZenCaption).CallDeferred();
            Net.GameSession.InventoryReceived += _ => Callable.From(() =>
            {
                if (GodotObject.IsInstanceValid(_inventory))
                    _inventory.RefreshFrom(_state);
            }).CallDeferred();
            Net.GameSession.ItemMoveConfirmed += () => Callable.From(() =>
            {
                if (GodotObject.IsInstanceValid(_inventory))
                    _inventory.RefreshFrom(_state);
            }).CallDeferred();
            if (!_isOnline && OS.GetEnvironment("MU_SPIKE_SCOPE_DEMO") == "1")
            {
                _chat.AddMessage("欢迎来到 MU Godot 重建版", UI.ChatBox.MessageType.GoldenCenter);
                _chat.AddMessage("DemoKnight: 大家好，我是外观驱动的演示角色", UI.ChatBox.MessageType.BlueNormal);
            }

            _scope = new Client.Main.Core.Client.ScopeManager(
                Client.Main.CoreRuntime.AppLoggerFactory ?? Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance, _state);

            // Online: take over the session client left by the character
            // selection and let the server drive the shared state + scope.
            if (Net.GameSession.Client is { } onlineClient && onlineClient.ConnectionManager.IsConnected)
            {
                Net.GameSession.AttachInGameHandlers(onlineClient, _state, _scope);
                _isOnline = true;
            }

            // Protocol smoke test: S6 wire format inside the Godot runtime.
            // MU_SPIKE_LIVE runs the same entry against a real OpenMU server.
            if (OS.GetEnvironment("MU_SPIKE_NET") == "1" || OS.GetEnvironment("MU_SPIKE_LIVE") == "1")
                await NetSmoke.RunAsync();

            string dataRoot = System.IO.Directory.Exists(DataRootOverride) ? DataRootOverride
                : System.IO.Directory.Exists(PreferredDataRoot) ? PreferredDataRoot
                : null;
            if (dataRoot == null)
            {
                GD.PrintErr($"data root missing: {PreferredDataRoot}");
                return;
            }

            var terrain = new TerrainSpike();
            AddChild(terrain);
            await terrain.LoadAsync($"{dataRoot}/World1");
            _terrain = terrain;
            _dataRoot = dataRoot;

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
                    appearance[5] = 6 << 4;
                    appearance[1] = 0xFF; appearance[2] = 0xFF;
                    appearance[12] = 0xF0; appearance[13] = 0xF0;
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
                _inventory.DataRoot = dataRoot;
                _inventory.Visible = true;
                _inventory.RefreshFrom(_state);

                // Demo skills: the classic knight trio, as the wire would
                // deliver them (quick-slot index, number, level).
                var demoSkills = new System.Collections.Generic.List<Net.GameSession.SkillListEntry>
                {
                    new(0, 1, 0),   // Falling Slash
                    new(1, 2, 1),   // Lunge
                    new(2, 6, 0),   // Twisting Slash
                };
                _skills.Visible = true;
                _skills.SetSkills(demoSkills);
                _hud.SetQuickSkill(0, "落斩");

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
                DataRoot = dataRoot,
                ActionIndex = PlayerActionIndex,
            };

            // Place the character BEFORE awaiting part loads: _Ready returns at
            // the first await, so _Process/reframing can already run against a
            // half-built actor. The skinned mesh spans y ~87..160 in its own
            // space, so shift the root down to rest the mesh bottom on the
            // terrain. MU world (x, y) -> Godot (x, z).
            float ground = terrain.SampleHeight(128, 128);
            _player.Position = new Vector3(128 * TerrainSpike.Scale, ground - 87f, 128 * TerrainSpike.Scale);
            AddChild(_player);

            await _player.LoadSkeletonAsync($"{dataRoot}/Player/player.bmd");
            // Full PlayerObject-style equipment set (PlayerClass 01 = Dark Knight):
            // Armor + Pants + Helm share the skeleton (LinkParentAnimation
            // semantics, bone-name aligned); the sword anchors on the right
            // hand bone (ParentBoneLink = RightHandBoneIndex = 42).
            await _player.AddPartAsync(BmdCompositeCharacter.PartSlot.Body, $"{dataRoot}/Player/ArmorClass01.bmd");
            await _player.AddPartAsync(BmdCompositeCharacter.PartSlot.Pants, $"{dataRoot}/Player/PantClass01.bmd");
            await _player.AddPartAsync(BmdCompositeCharacter.PartSlot.Gloves, $"{dataRoot}/Player/GloveClass01.bmd");
            await _player.AddPartAsync(BmdCompositeCharacter.PartSlot.Boots, $"{dataRoot}/Player/BootClass01.bmd");
            await _player.AddPartAsync(BmdCompositeCharacter.PartSlot.Helm, $"{dataRoot}/Player/HelmClass01.bmd");
            // One sword, right-hand slot (ParentBoneLink = RightHandBoneIndex = 42).
            await _player.AddPartAsync(BmdCompositeCharacter.PartSlot.Weapon2, $"{dataRoot}/Item/Sword01.bmd");

            AddChild(BuildBlobShadow(_player.Position, ground));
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
            foreach (var id in _scopeActors.Keys.Where(id => !desired.ContainsKey(id)).ToList())
            {
                _scopeActors[id].QueueFree();
                _scopeActors.Remove(id);
                GD.Print($"scope: actor {id:X4} removed");
            }

            foreach (var (id, info) in desired)
            {
                if (_scopeActors.TryGetValue(id, out var actor))
                {
                    // Logical position changed → glide there instead of snapping
                    // (the hero-facing/walk-action switch lives in the actor).
                    var target = new Vector3(info.x * TerrainSpike.Scale, 0, info.y * TerrainSpike.Scale);
                    var flatDelta = new Vector2(actor.Position.X - target.X, actor.Position.Z - target.Z);
                    if (flatDelta.Length() > 40f) // ~0.4 tile
                    {
                        float ground = _terrain.SampleHeight(info.x, info.y);
                        var walkTarget = new Vector3(target.X, ground - 87f, target.Z);
                        actor.BeginMoveTo(walkTarget,
                            info.isPlayer ? ActionWalkSword : NpcWalkAction,
                            info.isPlayer ? ActionIdleSword : NpcIdleAction);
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
            };
            PlaceActor(actor, x, y);
            AddChild(actor);

            if (isPlayer)
            {
                await actor.LoadSkeletonAsync($"{_dataRoot}/Player/player.bmd");

                // Equipment comes from the 18-byte appearance blob sent with
                // AddCharactersToScope; parts without a decoded piece keep the
                // default Class01 look.
                var look = AppearanceDecoder.Decode(appearance.Span);
                await actor.AddPartAsync(BmdCompositeCharacter.PartSlot.Body,
                    AppearanceDecoder.ResolveArmorPart(_dataRoot, "Armor", look.Armor) ?? $"{_dataRoot}/Player/ArmorClass01.bmd");
                await actor.AddPartAsync(BmdCompositeCharacter.PartSlot.Helm,
                    AppearanceDecoder.ResolveArmorPart(_dataRoot, "Helm", look.Helm) ?? $"{_dataRoot}/Player/HelmClass01.bmd");
                await actor.AddPartAsync(BmdCompositeCharacter.PartSlot.Pants,
                    AppearanceDecoder.ResolveArmorPart(_dataRoot, "Pant", look.Pants) ?? $"{_dataRoot}/Player/PantClass01.bmd");
                await actor.AddPartAsync(BmdCompositeCharacter.PartSlot.Gloves,
                    AppearanceDecoder.ResolveArmorPart(_dataRoot, "Glove", look.Gloves) ?? $"{_dataRoot}/Player/GloveClass01.bmd");
                await actor.AddPartAsync(BmdCompositeCharacter.PartSlot.Boots,
                    AppearanceDecoder.ResolveArmorPart(_dataRoot, "Boot", look.Boots) ?? $"{_dataRoot}/Player/BootClass01.bmd");
                var weapon = AppearanceDecoder.ResolveWeaponPart(_dataRoot, look.RightHand);
                if (weapon != null)
                    await actor.AddPartAsync(BmdCompositeCharacter.PartSlot.Weapon2, weapon);
                actor.ActionIndex = ActionIdleSword;
            }
            else
            {
                // NPC/monster: a self-contained BMD serves as its own skeleton
                // and body part — bone names align trivially with themselves.
                var model = ResolveNpcModel(npcType);
                await actor.LoadSkeletonAsync(model);
                await actor.AddPartAsync(BmdCompositeCharacter.PartSlot.Body, model);
            }
            actor.SetHeightSampler((tx, ty) => _terrain.SampleHeight(tx, ty));

            if (IsInstanceValid(actor))
            {
                float ground = _terrain.SampleHeight((int)(actor.Position.X / TerrainSpike.Scale), (int)(actor.Position.Z / TerrainSpike.Scale));
                AddChild(BuildBlobShadow(actor.Position, ground));
                _scopeActors[id] = actor;
                GD.Print($"scope: actor {id:X4} spawned ({(isPlayer ? "player" : $"npc {npcType}")}) at ({x},{y})");
            }
        }

        /// <summary>NPC type number → monster BMD, by name when known.</summary>
        private string ResolveNpcModel(ushort npcType)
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
            return $"{_dataRoot}/Monster/DarkSkeletonWarrior.bmd";
        }

        private void PlaceActor(BmdCompositeCharacter actor, byte x, byte y)
        {
            float ground = _terrain.SampleHeight(x, y);
            actor.Position = new Vector3(x * TerrainSpike.Scale, ground - 87f, y * TerrainSpike.Scale);
        }

        /// <summary>Server chat line (already marshalled to the main thread):
        /// renders it and blips a message sound when the file exists.</summary>
        private void OnChatMessage(byte type, string text)
        {
            if (GodotObject.IsInstanceValid(_chat))
                _chat.AddMessage(text, (UI.ChatBox.MessageType)Math.Min((int)type, 2));
            MuAudio.PlaySfx($"{_dataRoot}/Sound/Message.wav");
        }

        /// <summary>12-byte S6 item data: number at [0], group in [5] high nibble.</summary>
        private static byte[] MakeDemoItem(byte group, byte number)
        {
            var data = new byte[12];
            data[0] = number;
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
        private static MeshInstance3D BuildBlobShadow(Vector3 actorPosition, float groundY)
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
                Position = new Vector3(actorPosition.X, groundY + 0.5f, actorPosition.Z),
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
        private static readonly Vector3 ViewDirection = new Vector3(0.58f, 0.57f, 0.58f).Normalized();

        private void ReframeCamera()
        {
            if (_player?.Mesh == null)
                return;
            var aabb = _player.GetAabb();
            var center = _player.GlobalPosition + aabb.GetCenter();
            float radius = _closeup
                ? Mathf.Max(aabb.Size.Length() * 0.35f, 20f)
                : Mathf.Max(aabb.Size.Length() * 0.5f, 200f);
            float distance = radius / Mathf.Tan(Mathf.DegToRad(45f) * 0.5f) * 1.2f;
            _camera.GlobalPosition = center + ViewDirection * distance;
            _camera.LookAt(center, Vector3.Up);
        }

        // ───────────────────────── movement ─────────────────────────

        // Original client movement: 16-direction quantized facing, walk ~3 tiles/s,
        // run ~5 tiles/s, terrain-following height. MU world units: 1 tile = 100.
        private const float WalkSpeed = 300f;
        private const float RunSpeed = 520f;
        private bool _moving;
        private readonly bool _autoMove = OS.GetEnvironment("MU_SPIKE_AUTOMOVE") == "1";
        private float _elapsed;

        private static readonly int ActionIdleSword = (int)Client.Main.Models.PlayerAction.PlayerStopSword;   // 4
        private static readonly int ActionWalkSword = (int)Client.Main.Models.PlayerAction.PlayerWalkSword;   // 17
        private static readonly int ActionRunSword = (int)Client.Main.Models.PlayerAction.PlayerRunSword;     // 26

        // Monster BMDs keep the classic action order: 0 = idle stance,
        // 1 = walk. (The hero's action indices must NOT leak into NPCs —
        // Monster01 has only 7 actions and index 7 clamps onto the death pose.)
        private const int NpcIdleAction = 0;
        private const int NpcWalkAction = 1;

        private void UpdateMovement(double delta)
        {
            if (_player?.Mesh == null || _terrain == null)
                return;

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
                // Camera-space -> world-space on the ground plane.
                var forward = new Vector3(-ViewDirection.X, 0, -ViewDirection.Z).Normalized();
                var right = new Vector3(forward.Z, 0, -forward.X);
                var moveDir = (forward * -input.Y + right * input.X).Normalized();

                float speed = running ? RunSpeed : WalkSpeed;
                var next = _player.GlobalPosition + moveDir * speed * (float)delta;

                // Keep inside the 256x256 tile map.
                const float limit = 255f * TerrainSpike.Scale;
                next.X = Mathf.Clamp(next.X, 0, limit);
                next.Z = Mathf.Clamp(next.Z, 0, limit);

                // Terrain-follow: rest the mesh bottom (y ~87 in local space) on the ground.
                float ground = _terrain.SampleHeight(
                    (int)(next.X / TerrainSpike.Scale), (int)(next.Z / TerrainSpike.Scale));
                next.Y = ground - 87f;
                _player.GlobalPosition = next;

                // MU quantizes facing to 16 directions (22.5° steps).
                float heading = Mathf.Atan2(moveDir.X, moveDir.Z);
                float snapped = Mathf.Snapped(heading, Mathf.Pi / 8f);
                _player.Rotation = new Vector3(0, snapped + Mathf.Pi, 0);

                var targetAction = running ? ActionRunSword : ActionWalkSword;
                if (_player.ActionIndex != targetAction)
                    _player.ActionIndex = targetAction;
                _moving = true;

                ReportHeroWalk(moveDir, delta);
            }
            else if (_moving)
            {
                _moving = false;
                _player.ActionIndex = ActionIdleSword;
            }
        }

        /// <summary>
        /// Online only: periodically reports hero movement to the server as a
        /// one-step C3 0xD4 WalkRequest (source tile + MU 8-direction step).
        /// </summary>
        private void ReportHeroWalk(Vector3 moveDir, double delta)
        {
            if (!_isOnline || Net.GameSession.Client is not { ConnectionManager.IsConnected: true } client)
                return;
            _heroWalkReportTimer += delta;
            if (_heroWalkReportTimer < 0.25)
                return;
            _heroWalkReportTimer = 0;

            // Godot ground vector → MU 8-direction step (0 = north = y-1).
            float muAngle = Mathf.Atan2(moveDir.X, -moveDir.Z);
            int dir = ((int)Mathf.Round(muAngle / (Mathf.Pi / 4f)) % 8 + 8) % 8;
            byte startX = (byte)(_player.GlobalPosition.X / TerrainSpike.Scale);
            byte startY = (byte)(_player.GlobalPosition.Z / TerrainSpike.Scale);
            _ = client.SendWalkRequestAsync(startX, startY, new byte[] { (byte)dir });
        }

        /// <summary>Camera follows with the fixed MU oblique direction, smoothly.</summary>
        private void UpdateCameraFollow(double delta)
        {
            if (_player?.Mesh == null)
                return;

            var aabb = _player.GetAabb();
            var center = _player.GlobalPosition + aabb.GetCenter();

            // On the first pass (or after parts change) recompute the framing
            // distance from the bounding box; afterwards keep following only.
            if (!_cameraInitialized || _player.PartCount != _reframedPartCount)
            {
                _reframedPartCount = _player.PartCount;
                _cameraInitialized = true;
                float radius = _closeup
                    ? Mathf.Max(aabb.Size.Length() * 0.35f, 20f)
                    : Mathf.Max(aabb.Size.Length() * 0.5f, 200f);
                _cameraDistance = radius / Mathf.Tan(Mathf.DegToRad(45f) * 0.5f) * 1.2f;
            }

            var target = center + ViewDirection * _cameraDistance;
            _camera.GlobalPosition = _camera.GlobalPosition.Lerp(target, 1f - Mathf.Exp(-8f * (float)delta));
            _camera.LookAt(center, Vector3.Up);
        }

        // Self-capture frames from the viewport (enabled via MU_SPIKE_CAPTURE=1).
        private double _captureTimer;
        private int _captures;
        private readonly bool _captureEnabled = OS.GetEnvironment("MU_SPIKE_CAPTURE") == "1";

        public override void _Process(double delta)
        {
            UpdateMovement(delta);
            UpdateCameraFollow(delta);

            _captureTimer += delta;
            // Capture only once the composite character mesh exists, so frames
            // actually contain the animated actor (loading takes a few seconds).
            if (_captureEnabled && _player?.Mesh != null && _captures < 6 && _captureTimer >= 1.2)
            {
                _captureTimer = 0;
                // Headless runs use the dummy renderer: GetTexture() is null there.
                var tex = GetViewport().GetTexture();
                var img = tex?.GetImage();
                if (img == null)
                {
                    GD.PrintErr("capture unavailable (headless/dummy renderer)");
                    _captures = 6; // stop retrying every frame
                }
                else
                {
                    img.SavePng($"/tmp/mu_migrate/cap_{_captures}.png");
                    _captures++;
                    if (_captures == 6)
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
            _hud.SetInfoText($"{(_isOnline ? $"ONLINE id={_state.Id:X4}" : "offline demo")} | parts={_player?.PartCount} | action={action} frames={frames} | fps={Engine.GetFramesPerSecond()}");
            // Live vitals from the shared CharacterState (Client.Core).
            float expPercent = _state.ExperienceForNextLevel > 0
                ? 100f * _state.Experience / (float)_state.ExperienceForNextLevel
                : 0f;
            _hud.SetVitals(
                hp: _state.CurrentHealth, maxHp: _state.MaximumHealth,
                mp: _state.CurrentMana, maxMp: _state.MaximumMana,
                expPercent: expPercent);
        }

        public override void _Input(InputEvent @event)
        {
            if (@event is InputEventKey { Pressed: true } key)
            {
                if (key.Keycode == Key.B && GodotObject.IsInstanceValid(_shop))
                    _shop.Visible = !_shop.Visible;
                else if (key.Keycode == Key.S && GodotObject.IsInstanceValid(_skills))
                    _skills.Visible = !_skills.Visible;
                else if (key.Keycode == Key.I && GodotObject.IsInstanceValid(_inventory))
                {
                    _inventory.Visible = !_inventory.Visible;
                    if (_inventory.Visible)
                        _inventory.RefreshFrom(_state);
                }
                else if (key.Keycode == Key.Right)
                    _player?.NextAction();
                else if (key.Keycode == Key.Left)
                    _player?.PrevAction();
                else if (key.Keycode == Key.F)
                    _player?.ToggleFlipV();
            }
        }
    }
}
