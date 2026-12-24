namespace Client.Main.Core.Models
{
    /// <summary>
    /// 表示从 Connect Server 接收的游戏服务器信息。
    /// 该类保存服务器 ID、负载百分比，以及可选的名称、IP 地址和端口。
    /// </summary>
    public class ServerInfo
    {
        /// <summary>
        /// 获取或设置游戏服务器的唯一标识符。
        /// 该 ID 用于在与 Connect Server 通信时引用对应服务器。
        /// </summary>
        public ushort ServerId { get; set; }

        /// <summary>
        /// 获取或设置游戏服务器当前的负载百分比。
        /// 该值表示服务器繁忙程度，通常范围为 0% 到 100%。
        /// </summary>
        public byte LoadPercentage { get; set; }

        /// <summary>
        /// 获取或设置游戏服务器的可选名称。
        /// 协议不一定会提供服务器名称，因此该值可以为 null。
        /// </summary>
        public string ServerName { get; set; } // Optional: Name might not be provided by protocol

        /// <summary>
        /// 获取或设置游戏服务器的可选 IP 地址。
        /// 通常在请求指定服务器的连接信息后填充。
        /// </summary>
        public string IpAddress { get; set; } // Optional: Store IP if needed after requesting connection info

        /// <summary>
        /// 获取或设置游戏服务器的端口号。
        /// 通常在请求指定服务器的连接信息后填充。
        /// </summary>
        public ushort Port { get; set; } // Optional: Store Port if needed after requesting connection info

        /// <inheritdoc />
        public override string ToString()
        {
            // 构建 ServerInfo 对象的字符串表示，包含服务器 ID、名称（如有）和负载百分比。
            string namePart = string.IsNullOrEmpty(ServerName) ? string.Empty : $" ({ServerName})";
            return $"Server ID: {ServerId}{namePart}, Load: {LoadPercentage}%";
        }
    }
}