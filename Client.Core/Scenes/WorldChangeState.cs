using System;

namespace Client.Main.Scenes
{
    /// <summary>
    /// Engine-agnostic state for an in-progress world/map transition. Extracted
    /// from <c>GameSceneMapController</c> (which keeps the MonoGame loading
    /// screen and world instantiation) so the Godot head can drive its own
    /// transition UI from the same state machine.
    /// </summary>
    public sealed class WorldChangeState
    {
        private string _targetWorldName = string.Empty;
        private string _statusMessage = string.Empty;

        /// <summary>True while a map change is in flight; gameplay input is suspended.</summary>
        public bool IsChangingWorld { get; private set; }

        /// <summary>Display name of the world being switched to (empty before BeginChange).</summary>
        public string TargetWorldName => _targetWorldName;

        /// <summary>Latest progress message for the loading UI.</summary>
        public string StatusMessage => _statusMessage;

        /// <summary>Latest progress value in the [0..1] range.</summary>
        public float Progress { get; private set; }

        public void BeginChange(string targetWorldName, string message = "Loading...")
        {
            IsChangingWorld = true;
            _targetWorldName = targetWorldName ?? string.Empty;
            _statusMessage = message ?? string.Empty;
            Progress = 0f;
        }

        public void UpdateProgress(string message, float progress)
        {
            _statusMessage = message ?? string.Empty;
            Progress = progress;
        }

        public void CompleteChange()
        {
            IsChangingWorld = false;
            _targetWorldName = string.Empty;
            _statusMessage = string.Empty;
            Progress = 0f;
        }

        public void Reset() => CompleteChange();
    }
}
