using Microsoft.Extensions.Logging;
using MUnique.OpenMU.Network;
using Client.Main.Networking.PacketHandling;
using System.Threading.Tasks;
using System;

namespace Client.Main.Networking.Services
{
    /// <summary>
    /// 处理登录请求：加密凭据并发送登录数据包，
    /// 其中包含客户端版本和序列号信息。
    /// </summary>
    public class LoginService
    {
        // ───────────────────────── 字段 ─────────────────────────

        private readonly ConnectionManager _connectionManager;
        private readonly ILogger<LoginService> _logger;
        private readonly byte[] _clientVersion;
        private readonly byte[] _clientSerial;
        private readonly byte[] _xor3Keys;

        // ─────────────────────── 构造函数 ───────────────────────

        public LoginService(
            ConnectionManager connectionManager,
            ILogger<LoginService> logger,
            byte[] clientVersion,
            byte[] clientSerial,
            byte[] xor3Keys)
        {
            _connectionManager = connectionManager;
            _logger = logger;
            _clientVersion = clientVersion;
            _clientSerial = clientSerial;
            _xor3Keys = xor3Keys;
        }

        // ──────────────────────── 公共 API ───────────────────────

        /// <summary>
        /// 使用指定用户名和密码发送登录请求。
        /// 发送前使用 XOR3 加密凭据。
        /// </summary>
        /// <param name="username">账号用户名。</param>
        /// <param name="password">账号密码。</param>
        public async Task SendLoginRequestAsync(string username, string password)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("No connection – cannot send login packet.");
                return;
            }

            _logger.LogInformation("Sending login packet for user '{Username}'...", username);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                    PacketBuilder.BuildLoginPacket(
                        _connectionManager.Connection.Output,
                        username,
                        password,
                        _clientVersion,
                        _clientSerial,
                        _xor3Keys));
                _logger.LogInformation("Login packet sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while sending login packet.");
            }
        }
    }
}
