using System;
using Client.Main.MathTypes;
using System.Numerics;
namespace Client.Main.Core.Utilities
{
    public static class AngleUtils
    {
        public static float NormalizeDegrees360(float degrees)
        {
            degrees %= 360f;
            if (degrees < 0f) degrees += 360f;
            return degrees;
        }

        /// <summary>
        /// 返回从 (x1,y1) 到 (x2,y2) 的 0..360 度角度，与原版 MU 客户端的 CreateAngle() 一致：
        /// 0 为上，90 为右，180 为下，270 为左；采用屏幕空间，Y 向下增长。
        /// </summary>
        public static float CreateAngleDegrees(float x1, float y1, float x2, float y2)
        {
            float dx = x2 - x1;
            float dy = y2 - y1;

            // 采用以北为基准的方位角，与 SourceMain5.2 的 CreateAngle 实现等价。
            float deg = MathHelper.ToDegrees(MathF.Atan2(dx, -dy));
            return NormalizeDegrees360(deg);
        }

        public static float WrapAngle(float radians)
        {
            return MathHelper.WrapAngle(radians);
        }
    }
}
