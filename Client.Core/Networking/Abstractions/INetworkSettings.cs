// Client.Core/Networking/Abstractions/INetworkSettings.cs
// 与引擎无关的网络客户端设置视图。MonoGame 平台入口项目
// 在构造 NetworkManager 和 PacketRouter 之前，将
// Client.Main.Configuration.MuOnlineSettings 适配到此接口，参见 Client.Main/Networking。

namespace Client.Main.Networking
{
    /// <summary>
    /// 数据包路由器使用的数据包日志开关。
    /// 对应 Client.Main.Configuration.PacketLoggingSettings，但不直接引用该类型。
    /// </summary>
    public interface IPacketLoggingSettings
    {
        bool ShowWeather { get; }
        bool ShowDamage { get; }
        bool LogPacketsHex { get; }
        int LogPacketsHexMaxBytes { get; }
    }

    /// <summary>
    /// 客户端设置中与网络相关的子集，包括连接服务器地址、
    /// 协议版本、客户端标识和方向映射。可读写成员
    /// 支持运行时重新连接，例如从界面修改主机或端口。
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