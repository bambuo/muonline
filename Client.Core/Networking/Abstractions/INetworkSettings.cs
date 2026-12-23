// Client.Core/Networking/Abstractions/INetworkSettings.cs
// Engine-agnostic view of the network-related client settings. The MonoGame head
// adapts Client.Main.Configuration.MuOnlineSettings onto this interface before
// constructing NetworkManager/PacketRouter (see Client.Main/Networking).

namespace Client.Main.Networking
{
    /// <summary>
    /// Packet-logging toggles consumed by the packet router.
    /// Mirrors Client.Main.Configuration.PacketLoggingSettings without referencing it.
    /// </summary>
    public interface IPacketLoggingSettings
    {
        bool ShowWeather { get; }
        bool ShowDamage { get; }
        bool LogPacketsHex { get; }
        int LogPacketsHexMaxBytes { get; }
    }

    /// <summary>
    /// Network-facing subset of the client settings (connect server address,
    /// protocol version, client identity, direction map). Read-write members
    /// allow runtime reconnection (e.g. host/port changes from the UI).
    /// </summary>
    public interface INetworkSettings
    {
        string ConnectServerHost { get; set; }
        int ConnectServerPort { get; set; }
        string ProtocolVersion { get; }
        string ClientVersion { get; }
        string ClientSerial { get; }
        System.Collections.Generic.IReadOnlyDictionary<byte, byte> DirectionMap { get; }
        IPacketLoggingSettings PacketLogging { get; }
    }
}