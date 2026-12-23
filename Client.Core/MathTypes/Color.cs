// Client.Main/MathTypes/Color.cs
// Engine-agnostic replacement for Microsoft.Xna.Framework.Color.
// Packed-value layout matches XNA (R | G<<8 | B<<16 | A<<24) so GPU upload paths are bit-compatible.

using System;
using System.Numerics;

namespace Client.Main.MathTypes
{
    public partial struct Color : IEquatable<Color>
    {
        public uint PackedValue;

        public Color(uint packedValue)
        {
            PackedValue = packedValue;
        }

        public Color(int r, int g, int b)
        {
            PackedValue = Pack(r, g, b, 255);
        }

        public Color(int r, int g, int b, int a)
        {
            PackedValue = Pack(r, g, b, a);
        }

        public Color(float r, float g, float b)
            : this(r, g, b, 1f)
        {
        }

        public Color(float r, float g, float b, float a)
        {
            PackedValue = Pack(
                (int)MathF.Round(MathHelper.Clamp(r, 0f, 1f) * 255f),
                (int)MathF.Round(MathHelper.Clamp(g, 0f, 1f) * 255f),
                (int)MathF.Round(MathHelper.Clamp(b, 0f, 1f) * 255f),
                (int)MathF.Round(MathHelper.Clamp(a, 0f, 1f) * 255f));
        }

        public Color(Vector3 v)
            : this(v.X, v.Y, v.Z)
        {
        }

        public Color(Vector4 v)
            : this(v.X, v.Y, v.Z, v.W)
        {
        }

        public Color(Color c, float alpha)
        {
            PackedValue = Pack(c.R, c.G, c.B, (int)MathF.Round(MathHelper.Clamp(alpha, 0f, 1f) * 255f));
        }

        private static uint Pack(int r, int g, int b, int a)
        {
            return (uint)(r | (g << 8) | (b << 16) | (a << 24));
        }

        public byte R
        {
            readonly get => (byte)(PackedValue & 0xFF);
            set => PackedValue = (PackedValue & 0xFFFFFF00u) | value;
        }

        public byte G
        {
            readonly get => (byte)((PackedValue >> 8) & 0xFF);
            set => PackedValue = (PackedValue & 0xFFFF00FFu) | ((uint)value << 8);
        }

        public byte B
        {
            readonly get => (byte)((PackedValue >> 16) & 0xFF);
            set => PackedValue = (PackedValue & 0xFF00FFFFu) | ((uint)value << 16);
        }

        public byte A
        {
            readonly get => (byte)((PackedValue >> 24) & 0xFF);
            set => PackedValue = (PackedValue & 0x00FFFFFFu) | ((uint)value << 24);
        }

        // XNA-style fluent setters (R(byte)/G(byte)/...) are omitted: C# forbids
        // same-name members and the codebase has no call sites for them.

        public static Color Lerp(Color value1, Color value2, float amount)
        {
            amount = MathHelper.Clamp(amount, 0f, 1f);
            return new Color(
                (int)MathHelper.Lerp(value1.R, value2.R, amount),
                (int)MathHelper.Lerp(value1.G, value2.G, amount),
                (int)MathHelper.Lerp(value1.B, value2.B, amount),
                (int)MathHelper.Lerp(value1.A, value2.A, amount));
        }

        public static Color Multiply(Color value1, Color value2)
        {
            return new Color(
                (byte)(value1.R * value2.R / 255),
                (byte)(value1.G * value2.G / 255),
                (byte)(value1.B * value2.B / 255),
                (byte)(value1.A * value2.A / 255));
        }

        public static Color operator *(Color value1, Color value2) => Multiply(value1, value2);

        public static Color operator *(Color value, float scale)
        {
            scale = MathHelper.Clamp(scale, 0f, 1f);
            return new Color(
                (byte)(value.R * scale),
                (byte)(value.G * scale),
                (byte)(value.B * scale),
                (byte)(value.A * scale));
        }

        public readonly Vector3 ToVector3() => new(R / 255f, G / 255f, B / 255f);
        public readonly Vector4 ToVector4() => new(R / 255f, G / 255f, B / 255f, A / 255f);

        public static Color Transparent => new(0x00000000u);
        public static Color TransparentBlack => new(0x00000000u);
        public static Color Black => new(0xFF000000u);
        public static Color White => new(0xFFFFFFFFu);
        public static Color Red => new(0xFF0000FFu);
        public static Color Green => new(0xFF00FF00u);
        public static Color Blue => new(0xFFFF0000u);
        public static Color Yellow => new(0xFF00FFFFu);
        public static Color Cyan => new(0xFFFFFF00u);
        public static Color Magenta => new(0xFFFF00FFu);
        public static Color Gray => new(0xFF808080u);
        public static Color CornflowerBlue => new(0xFFED9564u);
        public static Color Orange => new(0xFF00A5FFu);
        public static Color LightGray => new(0xFFD3D3D3u);
        public static Color Gold => new(0xFF00D7FFu);
        public static Color WhiteSmoke => new(0xFFF5F5F5u);
        public static Color Silver => new(0xFFC0C0C0u);
        public static Color GreenYellow => new(0xFF2FFFADu);
        public static Color DarkSlateGray => new(0xFF4F4F2Fu);
        public static Color OrangeRed => new(0xFF0045FFu);
        public static Color LightGreen => new(0xFF90EE90u);
        public static Color LightBlue => new(0xFFE6D8ADu);
        public static Color Goldenrod => new(0xFF20A5DAu);
        public static Color LimeGreen => new(0xFF32CD32u);
        public static Color Lime => new(0xFF00FF00u);
        public static Color LightYellow => new(0xFFE0FFFFu);
        public static Color LightSlateGray => new(0xFF998877u);
        public static Color LightSkyBlue => new(0xFFFACE87u);
        public static Color LightPink => new(0xFFC1B6FFu);
        public static Color LightCoral => new(0xFF8080F0u);
        public static Color ForestGreen => new(0xFF228B22u);
        public static Color DeepSkyBlue => new(0xFFFFBF00u);
        public static Color DeepPink => new(0xFF9314FFu);
        public static Color DarkGreen => new(0xFF006400u);
        public static Color DarkGray => new(0xFFA9A9A9u);
        public static Color DarkGoldenrod => new(0xFF0B86B8u);
        public static Color CadetBlue => new(0xFFA09E5Fu);

        public readonly bool Equals(Color other) => PackedValue == other.PackedValue;

        public override readonly bool Equals(object obj) => obj is Color other && Equals(other);

        public override readonly int GetHashCode() => PackedValue.GetHashCode();

        public static bool operator ==(Color a, Color b) => a.PackedValue == b.PackedValue;
        public static bool operator !=(Color a, Color b) => a.PackedValue != b.PackedValue;

        public override readonly string ToString() => $"{{R:{R} G:{G} B:{B} A:{A}}}";
    }
}
