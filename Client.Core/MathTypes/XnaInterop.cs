// Client.Main/MathTypes/XnaInterop.cs
// Boundary glue between the engine-agnostic math types (System.Numerics + Client.Main.MathTypes)
// and the MonoGame types that remain during the migration window.
//
// MIGRATION NOTE: this entire file is MonoGame-only glue and gets deleted when the
// Godot port drops the MonoGame dependency. Conversions live in partial continuations
// of the MathTypes so call sites compile without changes (implicit conversions),
// while the type definitions themselves stay engine-free.

using System.Numerics;
using XnaVector2 = Microsoft.Xna.Framework.Vector2;
using XnaVector3 = Microsoft.Xna.Framework.Vector3;
using XnaVector4 = Microsoft.Xna.Framework.Vector4;
using XnaMatrix = Microsoft.Xna.Framework.Matrix;
using XnaQuaternion = Microsoft.Xna.Framework.Quaternion;
using XnaColor = Microsoft.Xna.Framework.Color;
using XnaRectangle = Microsoft.Xna.Framework.Rectangle;
using XnaPoint = Microsoft.Xna.Framework.Point;
using XnaBoundingBox = Microsoft.Xna.Framework.BoundingBox;
using XnaRay = Microsoft.Xna.Framework.Ray;
using XnaBoundingFrustum = Microsoft.Xna.Framework.BoundingFrustum;
using XnaContainmentType = Microsoft.Xna.Framework.ContainmentType;

namespace Client.Main.MathTypes
{
    /// <summary>
    /// Delegating wrapper over the MonoGame BoundingFrustum for the few render-side
    /// culling call sites. Replaced by Godot's own culling during the engine port.
    /// </summary>
    public sealed class BoundingFrustum
    {
        private readonly XnaBoundingFrustum _inner;

        public BoundingFrustum(Matrix4x4 matrix)
        {
            _inner = new XnaBoundingFrustum(matrix.ToXna());
        }

        // Named Matrix4x4 (not Matrix) on purpose: the batch rename already
        // retyped member access on these call sites.
        public Matrix4x4 Matrix4x4
        {
            get => _inner.Matrix.ToNumerics();
            set => _inner.Matrix = value.ToXna();
        }

        public ContainmentType Contains(BoundingBox box) => (ContainmentType)_inner.Contains(box);

        public bool Intersects(BoundingBox box) => _inner.Intersects(box);
    }

    public partial struct Color
    {
        public static implicit operator XnaColor(Color c) => new(c.PackedValue);
        public static implicit operator Color(XnaColor c) => new(c.PackedValue);
    }

    public partial struct Rectangle
    {
        public static implicit operator XnaRectangle(Rectangle r) => new(r.X, r.Y, r.Width, r.Height);
        public static implicit operator Rectangle(XnaRectangle r) => new(r.X, r.Y, r.Width, r.Height);
    }

    public partial struct Point
    {
        public static implicit operator XnaPoint(Point p) => new(p.X, p.Y);
        public static implicit operator Point(XnaPoint p) => new(p.X, p.Y);
    }

    public partial struct BoundingBox
    {
        public static implicit operator XnaBoundingBox(BoundingBox b) => new(b.Min.ToXna(), b.Max.ToXna());
        public static implicit operator BoundingBox(XnaBoundingBox b) => new(b.Min.ToNumerics(), b.Max.ToNumerics());
    }

    public partial struct Ray
    {
        public static implicit operator XnaRay(Ray r) => new(r.Position.ToXna(), r.Direction.ToXna());
        public static implicit operator Ray(XnaRay r) => new(r.Position.ToNumerics(), r.Direction.ToNumerics());
    }

    /// <summary>
    /// XNA-compatible instance-method syntax on System.Numerics types.
    /// </summary>
    public static class NumericsExtensions
    {
        public static void Normalize(this ref Vector2 value) => value = Vector2.Normalize(value);
        public static void Normalize(this ref Vector3 value) => value = Vector3.Normalize(value);
        public static void Normalize(this ref Vector4 value) => value = Vector4.Normalize(value);

        public static void Invert(this ref Matrix4x4 value)
        {
            if (!Matrix4x4.Invert(value, out Matrix4x4 inverted))
                throw new System.InvalidOperationException("Matrix is not invertible.");
            value = inverted;
        }

        public static void Transpose(this ref Matrix4x4 value) => value = Matrix4x4.Transpose(value);

        public static float Length(this Vector2 value) => value.Length();
        public static float Length(this Vector3 value) => value.Length();
        public static float LengthSquared(this Vector2 value) => value.LengthSquared();
        public static float LengthSquared(this Vector3 value) => value.LengthSquared();
    }

    /// <summary>
    /// Explicit vector/matrix conversions across the boundary (kept explicit on purpose:
    /// System.Numerics and XNA vectors have heavily overlapping surface area, implicit
    /// conversions would make overload resolution ambiguous).
    /// </summary>
    public static class VectorInteropExtensions
    {
        public static XnaVector2 ToXna(this System.Numerics.Vector2 v) => new(v.X, v.Y);
        public static XnaVector3 ToXna(this System.Numerics.Vector3 v) => new(v.X, v.Y, v.Z);
        public static XnaVector4 ToXna(this System.Numerics.Vector4 v) => new(v.X, v.Y, v.Z, v.W);
        public static XnaMatrix ToXna(this System.Numerics.Matrix4x4 m) => new(m.M11, m.M12, m.M13, m.M14, m.M21, m.M22, m.M23, m.M24, m.M31, m.M32, m.M33, m.M34, m.M41, m.M42, m.M43, m.M44);
        public static XnaQuaternion ToXna(this System.Numerics.Quaternion q) => new(q.X, q.Y, q.Z, q.W);

        public static System.Numerics.Vector2 ToNumerics(this XnaVector2 v) => new(v.X, v.Y);
        public static System.Numerics.Vector3 ToNumerics(this XnaVector3 v) => new(v.X, v.Y, v.Z);
        public static System.Numerics.Vector4 ToNumerics(this XnaVector4 v) => new(v.X, v.Y, v.Z, v.W);
        public static System.Numerics.Matrix4x4 ToNumerics(this XnaMatrix m) => new(m.M11, m.M12, m.M13, m.M14, m.M21, m.M22, m.M23, m.M24, m.M31, m.M32, m.M33, m.M34, m.M41, m.M42, m.M43, m.M44);
        public static System.Numerics.Quaternion ToNumerics(this XnaQuaternion q) => new(q.X, q.Y, q.Z, q.W);

        public static XnaVector3[] ToXnaArray(this System.Numerics.Vector3[] array)
        {
            var result = new XnaVector3[array.Length];
            for (int i = 0; i < array.Length; i++)
                result[i] = new XnaVector3(array[i].X, array[i].Y, array[i].Z);
            return result;
        }

        public static XnaVector4[] ToXnaArray(this System.Numerics.Vector4[] array)
        {
            var result = new XnaVector4[array.Length];
            for (int i = 0; i < array.Length; i++)
                result[i] = new XnaVector4(array[i].X, array[i].Y, array[i].Z, array[i].W);
            return result;
        }
    }
}
