// GodotClient/src/Net/MuNetworkClient.cs
// Ported skeleton of Client.Main/Networking/NetworkManager.cs:
// owns the connection manager + packet router and exposes typed helpers.
// Two modes: ConnectServer (plain list/info queries) and GameServer
// (SimpleModulus+Xor32 encrypted pipeline, XOR3-credential login,
// character list parsing — wire layout mirrors the S6 handlers in
// Client.Core/Networking/PacketHandling/Handlers/MiscGamePacketHandler.cs).

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MUnique.OpenMU.Network;
using MUnique.OpenMU.Network.Packets;
using MUnique.OpenMU.Network.Packets.ConnectServer;
using MUnique.OpenMU.Network.Packets.ServerToClient;
using MUnique.OpenMU.Network.Xor;
using Client.Main.Networking.PacketHandling;
using CharacterClassNumber = MUnique.OpenMU.Network.Packets.CharacterClassNumber;

namespace MuGodotClient.Net
{
    /// <summary>One entry of the ConnectServer's game-server list.</summary>
    public readonly record struct ServerEntry(ushort ServerId, byte LoadPercentage);

    /// <summary>Game-server endpoint as resolved by the ConnectServer.</summary>
    public readonly record struct GameServerConnectionInfo(string Host, ushort Port);

    /// <summary>One character of the game-server roster.</summary>
    public readonly record struct RosterEntry(string Name, CharacterClassNumber Class, ushort Level, byte[] Appearance);

    public sealed class MuNetworkClient : IAsyncDisposable
    {
        private static readonly byte[] Xor3Keys = DefaultKeys.Xor3Keys;

        public MuConnectionManager ConnectionManager { get; } = new();
        public MuPacketRouter Router { get; } = new();

        // Season 6 handshake material (defaults from appsettings.json).
        public byte[] ClientVersionBytes { get; set; } = System.Text.Encoding.ASCII.GetBytes("2.04d");
        public byte[] ClientSerialBytes { get; set; } = System.Text.Encoding.ASCII.GetBytes("k1Pk2jcET48mxL3b");

        public event Action<string> Log = _ => { };

        /// <summary>Raised with the parsed game-server list (login scene binds this).</summary>
        public event Action<IReadOnlyList<ServerEntry>>? ServerListReceived;

        /// <summary>Raised when the ConnectServer answers a connection-info request.</summary>
        public event Action<GameServerConnectionInfo>? ConnectionInfoReceived;

        /// <summary>Raised with the game-server login result (0xF1 0x01).</summary>
        public event Action<LoginResponse.LoginResult>? LoginResultReceived;

        /// <summary>Raised with the parsed character roster (0xF3 0x00).</summary>
        public event Action<IReadOnlyList<RosterEntry>>? CharacterListReceived;

        public async Task<bool> ConnectConnectServerAsync(string host, int port)
        {
            Router.SwitchToConnectServerMode();
            RegisterConnectServerHandlers();

            var ok = await ConnectionManager.ConnectAsync(host, port, useEncryption: false,
                packet => new ValueTask(Router.RoutePacketAsync(packet)));
            if (!ok)
                return false;

            ConnectionManager.StartReceiving();
            await ConnectionManager.Connection.SendServerListRequestAsync();
            Log("connected to ConnectServer, server list requested");
            return true;
        }

        /// <summary>Asks the ConnectServer for the selected game server's endpoint.</summary>
        public async Task RequestGameServerConnectionAsync(ushort serverId)
        {
            if (!ConnectionManager.IsConnected)
            {
                Log("not connected; cannot request connection info");
                return;
            }
            await ConnectionManager.Connection.SendConnectionInfoRequestAsync(serverId);
            Log($"connection info requested for server {serverId}");
        }

        /// <summary>
        /// Connects to the game server with the encrypted S6 pipeline and starts
        /// receiving. The same connection manager is reused — the ConnectServer
        /// link is dropped first, as in the original client flow.
        /// </summary>
        public async Task<bool> ConnectGameServerAsync(string host, int port)
        {
            // MU flow: the ConnectServer link is dropped before the game
            // server connection is established — the manager refuses a
            // second connection while the first one is alive.
            if (ConnectionManager.IsConnected)
                await ConnectionManager.DisposeAsync();

            Router.SwitchToGameServerMode();
            RegisterGameServerHandlers();

            var ok = await ConnectionManager.ConnectAsync(host, port, useEncryption: true,
                packet => new ValueTask(Router.RoutePacketAsync(packet)));
            if (!ok)
                return false;

            ConnectionManager.StartReceiving();
            Log($"connected to GameServer {host}:{port} (encrypted)");
            return true;
        }

        /// <summary>Sends the XOR3-credential login (C3 0xF1 0x01 LoginLongPassword).</summary>
        public async Task SendGameServerLoginAsync(string username, string password)
        {
            if (!ConnectionManager.IsConnected)
            {
                Log("not connected; cannot send login");
                return;
            }
            await ConnectionManager.Connection.SendAsync(() =>
                PacketBuilder.BuildLoginPacket(
                    ConnectionManager.Connection.Output,
                    username, password, ClientVersionBytes, ClientSerialBytes, Xor3Keys));
            Log($"login packet sent for '{username}'");
        }

        /// <summary>Requests the account roster (C3 0xF3 0x00).</summary>
        public async Task RequestCharacterListAsync()
        {
            if (!ConnectionManager.IsConnected)
                return;
            await ConnectionManager.Connection.SendAsync(() =>
                PacketBuilder.BuildRequestCharacterListPacket(ConnectionManager.Connection.Output));
            Log("character list requested");
        }

        /// <summary>Selects a character and enters the world (C3 0xF3 0x02).</summary>
        public async Task SendSelectCharacterAsync(string characterName)
        {
            if (!ConnectionManager.IsConnected)
                return;
            await ConnectionManager.Connection.SendAsync(() =>
                PacketBuilder.BuildSelectCharacterPacket(ConnectionManager.Connection.Output, characterName));
            Log($"character '{characterName}' selected");
        }

        public async Task SendClientReadyAfterMapChangeAsync()
        {
            if (!ConnectionManager.IsConnected)
                throw new InvalidOperationException("GameServer 连接已断开");
            await ConnectionManager.Connection.SendAsync(() =>
                PacketBuilder.BuildClientReadyAfterMapChangePacket(ConnectionManager.Connection.Output));
        }

        public async Task SendPublicChatMessageAsync(string characterName, string message)
        {
            if (!ConnectionManager.IsConnected)
                throw new InvalidOperationException("GameServer 连接已断开");
            await ConnectionManager.Connection.SendAsync(() =>
                PacketBuilder.BuildPublicChatMessagePacket(ConnectionManager.Connection.Output, characterName, message));
        }

        public async Task SendHitRequestAsync(ushort targetId, byte animation, byte direction)
        {
            if (!ConnectionManager.IsConnected)
                throw new InvalidOperationException("GameServer 连接已断开");
            await MUnique.OpenMU.Network.Packets.ClientToServer.ConnectionExtensions.SendHitRequestAsync(
                ConnectionManager.Connection, targetId, animation, direction);
        }

        public async Task SendSkillRequestAsync(ushort skillId, ushort targetId)
        {
            if (!ConnectionManager.IsConnected)
                throw new InvalidOperationException("GameServer 连接已断开");
            await ConnectionManager.Connection.SendAsync(() =>
                PacketBuilder.BuildSkillRequestPacket(ConnectionManager.Connection.Output, skillId, targetId));
        }

        public async Task SendAreaSkillRequestAsync(ushort skillId, byte targetX, byte targetY,
            byte rotation, ushort extraTargetId = 0, byte animationCounter = 0)
        {
            if (!ConnectionManager.IsConnected)
                throw new InvalidOperationException("GameServer 连接已断开");
            await MUnique.OpenMU.Network.Packets.ClientToServer.ConnectionExtensions.SendAreaSkillAsync(
                ConnectionManager.Connection, skillId, targetX, targetY, rotation, extraTargetId, animationCounter);
        }

        /// <summary>Reports hero movement to the server (C3 0xD4 WalkRequest).</summary>
        public async Task SendWalkRequestAsync(byte startX, byte startY, byte[] path)
        {
            if (!ConnectionManager.IsConnected || path == null || path.Length == 0)
                return;
            await ConnectionManager.Connection.SendAsync(() =>
                PacketBuilder.BuildWalkRequestPacket(ConnectionManager.Connection.Output, startX, startY, path));
        }

        /// <summary>Requests buying the item in the given NPC shop slot (C3 0x32).</summary>
        public async Task SendBuyItemRequestAsync(byte shopSlot)
        {
            if (!ConnectionManager.IsConnected)
                return;
            await ConnectionManager.Connection.SendAsync(() =>
            {
                var packet = new MUnique.OpenMU.Network.Packets.ClientToServer.BuyItemFromNpcRequest(
                    ConnectionManager.Connection.Output.GetMemory(4).Slice(0, 4));
                packet.ItemSlot = shopSlot;
                return 4;
            });
            Log($"buy requested: shop slot {shopSlot}");
        }

        /// <summary>Requests an inventory item move (C3 0x32 ItemMoveRequest).</summary>
        public async Task SendItemMoveRequestAsync(byte fromSlot, byte toSlot, byte[] itemData)
        {
            if (!ConnectionManager.IsConnected)
                return;
            await ConnectionManager.Connection.SendAsync(() =>
                PacketBuilder.BuildItemMoveRequestPacket(
                    ConnectionManager.Connection.Output,
                    MUnique.OpenMU.Network.Packets.ItemStorageKind.Inventory, fromSlot, itemData,
                    MUnique.OpenMU.Network.Packets.ItemStorageKind.Inventory, toSlot));
            Log($"item move requested: {fromSlot} -> {toSlot}");
        }

        private void RegisterConnectServerHandlers()
        {
            Router.Register(0xF4, 0x06, packet =>
            {
                var response = new ServerListResponse(packet.ToArray());
                var entries = new List<ServerEntry>(response.ServerCount);
                for (int i = 0; i < response.ServerCount; i++)
                {
                    var info = response[i];
                    entries.Add(new ServerEntry(info.ServerId, info.LoadPercentage));
                    Log($"server {info.ServerId}: load {info.LoadPercentage}%");
                }
                ServerListReceived?.Invoke(entries);
                return Task.CompletedTask;
            });

            // ConnectionInfo answer shares the request sub-code 0x03.
            Router.Register(0xF4, 0x03, packet =>
            {
                var info = new ConnectionInfo(packet.ToArray());
                var ip = info.IpAddress;
                Log($"game server at {ip}:{info.Port}");
                ConnectionInfoReceived?.Invoke(new GameServerConnectionInfo(ip, info.Port));
                return Task.CompletedTask;
            });

            Router.Register(0x00, 0x01, _ =>
            {
                Log("hello from server");
                return Task.CompletedTask;
            });
        }

        private void RegisterGameServerHandlers()
        {
            // Hello (C1 0x00): the server greets first; no reply needed.
            Router.Register(0x00, MuPacketRouter.NoSubCode, _ =>
            {
                Log("game server hello received");
                return Task.CompletedTask;
            });

            Router.Register(0xF1, 0x01, packet =>
            {
                var response = new LoginResponse(packet.ToArray());
                var result = System.Enum.IsDefined(typeof(LoginResponse.LoginResult), response.Success)
                    ? response.Success
                    : LoginResponse.LoginResult.ConnectionError;
                Log($"login result: {result}");
                LoginResultReceived?.Invoke(result);
                return Task.CompletedTask;
            });

            Router.Register(0xF3, 0x00, packet =>
            {
                var roster = ParseCharacterList(packet);
                Log($"character list received: {roster.Count} entries");
                CharacterListReceived?.Invoke(roster);
                return Task.CompletedTask;
            });
        }

        /// <summary>
        /// Parses the Season 6 character list. Entry layout (34 bytes, OpenMU
        /// default): [1..10] Name, [12..13] Level LE, [14] status flags,
        /// [15..32] classic appearance. OpenMU's 44-byte layout stores a
        /// direct class number in its extended appearance at offset 15.
        /// </summary>
        private static List<RosterEntry> ParseCharacterList(ReadOnlySequence<byte> packet)
        {
            var result = new List<RosterEntry>();
            var span = packet.FirstSpan;
            if (span.Length < 8)
                return result;

            int count = span[6];
            int offset = 8;
            int remaining = span.Length - offset;
            int size = count > 0
                ? remaining % count == 0 && remaining / count is 34 or 42 or 44 ? remaining / count : 34
                : 34;

            for (int i = 0; i < count; i++)
            {
                int pos = offset + i * size;
                if (pos + size > span.Length)
                    break;
                var entry = span.Slice(pos, size);

                string name = System.Text.Encoding.UTF8.GetString(entry.Slice(1, 10)).TrimEnd('\0');
                ushort level = System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(entry.Slice(size == 42 ? 11 : 12, 2));

                CharacterClassNumber cls;
                byte[] appearance;
                if (size == 42)
                {
                    cls = DecodeClass(entry[14]);
                    appearance = entry.Slice(16, 25).ToArray();
                }
                else if (size == 44)
                {
                    cls = DecodeClass(entry[15]);
                    appearance = entry.Slice(15, 27).ToArray();
                }
                else
                {
                    appearance = entry.Slice(15, 18).ToArray();
                    cls = DecodeClass((byte)(appearance[0] >> 3));
                }
                result.Add(new RosterEntry(name, cls, level, appearance));
            }
            return result;
        }

        private static CharacterClassNumber DecodeClass(byte raw)
        {
            var characterClass = (CharacterClassNumber)raw;
            return System.Enum.IsDefined(characterClass) ? characterClass : CharacterClassNumber.DarkWizard;
        }

        public async ValueTask DisposeAsync() => await ConnectionManager.DisposeAsync();
    }
}
