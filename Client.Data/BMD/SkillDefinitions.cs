using System.Collections.Generic;

namespace Client.Data.BMD
{
    /// <summary>
    /// 根据原版 MU 客户端源码整理的静态技能定义。
    /// 提供未存储在 BMD 文件中的技能类型与动画映射。
    /// </summary>
    public static class SkillDefinitions
    {
        /// <summary>
        /// 技能 ID 到类型（AREA/TARGET/SELF）的映射。
        /// 对应原版客户端中的 SendRequestMagic 与 SendRequestMagicContinue 调用。
        /// </summary>
        private static readonly Dictionary<int, SkillType> SkillTypes = new()
        {
            // ID 1-10：魔法师技能。
            { 1, SkillType.Target },   // 毒咒
            { 2, SkillType.Target },   // Meteorite
            { 3, SkillType.Target },   // Lightning
            { 4, SkillType.Target },   // Fire Ball
            { 5, SkillType.Area },     // Flame
            { 6, SkillType.Area },     // Teleport
            { 7, SkillType.Target },   // Ice
            { 8, SkillType.Area },     // Twister
            { 9, SkillType.Area },   // Evil Spirit
            { 10, SkillType.Area },    // Hellfire

            // ID 11-25：通用技能。
            { 11, SkillType.Target },  // Power Wave
            { 12, SkillType.Area },  // Aqua Beam
            { 13, SkillType.Area },    // Cometfall
            { 14, SkillType.Area },    // Inferno
            { 15, SkillType.Self },    // Teleport Ally
            { 16, SkillType.Target },    // Soul Barrier
            { 17, SkillType.Target },  // Energy Ball
            { 18, SkillType.Self },    // Defense
            { 19, SkillType.Target },    // Falling Slash
            { 20, SkillType.Target },  // Lunge
            { 21, SkillType.Target },  // Uppercut
            { 22, SkillType.Target },    // Cyclone
            { 23, SkillType.Target },  // Slash
            { 24, SkillType.Target },  // Triple Shot
            { 26, SkillType.Target },  // Heal

            // ID 27-52：弓箭手与召唤术士技能。
            { 27, SkillType.Self },    // Greater Defense
            { 28, SkillType.Self },    // Greater Damage
            { 30, SkillType.Self },    // Summon Goblin
            { 31, SkillType.Self },    // Summon Stone Golem
            { 32, SkillType.Self },    // Summon Assassin
            { 33, SkillType.Self },    // Summon Elite Yeti
            { 34, SkillType.Self },    // Summon Dark Knight
            { 35, SkillType.Self },    // Summon Bali
            { 36, SkillType.Self },    // Summon Soldier
            { 38, SkillType.Area },    // Decay
            { 39, SkillType.Area },    // Ice Storm
            { 40, SkillType.Target },  // Nova
            { 41, SkillType.Area },    // Twisting Slash
            { 42, SkillType.Area },    // Rageful Blow
            { 43, SkillType.Target },  // Death Stab
            { 44, SkillType.Target },  // Crescent Moon Slash
            { 45, SkillType.Target },  // Lance
            { 46, SkillType.Area },    // Starfall
            { 47, SkillType.Target },  // Impale
            { 48, SkillType.Self },    // Swell Life
            { 49, SkillType.Target },  // Fire Breath
            { 51, SkillType.Target },  // Ice Arrow
            { 52, SkillType.Target },  // Penetration

            // ID 55-79：魔剑士与通用技能。
            { 55, SkillType.Area },    // Fire Slash
            { 56, SkillType.Target },  // Power Slash
            { 57, SkillType.Area },    // Spiral Slash
            { 60, SkillType.Self },    // Force
            { 61, SkillType.Target },  // Fire Burst
            { 62, SkillType.Area },    // Earthshake
            { 63, SkillType.Self },    // Summon
            { 64, SkillType.Self },    // Increase Critical Damage
            { 65, SkillType.Target },  // Electric Spike
            { 66, SkillType.Target },  // Force Wave
            { 67, SkillType.Area },    // Stun
            { 68, SkillType.Self },    // Cancel Stun
            { 69, SkillType.Self },    // Swell Mana
            { 70, SkillType.Self },    // Invisibility
            { 71, SkillType.Self },    // Cancel Invisibility
            { 72, SkillType.Self },    // Abolish Magic
            { 73, SkillType.Target },  // Mana Rays
            { 74, SkillType.Target },  // Fire Blast
            { 76, SkillType.Area },    // Plasma Storm
            { 77, SkillType.Self },    // Infinity Arrow
            { 78, SkillType.Area },    // Fire Scream
            { 79, SkillType.Area },    // Explosion

            // ID 200-225：召唤术士技能。
            { 200, SkillType.Self },   // Summon Monster
            { 201, SkillType.Self },   // Magic Attack Immunity
            { 202, SkillType.Self },   // Physical Attack Immunity
            { 203, SkillType.Self },   // Potion of Bless
            { 204, SkillType.Self },   // Potion of Soul
            { 210, SkillType.Self },   // Spell of Protection
            { 211, SkillType.Self },   // Spell of Restriction
            { 212, SkillType.Self },   // Spell of Pursuit
            { 213, SkillType.Target }, // Shield-Burn
            { 214, SkillType.Target }, // Drain Life
            { 215, SkillType.Area },   // Chain Lightning
            { 217, SkillType.Self },   // Damage Reflection
            { 218, SkillType.Self },   // Berserker
            { 219, SkillType.Target }, // Sleep
            { 221, SkillType.Target }, // Weakness
            { 222, SkillType.Target }, // Innovation
            { 223, SkillType.Area },   // Explosion
            { 224, SkillType.Target }, // Requiem
            { 225, SkillType.Area },   // Pollution

            // ID 230-270：黑暗领主与狂战士技能。
            { 230, SkillType.Area },   // Lightning Shock
            { 232, SkillType.Area },   // Strike of Destruction
            { 233, SkillType.Self },   // Expansion of Wizardry
            { 234, SkillType.Self },   // Recovery
            { 235, SkillType.Area },   // Multi-Shot
            { 236, SkillType.Target }, // Flame Strike
            { 237, SkillType.Area },   // Gigantic Storm
            { 238, SkillType.Area },   // Chaotic Diseier
            { 260, SkillType.Target }, // Killing Blow
            { 261, SkillType.Target }, // Beast Uppercut
            { 262, SkillType.Target }, // Chain Drive
            { 263, SkillType.Target }, // Dark Side
            { 264, SkillType.Target }, // Dragon Roar
            { 265, SkillType.Area },   // Dragon Slasher
            { 266, SkillType.Self },   // Ignore Defense
            { 267, SkillType.Self },   // Increase Health
            { 268, SkillType.Self },   // Increase Block
            { 269, SkillType.Target }, // Charge
            { 270, SkillType.Target }, // Phoenix Shot

            // ID 495：大地牢笼。
            { 495, SkillType.Area },   // Earth Prison

            // ID 565：血之咆哮。
            { 565, SkillType.Self },   // Blood Howling
        };

        /// <summary>
        /// 技能 ID 到动画 ID 的映射。
        /// 根据原版客户端 ZzzInterface.cpp 中的 SetAction 调用整理。
        /// 使用通用魔法或攻击动画的技能返回 -1。
        /// </summary>
        private static readonly Dictionary<int, int> SkillAnimations = BuildSkillAnimations();

        /// <summary>
        /// 技能 ID 到音效文件路径的映射。
        /// 根据原版客户端各技能的音效配置整理。
        /// </summary>
        private static readonly Dictionary<int, string> SkillSounds = BuildSkillSounds();

        /// <summary>
        /// 获取指定技能 ID 的技能类型。
        /// 未找到时默认返回 <see cref="SkillType.Target"/>。
        /// </summary>
        /// <param name="skillId">技能 ID。</param>
        /// <returns>技能类型。</returns>
        public static SkillType GetSkillType(int skillId)
        {
            return SkillTypes.TryGetValue(skillId, out var type) ? type : SkillType.Target;
        }

        /// <summary>
        /// 获取指定技能 ID 对应的动画 ID。
        /// 使用通用魔法或攻击动画时返回 -1。
        /// </summary>
        /// <param name="skillId">技能 ID。</param>
        /// <returns>动画 ID；无专用动画时返回 -1。</returns>
        public static int GetSkillAnimation(int skillId)
        {
            return SkillAnimations.TryGetValue(skillId, out var animId) ? animId : -1;
        }

        /// <summary>
        /// 获取指定技能 ID 对应的音效文件路径。
        /// 技能没有专用音效映射时返回 <see langword="null"/>。
        /// </summary>
        /// <param name="skillId">技能 ID。</param>
        /// <returns>音效文件路径；没有映射时返回 <see langword="null"/>。</returns>
        public static string? GetSkillSound(int skillId)
        {
            return SkillSounds.TryGetValue(skillId, out var soundPath) ? soundPath : null;
        }

        private static Dictionary<int, int> BuildSkillAnimations()
        {
            var map = new Dictionary<int, int>();

            void Add(int skillId, int animationId)
            {
                if (!map.TryAdd(skillId, animationId))
                {
                    // 保留首次遇到的映射，与原版 Main 5.2 的行为一致。
                    return;
                }
            }

            // 剑士 / 骑士技能。
            Add(22, 63);    // Cyclone → PlayerAttackSkillSword4
            Add(19, 62);    // Falling Slash → PlayerAttackSkillWheel
            Add(43, 71);    // Death Stab → PlayerAttackDeathstab
            Add(41, 65);    // Twisting Slash → PlayerAttackSkillWheel
            Add(42, 66);    // Rageful Blow → PlayerAttackSkillFuryStrike

            // 魔法师 / 召唤术士技能。
            Add(6, 151);    // Teleport → PlayerSkillTeleport
            Add(10, 154);   // HellFire → PlayerSkillHell
            Add(13, 154);   // Cometfall → PlayerSkillHell
            Add(14, 153);   // Inferno → PlayerSkillInferno
            Add(40, 152);   // Nova → PlayerSkillFlash
            Add(63, 172);   // Summon → PlayerSkillSummon
            Add(214, 168);  // Drain Life → PlayerSkillDrainLife
            Add(215, 160);  // Chain Lightning → PlayerSkillChainLightning
            Add(219, 156);  // Sleep → PlayerSkillSleep
            Add(230, 185);  // Lightning Shock → PlayerSkillLightningShock
            Add(221, 156);  // Weakness → PlayerSkillSleep
            Add(222, 156);  // Innovation → PlayerSkillSleep
            Add(218, 166);  // Berserker → PlayerSkillSleep

            // 黑暗领主技能。
            Add(78, 184);   // Fire Scream → PlayerSkillFlamestrike
            Add(232, 176);  // Strike of Destruction → PlayerSkillBlowOfDestruction
            Add(64, 71);    // Increase Critical Damage → PlayerSkillVitality
            Add(65, 71);    // Electric Spike → PlayerSkillVitality
            Add(56, 146);   // Power Slash → PlayerAttackTwoHandSwordTwo
            Add(57, 65);    // Spiral Slash → PlayerAttackSkillWheel

            // 弓箭手技能。
            Add(234, 246);  // Recovery → PlayerRecoverSkill
            Add(46, 178);   // Starfall → PlayerSkillMultishotBowStand
            Add(235, 178);  // Multi-Shot → PlayerSkillMultishotBowStand

            // 狂战士技能。
            Add(260, 247);  // Killing Blow → PlayerSkillThrust
            Add(261, 248);  // Beast Uppercut → PlayerSkillStamp
            Add(262, 249);  // Chain Drive → PlayerSkillGiantswing
            Add(263, 250);  // Dark Side → PlayerSkillDarksideReady
            Add(264, 252);  // Dragon Roar → PlayerSkillDragonkick
            Add(265, 253);  // Dragon Slasher → PlayerSkillDragonlore
            Add(270, 254);  // Phoenix Shot → PlayerSkillPhoenixShot
            Add(48, 255);   // Swell Life → PlayerSkillAttUpOurforces

            // 特殊技能。
            Add(67, 140);   // Stun → PlayerAttackStun
            Add(76, 102);   // Plasma Storm → PlayerFenrirSkill
            Add(565, 257);  // Blood Howling → PlayerSkillBloodHowling

            return map;
        }

        /// <summary>
        /// 判断技能是否为范围或方向性技能。
        /// </summary>
        /// <param name="skillId">技能 ID。</param>
        /// <returns>为范围或方向性技能时返回 <see langword="true"/>。</returns>
        public static bool IsAreaSkill(int skillId)
        {
            return GetSkillType(skillId) == SkillType.Area;
        }

        /// <summary>
        /// 判断技能是否需要选择目标。
        /// </summary>
        /// <param name="skillId">技能 ID。</param>
        /// <returns>需要选择目标时返回 <see langword="true"/>。</returns>
        public static bool IsTargetSkill(int skillId)
        {
            return GetSkillType(skillId) == SkillType.Target;
        }

        /// <summary>
        /// 判断技能是否对自身施放。
        /// </summary>
        /// <param name="skillId">技能 ID。</param>
        /// <returns>对自身施放时返回 <see langword="true"/>。</returns>
        public static bool IsSelfSkill(int skillId)
        {
            return GetSkillType(skillId) == SkillType.Self;
        }

        private static Dictionary<int, string> BuildSkillSounds()
        {
            var map = new Dictionary<int, string>();

            // 剑士 / 骑士技能。
            map[18] = "Sound/sKnightDefense.wav";        // Defense (ID 18)
            map[19] = "Sound/sKnightSkill1.wav";         // Falling Slash (ID 19)
            map[20] = "Sound/sKnightSkill2.wav";         // Lunge (ID 20)
            map[21] = "Sound/sKnightSkill3.wav";         // Uppercut (ID 21)
            map[22] = "Sound/sKnightSkill4.wav";         // Cyclone (ID 22)
            map[41] = "Sound/sKnightSkill4.wav";         // Twisting Slash (ID 41)

            // 弓箭手技能。
            map[26] = "Sound/sKnightDefense.wav";        // Healing (ID 26)
            map[24] = "Sound/eRaidShoot.wav";            // Triple Shot (ID 24)

            // 魔法师技能。
            map[4] = "Sound/sMagic.wav";                 // Fireball (ID 4)
            map[11] = "Sound/sMagic.wav";                // Power Wave (ID 11)
            map[3] = "Sound/eThunder.wav";               // Lightning (ID 3)
            map[6] = "Sound/eTelekinesis.wav";           // Teleport (ID 6)
            map[2] = "Sound/eMeteorite.wav";             // Meteorite (ID 2)
            map[7] = "Sound/sIce.wav";                   // Ice (ID 7)
            map[1] = "Sound/sEvil.wav";                  // Poison (ID 1)
            map[5] = "Sound/sFlame.wav";                 // Flame (ID 5)
            map[8] = "Sound/sTornado.wav";               // Twister (ID 8)
            map[9] = "Sound/sEvil.wav";                  // Evil Spirits (ID 9)
            map[10] = "Sound/sHellFire.wav";             // Hellfire (ID 10)
            map[12] = "Sound/sAquaFlash.wav";            // Aqua Beam (ID 12)
            map[13] = "Sound/eExplosion.wav";            // Cometfall (ID 13)
            map[14] = "Sound/sFlame.wav";                // Inferno (ID 14)
            map[15] = "Sound/eTelekinesis.wav";          // Teleport Ally (ID 15)
            map[16] = "Sound/eSoulBarrier.wav";          // Soul Barrier (ID 16)
            map[17] = "Sound/sMagic.wav";                // Energy Ball (ID 17)

            // 通用技能。
            map[52] = "Sound/ePiercing.wav";             // Penetration (ID 52)
            map[51] = "Sound/eIceArrow.wav";             // Ice Arrow (ID 51)
            map[49] = "Sound/sKnightSkill1.wav";         // Fire Breath (ID 49)
            map[47] = "Sound/eRidingSpear.wav";          // Impale (ID 47)
            map[48] = "Sound/eSwellLife.wav";            // Greater Fortitude (ID 48)
            map[56] = "Sound/eRaidShoot.wav";            // Raid (ID 56)

            // 黑暗领主技能。
            map[62] = "Sound/sDarkEarthQuake.wav";       // Earthshake (ID 62)
            map[61] = "Sound/eFirebust.wav";             // Fire Burst (ID 61)
            map[78] = "Sound/Darklord_firescream.wav";   // Fire Scream (ID 78)

            // 召唤术士技能。
            map[214] = "Sound/SE_Ch_summoner_skill07_lifedrain.wav";      // Drain Life (ID 214)
            map[219] = "Sound/SE_Ch_summoner_skill03_sleep.wav";          // Sleep (ID 219)
            map[215] = "Sound/SE_Ch_summoner_skill08_chainlightning.wav"; // Chain Lightning (ID 215)
            map[65] = "Sound/sDarkElecSpike.wav";        // Electric Surge (ID 65)
            map[221] = "Sound/SE_Ch_summoner_weakness.wav";               // Weakness (ID 221)
            map[222] = "Sound/SE_Ch_summoner_innovation.wav";             // Innovation (ID 222)

            // 大师技能。
            map[218] = "Sound/Berserker.wav";            // Berserker (ID 218)
            map[230] = "Sound/lightning_shock.wav";      // Lightning Shock (ID 230)
            map[237] = "Sound/gigantic_storm.wav";       // Gigantic Storm (ID 237)
            map[236] = "Sound/flame_strike.wav";         // Flame Strike (ID 236)
            map[238] = "Sound/caotic.wav";               // Chaotic Diseier (ID 238)
            map[233] = "Sound/SwellofMagicPower.wav";    // Swell of Magicpower (ID 233)
            map[232] = "Sound/BLOW_OF_DESTRUCTION.wav";  // Destruction (ID 232)
            map[235] = "Sound/multi_shot.wav";           // Multi-Shot (ID 235)
            map[234] = "Sound/recover.wav";              // Recovery (ID 234)

            // 狂战士技能。
            map[263] = "Sound/Ragefighter/Rage_Darkside.wav";    // Darkside (ID 263)
            map[265] = "Sound/Ragefighter/Rage_Dragonlower.wav"; // Dragon Lore (ID 265)
            map[264] = "Sound/Ragefighter/Rage_Dragonkick.wav";  // Dragon Slayer (ID 264)
            map[270] = "Sound/Ragefighter/Rage_Giantswing.wav";  // Phoenix Shot (ID 270)
            map[269] = "Sound/Ragefighter/Rage_Stamp.wav";       // Charge (ID 269)

            return map;
        }
    }
}
