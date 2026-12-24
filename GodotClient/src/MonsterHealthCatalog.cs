using System.Collections.Generic;

namespace MuGodotClient
{
    /// <summary>
    /// Season 6 短版 ObjectHit 不携带最大血量，这里按 OpenMU 的经典怪物配置提供
    /// 常见地图最大生命值，用于本地扣减式血条。未知类型由调用方按伤害估算。
    /// </summary>
    internal static class MonsterHealthCatalog
    {
        private static readonly Dictionary<ushort, float> MaximumHealth = new()
        {
            [0] = 100f, [1] = 140f, [2] = 60f, [3] = 30f, [4] = 190f,
            [5] = 1400f, [6] = 255f, [7] = 400f, [8] = 2500f, [9] = 2000f,
            [10] = 3000f, [11] = 1000f, [12] = 750f, [13] = 1600f, [14] = 525f,
            [15] = 1100f, [16] = 1800f, [17] = 850f, [18] = 6000f, [19] = 900f,
            [20] = 1200f, [21] = 800f, [22] = 650f, [23] = 700f, [24] = 600f,
            [25] = 4000f, [26] = 45f, [27] = 80f, [28] = 165f, [29] = 220f,
            [30] = 295f, [31] = 340f, [32] = 465f, [33] = 120f, [34] = 4000f,
            [35] = 6000f, [36] = 2800f, [37] = 5000f, [38] = 9000f, [39] = 3500f,
            [40] = 5500f, [41] = 4500f, [45] = 2400f, [46] = 2800f, [47] = 3200f,
            [48] = 9000f, [49] = 19000f, [50] = 19000f, [51] = 7000f, [52] = 8000f,
        };

        public static float Resolve(ushort typeNumber)
        {
            return MaximumHealth.TryGetValue(typeNumber, out float health) ? health : 0f;
        }
    }
}
