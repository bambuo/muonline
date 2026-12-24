// File: Client/Main/Networking/PacketHandling/PacketRouter.cs
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MUnique.OpenMU.Network.Packets.ServerToClient;
using MUnique.OpenMU.Network.Packets.ConnectServer;
using Client.Main.Core.Utilities;    // For PacketHandlerAttribute, SubCodeHolder
using Client.Main.Networking.Services; // For CharacterService, LoginService
using Client.Main.Networking.PacketHandling.Handlers;
using Client.Main.Core.Client;

namespace Client.Main.Networking.PacketHandling
{
    /// <summary>
    /// 将传入的网络数据包路由到对应处理器，
    /// 适用于 Connect Server 或 Game Server 连接。
    /// </summary>
    public class PacketRouter
    {
        // ──────────────────────────── 常量 ────────────────────────────
        public const byte NoSubCode = 0xFF;

        // ──────────────────────────── 字段 ────────────────────────────
        private readonly ILogger<PacketRouter> _logger;
        private readonly NetworkManager _networkManager;

        private readonly IPacketLoggingSettings _packetLogging;
        private readonly InventoryHandler _inventoryHandler;
        private readonly ConnectServerHandler _connectServerHandler;
        private readonly MiscGamePacketHandler _miscGamePacketHandler;
        private readonly PartyHandler _partyHandler;
        private readonly TradeHandler _tradeHandler;
        private readonly BloodCastleHandler _bloodCastleHandler;

        private readonly Dictionary<(byte MainCode, byte SubCode), Func<Memory<byte>, Task>> _packetHandlers
            = new();

        private bool _isConnectServerRouting;

        // ───────────────────────── 属性 ─────────────────────────
        public TargetProtocolVersion TargetVersion { get; }

        // ───────────────────────── 构造函数 ─────────────────────────
        public PacketRouter(
            ILoggerFactory loggerFactory,
            CharacterService characterService,
            LoginService loginService,        // (unused here, but may be needed)
            TargetProtocolVersion targetVersion,
            NetworkManager networkManager,
            CharacterState characterState,
            ScopeManager scopeManager,
            PartyManager partyManager,
            IPacketLoggingSettings packetLogging,
            IUiNotifier uiNotifier,
            IGameWindowApi gameWindowApi)
        {
            _logger = loggerFactory.CreateLogger<PacketRouter>();
            TargetVersion = targetVersion;
            _networkManager = networkManager;
            _packetLogging = packetLogging;

            // 实例化与具体引擎无关的处理器。
            // 与引擎高度耦合的处理器（视野/世界、聊天气泡、任务界面、
            // 商店窗口、角色外观）保留在平台入口项目中，并在构造完成后
            // 通过 RegisterPlatformHandlers 附加。
            _inventoryHandler = new InventoryHandler(loggerFactory, characterState, networkManager, targetVersion, uiNotifier, gameWindowApi);
            _connectServerHandler = new ConnectServerHandler(loggerFactory, networkManager);
            _miscGamePacketHandler = new MiscGamePacketHandler(loggerFactory, networkManager, characterService, characterState, scopeManager, targetVersion, uiNotifier, gameWindowApi);
            _partyHandler = new PartyHandler(loggerFactory, partyManager, characterService, scopeManager, characterState, uiNotifier);
            _tradeHandler = new TradeHandler(loggerFactory, characterState, networkManager, targetVersion, uiNotifier, gameWindowApi);
            _bloodCastleHandler = new BloodCastleHandler(loggerFactory, characterState, networkManager, uiNotifier, gameWindowApi);

            RegisterCoreHandlers();
            RegisterConnectServerHandlers();
        }

        // ─────────────────────── 路由模式 ────────────────────────

        /// <summary>
        /// 在 Connect Server 与 Game Server 数据包路由之间切换。
        /// </summary>
        public void SetRoutingMode(bool isConnectServer)
        {
            _isConnectServerRouting = isConnectServer;
            _logger.LogInformation("Routing mode set to: {Mode}", isConnectServer ? "Connect Server" : "Game Server");
        }

        // ─────────────────────── 公共 API ─────────────────────────

        /// <summary>
        /// 根据当前路由模式分发传入的数据包。
        /// </summary>
        public Task RoutePacketAsync(ReadOnlySequence<byte> sequence)
        {
            var packet = sequence.ToArray().AsMemory();
            if (_logger.IsEnabled(LogLevel.Debug))
            {
                if (_packetLogging?.LogPacketsHex == true)
                {
                    var span = packet.Span;
                    int maxBytes = Math.Clamp(_packetLogging.LogPacketsHexMaxBytes, 1, span.Length);
                    string hex = Convert.ToHexString(span.Slice(0, maxBytes));
                    if (span.Length > maxBytes)
                        hex = $"{hex}…(+{span.Length - maxBytes}B)";

                    _logger.LogDebug("Received packet ({Length} bytes): {Data}", span.Length, hex);
                }
                else
                {
                    _logger.LogDebug("Received packet ({Length} bytes).", packet.Length);
                }
            }

            return _isConnectServerRouting
                ? RouteConnectServerPacketAsync(packet)
                : RouteGameServerPacketAsync(packet);
        }

        /// <summary>
        /// 处理连接断开事件。
        /// </summary>
        public Task OnDisconnected()
        {
            _logger.LogWarning("Disconnected from {Server}.", _isConnectServerRouting ? "Connect Server" : "Game Server");
            // TODO：按需重置客户端状态，例如调用 _networkManager.SetInGameStatus(false);。
            return Task.CompletedTask;
        }

        // ───────────────────────── 路由 ────────────────────────────

        private Task RouteGameServerPacketAsync(Memory<byte> packet)
        {
            if (!TryParseGameServerHeader(packet.Span, out var headerType, out var code, out var subCode))
            {
                _logger.LogWarning("Failed to parse Game Server header: {Data}", Convert.ToHexString(packet.Span));
                return Task.CompletedTask;
            }

            _logger.LogDebug("GS Packet: Header={H:X2}, Code={C:X2}, Sub={S}", headerType, code, subCode);
            return DispatchPacketInternalAsync(packet, code, subCode, headerType);
        }

        private Task RouteConnectServerPacketAsync(Memory<byte> packet)
        {
            if (!TryParseConnectServerHeader(packet.Span, out var headerType, out var code, out var subCode))
            {
                _logger.LogWarning("Failed to parse Connect Server header: {Data}", Convert.ToHexString(packet.Span));
                return Task.CompletedTask;
            }

            _logger.LogDebug("CS Packet: Header={H:X2}, Code={C:X2}, Sub={S}", headerType, code, subCode);
            return DispatchPacketInternalAsync(packet, code, subCode, headerType);
        }

        // ───────────────────────── 分发 ───────────────────────────

        private Task DispatchPacketInternalAsync(Memory<byte> packet, byte code, byte subCode, byte headerType)
        {
            _logger.LogTrace("Dispatching {Mode} packet: Code={C:X2}, Sub={S}, Len={L}",
                _isConnectServerRouting ? "CS" : "GS", code, subCode == NoSubCode ? "N/A" : subCode.ToString("X2"), packet.Length);

            if (ShouldSkipPacket(code))
                return Task.CompletedTask;

            var key = (code, subCode);
            if (_packetHandlers.TryGetValue(key, out var handler))
            {
                _logger.LogTrace("Executing handler for {C:X2}-{S}", code, subCode);
                return ExecuteHandlerAsync(handler, packet, code, subCode);
            }

            // 回退到仅处理主操作码的处理器。
            if (subCode != NoSubCode && _packetHandlers.TryGetValue((code, NoSubCode), out handler))
            {
                _logger.LogTrace("Executing main-code handler for {C:X2}-FF", code);
                return ExecuteHandlerAsync(handler, packet, code, NoSubCode);
            }

            LogUnhandled(code, subCode);
            return Task.CompletedTask;
        }

        private bool ShouldSkipPacket(byte code)
        {
            if (code == WeatherStatusUpdate.Code && !(_packetLogging?.ShowWeather ?? true))
            {
                _logger.LogTrace("Skipping weather packet by config.");
                return true;
            }
            if (code == ObjectHit.Code && !(_packetLogging?.ShowDamage ?? true))
            {
                _logger.LogTrace("Skipping damage packet by config.");
                return true;
            }
            return false;
        }

        private async Task ExecuteHandlerAsync(Func<Memory<byte>, Task> handler, Memory<byte> packet, byte code, byte subCode)
        {
            try
            {
                await handler(packet);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in handler {C:X2}-{S}", code, subCode);
                if (!_isConnectServerRouting && (code == ObjectMoved.Code || code == ObjectWalked.Code))
                {
                    // 发生错误时确保释放行走锁定。
                    // _networkManager.SignalMovementHandledIfWalking();
                }
            }
        }

        // ─────────────────── 注册 ───────────────────────────

        /// <summary>
        /// 注册由引擎入口项目提供的平台处理器，包括世界/视野、
        /// 聊天气泡、任务/商店界面、角色外观等。必须在路由首个数据包之前调用；
        /// NetworkManager 通过
        /// RegisterPlatformPacketHandlers 对外提供该能力。
        /// </summary>
        public void RegisterPlatformHandlers(IEnumerable<IGamePacketHandler> handlers)
        {
            RegisterAttributeHandlers(handlers);
        }

        private void RegisterCoreHandlers()
        {
            RegisterAttributeHandlers(new IGamePacketHandler[]
            {
                _inventoryHandler,
                _miscGamePacketHandler,
                _partyHandler,
                _tradeHandler,
                _bloodCastleHandler
            });
        }

        private void RegisterAttributeHandlers(IEnumerable<IGamePacketHandler> handlers)
        {
            int registered = 0;
            foreach (var instance in handlers)
            {
                var methods = instance.GetType()
                    .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                    .Where(m => m.GetCustomAttribute<PacketHandlerAttribute>() != null);

                foreach (var method in methods)
                {
                    var attr = method.GetCustomAttribute<PacketHandlerAttribute>()!;
                    if (method.ReturnType != typeof(Task)
                     || method.GetParameters().Length != 1
                     || method.GetParameters()[0].ParameterType != typeof(Memory<byte>))
                    {
                        _logger.LogWarning("Invalid handler signature: {Type}.{Method}", instance.GetType().Name, method.Name);
                        continue;
                    }

                    var del = (Func<Memory<byte>, Task>)Delegate.CreateDelegate(
                        typeof(Func<Memory<byte>, Task>), instance, method);

                    var key = (attr.MainCode, attr.SubCode);
                    if (_packetHandlers.TryAdd(key, del))
                    {
                        registered++;
                        _logger.LogTrace("Registered GS handler {C:X2}-{S} => {Type}.{Method}",
                            attr.MainCode, attr.SubCode, instance.GetType().Name, method.Name);
                    }
                    else
                    {
                        _logger.LogWarning("Duplicate handler for {C:X2}-{S}, skipping {Type}.{Method}",
                            attr.MainCode, attr.SubCode, instance.GetType().Name, method.Name);
                    }
                }
            }
            _logger.LogInformation("Registered {Count} Game Server handlers.", registered);
        }

        private void RegisterConnectServerHandlers()
        {
            _packetHandlers[(Hello.Code, Hello.SubCode)] = _connectServerHandler.HandleHelloAsync;
            _packetHandlers[(ServerListRequest.Code, ServerListResponse.SubCode)]
                = _connectServerHandler.HandleServerListResponseAsync;
            _packetHandlers[(ConnectionInfoRequest.Code, ConnectionInfo.SubCode)]
                = _connectServerHandler.HandleConnectionInfoResponseAsync;

            _logger.LogInformation("Registered Connect Server handlers.");
        }

        // ───────────────────────── 包头解析 ───────────────────────

        private bool TryParseGameServerHeader(ReadOnlySpan<byte> span, out byte headerType, out byte code, out byte subCode)
        {
            headerType = 0; code = 0; subCode = NoSubCode;
            if (span.Length < 3) return false;

            headerType = span[0];
            try
            {
                switch (headerType)
                {
                    case 0xC1:
                    case 0xC3:
                        code = span[2];
                        bool hasSubCode = SubCodeHolder.ContainsSubCode(code);
                        if (TargetVersion >= TargetProtocolVersion.Season6 && code == 0x22)
                        {
                            hasSubCode = false; // Season 6 extended client uses value byte instead of sub-code.
                        }
                        subCode = (span.Length >= 4 && hasSubCode)
                                  ? span[3]
                                  : NoSubCode;
                        return true;

                    case 0xC2:
                    case 0xC4:
                        if (span.Length < 4) return false;
                        code = span[3];
                        bool hasSubCodeWide = SubCodeHolder.ContainsSubCode(code);
                        if (TargetVersion >= TargetProtocolVersion.Season6 && code == 0x22)
                        {
                            hasSubCodeWide = false;
                        }
                        subCode = (span.Length >= 5 && hasSubCodeWide)
                                  ? span[4]
                                  : NoSubCode;
                        return true;

                    default:
                        _logger.LogWarning("Unknown GS header type: {H:X2}", headerType);
                        return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing GS header: {Data}", Convert.ToHexString(span));
                return false;
            }
        }

        private bool TryParseConnectServerHeader(ReadOnlySpan<byte> span, out byte headerType, out byte code, out byte subCode)
        {
            headerType = 0; code = 0; subCode = NoSubCode;
            if (span.Length < 3) return false;

            headerType = span[0];
            try
            {
                switch (headerType)
                {
                    case 0xC1:
                        code = span[2];
                        subCode = (span.Length >= 4 && ConnectServerSubCodeHolder.ContainsSubCode(code))
                                  ? span[3]
                                  : NoSubCode;
                        return true;

                    case 0xC2:
                        if (span.Length < 4) return false;
                        code = span[3];
                        subCode = (span.Length >= 5 && ConnectServerSubCodeHolder.ContainsSubCode(code))
                                  ? span[4]
                                  : NoSubCode;
                        return true;

                    default:
                        _logger.LogWarning("Unknown CS header type: {H:X2}", headerType);
                        return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing CS header: {Data}", Convert.ToHexString(span));
                return false;
            }
        }

        // ────────────────────────── 日志 ────────────────────────────

        private void LogUnhandled(byte code, byte subCode)
        {
            _logger.LogDebug("Unhandled {Mode} packet: Code={C:X2}, Sub={S}",
                _isConnectServerRouting ? "CS" : "GS",
                code, subCode == NoSubCode ? "N/A" : subCode.ToString("X2"));
        }
    }
}
