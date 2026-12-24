using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Godot;

namespace MuGodotClient
{
    /// <summary>
    /// 道具栏图标加载器。Season 20 的道具图标来自 Local/item.bmd 指向的 BMD 模型，
    /// 这里通过共享 SubViewport 渲染真实模型并缓存 64×64 缩略图。
    /// </summary>
    internal static class ItemIconLoader
    {
        private static readonly object Gate = new();
        private static readonly Dictionary<(string Root, byte Group, byte Number), Texture2D> Cache = new();
        private static readonly Dictionary<(string Root, byte Group, byte Number), Task<Texture2D>> Pending = new();

        public static async Task<Texture2D> LoadIconAsync(string dataRoot, byte group, byte number,
            ItemIconViewport renderer)
        {
            if (string.IsNullOrEmpty(dataRoot) || renderer == null)
                return null;
            string rootKey = Path.GetFullPath(dataRoot);
            var key = (rootKey, group, number);
            Task<Texture2D> task;
            lock (Gate)
            {
                if (Cache.TryGetValue(key, out Texture2D cached) && GodotObject.IsInstanceValid(cached))
                    return cached;
                if (Pending.TryGetValue(key, out task))
                    goto AwaitPending;
                task = LoadCoreAsync(rootKey, group, number, key, renderer);
                Pending[key] = task;
            }

        AwaitPending:
            try
            {
                return await task;
            }
            finally
            {
                lock (Gate)
                    Pending.Remove(key);
            }
        }

        private static async Task<Texture2D> LoadCoreAsync(string dataRoot, byte group, byte number,
            (string Root, byte Group, byte Number) key, ItemIconViewport renderer)
        {
            string modelPath = ResolveModelPath(dataRoot, group, number);
            Texture2D texture = modelPath != null
                ? await renderer.RenderAsync(modelPath, dataRoot)
                : null;
            if (texture != null)
            {
                lock (Gate)
                    Cache[key] = texture;
            }
            return texture;
        }

        /// <summary>优先从 item.bmd 取得模型路径，再按经典物品分组规则兜底。</summary>
        public static string ResolveModelPath(string dataRoot, byte group, byte number)
        {
            string direct = ResolveDefinitionModelPath(dataRoot, group, number);
            if (direct != null)
                return direct;

            string result = (group, number) switch
            {
                (0, > 0) => $"Item/Sword{number:D2}.bmd",
                (1, > 0) => $"Item/Axe{number:D2}.bmd",
                (2, > 0) => $"Item/Mace{number:D2}.bmd",
                (3, > 0) => $"Item/Spear{number:D2}.bmd",
                (4, > 0) => $"Item/Bow{number:D2}.bmd",
                (5, > 0) => $"Item/Staff{number:D2}.bmd",
                (6, > 0) => $"Item/Shield{number:D2}.bmd",
                (7, > 0) => $"Player/HelmClass{number:D2}.bmd",
                (8, > 0) => $"Player/ArmorClass{number:D2}.bmd",
                (9, > 0) => $"Player/PantClass{number:D2}.bmd",
                (10, > 0) => $"Player/GloveClass{number:D2}.bmd",
                (11, > 0) => $"Player/BootClass{number:D2}.bmd",
                (14, 0) => "Item/EXPpotion_red.bmd",
                _ => null,
            };
            return result != null ? ResolveCaseInsensitive(dataRoot, result) : null;
        }

        /// <summary>从 item.bmd 的定义解析模型路径（支持 16 位物品编号，如 4xx 翅膀）。</summary>
        internal static string ResolveDefinitionModelPath(string dataRoot, byte group, short number)
        {
            try
            {
                var definition = Client.Main.Core.Utilities.ItemDatabase.GetItemDefinition(group, number);
                string relative = definition?.TexturePath;
                if (!string.IsNullOrWhiteSpace(relative))
                {
                    // 少数 Season 20 记录的文件名末尾带空格或句点（如
                    // "HelmMale131.bmd " / "HelmMale160.bmd."），清理后再解析。
                    relative = relative.Trim().TrimEnd('.');
                    string resolved = ResolveCaseInsensitive(dataRoot, relative);
                    if (resolved != null)
                        return resolved;
                }
            }
            catch
            {
                // item.bmd 不可用时继续使用经典模型命名兜底。
            }
            return null;
        }

        private static string ResolveCaseInsensitive(string dataRoot, string relativePath)
        {
            string current = dataRoot;
            foreach (string segment in relativePath.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries))
            {
                if (!Directory.Exists(current))
                    return null;
                string found = null;
                foreach (string entry in Directory.EnumerateFileSystemEntries(current))
                {
                    if (string.Equals(Path.GetFileName(entry), segment, StringComparison.OrdinalIgnoreCase))
                    {
                        found = entry;
                        break;
                    }
                }
                if (found == null)
                    return null;
                current = found;
            }
            return File.Exists(current) ? current : null;
        }
    }
}
