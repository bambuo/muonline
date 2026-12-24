using System;
using MUnique.OpenMU.Network.Packets; // For CharacterClassNumber

namespace Client.Main.Models
{
    /// <summary>
    /// 根据字节数组数据表示翅膀外观。
    /// 翅膀由等级（1、2、3）以及该等级内的类型共同确定。
    /// </summary>
    public readonly struct WingAppearance
    {
        /// <summary>
        /// 初始化 <see cref="WingAppearance"/> 结构的新实例。
        /// </summary>
        /// <param name="level">翅膀等级（1、2、3）；未装备翅膀时为 0。</param>
        /// <param name="type">翅膀在其等级内的类型。</param>
        public WingAppearance(byte level, byte type)
        {
            this.Level = level;
            this.Type = type;
        }
        public WingAppearance(byte level, byte type, short itemIndex)
        {
            this.Level = level;
            this.Type = type;
            this.ItemIndex = itemIndex;
        }

        public short ItemIndex { get; } = -1;

        /// <summary>
        /// 获取翅膀等级（1、2 或 3）。值为 0 表示未装备翅膀。
        /// </summary>
        public byte Level { get; }

        /// <summary>
        /// 获取翅膀在其等级内的类型。
        /// </summary>
        public byte Type { get; }

        /// <summary>
        /// 获取角色是否装备了任意翅膀。
        /// </summary>
        public bool HasWings => this.Level > 0 || this.ItemIndex >= 0;
    }

    /// <summary>
    /// 定义外观数据的格式。
    /// </summary>
    public enum AppearanceFormat
    {
        /// <summary>
        /// 未知或空格式。
        /// </summary>
        Unknown = 0,

        /// <summary>
        /// 标准 18 字节外观格式，用于视野和生成数据包。
        /// 字节 0 的第 4-7 位保存职业，道具索引采用复杂的位压缩表示。
        /// </summary>
        Standard18Byte = 18,

        /// <summary>
        /// 扩展 25 字节装备格式，用于 SourceMain5.2 的 CharacterList Extended。
        /// 每个装备槽位占 3 字节，不内嵌职业信息。
        /// 结构：RightHand(3) + LeftHand(3) + Helm(3) + Armor(3) + Pants(3) + Gloves(3) + Boots(3) + Wings(2) + Helper(2)。
        /// </summary>
        Extended25Byte = 25,

        /// <summary>
        /// 扩展 27 字节外观格式，用于部分 CharacterListExtended 数据包。
        /// 与 25 字节格式类似，但额外增加 2 字节用于扩展标志。
        /// </summary>
        Extended27Byte = 27
    }

    /// <summary>
    /// 表示解析后的角色外观数据，包括已装备道具、翅膀和宠物。
    /// 同时支持标准 18 字节格式（Appearance.md）以及扩展 25/27 字节格式，
    /// 后者用于 SourceMain5.2 的 CharacterList Extended 数据包。
    /// </summary>
    public readonly struct AppearanceData
    {
        private readonly ReadOnlyMemory<byte> _rawData;

        /// <summary>
        /// 初始化 <see cref="AppearanceData"/> 结构的新实例。
        /// </summary>
        /// <param name="rawData">包含外观数据的原始字节数组。</param>
        public AppearanceData(ReadOnlyMemory<byte> rawData)
        {
            _rawData = rawData;
        }

        /// <summary>
        /// 获取原始外观数据。
        /// </summary>
        public ReadOnlySpan<byte> RawData => _rawData.Span;

        /// <summary>
        /// 获取检测到的外观数据格式。
        /// </summary>
        public AppearanceFormat Format
        {
            get
            {
                if (_rawData.IsEmpty || _rawData.Length == 0) return AppearanceFormat.Unknown;
                if (_rawData.Length >= 27) return AppearanceFormat.Extended27Byte;
                if (_rawData.Length >= 25) return AppearanceFormat.Extended25Byte;
                if (_rawData.Length >= 18) return AppearanceFormat.Standard18Byte;
                return AppearanceFormat.Unknown;
            }
        }

        /// <summary>
        /// 获取当前是否为扩展 25 或 27 字节格式。
        /// </summary>
        public bool IsExtendedFormat => Format == AppearanceFormat.Extended25Byte || Format == AppearanceFormat.Extended27Byte;

        // ------------------------------------------------------------------
        // 扩展格式解析辅助方法（SourceMain5.2 的 25/27 字节格式）。
        // 每个装备槽位的结构（3 字节）：
        // 字节 0：低 4 位为道具编号高半字节，高 4 位为道具组。
        // 字节 1：道具编号低字节。
        // 字节 2：第 2 位为远古，第 3 位为卓越，第 4-7 位为发光等级。
        // ------------------------------------------------------------------

        private const byte HelperItemGroup = 13;
        private const short HelperDinorantNumber = 3;
        private const short HelperDarkHorseNumber = 4;
        private const short HelperFenrirNumber = 37;
        private const short MaxItemIndex = 512;

        private static (short Index, byte Group, byte Level, bool Excellent, bool Ancient) ParseExtendedSlot(ReadOnlySpan<byte> data, int offset)
        {
            if (data.Length < offset + 3)
                return (-1, 0xFF, 0, false, false);

            byte b0 = data[offset];
            byte b1 = data[offset + 1];
            byte b2 = data[offset + 2];

            // 检查空槽位（0xFF 标记）。
            if (b0 == 0xFF && b1 == 0xFF)
                return (-1, 0xFF, 0, false, false);

            // SourceMain5.2 源码：MAKEWORD(Equipment[offset + 1], Equipment[offset] & 0x0F)。
            // => 道具编号 = 低字节 (b1) + b0 的高半字节。
            short itemNumber = (short)(b1 | ((b0 & 0x0F) << 8));
            byte group = (byte)((b0 >> 4) & 0x0F);

            // 从字节 2 解析标志。
            bool ancient = (b2 & 0x04) != 0;     // Bit 2
            bool excellent = (b2 & 0x08) != 0;   // Bit 3
            byte glowLevel = (byte)((b2 >> 4) & 0x0F); // Bits 4-7

            // SourceMain5.2 会调用 LevelConvert(glowLevel)，只有 0..7 是有效值，
            // 大于 7 的值按等级 0 处理。
            byte convertedLevel = ConvertGlowToItemLevel(glowLevel);

            return (itemNumber, group, convertedLevel, excellent, ancient);
        }

        private static (short Index, byte Group) ParseExtendedWings(ReadOnlySpan<byte> data, int offset)
        {
            if (data.Length < offset + 2)
                return (-1, 0xFF);

            byte b0 = data[offset];
            byte b1 = data[offset + 1];

            if (b0 == 0xFF && b1 == 0xFF)
                return (-1, 0xFF);

            // SourceMain5.2 中翅膀使用不同的 2 字节打包方式：
            // 编号 = Equipment[offset + 1] + ((Equipment[offset] & 0x0F) << 4)。
            // 道具组：(b0 >> 4) & 0x0F。
            short itemNumber = (short)(b1 + ((b0 & 0x0F) << 4));
            byte group = (byte)((b0 >> 4) & 0x0F);

            return (itemNumber, group);
        }

        private static (short ItemNumber, byte Group, byte Variant) ParseExtendedHelper(ReadOnlySpan<byte> data, int offset)
        {
            if (data.Length < offset + 2)
                return (-1, 0xFF, 0);

            byte b0 = data[offset];
            byte b1 = data[offset + 1];
            if (b0 == 0xFF && b1 == 0xFF)
                return (-1, 0xFF, 0);

            // SourceMain5.2 源码：
            // 编号 = b1 + ((b0 & 0x0F) << 8)；
            // itemNumber = number & (MAX_ITEM_INDEX - 1)。
            short number = (short)(b1 | ((b0 & 0x0F) << 8));
            short itemNumber = (short)(number & (MaxItemIndex - 1));
            byte group = (byte)((b0 >> 4) & 0x0F);
            byte variant = (byte)((b0 & 0x0E) >> 1);
            return (itemNumber, group, variant);
        }

        // ------------------------------------------------------------------
        // 标准 18 字节格式解析辅助方法。
        // ------------------------------------------------------------------

        /// <summary>
        /// 获取打包在字节 6-8 中的 24 位组合发光等级索引，仅适用于 18 字节格式。
        /// </summary>
        private int LevelIndex18 => !IsExtendedFormat && RawData.Length >= 9
            ? (RawData[6] << 16) | (RawData[7] << 8) | RawData[8]
            : 0;

        /// <summary>
        /// 将 3 位发光等级（0-7）转换为实际道具等级。
        /// </summary>
        private static byte ConvertGlowToItemLevel(byte glow)
        {
            return glow switch
            {
                0 => 0,
                1 => 3,
                2 => 5,
                3 => 7,
                4 => 9,
                5 => 11,
                6 => 13,
                7 => 15,
                _ => 0
            };
        }

        /// <summary>
        /// 获取指定槽位索引对应的道具等级，仅适用于 18 字节格式。
        /// </summary>
        private byte GetItemLevel18(int slotIndex)
        {
            if (IsExtendedFormat || RawData.Length < 9)
                return 0;

            byte glow = (byte)((LevelIndex18 >> (slotIndex * 3)) & 0x7);
            return ConvertGlowToItemLevel(glow);
        }

        // ------------------------------------------------------------------
        // 角色职业，仅适用于 18 字节格式。
        // 扩展格式中的职业来自数据包的显式字段。
        // ------------------------------------------------------------------

        /// <summary>
        /// 从外观数据中获取角色职业。
        /// 仅适用于 18 字节格式，此时职业位于字节 0 的第 4-7 位。
        /// 扩展格式应使用 CharacterList 数据包中的显式职业字段。
        /// </summary>
        public CharacterClassNumber CharacterClass
        {
            get
            {
                if (RawData.Length == 0) return CharacterClassNumber.DarkWizard;

                if (IsExtendedFormat)
                {
                    // 扩展格式不包含职业信息，因此返回默认值。
                    // 职业应从数据包的显式字段获取。
                    return CharacterClassNumber.DarkWizard;
                }

                // 18 字节格式：职业位于字节 0 的第 4-7 位。
                return (CharacterClassNumber)((RawData[0] >> 4) & 0xF);
            }
        }

        /// <summary>
        /// 获取角色姿态，仅适用于 18 字节格式，位于字节 0 的第 0-3 位。
        /// </summary>
        public byte CharacterPose => !IsExtendedFormat && RawData.Length > 0
            ? (byte)(RawData[0] & 0xF)
            : (byte)0;

        // ------------------------------------------------------------------
        // 武器索引。
        // ------------------------------------------------------------------

        /// <summary>
        /// 获取左手（武器 1）道具索引。
        /// </summary>
        public byte LeftHandItemIndex
        {
            get
            {
                if (IsExtendedFormat)
                {
                    // 扩展格式：左手位于偏移 3-5。
                    var slot = ParseExtendedSlot(RawData, 3);
                    return slot.Index < 0 ? (byte)0xFF : unchecked((byte)slot.Index);
                }
                // 18 字节格式：字节 1。
                return RawData.Length > 1 ? RawData[1] : (byte)0xFF;
            }
        }

        /// <summary>
        /// 获取左手（武器 1）道具编号。
        /// </summary>
        public short LeftHandItemNumber
        {
            get
            {
                if (IsExtendedFormat)
                {
                    return ParseExtendedSlot(RawData, 3).Index;
                }

                return RawData.Length > 1 ? RawData[1] : (short)0xFF;
            }
        }

        /// <summary>
        /// 获取右手（武器 2）道具索引。
        /// </summary>
        public byte RightHandItemIndex
        {
            get
            {
                if (IsExtendedFormat)
                {
                    // 扩展格式：右手位于偏移 0-2。
                    var slot = ParseExtendedSlot(RawData, 0);
                    return slot.Index < 0 ? (byte)0xFF : unchecked((byte)slot.Index);
                }
                // 18 字节格式：字节 2。
                return RawData.Length > 2 ? RawData[2] : (byte)0xFF;
            }
        }

        /// <summary>
        /// 获取右手（武器 2）道具编号。
        /// </summary>
        public short RightHandItemNumber
        {
            get
            {
                if (IsExtendedFormat)
                {
                    return ParseExtendedSlot(RawData, 0).Index;
                }

                return RawData.Length > 2 ? RawData[2] : (short)0xFF;
            }
        }

        /// <summary>
        /// 获取左手道具组。
        /// </summary>
        public byte LeftHandItemGroup
        {
            get
            {
                if (IsExtendedFormat)
                {
                    var slot = ParseExtendedSlot(RawData, 3);
                    return slot.Group;
                }
                // 18 字节格式：字节 12 的第 5-7 位。
                return RawData.Length > 12 ? (byte)((RawData[12] >> 5) & 0x7) : (byte)0x7;
            }
        }

        /// <summary>
        /// 获取右手道具组。
        /// </summary>
        public byte RightHandItemGroup
        {
            get
            {
                if (IsExtendedFormat)
                {
                    var slot = ParseExtendedSlot(RawData, 0);
                    return slot.Group;
                }
                // 18 字节格式：字节 13 的第 5-7 位。
                return RawData.Length > 13 ? (byte)((RawData[13] >> 5) & 0x7) : (byte)0x7;
            }
        }

        // ------------------------------------------------------------------
        // 防具索引（头盔、铠甲、护腿、手套、靴子）。
        // ------------------------------------------------------------------

        /// <summary>
        /// 获取头盔道具索引。
        /// </summary>
        public short HelmItemIndex
        {
            get
            {
                if (IsExtendedFormat)
                {
                    // 扩展格式：头盔位于偏移 6-8。
                    var slot = ParseExtendedSlot(RawData, 6);
                    return slot.Index;
                }
                // 18 字节格式。
                if (RawData.Length < 14) return 0xFF;
                byte lower4 = (byte)((RawData[3] >> 4) & 0xF);
                byte bit5 = (byte)((RawData[9] >> 7) & 0x1);
                byte upper4 = (byte)(RawData[13] & 0xF);
                return (short)(lower4 | (bit5 << 4) | (upper4 << 5));
            }
        }

        /// <summary>
        /// 获取铠甲道具索引。
        /// </summary>
        public short ArmorItemIndex
        {
            get
            {
                if (IsExtendedFormat)
                {
                    // 扩展格式：铠甲位于偏移 9-11。
                    var slot = ParseExtendedSlot(RawData, 9);
                    return slot.Index;
                }
                // 18 字节格式。
                if (RawData.Length < 15) return 0xFF;
                byte lower4 = (byte)(RawData[3] & 0xF);
                byte bit5 = (byte)((RawData[9] >> 6) & 0x1);
                byte upper4 = (byte)((RawData[14] >> 4) & 0xF);
                return (short)(lower4 | (bit5 << 4) | (upper4 << 5));
            }
        }

        /// <summary>
        /// 获取护腿道具索引。
        /// </summary>
        public short PantsItemIndex
        {
            get
            {
                if (IsExtendedFormat)
                {
                    // 扩展格式：护腿位于偏移 12-14。
                    var slot = ParseExtendedSlot(RawData, 12);
                    return slot.Index;
                }
                // 18 字节格式。
                if (RawData.Length < 15) return 0xFF;
                byte lower4 = (byte)((RawData[4] >> 4) & 0xF);
                byte bit5 = (byte)((RawData[9] >> 5) & 0x1);
                byte upper4 = (byte)(RawData[14] & 0xF);
                return (short)(lower4 | (bit5 << 4) | (upper4 << 5));
            }
        }

        /// <summary>
        /// 获取手套道具索引。
        /// </summary>
        public short GlovesItemIndex
        {
            get
            {
                if (IsExtendedFormat)
                {
                    // 扩展格式：手套位于偏移 15-17。
                    var slot = ParseExtendedSlot(RawData, 15);
                    return slot.Index;
                }
                // 18 字节格式。
                if (RawData.Length < 16) return 0xFF;
                byte lower4 = (byte)(RawData[4] & 0xF);
                byte bit5 = (byte)((RawData[9] >> 4) & 0x1);
                byte upper4 = (byte)((RawData[15] >> 4) & 0xF);
                return (short)(lower4 | (bit5 << 4) | (upper4 << 5));
            }
        }

        /// <summary>
        /// 获取靴子道具索引。
        /// </summary>
        public short BootsItemIndex
        {
            get
            {
                if (IsExtendedFormat)
                {
                    // 扩展格式：靴子位于偏移 18-20。
                    var slot = ParseExtendedSlot(RawData, 18);
                    return slot.Index;
                }
                // 18 字节格式。
                if (RawData.Length < 16) return 0xFF;
                byte lower4 = (byte)((RawData[5] >> 4) & 0xF);
                byte bit5 = (byte)((RawData[9] >> 3) & 0x1);
                byte upper4 = (byte)(RawData[15] & 0xF);
                return (short)(lower4 | (bit5 << 4) | (upper4 << 5));
            }
        }

        // ------------------------------------------------------------------
        // 道具等级。
        // ------------------------------------------------------------------

        public byte LeftHandItemLevel
        {
            get
            {
                if (IsExtendedFormat)
                {
                    var slot = ParseExtendedSlot(RawData, 3);
                    return slot.Level;
                }
                return GetItemLevel18(0);
            }
        }

        public byte RightHandItemLevel
        {
            get
            {
                if (IsExtendedFormat)
                {
                    var slot = ParseExtendedSlot(RawData, 0);
                    return slot.Level;
                }
                return GetItemLevel18(1);
            }
        }

        public byte HelmItemLevel
        {
            get
            {
                if (IsExtendedFormat)
                {
                    var slot = ParseExtendedSlot(RawData, 6);
                    return slot.Level;
                }
                return GetItemLevel18(2);
            }
        }

        public byte ArmorItemLevel
        {
            get
            {
                if (IsExtendedFormat)
                {
                    var slot = ParseExtendedSlot(RawData, 9);
                    return slot.Level;
                }
                return GetItemLevel18(3);
            }
        }

        public byte PantsItemLevel
        {
            get
            {
                if (IsExtendedFormat)
                {
                    var slot = ParseExtendedSlot(RawData, 12);
                    return slot.Level;
                }
                return GetItemLevel18(4);
            }
        }

        public byte GlovesItemLevel
        {
            get
            {
                if (IsExtendedFormat)
                {
                    var slot = ParseExtendedSlot(RawData, 15);
                    return slot.Level;
                }
                return GetItemLevel18(5);
            }
        }

        public byte BootsItemLevel
        {
            get
            {
                if (IsExtendedFormat)
                {
                    var slot = ParseExtendedSlot(RawData, 18);
                    return slot.Level;
                }
                return GetItemLevel18(6);
            }
        }

        // ------------------------------------------------------------------
        // 卓越属性标志。
        // ------------------------------------------------------------------

        public bool HelmExcellent
        {
            get
            {
                if (IsExtendedFormat) return ParseExtendedSlot(RawData, 6).Excellent;
                return RawData.Length > 10 && ((RawData[10] >> 7) & 0x1) == 1;
            }
        }

        public bool ArmorExcellent
        {
            get
            {
                if (IsExtendedFormat) return ParseExtendedSlot(RawData, 9).Excellent;
                return RawData.Length > 10 && ((RawData[10] >> 6) & 0x1) == 1;
            }
        }

        public bool PantsExcellent
        {
            get
            {
                if (IsExtendedFormat) return ParseExtendedSlot(RawData, 12).Excellent;
                return RawData.Length > 10 && ((RawData[10] >> 5) & 0x1) == 1;
            }
        }

        public bool GlovesExcellent
        {
            get
            {
                if (IsExtendedFormat) return ParseExtendedSlot(RawData, 15).Excellent;
                return RawData.Length > 10 && ((RawData[10] >> 4) & 0x1) == 1;
            }
        }

        public bool BootsExcellent
        {
            get
            {
                if (IsExtendedFormat) return ParseExtendedSlot(RawData, 18).Excellent;
                return RawData.Length > 10 && ((RawData[10] >> 3) & 0x1) == 1;
            }
        }

        public bool LeftHandExcellent
        {
            get
            {
                if (IsExtendedFormat) return ParseExtendedSlot(RawData, 3).Excellent;
                return RawData.Length > 10 && ((RawData[10] >> 2) & 0x1) == 1;
            }
        }

        public bool RightHandExcellent
        {
            get
            {
                if (IsExtendedFormat) return ParseExtendedSlot(RawData, 0).Excellent;
                return RawData.Length > 10 && ((RawData[10] >> 1) & 0x1) == 1;
            }
        }

        // ------------------------------------------------------------------
        // 远古属性标志。
        // ------------------------------------------------------------------

        public bool HelmAncient
        {
            get
            {
                if (IsExtendedFormat) return ParseExtendedSlot(RawData, 6).Ancient;
                return RawData.Length > 11 && ((RawData[11] >> 7) & 0x1) == 1;
            }
        }

        public bool ArmorAncient
        {
            get
            {
                if (IsExtendedFormat) return ParseExtendedSlot(RawData, 9).Ancient;
                return RawData.Length > 11 && ((RawData[11] >> 6) & 0x1) == 1;
            }
        }

        public bool PantsAncient
        {
            get
            {
                if (IsExtendedFormat) return ParseExtendedSlot(RawData, 12).Ancient;
                return RawData.Length > 11 && ((RawData[11] >> 5) & 0x1) == 1;
            }
        }

        public bool GlovesAncient
        {
            get
            {
                if (IsExtendedFormat) return ParseExtendedSlot(RawData, 15).Ancient;
                return RawData.Length > 11 && ((RawData[11] >> 4) & 0x1) == 1;
            }
        }

        public bool BootsAncient
        {
            get
            {
                if (IsExtendedFormat) return ParseExtendedSlot(RawData, 18).Ancient;
                return RawData.Length > 11 && ((RawData[11] >> 3) & 0x1) == 1;
            }
        }

        public bool LeftHandAncient
        {
            get
            {
                if (IsExtendedFormat) return ParseExtendedSlot(RawData, 3).Ancient;
                return RawData.Length > 11 && ((RawData[11] >> 2) & 0x1) == 1;
            }
        }

        public bool RightHandAncient
        {
            get
            {
                if (IsExtendedFormat) return ParseExtendedSlot(RawData, 0).Ancient;
                return RawData.Length > 11 && ((RawData[11] >> 1) & 0x1) == 1;
            }
        }

        public bool FullAncientSet => !IsExtendedFormat && RawData.Length > 11 && (RawData[11] & 0x1) == 1;

        // ------------------------------------------------------------------
        // 翅膀、宠物和坐骑。
        // ------------------------------------------------------------------

        /// <summary>
        /// 获取角色的翅膀信息。
        /// </summary>
        public WingAppearance WingInfo
        {
            get
            {
                if (IsExtendedFormat)
                {
                    // 扩展格式：翅膀位于偏移 21-22。
                    var wing = ParseExtendedWings(RawData, 21);
                    if (wing.Index < 0)
                        return new WingAppearance(0, 0);

                    // 为保持兼容，将翅膀索引映射为等级和类型。
                    // 扩展格式中直接保存实际道具索引。
                    return new WingAppearance(1, 0, wing.Index);
                }

                // 18 字节格式。
                if (RawData.Length < 10)
                    return new WingAppearance(0, 0);

                byte wingLevelBits = (byte)((RawData[5] >> 2) & 0x3);
                byte wingType = (byte)(RawData[9] & 0x7);

                if (wingLevelBits == 0 || wingType == 0)
                    return new WingAppearance(0, 0);

                return new WingAppearance(wingLevelBits, wingType);
            }
        }

        /// <summary>
        /// 获取宠物或辅助道具的索引。
        /// </summary>
        public byte PetItemIndex
        {
            get
            {
                if (IsExtendedFormat)
                {
                    // 扩展格式：辅助道具位于偏移 23-24。
                    var helper = ParseExtendedHelper(RawData, 23);
                    return helper.ItemNumber < 0 ? (byte)0 : unchecked((byte)helper.ItemNumber);
                }
                // 18 字节格式：字节 16 的第 2-7 位。
                return RawData.Length > 16 ? (byte)((RawData[16] >> 2) & 0x3F) : (byte)0;
            }
        }

        public byte SmallWingItemIndex => !IsExtendedFormat && RawData.Length > 17 ? (byte)((RawData[17] >> 4) & 0xF) : (byte)0;

        public bool HasDinorant
        {
            get
            {
                if (IsExtendedFormat)
                {
                    var helper = ParseExtendedHelper(RawData, 23);
                    return helper.Group == HelperItemGroup && helper.ItemNumber == HelperDinorantNumber;
                }
                return RawData.Length > 10 && (RawData[10] & 0x1) == 1;
            }
        }

        public bool HasFenrir
        {
            get
            {
                if (IsExtendedFormat)
                {
                    var helper = ParseExtendedHelper(RawData, 23);
                    return helper.Group == HelperItemGroup && helper.ItemNumber == HelperFenrirNumber;
                }
                return RawData.Length > 12 && ((RawData[12] >> 2) & 0x1) == 1;
            }
        }

        public bool HasDarkHorse
        {
            get
            {
                if (IsExtendedFormat)
                {
                    var helper = ParseExtendedHelper(RawData, 23);
                    return helper.Group == HelperItemGroup && helper.ItemNumber == HelperDarkHorseNumber;
                }
                return RawData.Length > 12 && (RawData[12] & 0x1) == 1;
            }
        }

        public bool HasBlueFenrir
        {
            get
            {
                if (IsExtendedFormat)
                {
                    var helper = ParseExtendedHelper(RawData, 23);
                    return helper.Group == HelperItemGroup
                        && helper.ItemNumber == HelperFenrirNumber
                        && helper.Variant == 2;
                }

                return RawData.Length > 16 && ((RawData[16] >> 1) & 0x1) == 1;
            }
        }

        public bool HasBlackFenrir
        {
            get
            {
                if (IsExtendedFormat)
                {
                    var helper = ParseExtendedHelper(RawData, 23);
                    return helper.Group == HelperItemGroup
                        && helper.ItemNumber == HelperFenrirNumber
                        && helper.Variant == 1;
                }

                return RawData.Length > 16 && (RawData[16] & 0x1) == 1;
            }
        }

        public bool HasGoldFenrir
        {
            get
            {
                if (IsExtendedFormat)
                {
                    var helper = ParseExtendedHelper(RawData, 23);
                    return helper.Group == HelperItemGroup
                        && helper.ItemNumber == HelperFenrirNumber
                        && helper.Variant == 3;
                }

                return RawData.Length > 17 && (RawData[17] & 0x1) == 1;
            }
        }
    }
}
