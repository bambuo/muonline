// Client.Main/MathTypes/MathHelper.cs
// Engine-agnostic replacement for Microsoft.Xna.Framework.MathHelper.
// API-compatible with the XNA implementation so call sites do not change.

using System;

namespace Client.Main.MathTypes
{
    public static class MathHelper
    {
        public const float E = MathF.E;
        public const float Log2E = 1.44269504f;
        public const float Pi = MathF.PI;
        public const float TwoPi = 2f * MathF.PI;
        public const float FourPi = 4f * MathF.PI;
        public const float PiOver2 = MathF.PI / 2f;
        public const float PiOver4 = MathF.PI / 4f;

        public static float Clamp(float value, float min, float max)
            => value < min ? min : (value > max ? max : value);

        public static double Clamp(double value, double min, double max)
            => value < min ? min : (value > max ? max : value);

        public static int Clamp(int value, int min, int max)
            => value < min ? min : (value > max ? max : value);

        public static long Clamp(long value, long min, long max)
            => value < min ? min : (value > max ? max : value);

        public static float Distance(float value1, float value2)
            => Math.Abs(value1 - value2);

        public static double Distance(double value1, double value2)
            => Math.Abs(value1 - value2);

        public static float DistanceSquared(float value1, float value2)
        {
            float delta = value1 - value2;
            return delta * delta;
        }

        public static double DistanceSquared(double value1, double value2)
        {
            double delta = value1 - value2;
            return delta * delta;
        }

        public static float Lerp(float value1, float value2, float amount)
            => value1 + (value2 - value1) * amount;

        public static double Lerp(double value1, double value2, double amount)
            => value1 + (value2 - value1) * amount;

        public static float InverseLerp(float value1, float value2, float amount)
            => (amount - value1) / (value2 - value1);

        public static float Max(float value1, float value2)
            => value1 > value2 ? value1 : value2;

        public static double Max(double value1, double value2)
            => value1 > value2 ? value1 : value2;

        public static int Max(int value1, int value2)
            => value1 > value2 ? value1 : value2;

        public static long Max(long value1, long value2)
            => value1 > value2 ? value1 : value2;

        public static float Min(float value1, float value2)
            => value1 < value2 ? value1 : value2;

        public static double Min(double value1, double value2)
            => value1 < value2 ? value1 : value2;

        public static int Min(int value1, int value2)
            => value1 < value2 ? value1 : value2;

        public static long Min(long value1, long value2)
            => value1 < value2 ? value1 : value2;

        public static float SmoothStep(float value1, float value2, float amount)
        {
            float result = Clamp(amount, 0f, 1f);
            result = Hermite(value1, value2, result);
            return result;
        }

        public static float ToDegrees(float radians)
            => radians * (180f / Pi);

        public static float ToRadians(float degrees)
            => degrees * (Pi / 180f);

        public static float WrapAngle(float angle)
        {
            angle = (float)Math.IEEERemainder(angle, TwoPi);
            if (angle <= -Pi)
                angle += TwoPi;
            else if (angle > Pi)
                angle -= TwoPi;
            return angle;
        }

        public static bool IsPowerOfTwo(int x)
            => x > 0 && (x & (x - 1)) == 0;

        // Mirrors the .NET Reference Source Hermite used by XNA's SmoothStep.
        private static float Hermite(float value1, float value2, float amount)
        {
            float tSquared = amount * amount;
            float tCubed = tSquared * amount;
            return (2f * tCubed - 3f * tSquared + 1f) * value1
                 + (tCubed - 2f * tSquared + amount) * value2;
        }
    }
}
