// Client.Main/MathTypes/VectorExtensions.cs
// Extension helpers XNA offered but System.Numerics does not.

using System.Numerics;

namespace Client.Main.MathTypes
{
    /// <summary>
    /// XNA-style canonical direction vectors (right-handed, Forward = -Z).
    /// System.Numerics has no such static properties.
    /// </summary>
    public static class Vectors
    {
        public static readonly Vector3 Up = new(0f, 1f, 0f);
        public static readonly Vector3 Down = new(0f, -1f, 0f);
        public static readonly Vector3 Left = new(-1f, 0f, 0f);
        public static readonly Vector3 Right = new(1f, 0f, 0f);
        public static readonly Vector3 Forward = new(0f, 0f, -1f);
        public static readonly Vector3 Backward = new(0f, 0f, 1f);
        public static readonly Vector3 One = Vector3.One;
        public static readonly Vector3 Zero = Vector3.Zero;
        public static readonly Vector3 UnitX = Vector3.UnitX;
        public static readonly Vector3 UnitY = Vector3.UnitY;
        public static readonly Vector3 UnitZ = Vector3.UnitZ;
    }

    public static class VectorExtensions
    {
        public static Vector2 ToVector2(this Point p) => new(p.X, p.Y);
        public static Point ToPoint(this Vector2 v) => new((int)v.X, (int)v.Y);

        /// <summary>XNA Matrix had a linear indexer over M11..M44; System.Numerics does not.</summary>
        public static float GetElement(this Matrix4x4 m, int index) => index switch
        {
            0 => m.M11, 1 => m.M12, 2 => m.M13, 3 => m.M14,
            4 => m.M21, 5 => m.M22, 6 => m.M23, 7 => m.M24,
            8 => m.M31, 9 => m.M32, 10 => m.M33, 11 => m.M34,
            12 => m.M41, 13 => m.M42, 14 => m.M43, 15 => m.M44,
            _ => throw new System.IndexOutOfRangeException(),
        };

        // XNA Matrix base-vector accessors, method syntax.
        public static Vector3 Right(this Matrix4x4 m) => new(m.M11, m.M12, m.M13);
        public static Vector3 Left(this Matrix4x4 m) => -new Vector3(m.M11, m.M12, m.M13);
        public static Vector3 Up(this Matrix4x4 m) => new(m.M21, m.M22, m.M23);
        public static Vector3 Down(this Matrix4x4 m) => -new Vector3(m.M21, m.M22, m.M23);
        public static Vector3 Forward(this Matrix4x4 m) => -new Vector3(m.M31, m.M32, m.M33);
        public static Vector3 Backward(this Matrix4x4 m) => new(m.M31, m.M32, m.M33);
    }
}
