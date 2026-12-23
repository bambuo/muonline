using System;
using System.Collections.Generic;
using MUnique.OpenMU.Network.Packets.ServerToClient;

namespace Client.Main.Scenes
{
    /// <summary>
    /// Thread-safe queue of server chat/notification messages waiting to be
    /// presented by the scene. Packet handlers can run off the main thread, so
    /// producers either batch-add directly (under lock) or enqueue through the
    /// engine main-thread marshal. Extracted from
    /// <c>GameSceneNotificationController</c>; presentation stays in the heads.
    /// </summary>
    public sealed class PendingServerMessageQueue
    {
        private readonly List<(ServerMessage.MessageType Type, string Message)> _pending = new();

        public int Count
        {
            get
            {
                lock (_pending)
                {
                    return _pending.Count;
                }
            }
        }

        /// <summary>Batch-adds messages (called from scene setup on the main thread).</summary>
        public void Add(IEnumerable<(ServerMessage.MessageType Type, string Message)> messages)
        {
            if (messages == null)
                return;

            lock (_pending)
            {
                _pending.AddRange(messages);
            }
        }

        /// <summary>Adds a single message; safe to call from network threads.</summary>
        public void Enqueue(ServerMessage.MessageType messageType, string message)
        {
            CoreRuntime.ScheduleOnMainThread(() =>
            {
                lock (_pending)
                {
                    _pending.Add((messageType, message));
                }
            });
        }

        /// <summary>Drains the queue; callers own the returned list.</summary>
        public List<(ServerMessage.MessageType Type, string Message)> TakeAll()
        {
            lock (_pending)
            {
                if (_pending.Count == 0)
                    return null;

                var batch = new List<(ServerMessage.MessageType Type, string Message)>(_pending);
                _pending.Clear();
                return batch;
            }
        }
    }
}
