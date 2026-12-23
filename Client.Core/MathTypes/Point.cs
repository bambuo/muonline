// Client.Main/MathTypes/Point.cs
// Engine-agnostic replacement for Microsoft.Xna.Framework.Point.

using System;

namespace Client.Main.MathTypes
{
    public partial struct Point : IEquatable<Point>
    {
        public int X;
        public int Y;

        public static Point Zero => default;
        public static Point One => new(1, 1);

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public bool Equals(Point other) => X == other.X && Y == other.Y;

        public override readonly bool Equals(object obj) => obj is Point other && Equals(other);

        public override readonly int GetHashCode() => HashCode.Combine(X, Y);

        public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
        public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);
        public static Point operator *(Point a, Point b) => new(a.X * b.X, a.Y * b.Y);
        public static Point operator /(Point a, Point b) => new(a.X / b.X, a.Y / b.Y);
        public static bool operator ==(Point a, Point b) => a.Equals(b);
        public static bool operator !=(Point a, Point b) => !a.Equals(b);

        public override readonly string ToString() => $"{{X:{X} Y:{Y}}}";
    }
}
