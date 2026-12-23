using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Client.Main.Controls.UI;
using Client.Main.Models;
using Client.Main.Objects.Player;
using Microsoft.Extensions.Logging;

namespace Client.Main.Scenes
{
    internal sealed class GameSceneDuelController
    {
        private readonly GameScene _scene;
        private readonly ChatLogWindow _chatLog;
        private readonly ILogger _logger;

        public GameSceneDuelController(GameScene scene, ChatLogWindow chatLog, ILogger logger)
        {
            _scene = scene;
            _chatLog = chatLog;
            _logger = logger;
        }

        public bool TryHandleDuelChatCommand(string message)
        {
            // Command parsing lives in the engine-agnostic DuelRules (Client.Core/Scenes).
            var command = DuelRules.TryParseChatCommand(message, out string targetName);
            if (command == DuelChatCommand.Stop)
            {
                TrySendDuelStopRequest();
                return true;
            }

            if (command == DuelChatCommand.Start)
            {
                TrySendDuelStartRequest(targetName);
                return true;
            }

            return false;
        }

        public void OnDuelRequestedFromContextMenu(ushort targetPlayerId, string targetPlayerName)
        {
            if (_scene.World == null || _scene.Hero == null)
            {
                return;
            }

            PlayerObject targetPlayer = null;
            var players = _scene.World.Players;
            for (int i = 0; i < players.Count; i++)
            {
                var p = players[i];
                if (p != null && p.NetworkId == targetPlayerId)
                {
                    targetPlayer = p;
                    break;
                }
            }

            if (targetPlayer == null)
            {
                _chatLog?.AddMessage("System", "Target player is no longer available.", MessageType.Error);
                return;
            }

            if (!CanRequestDuelWithTarget(targetPlayer, explicitTarget: true, out string reason))
            {
                _chatLog?.AddMessage("System", reason, MessageType.Error);
                return;
            }

            var characterService = MuGame.Network?.GetCharacterService();
            if (characterService == null)
            {
                _chatLog?.AddMessage("System", "CharacterService not available.", MessageType.Error);
                return;
            }

            Task.Run(async () =>
            {
                try
                {
                    await characterService.SendDuelStartRequestAsync(targetPlayerId, targetPlayerName);
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Failed to send duel request.");
                    MuGame.ScheduleOnMainThread(() =>
                    {
                        _chatLog?.AddMessage("System", "Failed to send duel request.", MessageType.Error);
                    });
                }
            });
        }

        public bool IsDuelAttackTarget(PlayerObject targetPlayer)
        {
            if (targetPlayer == null)
                return false;

            return DuelRules.IsDuelAttackTarget(MuGame.Network?.GetCharacterState(), targetPlayer.NetworkId);
        }

        private void TrySendDuelStopRequest()
        {
            if (IsInChaosCastle())
            {
                _chatLog?.AddMessage("System", "You can't use duel commands in Chaos Castle.", MessageType.System);
                return;
            }

            var state = MuGame.Network?.GetCharacterState();
            if (state == null)
            {
                return;
            }

            if (!state.IsDuelActive)
            {
                return;
            }

            var characterService = MuGame.Network?.GetCharacterService();
            if (characterService == null)
            {
                _chatLog?.AddMessage("System", "CharacterService not available.", MessageType.Error);
                return;
            }

            Task.Run(async () =>
            {
                try
                {
                    await characterService.SendDuelStopRequestAsync();
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Failed to send duel stop request.");
                    MuGame.ScheduleOnMainThread(() =>
                    {
                        _chatLog?.AddMessage("System", "Failed to stop duel.", MessageType.Error);
                    });
                }
            });
        }

        private void TrySendDuelStartRequest(string targetName = null)
        {
            if (_scene.Hero == null || _scene.World == null)
            {
                return;
            }

            if (IsInChaosCastle())
            {
                _chatLog?.AddMessage("System", "You can't use duel commands in Chaos Castle.", MessageType.System);
                return;
            }

            var state = MuGame.Network?.GetCharacterState();
            if (state == null)
            {
                return;
            }

            if (state.IsDuelActive)
            {
                _chatLog?.AddMessage("System", "You are already in a duel.", MessageType.System);
                return;
            }

            if (state.Level < 30)
            {
                _chatLog?.AddMessage("System", "You must be at least level 30 to start a duel.", MessageType.Error);
                return;
            }

            var targetPlayer = FindDuelTarget(targetName);
            if (targetPlayer == null)
            {
                _chatLog?.AddMessage("System", "No valid duel target found nearby.", MessageType.Error);
                return;
            }

            if (!CanRequestDuelWithTarget(targetPlayer, explicitTarget: !string.IsNullOrWhiteSpace(targetName), out string reason))
            {
                _chatLog?.AddMessage("System", reason, MessageType.Error);
                return;
            }

            var characterService = MuGame.Network?.GetCharacterService();
            if (characterService == null)
            {
                _chatLog?.AddMessage("System", "CharacterService not available.", MessageType.Error);
                return;
            }

            Task.Run(async () =>
            {
                try
                {
                    await characterService.SendDuelStartRequestAsync(targetPlayer.NetworkId, targetPlayer.Name);
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Failed to send duel start request.");
                    MuGame.ScheduleOnMainThread(() =>
                    {
                        _chatLog?.AddMessage("System", "Failed to send duel request.", MessageType.Error);
                    });
                }
            });
        }

        private PlayerObject FindDuelTarget(string targetName)
        {
            if (_scene.Hero == null || _scene.World == null)
            {
                return null;
            }

            // Target matching rules live in the engine-agnostic DuelRules (Client.Core/Scenes).
            var players = _scene.World.Players;
            var candidates = new List<DuelTargetCandidate>(players.Count);
            for (int i = 0; i < players.Count; i++)
            {
                var p = players[i];
                if (p == null || p == _scene.Hero)
                {
                    continue;
                }

                candidates.Add(new DuelTargetCandidate(p.NetworkId, p.Name, p.IsDead, p.Location, p.Direction));
            }

            var match = DuelRules.FindDuelTarget(
                candidates,
                _scene.Hero.NetworkId,
                _scene.Hero.Location,
                _scene.Hero.Direction,
                targetName);

            if (match == null)
            {
                return null;
            }

            for (int i = 0; i < players.Count; i++)
            {
                if (players[i] != null && players[i].NetworkId == match.Value.NetworkId)
                {
                    return players[i];
                }
            }

            return null;
        }

        private bool CanRequestDuelWithTarget(PlayerObject target, bool explicitTarget, out string reason)
        {
            // Validation rules live in the engine-agnostic DuelRules (Client.Core/Scenes).
            return DuelRules.CanRequestDuel(
                MuGame.Network?.GetCharacterState(),
                _scene.Hero?.Location ?? default,
                _scene.Hero?.Direction ?? default,
                target?.Location ?? default,
                target?.Direction ?? default,
                target?.IsDead ?? false,
                _scene.Hero == null || target == null || target == _scene.Hero,
                explicitTarget,
                out reason);
        }

        private bool IsInChaosCastle()
        {
            if (_scene.World == null)
            {
                return false;
            }

            return DuelRules.IsChaosCastleWorld(_scene.World.WorldIndex);
        }
    }
}
