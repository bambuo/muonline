using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MUnique.OpenMU.Network;
using Client.Main.Networking.PacketHandling;
using MUnique.OpenMU.Network.Packets.ConnectServer;

namespace Client.Main.Networking.Services
{
    /// <summary>
    /// 处理与 Connect Server 的通信：
    /// 请求服务器列表和游戏服务器连接信息。
    /// </summary>
    public class ConnectServerService
    {
        // ───────────────────────── 字段 ─────────────────────────

        private readonly ConnectionManager _connectionManager;
        private readonly ILogger<ConnectServerService> _logger;

        // ─────────────────────── 构造函数 ───────────────────────

        public ConnectServerService(
            ConnectionManager connectionManager,
            ILogger<ConnectServerService> logger)
        {
            _connectionManager = connectionManager;
            _logger = logger;
        }

        // ─────────────────────── 公共方法 ───────────────────────

        /// <summary>
        /// 向 Connect Server 请求可用游戏服务器列表。
        /// </summary>
        public async Task RequestServerListAsync()
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("No connection to Connect Server; cannot request server list.");
                return;
            }

            _logger.LogInformation("Sending ServerListRequest packet...");
            try
            {
                await _connectionManager.Connection.SendServerListRequestAsync();

                _logger.LogInformation("ServerListRequest packet sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending ServerListRequest packet.");
            }
        }

        /// <summary>
        /// 请求指定游戏服务器的连接信息，包括 IP 和端口。
        /// </summary>
        /// <param name="serverId">目标游戏服务器的 ID。</param>
        public async Task RequestConnectionInfoAsync(ushort serverId)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("No connection to Connect Server; cannot request connection info.");
                return;
            }

            _logger.LogInformation("Requesting connection info for Server ID {ServerId}...", serverId);
            try
            {
                await _connectionManager.Connection.SendConnectionInfoRequestAsync(serverId);

                _logger.LogInformation("ConnectionInfoRequest packet sent for Server ID {ServerId}.", serverId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending ConnectionInfoRequest packet for Server ID {ServerId}.", serverId);
            }
        }
    }
}
