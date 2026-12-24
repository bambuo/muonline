using Client.Main.Controls.UI.Game.Inventory;
using Client.Main.Controls.UI.Game.Common;

namespace Client.Main.Core.Utilities
{
    /// <summary>
    /// 根据 ZzzInfomation.cpp 中 Season 6 的 ItemValue() 逻辑计算道具价格。
    /// </summary>
    public static class ItemPriceCalculator
    {
        private const long MAX_PRICE = 3_000_000_000L;

        public enum PriceMode
        {
            Buy = 0,
            Sell = 1,
            Repair = 2
        }

        public static int CalculateBuyPrice(InventoryItem item)
        {
            if (item == null) return 0;
            return (int)CalculatePrice(item, PriceMode.Buy);
        }

        public static int CalculateSellPrice(InventoryItem item)
        {
            if (item == null) return 0;
            return (int)CalculatePrice(item, PriceMode.Sell);
        }

        public static int CalculateRepairPrice(InventoryItem item, bool npcDiscount = true)
        {
            if (item == null) return 0;
            if (!IsRepairable(item)) return 0;
            return (int)CalculateRepairPriceInternal(item, npcDiscount);
        }

        /// <summary>
        /// 根据 ZzzInventory.cpp 中 RepairAllGold() 的 Season 6 禁止修理清单检查道具能否修理。
        /// </summary>
        public static bool IsRepairable(InventoryItem item)
        {
            if (item == null) return false;

            var def = item.Definition;
            if (def == null) return false;

            bool isStaff = def.Group == 5;

            // 没有耐久度的道具不能修理。
            // 法杖使用 MagicDurability，其他道具使用 BaseDurability。
            int maxDur = isStaff ? def.MagicDurability : def.BaseDurability;
            if (maxDur == 0) return false;

            byte group = (byte)def.Group;
            short id = (short)def.Id;

            // 组 13 为辅助道具、宠物和杂项；除黑暗之马和黑暗之鸦外，大多禁止修理。
            if (group == 13)
            {
                // 黑暗之马 (4)、黑暗之鸦 (5)、芬里尔号角 (37) 可以修理。
                if (id == 4 || id == 5) return true;
                // 组 13 的其他道具均禁止修理。
                return false;
            }

            // 组 14 为药水和卷轴，全部禁止修理。
            if (group == 14) return false;

            // 弩箭和箭矢。
            if (group == 4 && (id == 7 || id == 15)) return false;

            // 宝珠，组 12，ID 大致为 7-11，需要精确映射。
            // 简化处理：禁止组 12、ID 7-20，包括宝珠和其他部分禁修道具。
            if (group == 12 && id >= 7 && id <= 20) return false;

            // 翅膀 130-135，赛季道具。
            if (group == 12 && id >= 130 && id <= 135) return false;

            // 不在禁修清单中的道具均可修理。
            return true;
        }

        /// <summary>
        /// 使用 ZzzInventory.cpp 中 Season 6 的公式计算修理价格。
        /// </summary>
        private static long CalculateRepairPriceInternal(InventoryItem item, bool npcDiscount)
        {
            var def = item.Definition;
            if (def == null) return 0;

            bool isStaff = def.Group == 5;

            // 计算计入强化等级、卓越和远古加成后的实际最大耐久度。
            int maxDur = ItemUiHelper.CalculateMaxDurability(def, item.Details, isStaff);
            if (maxDur == 0) return 0;

            const long maximumBasePrice = 400_000_000;
            byte group = (byte)def.Group;
            short id = (short)def.Id;

            // 检查是否为可培养宠物，即黑暗之马和黑暗之鸦。
            bool isPet = (group == 13 && (id == 4 || id == 5 || id == 37));

            // 计算基础价格，即购买价格。
            var basePrice = Math.Min(CalculatePrice(item, PriceMode.Buy) / (isPet ? 1 : 3), maximumBasePrice);
            basePrice = RoundPrice(basePrice);

            // Season 6 公式：3.5 * sqrt(basePrice) * sqrt(sqrt(basePrice)) * missingDurabilityRatio + 1。
            float squareRootOfBasePrice = (float)Math.Sqrt(basePrice);
            float squareRootOfSquareRoot = (float)Math.Sqrt(squareRootOfBasePrice);
            float missingDurability = 1.0f - ((float)item.Durability / maxDur);
            float repairPrice = (3.5f * squareRootOfBasePrice * squareRootOfSquareRoot * missingDurability) + 1.0f;

            // 耐久度为 0 的损坏道具惩罚。
            if (item.Durability <= 0)
            {
                if (isPet)
                    repairPrice *= 2.0f;  // DestroyedPetPenalty
                else
                    repairPrice *= 1.4f;  // DestroyedItemPenalty
            }

            // 非 NPC 折扣模式下的费用为 2.5 倍。
            if (!npcDiscount)
            {
                repairPrice *= 2.5f;
            }

            return RoundPrice((long)repairPrice);
        }

        private static long RoundPrice(long price)
        {
            if (price >= 1000)
                return price / 100 * 100;
            else if (price >= 100)
                return price / 10 * 10;
            return price;
        }

        private static long CalculatePrice(InventoryItem item, PriceMode mode)
        {
            var def = item.Definition;
            var details = item.Details;
            int currentDur = item.Durability;
            int maxDur = def?.BaseDurability ?? 0;

            if (def == null) return 0;

            byte group = (byte)def.Group;
            short id = (short)def.Id;
            int level = details.Level;

            // 统计卓越属性数量，即 excByte & 0x3F 中每个置位。
            int excellentCount = 0;
            if (item.RawData != null && item.RawData.Length > 3)
            {
                byte excByte = item.RawData[3];
                excellentCount = CountBits((byte)(excByte & 0x3F));
            }

            long gold;

            // 1）如果 ItemAttribute::iZen != 0，即 BMD 中定义了金币价格。
            if (def.Money > 0)
            {
                gold = def.Money;
                if (mode != PriceMode.Buy)
                    gold /= 3;
                return FinalRounding(gold, mode);
            }

            // 2）计算 Level2 = DropLevel + upgradeLevel*3。
            // OpenMU 使用：dropLevel = definition.DropLevel + (item.Level * 3)。
            // 这与原公式一致，其中 Level 指 DropLevel，而非 RequiredLevel。
            int upgradeLevel = details.Level; // +0 to +15
            int level2 = def.DropLevel + upgradeLevel * 3;

            // 道具存在任意卓越标志时加 25。
            if (details.IsExcellent)
                level2 += 25;

            // 3）固定价格，需在 ItemValue 之前检查，以匹配原版代码。
            // 在原版 C++ 中，宝石价格会在检查 p->Value 之前设置。
            if (TryGetHardcodedPrice(group, id, level, currentDur, maxDur, out long hardcoded))
            {
                gold = hardcoded;
                // 出售模式的固定价格；修理价格使用独立方法计算。
                if (mode == PriceMode.Sell)
                {
                    gold /= 3;
                }

                // 对特定道具跳过耐久度修正。
                if (mode == PriceMode.Sell && !SkipDurabilityCorrection(group, id))
                {
                    gold = ApplyDurabilityCorrection(gold, currentDur, maxDur);
                }

                return FinalRounding(gold, mode);
            }

            // 4）p->Value 分支，处理普通药水和其他带 ItemValue 的道具。
            // 先检查普通药水，它们使用专用公式。
            if (def.ItemValue > 0 && IsRegularPotion(group, id))
            {
                gold = def.ItemValue * def.ItemValue * 10 / 12;

                // 大生命药水和大魔法药水的覆盖价格。
                if (IsLargePotion(group, id))
                {
                    gold = 1500 * (level + 1);
                    if (maxDur > 0)
                        gold *= currentDur;
                    return gold; // Skip normal potion processing
                }

                // 适用于 ITEM_POTION 到 ITEM_ANTIDOTE 类型。
                if (group >= 14 && group <= 14) // ITEM_POTION group
                {
                    if (level > 0)
                        gold *= (long)Math.Pow(2, level);

                    if (maxDur > 0)
                        gold = gold / 10 * 10 * currentDur / maxDur;

                    if (mode != PriceMode.Buy)
                    {
                        gold /= 3;
                        gold = gold / 10 * 10;
                    }
                    return gold;
                }
            }

            // 5）对非药水道具执行通用 ItemValue 检查。
            // 放在固定价格之后，避免覆盖宝石价格。
            if (def.ItemValue > 0)
            {
                gold = def.ItemValue;
                if (mode != PriceMode.Buy)
                    gold /= 3;
                return FinalRounding(gold, mode);
            }

            // 6）特殊翅膀、披风和杂项，包括 Type==12/13/15 及排除项。
            if (IsSpecialWingOrCape(group, id))
            {
                gold = 100 + (long)Math.Pow(level2, 3);

                // 为 AT_LIFE_REGENERATION 属性累加费用；当前数据结构尚未实现。
                // 对每个属性执行 gold += gold * SpecialValue。

                // 应用出售价格除法；修理有独立方法。
                if (mode == PriceMode.Sell)
                {
                    gold /= 3;
                }

                return FinalRounding(gold, mode);
            }

            // 6）默认装备公式。
            // 强化等级大于等于 5 时额外提升 Level2。
            if (upgradeLevel >= 5)
            {
                int[] boosts = [ 0, 0, 0, 0, 0, 4, 10, 25, 45, 65, 95, 135, 185, 245, 305, 365 ];
                if (upgradeLevel < boosts.Length)
                    level2 += boosts[upgradeLevel];
            }

            // 检查是否为旧版翅膀或披风，它们使用专用公式。
            if (IsOldWingOrCape(group, id))
            {
                gold = 40_000_000L + (40 + level2) * (long)level2 * level2 * 11;
            }
            else
            {
                gold = 100L + (40 + level2) * (long)level2 * level2 / 8;
            }

            // Type 为 0..6 且不是 TwoHanded 时乘以 0.8。
            if (group >= 0 && group <= 6 && !def.TwoHanded)
                gold = gold * 80 / 100;

            // 应用属性修正。
            gold = ApplyOptionModifiers(gold, details, excellentCount);

            // 限制上限。
            gold = Math.Min(gold, MAX_PRICE);

            // 出售时除以 3；修理现在使用独立方法。
            if (mode == PriceMode.Sell)
            {
                gold /= 3;
            }

            // 除法后的固定价格，例如芬里尔部件；此处会覆盖之前结果。

            // 耐久度修正，仅对 goldType==1 即出售模式生效，并存在例外。
            if (mode == PriceMode.Sell && !SkipDurabilityCorrection(group, id))
            {
                gold = ApplyDurabilityCorrection(gold, currentDur, maxDur);
            }

            // 最终取整。
            return FinalRounding(gold, mode);
        }

        private static bool TryGetHardcodedPrice(byte group, short id, int level, int currentDur, int maxDur, out long price)
        {
            price = 0;
            int dur = currentDur;

            switch (group, id)
            {
                // 弩箭，组 4、ID 7。
                case (4, 7):
                    int[] boltPrices = [ 100, 1400, 2200, 3000 ];
                    if (level < boltPrices.Length && maxDur > 0)
                        price = (long)boltPrices[level] * currentDur / maxDur;
                    else
                        price = 100;
                    return true;

                // 箭矢，组 4、ID 15。
                case (4, 15):
                    int[] arrowPrices = [ 70, 1200, 2000, 2800 ];
                    if (level < arrowPrices.Length && maxDur > 0)
                        price = (long)arrowPrices[level] * currentDur / maxDur;
                    else
                        price = 70;
                    return true;

                // 宝石。
                case (14, 13): price = 9_000_000; return true;     // Jewel of Bless
                case (14, 14): price = 6_000_000; return true;     // Jewel of Soul
                case (12, 15): price = 810_000; return true;       // Jewel of Chaos
                case (14, 16): price = 45_000_000; return true;    // Jewel of Life
                case (14, 22): price = 36_000_000; return true;    // Jewel of Creation
                case (14, 31): price = 60_000_000; return true;    // Jewel of Guardian

                // 药水 +141/+142/+143/+144。
                case (14, 141): price = 224_000 * 3; return true;
                case (14, 142): price = 182_000 * 3; return true;
                case (14, 143): price = 157_000 * 3; return true;
                case (14, 144): price = 121_000 * 3; return true;

                // 洛克之羽。
                case (13, 14):
                    price = level == 0 ? 180_000 : 7_500_000;
                    return true;

                // 恐龙坐骑号角，仅基础价格，属性尚未实现。
                case (13, 3):
                    price = 960_000;
                    // 每条 AT_DAMAGE_ABSORB、AT_IMPROVE_AG_MAX 或 AT_IMPROVE_ATTACK_SPEED 属性加 300,000。
                    return true;

                // 果实。
                case (13, 15): price = 33_000_000; return true;

                // 大天使卷轴和血骨，等级 1 到 8。
                case (13, 16):
                case (13, 17):
                    int[] scrollPrices = [ 0, 10_000, 50_000, 100_000, 300_000, 500_000, 800_000, 1_000_000, 1_200_000 ];
                    if (level > 0 && level < scrollPrices.Length)
                        price = scrollPrices[level];
                    return true;

                // 隐身斗篷。
                case (13, 18):  // Correct ID mapping
                    if (level == 1)
                        price = 150_000;
                    else
                        price = 600_000 + (60_000 * (level - 1));
                    return true;

                // 失落地图。
                case (14, 28): price = 600_000; return true;

                // 昆顿印记。
                case (14, 29): price = (long)dur * 30_000; return true;

                // 可疑的纸片。
                case (14, 101): price = (long)dur * 30_000; return true;

                // 加隆的命令书。
                case (14, 102): price = (long)dur * 30_000; return true;

                // Secromicon 碎片，第 1 到第 6 个。
                case (14, 103): // First
                case (14, 104): // Second
                case (14, 105): // Third
                case (14, 106): // Fourth
                case (14, 107): // Fifth
                case (14, 108): // Sixth
                case (14, 109): // Complete
                    price = (long)dur * 30_000;
                    return true;


                // 恶魔之眼。
                case (14, 17):
                    int[] eyePrices = [ 30_000, 10_000, 50_000, 100_000, 300_000, 500_000, 800_000, 1_000_000 ];
                    if (level < eyePrices.Length)
                        price = eyePrices[level];
                    return true;

                // 恶魔之钥。
                case (14, 18):
                    int[] keyPrices = [ 30_000, 15_000, 75_000, 150_000, 450_000, 750_000, 1_200_000, 1_500_000 ];
                    if (level < keyPrices.Length)
                        price = keyPrices[level];
                    return true;

                // 恶魔邀请函。
                case (14, 19):  // Correct ID
                    if (level == 1)
                        price = 60_000;
                    else if (level == 2)
                        price = 84_000;
                    else if (level > 2)
                        price = (level - 1) * 60_000;
                    return true;

                // 旧卷轴、幻术魔法师契约和血之卷轴。
                case (13, 49): // Old Scroll
                case (13, 50): // Illusion Sorcerer Covenant
                case (13, 51): // Scroll of Blood
                    if (level == 1)
                        price = 500_000;
                    else if (level >= 2 && level <= 6)
                        price = (level + 1) * 200_000;
                    return true;

                // 秃鹫之炎和秃鹫之羽。
                case (13, 52): price = 3_000_000; return true;
                case (13, 53): price = 3_000_000; return true;

                // 守卫铠甲。
                case (13, 29): price = 5_000; return true;

                // 圣诞星和爆竹。
                case (14, 51): price = 200_000; return true;  // Christmas Star
                case (14, 63): price = 200_000; return true;  // Firecracker

                // 樱花道具。
                case (14, 85): price = 300L * dur; return true;  // Wine
                case (14, 86): price = 300L * dur; return true;  // Rice Cake
                case (14, 87): price = 300L * dur; return true;  // Flower Petal
                case (14, 90): price = 300L * dur; return true;  // Golden Branch

                // 城镇传送门。
                case (14, 10): price = 750; return true;

                // 攻城药水。
                case (14, 62):
                    price = level == 0 ? 900_000L * dur : 450_000L * dur;
                    return true;

                // 辅助道具 +7。
                case (13, 7):
                    price = level == 0 ? 1_500_000 : 1_200_000;
                    return true;

                // 生命之石。
                case (13, 11):
                    price = level == 0 ? 100_000 : 2_400_000;
                    return true;

                // 护盾药水，小、中、大型。
                case (14, 35): price = 2_000L * dur; return true;
                case (14, 36): price = 4_000L * dur; return true;
                case (14, 37): price = 6_000L * dur; return true;

                // 复合药水，小、中、大型。
                case (14, 38): price = 2_500L * dur; return true;
                case (14, 39): price = 5_000L * dur; return true;
                case (14, 40): price = 7_500L * dur; return true;

                // 药水 +100。
                case (14, 100): price = 100L * 3 * dur; return true;

                // 爱的解药。
                case (14, 20): price = 900; return true;

                // 瑞纳。
                case (14, 21):
                    price = (level == 3) ? dur * 3_900 : 9_000;
                    return true;

                // 麦酒。
                case (14, 9): price = 750; return true;

                // 守护精灵。
                case (13, 31):
                    price = (level == 0) ? 30_000_000 : (level == 1) ? 15_000_000 : 0;
                    return true;

                // 魔法师之戒。
                case (13, 20):
                    price = (level == 0) ? 30_000 : 0;
                    return true;

                // 秘密宝石。
                case (12, 26):
                    price = (level == 0) ? 60_000 : 0;
                    return true;

                // 芬里尔部件。
                case (13, 32): price = 150 * dur; return true;       // Splinter of Armor
                case (13, 33): price = 300 * dur; return true;       // Bless of Guardian
                case (13, 34): price = 3_000 * dur; return true;     // Claw of Beast
                case (13, 35): price = 30_000; return true;          // Fragment of Horn
                case (13, 36): price = 90_000; return true;          // Broken Horn
                case (13, 37): price = 150_000; return true;         // Horn of Fenrir

                // 万圣节道具。
                case (14, 45):
                case (14, 46):
                case (14, 47):
                case (14, 48):
                case (14, 49):
                case (14, 50):
                    price = 150L * dur;
                    return true;

                // 辅助道具 71-75。
                case (13, 71):
                case (13, 72):
                case (13, 73):
                case (13, 74):
                case (13, 75):
                    price = 2_000_000;
                    return true;

                // 固定 1,000 金币的道具。
                case (14, 112):
                case (14, 113):
                case (14, 121):
                case (14, 122):
                case (14, 123):
                case (14, 124):
                case (13, 80):  // Pet Panda
                case (13, 81):  // Panda Ring
                // case (13, 32):  // 恶魔
                // case (13, 33):  // 守护精灵
                case (13, 109):
                case (13, 110):
                case (13, 111):
                case (13, 112):
                case (13, 113):
                case (13, 114):
                case (13, 115):
                    price = 1_000;
                    return true;

                // 骷髅戒指与宠物。
                case (13, 38):
                case (13, 9):
                    price = 2_000;
                    return true;

                // 翅膀 130-135。
                case (12, 130):
                case (12, 131):
                case (12, 132):
                case (12, 133):
                case (12, 134):
                case (12, 135):
                    price = 80;
                    return true;
            }

            return false;
        }

        private static bool IsRegularPotion(byte group, short id)
        {
            // 使用 p->Value 公式的普通药水。
            return group == 14 && id >= 0 && id <= 9;
        }

        private static bool IsLargePotion(byte group, short id)
        {
            // 大生命药水 (14,2) 或大魔法药水 (14,5)。
            return group == 14 && (id == 2 || id == 5);
        }

        private static bool IsSpecialWingOrCape(byte group, short id)
        {
            // (Type==12 && ip->Type > ITEM_WINGS_OF_DARKNESS，且不属于 Wing of Storm..Dimension，也不等于 Cape of Overrule)。
            // || Type==13 || Type==15。
            // 该逻辑较复杂，当前为简化版本。
            if (group == 13 || group == 15)
                return true;

            // Type 12 的特殊情况。
            if (group == 12 && id > 6 && !IsOldWingOrCape(group, id))
                return true;

            return false;
        }

        private static bool IsOldWingOrCape(byte group, short id)
        {
            // 翅膀小于等于 Wings of Darkness（0-6）、领主披风、Wings of Storm..Dimension 以及 Cape of Overrule。
            // 使用 4000 万基础价格公式的特定翅膀 ID。
            if (group == 12)
            {
                // 精灵、天堂、撒旦、战士、毁灭、Spirits 和 Darkness 翅膀。
                if (id >= 0 && id <= 6)
                    return true;

                // 领主披风。
                if (id == 30)
                    return true;

                // Wings of Storm..Dimension，编号 36-43。
                if (id >= 36 && id <= 43)
                    return true;

                // Cape of Overrule。
                if (id == 50)
                    return true;

                // Cape of Fighter/Emperor，编号 49 和未知编号。
                if (id == 49)
                    return true;
            }

            return false;
        }

        private static long ApplyOptionModifiers(long gold, ItemDatabase.ItemDetails details, int excellentCount)
        {
            // 修复：按照 OpenMU 实现中的正确顺序应用属性。

            // 1. 技能属性，+150%。
            // 注意：OpenMU 会排除部分“无价值”技能，即 ForceWave=66、Explosion=223、Requiem=224、Pollution=225，
            // 但当前结构无法访问技能 ID，因此所有技能统一加 150%。
            if (details.HasSkill)
            {
                gold += (long)(gold * 1.5);
            }

            // 2. 幸运，+25%。
            if (details.HasLuck)
            {
                gold += gold * 25 / 100;
            }

            // 3. 蓝色属性等级，例如格挡、追加伤害等。
            // OpenMU 公式：等级 1 为 +60%，其他等级为 +70% * 2^(level-1)。
            int optionLevel = details.OptionLevel;
            switch (optionLevel)
            {
                case 0:
                    break;
                case 1:
                    gold += (long)(gold * 0.6);
                    break;
                default:
                    gold += (long)(gold * 0.7 * Math.Pow(2, optionLevel - 1));
                    break;
            }

            // 4. 翅膀属性，每项 +25%；当前结构无法获取。
            // TODO：结构可用后增加翅膀属性统计。

            // 5. 卓越属性，每项翻倍。
            for (int i = 0; i < excellentCount; i++)
            {
                gold += gold; // Double for each excellent option
            }

            // 6. 守护属性，+16%；当前结构无法获取。
            // TODO：结构可用后增加守护属性检查。

            return gold;
        }

        private static int CountBits(byte value)
        {
            int count = 0;
            while (value != 0)
            {
                count++;
                value &= (byte)(value - 1); // Clear the lowest set bit
            }
            return count;
        }

        private static bool SkipDurabilityCorrection(byte group, short id)
        {
            // 跳过耐久度修正的道具，会直接进入 EXIT_CALCULATE。
            // 包括变形戒指、魔法师之戒、守卫铠甲、弩箭、箭矢，
            // 所有大于等于 ITEM_POTION 的类型、宝珠、任务道具等。

            // 组 13，杂项、宠物和活动道具。
            if (group == 13)
                return true;

            // 组 14，药水和卷轴。
            if (group == 14)
                return true;

            // 特定道具。
            if (group == 4 && (id == 7 || id == 15)) // Bolt, Arrows
                return true;

            // 翅膀 130-135。
            if (group == 12 && id >= 130 && id <= 135)
                return true;

            return false;
        }

        private static long ApplyDurabilityCorrection(long gold, int currentDur, int maxDur)
        {
            // Gold -= Gold*0.6*(1 - Durability/maxDur)。
            if (maxDur > 0)
            {
                double durRatio = (double)currentDur / maxDur;
                double correction = gold * 0.6 * (1.0 - durRatio);
                gold -= (long)correction;
            }

            return Math.Max(0, gold);
        }

        private static long FinalRounding(long gold, PriceMode mode)
        {
            // 最终取整：大于等于 1000 时按 /100*100，大于等于 100 时按 /10*10。
            if (gold >= 1000)
                return gold / 100 * 100;
            else if (gold >= 100)
                return gold / 10 * 10;

            return Math.Max(0, Math.Min(gold, int.MaxValue));
        }
    }
}
