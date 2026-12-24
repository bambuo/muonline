using System;

namespace Client.Main.Core.Utilities
{
    /// <summary>
    /// 描述游戏世界，将类关联到指定地图 ID 及其显示名称。
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class WorldInfoAttribute : Attribute
    {
        /// <summary>
        /// 地图的唯一数字标识符，例如 Lorencia 为 0。
        /// </summary>
        public ushort MapId { get; }

        /// <summary>
        /// 地图的显示名称，例如 "Lorencia"。
        /// </summary>
        public string DisplayName { get; }

        public WorldInfoAttribute(ushort mapId, string displayName)
        {
            MapId = mapId;
            DisplayName = displayName;
        }
    }
}
