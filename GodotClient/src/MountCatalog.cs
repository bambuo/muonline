using System;
using System.IO;

namespace MuGodotClient
{
    /// <summary>S6 经典坐骑/宠物模型定义（移植自 Client.Main/Objects/Vehicle/VehicleDatabase.cs）。</summary>
    internal readonly record struct MountDefinition(
        int Index, string Name, string Model, int IdleAction, int RunAction, int SkillAction,
        float IdlePlaySpeed = 1f, float RunPlaySpeed = 1f, float SkillPlaySpeed = 1f);

    internal static class MountCatalog
    {
        public static MountDefinition? Resolve(int index) => index switch
        {
            0 => new MountDefinition(0, "Dark Horse", "DarkHorse.bmd", 0, 2, 6, 0.30f, 0.34f, 0.34f),
            7 => new MountDefinition(7, "Uniria", "Rider01.bmd", 0, 2, 6, 0.34f, 0.34f, 0.34f),
            8 => new MountDefinition(8, "Dinorant", "Rider02.bmd", 0, 2, 6, 0.34f, 0.34f, 0.34f),
            11 => new MountDefinition(11, "Fenrir Black", "fenril_black.bmd", 0, 2, 4, 0.40f, 0.60f, 0.40f),
            12 => new MountDefinition(12, "Fenrir Blue", "fenril_blue.bmd", 0, 2, 4, 0.40f, 0.60f, 0.40f),
            13 => new MountDefinition(13, "Fenrir Gold", "fenril_gold.bmd", 0, 2, 4, 0.40f, 0.60f, 0.40f),
            14 => new MountDefinition(14, "Fenrir Red", "fenril_red.bmd", 0, 2, 4, 0.40f, 0.60f, 0.40f),
            15 => new MountDefinition(15, "Fenrir Black", "fenrir_black.bmd", 0, 2, 4, 0.40f, 0.60f, 0.40f),
            16 => new MountDefinition(16, "Fenrir Blue", "fenrir_blue.bmd", 0, 2, 4, 0.40f, 0.60f, 0.40f),
            17 => new MountDefinition(17, "Fenrir Gold", "fenrir_gold.bmd", 0, 2, 4, 0.40f, 0.60f, 0.40f),
            18 => new MountDefinition(18, "Fenrir Red", "fenrir_red.bmd", 0, 2, 4, 0.40f, 0.60f, 0.40f),
            _ => null,
        };

        public static string ResolveModelPath(string dataRoot, int index)
        {
            var definition = Resolve(index);
            if (definition == null || string.IsNullOrEmpty(dataRoot))
                return null;
            string folder = Path.Combine(dataRoot, "Skill");
            if (!Directory.Exists(folder))
                return null;
            foreach (string file in Directory.EnumerateFiles(folder))
            {
                if (string.Equals(Path.GetFileName(file), definition.Value.Model, StringComparison.OrdinalIgnoreCase))
                    return file;
            }
            return null;
        }
    }
}

