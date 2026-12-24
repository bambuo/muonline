// GodotClient/src/Net/MuPacketRouter.cs
// 从 Client.Main/Networking/PacketHandling/PacketRouter.cs 移植。
// 按（主操作码, 子操作码）将数据包路由到已注册处理器；
// 支持 ConnectServer 与 GameServer 两种包头模式，并遵循 Season 6 子操作码规则。

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MUnique.OpenMU.Network;

namespace MuGodotClient.Net
{
    public sealed class MuPacketRouter
    {
        public const byte NoSubCode = 0xFF;

        private enum RouterMode { ConnectServer, GameServer }

        private RouterMode _mode = RouterMode.ConnectServer;

        private readonly Dictionary<(byte, byte), Func<ReadOnlySequence<byte>, Task>> _handlers = new();

        public void SwitchToGameServerMode() => _mode = RouterMode.GameServer;
        public void SwitchToConnectServerMode() => _mode = RouterMode.ConnectServer;

        public void Register(byte code, byte subCode, Func<ReadOnlySequence<byte>, Task> handler)
            => _handlers[(code, subCode)] = handler;

        public void Register(byte code, Func<ReadOnlySequence<byte>, Task> handler)
            => Register(code, NoSubCode, handler);

        public Task RoutePacketAsync(ReadOnlySequence<byte> sequence)
        {
            var span = sequence.FirstSpan;
            if (!TryParseHeader(span, out var code, out var subCode))
            {
                GD.Print($"router: unparseable packet {Convert.ToHexString(span[..Math.Min(16, span.Length)])}");
                return Task.CompletedTask;
            }

            if (_handlers.TryGetValue((code, subCode), out var handler))
                return handler(sequence);

            GD.Print($"router: no handler for code=0x{code:X2} sub=0x{subCode:X2} ({(_mode == RouterMode.ConnectServer ? "CS" : "GS")})");
            return Task.CompletedTask;
        }

        private bool TryParseHeader(ReadOnlySpan<byte> span, out byte code, out byte subCode)
        {
            code = 0;
            subCode = NoSubCode;
            if (span.Length < 3)
                return false;

            switch (span[0])
            {
                case 0xC1:
                case 0xC3:
                    code = span[2];
                    subCode = HasSubCode(code) && span.Length >= 4 ? span[3] : NoSubCode;
                    return true;

                case 0xC2:
                case 0xC4:
                    if (span.Length < 4)
                        return false;
                    code = span[3];
                    subCode = HasSubCode(code) && span.Length >= 5 ? span[4] : NoSubCode;
                    return true;

                default:
                    return false;
            }
        }

        private bool HasSubCode(byte code)
        {
            if (_mode == RouterMode.ConnectServer)
                return ConnectServerSubCodeHolder.ContainsSubCode(code);
            // Season 6：0x22 携带的是数值字节，而不是子操作码。
            return code != 0x22 && SubCodeHolder.ContainsSubCode(code);
        }
    }
}
