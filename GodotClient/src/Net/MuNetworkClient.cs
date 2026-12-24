// GodotClient/src/Net/MuNetworkClient.cs
// 从 Client.Main/Networking/NetworkManager.cs 移植的骨架：
// 持有连接管理器与数据包路由器，并暴露强类型辅助方法。
// 支持两种模式：ConnectServer（明文列表/信息查询）与 GameServer
// （SimpleModulus+Xor32 加密管线、XOR3 凭据登录、角色列表解析——
// 线格式与 Client.Core/Networking/PacketHandling/Handlers/MiscGamePacketHandler.cs
// 中的 S6 处理器保持一致）。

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
    /// <summary>ConnectServer 游戏服务器列表中的一个条目。</summary>
    public readonly record struct ServerEntry(ushort ServerId, byte LoadPercentage);

    /// <summary>由 ConnectServer 解析出的游戏服务器端点。</summary>
    public readonly record struct GameServerConnectionInfo(string Host, ushort Port);

    /// <summary>游戏服务器角色列表中的一个角色。</summary>
    public readonly record struct RosterEntry(string Name, CharacterClassNumber Class, ushort Level, byte[] Appearance);

    public sealed class MuNetworkClient : IAsyncDisposable
    {
        private static readonly byte[] Xor3Keys = DefaultKeys.Xor3Keys;

        public MuConnectionManager ConnectionManager { get; } = new();
        public MuPacketRouter Router { get; } = new();

        // Season 6 握手参数（默认值来自 appsettings.json）。
        public byte[] ClientVersionBytes { get; set; } = System.Text.Encoding.ASCII.GetBytes("2.04d");
        public byte[] ClientSerialBytes { get; set; } = System.Text.Encoding.ASCII.GetBytes("k1Pk2jcET48mxL3b");

        public event Action<string> Log = _ => { };

        /// <summary>解析到游戏服务器列表时触发（登录场景订阅此事件）。</summary>
        public event Action<IReadOnlyList<ServerEntry>>? ServerListReceived;

        /// <summary>ConnectServer 应答连接信息请求时触发。</summary>
        public event Action<GameServerConnectionInfo>? ConnectionInfoReceived;

        /// <summary>收到游戏服务器登录结果时触发（0xF1 0x01）。</summary>
        public event Action<LoginResponse.LoginResult>? LoginResultReceived;

        /// <summary>解析到角色列表时触发（0xF3 0x00）。</summary>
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

        /// <summary>向 ConnectServer 查询所选游戏服务器的端点。</summary>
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

        /// <summary>使用加密的 S6 管线连接游戏服务器并开始接收数据。复用同一个连接管理器——与原客户端流程一样，先断开 ConnectServer 连接。</summary>
        public async Task<bool> ConnectGameServerAsync(string host, int port)
        {
            // MU 流程：在建立游戏服务器连接前先断开 ConnectServer 连接——
            // 连接管理器在首个连接存活期间会拒绝第二个连接。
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

        /// <summary>发送 XOR3 凭据登录（C3 0xF1 0x01 LoginLongPassword）。</summary>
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

        /// <summary>请求账号角色列表（C3 0xF3 0x00）。</summary>
        public async Task RequestCharacterListAsync()
        {
            if (!ConnectionManager.IsConnected)
                return;
            await ConnectionManager.Connection.SendAsync(() =>
                PacketBuilder.BuildRequestCharacterListPacket(ConnectionManager.Connection.Output));
            Log("character list requested");
        }

        /// <summary>选择角色并进入世界（C3 0xF3 0x02）。</summary>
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

        /// <summary>向服务端上报主角移动（C3 0xD4 WalkRequest）。</summary>
        public async Task SendWalkRequestAsync(byte startX, byte startY, byte[] path)
        {
            if (!ConnectionManager.IsConnected || path == null || path.Length == 0)
                return;
            await ConnectionManager.Connection.SendAsync(() =>
                PacketBuilder.BuildWalkRequestPacket(ConnectionManager.Connection.Output, startX, startY, path));
        }

        /// <summary>请求购买指定 NPC 商店槽位中的商品（C3 0x32）。</summary>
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

        /// <summary>请求移动背包中的道具（C3 0x32 ItemMoveRequest）。</summary>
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

            // ConnectionInfo 应答复用请求的子操作码 0x03。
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
            // Hello（C1 0x00）：服务端先问候，无需回复。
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
        /// 解析 Season 6 角色列表。条目布局（34 字节，OpenMU 默认）：[1..10] 名称，
        /// [12..13] 小端序等级，[14] 状态标志，[15..32] 经典外观。OpenMU 的 44 字节布局
        /// 在扩展外观的偏移 15 处直接存储职业编号。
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
