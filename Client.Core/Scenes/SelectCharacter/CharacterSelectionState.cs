using System;
using System.Collections.Generic;
using MUnique.OpenMU.Network.Packets;

namespace Client.Main.Scenes.SelectCharacter
{
    /// <summary>角色列表数据包提供的角色条目。</summary>
    public readonly record struct CharacterListEntry(
        string Name,
        CharacterClassNumber Class,
        ushort Level,
        byte[] Appearance);

    /// <summary>
    /// 角色选择界面中与引擎无关的选择状态，
    /// 包括角色列表、当前激活索引和双击检测。
    /// 该状态从 <c>CharacterSelectionController</c> 提取，控制器继续负责
    /// 在此状态之上管理 MonoGame 对象和标签。
    /// </summary>
    public sealed class CharacterSelectionState
    {
        private readonly List<CharacterListEntry> _entries = new();

        public IReadOnlyList<CharacterListEntry> Entries => _entries;
        public int ActiveIndex { get; private set; } = -1;
        public int Count => _entries.Count;

        public CharacterListEntry? ActiveEntry
            => ActiveIndex >= 0 && ActiveIndex < _entries.Count
                ? _entries[ActiveIndex]
                : null;

        /// <summary>替换列表并重置选择状态，使没有角色处于激活状态。</summary>
        public void Reset(IEnumerable<CharacterListEntry> entries)
        {
            _entries.Clear();
            if (entries != null)
                _entries.AddRange(entries);
            ActiveIndex = -1;
        }

        public void Clear()
        {
            _entries.Clear();
            ActiveIndex = -1;
        }

        /// <summary>
        /// 尝试激活位于 <paramref name="index"/> 的条目。
        /// 列表为空或索引越界时返回 <see langword="false"/>；如果该索引原本已处于激活状态，
        /// 则将 <paramref name="changed"/> 设为 <see langword="false"/>。
        /// </summary>
        public bool TryActivate(int index, out bool changed)
        {
            changed = false;

            if (_entries.Count == 0)
            {
                ActiveIndex = -1;
                return false;
            }

            if (index < 0 || index >= _entries.Count)
                return false;

            if (ActiveIndex == index)
                return true;

            ActiveIndex = index;
            changed = true;
            return true;
        }
    }

    /// <summary>
    /// 检测在时间阈值内对同一键的连续点击。
    /// 该逻辑提取自
    /// <c>CharacterSelectionController</c> 的双击处理。
    /// </summary>
    public sealed class DoubleClickDetector
    {
        private DateTime _lastClickTime = DateTime.MinValue;
        private string _lastClickedKey;

        public double ThresholdMs { get; }

        public DoubleClickDetector(double thresholdMs = 500)
        {
            ThresholdMs = thresholdMs;
        }

        /// <summary>记录一次点击，并在构成双击时返回 <see langword="true"/>。</summary>
        public bool RegisterClick(string key)
        {
            DateTime now = DateTime.UtcNow;
            bool isDoubleClick = (now - _lastClickTime).TotalMilliseconds < ThresholdMs &&
                                 _lastClickedKey == key;

            _lastClickTime = now;
            _lastClickedKey = key;

            return isDoubleClick;
        }

        public void Reset()
        {
            _lastClickTime = DateTime.MinValue;
            _lastClickedKey = null;
        }
    }
}
