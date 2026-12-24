using System.Text;
using MUnique.OpenMU.Network.Packets; // For CharacterClassNumber
using Client.Main.Core.Utilities;
using System; // For ItemDatabase, DateTime, ReadOnlyMemory, ReadOnlySpan, Convert

namespace Client.Main.Core.Models
{
    /// <summary>
    /// 定义玩家视野中可出现的对象类型的枚举。
    /// </summary>
    public enum ScopeObjectType
    {
        Player, // Represents another player character
        Npc, // Represents a Non-Player Character, like a shop keeper or quest giver
        Monster, // Represents a Monster, an enemy character
        Item, // Represents an Item dropped on the ground
        Money // Represents Zen, the in-game currency, dropped on the ground
    }

    /// <summary>
    /// 所有可出现在玩家视野中的对象的抽象基类。
    /// 为所有视野对象提供公共属性和方法。
    /// </summary>
    public abstract class ScopeObject
    {
        // 属性。

        /// <summary>
        /// 获取视野对象的掩码标识符。该 ID 用作视野管理中的键。
        /// </summary>
        public ushort Id { get; set; } // MASKED ID (used as key for efficient lookup in scope)

        /// <summary>
        /// 获取从服务端接收的视野对象原始标识符。
        /// </summary>
        public ushort RawId { get; set; } // Original Raw ID from server (unmasked)

        /// <summary>
        /// 获取或设置对象在地图上的 X 坐标。
        /// </summary>
        public byte PositionX { get; set; }

        /// <summary>
        /// 获取或设置对象在地图上的 Y 坐标。
        /// </summary>
        public byte PositionY { get; set; }

        /// <summary>
        /// 获取视野对象的类型，必须由派生类实现。
        /// </summary>
        public abstract ScopeObjectType ObjectType { get; }

        /// <summary>
        /// 获取或设置该视野对象最近一次收到更新的时间戳。
        /// </summary>
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        // 构造函数。

        /// <summary>
        /// 初始化 <see cref="ScopeObject"/> 类的新实例。
        /// </summary>
        /// <param name="maskedId">视野对象的掩码标识符。</param>
        /// <param name="rawId">视野对象的原始标识符。</param>
        /// <param name="x">对象位置的 X 坐标。</param>
        /// <param name="y">对象位置的 Y 坐标。</param>
        protected ScopeObject(ushort maskedId, ushort rawId, byte x, byte y)
        {
            Id = maskedId;
            RawId = rawId;
            PositionX = x;
            PositionY = y;
        }

        // 方法。

        /// <inheritdoc />
        public override string ToString()
        {
            return $"ID: {Id:X4} (Raw: {RawId:X4}) ({ObjectType}) at [{PositionX},{PositionY}]";
        }
    }

    /// <summary>
    /// 表示视野中的玩家角色对象。
    /// 继承自 <see cref="ScopeObject"/>，并增加玩家专属属性。
    /// </summary>
    public class PlayerScopeObject : ScopeObject
    {
        // 属性。
        public string Name { get; set; }
        public CharacterClassNumber Class { get; set; } // Player's character class.
        public ReadOnlyMemory<byte> AppearanceData { get; set; }

        public override ScopeObjectType ObjectType => ScopeObjectType.Player;

        // 构造函数。
        public PlayerScopeObject(ushort maskedId, ushort rawId,
                                 byte x, byte y, string name,
                                 CharacterClassNumber cls = CharacterClassNumber.DarkWizard,
                                 ReadOnlyMemory<byte> appearanceData = default)
            : base(maskedId, rawId, x, y)
        {
            Name = name;
            Class = cls;
            AppearanceData = appearanceData;
        }

        public void Reset(ushort maskedId, ushort rawId, byte x, byte y, string name,
                          CharacterClassNumber cls, ReadOnlyMemory<byte> appearanceData)
        {
            Id = maskedId;
            RawId = rawId;
            PositionX = x;
            PositionY = y;
            Name = name;
            Class = cls;
            AppearanceData = appearanceData;
            LastUpdate = DateTime.UtcNow;
        }

        // 方法。
        public override string ToString()
            => $"ID: {Id:X4} ({RawId:X4})  Player: {Name}  Class: {Class}  @[{PositionX},{PositionY}]";
    }

    /// <summary>
    /// 表示视野中的非玩家角色（NPC）或怪物对象。
    /// 继承自 <see cref="ScopeObject"/>，并增加 NPC 专属属性。
    /// </summary>
    public class NpcScopeObject : ScopeObject // Also used for Monsters, as they share similar properties
    {
        // 属性。

        /// <summary>
        /// 获取或设置 NPC 名称；NPC 没有特定名称时可以为 null 或空字符串。
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 获取或设置 NPC 的类型编号，用于标识具体种类。
        /// </summary>
        public ushort TypeNumber { get; set; }
        public byte Direction { get; set; }

        /// <inheritdoc />
        public override ScopeObjectType ObjectType => ScopeObjectType.Npc; // Could differentiate based on TypeNumber range if needed (e.g., for monsters vs NPCs)

        // 构造函数。

        /// <summary>
        /// 初始化 <see cref="NpcScopeObject"/> 类的新实例。
        /// </summary>
        /// <param name="maskedId">NPC 视野对象的掩码标识符。</param>
        /// <param name="rawId">NPC 视野对象的原始标识符。</param>
        /// <param name="x">NPC 位置的 X 坐标。</param>
        /// <param name="y">NPC 位置的 Y 坐标。</param>
        /// <param name="typeNumber">NPC 的类型编号。</param>
        /// <param name="name">NPC 的可选名称。</param>
        public NpcScopeObject(ushort maskedId, ushort rawId, byte x, byte y, ushort typeNumber, string name = null)
            : base(maskedId, rawId, x, y)
        {
            TypeNumber = typeNumber;
            Name = name;
            Direction = 0;
        }

        public void Reset(ushort maskedId, ushort rawId, byte x, byte y, ushort typeNumber, string name = null)
        {
            Id = maskedId;
            RawId = rawId;
            PositionX = x;
            PositionY = y;
            TypeNumber = typeNumber;
            Name = name;
            Direction = 0;
            LastUpdate = DateTime.UtcNow;
        }

        // 方法。

        /// <inheritdoc />
        public override string ToString()
        {
            // 使用 NpcDatabase 获取名称或称呼。
            string identifier = NpcDatabase.GetNpcName(this.TypeNumber);
            return $"ID: {Id:X4} (Raw: {RawId:X4}) (NPC: {identifier}) at [{PositionX},{PositionY}]";
        }
    }

    /// <summary>
    /// 表示视野中掉落在地面的道具对象。
    /// 继承自 <see cref="ScopeObject"/>，并增加道具专属属性。
    /// </summary>
    public class ItemScopeObject : ScopeObject
    {
        // 属性。

        /// <summary>
        /// 获取道具描述，通常包括名称和基础属性。
        /// </summary>
        public string ItemDescription { get; }

        /// <summary>
        /// 获取从服务端接收的原始道具数据。
        /// </summary>
        public ReadOnlyMemory<byte> ItemData { get; } // Store original data for potential future use

        /// <inheritdoc />
        public override ScopeObjectType ObjectType => ScopeObjectType.Item;

        // 构造函数。

        /// <summary>
        /// 初始化 <see cref="ItemScopeObject"/> 类的新实例。
        /// </summary>
        /// <param name="maskedId">道具视野对象的掩码标识符。</param>
        /// <param name="rawId">道具视野对象的原始标识符。</param>
        /// <param name="x">道具位置的 X 坐标。</param>
        /// <param name="y">道具位置的 Y 坐标。</param>
        /// <param name="itemData">道具的原始数据。</param>
        public ItemScopeObject(ushort maskedId, ushort rawId, byte x, byte y, ReadOnlySpan<byte> itemData)
            : base(maskedId, rawId, x, y)
        {
            ItemData = itemData.ToArray(); // Store a copy of the item data to prevent external modification
            ItemDescription = ItemDatabase.GetItemName(ItemData.Span) ?? $"Unknown (Data: {Convert.ToHexString(ItemData.Span)})"; // Get item name from database or show raw data if name is not found
        }

        // 方法。

        /// <inheritdoc />
        public override string ToString()
        {
            return $"ID: {Id:X4} (Raw: {RawId:X4}) (Item: {ItemDescription}) at [{PositionX},{PositionY}]";
        }
    }

    /// <summary>
    /// 表示视野中掉落在地面的金币（Zen）对象。
    /// 继承自 <see cref="ScopeObject"/>，并增加金币专属属性。
    /// </summary>
    public class MoneyScopeObject : ScopeObject
    {
        // 属性。

        /// <summary>
        /// 获取或设置该对象表示的金币（Zen）数量。
        /// </summary>
        public uint Amount { get; set; }

        /// <inheritdoc />
        public override ScopeObjectType ObjectType => ScopeObjectType.Money;

        // 构造函数。

        /// <summary>
        /// 初始化 <see cref="MoneyScopeObject"/> 类的新实例。
        /// </summary>
        /// <param name="maskedId">金币视野对象的掩码标识符。</param>
        /// <param name="rawId">金币视野对象的原始标识符。</param>
        /// <param name="x">金币位置的 X 坐标。</param>
        /// <param name="y">金币位置的 Y 坐标。</param>
        /// <param name="amount">金币数量。</param>
        public MoneyScopeObject(ushort maskedId, ushort rawId, byte x, byte y, uint amount)
            : base(maskedId, rawId, x, y)
        {
            Amount = amount;
        }

        public void Reset(ushort maskedId, ushort rawId, byte x, byte y, uint amount)
        {
            Id = maskedId;
            RawId = rawId;
            PositionX = x;
            PositionY = y;
            Amount = amount;
            LastUpdate = DateTime.UtcNow;
        }

        // 方法。

        /// <inheritdoc />
        public override string ToString()
        {
            return $"ID: {Id:X4} (Raw: {RawId:X4}) (Money: {Amount}) at [{PositionX},{PositionY}]";
        }
    }
}
