using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MUnique.OpenMU.Network.Packets.ServerToClient;
using Client.Main.Core.Client;
using Client.Main.Networking;
using Client.Main.Core.Utilities;

namespace Client.Main.Networking.PacketHandling.Handlers
{
    /// <summary>
    /// 处理血色城堡活动相关的数据包。
    /// </summary>
    public class BloodCastleHandler : IGamePacketHandler
    {
        private readonly ILogger<BloodCastleHandler> _logger;
        private readonly CharacterState _characterState;
        private readonly NetworkManager _networkManager;
        private readonly IUiNotifier _uiNotifier;
        private readonly IGameWindowApi _gameWindowApi;

        public BloodCastleHandler(
            ILoggerFactory loggerFactory,
            CharacterState characterState,
            NetworkManager networkManager,
            IUiNotifier uiNotifier,
            IGameWindowApi gameWindowApi)
        {
            _logger = loggerFactory.CreateLogger<BloodCastleHandler>();
            _characterState = characterState;
            _networkManager = networkManager;
            _uiNotifier = uiNotifier;
            _gameWindowApi = gameWindowApi;
        }

        /// <summary>
        /// 处理血色城堡游戏状态更新（0x9B）。
        /// 更新计时器、怪物数量和任务道具携带者。
        /// </summary>
        [PacketHandler(0x9B, PacketRouter.NoSubCode)]
        public Task HandleMatchGameStateAsync(Memory<byte> packet)
        {
            try
            {
                if (packet.Length < 12)
                {
                    _logger.LogWarning("MatchGameState packet too short: {Length}", packet.Length);
                    return Task.CompletedTask;
                }

                var span = packet.Span;
                byte playState = span[3];
                ushort remainSec = (ushort)((span[5] << 8) | span[4]);
                ushort maxKillMonster = (ushort)((span[7] << 8) | span[6]);
                ushort curKillMonster = (ushort)((span[9] << 8) | span[8]);
                ushort questItemCarrierIndex = (ushort)((span[11] << 8) | span[10]);
                byte questItemType = span.Length > 12 ? span[12] : (byte)0xFF;

                _logger.LogInformation("Blood Castle State: PlayState={PlayState}, Time={Time}s, Monsters={Cur}/{Max}, Carrier={Carrier}, ItemType={ItemType}",
                    playState, remainSec, curKillMonster, maxKillMonster, questItemCarrierIndex, questItemType);

                CoreRuntime.ScheduleOnMainThread(() =>
                {
                    switch (playState)
                    {
                        case 0: // Event start
                            _logger.LogInformation("Blood Castle event started!");
                            // 播放音效、设置动画等。
                            break;

                        case 1: // Playing - phase 1
                        case 4: // Playing - phase 2
                            _gameWindowApi.ShowBloodCastleTimerWindow();
                            _gameWindowApi.SetBloodCastleTimerTime(remainSec);
                            _gameWindowApi.SetBloodCastleKillStatus(curKillMonster, maxKillMonster);

                            // 处理任务道具携带者的显示。
                            if (questItemCarrierIndex != 0xFFFF && questItemType != 0xFF)
                            {
                                ushort maskedIndex = (ushort)(questItemCarrierIndex & 0x7FFF);
                                _logger.LogDebug("Quest item carrier: Index={Index}, Type={Type}", maskedIndex, questItemType);
                                // TODO：在角色模型上显示任务道具（EtcPart）。
                            }
                            break;

                        case 2: // Event end
                            _logger.LogInformation("Blood Castle event ended.");
                            _gameWindowApi.HideBloodCastleTimerWindow();
                            // 停止背景音乐等。
                            break;

                        case 3: // Special state (bridge activation?)
                            _logger.LogInformation("Blood Castle special state (bridge activation?).");
                            break;

                        default:
                            _logger.LogWarning("Unknown Blood Castle play state: {PlayState}", playState);
                            break;
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing MatchGameState packet.");
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// 处理血色城堡进入响应（0x9A）。
        /// 玩家尝试进入血色城堡后的服务端响应。
        /// </summary>
        [PacketHandler(0x9A, PacketRouter.NoSubCode)]
        public Task HandleBloodCastleEnterResponseAsync(Memory<byte> packet)
        {
            try
            {
                if (packet.Length < 4)
                {
                    _logger.LogWarning("BloodCastleEnterResponse packet too short: {Length}", packet.Length);
                    return Task.CompletedTask;
                }

                var span = packet.Span;
                byte result = span[3];

                _logger.LogInformation("Blood Castle Enter Response: Result={Result}", result);

                CoreRuntime.ScheduleOnMainThread(() =>
                {
                    string message = result switch
                    {
                        0 => "Successfully entered Blood Castle!",
                        1 => "Failed to enter Blood Castle.",
                        2 => "Blood Castle ticket not found or invalid level.",
                        3 => "You cannot enter at this time.",
                        4 => "Blood Castle is full.",
                        5 => "Your level is too low.",
                        6 => "Your level is too high.",
                        _ => $"Failed to enter Blood Castle (code: {result})."
                    };

                    if (result == 0)
                    {
                        _logger.LogInformation("Player successfully entered Blood Castle.");
                        // 成功：服务端随后会传送玩家。
                    }
                    else
                    {
                        _logger.LogWarning("Blood Castle entry failed: {Message}", message);
                        _uiNotifier.ShowInfoMessage(message);
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing BloodCastleEnterResponse packet.");
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// 处理血色城堡结果（0x9A，子操作码未知）。
        /// 该消息可能使用不同的数据包结构，当前为占位实现。
        /// </summary>
        public void HandleBloodCastleResult(bool success, ulong experience, int zen, int score)
        {
            _logger.LogInformation("Blood Castle Result: Success={Success}, Exp={Exp}, Zen={Zen}, Score={Score}",
                success, experience, zen, score);

            CoreRuntime.ScheduleOnMainThread(() =>
            {
                _gameWindowApi.ShowBloodCastleResult(success, experience, zen, score);
            });
        }
    }
}
