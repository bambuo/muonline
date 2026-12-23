// Client.Main/Networking/MonoGameNetworkAdapters.cs
// MonoGame-side implementations of the Client.Core networking abstractions
// (INetworkSettings / IPacketLoggingSettings / IUiNotifier / IGameWindowApi /
// IGameSceneNavigator). MuGame injects these when constructing NetworkManager
// so the shared networking layer stays engine-agnostic.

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
    /// Wraps <see cref="MuOnlineSettings"/> into the engine-agnostic
    /// <see cref="INetworkSettings"/> consumed by Client.Core's NetworkManager.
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
    /// Wraps <see cref="PacketLoggingSettings"/> for <see cref="IPacketLoggingSettings"/>.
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
    /// MonoGame UI feedback for the shared packet handlers: chat log entries,
    /// message/info popups, confirm dialogs and UI sounds.
    /// </summary>
    public sealed class MonoGameUiNotifier : IUiNotifier
    {
        /// <summary>NetworkChatMessageType values deliberately mirror Client.Main.Models.MessageType.</summary>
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
    /// MonoGame window/world operations for the shared packet handlers
    /// (trade, vault, Blood Castle timers, Devil Square dialogs, pickup state).
    /// </summary>
    public sealed class MonoGameGameWindowApi : IGameWindowApi
    {
        private static GameScene CurrentGameScene => MuGame.Instance?.ActiveScene as GameScene;

        // ───────────── Trade ─────────────
        public void OpenTradeWindow()
        {
            var scene = CurrentGameScene;
            if (scene?.TradeControl != null)
            {
                scene.TradeControl.Show();
                scene.TradeControl.BringToFront();
            }

            // Auto-open inventory as requested
            scene?.InventoryControl?.Show();
        }

        public void CloseTradeWindow() => CurrentGameScene?.TradeControl?.Hide();

        public void ShowInventoryWindow() => CurrentGameScene?.InventoryControl?.Show();

        // ───────────── Vault ─────────────
        public void SetVaultZen(uint amount) => VaultControl.Instance.SetVaultZen(amount);

        // ───────────── Blood Castle ─────────────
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

        // ───────────── Devil Square ─────────────
        public void CloseDevilSquareEnterWindow() => DevilSquareEnterControl.Instance.CloseWindow();

        public void StartDevilSquareCountdown(MUnique.OpenMU.Network.Packets.ServerToClient.UpdateMiniGameState.MiniGameTypeState state)
            => DevilSquareCountdownControl.Instance.StartCountdown(state);

        // ───────────── World ─────────────
        /// <summary>
        /// Clears the pickup highlight on the dropped-item visual referenced by
        /// the raw network id (mirrors the previous InventoryHandler logic).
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
    /// MonoGame scene navigation for NetworkManager respawn/map-change flows.
    /// Encapsulates MuGame.ActiveScene checks and GameScene world switching.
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
        /// Resets the local hero to the given tile/heading after respawn or teleport,
        /// synchronizing movement targets to avoid spurious walk animations.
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
            // Synchronize MoveTargetPosition to prevent walk animation after teleport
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