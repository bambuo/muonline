// Client.Core/Networking/Abstractions/IUiNotifier.cs
// UI notification abstraction for packet handlers. The engine head provides an
// implementation (chat log, message windows, confirm dialogs, sounds) so the
// shared handlers never touch engine-side UI types directly.

using System;

namespace Client.Main.Networking
{
    /// <summary>
    /// Chat/system message classification used on the shared networking layer.
    /// Numeric values align with the engine-side message type enum so heads can
    /// map them by cast (e.g. Client.Main.Models.MessageType).
    /// </summary>
    public enum NetworkChatMessageType
    {
        Chat = 1,
        Whisper = 2,
        System = 3,
        Error = 4,
        Party = 5,
        Guild = 6,
        Union = 7,
        Gens = 8,
        Gm = 9,
        Info = 10,
    }

    /// <summary>
    /// Presents user-facing feedback raised from packet handling: chat log
    /// entries, message/info popups, confirm requests, and UI sound effects.
    /// </summary>
    public interface IUiNotifier
    {
        /// <summary>Appends a message to the in-game chat log.</summary>
        void AddChatMessage(string sender, string message, NetworkChatMessageType type);

        /// <summary>Shows a transient message popup (modal-ish result window).</summary>
        void ShowMessageWindow(string message);

        /// <summary>Shows a simple informational dialog.</summary>
        void ShowInfoMessage(string message);

        /// <summary>Shows an accept/reject request; callbacks run on the main thread.</summary>
        void ShowConfirmRequest(string text, Action onAccept, Action onReject);

        /// <summary>Plays a UI sound buffer by path (e.g. "Sound/pGetItem.wav").</summary>
        void PlaySound(string soundPath);
    }
}