#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Client.Data.BMD;
using Microsoft.Extensions.Logging;

namespace Client.Main.Core.Utilities
{
    /// <summary>
    /// 从 skill_eng.bmd 加载的技能定义静态数据库。
    /// </summary>
    public static class SkillDatabase
    {
        private static readonly ILogger? _logger = CoreRuntime.AppLoggerFactory?.CreateLogger("SkillDatabase");

        /// <summary>查找缓存：SkillId → 技能定义。</summary>
        private static Dictionary<int, SkillBMD> _skillDefinitions = [];

        public static async Task Initialize()
        {
            _skillDefinitions = await InitializeSkillData();
        }

        /// <summary>
        /// 从内嵌资源加载 skill_eng.bmd 并构建定义表。
        /// </summary>
        private static async Task<Dictionary<int, SkillBMD>> InitializeSkillData()
        {
            var skillPath = Path.Combine(Constants.DataPath, "Local", "skill.bmd");
            var reader = new SkillBMDReader();
            var skills = await reader.Load(skillPath);
            _logger?.LogInformation($"Loaded {skills.Count} skills from skill_eng.bmd");
            return skills;
        }

        #region Public API ------------------------------------------------------

        /// <summary>
        /// 按技能 ID 获取技能定义。
        /// </summary>
        public static SkillBMD? GetSkillDefinition(int skillId)
        {
            _skillDefinitions.TryGetValue(skillId, out var def);
            return def;
        }

        /// <summary>
        /// 按技能 ID 获取技能名称。
        /// </summary>
        public static string GetSkillName(int skillId) =>
            GetSkillDefinition(skillId)?.Name ?? $"Unknown Skill {skillId}";

        /// <summary>
        /// 按技能 ID 获取技能类型（AREA/TARGET/SELF）。
        /// </summary>
        public static SkillType GetSkillType(int skillId) =>
            SkillDefinitions.GetSkillType(skillId);

        /// <summary>
        /// 按技能 ID 获取技能动画 ID。
        /// 没有专用动画时返回 -1。
        /// </summary>
        public static int GetSkillAnimation(int skillId) =>
            SkillDefinitions.GetSkillAnimation(skillId);

        /// <summary>
        /// 判断技能是否为范围类型。
        /// </summary>
        public static bool IsAreaSkill(int skillId) =>
            SkillDefinitions.IsAreaSkill(skillId);

        /// <summary>
        /// 判断技能是否为目标类型。
        /// </summary>
        public static bool IsTargetSkill(int skillId) =>
            SkillDefinitions.IsTargetSkill(skillId);

        /// <summary>
        /// 判断技能是否为自身施放类型。
        /// </summary>
        public static bool IsSelfSkill(int skillId) =>
            SkillDefinitions.IsSelfSkill(skillId);

        /// <summary>
        /// 获取所有已加载的技能。
        /// </summary>
        public static IReadOnlyDictionary<int, SkillBMD> GetAllSkills() => _skillDefinitions;

        /// <summary>
        /// 获取技能魔法值消耗。
        /// </summary>
        public static ushort GetSkillManaCost(int skillId) =>
            GetSkillDefinition(skillId)?.ManaCost ?? 0;

        /// <summary>
        /// 获取技能 AG 消耗。
        /// </summary>
        public static ushort GetSkillAGCost(int skillId) =>
            GetSkillDefinition(skillId)?.AbilityGaugeCost ?? 0;

        /// <summary>
        /// 获取技能范围或距离。
        /// </summary>
        public static uint GetSkillRange(int skillId) =>
            GetSkillDefinition(skillId)?.Distance ?? 0;

        /// <summary>
        /// 获取技能冷却时间，单位为毫秒。
        /// </summary>
        public static int GetSkillCooldown(int skillId) =>
            GetSkillDefinition(skillId)?.Delay ?? 0;

        /// <summary>
        /// 获取技能所需等级。
        /// </summary>
        public static ushort GetRequiredLevel(int skillId) =>
            GetSkillDefinition(skillId)?.RequiredLevel ?? 0;

        #endregion
    }
}
