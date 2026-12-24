// GodotClient/src/Net/GameSession.cs
// Cross-scene session context: survives scene changes (static), carries the
// credentials, the ConnectServer handshake results and the network client
// into the character selection / game scenes.

using System;
using System.Buffers;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MUnique.OpenMU.Network.Packets;
using MUnique.OpenMU.Network.Packets.ServerToClient;

namespace MuGodotClient.Net
{
    public static class GameSession
    {
        /// <summary>The live ConnectServer connection, when the player came online.</summary>
        public static MuNetworkClient Client { get; private set; }

        /// <summary>Shared state/scope for the online session — created at
        /// login, owned by the game scene afterwards.</summary>
        public static Client.Main.Core.Client.CharacterState State { get; private set; }
        public static Client.Main.Core.Client.ScopeManager Scope { get; private set; }

        /// <summary>Account credentials for the GameServer login.</summary>
        public static string Username { get; set; } = string.Empty;
        public static string Password { get; set; } = string.Empty;

        /// <summary>The game-server endpoint the ConnectServer handed back.</summary>
        public static string GameServerHost { get; private set; }
        public static ushort GameServerPort { get; private set; }
        public static ushort SelectedServerId { get; private set; }
        public static CharacterClassNumber SelectedClass { get; private set; }
        public static byte[] SelectedAppearance { get; private set; } = Array.Empty<byte>();

        public static bool HasGameServerInfo => GameServerHost != null;

        /// <summary>保存选角预览中的职业与装备外观，供游戏场景构建主角。</summary>
        public static void SelectCharacter(RosterEntry entry)
        {
            SelectedClass = entry.Class;
            SelectedAppearance = entry.Appearance != null
                ? (byte[])entry.Appearance.Clone()
                : Array.Empty<byte>();
        }

        public static event Action<string> Status = _ => { };

        /// <summary>A chat/notice line arrived from the game server (0x0D).</summary>
        public static event Action<byte, string> ChatMessageReceived = (_, _) => { };

        /// <summary>The inventory list arrived (0xF3 0x10); items are in CharacterState.</summary>
        public static event Action<int> InventoryReceived = _ => { };
        public static event Action<byte, byte, byte?> HeroRelocated;
        public static event Action MapChangeReceived;
        public static event Action InventoryZenChanged;

        public readonly record struct SkillEffectEvent(ushort CasterId, ushort SkillId, ushort TargetId,
            byte TargetX, byte TargetY, bool Area);
        public readonly record struct HitEffectEvent(ushort TargetId, uint HealthDamage, uint ShieldDamage,
            byte DamageKind, bool Double, bool Triple, float? HealthFraction, float? ShieldFraction);
        public readonly record struct BuffEffectEvent(byte EffectId, ushort PlayerId, bool Active);
        public readonly record struct EntityKilledEvent(ushort KilledId, ushort KillerId, ushort SkillId);

        public static event Action<SkillEffectEvent> SkillEffectReceived = _ => { };
        public static event Action<HitEffectEvent> HitEffectReceived = _ => { };
        public static event Action<BuffEffectEvent> BuffEffectReceived = _ => { };
        public static event Action<EntityKilledEvent> EntityKilledReceived = _ => { };
        public static event Action<ushort> LevelUpReceived = _ => { };
        public static event Action<ushort, uint> ExperienceOrbReceived = (_, _) => { };

        /// <summary>An item move was confirmed by the server (0x24 ItemMoved).</summary>
        public static event Action? ItemMoveConfirmed;

        /// <summary>One entry of the skill list (0xF3 0x11).</summary>
        public readonly record struct SkillListEntry(byte QuickSlotIndex, byte SkillNumber, byte Level);

        public static IReadOnlyList<SkillListEntry> Skills { get; private set; } = Array.Empty<SkillListEntry>();

        /// <summary>The skill list arrived (0xF3 0x11).</summary>
        public static event Action<IReadOnlyList<SkillListEntry>>? SkillListReceived;

        /// <summary>One purchasable item of an NPC store (0x31).</summary>
        public readonly record struct StoreItem(byte ShopSlot, byte[] ItemData);

        /// <summary>An NPC store's wares arrived (0x31 StoreItemList).</summary>
        public static event Action<IReadOnlyList<StoreItem>>? StoreListReceived;

        private static TaskCompletionSource<bool> _gameServerInfoReady;
        private static TaskCompletionSource<bool> _worldReady;

        public static void BindClient(MuNetworkClient client, ushort selectedServerId)
        {
            Client = client;
            SelectedServerId = selectedServerId;
            // The login scene runs before the game scene injects the logger
            // factory into CoreRuntime — fall back to the null logger.
            var factory = global::Client.Main.CoreRuntime.AppLoggerFactory
                ?? Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance;
            State = new Client.Main.Core.Client.CharacterState(factory);
            Scope = new Client.Main.Core.Client.ScopeManager(factory, State);
            var gameServerInfoReady = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            _gameServerInfoReady = gameServerInfoReady;
            _worldReady = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            AttachInGameHandlers(client, State, Scope);
            client.ConnectionInfoReceived += info =>
            {
                global::Client.Main.CoreRuntime.ScheduleOnMainThread(() =>
                {
                    if (Client != client)
                        return;
                    GameServerHost = info.Host;
                    GameServerPort = info.Port;
                    Status($"game server resolved: {info.Host}:{info.Port}");
                    gameServerInfoReady.TrySetResult(true);
                });
            };
        }

        /// <summary>Waits for the ConnectServer's connection-info answer.</summary>
        public static async Task<bool> WaitForGameServerInfoAsync(int timeoutMs)
        {
            if (HasGameServerInfo)
                return true;
            var ready = _gameServerInfoReady;
            if (ready == null)
                return false;
            var completed = await Task.WhenAny(ready.Task, Task.Delay(timeoutMs));
            return completed == ready.Task && await ready.Task;
        }

        public static async Task WaitForWorldAsync(TimeSpan timeout)
        {
            if (_worldReady == null || !await _worldReady.Task.WaitAsync(timeout))
                throw new InvalidOperationException("游戏会话已结束");
        }

        /// <summary>
        /// Registers the core in-world packet handlers (player id, character
        /// vitals, scope population, server messages) on the client's router,
        /// driving the shared CharacterState and ScopeManager.
        /// </summary>
        public static void AttachInGameHandlers(MuNetworkClient client, Client.Main.Core.Client.CharacterState state,
            Client.Main.Core.Client.ScopeManager? scope = null)
        {
            bool ownsSession = client == Client && state == State;
            var worldReady = ownsSession ? _worldReady : null;
            bool levelSeen = false;

            void RunOnMainThread(Action action) =>
                global::Client.Main.CoreRuntime.ScheduleOnMainThread(() =>
                {
                    if (!ownsSession || client == Client)
                        action();
                });

            // GameServerEntered (C1 F1 00): big-endian player id at [5].
            client.Router.Register(0xF1, 0x00, packet =>
            {
                var span = packet.FirstSpan;
                if (span.Length < 7)
                    return Task.CompletedTask;
                ushort playerId = BinaryPrimitives.ReadUInt16BigEndian(span.Slice(5, 2));
                RunOnMainThread(() =>
                {
                    state.Id = (ushort)(playerId & 0x7FFF);
                    GD.Print($"gs: entered world, player id {playerId:X4}");
                });
                return Task.CompletedTask;
            });

            // CharacterInformation (C3 F3 03, 72 bytes): mixed endianness —
            // experience fields are big-endian longs, the vitals block is
            // little-endian shorts (layout from OpenMU ServerToClientPackets.xml).
            client.Router.Register(0xF3, 0x03, packet =>
            {
                var span = packet.FirstSpan;
                if (span.Length < 50)
                    return Task.CompletedTask;
                byte x = span[4], y = span[5], mapId = span[6], direction = span[7];
                ulong exp = BinaryPrimitives.ReadUInt64BigEndian(span.Slice(8, 8));
                ulong expNext = BinaryPrimitives.ReadUInt64BigEndian(span.Slice(16, 8));
                ushort hp = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(34, 2));
                ushort maxHp = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(36, 2));
                ushort mp = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(38, 2));
                ushort maxMp = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(40, 2));

                RunOnMainThread(() =>
                {
                    state.MapId = mapId;
                    state.PositionX = x;
                    state.PositionY = y;
                    state.Direction = direction;
                    state.Experience = exp;
                    state.ExperienceForNextLevel = expNext;
                    state.CurrentHealth = hp;
                    state.MaximumHealth = maxHp;
                    state.CurrentMana = mp;
                    state.MaximumMana = maxMp;
                    worldReady?.TrySetResult(true);
                    GD.Print($"gs: character info map={mapId} pos=({x},{y}) hp={hp}/{maxHp} mp={mp}/{maxMp} exp={exp}/{expNext}");
                });
                return Task.CompletedTask;
            });

            client.Router.Register(MapChanged.Code, MapChanged.SubCode, packet =>
            {
                if (packet.Length < MapChanged.Length)
                    return Task.CompletedTask;

                MapChanged change = (Memory<byte>)packet.ToArray();
                ushort mapId = change.MapNumber;
                byte x = change.PositionX, y = change.PositionY, direction = change.Rotation;
                bool isMapChange = change.IsMapChange;
                RunOnMainThread(() =>
                {
                    bool reloadScope = isMapChange || state.MapId != mapId;
                    state.MapId = mapId;
                    state.PositionX = x;
                    state.PositionY = y;
                    state.Direction = direction;
                    state.EndTeleport();
                    if (reloadScope)
                    {
                        // Scope packets queued after this notification belong to the destination.
                        scope?.ClearScope(clearSelf: true);
                        MapChangeReceived?.Invoke();
                    }
                    else
                    {
                        HeroRelocated?.Invoke(x, y, direction);
                    }
                    GD.Print($"gs: map change map={mapId} pos=({x},{y}) dir={direction} resetScope={reloadScope}");
                });
                return Task.CompletedTask;
            });

            // AddCharactersToScope (C2 0x12): 36-byte entries — id (BE),
            // x/y, 18-byte appearance, name, target x/y, rotation/hero state.
            client.Router.Register(0x12, MuPacketRouter.NoSubCode, packet =>
            {
                if (scope == null)
                    return Task.CompletedTask;
                var span = packet.FirstSpan;
                if (span.Length < 5)
                    return Task.CompletedTask;
                int count = span[4];
                const int entrySize = 36;
                for (int i = 0; i < count; i++)
                {
                    int pos = 5 + i * entrySize;
                    if (pos + entrySize > span.Length)
                        break;
                    var entry = span.Slice(pos, entrySize);
                    ushort id = BinaryPrimitives.ReadUInt16BigEndian(entry.Slice(0, 2));
                    byte x = entry[2], y = entry[3];
                    var appearance = entry.Slice(4, 18).ToArray();
                    string name = System.Text.Encoding.UTF8.GetString(entry.Slice(22, 10)).TrimEnd('\0');
                    byte rotation = (byte)(entry[34] & 0x0F);
                    ushort masked = (ushort)(id & 0x7FFF);
                    RunOnMainThread(() =>
                    {
                        scope.AddOrUpdatePlayerInScope(masked, id, x, y, name);
                        if (scope.GetScopeObjectByMaskedId(masked) is Client.Main.Core.Models.PlayerScopeObject player)
                            player.AppearanceData = appearance;
                        GD.Print($"gs: scope player '{name}' id={id:X4} at ({x},{y}) rot={rotation}");
                    });
                }
                return Task.CompletedTask;
            });

            // AddNpcsToScope (C2 0x13): 10-byte entries — id (BE), type number
            // (BE), x/y, target x/y, rotation, effect count.
            client.Router.Register(0x13, MuPacketRouter.NoSubCode, packet =>
            {
                if (scope == null)
                    return Task.CompletedTask;
                var span = packet.FirstSpan;
                if (span.Length < 5)
                    return Task.CompletedTask;
                int count = span[4];
                const int entrySize = 10;
                for (int i = 0; i < count; i++)
                {
                    int pos = 5 + i * entrySize;
                    if (pos + entrySize > span.Length)
                        break;
                    var entry = span.Slice(pos, entrySize);
                    ushort id = BinaryPrimitives.ReadUInt16BigEndian(entry.Slice(0, 2));
                    ushort typeNumber = BinaryPrimitives.ReadUInt16BigEndian(entry.Slice(2, 2));
                    byte x = entry[4], y = entry[5];
                    byte rotation = (byte)(entry[8] & 0x0F);
                    ushort masked = (ushort)(id & 0x7FFF);
                    RunOnMainThread(() =>
                    {
                        scope.AddOrUpdateNpcInScope(masked, id, x, y, typeNumber);
                        GD.Print($"gs: scope npc type={typeNumber} id={id:X4} at ({x},{y}) rot={rotation}");
                    });
                }
                return Task.CompletedTask;
            });

            // MapObjectOutOfScope (C1 0x14): count and big-endian object IDs.
            client.Router.Register(0x14, MuPacketRouter.NoSubCode, packet =>
            {
                var span = packet.FirstSpan;
                if (scope == null || span.Length < 4 || span.Length < 4 + span[3] * 2)
                    return Task.CompletedTask;

                var ids = new ushort[span[3]];
                for (int i = 0; i < ids.Length; i++)
                    ids[i] = (ushort)(BinaryPrimitives.ReadUInt16BigEndian(span.Slice(4 + i * 2, 2)) & 0x7FFF);
                RunOnMainThread(() =>
                {
                    foreach (ushort id in ids)
                        scope.RemoveObjectFromScope(id);
                });
                return Task.CompletedTask;
            });

            // ObjectWalked (C1 0xD4): another entity walks — id (BE), target
            // x/y, rotation. The scope object's logical position jumps to the
            // target; the Godot actor interpolates visually.
            client.Router.Register(0xD4, MuPacketRouter.NoSubCode, packet =>
            {
                if (scope == null)
                    return Task.CompletedTask;
                var span = packet.FirstSpan;
                if (span.Length < 8)
                    return Task.CompletedTask;
                ushort id = BinaryPrimitives.ReadUInt16BigEndian(span.Slice(3, 2));
                byte targetX = span[5], targetY = span[6];
                byte rotation = (byte)(span[7] & 0x0F);
                ushort masked = (ushort)(id & 0x7FFF);
                RunOnMainThread(() =>
                {
                    if (scope.GetScopeObjectByMaskedId(masked) is { } obj)
                    {
                        obj.PositionX = targetX;
                        obj.PositionY = targetY;
                        if (obj is Client.Main.Core.Models.NpcScopeObject npc)
                            npc.Direction = rotation;
                        GD.Print($"gs: object {id:X4} walked to ({targetX},{targetY}) rot={rotation}");
                    }
                });
                return Task.CompletedTask;
            });

            // ObjectMoved (C1 0x15): instant relocation — id (BE), x/y.
            client.Router.Register(0x15, MuPacketRouter.NoSubCode, packet =>
            {
                if (scope == null)
                    return Task.CompletedTask;
                var span = packet.FirstSpan;
                if (span.Length < 7)
                    return Task.CompletedTask;
                ushort id = BinaryPrimitives.ReadUInt16BigEndian(span.Slice(3, 2));
                byte x = span[5], y = span[6];
                ushort masked = (ushort)(id & 0x7FFF);
                RunOnMainThread(() =>
                {
                    if (masked == state.Id)
                    {
                        state.PositionX = x;
                        state.PositionY = y;
                        if (ownsSession)
                            HeroRelocated?.Invoke(x, y, null);
                    }
                    else if (scope.GetScopeObjectByMaskedId(masked) is { } obj)
                    {
                        obj.PositionX = x;
                        obj.PositionY = y;
                        GD.Print($"gs: object {id:X4} moved instantly to ({x},{y})");
                    }
                });
                return Task.CompletedTask;
            });

            // CharacterInventory (0xF3 0x10, C3/C4 header): item count after
            // the sub-code, then count × (slot byte + 12-byte item data).
            // Items land in the shared CharacterState; the UI reads from there.
            client.Router.Register(0xF3, 0x10, packet =>
            {
                var span = packet.FirstSpan;
                int codeIndex = span[0] is 0xC2 or 0xC4 ? 3 : 2;
                if (span.Length < codeIndex + 3)
                    return Task.CompletedTask;
                int count = span[codeIndex + 2];
                int pos = codeIndex + 3;

                var items = new List<(byte Slot, byte[] Data)>(count);
                for (int i = 0; i < count; i++)
                {
                    if (pos + 13 > span.Length)
                        break;
                    var slot = span[pos];
                    var data = span.Slice(pos + 1, 12).ToArray();
                    items.Add((slot, data));
                    pos += 13;
                }

                RunOnMainThread(() =>
                {
                    state.ClearInventory();
                    foreach (var (slot, data) in items)
                        state.AddOrUpdateInventoryItem(slot, data);
                    GD.Print($"gs: inventory received: {items.Count} items");
                    InventoryReceived?.Invoke(items.Count);
                });
                return Task.CompletedTask;
            });

            // ItemMoved (C3 0x24): the server confirmed a move — target
            // storage, target slot, then the 12-byte item data. The pending
            // move stashed in CharacterState tells us the source slot.
            client.Router.Register(0x24, MuPacketRouter.NoSubCode, packet =>
            {
                var span = packet.FirstSpan;
                if (span.Length < 17)
                    return Task.CompletedTask;
                byte targetStorage = span[3];
                byte targetSlot = span[4];
                var data = span.Slice(5, 12).ToArray();

                RunOnMainThread(() =>
                {
                    if (targetStorage == 0 // ItemStorageKind.Inventory
                        && state.TryConsumePendingInventoryMove(out byte fromSlot, out byte _)
                        && fromSlot != targetSlot)
                    {
                        state.RemoveInventoryItem(fromSlot);
                    }
                    state.AddOrUpdateInventoryItem(targetSlot, data);
                    GD.Print($"gs: item moved to slot {targetSlot}");
                    ItemMoveConfirmed?.Invoke();
                });
                return Task.CompletedTask;
            });

            // SkillListUpdate (C1 F3 11): count@4, listType@5, then count ×
            // 4-byte entries — quick-slot index, big-endian
            // (number << 8 | (number & 7) | level << 3), padding.
            client.Router.Register(0xF3, 0x11, packet =>
            {
                var span = packet.FirstSpan;
                if (span.Length < 6)
                    return Task.CompletedTask;
                int count = span[4];
                var entries = new List<SkillListEntry>(count);
                for (int i = 0; i < count; i++)
                {
                    int pos = 6 + i * 4;
                    if (pos + 4 > span.Length)
                        break;
                    byte quickSlot = span[pos];
                    ushort packed = BinaryPrimitives.ReadUInt16BigEndian(span.Slice(pos + 1, 2));
                    byte number = (byte)(packed >> 8);
                    byte level = (byte)((packed >> 3) & 0x1F);
                    entries.Add(new SkillListEntry(quickSlot, number, level));
                }

                RunOnMainThread(() =>
                {
                    GD.Print($"gs: skill list received: {entries.Count} skills");
                    if (ownsSession)
                        Skills = entries;
                    SkillListReceived?.Invoke(entries);
                });
                return Task.CompletedTask;
            });

            // StoreItemList (C2 0x31): window type@4, count@5, then
            // count × (shop slot + 12-byte item data).
            client.Router.Register(0x31, MuPacketRouter.NoSubCode, packet =>
            {
                var span = packet.FirstSpan;
                if (span.Length < 6)
                    return Task.CompletedTask;
                int count = span[5];
                var items = new List<StoreItem>(count);
                for (int i = 0; i < count; i++)
                {
                    int pos = 6 + i * 13;
                    if (pos + 13 > span.Length)
                        break;
                    items.Add(new StoreItem(span[pos], span.Slice(pos + 1, 12).ToArray()));
                }
                RunOnMainThread(() =>
                {
                    GD.Print($"gs: store list received: {items.Count} wares");
                    StoreListReceived?.Invoke(items);
                });
                return Task.CompletedTask;
            });

            // ItemBought (C3 0x32): inventory slot@3, item data@4..15.
            client.Router.Register(0x32, MuPacketRouter.NoSubCode, packet =>
            {
                var span = packet.FirstSpan;
                if (span.Length < 16)
                    return Task.CompletedTask; // failure responses are shorter
                byte inventorySlot = span[3];
                var data = span.Slice(4, 12).ToArray();
                RunOnMainThread(() =>
                {
                    state.AddOrUpdateInventoryItem(inventorySlot, data);
                    GD.Print($"gs: item bought into slot {inventorySlot}");
                    InventoryReceived?.Invoke(1);
                });
                return Task.CompletedTask;
            });

            // InventoryMoneyUpdate (C1 0x22, sub-code FE): big-endian Zen@4.
            // Note: the router treats 0x22 as sub-code-less in GS mode (the
            // third byte is a value for the add/remove variants), so the FE
            // discriminator is checked here.
            client.Router.Register(0x22, MuPacketRouter.NoSubCode, packet =>
            {
                var span = packet.FirstSpan;
                if (span.Length < 8 || span[3] != 0xFE)
                    return Task.CompletedTask;
                uint zen = BinaryPrimitives.ReadUInt32BigEndian(span.Slice(4, 4));
                RunOnMainThread(() =>
                {
                    state.UpdateInventoryZen(zen);
                    InventoryZenChanged?.Invoke();
                    GD.Print($"gs: zen updated to {zen}");
                });
                return Task.CompletedTask;
            });

            // ServerMessage (C1 0D): [3] message type (0 golden center,
            // 1 blue normal, 2 guild notice), [4..] null-terminated text.
            client.Router.Register(0x0D, MuPacketRouter.NoSubCode, packet =>
            {
                var span = packet.FirstSpan;
                if (span.Length < 5)
                    return Task.CompletedTask;
                byte type = span[3];
                int end = span[4..].IndexOf((byte)0);
                if (end < 0)
                    end = span.Length - 4;
                string text = System.Text.Encoding.UTF8.GetString(span.Slice(4, end)).TrimEnd('\0');
                RunOnMainThread(() =>
                {
                    ChatMessageReceived?.Invoke(type, text);
                    GD.Print($"gs: chat[{type}] {text}");
                });
                return Task.CompletedTask;
            });

            client.Router.Register(0x11, MuPacketRouter.NoSubCode, packet =>
            {
                if (packet.Length < MUnique.OpenMU.Network.Packets.ServerToClient.ObjectHit.Length)
                    return Task.CompletedTask;
                ushort objectId;
                uint healthDamage;
                uint shieldDamage;
                byte damageKind;
                bool doubleDamage;
                bool tripleDamage;
                float? healthFraction = null;
                float? shieldFraction = null;

                if (packet.Length >= MUnique.OpenMU.Network.Packets.ServerToClient.ObjectHitExtended.Length)
                {
                    MUnique.OpenMU.Network.Packets.ServerToClient.ObjectHitExtended hit =
                        (Memory<byte>)packet.ToArray();
                    objectId = hit.ObjectId;
                    healthDamage = hit.HealthDamage;
                    shieldDamage = hit.ShieldDamage;
                    damageKind = (byte)hit.Kind;
                    doubleDamage = hit.IsDoubleDamage;
                    tripleDamage = hit.IsTripleDamage;
                    // OpenMU 用 0..250 表示剩余比例，0xFF 表示该目标没有可上报的血量。
                    if (hit.HealthStatus != byte.MaxValue)
                        healthFraction = Math.Clamp(hit.HealthStatus / 250f, 0f, 1f);
                    if (hit.ShieldStatus != byte.MaxValue)
                        shieldFraction = Math.Clamp(hit.ShieldStatus / 250f, 0f, 1f);
                }
                else
                {
                    MUnique.OpenMU.Network.Packets.ServerToClient.ObjectHit hit =
                        (Memory<byte>)packet.ToArray();
                    objectId = hit.ObjectId;
                    healthDamage = hit.HealthDamage;
                    shieldDamage = hit.ShieldDamage;
                    damageKind = (byte)hit.Kind;
                    doubleDamage = hit.IsDoubleDamage;
                    tripleDamage = hit.IsTripleDamage;
                }

                var item = new HitEffectEvent((ushort)(objectId & 0x7FFF), healthDamage,
                    shieldDamage, damageKind, doubleDamage, tripleDamage, healthFraction, shieldFraction);
                RunOnMainThread(() => HitEffectReceived(item));
                return Task.CompletedTask;
            });

            client.Router.Register(0x17, MuPacketRouter.NoSubCode, packet =>
            {
                if (packet.Length < MUnique.OpenMU.Network.Packets.ServerToClient.ObjectGotKilled.Length)
                    return Task.CompletedTask;
                MUnique.OpenMU.Network.Packets.ServerToClient.ObjectGotKilled death =
                    (Memory<byte>)packet.ToArray();
                ushort killed = (ushort)(death.KilledId & 0x7FFF);
                ushort killer = (ushort)(death.KillerId & 0x7FFF);
                ushort skillId = death.SkillId;
                RunOnMainThread(() =>
                {
                    if (killed == state.Id || killed == (state.Id & 0x7FFF))
                        state.UpdateCurrentHealthShield(0, 0);
                    else
                        scope?.RemoveObjectFromScope(killed);
                    EntityKilledReceived(new EntityKilledEvent(killed, killer, skillId));
                    GD.Print($"gs: object {killed:X4} killed by {killer:X4} skill={skillId}");
                });
                return Task.CompletedTask;
            });

            client.Router.Register(0x19, MuPacketRouter.NoSubCode, packet =>
            {
                if (packet.Length < SkillAnimation.Length)
                    return Task.CompletedTask;
                SkillAnimation animation = (Memory<byte>)packet.ToArray();
                var item = new SkillEffectEvent(animation.PlayerId, animation.SkillId,
                    animation.TargetId, 0, 0, false);
                RunOnMainThread(() => SkillEffectReceived(item));
                return Task.CompletedTask;
            });

            client.Router.Register(0x1E, MuPacketRouter.NoSubCode, packet =>
            {
                if (packet.Length < AreaSkillAnimation.Length)
                    return Task.CompletedTask;
                AreaSkillAnimation animation = (Memory<byte>)packet.ToArray();
                var item = new SkillEffectEvent(animation.PlayerId, animation.SkillId, 0,
                    animation.PointX, animation.PointY, true);
                RunOnMainThread(() => SkillEffectReceived(item));
                return Task.CompletedTask;
            });

            client.Router.Register(0x07, MuPacketRouter.NoSubCode, packet =>
            {
                if (packet.Length < MagicEffectStatus.Length)
                    return Task.CompletedTask;
                MagicEffectStatus status = (Memory<byte>)packet.ToArray();
                var item = new BuffEffectEvent(status.EffectId, status.PlayerId, status.IsActive);
                RunOnMainThread(() => BuffEffectReceived(item));
                return Task.CompletedTask;
            });

            client.Router.Register(0xF3, 0x05, packet =>
            {
                if (packet.Length < CharacterLevelUpdate.Length)
                    return Task.CompletedTask;
                CharacterLevelUpdate update = (Memory<byte>)packet.ToArray();
                RunOnMainThread(() =>
                {
                    bool leveledUp = levelSeen && update.Level > state.Level;
                    levelSeen = true;
                    ulong nextExperience = (ulong)(update.Level + 9) * update.Level * update.Level * 10UL;
                    state.UpdateLevelAndExperience(update.Level, state.Experience, nextExperience,
                        update.LevelUpPoints);
                    if (leveledUp)
                        LevelUpReceived(update.Level);
                });
                return Task.CompletedTask;
            });

            client.Router.Register(0x16, MuPacketRouter.NoSubCode, packet =>
            {
                if (packet.Length < ExperienceGained.Length)
                    return Task.CompletedTask;
                ExperienceGained gained = (Memory<byte>)packet.ToArray();
                uint amount = gained.AddedExperience;
                state.AddExperience(amount);
                RunOnMainThread(() => ExperienceOrbReceived(gained.KilledObjectId, amount));
                return Task.CompletedTask;
            });
        }

        public static void Reset()
        {
            var client = Client;
            Client = null;
            State = null;
            Scope = null;
            Skills = Array.Empty<SkillListEntry>();
            Username = Password = string.Empty;
            GameServerHost = null;
            GameServerPort = 0;
            SelectedServerId = 0;
            SelectedClass = default;
            SelectedAppearance = Array.Empty<byte>();
            _gameServerInfoReady?.TrySetResult(false);
            _worldReady?.TrySetResult(false);
            _gameServerInfoReady = null;
            _worldReady = null;
            _ = client?.DisposeAsync();
        }
    }
}
