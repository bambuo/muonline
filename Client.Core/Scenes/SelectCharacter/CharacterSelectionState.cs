using System;
using System.Collections.Generic;
using MUnique.OpenMU.Network.Packets;

namespace Client.Main.Scenes.SelectCharacter
{
    /// <summary>A character entry as delivered by the character-list packet.</summary>
    public readonly record struct CharacterListEntry(
        string Name,
        CharacterClassNumber Class,
        ushort Level,
        byte[] Appearance);

    /// <summary>
    /// Engine-agnostic selection state for the character selection screen:
    /// the character list, the active index and double-click detection.
    /// Extracted from <c>CharacterSelectionController</c>, which keeps the
    /// MonoGame object/label management on top of this state.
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

        /// <summary>Replaces the list and resets the selection (no characters active).</summary>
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
        /// Attempts to activate the entry at <paramref name="index"/>.
        /// Returns false for empty lists or out-of-range indexes; sets
        /// <paramref name="changed"/> to false when the index was already active.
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
    /// Detects consecutive clicks on the same key within a time threshold.
    /// Extracted from the double-click handling in
    /// <c>CharacterSelectionController</c>.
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

        /// <summary>Registers a click and returns true when it completes a double click.</summary>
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
