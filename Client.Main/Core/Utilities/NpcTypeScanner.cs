using System;
using System.Linq;
using System.Reflection;
using Client.Main.Core.Utilities;
using Client.Main.Objects;

namespace Client.Main.Core.Utilities
{
    /// <summary>
    /// MonoGame-head side of the NPC database: scans the head assembly for
    /// WalkerObject types carrying NpcInfoAttribute and feeds the shared registry.
    /// </summary>
    public static class NpcTypeScanner
    {
        private static bool _scanned;

        public static void EnsureScanned()
        {
            if (_scanned)
                return;
            _scanned = true;

            var asm = Assembly.GetExecutingAssembly();
            foreach (var type in asm.GetTypes()
                                     .Where(t => typeof(WalkerObject).IsAssignableFrom(t)))
            {
                var attr = type.GetCustomAttribute<NpcInfoAttribute>();
                if (attr != null)
                {
                    NpcDatabase.RegisterNpc(attr.TypeId, attr.DisplayName, type);
                }
            }
        }

        /// <summary>
        /// Checks if an NPC can repair items by checking if the NPC type has CanRepair = true.
        /// </summary>
        public static bool CanNpcRepair(ushort typeId)
        {
            if (!NpcDatabase.TryGetNpcType(typeId, out var npcType))
                return false;

            try
            {
                if (Activator.CreateInstance(npcType) is NPCObject npcInstance)
                {
                    return npcInstance.CanRepair;
                }
            }
            catch
            {
                // If we can't instantiate, return false
            }

            return false;
        }
    }
}
