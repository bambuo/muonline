// GodotClient/src/AppearanceDecoder.cs
// 将 Season 6 外观数据解析为各槽位的道具编号、分组、道具等级与卓越/远古标志，
// 以及翅膀和宠物/辅助道具标志。标准 18 字节数据使用 S6 位布局解析；
// 扩展 25/27 字节数据复用 Client.Core 中的 AppearanceData 解析器。

using System;
using System.IO;
using Client.Main.Models;

namespace MuGodotClient
{
    /// <summary>从外观数据解析出的各槽位道具信息。</summary>
    public readonly record struct DecodedAppearance(
        int CharacterClassNumber,
        int Helm, int Armor, int Pants, int Gloves, int Boots,
        int LeftHand, int RightHand)
    {
        public int LeftHandGroup { get; init; } = -1;
        public int RightHandGroup { get; init; } = -1;

        public byte HelmLevel { get; init; }
        public byte ArmorLevel { get; init; }
        public byte PantsLevel { get; init; }
        public byte GlovesLevel { get; init; }
        public byte BootsLevel { get; init; }
        public byte LeftHandLevel { get; init; }
        public byte RightHandLevel { get; init; }

        public bool HelmExcellent { get; init; }
        public bool ArmorExcellent { get; init; }
        public bool PantsExcellent { get; init; }
        public bool GlovesExcellent { get; init; }
        public bool BootsExcellent { get; init; }
        public bool LeftHandExcellent { get; init; }
        public bool RightHandExcellent { get; init; }

        public bool HelmAncient { get; init; }
        public bool ArmorAncient { get; init; }
        public bool PantsAncient { get; init; }
        public bool GlovesAncient { get; init; }
        public bool BootsAncient { get; init; }
        public bool LeftHandAncient { get; init; }
        public bool RightHandAncient { get; init; }
        public bool FullAncientSet { get; init; }

        public int WingLevel { get; init; }
        public int WingType { get; init; }
        /// <summary>扩展外观中的精确翅膀道具索引；其他格式为 -1。</summary>
        public int WingItemIndex { get; init; } = -1;
        public bool HasWings => WingItemIndex >= 0 || (WingLevel > 0 && WingType > 0);

        public int PetItemIndex { get; init; } = -1;
        public bool HasDinorant { get; init; }
        public bool HasFenrir { get; init; }
        public bool HasDarkHorse { get; init; }
        public bool HasBlueFenrir { get; init; }
        public bool HasBlackFenrir { get; init; }
        public bool HasGoldFenrir { get; init; }

        public static DecodedAppearance Empty => new(-1, -1, -1, -1, -1, -1, -1, -1);
    }

    public static class AppearanceDecoder
    {
        // 防具槽位布局（来自 AppearanceSerializer.WritePreviewCharSet）：
        //   道具编号 = 低半字节 + （空位/多位标志 ? 16 : 0）+ groupNibble * 32
        //   全 1 模式（0xFF / 0x1FF）表示空槽位。
        private readonly record struct SlotRead(int ByteIndex, bool HighNibble, byte EmptyMask, int GroupIndex, bool GroupHigh);

        private static readonly SlotRead Helm = new(3, true, 0x80, 13, false);
        private static readonly SlotRead Armor = new(3, false, 0x40, 14, true);
        private static readonly SlotRead Pants = new(4, true, 0x20, 14, false);
        private static readonly SlotRead Gloves = new(4, false, 0x10, 15, true);
        private static readonly SlotRead Boots = new(5, true, 0x08, 15, false);

        public static DecodedAppearance Decode(ReadOnlySpan<byte> appearance)
        {
            if (appearance.Length < 18)
                return DecodedAppearance.Empty;

            // Client.Core 已支持标准 18 字节与扩展 25/27 字节布局，包括流光等级、
            // 卓越/远古位；这里复用其标志解析，同时保留下方 S6 槽位解码逻辑。
            var flags = new AppearanceData(appearance.ToArray());
            var wing = flags.WingInfo;

            if (flags.IsExtendedFormat)
            {
                return new DecodedAppearance(
                    -1,
                    flags.HelmItemIndex,
                    flags.ArmorItemIndex,
                    flags.PantsItemIndex,
                    flags.GlovesItemIndex,
                    flags.BootsItemIndex,
                    flags.LeftHandItemNumber,
                    flags.RightHandItemNumber)
                {
                    LeftHandGroup = flags.LeftHandItemGroup,
                    RightHandGroup = flags.RightHandItemGroup,
                    HelmLevel = flags.HelmItemLevel,
                    ArmorLevel = flags.ArmorItemLevel,
                    PantsLevel = flags.PantsItemLevel,
                    GlovesLevel = flags.GlovesItemLevel,
                    BootsLevel = flags.BootsItemLevel,
                    LeftHandLevel = flags.LeftHandItemLevel,
                    RightHandLevel = flags.RightHandItemLevel,
                    HelmExcellent = flags.HelmExcellent,
                    ArmorExcellent = flags.ArmorExcellent,
                    PantsExcellent = flags.PantsExcellent,
                    GlovesExcellent = flags.GlovesExcellent,
                    BootsExcellent = flags.BootsExcellent,
                    LeftHandExcellent = flags.LeftHandExcellent,
                    RightHandExcellent = flags.RightHandExcellent,
                    HelmAncient = flags.HelmAncient,
                    ArmorAncient = flags.ArmorAncient,
                    PantsAncient = flags.PantsAncient,
                    GlovesAncient = flags.GlovesAncient,
                    BootsAncient = flags.BootsAncient,
                    LeftHandAncient = flags.LeftHandAncient,
                    RightHandAncient = flags.RightHandAncient,
                    FullAncientSet = flags.FullAncientSet,
                    WingLevel = wing.Level,
                    WingType = wing.Type,
                    WingItemIndex = wing.ItemIndex,
                    PetItemIndex = flags.PetItemIndex,
                    HasDinorant = flags.HasDinorant,
                    HasFenrir = flags.HasFenrir,
                    HasDarkHorse = flags.HasDarkHorse,
                    HasBlueFenrir = flags.HasBlueFenrir,
                    HasBlackFenrir = flags.HasBlackFenrir,
                    HasGoldFenrir = flags.HasGoldFenrir,
                };
            }

            return new DecodedAppearance(
                (appearance[0] >> 3) & 0x1F,
                ReadSlot(appearance, Helm),
                ReadSlot(appearance, Armor),
                ReadSlot(appearance, Pants),
                ReadSlot(appearance, Gloves),
                ReadSlot(appearance, Boots),
                ReadHandNumber(appearance, 1),
                ReadHandNumber(appearance, 2))
            {
                LeftHandGroup = ReadHandGroup(appearance, 1, 12),
                RightHandGroup = ReadHandGroup(appearance, 2, 13),
                HelmLevel = flags.HelmItemLevel,
                ArmorLevel = flags.ArmorItemLevel,
                PantsLevel = flags.PantsItemLevel,
                GlovesLevel = flags.GlovesItemLevel,
                BootsLevel = flags.BootsItemLevel,
                LeftHandLevel = flags.LeftHandItemLevel,
                RightHandLevel = flags.RightHandItemLevel,
                HelmExcellent = flags.HelmExcellent,
                ArmorExcellent = flags.ArmorExcellent,
                PantsExcellent = flags.PantsExcellent,
                GlovesExcellent = flags.GlovesExcellent,
                BootsExcellent = flags.BootsExcellent,
                LeftHandExcellent = flags.LeftHandExcellent,
                RightHandExcellent = flags.RightHandExcellent,
                HelmAncient = flags.HelmAncient,
                ArmorAncient = flags.ArmorAncient,
                PantsAncient = flags.PantsAncient,
                GlovesAncient = flags.GlovesAncient,
                BootsAncient = flags.BootsAncient,
                LeftHandAncient = flags.LeftHandAncient,
                RightHandAncient = flags.RightHandAncient,
                FullAncientSet = flags.FullAncientSet,
                WingLevel = wing.Level,
                WingType = wing.Type,
                WingItemIndex = wing.ItemIndex,
                PetItemIndex = flags.PetItemIndex,
                HasDinorant = flags.HasDinorant,
                HasFenrir = flags.HasFenrir,
                HasDarkHorse = flags.HasDarkHorse,
                HasBlueFenrir = flags.HasBlueFenrir,
                HasBlackFenrir = flags.HasBlackFenrir,
                HasGoldFenrir = flags.HasGoldFenrir,
            };
        }

        private static int ReadSlot(ReadOnlySpan<byte> a, SlotRead slot)
        {
            int nibble = slot.HighNibble ? (a[slot.ByteIndex] >> 4) & 0x0F : a[slot.ByteIndex] & 0x0F;
            bool multiBit = (a[9] & slot.EmptyMask) != 0;
            int groupNibble = slot.GroupHigh ? (a[slot.GroupIndex] >> 4) & 0x0F : a[slot.GroupIndex] & 0x0F;

            // 空槽标记会把编号的所有位都置 1（0x1FF）。
            if (nibble == 0x0F && multiBit && groupNibble == 0x0F)
                return -1;
            return nibble + (multiBit ? 16 : 0) + groupNibble * 32;
        }

        private static int ReadHandNumber(ReadOnlySpan<byte> a, int indexByte)
        {
            int number = a[indexByte];
            return number == 0xFF ? -1 : number;
        }

        private static int ReadHandGroup(ReadOnlySpan<byte> a, int indexByte, int groupByte)
        {
            if (a[indexByte] == 0xFF)
                return -1;
            return (a[groupByte] >> 5) & 0x07;
        }

        /// <summary>防具槽位 → Player 部件文件（空槽或缺失时返回 null）。</summary>
        public static string ResolveArmorPart(string dataRoot, string prefix, int number)
        {
            if (number <= 0)
                return null;
            foreach (string family in new[] { "Class", "Male", "Female", "Elf", "ElfC", "Monk" })
            {
                var path = $"{dataRoot}/Player/{prefix}{family}{number:D2}.bmd";
                if (File.Exists(path))
                    return path;
            }
            return null;
        }

        /// <summary>左右手道具 → Item 模型文件（空槽或缺失时返回 null）。</summary>
        public static string ResolveWeaponPart(string dataRoot, int handNumber, int group = 0)
        {
            if (handNumber <= 0)
                return null;
            if (group >= 0)
            {
                string resolved = ItemIconLoader.ResolveModelPath(dataRoot, (byte)group, (byte)handNumber);
                if (resolved != null)
                    return resolved;
            }
            // 外观分组缺失时的回退：历史实现只认识 SwordNN 命名规则。
            var legacy = $"{dataRoot}/Item/Sword{handNumber:D2}.bmd";
            return File.Exists(legacy) ? legacy : null;
        }
    }
}
