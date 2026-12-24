using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Godot;

namespace MuGodotClient.UI
{
    /// <summary>Season 6 原版技能图标图集解析与格子切片。</summary>
    internal static class SkillIconAtlas
    {
        // 原版 newui_skill*.OZJ / newui_command.OZJ 都是 256×256，图标按
        // 20×28 像素从左上角逐行排列（每行 12 格），不足一行的区域保持黑色。
        // 早期实现按 8×8 均分 256 像素，会一次截进相邻的两列图标。
        private const float CellWidth = 20f;
        private const float CellHeight = 28f;
        private const int AtlasColumns = 12;
        private const int AtlasRows = 9;

        private static readonly Texture2D[] Atlases = new Texture2D[4];
        private static readonly Dictionary<(int Atlas, int Column, int Row), AtlasTexture> Cells = new();

        public static async Task InitializeAsync(string dataRoot)
        {
            Array.Clear(Atlases);
            Cells.Clear();
            string[] files =
            [
                "newui_skill.OZJ", "newui_skill2.OZJ", "newui_skill3.OZJ", "newui_command.OZJ",
            ];
            string folder = Path.Combine(dataRoot, "Interface");
            for (int i = 0; i < files.Length; i++)
            {
                if (!Directory.Exists(folder))
                    continue;
                string path = null;
                foreach (string file in Directory.EnumerateFiles(folder))
                {
                    if (string.Equals(Path.GetFileName(file), files[i], StringComparison.OrdinalIgnoreCase))
                    {
                        path = file;
                        break;
                    }
                }
                if (path != null)
                {
                    Atlases[i] = await BmdTextureLoader.TryLoadFileAsync(path);
                    if (Atlases[i] != null && OS.GetEnvironment("MU_SPIKE_ICON_DUMP") == "1")
                    {
                        try
                        {
                            Directory.CreateDirectory("/tmp/mu_migrate");
                            Atlases[i].GetImage().SavePng($"/tmp/mu_migrate/skill_atlas_{i}.png");
                        }
                        catch (Exception ex)
                        {
                            GD.PushWarning($"skill atlas dump failed: {ex.Message}");
                        }
                    }
                }
            }
        }

        public static Texture2D GetIcon(ushort skillId)
        {
            var cell = Resolve(skillId);
            if (cell == null)
                return null;
            var (atlas, column, row) = cell.Value;
            Texture2D texture = atlas >= 0 && atlas < Atlases.Length ? Atlases[atlas] : null;
            if (texture == null || column < 0 || column >= AtlasColumns || row < 0 || row >= AtlasRows)
                return null;
            float left = column * CellWidth;
            float top = row * CellHeight;
            if (left + CellWidth > texture.GetWidth() || top + CellHeight > texture.GetHeight())
                return null;
            var key = (atlas, column, row);
            if (Cells.TryGetValue(key, out var cached) && GodotObject.IsInstanceValid(cached))
                return cached;

            var region = new AtlasTexture
            {
                Atlas = texture,
                Region = new Rect2(left, top, CellWidth, CellHeight),
                FilterClip = true,
            };
            Cells[key] = region;
            return region;
        }

        /// <summary>复刻原版 CNewUISkillList::RenderSkillIcon 的图集与行列规则。</summary>
        /// <param name="skillId">技能编号。</param>
        /// <returns>图集索引（0..3）、列号与行号；技能 0 或越界时返回 null。</returns>
        private static (int Atlas, int Column, int Row)? Resolve(int skillId)
        {
            if (skillId <= 0)
                return null;
            if (skillId == 76)
                return (3, 4, 0);
            if (skillId is >= 120 and <= 124)
            {
                int command = skillId - 120;
                return (3, command % 8, command / 8);
            }
            if (skillId is >= 214 and <= 217)
                return (1, (skillId - 214) % 8, 3);
            if (skillId is 219 or 220)
                return (1, (skillId - 219 + 4) % 8, 3);
            if (skillId == 218)
                return (1, 10, 3);
            if (skillId is 221 or 222)
                return (1, skillId - 221 + 8, 3);
            if (skillId is 223 or 224)
                return (1, (skillId - 223 + 6) % 8, 3);
            if (skillId == 225)
                return (1, 11, 3);

            (int Atlas, int Column, int Row)? special = skillId switch
            {
                232 => (1, 7, 2),
                238 => (1, 3, 8),
                234 => (1, 9, 2),
                235 => (1, 0, 8),
                236 => (1, 1, 8),
                237 => (1, 2, 8),
                230 => (1, 2, 3),
                233 => (1, 8, 2),
                _ => null,
            };
            if (special.HasValue)
                return special;

            if (skillId >= 260)
            {
                int offset = skillId - 260;
                int row = offset / 12;
                return row < AtlasRows ? (2, offset % 12, row) : null;
            }
            if (skillId >= 57)
            {
                int offset = skillId - 57;
                int row = offset / 8;
                return row < AtlasRows ? (1, offset % 8, row) : null;
            }

            int normal = skillId - 1;
            return (0, normal % 8, normal / 8);
        }
    }
}
