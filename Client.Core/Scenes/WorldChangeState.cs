using System;

namespace Client.Main.Scenes
{
    /// <summary>
    /// 进行中的世界或地图切换的引擎无关状态。该状态提取自
    /// <c>GameSceneMapController</c>；该控制器保留 MonoGame 加载界面
    /// 和世界实例化逻辑，使 Godot 平台入口项目能够基于同一状态机驱动
    /// 自身的过渡界面。
    /// </summary>
    public sealed class WorldChangeState
    {
        private string _targetWorldName = string.Empty;
        private string _statusMessage = string.Empty;

        /// <summary>地图切换进行中时为 <see langword="true"/>，此时暂停游戏操作输入。</summary>
        public bool IsChangingWorld { get; private set; }

        /// <summary>目标世界的显示名称；调用 BeginChange 之前为空。</summary>
        public string TargetWorldName => _targetWorldName;

        /// <summary>加载界面的最新进度消息。</summary>
        public string StatusMessage => _statusMessage;

        /// <summary>[0..1] 范围内的最新进度值。</summary>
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
