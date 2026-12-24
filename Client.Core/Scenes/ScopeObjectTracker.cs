using System.Collections.Generic;

namespace Client.Main.Scenes
{
    /// <summary>
    /// 跟踪已经导入活动世界的网络对象 ID，与具体引擎无关。该逻辑提取自
    /// <c>GameSceneScopeImportController</c>，使 Godot 平台入口项目在生成自身场景对象时
    /// 能够复用同一套去重状态。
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

        /// <summary>NPC 和怪物 ID 在网络协议中共享同一命名空间。</summary>
        public bool ContainsNpcOrMonster(ushort id) => _npcIds.Contains(id) || _monsterIds.Contains(id);

        public void TrackPlayer(ushort id) => _playerIds.Add(id);
        public void TrackMonster(ushort id) => _monsterIds.Add(id);
        public void TrackNpc(ushort id) => _npcIds.Add(id);
        public void TrackItem(ushort id) => _itemIds.Add(id);

        /// <summary>从所有分类中移除该 ID，用于移除对象的数据包。</summary>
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
