// GodotClient/src/Net/MuConnectionManager.cs
// 从 Client.Main/Networking/ConnectionManager.cs 移植到 Godot 客户端。
// 保持相同的连接语义：顺序建立 ConnectServer → GameServer 连接，
// 可选启用 SimpleModulus+Xor32 加密，以及事件驱动的数据包接收循环。

using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.IO.Pipelines;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using MUnique.OpenMU.Network;
using MUnique.OpenMU.Network.SimpleModulus;
using MUnique.OpenMU.Network.Xor;
using Pipelines.Sockets.Unofficial;

namespace MuGodotClient.Net
{
    public sealed class MuConnectionManager : IAsyncDisposable
    {
        private static readonly SimpleModulusKeys EncryptKeys = PipelinedSimpleModulusEncryptor.DefaultClientKey;
        private static readonly SimpleModulusKeys DecryptKeys = PipelinedSimpleModulusDecryptor.DefaultClientKey;

        private SocketConnection _socketConnection;
        private IConnection _connection;
        private CancellationTokenSource _receiveCts;

        public IConnection Connection =>
            _connection ?? throw new InvalidOperationException("Connection has not been initialized or is disconnected.");

        public bool IsConnected => _connection?.Connected ?? false;

        public event Action<string> Log = _ => { };

        public async Task<bool> ConnectAsync(string host, int port, bool useEncryption,
            MUnique.OpenMU.PlugIns.AsyncEventHandler<System.Buffers.ReadOnlySequence<byte>> packetHandler, CancellationToken cancellationToken = default)
        {
            if (IsConnected)
            {
                Log("Already connected; disconnect first.");
                return false;
            }

            await CleanupCurrentConnectionAsync();

            SocketConnection newSocketConn = null;
            IConnection newConnection = null;
            CancellationTokenSource newReceiveCts = null;

            try
            {
                var ipAddress = (await Dns.GetHostAddressesAsync(host, cancellationToken))
                    .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);
                if (ipAddress == null)
                {
                    Log($"failed to resolve IPv4 for {host}");
                    return false;
                }
                var endPoint = new IPEndPoint(ipAddress, port);

                newSocketConn = await SocketConnection.ConnectAsync(endPoint, new PipeOptions());
                Log($"socket connected to {endPoint}");

                IDuplexPipe transportPipe = newSocketConn;
                if (useEncryption)
                {
                    var decryptor = new PipelinedSimpleModulusDecryptor(transportPipe.Input, DecryptKeys);
                    var simpleModulusEncryptor = new PipelinedSimpleModulusEncryptor(transportPipe.Output, EncryptKeys);
                    var xor32Encryptor = new PipelinedXor32Encryptor(simpleModulusEncryptor.Writer);
                    newConnection = new Connection(transportPipe, decryptor, xor32Encryptor,
                        Microsoft.Extensions.Logging.Abstractions.NullLogger<Connection>.Instance);
                    Log("encryption pipeline established");
                }
                else
                {
                    newConnection = new Connection(transportPipe, null, null,
                        Microsoft.Extensions.Logging.Abstractions.NullLogger<Connection>.Instance);
                    Log("raw pipeline established");
                }

                newConnection.PacketReceived += packetHandler;
                newConnection.Disconnected += () =>
                {
                    Log("connection disconnected");
                    return ValueTask.CompletedTask;
                };

                newReceiveCts = new CancellationTokenSource();

                _socketConnection = newSocketConn;
                _connection = newConnection;
                _receiveCts = newReceiveCts;
                return true;
            }
            catch (Exception ex)
            {
                Log($"connect error {host}:{port}: {ex.Message}");
                await CleanupTemporaryResourcesAsync(newSocketConn, newConnection, newReceiveCts);
                return false;
            }
        }

        /// <summary>在 ConnectAsync 成功后启动后台接收循环。</summary>
        public void StartReceiving()
        {
            var connection = _connection;
            var cts = _receiveCts;
            if (connection == null || cts == null || cts.IsCancellationRequested)
                return;

            try
            {
                _ = connection.BeginReceiveAsync();
            }
            catch (ObjectDisposedException)
            {
                Log("receive loop start failed: connection disposed");
            }
        }

        private async Task CleanupCurrentConnectionAsync()
        {
            var connection = _connection;
            var socket = _socketConnection;
            var cts = _receiveCts;
            _connection = null;
            _socketConnection = null;
            _receiveCts = null;

            cts?.Cancel();
            cts?.Dispose();

            if (connection != null)
            {
                try { await connection.DisconnectAsync(); }
                catch { /* 忽略 */ }
            }

            if (socket != null)
            {
                                socket.Dispose();
            }
        }

        private static async Task CleanupTemporaryResourcesAsync(
            SocketConnection socket, IConnection connection, CancellationTokenSource cts)
        {
            cts?.Cancel();
            cts?.Dispose();
            if (connection != null)
            {
                try { await connection.DisconnectAsync(); } catch { /* 忽略 */ }
            }
            socket?.Dispose();
        }

        public async ValueTask DisposeAsync()
        {
            await CleanupCurrentConnectionAsync();
            GC.SuppressFinalize(this);
        }
    }
}
