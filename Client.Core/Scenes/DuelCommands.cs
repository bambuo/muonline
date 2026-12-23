using System;
using System.Collections.Generic;
using System.Numerics;
using Client.Main.Core.Client;
using Client.Main.Models;

namespace Client.Main.Scenes
{
    public enum DuelChatCommand
    {
        None,
        Start,
        Stop
    }

    /// <summary>
    /// Engine-agnostic duel logic extracted from <c>GameSceneDuelController</c>:
    /// chat command parsing, target search rules, request validation and chaos
    /// castle restrictions. The controller keeps only engine-side plumbing
    /// (player objects, chat window, network calls).
    /// </summary>
    public static class DuelRules
    {
        public const int MinimumDuelLevel = 30;

        /// <summary>World indexes (1-based map ids) where duel commands are blocked.</summary>
        public static bool IsChaosCastleWorld(int worldIndex)
        {
            int mapId = worldIndex - 1;
            if (mapId < 0)
                return false;

            if (mapId >= 18 && mapId <= 23)
                return true;

            if (mapId == 53 || mapId == 97)
                return true;

            return false;
        }

        /// <summary>Parses "/duelstart [name]" and "/duelend" chat commands.</summary>
        public static DuelChatCommand TryParseChatCommand(string message, out string targetName)
        {
            targetName = null;

            if (string.IsNullOrWhiteSpace(message))
                return DuelChatCommand.None;

            string command = message.Trim();
            if (command.Length > 0 && (command[0] == '~' || command[0] == '@' || command[0] == '$'))
            {
                command = command.Substring(1).TrimStart();
            }

            if (command.StartsWith("/duelend", StringComparison.OrdinalIgnoreCase))
                return DuelChatCommand.Stop;

            if (command.StartsWith("/duelstart", StringComparison.OrdinalIgnoreCase))
            {
                string[] parts = command.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                targetName = parts.Length >= 2 ? parts[1] : null;
                return DuelChatCommand.Start;
            }

            return DuelChatCommand.None;
        }

        /// <summary>True when the given player id is the current duel opponent.</summary>
        public static bool IsDuelAttackTarget(CharacterState state, ushort targetNetworkId)
        {
            if (state == null || !state.IsDuelActive)
                return false;

            ushort enemyId = state.GetDuelPlayerId(CharacterState.DuelPlayerType.Enemy);
            if (enemyId == 0)
                return false;

            return targetNetworkId == enemyId;
        }

        /// <summary>Direction a player must face to be opposite of <paramref name="direction"/>.</summary>
        public static Direction GetOppositeDirection(Direction direction)
            => (Direction)(((int)direction + 4) & 7);

        /// <summary>Shared validation for duel requests; returns false with a player-facing reason.</summary>
        public static bool CanRequestDuel(
            CharacterState state,
            in Vector2 heroLocation,
            Direction heroDirection,
            in Vector2 targetLocation,
            Direction targetDirection,
            bool targetIsDead,
            bool targetIsSelf,
            bool explicitTarget,
            out string reason)
        {
            reason = string.Empty;

            if (targetIsSelf)
            {
                reason = "Invalid duel target.";
                return false;
            }

            if (targetIsDead)
            {
                reason = "You can't duel a dead player.";
                return false;
            }

            if (state == null)
            {
                reason = "Character state not available.";
                return false;
            }

            if (state.IsDuelActive)
            {
                reason = "You are already in a duel.";
                return false;
            }

            if (state.Level < MinimumDuelLevel)
            {
                reason = $"You must be at least level {MinimumDuelLevel} to start a duel.";
                return false;
            }

            if (Math.Abs(targetLocation.X - heroLocation.X) > 1 || Math.Abs(targetLocation.Y - heroLocation.Y) > 1)
            {
                reason = "You must be standing next to the target player to start a duel.";
                return false;
            }

            if (!explicitTarget && targetDirection != GetOppositeDirection(heroDirection))
            {
                reason = "You need to face the target player to start a duel.";
                return false;
            }

            return true;
        }

        /// <summary>Searches duel candidates by name, or by adjacency + facing.</summary>
        public static DuelTargetCandidate? FindDuelTarget(
            IReadOnlyList<DuelTargetCandidate> candidates,
            ushort heroNetworkId,
            in Vector2 heroLocation,
            Direction heroDirection,
            string targetName)
        {
            if (!string.IsNullOrWhiteSpace(targetName))
            {
                for (int i = 0; i < candidates.Count; i++)
                {
                    var candidate = candidates[i];
                    if (candidate.NetworkId == heroNetworkId)
                        continue;

                    if (string.Equals(candidate.Name, targetName, StringComparison.OrdinalIgnoreCase))
                        return candidate.IsDead ? null : candidate;
                }

                return null;
            }

            Direction oppositeHeroDir = GetOppositeDirection(heroDirection);
            for (int i = 0; i < candidates.Count; i++)
            {
                var candidate = candidates[i];
                if (candidate.NetworkId == heroNetworkId || candidate.IsDead)
                    continue;

                if (Math.Abs(candidate.Location.X - heroLocation.X) <= 1 &&
                    Math.Abs(candidate.Location.Y - heroLocation.Y) <= 1 &&
                    candidate.Direction == oppositeHeroDir)
                {
                    return candidate;
                }
            }

            return null;
        }
    }

    /// <summary>Engine-neutral description of a player that can be invited to a duel.</summary>
    public readonly record struct DuelTargetCandidate(
        ushort NetworkId,
        string Name,
        bool IsDead,
        Vector2 Location,
        Direction Direction);
}
