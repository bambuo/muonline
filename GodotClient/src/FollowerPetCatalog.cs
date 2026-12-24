using System;
using System.Collections.Generic;
using System.IO;
using Godot;

namespace MuGodotClient
{
    /// <summary>跟随宠物定义：模型、缩放、是否悬浮以及跟随高度/环绕半径。</summary>
    internal readonly record struct FollowerPetDefinition(
        int HelperIndex, string Name, string ModelPath, float Scale,
        bool Floating, bool Additive, float Height, float OrbitRadius, float OrbitSpeed);

    /// <summary>
    /// Season 6/20 跟随宠物目录。辅助物品槽（group 13）的编号对应 Item 模型；
    /// Local/pet.bmd 提供原版缩放值，完整解析其 8 条记录。
    /// </summary>
    internal static class FollowerPetCatalog
    {
        private static readonly object Gate = new();
        private static readonly Dictionary<string, Dictionary<int, float>> PetScaleCache = new(StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<int, (string Name, string Model, float DefaultScale, bool Floating, bool Additive)> Known = new()
        {
            [0] = ("Guardian Angel", "helper01.bmd", 0.85f, true, true),
            [1] = ("Satan", "helper02.bmd", 0.85f, true, true),
            [64] = ("Demon", "demon.bmd", 0.2f, true, false),
            [65] = ("Spirit of Guardian", "maria.bmd", 0.4f, true, false),
            [67] = ("Rudolph", "xmas_deer.bmd", 0.8f, false, false),
            [80] = ("Panda", "pandapet.bmd", 0.8f, false, false),
            [106] = ("Unicorn", "pet_unicorn.bmd", 0.6f, false, false),
            [123] = ("Skeleton", "skeletonpet.bmd", 0.4f, false, false),
            [469] = ("Panda", "pandapet.bmd", 0.8f, false, false),
            [470] = ("Skeleton", "skeletonpet.bmd", 0.4f, false, false),
        };

        public static bool IsKnown(int helperIndex) => Known.ContainsKey(helperIndex);

        public static FollowerPetDefinition? Resolve(string dataRoot, int helperIndex)
        {
            if (helperIndex < 0)
                return null;
            if (!Known.TryGetValue(helperIndex, out var known))
            {
                // Unknown helper indices are only accepted when pet.bmd knows them
                // and item.bmd points to an actual model.
                if (!TryGetPetScale(dataRoot, helperIndex, out _))
                    return null;
                string resolvedAny = ItemIconLoader.ResolveDefinitionModelPath(dataRoot, 13, (short)helperIndex);
                if (resolvedAny == null)
                    return null;
                return new FollowerPetDefinition(helperIndex, Path.GetFileNameWithoutExtension(resolvedAny),
                    resolvedAny, 0.5f, true, false, 92f, 70f, 0.8f);
            }

            string path = ItemIconLoader.ResolveDefinitionModelPath(dataRoot, 13, (short)helperIndex);
            if (path == null && !string.IsNullOrEmpty(known.Model))
            {
                string folder = Path.Combine(dataRoot, "Item");
                if (Directory.Exists(folder))
                {
                    foreach (string file in Directory.EnumerateFiles(folder))
                    {
                        if (string.Equals(Path.GetFileName(file), known.Model, StringComparison.OrdinalIgnoreCase))
                        {
                            path = file;
                            break;
                        }
                    }
                }
            }
            if (path == null)
                return null;

            float scale = TryGetPetScale(dataRoot, helperIndex, out float fromTable) ? fromTable : known.DefaultScale;
            bool floating = known.Floating;
            bool additive = known.Additive;
            float height = floating ? 92f : 4f;
            float radius = floating ? 68f : 72f;
            float speed = floating ? 0.75f : 0.45f;
            return new FollowerPetDefinition(helperIndex, known.Name, path, scale, floating, additive, height, radius, speed);
        }

        private static bool TryGetPetScale(string dataRoot, int helperIndex, out float scale)
        {
            scale = 0f;
            string rootKey;
            try
            {
                rootKey = Path.GetFullPath(dataRoot);
            }
            catch
            {
                return false;
            }
            Dictionary<int, float> table;
            lock (Gate)
            {
                if (!PetScaleCache.TryGetValue(rootKey, out table))
                {
                    table = ParsePetTable(dataRoot);
                    PetScaleCache[rootKey] = table;
                }
            }
            return table.TryGetValue(helperIndex, out scale);
        }

        // Local/pet.bmd: header (int version, int arraySize, int count), then
        // fixed records: int type, int blendMesh, float scale, int actionCount,
        // actionCount * (int action, float speed) padded to arraySize.
        private static Dictionary<int, float> ParsePetTable(string dataRoot)
        {
            var result = new Dictionary<int, float>();
            try
            {
                string path = Path.Combine(dataRoot, "Local", "pet.bmd");
                if (!File.Exists(path))
                    return result;
                byte[] bytes = File.ReadAllBytes(path);
                if (bytes.Length < 12)
                    return result;
                int version = BitConverter.ToInt32(bytes, 0);
                int arraySize = BitConverter.ToInt32(bytes, 4);
                int recordCount = BitConverter.ToInt32(bytes, 8);
                if (version != 100 || arraySize <= 0 || arraySize > 256 || recordCount <= 0 || recordCount > 1024)
                    return result;
                int recordSize = 16 + arraySize * 8;
                if (bytes.Length < 12 + recordCount * recordSize)
                    return result;
                byte[] key = [0xFC, 0xCF, 0xAB];
                for (int i = 0; i < recordCount; i++)
                {
                    int offset = 12 + i * recordSize;
                    byte[] record = new byte[16];
                    for (int j = 0; j < record.Length; j++)
                        record[j] = (byte)(bytes[offset + j] ^ key[j % key.Length]);
                    int type = BitConverter.ToInt32(record, 0);
                    float scale = BitConverter.ToSingle(record, 8);
                    if (type >= 0 && scale > 0.01f && scale < 20f)
                        result[type] = scale;
                }
            }
            catch (Exception ex)
            {
                GD.PushWarning($"pet.bmd parse failed: {ex.Message}");
            }
            return result;
        }
    }
}

