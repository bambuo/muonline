namespace Client.Main.Models
{
    /// <summary>
    /// 来自 AppearanceChanged 数据包的装备槽位信息数据结构。
    /// </summary>
    public class EquipmentSlotData
    {
        /// <summary>
        /// 道具组（0-15），即解码后的实际道具组。
        /// </summary>
        public byte ItemGroup { get; set; }

        /// <summary>
        /// 道具组内的道具编号。
        /// </summary>
        public ushort ItemNumber { get; set; }

        /// <summary>
        /// 最终计算出的道具类型（group * 512 + number）。
        /// </summary>
        public int ItemType { get; set; }

        /// <summary>
        /// 道具等级（0-15）。
        /// </summary>
        public byte ItemLevel { get; set; }

        /// <summary>
        /// 道具属性，例如技能、幸运等。
        /// </summary>
        public byte ItemOptions { get; set; }

        /// <summary>
        /// 卓越属性标志位掩码。
        /// </summary>
        public byte ExcellentFlags { get; set; }

        /// <summary>
        /// 远古套装判别值。
        /// </summary>
        public byte AncientDiscriminator { get; set; }

        /// <summary>
        /// 角色是否拥有完整的远古套装。
        /// </summary>
        public bool IsAncientSetComplete { get; set; }
    }
}