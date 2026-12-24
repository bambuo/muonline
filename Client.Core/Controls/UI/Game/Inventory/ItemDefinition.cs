using System.Collections.Generic;

namespace Client.Main.Controls.UI.Game.Inventory
{
    public class ItemDefinition
    {
        private static readonly HashSet<int> s_upgradeJewelIds = new() { 13, 14, 16 };
        public int Id { get; set; } // Unique ID of the item type (e.g., from Item.bmd)
        public string Name { get; set; }
        public int Width { get; set; }  // Width in slots
        public int Height { get; set; } // Height in slots
        public string TexturePath { get; set; } // Path to the item's texture/model

        // 从 items.json 加载的附加属性，用于提供更丰富的提示信息。
        public int DamageMin { get; set; }
        public int DamageMax { get; set; }
        public int MagicPower { get; set; }  // Wizard damage for staffs
        public int AttackSpeed { get; set; }
        public int Defense { get; set; }
        public int DefenseRate { get; set; }
        public int BaseDurability { get; set; }
        public int MagicDurability { get; set; }  // Max durability for staffs (uses MagicDur instead of Durability)
        public int WalkSpeed { get; set; }
        public int RequiredStrength { get; set; }
        public int RequiredDexterity { get; set; }
        public int RequiredEnergy { get; set; }
        public int RequiredLevel { get; set; }
        public bool TwoHanded { get; set; }
        public int Group { get; set; }
        public bool IsExpensive { get; set; }
        public bool CanSellToNpc { get; set; }
        public int Money { get; set; } // Base buy price (iZen) from Item.bmd, can be 0
        public int ItemValue { get; set; } // Legacy value fallback if Money is missing
        public int DropLevel { get; set; } // Drop level from BMD, used as a proxy for price curve

        // 可以装备该道具的职业。
        public List<string> AllowedClasses { get; set; } = new();

        public ItemDefinition(int id, string name, int width, int height, string texturePath = null)
        {
            Id = id;
            Name = name;
            Width = width;
            Height = height;
            TexturePath = texturePath;
        }

        /// <summary>
        /// 判断该道具是否为消耗品，例如药水和卷轴。
        /// </summary>
        public bool IsConsumable()
        {
            // 组 14 为药水，包括生命、魔法和护盾药水。
            // 组 15 为卷轴。
            return Group == 14 || Group == 15;
        }

        /// <summary>
        /// 判断该道具是否为宝石，即组 14 和组 12 中的非消耗品。
        /// 宝石虽然位于消耗品分组中，但不应显示“右键使用”。
        /// </summary>
        public bool IsJewel()
        {
            // 组 14 的宝石包括：祝福 (13)、灵魂 (14)、生命 (16)、创造 (22)、守护 (31) 等。
            // 组 12 的宝石包括：混沌 (15) 等。
            if (Group == 14 && (Id == 13 || Id == 14 || Id == 16 || Id == 22 || Id == 31))
                return true;
            if (Group == 12 && Id == 15)
                return true;
            return false;
        }

        /// <summary>
        /// 判断该道具是否为强化宝石，即祝福、灵魂和生命宝石。
        /// </summary>
        public bool IsUpgradeJewel()
        {
            return Group == 14 && s_upgradeJewelIds.Contains(Id);
        }
    }
}
