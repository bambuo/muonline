// Client.Core/Networking/Abstractions/IGameWindowApi.cs
// 对具体游戏窗口执行与引擎无关的操作，包括交易、仓库、血色
// 城堡计时器、恶魔广场对话框，以及世界侧拾取状态。平台入口项目
// 针对界面单例实现该接口，例如 TradeControl.Instance。

using MUnique.OpenMU.Network.Packets.ServerToClient;

namespace Client.Main.Networking
{
    /// <summary>
    /// 共享数据包处理器调用的窗口和世界操作。实现类在需要时
    /// 必须自行切换到引擎主线程。
    /// </summary>
    public interface IGameWindowApi
    {
        // ───────────── 交易 ─────────────
        /// <summary>打开交易窗口及配套的背包窗口。</summary>
        void OpenTradeWindow();

        /// <summary>关闭交易窗口。</summary>
        void CloseTradeWindow();

        /// <summary>显示背包窗口。</summary>
        void ShowInventoryWindow();

        // ───────────── 仓库 ─────────────
        /// <summary>更新仓库金币显示。</summary>
        void SetVaultZen(uint amount);

        // ───────────── 血色城堡 ─────────────
        /// <summary>显示血色城堡计时窗口（若尚未显示）。</summary>
        void ShowBloodCastleTimerWindow();

        /// <summary>隐藏血色城堡计时窗口。</summary>
        void HideBloodCastleTimerWindow();

        /// <summary>设置血色城堡计时器的剩余秒数。</summary>
        void SetBloodCastleTimerTime(int remainingSeconds);

        /// <summary>设置血色城堡计时器的击杀进度。</summary>
        void SetBloodCastleKillStatus(int killed, int maxKill);

        /// <summary>显示血色城堡结果窗口。</summary>
        void ShowBloodCastleResult(bool success, ulong experience, int zen, int score);

        // ───────────── 恶魔广场 ─────────────
        /// <summary>关闭恶魔广场进入窗口。</summary>
        void CloseDevilSquareEnterWindow();

        /// <summary>按给定状态启动恶魔广场倒计时。</summary>
        void StartDevilSquareCountdown(UpdateMiniGameState.MiniGameTypeState state);

        // ───────────── 世界 ─────────────
        /// <summary>
        /// 清除指定原始网络 ID 对应掉落物视觉对象的拾取高亮，
        /// 掩码处理由具体实现负责。
        /// </summary>
        void ResetPendingPickup(ushort rawId);
    }
}