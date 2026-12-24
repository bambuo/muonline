using System;
using System.IO;
using Godot;

namespace MuGodotClient
{
    internal static class GameData
    {
        public static string Configure(string sceneOverride = "")
        {
            string path = string.IsNullOrWhiteSpace(sceneOverride) ? OS.GetEnvironment("MU_DATA_ROOT") : sceneOverride;
            if (string.IsNullOrWhiteSpace(path))
                path = "res://Data";
            if (path.StartsWith("res://", StringComparison.Ordinal) || path.StartsWith("user://", StringComparison.Ordinal))
                path = ProjectSettings.GlobalizePath(path);
            Client.Main.Constants.DataPath = Path.GetFullPath(path);
            return Client.Main.Constants.DataPath;
        }
    }
}
