using System;
using System.Collections.Generic;

namespace Client.Main.Core.Utilities
{
    /// <summary>
    /// NPC 名称与类型注册表。名称保存在此处，与具体引擎无关；具体 NPC
    /// 类型由引擎入口项目在启动时注册，参见 Client.Main 中的 NpcTypeScanner
    /// 以及 Godot 端的对应实现，因为这些类型位于平台入口程序集中。
    /// </summary>
    public static class NpcDatabase
    {
        private static readonly Dictionary<ushort, string> NpcNames = new();
        private static readonly Dictionary<ushort, Type> NpcTypes = new();

        public static IReadOnlyDictionary<ushort, string> Names => NpcNames;

        /// <summary>注册或覆盖 NPC 条目，供平台入口项目的类型扫描器使用。</summary>
        public static void RegisterNpc(ushort typeId, string displayName, Type objectType)
        {
            NpcNames[typeId] = displayName;
            if (objectType != null)
                NpcTypes[typeId] = objectType;
        }

        /// <summary>根据 TypeId 返回 NPC 或怪物名称。</summary>
        public static string GetNpcName(ushort typeId)
            => NpcNames.TryGetValue(typeId, out var name)
               ? name
               : $"Unknown NPC/Monster ({typeId})";

        /// <summary>尝试返回与给定 TypeId 关联的类型。</summary>
        public static bool TryGetNpcType(ushort typeId, out Type npcType)
            => NpcTypes.TryGetValue(typeId, out npcType);

        /// <summary>完整类型映射，用于遍历或调试。</summary>
        public static IReadOnlyDictionary<ushort, Type> AllNpcTypes => NpcTypes;
    }
}
