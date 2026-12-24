namespace Client.Data.BMD
{
    /// <summary>
    /// 根据施放方式划分的技能类型（范围、目标、自身）。
    /// </summary>
    public enum SkillType : byte
    {
        Target = 0,  // 需要选择目标。
        Area = 1,    // 范围效果或方向性技能。
        Self = 2     // 对自身施放或施加增益。
    }

    /// <summary>
    /// 技能使用类型分类。
    /// </summary>
    public enum SkillUseType : byte
    {
        None = 0,
        Master = 1,
        Brand = 2,
        MasterLevel = 3,
        MasterActive = 4
    }

    /// <summary>
    /// 技能效果类型。
    /// </summary>
    public enum TypeSkill : int
    {
        None = -1,
        CommonAttack = 0,
        Buff = 1,
        DeBuff = 2,
        FriendlySkill = 3
    }

    /// <summary>
    /// 表示从 <c>skill*.bmd</c> 文件加载的技能定义。
    /// 字段布局与原版 MU 客户端的 <c>SKILL_ATTRIBUTE</c> 一致。
    /// </summary>
    public sealed class SkillBMD
    {
        /// <summary>每个技能保存的职责职业要求数量上限。</summary>
        public const int MaxDutyClass = 3;

        /// <summary>每个技能保存的职业要求数量上限。</summary>
        public const int MaxClass = 7;

        /// <summary>技能名称（文件中使用 UTF-8 编码，对外以 UTF-16 字符串表示）。</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>所需角色等级。</summary>
        public ushort RequiredLevel { get; set; }

        /// <summary>基础伤害值。</summary>
        public ushort Damage { get; set; }

        /// <summary>每次施放消耗的魔法值。</summary>
        public ushort ManaCost { get; set; }

        /// <summary>每次施放消耗的技能值（AG）。</summary>
        public ushort AbilityGaugeCost { get; set; }

        /// <summary>技能的有效距离。</summary>
        public uint Distance { get; set; }

        /// <summary>冷却时间，单位为毫秒。</summary>
        public int Delay { get; set; }

        /// <summary>所需智力属性。</summary>
        public int RequiredEnergy { get; set; }

        /// <summary>所需统率属性。</summary>
        public ushort RequiredLeadership { get; set; }

        /// <summary>大师技能分组（沿用原版客户端术语）。</summary>
        public byte MasteryType { get; set; }

        /// <summary>技能使用类型（普通、大师、印记等）。</summary>
        public byte SkillUseType { get; set; }

        /// <summary>印记标识符（原版客户端中为 DWORD）。</summary>
        public uint SkillBrand { get; set; }

        /// <summary>所需击杀数量。</summary>
        public byte KillCount { get; set; }

        /// <summary>各职责职业的要求（长度为 <see cref="MaxDutyClass"/>）。</summary>
        public byte[] RequireDutyClass { get; } = new byte[MaxDutyClass];

        /// <summary>各职业的要求（长度为 <see cref="MaxClass"/>）。</summary>
        public byte[] RequireClass { get; } = new byte[MaxClass];

        /// <summary>客户端数据中记录的技能阶级值。</summary>
        public byte SkillRank { get; set; }

        /// <summary>界面使用的技能图标索引。</summary>
        public ushort MagicIcon { get; set; }

        /// <summary>客户端使用的高层技能分类。</summary>
        public TypeSkill Type { get; set; } = TypeSkill.None;

        /// <summary>所需力量属性。</summary>
        public int RequiredStrength { get; set; }

        /// <summary>所需敏捷属性。</summary>
        public int RequiredDexterity { get; set; }

        /// <summary>道具技能标记（0 表示普通技能）。</summary>
        public byte ItemSkill { get; set; }

        /// <summary>指示技能是否造成伤害。</summary>
        public bool IsDamage { get; set; }

        /// <summary>客户端使用的效果 ID（参见原始资源）。</summary>
        public ushort Effect { get; set; }

    }
}
