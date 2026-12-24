using System;
using System.Threading.Tasks;

namespace Client.Main.Networking.PacketHandling.Handlers
{
    /// <summary>
    /// 定义可处理特定游戏数据包的类所需实现的接口。
    /// 数据包注册通常通过方法上的 PacketHandlerAttribute 完成。
    /// </summary>
    public interface IGamePacketHandler
    {
        // 接口本身不要求实现任何特定方法，
        // 因为注册依赖实现类中的特性。
        // 该接口主要用作标记接口，并用于依赖注入分组。
    }
}