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
    /// 从 <c>GameSceneDuelController</c> 提取的与引擎无关的决斗逻辑，
    /// 包括聊天命令解析、目标搜索规则、请求校验以及混沌城堡限制。控制器仅保留引擎侧连接代码，
    /// 例如玩家对象、聊天窗口和网络调用。
    /// </summary>
    public static class DuelRules
    {
        public const int MinimumDuelLevel = 30;

        /// <summary>禁止使用决斗命令的世界索引，即从 1 开始的地图 ID。</summary>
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

        /// <summary>解析 "/duelstart [name]" 和 "/duelend" 聊天命令。</summary>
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

        /// <summary>给定玩家 ID 是当前决斗对手时返回 <see langword="true"/>。</summary>
        public static bool IsDuelAttackTarget(CharacterState state, ushort targetNetworkId)
        {
            if (state == null || !state.IsDuelActive)
                return false;

            ushort enemyId = state.GetDuelPlayerId(CharacterState.DuelPlayerType.Enemy);
            if (enemyId == 0)
                return false;

            return targetNetworkId == enemyId;
        }

        /// <summary>玩家需要面向的方向，以与 <paramref name="direction"/> 相反。</summary>
        public static Direction GetOppositeDirection(Direction direction)
            => (Direction)(((int)direction + 4) & 7);

        /// <summary>决斗请求的共享校验；失败时返回 <see langword="false"/> 并提供面向玩家的原因。</summary>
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

        /// <summary>按名称查找决斗候选人，或按相邻位置和朝向查找。</summary>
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

    /// <summary>可被邀请参加决斗的玩家的引擎中立描述。</summary>
    public readonly record struct DuelTargetCandidate(
        ushort NetworkId,
        string Name,
        bool IsDead,
        Vector2 Location,
        Direction Direction);
}
