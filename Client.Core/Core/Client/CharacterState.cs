using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using Microsoft.Extensions.Logging;
using MUnique.OpenMU.Network.Packets;
using MUnique.OpenMU.Network.Packets.ServerToClient;
using Client.Main.Core.Utilities;

namespace Client.Main.Core.Client
{
    /// <summary>
    /// 表示已学习技能的状态，包括技能 ID、等级和显示数值。
    /// </summary>
    public class SkillEntryState
    {
        /// <summary>
        /// 获取或设置技能的唯一标识符。
        /// </summary>
        public ushort SkillId { get; set; }
        /// <summary>
        /// 获取或设置技能的当前等级。
        /// </summary>
        public byte SkillLevel { get; set; }
        /// <summary>
        /// 获取或设置技能当前的显示数值（如果适用）。
        /// 该值可以是展示给玩家的百分比或具体数值。
        /// </summary>
        public float? DisplayValue { get; set; }
        /// <summary>
        /// 获取或设置技能升级后的显示数值，通常用于提示框中展示升级后的效果。
        /// </summary>
        public float? NextDisplayValue { get; set; }
    }

    /// <summary>
    /// 表示角色当前生效的增益或状态效果。
    /// </summary>
    public class ActiveBuffState
    {
        /// <summary>
        /// 获取或设置效果 ID（来自 MagicEffectStatus 数据包）。
        /// </summary>
        public byte EffectId { get; set; }

        /// <summary>
        /// 获取或设置该效果作用的原始玩家 ID。
        /// </summary>
        public ushort PlayerIdRaw { get; set; }

        /// <summary>
        /// 获取或设置经过掩码处理的玩家 ID（ID &amp; 0x7FFF）。
        /// </summary>
        public ushort PlayerIdMasked { get; set; }

        /// <summary>
        /// 获取或设置该效果的生效时间。
        /// </summary>
        public DateTime ActivatedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// 保存当前登录角色的状态，包括基础信息、属性、背包和技能。
    /// 该类负责跟踪并更新从服务端接收的角色属性。
    /// </summary>
    public class CharacterState
    {
        private readonly ILogger<CharacterState> _logger;

        /// <summary>
        /// 初始化 <see cref="CharacterState"/> 类的新实例。
        /// </summary>
        /// <param name="loggerFactory">用于创建日志记录器的日志记录器工厂。</param>
        public CharacterState(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<CharacterState>();
        }

        // 角色基础信息。
        public string Name { get; set; } = "???";
        public ushort Id { get; set; } = 0xFFFF;
        public bool IsInGame { get; set; } = false;
        public CharacterClassNumber Class { get; set; } = CharacterClassNumber.DarkWizard;
        public CharacterStatus Status { get; set; } = CharacterStatus.Normal;
        public CharacterHeroState HeroState { get; set; } = CharacterHeroState.Normal;

        // 等级与经验值信息。
        public ushort Level { get; set; } = 1;
        public ulong Experience { get; set; } = 0;
        public ulong ExperienceForNextLevel { get; set; } = 1;
        public ushort LevelUpPoints { get; set; } = 0;
        public ushort MasterLevel { get; set; } = 0;
        public ulong MasterExperience { get; set; } = 0;
        public ulong MasterExperienceForNextLevel { get; set; } = 1;
        public ushort MasterLevelUpPoints { get; set; } = 0;

        // 位置与地图信息。
        public byte PositionX { get; set; } = 0;
        public byte PositionY { get; set; } = 0;
        public ushort MapId { get; set; } = 0;
        public byte Direction { get; set; } = 0; // Default direction, e.g., West

        /// <summary>
        /// 瞬间移动技能执行期间为 <see langword="true"/>；此时主角隐藏并禁止移动，直到服务端响应。
        /// </summary>
        public bool IsTeleporting { get; private set; } = false;

        public void BeginTeleport()
        {
            IsTeleporting = true;
        }

        public void EndTeleport()
        {
            IsTeleporting = false;
        }

        /// <summary>
        /// 最近一次范围技能的客户端施放坐标，用于在服务端动画数据包缺少坐标时
        /// 作为特效定位的兜底依据。
        /// </summary>
        public ushort LastAreaSkillId { get; set; } = 0;
        public byte LastAreaSkillTargetX { get; set; } = 0;
        public byte LastAreaSkillTargetY { get; set; } = 0;
        public byte LastAreaSkillAnimationCounter { get; set; } = 0;
        public double LastAreaSkillSentAtMs { get; set; } = 0;

        // 核心属性（生命值、魔法值、护盾值 SD、技能值 AG）。
        public uint CurrentHealth { get; set; } = 0;
        public uint MaximumHealth { get; set; } = 1;
        public uint CurrentShield { get; set; } = 0;
        public uint MaximumShield { get; set; } = 0;
        public uint CurrentMana { get; set; } = 0;
        public uint MaximumMana { get; set; } = 1;
        public uint CurrentAbility { get; set; } = 0;
        public uint MaximumAbility { get; set; } = 0;

        // 基础属性（力量、敏捷、体力、智力、统率）。
        public ushort Strength { get; set; } = 0;
        public ushort Agility { get; set; } = 0;
        public ushort Vitality { get; set; } = 0;
        public ushort Energy { get; set; } = 0;
        public ushort Leadership { get; set; } = 0;

        // 战斗速度（由 Season 6 服务端提供）。
        public ushort AttackSpeed { get; private set; } = 0;
        public ushort MagicSpeed { get; private set; } = 0;
        public ushort MaximumAttackSpeed { get; private set; } = 0;

        // 背包与金币。
        private readonly ConcurrentDictionary<byte, byte[]> _inventoryItems = new();
        public byte InventoryExpansionState { get; set; } = 0;
        public uint InventoryZen { get; set; } = 0;
        public event Action MoneyChanged;
        private byte? _pendingSellSlot;
        private byte? _pendingVaultMoveFrom;
        private byte? _pendingVaultMoveTo;
        private byte? _pendingChaosMachineMoveFrom;
        private byte? _pendingChaosMachineMoveTo;

        // NPC 商店商品。
        private readonly ConcurrentDictionary<byte, byte[]> _shopItems = new();
        public event Action ShopItemsChanged;
        private readonly ConcurrentDictionary<byte, byte[]> _vaultItems = new();
        private readonly ConcurrentDictionary<byte, byte[]> _chaosMachineItems = new();

        // 最近交互的 NPC，用于判断是否处于修理模式。
        public ushort LastNpcNetworkId { get; set; } = 0;
        public ushort LastNpcTypeNumber { get; set; } = 0;
        public event Action VaultItemsChanged;
        public event Action ChaosMachineItemsChanged;

        // 旧版任务状态（A0/A1/A2/A3/A4），用于职业转职任务（Sebina、Marlon、Devin）。
        private readonly object _legacyQuestStateLock = new();
        private readonly byte[] _legacyQuestStateBytes = new byte[2];
        public bool HasLegacyQuestStateList { get; private set; }
        public event Action LegacyQuestStateChanged;

        public LegacyQuestState GetLegacyQuestState(byte questIndex)
        {
            lock (_legacyQuestStateLock)
            {
                int group = questIndex / 4;
                int offset = (questIndex % 4) * 2;
                if (group < 0 || group >= _legacyQuestStateBytes.Length)
                {
                    return LegacyQuestState.Undefined;
                }

                return (LegacyQuestState)((_legacyQuestStateBytes[group] >> offset) & 0x03);
            }
        }

        public void SetLegacyQuestStates(LegacyQuestStateList list)
        {
            if (list.Equals(default(LegacyQuestStateList)))
            {
                return;
            }

            lock (_legacyQuestStateLock)
            {
                _legacyQuestStateBytes[0] = PackLegacyQuestGroup(
                    list.ScrollOfEmperorState,
                    list.ThreeTreasuresOfMuState,
                    list.GainHeroStatusState,
                    list.SecretOfDarkStoneState);

                _legacyQuestStateBytes[1] = PackLegacyQuestGroup(
                    list.CertificateOfStrengthState,
                    list.InfiltrationOfBarrackState,
                    list.InfiltrationOfRefugeState,
                    list.UnusedQuestState);

                HasLegacyQuestStateList = true;
            }

            LegacyQuestStateChanged?.Invoke();
        }

        public void UpdateLegacyQuestStateGroup(byte questIndex, byte packedStates)
        {
            lock (_legacyQuestStateLock)
            {
                int group = questIndex / 4;
                if (group < 0 || group >= _legacyQuestStateBytes.Length)
                {
                    return;
                }

                _legacyQuestStateBytes[group] = packedStates;
                HasLegacyQuestStateList = true;
            }

            LegacyQuestStateChanged?.Invoke();
        }

        private static byte PackLegacyQuestGroup(LegacyQuestState q0, LegacyQuestState q1, LegacyQuestState q2, LegacyQuestState q3)
        {
            return (byte)(
                ((byte)q0 & 0x03) |
                (((byte)q1 & 0x03) << 2) |
                (((byte)q2 & 0x03) << 4) |
                (((byte)q3 & 0x03) << 6));
        }

        // 交易状态。
        private bool _isTradeActive;
        private ushort _tradePartnerId;
        private string _tradePartnerName = string.Empty;
        private ushort _tradePartnerLevel;
        private string _tradePartnerGuild = string.Empty;
        private readonly ConcurrentDictionary<byte, byte[]> _tradePartnerItems = new();
        private uint _tradePartnerMoney;
        private readonly ConcurrentDictionary<byte, byte[]> _myTradeItems = new();
        private uint _myTradeMoney;
        private MUnique.OpenMU.Network.Packets.ServerToClient.TradeButtonStateChanged.TradeButtonState _myButtonState;
        private MUnique.OpenMU.Network.Packets.ServerToClient.TradeButtonStateChanged.TradeButtonState _partnerButtonState;

        public event Action TradeWindowOpened;
        public event Action<TradeFinished.TradeResult> TradeFinished;
        public event Action TradeItemsChanged;
        public event Action TradeMoneyChanged;
        public event Action TradeButtonStateChanged;

        // 决斗状态。
        public enum DuelPlayerType
        {
            Hero = 0,
            Enemy = 1,
        }

        private sealed class DuelPlayerInfo
        {
            public ushort Id;
            public string Name = string.Empty;
            public int Score;
            public float HpRate;
            public float SdRate;
        }

        private sealed class DuelChannelInfo
        {
            public bool Enabled;
            public bool Joinable;
            public string Player1Name = string.Empty;
            public string Player2Name = string.Empty;
        }

        private readonly object _duelLock = new();
        private bool _isDuelActive;
        private bool _isPetDuelActive;
        private readonly DuelPlayerInfo[] _duelPlayers = new DuelPlayerInfo[] { new DuelPlayerInfo(), new DuelPlayerInfo() };
        private readonly DuelChannelInfo[] _duelChannels = new DuelChannelInfo[] { new DuelChannelInfo(), new DuelChannelInfo(), new DuelChannelInfo(), new DuelChannelInfo() };
        private int _currentDuelChannel = -1;
        private bool _duelFightersRegenerated;
        private readonly List<string> _duelWatchUserList = new();

        public event Action DuelStateChanged;
        public event Action DuelChannelsChanged;
        public event Action DuelWatchUsersChanged;

        // 道具数据解析常量（基于 ItemSerializer.cs，按 Season 6 结构处理）。
        private const byte LuckFlagBit = 4;
        private const byte SkillFlagBit = 128;
        private const byte LevelMask = 0x78;
        private const byte LevelShift = 3;
        private const byte OptionLevelMask = 0x03;
        private const byte Option3rdBitShift = 4; // For the 3rd option level bit in ExcByte
        private const byte Option3rdBitMask = 0x40; // The 3rd option level bit in ExcByte
        private const byte GuardianOptionFlag = 0x08; // In Item Group Byte
        private const byte AncientBonusLevelMask = 0b1100;
        private const byte AncientBonusLevelShift = 2;
        private const byte AncientDiscriminatorMask = 0b0011;

        // 卓越属性位（位于 ExcByte 中）。
        private const byte ExcManaInc = 0b0000_0001;
        private const byte ExcLifeInc = 0b0000_0010;
        private const byte ExcDmgInc = 0b0000_0100;
        private const byte ExcSpeedInc = 0b0000_1000;
        private const byte ExcRateInc = 0b0001_0000;
        private const byte ExcZenInc = 0b0010_0000;

        // 技能。
        private readonly ConcurrentDictionary<ushort, SkillEntryState> _skillList = new();

        // 生效中的增益与状态效果。
        private readonly ConcurrentDictionary<(byte EffectId, ushort PlayerIdMasked), ActiveBuffState> _activeBuffs = new();
        public event Action ActiveBuffsChanged;

        // --- 更新方法 ---

        public uint CurrentHp => CurrentHealth;
        public uint MaxHp => MaximumHealth;
        public uint CurrentMp => CurrentMana;
        public uint MaxMp => MaximumMana;

        public event Action<uint, uint> HealthChanged; // (current, max)
        public event Action<uint, uint> ManaChanged;
        public event Action AttackSpeedsChanged;

        public ushort AddedStrength { get; set; } = 0;
        public ushort AddedAgility { get; set; } = 0;
        public ushort AddedVitality { get; set; } = 0;
        public ushort AddedEnergy { get; set; } = 0;
        public ushort AddedLeadership { get; set; } = 0;

        public ushort TotalStrength => (ushort)(Strength + AddedStrength);
        public ushort TotalAgility => (ushort)(Agility + AddedAgility);
        public ushort TotalVitality => (ushort)(Vitality + AddedVitality);
        public ushort TotalEnergy => (ushort)(Energy + AddedEnergy);
        public ushort TotalLeadership => (ushort)(Leadership + AddedLeadership);

        public event Action InventoryChanged;
        public event Action EquipmentChanged; // Raised only when slots 0-11 change

        private byte[] _pendingPickedItem;
        private byte? _pendingMoveFromSlot;
        private byte? _pendingMoveToSlot;

        /// <summary>
        /// 获取当前正在拾取的道具原始 ID；没有拾取操作时返回空值。
        /// </summary>
        public ushort? PendingPickupRawId { get; private set; }

        /// <summary>
        /// 获取存在待处理移动的背包槽位，即正在被转移的道具所在槽位。
        /// 用于隐藏正在移入仓库或交易窗口的道具。
        /// </summary>
        public byte? PendingMoveFromSlot => _pendingMoveFromSlot;

        /// <summary>
        /// 设置当前正在拾取的道具原始 ID。
        /// </summary>
        public void SetPendingPickupRawId(ushort rawId) => PendingPickupRawId = rawId;

        /// <summary>
        /// 清除已保存的道具拾取尝试原始 ID。
        /// </summary>
        public void ClearPendingPickupRawId() => PendingPickupRawId = null;

        /// <summary>
        /// 在发起拾取尝试前临时保存道具数据。
        /// </summary>
        public void StashPickedItem(byte[] rawItemData)
        {
            _pendingPickedItem = rawItemData;
            _logger.LogTrace("Stashed item data for pending pickup: {ItemDataHex}", BitConverter.ToString(rawItemData ?? Array.Empty<byte>()).Replace("-", ""));
        }

        /// <summary>
        /// 将暂存的道具提交到指定背包槽位。
        /// 成功后清除暂存数据。
        /// </summary>
        public bool CommitStashedItem(byte slot)
        {
            if (_pendingPickedItem == null)
            {
                _logger.LogWarning("CommitStashedItem called for slot {Slot}, but no item was stashed.", slot);
                return false;
            }

            AddOrUpdateInventoryItem(slot, _pendingPickedItem);
            string itemName = ItemDatabase.GetItemName(_pendingPickedItem) ?? "Unknown Item";
            _logger.LogDebug("Committed stashed item '{ItemName}' to slot {Slot}.", itemName, slot);
            _pendingPickedItem = null; // Clear after successful commit
            return true;
        }

        /// <summary>
        /// 清除所有暂存的道具数据。拾取尝试确定失败时调用此方法。
        /// </summary>
        public void ClearPendingPickedItem()
        {
            if (_pendingPickedItem != null)
            {
                _logger.LogTrace("Cleared stashed pending picked item.");
                _pendingPickedItem = null;
            }
        }

        /// <summary>
        /// 暂存最近一次请求的背包移动（fromSlot -> toSlot），直到服务端确认或拒绝。
        /// </summary>
        public void StashPendingInventoryMove(byte fromSlot, byte toSlot)
        {
            _pendingMoveFromSlot = fromSlot;
            _pendingMoveToSlot = toSlot;
            _logger.LogTrace("Stashed pending inventory move: {From} -> {To}", fromSlot, toSlot);
        }

        /// <summary>
        /// 尝试消费暂存的背包移动记录。存在待处理记录时返回 <see langword="true"/>。
        /// </summary>
        public bool TryConsumePendingInventoryMove(out byte fromSlot, out byte toSlot)
        {
            if (_pendingMoveFromSlot.HasValue && _pendingMoveToSlot.HasValue)
            {
                fromSlot = _pendingMoveFromSlot.Value;
                toSlot = _pendingMoveToSlot.Value;
                _pendingMoveFromSlot = null;
                _pendingMoveToSlot = null;
                _logger.LogTrace("Consumed pending inventory move: {From} -> {To}", fromSlot, toSlot);
                return true;
            }

            fromSlot = 0;
            toSlot = 0;
            return false;
        }

        /// <summary>
        /// 待处理的背包移动与给定槽位匹配时返回 <see langword="true"/>。
        /// </summary>
        public bool IsInventoryMovePending(byte fromSlot, byte toSlot)
            => _pendingMoveFromSlot.HasValue && _pendingMoveToSlot.HasValue &&
               _pendingMoveFromSlot.Value == fromSlot && _pendingMoveToSlot.Value == toSlot;

        /// <summary>
        /// 清除所有待处理的背包移动状态。重新打开界面时可用于移除过期的隐藏状态。
        /// </summary>
        public void ClearPendingInventoryMove()
        {
            if (_pendingMoveFromSlot.HasValue || _pendingMoveToSlot.HasValue)
            {
                _pendingMoveFromSlot = null;
                _pendingMoveToSlot = null;
                _logger.LogTrace("Cleared pending inventory move state.");
            }
        }

        /// <summary>
        /// 在不修改道具的情况下触发 <see cref="InventoryChanged"/> 事件。
        /// 适用于客户端采用乐观界面回退方案时强制刷新界面。
        /// </summary>
        public void RaiseInventoryChanged()
        {
            InventoryChanged?.Invoke();
            _logger.LogTrace("InventoryChanged event raised explicitly.");
        }

        /// <summary>
        /// 触发 <see cref="EquipmentChanged"/> 事件。
        /// </summary>
        public void RaiseEquipmentChanged()
        {
            EquipmentChanged?.Invoke();
            _logger.LogTrace("EquipmentChanged event raised.");
        }

        /// <summary>
        /// 暂存已发送出售请求的道具背包槽位，直到服务端响应。
        /// </summary>
        public void StashPendingSellSlot(byte slot)
        {
            _pendingSellSlot = slot;
            _logger.LogTrace("Stashed pending sell for slot {Slot}", slot);
        }

        /// <summary>
        /// 尝试消费暂存的出售槽位；存在可用记录时返回 <see langword="true"/>。
        /// </summary>
        public bool TryConsumePendingSellSlot(out byte slot)
        {
            if (_pendingSellSlot.HasValue)
            {
                slot = _pendingSellSlot.Value;
                _pendingSellSlot = null;
                _logger.LogTrace("Consumed pending sell for slot {Slot}", slot);
                return true;
            }
            slot = 0;
            return false;
        }

        /// <summary>
        /// 暂存待处理的仓库移动（from->to）。移回背包时，to 可以为 0xFF。
        /// </summary>
        public void StashPendingVaultMove(byte fromSlot, byte toSlot)
        {
            _pendingVaultMoveFrom = fromSlot;
            _pendingVaultMoveTo = toSlot;
            _logger.LogTrace("Stashed pending vault move: {From} -> {To}", fromSlot, toSlot);
        }

        public bool TryConsumePendingVaultMove(out byte fromSlot, out byte toSlot)
        {
            if (_pendingVaultMoveFrom.HasValue)
            {
                fromSlot = _pendingVaultMoveFrom.Value;
                toSlot = _pendingVaultMoveTo ?? (byte)0xFF;
                _pendingVaultMoveFrom = null;
                _pendingVaultMoveTo = null;
                _logger.LogTrace("Consumed pending vault move: {From} -> {To}", fromSlot, toSlot);
                return true;
            }
            fromSlot = 0; toSlot = 0xFF;
            return false;
        }

        /// <summary>
        /// 待处理的仓库移动与给定槽位匹配时返回 <see langword="true"/>。
        /// </summary>
        public bool IsVaultMovePending(byte fromSlot, byte toSlot)
            => _pendingVaultMoveFrom.HasValue &&
               _pendingVaultMoveFrom.Value == fromSlot &&
               ((_pendingVaultMoveTo.HasValue ? _pendingVaultMoveTo.Value : (byte)0xFF) == toSlot);

        /// <summary>
        /// 暂存待处理的混沌机器移动（from-&gt;to）。移回背包时，to 可以为 0xFF。
        /// </summary>
        public void StashPendingChaosMachineMove(byte fromSlot, byte toSlot)
        {
            _pendingChaosMachineMoveFrom = fromSlot;
            _pendingChaosMachineMoveTo = toSlot;
            _logger.LogTrace("Stashed pending chaos machine move: {From} -> {To}", fromSlot, toSlot);
        }

        public bool TryConsumePendingChaosMachineMove(out byte fromSlot, out byte toSlot)
        {
            if (_pendingChaosMachineMoveFrom.HasValue)
            {
                fromSlot = _pendingChaosMachineMoveFrom.Value;
                toSlot = _pendingChaosMachineMoveTo ?? (byte)0xFF;
                _pendingChaosMachineMoveFrom = null;
                _pendingChaosMachineMoveTo = null;
                _logger.LogTrace("Consumed pending chaos machine move: {From} -> {To}", fromSlot, toSlot);
                return true;
            }

            fromSlot = 0;
            toSlot = 0xFF;
            return false;
        }

        public bool IsChaosMachineMovePending(byte fromSlot, byte toSlot)
            => _pendingChaosMachineMoveFrom.HasValue &&
               _pendingChaosMachineMoveFrom.Value == fromSlot &&
               ((_pendingChaosMachineMoveTo.HasValue ? _pendingChaosMachineMoveTo.Value : (byte)0xFF) == toSlot);

        /// <summary>
        /// 清空当前 NPC 商店商品并通知监听器。
        /// </summary>
        public void ClearShopItems()
        {
            _shopItems.Clear();
            ShopItemsChanged?.Invoke();
            _logger.LogTrace("ShopItemsChanged raised after ClearShopItems.");
        }

        /// <summary>
        /// 按商店本地槽位在 NPC 商店列表中添加或更新商品。
        /// </summary>
        public void AddOrUpdateShopItem(byte slot, byte[] itemData)
        {
            _shopItems[slot] = itemData;
        }

        /// <summary>
        /// 通知商店商品已更新。批量更新完成后调用。
        /// </summary>
        public void RaiseShopItemsChanged()
        {
            ShopItemsChanged?.Invoke();
            _logger.LogTrace("ShopItemsChanged event raised.");
        }

        /// <summary>
        /// 当前 NPC 商店商品的快照。
        /// </summary>
        public IReadOnlyDictionary<byte, byte[]> GetShopItems()
        {
            return new ReadOnlyDictionary<byte, byte[]>(_shopItems.ToDictionary(k => k.Key, v => v.Value));
        }

        /// <summary>
        /// 仓库道具 API。
        /// </summary>
        public void ClearVaultItems()
        {
            _vaultItems.Clear();
            VaultItemsChanged?.Invoke();
            _logger.LogTrace("VaultItemsChanged raised after ClearVaultItems.");
        }

        public void AddOrUpdateVaultItem(byte slot, byte[] itemData)
        {
            _vaultItems[slot] = itemData;
        }

        public void RemoveVaultItem(byte slot)
        {
            _vaultItems.TryRemove(slot, out _);
        }

        public void RaiseVaultItemsChanged()
        {
            VaultItemsChanged?.Invoke();
            _logger.LogTrace("VaultItemsChanged event raised.");
        }

        public IReadOnlyDictionary<byte, byte[]> GetVaultItems()
        {
            return new ReadOnlyDictionary<byte, byte[]>(_vaultItems.ToDictionary(k => k.Key, v => v.Value));
        }

        /// <summary>
        /// 混沌机器道具 API。
        /// </summary>
        public void ClearChaosMachineItems()
        {
            _chaosMachineItems.Clear();
            ChaosMachineItemsChanged?.Invoke();
            _logger.LogTrace("ChaosMachineItemsChanged raised after ClearChaosMachineItems.");
        }

        public void AddOrUpdateChaosMachineItem(byte slot, byte[] itemData)
        {
            _chaosMachineItems[slot] = itemData;
        }

        public void RemoveChaosMachineItem(byte slot)
        {
            _chaosMachineItems.TryRemove(slot, out _);
        }

        public void RaiseChaosMachineItemsChanged()
        {
            ChaosMachineItemsChanged?.Invoke();
            _logger.LogTrace("ChaosMachineItemsChanged event raised.");
        }

        public IReadOnlyDictionary<byte, byte[]> GetChaosMachineItems()
        {
            return new ReadOnlyDictionary<byte, byte[]>(_chaosMachineItems.ToDictionary(k => k.Key, v => v.Value));
        }

        /// <summary>
        /// 交易状态 API。
        /// </summary>
        public bool IsTradeActive => _isTradeActive;
        public ushort TradePartnerId => _tradePartnerId;
        public string TradePartnerName => _tradePartnerName;
        public ushort TradePartnerLevel => _tradePartnerLevel;
        public string TradePartnerGuild => _tradePartnerGuild;
        public uint TradePartnerMoney => _tradePartnerMoney;
        public uint MyTradeMoney => _myTradeMoney;
        public MUnique.OpenMU.Network.Packets.ServerToClient.TradeButtonStateChanged.TradeButtonState MyTradeButtonState => _myButtonState;
        public MUnique.OpenMU.Network.Packets.ServerToClient.TradeButtonStateChanged.TradeButtonState PartnerTradeButtonState => _partnerButtonState;

        public void StartTrade(ushort partnerId, string partnerName, ushort partnerLevel, string partnerGuild = "")
        {
            _isTradeActive = true;
            _tradePartnerId = partnerId;
            _tradePartnerName = partnerName ?? string.Empty;
            _tradePartnerLevel = partnerLevel;
            _tradePartnerGuild = partnerGuild ?? string.Empty;
            _tradePartnerItems.Clear();
            _myTradeItems.Clear();
            _tradePartnerMoney = 0;
            _myTradeMoney = 0;
            _myButtonState = MUnique.OpenMU.Network.Packets.ServerToClient.TradeButtonStateChanged.TradeButtonState.Unchecked;
            _partnerButtonState = MUnique.OpenMU.Network.Packets.ServerToClient.TradeButtonStateChanged.TradeButtonState.Unchecked;
            _logger.LogInformation("Trade started with {Partner} (Level {Level})", partnerName, partnerLevel);
            TradeWindowOpened?.Invoke();
        }

        public void EndTrade(TradeFinished.TradeResult result)
        {
            _isTradeActive = false;
            _tradePartnerId = 0;
            _tradePartnerName = string.Empty;
            _tradePartnerLevel = 0;
            _tradePartnerGuild = string.Empty;
            _tradePartnerItems.Clear();
            _myTradeItems.Clear();
            _tradePartnerMoney = 0;
            _myTradeMoney = 0;
            _myButtonState = MUnique.OpenMU.Network.Packets.ServerToClient.TradeButtonStateChanged.TradeButtonState.Unchecked;
            _partnerButtonState = MUnique.OpenMU.Network.Packets.ServerToClient.TradeButtonStateChanged.TradeButtonState.Unchecked;
            _logger.LogInformation("Trade ended with result: {Result}", result);
            TradeFinished?.Invoke(result);
        }

        public void AddOrUpdatePartnerTradeItem(byte slot, byte[] itemData)
        {
            _tradePartnerItems[slot] = itemData;
            TradeItemsChanged?.Invoke();
        }

        public void RemovePartnerTradeItem(byte slot)
        {
            _tradePartnerItems.TryRemove(slot, out _);
            TradeItemsChanged?.Invoke();
        }

        public void AddOrUpdateMyTradeItem(byte slot, byte[] itemData)
        {
            _myTradeItems[slot] = itemData;
            TradeItemsChanged?.Invoke();
        }

        public void RemoveMyTradeItem(byte slot)
        {
            _myTradeItems.TryRemove(slot, out _);
            TradeItemsChanged?.Invoke();
        }

        public void SetPartnerTradeMoney(uint amount)
        {
            _tradePartnerMoney = amount;
            TradeMoneyChanged?.Invoke();
        }

        public void SetMyTradeMoney(uint amount)
        {
            _myTradeMoney = amount;
            TradeMoneyChanged?.Invoke();
        }

        public void SetMyTradeButtonState(MUnique.OpenMU.Network.Packets.ServerToClient.TradeButtonStateChanged.TradeButtonState state)
        {
            _myButtonState = state;
            TradeButtonStateChanged?.Invoke();
        }

        public void SetPartnerTradeButtonState(MUnique.OpenMU.Network.Packets.ServerToClient.TradeButtonStateChanged.TradeButtonState state)
        {
            _partnerButtonState = state;
            TradeButtonStateChanged?.Invoke();
        }

        public IReadOnlyDictionary<byte, byte[]> GetPartnerTradeItems()
        {
            return new ReadOnlyDictionary<byte, byte[]>(_tradePartnerItems.ToDictionary(k => k.Key, v => v.Value));
        }

        public IReadOnlyDictionary<byte, byte[]> GetMyTradeItems()
        {
            return new ReadOnlyDictionary<byte, byte[]>(_myTradeItems.ToDictionary(k => k.Key, v => v.Value));
        }

        /// <summary>
        /// 决斗状态 API（对应 SourceMain5.2 的 DuelMgr）。
        /// </summary>
        public bool IsDuelActive
        {
            get
            {
                lock (_duelLock)
                {
                    return _isDuelActive;
                }
            }
        }

        public bool IsPetDuelActive
        {
            get
            {
                lock (_duelLock)
                {
                    return _isPetDuelActive;
                }
            }
        }

        public int CurrentDuelChannel
        {
            get
            {
                lock (_duelLock)
                {
                    return _currentDuelChannel;
                }
            }
        }

        public void EnableDuel(bool enabled)
        {
            bool changed;
            lock (_duelLock)
            {
                changed = _isDuelActive != enabled;
                _isDuelActive = enabled;
                if (!enabled)
                {
                    ResetDuel_NoEvent();
                }
                else
                {
                    // 在服务端发送首次更新前，先以满值显示状态条。
                    _duelPlayers[(int)DuelPlayerType.Hero].HpRate = 1f;
                    _duelPlayers[(int)DuelPlayerType.Hero].SdRate = 1f;
                    _duelPlayers[(int)DuelPlayerType.Enemy].HpRate = 1f;
                    _duelPlayers[(int)DuelPlayerType.Enemy].SdRate = 1f;
                }
            }

            if (changed || !enabled)
            {
                DuelStateChanged?.Invoke();
                DuelChannelsChanged?.Invoke();
                DuelWatchUsersChanged?.Invoke();
            }
        }

        public void EnablePetDuel(bool enabled)
        {
            bool changed;
            lock (_duelLock)
            {
                changed = _isPetDuelActive != enabled;
                _isPetDuelActive = enabled;
            }

            if (changed)
            {
                DuelStateChanged?.Invoke();
            }
        }

        public void SetHeroAsDuelPlayer(DuelPlayerType playerType)
        {
            SetDuelPlayer(playerType, Id, Name);
        }

        public void SetDuelPlayer(DuelPlayerType playerType, ushort id, string name)
        {
            lock (_duelLock)
            {
                var info = _duelPlayers[(int)playerType];
                info.Id = NormalizeDuelObjectId(id);
                info.Name = name ?? string.Empty;
            }
            DuelStateChanged?.Invoke();
        }

        public void SetDuelScore(DuelPlayerType playerType, int score)
        {
            lock (_duelLock)
            {
                _duelPlayers[(int)playerType].Score = score;
            }
            DuelStateChanged?.Invoke();
        }

        public void SetDuelHp(DuelPlayerType playerType, int percentage)
        {
            lock (_duelLock)
            {
                _duelPlayers[(int)playerType].HpRate = percentage * 0.01f;
            }
            DuelStateChanged?.Invoke();
        }

        public void SetDuelSd(DuelPlayerType playerType, int percentage)
        {
            lock (_duelLock)
            {
                _duelPlayers[(int)playerType].SdRate = percentage * 0.01f;
            }
            DuelStateChanged?.Invoke();
        }

        public ushort GetDuelPlayerId(DuelPlayerType playerType)
        {
            lock (_duelLock)
            {
                return _duelPlayers[(int)playerType].Id;
            }
        }

        public string GetDuelPlayerName(DuelPlayerType playerType)
        {
            lock (_duelLock)
            {
                return _duelPlayers[(int)playerType].Name;
            }
        }

        public int GetDuelScore(DuelPlayerType playerType)
        {
            lock (_duelLock)
            {
                return _duelPlayers[(int)playerType].Score;
            }
        }

        public float GetDuelHpRate(DuelPlayerType playerType)
        {
            lock (_duelLock)
            {
                return _duelPlayers[(int)playerType].HpRate;
            }
        }

        public float GetDuelSdRate(DuelPlayerType playerType)
        {
            lock (_duelLock)
            {
                return _duelPlayers[(int)playerType].SdRate;
            }
        }

        public bool IsDuelPlayer(ushort id, DuelPlayerType playerType)
        {
            lock (_duelLock)
            {
                return _duelPlayers[(int)playerType].Id == NormalizeDuelObjectId(id);
            }
        }

        public void SetDuelChannel(int channelIndex, bool enabled, bool joinable, string player1Name, string player2Name)
        {
            if (channelIndex < 0 || channelIndex >= _duelChannels.Length)
            {
                return;
            }

            lock (_duelLock)
            {
                var channel = _duelChannels[channelIndex];
                channel.Enabled = enabled;
                channel.Joinable = joinable;
                channel.Player1Name = player1Name ?? string.Empty;
                channel.Player2Name = player2Name ?? string.Empty;
            }

            DuelChannelsChanged?.Invoke();
        }

        public void SetCurrentDuelChannel(int channelIndex)
        {
            lock (_duelLock)
            {
                _currentDuelChannel = channelIndex;
            }
            DuelChannelsChanged?.Invoke();
        }

        public void RemoveAllDuelWatchUsers()
        {
            lock (_duelLock)
            {
                _duelWatchUserList.Clear();
            }
            DuelWatchUsersChanged?.Invoke();
        }

        public void AddDuelWatchUser(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            lock (_duelLock)
            {
                if (!_duelWatchUserList.Contains(name))
                {
                    _duelWatchUserList.Add(name);
                }
            }
            DuelWatchUsersChanged?.Invoke();
        }

        public void RemoveDuelWatchUser(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            lock (_duelLock)
            {
                _duelWatchUserList.Remove(name);
            }
            DuelWatchUsersChanged?.Invoke();
        }

        public IReadOnlyList<string> GetDuelWatchUsers()
        {
            lock (_duelLock)
            {
                return _duelWatchUserList.ToArray();
            }
        }

        public void SetDuelFightersRegenerated(bool regenerated)
        {
            lock (_duelLock)
            {
                _duelFightersRegenerated = regenerated;
            }
            DuelStateChanged?.Invoke();
        }

        private void ResetDuel_NoEvent()
        {
            _isDuelActive = false;
            _isPetDuelActive = false;
            _currentDuelChannel = -1;
            _duelFightersRegenerated = false;

            for (int i = 0; i < _duelPlayers.Length; i++)
            {
                _duelPlayers[i].Id = 0;
                _duelPlayers[i].Name = string.Empty;
                _duelPlayers[i].Score = 0;
                _duelPlayers[i].HpRate = 0;
                _duelPlayers[i].SdRate = 0;
            }

            for (int i = 0; i < _duelChannels.Length; i++)
            {
                _duelChannels[i].Enabled = false;
                _duelChannels[i].Joinable = false;
                _duelChannels[i].Player1Name = string.Empty;
                _duelChannels[i].Player2Name = string.Empty;
            }

            _duelWatchUserList.Clear();
        }

        private static ushort NormalizeDuelObjectId(ushort id) => (ushort)(id & 0x7FFF);

        /// <summary>
        /// 检查当前状态中的指定槽位是否存在道具。
        /// </summary>
        public bool HasInventoryItem(byte slot) => _inventoryItems.ContainsKey(slot);

        private void RaiseHealth() => HealthChanged?.Invoke(CurrentHealth, MaximumHealth);
        private void RaiseMana() => ManaChanged?.Invoke(CurrentMana, MaximumMana);

        /// <summary>
        /// 更新角色核心标识数据。更详细的属性（生命值、魔法值、基础属性等）
        /// 由 CharacterInformation 或单项属性更新等服务端数据包负责更新。
        /// </summary>
        public void UpdateCoreCharacterInfo(
            ushort id,
            string name,
            CharacterClassNumber characterClass,
            ushort level,
            byte posX, byte posY, ushort mapId)
        {
            _logger.LogInformation("Updating CORE CharacterState for: {Name}, Level: {Level}, Class: {Class}", name, level, characterClass);

            if (id != 0 && id != 0xFFFF) this.Id = id;
            this.Name = name;
            this.Class = characterClass;
            this.Level = level;
            this.PositionX = posX;
            this.PositionY = posY;
            this.MapId = mapId;
            this.IsInGame = true;

            _logger.LogInformation("CORE CharacterState updated for {Name}. HP/MP/Stats/Zen will be updated by subsequent packets.", name);
        }

        public void UpdateCurrentHealthShield(uint currentHealth, uint currentShield)
        {
            CurrentHealth = currentHealth;
            CurrentShield = currentShield;
            RaiseHealth();
            _logger.LogInformation("❤️ HP: {Current}/{Max} | 🛡️ SD: {Shield}/{MaxShield}",
                                   CurrentHealth, MaximumHealth, CurrentShield, MaximumShield);
        }

        public void UpdateMaximumHealthShield(uint maximumHealth, uint maximumShield)
        {
            MaximumHealth = Math.Max(1, maximumHealth);
            MaximumShield = maximumShield;
            RaiseHealth();
            _logger.LogInformation("❤️ Max HP: {Max} | 🛡️ Max SD: {MaxShield}",
                                   MaximumHealth, MaximumShield);
        }

        public void UpdateCurrentManaAbility(uint currentMana, uint currentAbility)
        {
            CurrentMana = currentMana;
            CurrentAbility = currentAbility;
            RaiseMana();
            _logger.LogInformation("💧 Mana: {Current}/{Max} | ✨ AG: {Ability}/{MaxAbility}",
                                   CurrentMana, MaximumMana, CurrentAbility, MaximumAbility);
        }

        public void UpdateMaximumManaAbility(uint maximumMana, uint maximumAbility)
        {
            MaximumMana = Math.Max(1, maximumMana);
            MaximumAbility = maximumAbility;
            RaiseMana();
            _logger.LogInformation("💧 Max Mana: {Max} | ✨ Max AG: {MaxAbility}",
                                   MaximumMana, MaximumAbility);
        }

        /// <summary>
        /// 更新角色的位置坐标。
        /// </summary>
        public void UpdatePosition(byte x, byte y)
        {
            PositionX = x;
            PositionY = y;
            _logger.LogDebug("Character position updated to X: {X}, Y: {Y}", x, y);
        }

        /// <summary>
        /// 更新角色的朝向。
        /// </summary>
        public void UpdateDirection(byte direction)
        {
            Direction = direction;
            _logger.LogDebug("Character direction updated to: {Direction}", direction);
        }

        /// <summary>
        /// 更新角色当前所在地图 ID。
        /// </summary>
        public void UpdateMap(ushort mapId)
        {
            MapId = mapId;
            _logger.LogInformation("Character map changed to ID: {MapId}", mapId);
        }

        /// <summary>
        /// 更新角色等级、经验值和升级点数。
        /// </summary>
        public void UpdateLevelAndExperience(ushort level, ulong currentExperience, ulong nextLevelExperience, ushort levelUpPoints)
        {
            Level = level;
            Experience = currentExperience;
            ExperienceForNextLevel = Math.Max(1, nextLevelExperience);
            LevelUpPoints = levelUpPoints;
            _logger.LogInformation("Level and experience updated. Level: {Level}, Exp: {Experience}, Next Level Exp: {NextLevelExperience}, LevelUpPoints: {LevelUpPoints}", level, currentExperience, nextLevelExperience, levelUpPoints);
        }

        /// <summary>
        /// 更新角色的大师等级、大师经验和大师升级点数。
        /// </summary>
        public void UpdateMasterLevelAndExperience(ushort masterLevel, ulong currentMasterExperience, ulong nextMasterLevelExperience, ushort masterLevelUpPoints)
        {
            MasterLevel = masterLevel;
            MasterExperience = currentMasterExperience;
            MasterExperienceForNextLevel = Math.Max(1, nextMasterLevelExperience);
            MasterLevelUpPoints = masterLevelUpPoints;
            _logger.LogInformation("Master level and experience updated. Master Level: {MasterLevel}, Master Exp: {MasterExperience}, Next Master Level Exp: {NextMasterLevelExperience}, Master LevelUpPoints: {MasterLevelUpPoints}", masterLevel, currentMasterExperience, nextMasterLevelExperience, masterLevelUpPoints);
        }

        /// <summary>
        /// 向角色当前经验值中增加经验。
        /// </summary>
        public void AddExperience(uint addedExperience)
        {
            Experience += addedExperience;
            _logger.LogDebug("Added experience: {AddedExperience}. Total Experience: {Experience}", addedExperience, Experience);
        }

        /// <summary>
        /// 更新角色的基础属性（力量、敏捷、体力、智力、统率）。
        /// </summary>
        public void UpdateStats(ushort strength, ushort agility, ushort vitality, ushort energy, ushort leadership)
        {
            Strength = strength;
            Agility = agility;
            Vitality = vitality;
            Energy = energy;
            Leadership = leadership;
            _logger.LogInformation("📊 Stats: Str={Str}, Agi={Agi}, Vit={Vit}, Ene={Ene}, Cmd={Cmd}",
                Strength, Agility, Vitality, Energy, Leadership);
        }

        /// <summary>
        /// 更新攻击速度和魔法速度（Season 6 中由服务端提供）。
        /// 服务端发送 0 时，回退到基于属性的计算。
        /// </summary>
        public void UpdateAttackSpeeds(ushort attackSpeed, ushort magicSpeed, ushort? maximumAttackSpeed = null)
        {
            // 服务端发送 0 时，回退到计算值。
            if (attackSpeed == 0)
            {
                attackSpeed = CalculateAttackSpeed();
                _logger.LogDebug("Server sent AttackSpeed=0, calculated fallback: {AttackSpeed}", attackSpeed);
            }

            if (magicSpeed == 0)
            {
                magicSpeed = CalculateMagicSpeed();
                _logger.LogDebug("Server sent MagicSpeed=0, calculated fallback: {MagicSpeed}", magicSpeed);
            }

            bool changed = AttackSpeed != attackSpeed || MagicSpeed != magicSpeed;

            AttackSpeed = attackSpeed;
            MagicSpeed = magicSpeed;
            if (maximumAttackSpeed.HasValue)
                MaximumAttackSpeed = maximumAttackSpeed.Value;

            _logger.LogDebug("Attack speeds updated. Attack={AttackSpeed}, Magic={MagicSpeed}, MaxAttack={MaxAttackSpeed}",
                AttackSpeed, MagicSpeed, MaximumAttackSpeed);

            if (changed)
                AttackSpeedsChanged?.Invoke();
        }

        /// <summary>
        /// 根据敏捷、角色职业和已穿戴装备计算攻击速度。
        /// 服务端未提供攻击速度时，用作兜底计算。
        /// </summary>
        private ushort CalculateAttackSpeed()
        {
            var agi = TotalAgility;

            // 基于敏捷和职业计算基础攻击速度。
            int baseSpeed = Class switch
            {
                CharacterClassNumber.DarkKnight or CharacterClassNumber.BladeKnight or CharacterClassNumber.BladeMaster =>
                    agi / 15,
                CharacterClassNumber.DarkWizard or CharacterClassNumber.SoulMaster or CharacterClassNumber.GrandMaster =>
                    agi / 10,
                CharacterClassNumber.FairyElf or CharacterClassNumber.MuseElf or CharacterClassNumber.HighElf =>
                    agi / 50,
                CharacterClassNumber.MagicGladiator or CharacterClassNumber.DuelMaster =>
                    agi / 15,
                CharacterClassNumber.DarkLord or CharacterClassNumber.LordEmperor =>
                    agi / 10,
                CharacterClassNumber.Summoner or CharacterClassNumber.BloodySummoner or CharacterClassNumber.DimensionMaster =>
                    agi / 20,
                CharacterClassNumber.RageFighter or CharacterClassNumber.FistMaster =>
                    agi / 9,
                _ => 0
            };

            // 累加装备加成（武器攻速、卓越攻速属性、魔法师之戒）。
            int equipmentBonus = CalculateEquipmentAttackSpeedBonus();
            int totalSpeed = baseSpeed + equipmentBonus;

            return (ushort)Math.Max(0, totalSpeed);
        }

        /// <summary>
        /// 根据敏捷和角色职业计算魔法速度。
        /// 服务端未提供魔法速度时，用作兜底计算。
        /// 对大多数职业而言，魔法速度等于攻击速度。
        /// </summary>
        private ushort CalculateMagicSpeed()
        {
            // 魔法师和召唤术士职业的魔法速度可能不同。
            // 目前暂用与攻击速度相同的公式。
            // 如需不同公式，可在此处调整。
            return CalculateAttackSpeed();
        }

        /// <summary>
        /// 计算已穿戴装备提供的攻击速度总加成。
        /// 包括武器攻击速度（双持时取最大值）、卓越攻速属性和魔法师之戒。
        /// </summary>
        public int CalculateEquipmentAttackSpeedBonus()
        {
            int totalBonus = 0;

            // 装备槽位：0 = 右手，1 = 左手，10-11 = 戒指，9 = 吊坠。
            const byte SLOT_RIGHT_HAND = 0;
            const byte SLOT_LEFT_HAND = 1;
            const byte SLOT_RING_LEFT = 10;
            const byte SLOT_RING_RIGHT = 11;
            const byte SLOT_PENDANT = 9;

            const byte WIZARD_RING_GROUP = 13;
            const byte WIZARD_RING_ID = 20;

            const byte EXC_SPEED_BIT = 0b0000_1000;
            const int EXC_SPEED_BONUS = 7; // Excellent Speed option gives +7 attack speed

            // 1. 获取左右手武器中的最高攻击速度。
            int maxWeaponSpeed = 0;

            if (_inventoryItems.TryGetValue(SLOT_RIGHT_HAND, out byte[] rightHandData))
            {
                var weaponDef = Core.Utilities.ItemDatabase.GetItemDefinition(rightHandData);
                if (weaponDef != null)
                {
                    maxWeaponSpeed = Math.Max(maxWeaponSpeed, weaponDef.AttackSpeed);
                }
            }

            if (_inventoryItems.TryGetValue(SLOT_LEFT_HAND, out byte[] leftHandData))
            {
                var weaponDef = Core.Utilities.ItemDatabase.GetItemDefinition(leftHandData);
                if (weaponDef != null)
                {
                    maxWeaponSpeed = Math.Max(maxWeaponSpeed, weaponDef.AttackSpeed);
                }
            }

            totalBonus += maxWeaponSpeed;

            // 2. 检查所有装备槽位是否带有卓越攻速属性。
            foreach (var kvp in _inventoryItems)
            {
                byte slot = kvp.Key;
                byte[] itemData = kvp.Value;

                // 只检查装备槽位（0-11）。
                if (slot > 11 || itemData.Length < 4)
                    continue;

                if (Core.Utilities.ItemDatabase.TryGetExcellentFlags(itemData, out byte excByte) && (excByte & EXC_SPEED_BIT) != 0)
                {
                    totalBonus += EXC_SPEED_BONUS;
                }
            }

            // 3. 检查是否装备魔法师之戒（攻击速度 +10）。
            if (_inventoryItems.TryGetValue(SLOT_RING_LEFT, out byte[] leftRingData))
            {
                if (Core.Utilities.ItemDatabase.TryGetItemGroupAndNumber(leftRingData, out var group, out var id)
                    && group == WIZARD_RING_GROUP
                    && id == WIZARD_RING_ID)
                {
                    totalBonus += 10;
                }
            }

            if (_inventoryItems.TryGetValue(SLOT_RING_RIGHT, out byte[] rightRingData))
            {
                if (Core.Utilities.ItemDatabase.TryGetItemGroupAndNumber(rightRingData, out var group, out var id)
                    && group == WIZARD_RING_GROUP
                    && id == WIZARD_RING_ID)
                {
                    totalBonus += 10;
                }
            }

            // 同时检查吊坠槽位；部分服务端允许将魔法师之戒装备在吊坠槽。
            if (_inventoryItems.TryGetValue(SLOT_PENDANT, out byte[] pendantData) && pendantData.Length >= 6)
            {
                byte group = (byte)(pendantData[5] >> 4);
                short id = pendantData[0];
                if (group == WIZARD_RING_GROUP && id == WIZARD_RING_ID)
                {
                    totalBonus += 10;
                }
            }

            return totalBonus;
        }

        /// <summary>
        /// 将指定的角色属性值增加给定数量。
        /// </summary>
        public void IncrementStat(CharacterStatAttribute attribute, ushort amount = 1)
        {
            switch (attribute)
            {
                case CharacterStatAttribute.Strength:
                    Strength += amount;
                    break;
                case CharacterStatAttribute.Agility:
                    Agility += amount;
                    break;
                case CharacterStatAttribute.Vitality:
                    Vitality += amount;
                    break;
                case CharacterStatAttribute.Energy:
                    Energy += amount;
                    break;
                case CharacterStatAttribute.Leadership:
                    Leadership += amount;
                    break;
            }
            _logger.LogDebug("Incremented stat {Attribute} by {Amount}", attribute, amount);
        }

        /// <summary>
        /// 更新角色背包中的金币数量。
        /// </summary>
        public void UpdateInventoryZen(uint zen)
        {
            InventoryZen = zen;
            _logger.LogDebug("Inventory Zen updated to: {Zen}", zen);
            MoneyChanged?.Invoke();
        }

        /// <summary>
        /// 更新角色状态与主角状态。
        /// </summary>
        public void UpdateStatus(CharacterStatus status, CharacterHeroState heroState)
        {
            Status = status;
            HeroState = heroState;
            _logger.LogInformation("Character status updated. Status: {Status}, Hero State: {HeroState}", status, heroState);
        }

        /// <summary>
        /// 清空角色背包中的所有道具。
        /// </summary>
        public void ClearInventory()
        {
            _inventoryItems.Clear();
            InventoryChanged?.Invoke();
            _logger.LogDebug("Inventory cleared.");
        }

        /// <summary>
        /// 在角色背包的指定槽位添加或更新道具。
        /// </summary>
        public void AddOrUpdateInventoryItem(byte slot, byte[] itemData)
        {
            _inventoryItems[slot] = itemData;
            InventoryChanged?.Invoke();
            if (slot < 12) // equipment slots 0..11
            {
                EquipmentChanged?.Invoke();

                // 装备变化影响攻击速度时，重新计算攻击速度。
                // 例如带卓越攻速属性的武器、戒指和吊坠。
                if (IsAttackSpeedAffectingSlot(slot))
                {
                    RecalculateAttackSpeedsFromEquipment();
                }
            }
            string itemName = ItemDatabase.GetItemName(itemData) ?? "Unknown Item";
            _logger.LogDebug("Inventory item added/updated at slot {Slot}: {ItemName}", slot, itemName);
        }

        /// <summary>
        /// 从角色背包的指定槽位移除道具。
        /// </summary>
        public void RemoveInventoryItem(byte slot)
        {
            bool removed = _inventoryItems.TryRemove(slot, out _);
            if (removed)
            {
                InventoryChanged?.Invoke();
                if (slot < 12) // equipment slots 0..11
                {
                    EquipmentChanged?.Invoke();

                    // 装备变化影响攻击速度时，重新计算攻击速度。
                    if (IsAttackSpeedAffectingSlot(slot))
                    {
                        RecalculateAttackSpeedsFromEquipment();
                    }
                }
                _logger.LogDebug("Inventory item removed from slot {Slot}", slot);
            }
            else
            {
                _logger.LogWarning("Attempted to remove inventory item from slot {Slot}, but no item found.", slot);
            }
        }

        /// <summary>
        /// 检查指定装备槽位是否可能影响攻击速度。
        /// 包括武器（0-1）、戒指（10-11）和吊坠（9）。
        /// 任意装备槽位还可能带有卓越攻速属性。
        /// </summary>
        private bool IsAttackSpeedAffectingSlot(byte slot)
        {
            // 武器直接提供攻击速度。
            if (slot == 0 || slot == 1) return true;

            // 戒指可能是提供 +10 攻击速度的魔法师之戒。
            if (slot == 10 || slot == 11) return true;

            // 吊坠也可能是魔法师之戒。
            if (slot == 9) return true;

            // 任意装备槽位都可能带有卓越攻速属性。
            // 因此需要检查全部装备槽位（0-11）。
            return slot < 12;
        }

        /// <summary>
        /// 根据当前装备重新计算攻击速度。
        /// 在装备发生变化但服务端尚未发送更新后的速度时使用。
        /// </summary>
        private void RecalculateAttackSpeedsFromEquipment()
        {
            // 使用当前装备重新计算。
            ushort newAttackSpeed = CalculateAttackSpeed();
            ushort newMagicSpeed = CalculateMagicSpeed();

            // 仅在数值实际发生变化时触发事件。
            bool changed = AttackSpeed != newAttackSpeed || MagicSpeed != newMagicSpeed;

            AttackSpeed = newAttackSpeed;
            MagicSpeed = newMagicSpeed;

            if (changed)
            {
                _logger.LogDebug("Attack speeds recalculated from equipment. Attack={AttackSpeed}, Magic={MagicSpeed}",
                    AttackSpeed, MagicSpeed);
                AttackSpeedsChanged?.Invoke();
            }
        }

        /// <summary>
        /// 更新背包指定槽位中道具的耐久度。
        /// 假定耐久度位于道具数据字节数组的索引 2。
        /// </summary>
        public void UpdateItemDurability(byte slot, byte durability)
        {
            if (_inventoryItems.TryGetValue(slot, out byte[] itemData))
            {
                if (ItemDatabase.TrySetItemDurability(itemData, durability))
                {
                    _logger.LogDebug("Item durability updated for slot {Slot} to {Durability}", slot, durability);
                    RaiseInventoryChanged(); // Trigger UI refresh after durability update
                }
                else
                {
                    _logger.LogWarning("Could not update item durability for slot {Slot}, item data too short.", slot);
                }
            }
            else
            {
                _logger.LogWarning("Could not update item durability for slot {Slot}, item not found.", slot);
            }
        }

        // --- 技能列表方法 ---

        /// <summary>
        /// 清空角色的技能列表。
        /// </summary>
        public void ClearSkillList()
        {
            _skillList.Clear();
            _logger.LogDebug("Skill list cleared.");
        }

        /// <summary>
        /// 在角色技能列表中添加或更新技能。
        /// </summary>
        public void AddOrUpdateSkill(SkillEntryState skill)
        {
            _skillList[skill.SkillId] = skill;
            _logger.LogDebug("Skill added/updated. Skill ID: {SkillId}, Level: {SkillLevel}", skill.SkillId, skill.SkillLevel);
        }

        /// <summary>
        /// 按技能 ID 从角色技能列表中移除技能。
        /// </summary>
        public void RemoveSkill(ushort skillId)
        {
            bool removed = _skillList.TryRemove(skillId, out _);
            if (removed)
            {
                _logger.LogDebug("Skill removed. Skill ID: {SkillId}", skillId);
            }
            else
            {
                _logger.LogWarning("Attempted to remove skill with ID {SkillId}, but skill not found.", skillId);
            }
        }

        /// <summary>
        /// 以按技能 ID 排序的可枚举集合返回技能列表中的所有技能。
        /// </summary>
        public IEnumerable<SkillEntryState> GetSkills()
        {
            return _skillList.Values.OrderBy(s => s.SkillId);
        }

        // --- 生效增益与状态效果方法 ---

        /// <summary>
        /// 添加或激活增益或状态效果。
        /// </summary>
        public void ActivateBuff(byte effectId, ushort playerId)
        {
            ushort maskedId = (ushort)(playerId & 0x7FFF);
            var key = (effectId, maskedId);
            _activeBuffs[key] = new ActiveBuffState
            {
                EffectId = effectId,
                PlayerIdRaw = playerId,
                PlayerIdMasked = maskedId,
                ActivatedAt = DateTime.UtcNow
            };
            ActiveBuffsChanged?.Invoke();
            _logger.LogDebug("Buff activated. Effect ID: {EffectId}, Player ID: {PlayerId} (masked {MaskedId})", effectId, playerId, maskedId);
        }

        /// <summary>
        /// 移除或停用增益或状态效果。
        /// </summary>
        public void DeactivateBuff(byte effectId, ushort playerId)
        {
            ushort maskedId = (ushort)(playerId & 0x7FFF);
            var key = (effectId, maskedId);
            bool removed = _activeBuffs.TryRemove(key, out _);
            if (removed)
            {
                ActiveBuffsChanged?.Invoke();
                _logger.LogDebug("Buff deactivated. Effect ID: {EffectId}, Player ID: {PlayerId} (masked {MaskedId})", effectId, playerId, maskedId);
            }
            else
            {
                _logger.LogWarning("Attempted to deactivate buff with ID {EffectId} for player {PlayerId} (masked {MaskedId}), but buff not found.", effectId, playerId, maskedId);
            }
        }

        /// <summary>
        /// 获取所有生效中的增益。
        /// </summary>
        public IEnumerable<ActiveBuffState> GetActiveBuffs()
        {
            ushort selfMasked = (ushort)(Id & 0x7FFF);
            return _activeBuffs.Values
                .Where(b => b.PlayerIdMasked == selfMasked)
                .OrderBy(b => b.ActivatedAt);
        }

        public bool HasActiveBuff(byte effectId, ushort playerId)
        {
            ushort maskedId = (ushort)(playerId & 0x7FFF);
            return _activeBuffs.ContainsKey((effectId, maskedId));
        }

        /// <summary>
        /// 清除所有生效中的增益。
        /// </summary>
        public void ClearActiveBuffs()
        {
            _activeBuffs.Clear();
            ActiveBuffsChanged?.Invoke();
            _logger.LogDebug("All active buffs cleared.");
        }

        // --- 显示方法 ---

        /// <summary>
        /// 获取角色背包的格式化字符串表示。
        /// </summary>
        public string GetInventoryDisplay()
        {
            var sb = new StringBuilder();
            sb.AppendLine("\n--- Inventory ---");
            sb.AppendLine($"  Zen: {InventoryZen}");
            if (_inventoryItems.IsEmpty)
            {
                sb.AppendLine(" (Inventory is empty)");
            }
            else
            {
                foreach (var kvp in _inventoryItems.OrderBy(kv => kv.Key))
                {
                    byte slot = kvp.Key;
                    byte[] itemData = kvp.Value;
                    string itemName = ItemDatabase.GetItemName(itemData) ?? "Unknown Item";

                    // 使用新的显示逻辑。
                    var details = ItemDatabase.ParseItemDetails(itemData);
                    var sbDetails = new StringBuilder();
                    if (details.Level > 0) sbDetails.Append($" +{details.Level}");
                    if (details.HasSkill) sbDetails.Append(" +Skill");
                    if (details.HasLuck) sbDetails.Append(" +Luck");
                    if (details.OptionLevel > 0) sbDetails.Append($" +{details.OptionLevel * 4} Opt");
                    if (details.IsExcellent) sbDetails.Append(" +Exc");
                    if (details.IsAncient) sbDetails.Append(" +Anc");

                    sb.AppendLine($"  Slot {slot,3}: {itemName}{sbDetails}");
                }
            }
            sb.AppendLine($"  Expansion State: {InventoryExpansionState}");
            sb.AppendLine("-----------------\n");
            return sb.ToString();
        }

        /// <summary>
        /// 获取用于界面显示的角色属性键值对列表。
        /// </summary>
        public List<KeyValuePair<string, string>> GetFormattedStatsList()
        {
            var stats = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Name", Name),
                new KeyValuePair<string, string>("Class", CharacterClassDatabase.GetClassName(Class)),
                new KeyValuePair<string, string>("Level", $"{Level} ({LevelUpPoints} Points)"),
            };

            if (MasterLevel > 0)
            {
                stats.Add(new KeyValuePair<string, string>("Master Level", $"{MasterLevel} ({MasterLevelUpPoints} Points)"));
                stats.Add(new KeyValuePair<string, string>("Exp", $"{Experience} / {ExperienceForNextLevel}"));
                stats.Add(new KeyValuePair<string, string>("M.Exp", $"{MasterExperience} / {MasterExperienceForNextLevel}"));
            }
            else
            {
                stats.Add(new KeyValuePair<string, string>("Exp", $"{Experience} / {ExperienceForNextLevel}"));
            }

            stats.Add(new KeyValuePair<string, string>("Map", $"{MapDatabase.GetMapName(MapId)} ({MapId})"));
            stats.Add(new KeyValuePair<string, string>("Position", $"({PositionX},{PositionY})"));
            stats.Add(new KeyValuePair<string, string>("Status", $"{Status}"));
            stats.Add(new KeyValuePair<string, string>("Hero State", $"{HeroState}"));
            stats.Add(new KeyValuePair<string, string>("HP", $"{CurrentHealth}/{MaximumHealth}"));
            stats.Add(new KeyValuePair<string, string>("Mana", $"{CurrentMana}/{MaximumMana}"));
            stats.Add(new KeyValuePair<string, string>("SD", $"{CurrentShield}/{MaximumShield}"));
            stats.Add(new KeyValuePair<string, string>("AG", $"{CurrentAbility}/{MaximumAbility}"));
            stats.Add(new KeyValuePair<string, string>("Strength", $"{Strength}"));
            stats.Add(new KeyValuePair<string, string>("Agility", $"{Agility}"));
            stats.Add(new KeyValuePair<string, string>("Vitality", $"{Vitality}"));
            stats.Add(new KeyValuePair<string, string>("Energy", $"{Energy}"));
            stats.Add(new KeyValuePair<string, string>("Command", $"{Leadership}"));

            return stats;
        }


        /// <summary>
        /// 获取角色属性的格式化字符串表示。
        /// </summary>
        public string GetStatsDisplay()
        {
            var sb = new StringBuilder();
            sb.AppendLine("\n--- Character Stats ---");
            sb.AppendLine($"  Name: {Name} (ID: {Id:X4})");
            sb.AppendLine($"  Class: {CharacterClassDatabase.GetClassName(Class)}");
            sb.AppendLine($"  Level: {Level} ({LevelUpPoints} Points)");
            if (MasterLevel > 0)
            {
                sb.AppendLine($"  Master Level: {MasterLevel} ({MasterLevelUpPoints} Points)");
            }
            sb.AppendLine($"  Exp: {Experience} / {ExperienceForNextLevel}");
            if (MasterLevel > 0)
            {
                sb.AppendLine($"  M.Exp: {MasterExperience} / {MasterExperienceForNextLevel}");
            }
            sb.AppendLine($"  Map: {MapDatabase.GetMapName(MapId)} ({MapId}) at ({PositionX},{PositionY})");
            sb.AppendLine($"  Status: {Status}, Hero State: {HeroState}");
            sb.AppendLine($"  HP: {CurrentHealth}/{MaximumHealth}");
            sb.AppendLine($"  Mana: {CurrentMana}/{MaximumMana}");
            sb.AppendLine($"  SD: {CurrentShield}/{MaximumShield}");
            sb.AppendLine($"  AG: {CurrentAbility}/{MaximumAbility}");
            sb.AppendLine($"  Strength: {Strength}");
            sb.AppendLine($"  Agility: {Agility}");
            sb.AppendLine($"  Vitality: {Vitality}");
            sb.AppendLine($"  Energy: {Energy}");
            sb.AppendLine($"  Command: {Leadership}");
            sb.AppendLine("-----------------------\n");
            return sb.ToString();
        }

        /// <summary>
        /// 获取当前背包装道具的只读字典表示。
        /// 键为槽位编号，值为道具原始数据。
        /// </summary>
        public IReadOnlyDictionary<byte, byte[]> GetInventoryItems()
        {
            // 为保证线程安全，返回副本或只读视图。
            return new ReadOnlyDictionary<byte, byte[]>(_inventoryItems.ToDictionary(kv => kv.Key, kv => kv.Value));
        }

        /// <summary>
        /// 将指定槽位的道具数据格式化为显示字符串。
        /// </summary>
        public string FormatInventoryItem(byte slot, byte[] itemData)
        {
            string itemName = ItemDatabase.GetItemName(itemData) ?? "Unknown Item";
            string itemDetails = ParseItemDetails(itemData);
            return $"Slot {slot,3}: {itemName}{itemDetails}";
        }

        /// <summary>
        /// 获取角色技能列表的格式化字符串表示。
        /// </summary>
        public string GetSkillListDisplay()
        {
            var sb = new StringBuilder();
            sb.AppendLine("\n--- Skill List ---");
            if (_skillList.IsEmpty)
            {
                sb.AppendLine(" (No skills learned/equipped)");
            }
            else
            {
                foreach (var skill in GetSkills())
                {
                    sb.Append($"  ID: {skill.SkillId,-5} Level: {skill.SkillLevel,-2}");
                    if (skill.DisplayValue.HasValue)
                    {
                        sb.Append($" Value: {skill.DisplayValue.Value:F1}");
                    }
                    if (skill.NextDisplayValue.HasValue)
                    {
                        sb.Append($" Next: {skill.NextDisplayValue.Value:F1}");
                    }
                    sb.AppendLine();
                }
            }
            sb.AppendLine("------------------\n");
            return sb.ToString();
        }

        // --- 道具数据解析辅助方法 ---

        /// <summary>
        /// 按通用道具结构解析道具数据字节（按 Season 6 结构处理）。
        /// 提取强化等级、技能、幸运、追加属性、卓越属性、远古属性、380 级属性、和谐属性、插槽奖励和插槽属性。
        /// </summary>
        /// <param name="itemData">道具数据字节数组，通常为 8 字节、12 字节或更长。</param>
        /// <returns>包含已解析道具详情的字符串；未解析出详情时为空字符串。</returns>
        private string ParseItemDetails(byte[] itemData)
        {
            if (itemData == null) return " (Null Data)";
            int dataLength = itemData.Length;
            if (dataLength < 3) return " (Data Too Short)";

            var details = new StringBuilder();

            if (ItemDataParser.TryParseExtendedItemData(itemData, out var ext) && ext.Length <= dataLength)
            {
                if (ext.Level > 0) details.Append($" +{ext.Level}");
                if (ext.HasSkill) details.Append(" +Skill");
                if (ext.HasLuck) details.Append(" +Luck");
                if (ext.OptionLevel > 0) details.Append($" +{ext.OptionLevel * 4} Opt");

                var excellentOptions = ParseExcellentOptions(ext.ExcellentFlags);
                if (excellentOptions.Any()) details.Append($" +Exc({string.Join(",", excellentOptions)})");

                if (ext.HasAncient && ext.AncientDiscriminator > 0)
                {
                    details.Append($" +Anc(Set:{ext.AncientDiscriminator}");
                    if (ext.AncientBonusOption > 0) details.Append($",Lvl:{ext.AncientBonusOption}");
                    details.Append(")");
                }

                if (ext.HasGuardian) details.Append(" +PvP");

                if (ext.HasHarmony)
                {
                    byte harmonyType = (byte)((ext.HarmonyOption >> 4) & 0x0F);
                    byte harmonyLevel = (byte)(ext.HarmonyOption & 0x0F);
                    if (harmonyType > 0)
                    {
                        details.Append($" +Har(T:{harmonyType},L:{harmonyLevel})");
                    }
                }

                if (ext.HasSockets && ext.SocketCount > 0)
                {
                    details.Append($" +Socket({ext.SocketCount})");
                }

                details.Append($" (Dur: {ext.Durability})");
                string resultExt = details.ToString().Trim();
                return string.IsNullOrEmpty(resultExt) ? string.Empty : $" {resultExt}";
            }

            byte optionLevelByte = itemData[1]; // Contains level, skill, luck, option bits 0-1
            byte durability = itemData[2];
            byte excByte = dataLength > 3 ? itemData[3] : (byte)0; // Contains excellent options + option bit 2 + item group high bit
            byte ancientByte = dataLength > 4 ? itemData[4] : (byte)0; // Contains ancient set info
            byte groupByte = dataLength > 5 ? itemData[5] : (byte)0; // Contains item group high nibble + 380 option flag
            byte harmonyByte = dataLength > 6 ? itemData[6] : (byte)0; // Contains harmony type + socket bonus type
            byte harmonyLevelByte = dataLength > 7 ? itemData[7] : (byte)0; // Contains harmony level

            // 强化等级。
            int level = (optionLevelByte & LevelMask) >> LevelShift;
            if (level > 0) details.Append($" +{level}");

            // 技能。
            if ((optionLevelByte & SkillFlagBit) != 0) details.Append(" +Skill");

            // 幸运。
            if ((optionLevelByte & LuckFlagBit) != 0) details.Append(" +Luck");

            // 追加属性。
            int optionLevel = (optionLevelByte & OptionLevelMask);
            if ((excByte & Option3rdBitMask) != 0) optionLevel |= 0b100; // Add the 3rd bit
            if (optionLevel > 0) details.Append($" +{optionLevel * 4} Opt");

            // 卓越属性。
            var legacyExcellentOptions = ParseExcellentOptions(excByte);
            if (legacyExcellentOptions.Any()) details.Append($" +Exc({string.Join(",", legacyExcellentOptions)})");

            // 远古属性。
            if ((ancientByte & 0x0F) > 0)
            {
                int setId = ancientByte & AncientDiscriminatorMask;
                int bonusLevel = (ancientByte & AncientBonusLevelMask) >> AncientBonusLevelShift;
                details.Append($" +Anc(Set:{setId}");
                if (bonusLevel > 0) details.Append($",Lvl:{bonusLevel}");
                details.Append(")");
            }

            // 380 级属性（PvP 属性）。
            if ((groupByte & GuardianOptionFlag) != 0) details.Append(" +PvP");

            // 和谐属性。
            byte legacyHarmonyType = (byte)(harmonyByte & 0xF0);
            byte legacyHarmonyLevel = harmonyLevelByte;
            if (legacyHarmonyType > 0)
            {
                // 占位处理：将 harmonyType 映射为名称需要查找表。
                details.Append($" +Har(T:{(legacyHarmonyType >> 4)},L:{legacyHarmonyLevel})");
            }

            // 插槽奖励属性。
            byte socketBonusType = (byte)(harmonyByte & 0x0F);
            if (socketBonusType > 0)
            {
                // 占位处理：将 socketBonusType 映射为名称需要查找表。
                details.Append($" +SockBonus({socketBonusType})");
            }

            // 插槽属性（按 S6 道具结构处理）。
            if (dataLength >= 12) // Need up to byte 11 for 5 sockets
            {
                var sockets = new List<string>();
                // 插槽字节通常位于索引 7、8、9、10、11。
                for (int i = 7; i < Math.Min(dataLength, 12); i++)
                {
                    byte socketByte = itemData[i];
                    if (socketByte != 0xFF && socketByte != 0xFE)
                    {
                        sockets.Add(ParseSocketOption(socketByte)); // 0xFF=Empty, 0xFE=No Socket
                    }
                }
                if (sockets.Any()) details.Append($" +Socket({string.Join(",", sockets)})");
            }

            // 耐久度。
            details.Append($" (Dur: {durability})");

            string result = details.ToString().Trim();
            return string.IsNullOrEmpty(result) ? string.Empty : $" {result}";
        }

        /// <summary>
        /// 解析卓越属性字节，提取已启用的卓越属性标志。
        /// </summary>
        /// <param name="excByte">卓越属性字节（S6 中通常为 itemData[3]）。</param>
        /// <returns>表示已启用卓越属性的字符串列表。</returns>
        private List<string> ParseExcellentOptions(byte excByte)
        {
            var options = new List<string>();
            if ((excByte & ExcManaInc) != 0) options.Add("MP/8");
            if ((excByte & ExcLifeInc) != 0) options.Add("HP/8");
            if ((excByte & ExcSpeedInc) != 0) options.Add("Speed");
            if ((excByte & ExcDmgInc) != 0) options.Add("Dmg%");
            if ((excByte & ExcRateInc) != 0) options.Add("Rate");
            if ((excByte & ExcZenInc) != 0) options.Add("Zen");
            return options;
        }

        /// <summary>
        /// 将插槽属性字节解析为可读字符串（占位实现）。
        /// 需要一张将字节值映射到祝福宝石类型的查找表。
        /// </summary>
        /// <param name="socketByte">插槽属性字节。</param>
        /// <returns>表示插槽属性的字符串（占位实现）。</returns>
        private string ParseSocketOption(byte socketByte)
        {
            // TODO：实现 socketByte 值到实际祝福宝石名称与效果的映射。
            return $"S:{socketByte}"; // Placeholder
        }
    }
}
