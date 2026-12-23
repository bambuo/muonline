// GodotClient/src/AppearanceDecoder.cs
// Decodes the 18-byte Season 6 appearance blob (as serialized by OpenMU's
// AppearanceSerializer) into per-slot item numbers, and maps them onto the
// Player/ part files by the original naming convention
// (ArmorClass01, HelmClass05, ...). Slots without a matching file fall back
// so the caller can keep a default piece instead.

using System;
using System.IO;

namespace MuGodotClient
{
    /// <summary>Per-slot item numbers decoded from the appearance blob.</summary>
    public readonly record struct DecodedAppearance(
        int CharacterClassNumber,
        int Helm, int Armor, int Pants, int Gloves, int Boots,
        int LeftHand, int RightHand);

    public static class AppearanceDecoder
    {
        // Armor-slot layout (from AppearanceSerializer.WritePreviewCharSet):
        //   item number = low nibble + (empty/multi bit ? 16 : 0) + groupNibble * 32
        //   an all-ones pattern (0xFF / 0x1FF) marks an empty slot.
        private readonly record struct SlotRead(int ByteIndex, bool HighNibble, byte EmptyMask, int GroupIndex, bool GroupHigh);

        private static readonly SlotRead Helm = new(3, true, 0x80, 13, false);
        private static readonly SlotRead Armor = new(3, false, 0x40, 14, true);
        private static readonly SlotRead Pants = new(4, true, 0x20, 14, false);
        private static readonly SlotRead Gloves = new(4, false, 0x10, 15, true);
        private static readonly SlotRead Boots = new(5, true, 0x08, 15, false);

        public static DecodedAppearance Decode(ReadOnlySpan<byte> appearance)
        {
            if (appearance.Length < 18)
                return new DecodedAppearance(0, -1, -1, -1, -1, -1, -1, -1);

            return new DecodedAppearance(
                (appearance[0] >> 3) & 0x1F,
                ReadSlot(appearance, Helm),
                ReadSlot(appearance, Armor),
                ReadSlot(appearance, Pants),
                ReadSlot(appearance, Gloves),
                ReadSlot(appearance, Boots),
                ReadHand(appearance, 1, 12),
                ReadHand(appearance, 2, 13));
        }

        private static int ReadSlot(ReadOnlySpan<byte> a, SlotRead slot)
        {
            int nibble = slot.HighNibble ? (a[slot.ByteIndex] >> 4) & 0x0F : a[slot.ByteIndex] & 0x0F;
            bool multiBit = (a[9] & slot.EmptyMask) != 0;
            int groupNibble = slot.GroupHigh ? (a[slot.GroupIndex] >> 4) & 0x0F : a[slot.GroupIndex] & 0x0F;

            // The empty marker sets every bit of the number (0x1FF).
            if (nibble == 0x0F && multiBit && groupNibble == 0x0F)
                return -1;
            return nibble + (multiBit ? 16 : 0) + groupNibble * 32;
        }

        private static int ReadHand(ReadOnlySpan<byte> a, int indexByte, int groupByte)
        {
            int number = a[indexByte];
            if (number == 0xFF)
                return -1;
            int group = (a[groupByte] >> 4) & 0x0F; // 0 = swords, 2 = bows, ...
            return number; // group kept implicit: sword models live in Item/
        }

        /// <summary>Armor-class slot → Player part file (null when empty/missing).</summary>
        public static string ResolveArmorPart(string dataRoot, string prefix, int number)
        {
            if (number <= 0)
                return null;
            var path = $"{dataRoot}/Player/{prefix}Class{number:D2}.bmd";
            return File.Exists(path) ? path : null;
        }

        /// <summary>Right-hand weapon → Item model file (null when empty/missing).</summary>
        public static string ResolveWeaponPart(string dataRoot, int handNumber)
        {
            if (handNumber <= 0)
                return null;
            var path = $"{dataRoot}/Item/Sword{handNumber:D2}.bmd";
            return File.Exists(path) ? path : null;
        }
    }
}
