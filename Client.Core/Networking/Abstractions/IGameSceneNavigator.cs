// Client.Core/Networking/Abstractions/IGameSceneNavigator.cs
// NetworkManager 在收到重生或地图切换数据包时使用的场景导航抽象。
// MonoGame 平台入口项目基于 MuGame.ActiveScene 实现该接口，
// 涉及 GameScene 与 SelectCharacterScene，使共享库不依赖具体引擎。

using System.Threading.Tasks;

namespace Client.Main.Networking
{
    /// <summary>
    /// 服务端移动本地角色时所需的引擎侧场景查询与修改，
    /// 包括重生、传送和地图切换。
    /// </summary>
    public interface IGameSceneNavigator
    {
        /// <summary>角色选择场景处于活动状态时为 <see langword="true"/>，重生会交由该场景处理。</summary>
        bool IsSelectingCharacter { get; }

        /// <summary>游戏内场景处于活动状态时为 <see langword="true"/>。</summary>
        bool IsInGameScene { get; }

        /// <summary>当前世界已经显示指定地图时为 <see langword="true"/>。</summary>
        bool IsCurrentWorldMap(ushort mapId);

        /// <summary>切换到新建的游戏内场景。</summary>
        void ChangeToNewGameScene();

        /// <summary>
        /// 重生或传送后，将本地主角重置到指定地块和朝向，
        /// 同时同步移动目标以避免错误行走。
        /// </summary>
        void ResetHero(byte x, byte y, byte direction);

        /// <summary>
        /// 尝试将当前世界切换到指定地图。
        /// 如果地图 ID 没有已注册的世界则返回 <see langword="false"/>，此时调用方
        /// 会重新创建游戏场景。
        /// </summary>
        Task<bool> TryChangeMapAsync(ushort mapId);
    }
}
