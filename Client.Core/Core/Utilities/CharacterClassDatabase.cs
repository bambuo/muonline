using System;
using System.Collections.Generic;
using MUnique.OpenMU.Network.Packets;

namespace Client.Main.Core.Utilities
{
    /// <summary>
    /// 提供角色职业编号与名称之间的映射。
    /// </summary>
    public static class CharacterClassDatabase
    {
        private static readonly Dictionary<CharacterClassNumber, string> ClassNames = InitializeClassData();

        private static Dictionary<CharacterClassNumber, string> InitializeClassData()
        {
            // 根据 CharacterClassNumber 枚举填充字典。
            return new Dictionary<CharacterClassNumber, string>
            {
                { CharacterClassNumber.DarkWizard, "Dark Wizard" },
                { CharacterClassNumber.SoulMaster, "Soul Master" },
                { CharacterClassNumber.GrandMaster, "Grand Master" },
                { CharacterClassNumber.DarkKnight, "Dark Knight" },
                { CharacterClassNumber.BladeKnight, "Blade Knight" },
                { CharacterClassNumber.BladeMaster, "Blade Master" },
                { CharacterClassNumber.FairyElf, "Fairy Elf" },
                { CharacterClassNumber.MuseElf, "Muse Elf" },
                { CharacterClassNumber.HighElf, "High Elf" },
                { CharacterClassNumber.MagicGladiator, "Magic Gladiator" },
                { CharacterClassNumber.DuelMaster, "Duel Master" },
                { CharacterClassNumber.DarkLord, "Dark Lord" },
                { CharacterClassNumber.LordEmperor, "Lord Emperor" },
                { CharacterClassNumber.Summoner, "Summoner" },
                { CharacterClassNumber.BloodySummoner, "Bloody Summoner" },
                { CharacterClassNumber.DimensionMaster, "Dimension Master" },
                { CharacterClassNumber.RageFighter, "Rage Fighter" },
                { CharacterClassNumber.FistMaster, "Fist Master" }
                // 如果枚举扩展，在此添加其他职业。
            };
        }

        /// <summary>
        /// 根据编号获取角色职业名称。
        /// </summary>
        /// <param name="classNumber">角色职业编号。</param>
        /// <returns>职业名称；未找到时返回编号的字符串形式。</returns>
        public static string GetClassName(CharacterClassNumber classNumber)
        {
            return ClassNames.TryGetValue(classNumber, out var name) ? name : classNumber.ToString();
        }

        /// <summary>
        /// 尝试从外观数据中解析角色职业编号。
        /// 依据 Appearance.md 中的 18 字节外观格式：
        /// - 字节 0 的第 4-7 位（高 4 位）：角色职业（4 位可表示 0-15）。
        /// - 字节 0 的第 0-3 位（低 4 位）：角色姿态。
        ///
        /// 4 位职业值同时编码基础职业（0-6）和进阶等级，
        /// 需要映射为 CharacterClassNumber 枚举值。
        /// </summary>
        /// <param name="appearanceData">外观数据 Span，长度为 18 或 27 字节。</param>
        /// <param name="classNumber">解析得到的职业编号。</param>
        /// <returns>解析成功时返回 <see langword="true"/>，否则返回 <see langword="false"/>。</returns>
        public static bool TryParseClassFromAppearance(ReadOnlySpan<byte> appearanceData, out CharacterClassNumber classNumber)
        {
            classNumber = CharacterClassNumber.DarkWizard; // Default
            if (appearanceData.IsEmpty || appearanceData.Length < 1)
            {
                return false; // Not enough data
            }

            // 根据 Appearance.md：
            // 字节 0 的第 4-7 位（高 4 位）表示角色职业。
            // 该 4 位值同时编码基础职业和进阶等级。
            byte classByte = appearanceData[0];
            int rawClassValue = (classByte >> 4) & 0x0F; // Upper 4 bits (0-15)

            // 将 4 位渲染职业映射为 CharacterClassNumber。
            // 4 位编码基于原版客户端的 CLASS_TYPE：
            // 0=DW、1=DK、2=Elf、3=MG、4=DL、5=Sum、6=RF，并附带进阶位。
            //
            // 标准 OpenMU/S6 映射如下：
            // 第 0-2 位：基础职业（0-6）。
            // 第 3 位：进阶标志（0 表示基础或一转，1 表示二转或三转）。
            //
            // 为提高兼容性，优先直接映射已知数值：
            classNumber = rawClassValue switch
            {
                // 基础职业（一转）。
                0 => CharacterClassNumber.DarkWizard,      // 0b0000
                1 => CharacterClassNumber.DarkKnight,      // 0b0001
                2 => CharacterClassNumber.FairyElf,        // 0b0010
                3 => CharacterClassNumber.MagicGladiator,  // 0b0011
                4 => CharacterClassNumber.DarkLord,        // 0b0100
                5 => CharacterClassNumber.Summoner,        // 0b0101
                6 => CharacterClassNumber.RageFighter,     // 0b0110

                // 二转职业（进阶位已设置）。
                8 => CharacterClassNumber.SoulMaster,      // 0b1000 (DW 2nd)
                9 => CharacterClassNumber.BladeKnight,     // 0b1001 (DK 2nd)
                10 => CharacterClassNumber.MuseElf,        // 0b1010 (Elf 2nd)
                11 => CharacterClassNumber.DuelMaster,     // 0b1011 (MG 2nd) - Note: MG only has 3rd
                12 => CharacterClassNumber.LordEmperor,    // 0b1100 (DL 2nd) - Note: DL only has 3rd
                13 => CharacterClassNumber.BloodySummoner, // 0b1101 (Sum 2nd)
                14 => CharacterClassNumber.FistMaster,     // 0b1110 (RF 2nd) - Note: RF only has 3rd

                // 三转职业（若使用替代编码）。
                15 => CharacterClassNumber.GrandMaster,    // 0b1111 - might be used for 3rd

                _ => CharacterClassNumber.DarkWizard       // Default fallback
            };

            return true;
        }

        /// <summary>
        /// 将原始 4 位外观职业值映射为 CharacterClassNumber。
        /// 这是更宽松的映射版本，同样处理 SERVER_CLASS_TYPE 值，
        /// 部分数据包格式会直接保存这类值。
        /// </summary>
        /// <param name="rawValue">原始职业值，长度为 4 或 5 位。</param>
        /// <returns>映射后的 CharacterClassNumber。</returns>
        public static CharacterClassNumber MapRawClassToEnum(int rawValue)
        {
            // 如果该值是有效的 SERVER_CLASS_TYPE，则优先直接映射。
            return rawValue switch
            {
                // SERVER_CLASS_TYPE 值，用于 CharacterList 数据包。
                0 => CharacterClassNumber.DarkWizard,
                2 => CharacterClassNumber.SoulMaster,
                3 => CharacterClassNumber.GrandMaster,
                4 => CharacterClassNumber.DarkKnight,
                6 => CharacterClassNumber.BladeKnight,
                7 => CharacterClassNumber.BladeMaster,
                8 => CharacterClassNumber.FairyElf,
                10 => CharacterClassNumber.MuseElf,
                11 => CharacterClassNumber.HighElf,
                12 => CharacterClassNumber.MagicGladiator,
                13 => CharacterClassNumber.DuelMaster,
                16 => CharacterClassNumber.DarkLord,
                17 => CharacterClassNumber.LordEmperor,
                20 => CharacterClassNumber.Summoner,
                22 => CharacterClassNumber.BloodySummoner,
                23 => CharacterClassNumber.DimensionMaster,
                24 => CharacterClassNumber.RageFighter,
                25 => CharacterClassNumber.FistMaster,

                // 回退到 4 位外观职业，即渲染职业。
                1 => CharacterClassNumber.DarkKnight,   // CLASS_KNIGHT
                5 => CharacterClassNumber.Summoner,     // CLASS_SUMMONER
                9 => CharacterClassNumber.BladeKnight,  // 2nd DK in 4-bit
                14 => CharacterClassNumber.FistMaster,  // 2nd RF in 4-bit
                15 => CharacterClassNumber.GrandMaster, // 3rd class flag

                _ => CharacterClassNumber.DarkWizard    // Default fallback
            };
        }
    }
}