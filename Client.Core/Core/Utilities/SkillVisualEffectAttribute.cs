using System;

namespace Client.Main.Core.Utilities
{
    /// <summary>
    /// 将类标记为指定技能 ID 的视觉特效处理器。
        /// 该类必须实现 <see cref="Client.Main.Objects.Effects.Skills.ISkillVisualEffect"/>。
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public sealed class SkillVisualEffectAttribute : Attribute
    {
        /// <summary>
        /// 获取该特效处理的技能 ID。
        /// </summary>
        public ushort SkillId { get; }

        /// <summary>
        /// 初始化 <see cref="SkillVisualEffectAttribute"/> 类的新实例。
        /// </summary>
        /// <param name="skillId">要处理的技能 ID。</param>
        public SkillVisualEffectAttribute(ushort skillId)
        {
            SkillId = skillId;
        }
    }
}
