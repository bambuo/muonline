using System.Collections.Generic;
using Client.Main.Controls.UI;
using Client.Main.Models;
using Client.Main.MathTypes;
using System.Numerics;
using MUnique.OpenMU.Network.Packets.ServerToClient;

namespace Client.Main.Scenes
{
    internal sealed class GameSceneNotificationController
    {
        private readonly Controls.UI.NotificationManager _notificationManager;
        private readonly ChatLogWindow _chatLog;
        // Engine-agnostic pending-message queue shared with the Godot head (Client.Core/Scenes).
        private readonly PendingServerMessageQueue _pendingQueue = new();
        private static readonly Dictionary<ServerMessage.MessageType, Color> NotificationColors = new()
        {
            { ServerMessage.MessageType.GoldenCenter, Color.Goldenrod },
            { ServerMessage.MessageType.BlueNormal, new Color(100, 150, 255) },
            { ServerMessage.MessageType.GuildNotice, new Color(144, 238, 144) }
        };

        public GameSceneNotificationController(Controls.UI.NotificationManager notificationManager, ChatLogWindow chatLog)
        {
            _notificationManager = notificationManager;
            _chatLog = chatLog;
        }

        public void AddPending(IEnumerable<(ServerMessage.MessageType Type, string Message)> messages)
        {
            _pendingQueue.Add(messages);
        }

        public void Enqueue(ServerMessage.MessageType messageType, string message)
        {
            _pendingQueue.Enqueue(messageType, message);
        }

        public void ProcessPending()
        {
            if (_notificationManager == null)
                return;

            var currentBatch = _pendingQueue.TakeAll();
            if (currentBatch == null)
                return;

            foreach (var pending in currentBatch)
            {
                if (NotificationColors.TryGetValue(pending.Type, out Color notificationColor))
                {
                    if (pending.Type != ServerMessage.MessageType.BlueNormal)
                    {
                        _notificationManager.AddNotification(pending.Message, notificationColor);
                    }
                }
                else
                {
                    _chatLog?.AddMessage(string.Empty, pending.Message, MessageType.System);
                }

                if (pending.Type == ServerMessage.MessageType.BlueNormal)
                {
                    _chatLog?.AddMessage(string.Empty, pending.Message, MessageType.System);
                }
            }
        }
    }
}
