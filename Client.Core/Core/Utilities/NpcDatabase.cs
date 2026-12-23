using System;
using System.Collections.Generic;

namespace Client.Main.Core.Utilities
{
    /// <summary>
    /// NPC name/type registry. Names live here (engine-agnostic); concrete NPC
    /// Types are registered by the engine head at boot (see NpcTypeScanner in
    /// Client.Main / the Godot equivalent), because they live in head assemblies.
    /// </summary>
    public static class NpcDatabase
    {
        private static readonly Dictionary<ushort, string> NpcNames = new();
        private static readonly Dictionary<ushort, Type> NpcTypes = new();

        public static IReadOnlyDictionary<ushort, string> Names => NpcNames;

        /// <summary>Registers (or overrides) an NPC entry; used by the head's type scanner.</summary>
        public static void RegisterNpc(ushort typeId, string displayName, Type objectType)
        {
            NpcNames[typeId] = displayName;
            if (objectType != null)
                NpcTypes[typeId] = objectType;
        }

        /// <summary>Zwraca nazwę NPC/Monstera po jego TypeId.</summary>
        public static string GetNpcName(ushort typeId)
            => NpcNames.TryGetValue(typeId, out var name)
               ? name
               : $"Unknown NPC/Monster ({typeId})";

        /// <summary>Próbuje zwrócić klasę (Type) skojarzoną z danym TypeId.</summary>
        public static bool TryGetNpcType(ushort typeId, out Type npcType)
            => NpcTypes.TryGetValue(typeId, out npcType);

        /// <summary>Pełna mapa typów (do iteracji lub debugowania).</summary>
        public static IReadOnlyDictionary<ushort, Type> AllNpcTypes => NpcTypes;
    }
}
