using System;

namespace Client.Main.Scenes
{
    /// <summary>
    /// Engine-agnostic validation for the connect-server host/port form used by
    /// <c>ServerConfigScene</c>. Pure parsing/range checks, no UI dependencies.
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
