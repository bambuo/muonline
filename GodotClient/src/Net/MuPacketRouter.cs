// GodotClient/src/Net/MuPacketRouter.cs
// Ported from Client.Main/Networking/PacketHandling/PacketRouter.cs.
// Routes packets to registered handlers by (code, subCode); supports both
// ConnectServer and GameServer header modes with the Season6 sub-code rules.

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
            // Season 6: 0x22 carries a value byte instead of a sub-code.
            return code != 0x22 && SubCodeHolder.ContainsSubCode(code);
        }
    }
}
