using System.Collections.Generic;
using MUnique.OpenMU.Network.Packets.ConnectServer;
using MUnique.OpenMU.Network.Packets.ServerToClient;

namespace MuGodotClient.Net
{
    /// <summary>
    /// 保存已知使用子操作码的游戏服务器数据包主操作码集合。
    /// 对于 PacketRouter 正确识别数据包处理器至关重要：带子操作码的数据包需要同时使用主操作码与子操作码进行路由。
    /// </summary>
    public static class SubCodeHolder
    {
        /// <summary>
        /// 包含带子操作码的游戏服务器数据包主操作码的哈希集合。
        /// 使用 MUnique.OpenMU.Network 中 ServerToClientPackets.cs 的操作码以及额外确认使用子操作码的操作码初始化。
        /// </summary>
        private static readonly HashSet<byte> CodesWithSubCode = new HashSet<byte>
        {
            LoginResponse.Code, // F1 - 登录响应数据包
            CharacterList.Code, // F3 - 角色列表数据包
            TradeMoneySetResponse.Code, // 3A - 交易金额设置响应数据包
            PlayerShopSetItemPriceResponse.Code, // 3F - 个人商店设置商品价格响应数据包
            CurrentHealthAndShield.Code, // 26 - 当前生命值与护盾状态数据包
            CurrentManaAndAbility.Code, // 27 - 当前魔法值与技能值状态数据包
            LegacyQuestMonsterKillInfo.Code, // A4 - 旧版任务怪物击杀信息数据包
            DuelStartResult.Code, // AA - 决斗开始结果数据包
            ChaosCastleEnterResult.Code, // AF - 混沌城堡入场结果数据包
            IllusionTempleEnterResult.Code, // BF - 幻影寺院入场结果数据包
            QuestEventResponse.Code, // F6 - 任务事件响应数据包
            OpenNpcDialog.Code, // F9 - 打开 NPC 对话框数据包
            CharacterClassCreationUnlock.Code, // DE - 角色职业创建解锁数据包
            MasterCharacterLevelUpdate.Code, // F3 - 大师角色等级更新数据包
            MasterSkillLevelUpdate.Code, // F3 - 大师技能等级更新数据包
            MasterSkillList.Code, // F3 - 大师技能列表数据包
            MapChanged.Code, // 1C - 地图切换数据包
                             // 来自 ServerToClientPackets.cs 的其他操作码及确认使用子操作码的数据包：
            0x22, // 处理道具拾取/金币更新的 FF/FE/01
            0xC1, // 好友添加/删除响应等——好友列表与好友操作响应数据包
            0xC8, // 信件删除响应——游戏内信件删除响应数据包
            0xCA, // 聊天室邀请响应——聊天室邀请响应数据包
            0xCB, // 好友邀请结果——好友邀请结果数据包
            0xD0, // 特殊 NPC 操作结果——特殊 NPC 操作（如合成）结果
            0xD1, // 坎特鲁/拉克兰信息与入场——坎特鲁与拉克兰活动信息和入场数据包
            0xD2, // 现金商店积分/打开/购买/赠送/列表/删除/消费——现金商店相关数据包
            0xE1, // 战盟职位分配响应——战盟职位分配响应数据包
            0xE2, // 战盟类型变更响应——战盟类型变更响应数据包
            0xE5, // 战盟关系请求响应——战盟关系请求响应数据包
            0xE6, // 战盟关系变更响应——战盟关系变更响应数据包
            0xEB, // 同盟踢出响应——战盟同盟踢出响应数据包
            0xF7, // 帝国守护者入场响应——帝国守护者活动入场响应
            0xF8, // 流派加入/离开/奖励/排名响应——流派系统相关响应
            0xBD, // 冰风谷信息/契约/增益——冰风谷要塞活动信息与状态数据包
        };

        /// <summary>检查指定的游戏服务器数据包主操作码是否已知带有子操作码。</summary>
        /// <param name="code">要检查的主操作码。</param>
        /// <returns>如果该操作码在带子操作码的列表中则为 <c>true</c>；否则为 <c>false</c>。</returns>
        public static bool ContainsSubCode(byte code) => CodesWithSubCode.Contains(code);
    }

    /// <summary>
    /// 保存已知使用子操作码的 ConnectServer 数据包主操作码集合。
    /// 与 <see cref="SubCodeHolder"/> 类似，但专用于 ConnectServer 数据包。
    /// </summary>
    public static class ConnectServerSubCodeHolder
    {
        /// <summary>
        /// 包含带子操作码的 ConnectServer 数据包主操作码的哈希集合。
        /// 使用 MUnique.OpenMU.Network 中 ConnectServerPackets.cs 的操作码初始化。
        /// </summary>
        private static readonly HashSet<byte> CodesWithSubCode = new HashSet<byte>
        {
            Hello.Code, // 0x00 - Hello 数据包，初始握手
            ConnectionInfoRequest.Code, // 0xF4 - 连接信息请求/响应数据包（请求使用 0x03，响应使用 0x03）
            ServerListRequest.Code, // 0xF4 - 服务器列表请求/响应数据包（请求使用 0x06，响应使用 0x06）
            ClientNeedsPatch.Code, // 0x05 - 客户端需要补丁的通知数据包
        };

        /// <summary>检查指定的 ConnectServer 数据包主操作码是否已知带有子操作码。</summary>
        /// <param name="code">要检查的主操作码。</param>
        /// <returns>如果该操作码在带子操作码的 ConnectServer 操作码列表中则为 <c>true</c>；否则为 <c>false</c>。</returns>
        public static bool ContainsSubCode(byte code) => CodesWithSubCode.Contains(code);
    }
}
