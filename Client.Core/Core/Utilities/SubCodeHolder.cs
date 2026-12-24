using System.Collections.Generic;
using MUnique.OpenMU.Network.Packets.ConnectServer;
using MUnique.OpenMU.Network.Packets.ServerToClient;

namespace Client.Main.Core.Utilities
{
    /// <summary>
    /// 保存已知使用子操作码的 Game Server 数据包主操作码集合的静态类。
    /// 这对 PacketRouter 正确识别数据包处理器至关重要，因为带子操作码的数据包需要主操作码和子操作码才能路由。
    /// </summary>
    public static class SubCodeHolder
    {
        /// <summary>
        /// 包含带子操作码的 Game Server 数据包主操作码的 HashSet。
        /// 初始数据来自 MUnique.OpenMU.Network 的 ServerToClientPackets.cs，并补充了已确认使用子操作码的其他操作码。
        /// </summary>
        private static readonly HashSet<byte> CodesWithSubCode = new HashSet<byte>
        {
            LoginResponse.Code, // F1 - Login response packet
            CharacterList.Code, // F3 - Character list packet
            TradeMoneySetResponse.Code, // 3A - Trade money set response packet
            PlayerShopSetItemPriceResponse.Code, // 3F - Player shop set item price response packet
            CurrentHealthAndShield.Code, // 26 - Current health and shield status packet
            CurrentManaAndAbility.Code, // 27 - Current mana and ability status packet
            LegacyQuestMonsterKillInfo.Code, // A4 - Legacy quest monster kill information packet
            DuelStartResult.Code, // AA - Duel start result packet
            ChaosCastleEnterResult.Code, // AF - Chaos Castle enter result packet
            IllusionTempleEnterResult.Code, // BF - Illusion Temple enter result packet
            QuestEventResponse.Code, // F6 - Quest event response packet
            OpenNpcDialog.Code, // F9 - Open NPC dialog packet
            CharacterClassCreationUnlock.Code, // DE - Character class creation unlock packet
            MasterCharacterLevelUpdate.Code, // F3 - Master character level update packet
            MasterSkillLevelUpdate.Code, // F3 - Master skill level update packet
            MasterSkillList.Code, // F3 - Master skill list packet
            MapChanged.Code, // 1C - Map changed packet
                             // 来自 ServerToClientPackets.cs 及已确认的其他带子操作码数据包：
            0x22, // Handling FF/FE/01 for Item Pickup/Money Update
            0xC1, // Friend Add/Delete Response etc. - Friend list and friend actions response packets
            0xC8, // Letter Delete Response - In-game letter delete response packet
            0xCA, // Chat Room Invite Response - Chat room invitation response packet
            0xCB, // Friend Invite Result - Friend invitation result packet
            0xD0, // Special NPC Action Results - Results from special NPC actions (e.g., crafting)
            0xD1, // Kanturu/Raklion Info/Enter - Kanturu and Raklion event information and entry packets
            0xD2, // Cash Shop Point/Open/Buy/Gift/List/Delete/Consume - Cash shop related packets
            0xE1, // Guild Role Assign Response - Guild role assignment response packet
            0xE2, // Guild Type Change Response - Guild type change response packet
            0xE5, // Guild Relationship Request Response - Guild relationship request response packet
            0xE6, // Guild Relationship Change Response - Guild relationship change response packet
            0xEB, // Alliance Kick Response - Guild alliance kick response packet
            0xF7, // Empire Guardian Enter Response - Empire Guardian event enter response
            0xF8, // Gens Join/Leave/Reward/Ranking Response - Gens system related responses
            0xBD, // Crywolf Info/Contract/Benefit - Crywolf Fortress event information and status packets
        };

        /// <summary>
        /// 检查指定 Game Server 数据包主操作码是否已知带有子操作码。
        /// </summary>
        /// <param name="code">要检查的数据包主操作码。</param>
        /// <returns>该操作码位于带子操作码列表中时返回 <c>true</c>，否则返回 <c>false</c>。</returns>
        public static bool ContainsSubCode(byte code) => CodesWithSubCode.Contains(code);
    }

    /// <summary>
    /// 保存已知使用子操作码的 Connect Server 数据包主操作码集合的静态类。
    /// 与 <see cref="SubCodeHolder"/> 类似，但专用于 Connect Server 数据包。
    /// </summary>
    public static class ConnectServerSubCodeHolder
    {
        /// <summary>
        /// 包含带子操作码的 Connect Server 数据包主操作码的 HashSet。
        /// 初始数据来自 MUnique.OpenMU.Network 的 ConnectServerPackets.cs。
        /// </summary>
        private static readonly HashSet<byte> CodesWithSubCode = new HashSet<byte>
        {
            Hello.Code, // 0x00 - Hello packet, initial handshake
            ConnectionInfoRequest.Code, // 0xF4 - Connection info request/response packet (Request uses 0x03, Response uses 0x03)
            ServerListRequest.Code, // 0xF4 - Server list request/response packet (Request uses 0x06, Response uses 0x06)
            ClientNeedsPatch.Code, // 0x05 - Client patch requirement notification packet
        };

        /// <summary>
        /// 检查指定 Connect Server 数据包主操作码是否已知带有子操作码。
        /// </summary>
        /// <param name="code">要检查的数据包主操作码。</param>
        /// <returns>该操作码位于 Connect Server 带子操作码列表中时返回 <c>true</c>，否则返回 <c>false</c>。</returns>
        public static bool ContainsSubCode(byte code) => CodesWithSubCode.Contains(code);
    }
}
