// Client.Main/MathTypes/BoundingBox.cs
// Engine-agnostic replacement for Microsoft.Xna.Framework.BoundingBox / Ray / ContainmentType.

using System;
using System.Numerics;

namespace Client.Main.MathTypes
{
    public enum ContainmentType
    {
        Disjoint = 0,
        Contains = 1,
        Intersects = 2
    }

    public partial struct BoundingBox : IEquatable<BoundingBox>
    {
        public Vector3 Min;
        public Vector3 Max;

        public const int CornerCount = 8;

        public BoundingBox(Vector3 min, Vector3 max)
        {
            Min = min;
            Max = max;
        }

        public static BoundingBox CreateFromPoints(ReadOnlySpan<Vector3> points)
        {
            Vector3 min = new(float.MaxValue);
            Vector3 max = new(float.MinValue);

            foreach (ref readonly Vector3 p in points)
            {
                min = Vector3.Min(min, p);
                max = Vector3.Max(max, p);
            }

            return new BoundingBox(min, max);
        }

        public static BoundingBox CreateMerged(BoundingBox original, BoundingBox additional)
        {
            return new BoundingBox(
                Vector3.Min(original.Min, additional.Min),
                Vector3.Max(original.Max, additional.Max));
        }

        public readonly ContainmentType Contains(BoundingBox box)
        {
            if (Max.X < box.Min.X || Min.X > box.Max.X ||
                Max.Y < box.Min.Y || Min.Y > box.Max.Y ||
                Max.Z < box.Min.Z || Min.Z > box.Max.Z)
            {
                return ContainmentType.Disjoint;
            }

            if (Min.X <= box.Min.X && Max.X >= box.Max.X &&
                Min.Y <= box.Min.Y && Max.Y >= box.Max.Y &&
                Min.Z <= box.Min.Z && Max.Z >= box.Max.Z)
            {
                return ContainmentType.Contains;
            }

            return ContainmentType.Intersects;
        }

        public readonly ContainmentType Contains(Vector3 point)
        {
            if (point.X < Min.X || point.X > Max.X ||
                point.Y < Min.Y || point.Y > Max.Y ||
                point.Z < Min.Z || point.Z > Max.Z)
            {
                return ContainmentType.Disjoint;
            }

            return ContainmentType.Contains;
        }

        public readonly bool Intersects(BoundingBox box) => Contains(box) != ContainmentType.Disjoint;

        public readonly Vector3[] GetCorners()
        {
            return
            [
                new Vector3(Min.X, Max.Y, Max.Z),
                new Vector3(Max.X, Max.Y, Max.Z),
                new Vector3(Max.X, Min.Y, Max.Z),
                new Vector3(Min.X, Min.Y, Max.Z),
                new Vector3(Min.X, Max.Y, Min.Z),
                new Vector3(Max.X, Max.Y, Min.Z),
                new Vector3(Max.X, Min.Y, Min.Z),
                new Vector3(Min.X, Min.Y, Min.Z),
            ];
        }

        public readonly bool Equals(BoundingBox other) => Min.Equals(other.Min) && Max.Equals(other.Max);

        public override readonly bool Equals(object obj) => obj is BoundingBox other && Equals(other);

        public override readonly int GetHashCode() => HashCode.Combine(Min, Max);

        public static bool operator ==(BoundingBox a, BoundingBox b) => a.Equals(b);
        public static bool operator !=(BoundingBox a, BoundingBox b) => !a.Equals(b);

        public override readonly string ToString() => $"{{Min:{Min} Max:{Max}}}";
    }

    public partial struct Ray : IEquatable<Ray>
    {
        public Vector3 Position;
        public Vector3 Direction;

        public Ray(Vector3 position, Vector3 direction)
        {
            Position = position;
            Direction = direction;
        }

        public readonly float? Intersects(BoundingBox box)
        {
            // Slab method equivalent to the XNA implementation:
            // returns entry distance, 0 when the origin is inside the box.
            float overallMin = float.MinValue, overallMax = float.MaxValue;
            bool anyHit = false;

            void Slab(float pos, float dir, float min, float max)
            {
                if (MathF.Abs(dir) >= 1e-8f)
                {
                    float t1 = (min - pos) / dir;
                    float t2 = (max - pos) / dir;
                    if (t1 > t2) (t1, t2) = (t2, t1);
                    overallMin = MathF.Max(overallMin, t1);
                    overallMax = MathF.Min(overallMax, t2);
                    anyHit = true;
                }
            }

            Slab(Position.X, Direction.X, box.Min.X, box.Max.X);
            Slab(Position.Y, Direction.Y, box.Min.Y, box.Max.Y);
            Slab(Position.Z, Direction.Z, box.Min.Z, box.Max.Z);

            if (!anyHit)
                return ContainsPoint(box, Position) ? 0f : null;

            if (overallMin > overallMax)
                return null;

            return overallMin;
        }

        private static bool ContainsPoint(BoundingBox box, Vector3 p)
            => p.X >= box.Min.X && p.X <= box.Max.X
            && p.Y >= box.Min.Y && p.Y <= box.Max.Y
            && p.Z >= box.Min.Z && p.Z <= box.Max.Z;

        public readonly bool Equals(Ray other) => Position.Equals(other.Position) && Direction.Equals(other.Direction);

        public override readonly bool Equals(object obj) => obj is Ray other && Equals(other);

        public override readonly int GetHashCode() => HashCode.Combine(Position, Direction);

        public static bool operator ==(Ray a, Ray b) => a.Equals(b);
        public static bool operator !=(Ray a, Ray b) => !a.Equals(b);

        public override readonly string ToString() => $"{{Position:{Position} Direction:{Direction}}}";
    }
}
