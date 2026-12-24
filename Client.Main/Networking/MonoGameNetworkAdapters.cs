// Client.Main/Networking/MonoGameNetworkAdapters.cs
// Client.Core 网络抽象的 MonoGame 侧实现，包括
// INetworkSettings、IPacketLoggingSettings、IUiNotifier、IGameWindowApi 和
// IGameSceneNavigator。MuGame 在构造 NetworkManager 时注入这些实现，
// 使共享网络层保持与具体引擎无关。

using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;
using Client.Main.Configuration;
using Client.Main.Controls;
using Client.Main.Controls.UI;
using Client.Main.Controls.UI.Game;
using Client.Main.Controls.UI.Game.Hud;
using Client.Main.Controllers;
using Client.Main.Models;
using Client.Main.Objects;
using Client.Main.Scenes;

namespace Client.Main.Networking
{
    /// <summary>
    /// 将 <see cref="MuOnlineSettings"/> 包装为与引擎无关、
    /// 供 Client.Core 中 NetworkManager 使用的 <see cref="INetworkSettings"/>。
    /// </summary>
    public sealed class MuOnlineSettingsAdapter : INetworkSettings
    {
        private readonly MuOnlineSettings _settings;
        private readonly PacketLoggingSettingsAdapter _packetLogging;

        public MuOnlineSettingsAdapter(MuOnlineSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _packetLogging = new PacketLoggingSettingsAdapter(settings.PacketLogging ?? new PacketLoggingSettings());
        }

        public string ConnectServerHost
        {
            get => _settings.ConnectServerHost;
            set => _settings.ConnectServerHost = value;
        }

        public int ConnectServerPort
        {
            get => _settings.ConnectServerPort;
            set => _settings.ConnectServerPort = value;
        }

        public string ProtocolVersion => _settings.ProtocolVersion;
        public string ClientVersion => _settings.ClientVersion;
        public string ClientSerial => _settings.ClientSerial;
        public IReadOnlyDictionary<byte, byte> DirectionMap => _settings.DirectionMap;
        public IPacketLoggingSettings PacketLogging => _packetLogging;
    }

    /// <summary>
    /// 为 <see cref="IPacketLoggingSettings"/> 包装 <see cref="PacketLoggingSettings"/>。
    /// </summary>
    public sealed class PacketLoggingSettingsAdapter : IPacketLoggingSettings
    {
        private readonly PacketLoggingSettings _settings;

        public PacketLoggingSettingsAdapter(PacketLoggingSettings settings)
            => _settings = settings ?? throw new ArgumentNullException(nameof(settings));

        public bool ShowWeather => _settings.ShowWeather;
        public bool ShowDamage => _settings.ShowDamage;
        public bool LogPacketsHex => _settings.LogPacketsHex;
        public int LogPacketsHexMaxBytes => _settings.LogPacketsHexMaxBytes;
    }

    /// <summary>
    /// 为共享数据包处理器提供 MonoGame 界面反馈，包括聊天日志条目、
    /// 消息与信息弹窗、确认对话框以及界面音效。
    /// </summary>
    public sealed class MonoGameUiNotifier : IUiNotifier
    {
        /// <summary>NetworkChatMessageType 的数值刻意与 Client.Main.Models.MessageType 保持一致。</summary>
        private static MessageType Map(NetworkChatMessageType type) => (MessageType)(int)type;

        public void AddChatMessage(string sender, string message, NetworkChatMessageType type)
        {
            var gameScene = MuGame.Instance?.ActiveScene as GameScene;
            gameScene?.ChatLog?.AddMessage(sender, message, Map(type));
        }

        public void ShowMessageWindow(string message) => MessageWindow.Show(message);

        public void ShowInfoMessage(string message) => RequestDialog.ShowInfo(message);

        public void ShowConfirmRequest(string text, Action onAccept, Action onReject)
            => RequestDialog.Show(text, onAccept, onReject);

        public void PlaySound(string soundPath) => SoundController.Instance.PlayBuffer(soundPath);
    }

    /// <summary>
    /// 为共享数据包处理器提供 MonoGame 窗口和世界操作，
    /// 包括交易、仓库、血色城堡计时器、恶魔广场对话框和拾取状态。
    /// </summary>
    public sealed class MonoGameGameWindowApi : IGameWindowApi
    {
        private static GameScene CurrentGameScene => MuGame.Instance?.ActiveScene as GameScene;

        // ───────────── 交易 ─────────────
        public void OpenTradeWindow()
        {
            var scene = CurrentGameScene;
            if (scene?.TradeControl != null)
            {
                scene.TradeControl.Show();
                scene.TradeControl.BringToFront();
            }

            // 按请求自动打开背包。
            scene?.InventoryControl?.Show();
        }

        public void CloseTradeWindow() => CurrentGameScene?.TradeControl?.Hide();

        public void ShowInventoryWindow() => CurrentGameScene?.InventoryControl?.Show();

        // ───────────── 仓库 ─────────────
        public void SetVaultZen(uint amount) => VaultControl.Instance.SetVaultZen(amount);

        // ───────────── 血色城堡 ─────────────
        public void ShowBloodCastleTimerWindow()
        {
            var timeControl = BloodCastleTimeControl.Instance;
            if (timeControl != null && !timeControl.Visible)
            {
                timeControl.ShowWindow();
            }
        }

        public void HideBloodCastleTimerWindow() => BloodCastleTimeControl.Instance?.HideWindow();

        public void SetBloodCastleTimerTime(int remainingSeconds)
            => BloodCastleTimeControl.Instance.SetTime(remainingSeconds);

        public void SetBloodCastleKillStatus(int killed, int maxKill)
            => BloodCastleTimeControl.Instance.SetKillMonsterStatus(killed, maxKill);

        public void ShowBloodCastleResult(bool success, ulong experience, int zen, int score)
            => BloodCastleResultControl.Instance.ShowResult(success, experience, zen, score);

        // ───────────── 恶魔广场 ─────────────
        public void CloseDevilSquareEnterWindow() => DevilSquareEnterControl.Instance.CloseWindow();

        public void StartDevilSquareCountdown(MUnique.OpenMU.Network.Packets.ServerToClient.UpdateMiniGameState.MiniGameTypeState state)
            => DevilSquareCountdownControl.Instance.StartCountdown(state);

        // ───────────── 世界 ─────────────
        /// <summary>
        /// 清除指定原始网络 ID 对应的掉落物视觉对象上的拾取高亮，
        /// 该逻辑与之前 InventoryHandler 中的实现一致。
        /// </summary>
        public void ResetPendingPickup(ushort rawId)
        {
            var world = MuGame.Instance?.ActiveScene?.World as WalkableWorldControl;
            if (world == null)
                return;

            ushort masked = (ushort)(rawId & 0x7FFF);
            DroppedItemObject obj = null;
            var droppedItems = world.DroppedItems;
            for (int i = 0; i < droppedItems.Count; i++)
            {
                var candidate = droppedItems[i];
                if (candidate != null && candidate.NetworkId == masked)
                {
                    obj = candidate;
                    break;
                }
            }
            obj?.ResetPickupState();
        }
    }

    /// <summary>
    /// 为 NetworkManager 的重生和地图切换流程提供 MonoGame 场景导航。
    /// 封装 MuGame.ActiveScene 检查与 GameScene 世界切换。
    /// </summary>
    public sealed class MonoGameSceneNavigator : IGameSceneNavigator
    {
        public bool IsSelectingCharacter => MuGame.Instance?.ActiveScene is SelectCharacterScene;

        public bool IsInGameScene => MuGame.Instance?.ActiveScene is GameScene;

        public bool IsCurrentWorldMap(ushort mapId)
        {
            var gs = MuGame.Instance?.ActiveScene as GameScene;
            var currentWorld = gs?.World as WalkableWorldControl;
            return currentWorld != null && currentWorld.MapId == mapId;
        }

        public void ChangeToNewGameScene() => MuGame.Instance?.ChangeScene(new GameScene());

        /// <summary>
        /// 重生或传送后将本地主角重置到指定地块和朝向，
        /// 并同步移动目标以避免错误播放行走动画。
        /// </summary>
        public void ResetHero(byte x, byte y, byte direction)
        {
            var gs = MuGame.Instance?.ActiveScene as GameScene;
            var hero = gs?.Hero;
            if (hero == null)
                return;

            hero.Reset();
            hero.Location = new Vector2(x, y);
            hero.Direction = (Client.Main.Models.Direction)direction;
            // 同步 MoveTargetPosition，防止传送后播放行走动画。
            hero.MoveTargetPosition = hero.TargetPosition;
            hero.Position = hero.TargetPosition;
        }

        public async Task<bool> TryChangeMapAsync(ushort mapId)
        {
            var gs = MuGame.Instance?.ActiveScene as GameScene;
            if (gs == null)
                return false;

            if (GameScene.MapWorldRegistry.TryGetValue((byte)mapId, out var worldType))
            {
                await gs.ChangeMap(worldType);
                return true;
            }

            return false;
        }
    }
}
