using System;
using System.Collections.Generic;
using MUnique.OpenMU.Network.Packets.ServerToClient;

namespace Client.Main.Scenes
{
    /// <summary>
    /// 线程安全的服务端聊天和通知消息队列，这些消息等待
    /// 由场景展示。数据包处理器可能运行在主线程之外，因此
    /// 生产者可以直接在锁内批量添加，也可以通过引擎主线程调度器入队。
    /// 该队列提取自
    /// <c>GameSceneNotificationController</c>，展示逻辑仍保留在各平台入口项目中。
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

        /// <summary>批量添加消息，由主线程上的场景初始化逻辑调用。</summary>
        public void Add(IEnumerable<(ServerMessage.MessageType Type, string Message)> messages)
        {
            if (messages == null)
                return;

            lock (_pending)
            {
                _pending.AddRange(messages);
            }
        }

        /// <summary>添加单条消息，可从网络线程安全调用。</summary>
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

        /// <summary>清空并取出队列内容，返回的列表由调用方负责释放。</summary>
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
