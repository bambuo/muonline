using System;
using System.IO.Pipelines;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MUnique.OpenMU.Network;
using MUnique.OpenMU.Network.SimpleModulus;
using MUnique.OpenMU.Network.Xor;
using Pipelines.Sockets.Unofficial; // Requires the Pipelines.Sockets.Unofficial NuGet package

namespace Client.Main.Networking
{
    /// <summary>
    /// 管理 TCP 网络连接，包括建立、维护和断开连接。
    /// 使用 SimpleModulus 和 Xor32 算法处理加密与解密管线。
    /// 支持依次连接不同端点，例如先连接 Connect Server，再连接 Game Server。
    /// 实现 IAsyncDisposable，以便正确管理资源。
    /// </summary>
    public class ConnectionManager : IAsyncDisposable
    {
        private readonly ILoggerFactory _loggerFactory;
        private readonly ILogger<ConnectionManager> _logger;
        private readonly SimpleModulusKeys _encryptKeys; // Encryption keys for SimpleModulus
        private readonly SimpleModulusKeys _decryptKeys; // Decryption keys for SimpleModulus

        // --- 状态字段 ---
        // 这些字段在连接和断开周期内可能频繁变化。
        private SocketConnection _socketConnection;    // Underlying socket connection
        private IConnection _connection;               // Abstraction for network connection (potentially encrypted)
        private CancellationTokenSource _receiveCts;   // Controls the receive loop for the CURRENT connection

        /// <summary>
        /// 获取当前网络连接。连接尚未初始化或已断开时抛出异常。
        /// </summary>
        public IConnection Connection => _connection ?? throw new InvalidOperationException("Connection has not been initialized or is disconnected.");

        /// <summary>
        /// 获取当前网络连接是否已建立并处于活动状态。
        /// 同时检查连接对象及其底层 Connected 属性。
        /// </summary>
        public bool IsConnected => _connection?.Connected ?? false;

        /// <summary>
        /// 初始化 <see cref="ConnectionManager"/> 类的新实例。
        /// </summary>
        /// <param name="loggerFactory">用于创建日志记录器的日志记录器工厂。</param>
        /// <param name="encryptKeys">用于加密的 SimpleModulus 密钥。</param>
        /// <param name="decryptKeys">用于解密的 SimpleModulus 密钥。</param>
        public ConnectionManager(ILoggerFactory loggerFactory, SimpleModulusKeys encryptKeys, SimpleModulusKeys decryptKeys)
        {
            _loggerFactory = loggerFactory;
            _logger = _loggerFactory.CreateLogger<ConnectionManager>();
            _encryptKeys = encryptKeys;
            _decryptKeys = decryptKeys;
            _logger.LogDebug("ConnectionManager created.");
        }

        /// <summary>
        /// 与指定主机和端口建立 TCP 连接。
        /// 配置数据包处理管线，包括可选的加密流程。
        /// 创建连接资源，但不会自动启动接收循环。
        /// 先使用局部变量保存新资源，只有全部成功后才赋给类字段。
        /// </summary>
        /// <param name="host">服务端的主机名或 IP 地址。</param>
        /// <param name="port">服务端端口号。</param>
        /// <param name="useEncryption">启用 SimpleModulus 和 Xor32 加密时为 <see langword="true"/>；使用未加密原始连接时为 <see langword="false"/>。</param>
        /// <param name="cancellationToken">用于取消连接尝试的取消令牌。</param>
        /// <returns>连接基础设施建立成功时返回 <see langword="true"/>，否则返回 <see langword="false"/>。</returns>
        public async Task<bool> ConnectAsync(string host, int port, bool useEncryption, CancellationToken cancellationToken = default)
        {
            if (IsConnected)
            {
                _logger.LogWarning("🔌 Already connected. Disconnect first before connecting to {Host}:{Port}.", host, port);
                return false;
            }

            _logger.LogInformation("🔌 Attempting connection infrastructure setup for {Host}:{Port} (Encryption: {UseEncryption})...", host, port, useEncryption);

            // --- 第 1 步：确保完整清理之前的连接状态 ---
            await CleanupCurrentConnectionAsync();
            _logger.LogDebug("Pre-connection cleanup completed.");

            // --- 第 2 步：使用局部变量创建新资源 ---
            SocketConnection newSocketConn = null;
            IConnection newConnection = null;
            CancellationTokenSource newReceiveCts = null;

            try
            {
                // 将主机名解析为 IP 地址，并选择首个 IPv4 地址。
                var ipAddress = (await Dns.GetHostAddressesAsync(host, cancellationToken))
                    .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);
                if (ipAddress == null)
                {
                    _logger.LogError("❓ Failed to resolve IPv4 address for host: {Host}", host);
                    return false;
                }
                var endPoint = new IPEndPoint(ipAddress, port);

                // 创建新的 SocketConnection。
                var pipeOptions = new PipeOptions();
                newSocketConn = await SocketConnection.ConnectAsync(endPoint, pipeOptions);
                _logger.LogInformation("✔️ Socket connected to {EndPoint}. Socket HashCode: {HashCode}", endPoint, newSocketConn.GetHashCode());

                var connectionLogger = _loggerFactory.CreateLogger<Connection>();
                IDuplexPipe transportPipe = newSocketConn;

                // 按请求配置加密管线。
                if (useEncryption)
                {
                    var decryptor = new PipelinedSimpleModulusDecryptor(transportPipe.Input, _decryptKeys);
                    var simpleModulusEncryptor = new PipelinedSimpleModulusEncryptor(transportPipe.Output, _encryptKeys);
                    var xor32Encryptor = new PipelinedXor32Encryptor(simpleModulusEncryptor.Writer);
                    newConnection = new Connection(transportPipe, decryptor, xor32Encryptor, connectionLogger);
                    _logger.LogInformation("🔒 Encryption pipeline established for new connection. Connection HashCode: {HashCode}", newConnection.GetHashCode());
                }
                else
                {
                    newConnection = new Connection(transportPipe, null, null, connectionLogger);
                    _logger.LogInformation("🔓 Raw (unencrypted) pipeline established for new connection. Connection HashCode: {HashCode}", newConnection.GetHashCode());
                }

                // 为当前连接的接收循环创建专用 CancellationTokenSource，但此处不启动循环。
                newReceiveCts = new CancellationTokenSource();
                _logger.LogDebug("Created new CTS HashCode {CtsHash} for Connection HashCode {ConnHash}", newReceiveCts.GetHashCode(), newConnection.GetHashCode());

                // --- 第 3 步：仅在成功后把新资源赋给类字段 ---
                _socketConnection = newSocketConn;
                _connection = newConnection;
                _receiveCts = newReceiveCts;

                _logger.LogInformation("✅ Connection infrastructure established, ready to start listening.");
                return true;
            }
            catch (SocketException ex)
            {
                _logger.LogError(ex, "❌ Socket error during connection to {Host}:{Port}: {ErrorCode}", host, port, ex.SocketErrorCode);
                await CleanupTemporaryResourcesAsync(newSocketConn, newConnection, newReceiveCts);
                return false;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning("🚫 Connection attempt to {Host}:{Port} cancelled by external token.", host, port);
                await CleanupTemporaryResourcesAsync(newSocketConn, newConnection, newReceiveCts);
                return false;
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "🚫 Operation cancelled during connection setup for {Host}:{Port}.", host, port);
                await CleanupTemporaryResourcesAsync(newSocketConn, newConnection, newReceiveCts);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 Unexpected error while connecting to {Host}:{Port}.", host, port);
                await CleanupTemporaryResourcesAsync(newSocketConn, newConnection, newReceiveCts);
                return false;
            }
        }

        /// <summary>
        /// 为已建立的连接启动后台数据包接收循环。
        /// 仅应在 ConnectAsync 返回 <see langword="true"/> 后调用。
        /// </summary>
        /// <param name="externalCancellationToken">与内部取消令牌源关联的可选外部取消令牌。</param>
        public void StartReceiving(CancellationToken externalCancellationToken = default)
        {
            var currentConnection = _connection;
            var currentCts = _receiveCts;

            if (currentConnection == null || currentCts == null || currentCts.IsCancellationRequested)
            {
                _logger.LogError("Cannot start receiving: Connection (IsNull={ConnNull}) or CTS (IsNull={CtsNull}, IsCancelled={CtsCancelled}) is not valid.",
                    currentConnection == null, currentCts == null, currentCts?.IsCancellationRequested);
                return;
            }

            try
            {
                var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(currentCts.Token, externalCancellationToken);
                _logger.LogDebug("Explicitly starting BeginReceiveAsync for Connection HashCode {HashCode} with linked CTS (Internal CTS HashCode: {CtsHash}).",
                    currentConnection.GetHashCode(), currentCts.GetHashCode());
                _ = currentConnection.BeginReceiveAsync();
                _logger.LogInformation("👂 Started listening for packets on connection (Connection HashCode: {ConnHash}).", currentConnection.GetHashCode());
            }
            catch (ObjectDisposedException odEx)
            {
                _logger.LogError(odEx, "💥 Failed to start BeginReceiveAsync: ObjectDisposedException. Connection or CTS might have been disposed concurrently.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 Failed to start BeginReceiveAsync for connection (Connection HashCode: {ConnHash}).", currentConnection?.GetHashCode() ?? 0);
            }
        }

        /// <summary>
        /// 正常断开当前活动的网络连接。
        /// </summary>
        public async Task DisconnectAsync()
        {
            var connectionToDisconnect = _connection;
            var socketToDisconnect = _socketConnection;
            var ctsToCancel = _receiveCts;

            if (connectionToDisconnect != null && connectionToDisconnect.Connected)
            {
                _logger.LogInformation("🔌 Disconnecting current connection (Connection HashCode: {ConnHash}, Socket HashCode: {SockHash})...",
                    connectionToDisconnect.GetHashCode(), socketToDisconnect?.GetHashCode() ?? 0);

                if (ctsToCancel != null && !ctsToCancel.IsCancellationRequested)
                {
                    _logger.LogDebug("Requesting cancellation of receive loop (CTS HashCode: {CtsHash})", ctsToCancel.GetHashCode());
                    try
                    {
                        ctsToCancel.Cancel();
                        await Task.Delay(50);
                    }
                    catch (ObjectDisposedException)
                    {
                        _logger.LogWarning("CTS (HashCode: {CtsHash}) was already disposed before cancel.", ctsToCancel.GetHashCode());
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error cancelling CTS (HashCode: {CtsHash})", ctsToCancel.GetHashCode());
                    }
                }

                try
                {
                    await connectionToDisconnect.DisconnectAsync();
                    _logger.LogInformation("✔️ Connection.DisconnectAsync() completed for Connection HashCode: {ConnHash}.", connectionToDisconnect.GetHashCode());
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "💥 Error during connection.DisconnectAsync() for Connection HashCode: {ConnHash}. Proceeding with cleanup.", connectionToDisconnect.GetHashCode());
                }

                await Task.Delay(50);
            }
            else
            {
                _logger.LogInformation("🔌 No active connection found to disconnect, or already disconnected.");
            }

            await CleanupCurrentConnectionAsync();
        }

        /// <summary>
        /// 清理与当前连接字段关联的资源。
        /// </summary>
        private async Task CleanupCurrentConnectionAsync()
        {
            _logger.LogDebug("CleanupCurrentConnectionAsync started...");

            var connectionToClean = _connection;
            var socketToClean = _socketConnection;
            var ctsToClean = _receiveCts;

            _connection = null;
            _socketConnection = null;
            _receiveCts = null;

            if (ctsToClean != null)
            {
                if (!ctsToClean.IsCancellationRequested)
                {
                    try { ctsToClean.Cancel(); } catch { }
                }
                try
                {
                    _logger.LogTrace("Cleanup: Disposing CTS HashCode: {CtsHash}", ctsToClean.GetHashCode());
                    ctsToClean.Dispose();
                }
                catch { }
            }

            if (connectionToClean != null)
            {
                _logger.LogTrace("Cleanup: Disposing Connection HashCode: {ConnHash}", connectionToClean.GetHashCode());
                if (connectionToClean is IAsyncDisposable asyncDisposableConnection)
                {
                    try { await asyncDisposableConnection.DisposeAsync(); } catch { }
                }
                else if (connectionToClean is IDisposable disposableConnection)
                {
                    try { disposableConnection.Dispose(); } catch { }
                }
            }

            if (socketToClean != null)
            {
                _logger.LogTrace("Cleanup: Disposing SocketConnection HashCode: {SockHash}", socketToClean.GetHashCode());
                try { socketToClean.Dispose(); } catch { }
            }

            _logger.LogDebug("CleanupCurrentConnectionAsync finished.");
        }

        /// <summary>
        /// 用于清理 ConnectAsync 尝试失败时临时创建资源的辅助方法。
        /// </summary>
        private async Task CleanupTemporaryResourcesAsync(SocketConnection socketConn, IConnection conn, CancellationTokenSource cts)
        {
            _logger.LogWarning("Cleaning up temporary resources from failed connection attempt...");
            if (cts != null)
            {
                if (!cts.IsCancellationRequested) { try { cts.Cancel(); } catch { } }
                try { cts.Dispose(); } catch { }
            }
            if (conn != null)
            {
                if (conn is IAsyncDisposable ad) { try { await ad.DisposeAsync(); } catch { } }
                else if (conn is IDisposable d) { try { d.Dispose(); } catch { } }
            }
            if (socketConn != null) { try { socketConn.Dispose(); } catch { } }
            _logger.LogWarning("Temporary resource cleanup finished.");
        }

        /// <summary>
        /// 异步释放 ConnectionManager，确保所有资源均已释放。
        /// </summary>
        public async ValueTask DisposeAsync()
        {
            _logger.LogInformation("🧹 Disposing ConnectionManager...");
            await DisconnectAsync();
            _logger.LogInformation("✔️ ConnectionManager disposed.");
            GC.SuppressFinalize(this);
        }
    }
}
