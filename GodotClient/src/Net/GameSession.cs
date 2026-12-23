// GodotClient/src/Net/GameSession.cs
// Cross-scene session context: survives scene changes (static), carries the
// credentials, the ConnectServer handshake results and the network client
// into the character selection / game scenes.

using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

namespace MuGodotClient.Net
{
    public static class GameSession
    {
        /// <summary>The live ConnectServer connection, when the player came online.</summary>
        public static MuNetworkClient Client { get; private set; }

        /// <summary>Account credentials for the GameServer login.</summary>
        public static string Username { get; set; } = string.Empty;
        public static string Password { get; set; } = string.Empty;

        /// <summary>The game-server endpoint the ConnectServer handed back.</summary>
        public static string GameServerHost { get; private set; }
        public static ushort GameServerPort { get; private set; }
        public static byte SelectedServerId { get; private set; }

        public static bool HasGameServerInfo => GameServerHost != null;

        public static event Action<string> Status = _ => { };

        /// <summary>A chat/notice line arrived from the game server (0x0D).</summary>
        public static event Action<byte, string> ChatMessageReceived = (_, _) => { };

        /// <summary>The inventory list arrived (0xF3 0x10); items are in CharacterState.</summary>
        public static event Action<int> InventoryReceived = _ => { };

        /// <summary>An item move was confirmed by the server (0x24 ItemMoved).</summary>
        public static event Action? ItemMoveConfirmed;

        /// <summary>One entry of the skill list (0xF3 0x11).</summary>
        public readonly record struct SkillListEntry(byte QuickSlotIndex, byte SkillNumber, byte Level);

        /// <summary>The skill list arrived (0xF3 0x11).</summary>
        public static event Action<IReadOnlyList<SkillListEntry>>? SkillListReceived;

        /// <summary>One purchasable item of an NPC store (0x31).</summary>
        public readonly record struct StoreItem(byte ShopSlot, byte[] ItemData);

        /// <summary>An NPC store's wares arrived (0x31 StoreItemList).</summary>
        public static event Action<IReadOnlyList<StoreItem>>? StoreListReceived;

        private static TaskCompletionSource<bool> _gameServerInfoReady;

        public static void BindClient(MuNetworkClient client, byte selectedServerId)
        {
            Client = client;
            SelectedServerId = selectedServerId;
            _gameServerInfoReady = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            client.ConnectionInfoReceived += info =>
            {
                GameServerHost = info.Host;
                GameServerPort = info.Port;
                Status($"game server resolved: {info.Host}:{info.Port}");
                _gameServerInfoReady?.TrySetResult(true);
            };
        }

        /// <summary>Waits for the ConnectServer's connection-info answer.</summary>
        public static async Task<bool> WaitForGameServerInfoAsync(int timeoutMs)
        {
            if (HasGameServerInfo)
                return true;
            if (_gameServerInfoReady == null)
                return false;
            var completed = await Task.WhenAny(_gameServerInfoReady.Task, Task.Delay(timeoutMs));
            return completed == _gameServerInfoReady.Task && HasGameServerInfo;
        }

        /// <summary>
        /// Registers the core in-world packet handlers (player id, character
        /// vitals, scope population, server messages) on the client's router,
        /// driving the shared CharacterState + ScopeManager. Used by the game
        /// scene after entering the world and by the network smoke to verify
        /// the whole wire round-trip.
        /// </summary>
        public static void AttachInGameHandlers(MuNetworkClient client, Client.Main.Core.Client.CharacterState state,
            Client.Main.Core.Client.ScopeManager? scope = null)
        {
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
                byte x = span[4], y = span[5], mapId = span[6];
                ulong exp = BinaryPrimitives.ReadUInt64BigEndian(span.Slice(8, 8));
                ulong expNext = BinaryPrimitives.ReadUInt64BigEndian(span.Slice(16, 8));
                ushort hp = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(34, 2));
                ushort maxHp = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(36, 2));
                ushort mp = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(38, 2));
                ushort maxMp = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(40, 2));

                RunOnMainThread(() =>
                {
                    state.MapId = mapId;
                    state.Experience = exp;
                    state.ExperienceForNextLevel = expNext;
                    state.CurrentHealth = hp;
                    state.MaximumHealth = maxHp;
                    state.CurrentMana = mp;
                    state.MaximumMana = maxMp;
                    GD.Print($"gs: character info map={mapId} pos=({x},{y}) hp={hp}/{maxHp} mp={mp}/{maxMp} exp={exp}/{expNext}");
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
                    if (scope.GetScopeObjectByMaskedId(masked) is { } obj)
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
        }

        private static void RunOnMainThread(Action action) =>
            global::Client.Main.CoreRuntime.ScheduleOnMainThread(action);

        public static void Reset()
        {
            _ = Client?.DisposeAsync();
            Client = null;
            GameServerHost = null;
            GameServerPort = 0;
            SelectedServerId = 0;
            _gameServerInfoReady = null;
        }
    }
}
