// Client.Main/MathTypes/Rectangle.cs
// Engine-agnostic replacement for Microsoft.Xna.Framework.Rectangle.

using System;

namespace Client.Main.MathTypes
{
    public partial struct Rectangle : IEquatable<Rectangle>
    {
        public int X;
        public int Y;
        public int Width;
        public int Height;

        public static Rectangle Empty => default;

        public Rectangle(int x, int y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public Rectangle(Point location, Point size)
            : this(location.X, location.Y, size.X, size.Y)
        {
        }

        public readonly int Left => X;
        public readonly int Right => X + Width;
        public readonly int Top => Y;
        public readonly int Bottom => Y + Height;
        public readonly Point Location => new(X, Y);
        public readonly Point Center => new(X + Width / 2, Y + Height / 2);
        public readonly Point Size => new(Width, Height);
        public readonly bool IsEmpty => Width == 0 && Height == 0 && X == 0 && Y == 0;

        public static Rectangle Intersect(Rectangle value1, Rectangle value2)
        {
            int left = Math.Max(value1.Left, value2.Left);
            int top = Math.Max(value1.Top, value2.Top);
            int right = Math.Min(value1.Right, value2.Right);
            int bottom = Math.Min(value1.Bottom, value2.Bottom);

            if (left >= right || top >= bottom)
                return Empty;

            return new Rectangle(left, top, right - left, bottom - top);
        }

        public static Rectangle Union(Rectangle value1, Rectangle value2)
        {
            int left = Math.Min(value1.Left, value2.Left);
            int top = Math.Min(value1.Top, value2.Top);
            int right = Math.Max(value1.Right, value2.Right);
            int bottom = Math.Max(value1.Bottom, value2.Bottom);

            return new Rectangle(left, top, right - left, bottom - top);
        }

        public readonly bool Contains(int x, int y)
            => x >= Left && x < Right && y >= Top && y < Bottom;

        public readonly bool Contains(float x, float y)
            => x >= Left && x < Right && y >= Top && y < Bottom;

        public readonly bool Contains(System.Numerics.Vector2 value) => Contains(value.X, value.Y);

        public readonly bool Contains(Point value) => Contains(value.X, value.Y);

        public readonly bool Contains(Rectangle value)
            => value.Left >= Left && value.Right <= Right && value.Top >= Top && value.Bottom <= Bottom;

        public readonly bool Intersects(Rectangle value)
            => value.Left < Right && value.Right > Left && value.Top < Bottom && value.Bottom > Top;

        public void Offset(int offsetX, int offsetY)
        {
            X += offsetX;
            Y += offsetY;
        }

        public void Offset(Point offset) => Offset(offset.X, offset.Y);

        public void Inflate(int horizontalAmount, int verticalAmount)
        {
            X -= horizontalAmount;
            Y -= verticalAmount;
            Width += horizontalAmount * 2;
            Height += verticalAmount * 2;
        }

        public readonly bool Equals(Rectangle other)
            => X == other.X && Y == other.Y && Width == other.Width && Height == other.Height;

        public override readonly bool Equals(object obj) => obj is Rectangle other && Equals(other);

        public override readonly int GetHashCode() => HashCode.Combine(X, Y, Width, Height);

        public static bool operator ==(Rectangle a, Rectangle b) => a.Equals(b);
        public static bool operator !=(Rectangle a, Rectangle b) => !a.Equals(b);

        public override readonly string ToString() => $"{{X:{X} Y:{Y} Width:{Width} Height:{Height}}}";
    }
}
