using System;

namespace Client.Main.Scenes
{
    /// <summary>
    /// 用于连接服务器主机和端口表单的引擎无关校验，该表单由
    /// <c>ServerConfigScene</c> 使用。仅包含解析和范围检查，不依赖界面。
    /// </summary>
    public static class ConnectServerEndpoint
    {
        public static bool TryValidate(string host, string portText, out string normalizedHost, out int port, out string error)
        {
            normalizedHost = host?.Trim() ?? string.Empty;
            port = 0;
            error = null;

            if (string.IsNullOrWhiteSpace(normalizedHost))
            {
                error = "Please enter a valid host.";
                return false;
            }

            var trimmedPort = portText?.Trim();
            if (!int.TryParse(trimmedPort, out port) || port <= 0 || port > 65535)
            {
                error = "Please enter a port between 1 and 65535.";
                return false;
            }

            return true;
        }
    }
}
