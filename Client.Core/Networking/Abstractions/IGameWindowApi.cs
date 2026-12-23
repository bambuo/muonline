// Client.Core/Networking/Abstractions/IGameWindowApi.cs
// Engine-agnostic operations on concrete game windows (trade, vault, Blood
// Castle timers, Devil Square dialogs) plus world-side pickup state. The head
// implements this against its UI singletons (e.g. TradeControl.Instance).

using MUnique.OpenMU.Network.Packets.ServerToClient;

namespace Client.Main.Networking
{
    /// <summary>
    /// Window/world operations invoked by shared packet handlers. Implementations
    /// must marshal to the engine main thread themselves when required.
    /// </summary>
    public interface IGameWindowApi
    {
        // ───────────── Trade ─────────────
        /// <summary>Opens the trade window (and the companion inventory window).</summary>
        void OpenTradeWindow();

        /// <summary>Closes the trade window.</summary>
        void CloseTradeWindow();

        /// <summary>Shows the inventory window.</summary>
        void ShowInventoryWindow();

        // ───────────── Vault ─────────────
        /// <summary>Updates the vault money display.</summary>
        void SetVaultZen(uint amount);

        // ───────────── Blood Castle ─────────────
        /// <summary>Shows the Blood Castle timer window (if not already visible).</summary>
        void ShowBloodCastleTimerWindow();

        /// <summary>Hides the Blood Castle timer window.</summary>
        void HideBloodCastleTimerWindow();

        /// <summary>Sets the remaining seconds on the Blood Castle timer.</summary>
        void SetBloodCastleTimerTime(int remainingSeconds);

        /// <summary>Sets the kill progress on the Blood Castle timer.</summary>
        void SetBloodCastleKillStatus(int killed, int maxKill);

        /// <summary>Shows the Blood Castle result window.</summary>
        void ShowBloodCastleResult(bool success, ulong experience, int zen, int score);

        // ───────────── Devil Square ─────────────
        /// <summary>Closes the Devil Square enter window.</summary>
        void CloseDevilSquareEnterWindow();

        /// <summary>Starts the Devil Square countdown for the given state.</summary>
        void StartDevilSquareCountdown(UpdateMiniGameState.MiniGameTypeState state);

        // ───────────── World ─────────────
        /// <summary>
        /// Clears the pickup highlight on the dropped-item visual referenced by
        /// the given raw network id (masking is handled by the implementation).
        /// </summary>
        void ResetPendingPickup(ushort rawId);
    }
}