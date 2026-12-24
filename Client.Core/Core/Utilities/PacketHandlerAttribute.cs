using System;

namespace Client.Main.Core.Utilities
{
    /// <summary>
    /// 用于将方法标记为特定网络数据包处理器的特性，以主操作码和子操作码标识数据包。
    /// 该特性用于将传入数据包路由到相应的处理方法。
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
    public sealed class PacketHandlerAttribute : Attribute
    {
        /// <summary>
        /// 获取此处理器要处理的数据包主操作码。
        /// </summary>
        public byte MainCode { get; }

        /// <summary>
        /// 获取此处理器要处理的数据包子操作码。
        /// </summary>
        public byte SubCode { get; }

        /// <summary>
        /// 初始化 <see cref="PacketHandlerAttribute"/> 类的新实例。
        /// </summary>
        /// <param name="mainCode">数据包主操作码。</param>
        /// <param name="subCode">数据包子操作码；数据包没有子操作码时使用 0xFF。</param>
        public PacketHandlerAttribute(byte mainCode, byte subCode)
        {
            MainCode = mainCode;
            SubCode = subCode;
        }
    }
}