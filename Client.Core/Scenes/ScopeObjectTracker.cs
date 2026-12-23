using System.Collections.Generic;

namespace Client.Main.Scenes
{
    /// <summary>
    /// Engine-agnostic tracking of network object IDs that have already been
    /// imported into the active world. Extracted from
    /// <c>GameSceneScopeImportController</c> so the Godot head can reuse the
    /// same deduplication state while it spawns its own scene objects.
    /// </summary>
    public sealed class ScopeObjectTracker
    {
        private readonly HashSet<ushort> _playerIds = new();
        private readonly HashSet<ushort> _monsterIds = new();
        private readonly HashSet<ushort> _npcIds = new();
        private readonly HashSet<ushort> _itemIds = new();

        public bool ContainsPlayer(ushort id) => _playerIds.Contains(id);
        public bool ContainsMonster(ushort id) => _monsterIds.Contains(id);
        public bool ContainsNpc(ushort id) => _npcIds.Contains(id);
        public bool ContainsItem(ushort id) => _itemIds.Contains(id);

        /// <summary>NPC and monster ids share one namespace on the wire.</summary>
        public bool ContainsNpcOrMonster(ushort id) => _npcIds.Contains(id) || _monsterIds.Contains(id);

        public void TrackPlayer(ushort id) => _playerIds.Add(id);
        public void TrackMonster(ushort id) => _monsterIds.Add(id);
        public void TrackNpc(ushort id) => _npcIds.Add(id);
        public void TrackItem(ushort id) => _itemIds.Add(id);

        /// <summary>Removes the id from every category (used on despawn packets).</summary>
        public void Remove(ushort id)
        {
            _playerIds.Remove(id);
            _monsterIds.Remove(id);
            _npcIds.Remove(id);
            _itemIds.Remove(id);
        }

        public void Clear()
        {
            _playerIds.Clear();
            _monsterIds.Clear();
            _npcIds.Clear();
            _itemIds.Clear();
        }
    }
}
