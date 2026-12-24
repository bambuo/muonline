// Client.Core/Networking/Abstractions/IUiNotifier.cs
// 供数据包处理器使用的界面通知抽象。引擎入口项目提供具体实现，
// 包括聊天日志、消息窗口、确认对话框和音效，使共享处理器
// 无需直接接触引擎侧的界面类型。

using System;

namespace Client.Main.Networking
{
    /// <summary>
    /// 共享网络层使用的聊天与系统消息分类。
    /// 数值与引擎侧的消息类型枚举保持一致，便于平台入口项目
    /// 通过强制转换映射，例如 Client.Main.Models.MessageType。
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
    /// 展示数据包处理过程中产生的面向用户反馈，包括聊天日志、
    /// 消息或信息弹窗、确认请求以及界面音效。
    /// </summary>
    public interface IUiNotifier
    {
        /// <summary>向游戏内聊天日志追加消息。</summary>
        void AddChatMessage(string sender, string message, NetworkChatMessageType type);

        /// <summary>显示临时消息弹窗，即类似模态的结果窗口。</summary>
        void ShowMessageWindow(string message);

        /// <summary>显示简单的信息对话框。</summary>
        void ShowInfoMessage(string message);

        /// <summary>显示接受或拒绝请求，回调在主线程执行。</summary>
        void ShowConfirmRequest(string text, Action onAccept, Action onReject);

        /// <summary>按路径播放界面音效缓冲区，例如 "Sound/pGetItem.wav"。</summary>
        void PlaySound(string soundPath);
    }
}