using System;

using System.Numerics;
namespace MuGodotClient
{
    /// <summary>
    /// 面向不支持原生 DXT（S3TC）纹理压缩的平台（如 Android）的软件解压实现。
    /// 支持 DXT1、DXT3 与 DXT5 格式。
    /// </summary>
    public static class DxtDecoder
    {
    private struct Color(int r, int g, int b, int a = 255)
    {
        public byte R { get; set; } = (byte)r;
        public byte G { get; set; } = (byte)g;
        public byte B { get; set; } = (byte)b;
        public byte A { get; set; } = (byte)a;
    }


        /// <summary>将 DXT1 压缩纹理数据解压为 RGBA8888 格式。</summary>
        /// <param name="data">DXT1 压缩字节数据。</param>
        /// <param name="width">纹理宽度（像素）。</param>
        /// <param name="height">纹理高度（像素）。</param>
        /// <returns>解压后的 RGBA8888 字节数组。</returns>
        public static byte[] DecompressDXT1(byte[] data, int width, int height)
        {
            byte[] rgba = new byte[width * height * 4];
            int offset = 0;

            for (int y = 0; y < height; y += 4)
            {
                for (int x = 0; x < width; x += 4)
                {
                    DecompressBlockDXT1(x, y, data, offset, rgba, width);
                    offset += 8; // DXT1 块为 8 字节
                }
            }
            return rgba;
        }

        /// <summary>将 DXT3 压缩纹理数据解压为 RGBA8888 格式。</summary>
        /// <param name="data">DXT3 压缩字节数据。</param>
        /// <param name="width">纹理宽度（像素）。</param>
        /// <param name="height">纹理高度（像素）。</param>
        /// <returns>解压后的 RGBA8888 字节数组。</returns>
        public static byte[] DecompressDXT3(byte[] data, int width, int height)
        {
            byte[] rgba = new byte[width * height * 4];
            int offset = 0;

            for (int y = 0; y < height; y += 4)
            {
                for (int x = 0; x < width; x += 4)
                {
                    DecompressBlockDXT3(x, y, data, offset, rgba, width);
                    offset += 16; // DXT3 块为 16 字节（8 字节 Alpha + 8 字节颜色）
                }
            }
            return rgba;
        }

        /// <summary>将 DXT5 压缩纹理数据解压为 RGBA8888 格式。</summary>
        /// <param name="data">DXT5 压缩字节数据。</param>
        /// <param name="width">纹理宽度（像素）。</param>
        /// <param name="height">纹理高度（像素）。</param>
        /// <returns>解压后的 RGBA8888 字节数组。</returns>
        public static byte[] DecompressDXT5(byte[] data, int width, int height)
        {
            byte[] rgba = new byte[width * height * 4];
            int offset = 0;

            for (int y = 0; y < height; y += 4)
            {
                for (int x = 0; x < width; x += 4)
                {
                    DecompressBlockDXT5(x, y, data, offset, rgba, width);
                    offset += 16; // DXT5 块为 16 字节（8 字节 Alpha + 8 字节颜色）
                }
            }
            return rgba;
        }

        private static void DecompressBlockDXT1(int x, int y, byte[] data, int offset, byte[] rgba, int width)
        {
            ushort c0 = BitConverter.ToUInt16(data, offset);
            ushort c1 = BitConverter.ToUInt16(data, offset + 2);
            uint lookup = BitConverter.ToUInt32(data, offset + 4);

            Color[] colors = new Color[4];
            colors[0] = Unpack565(c0);
            colors[1] = Unpack565(c1);

            if (c0 > c1)
            {
                colors[2] = Lerp(colors[0], colors[1], 1f / 3f);
                colors[3] = Lerp(colors[0], colors[1], 2f / 3f);
            }
            else
            {
                colors[2] = Lerp(colors[0], colors[1], 0.5f);
                colors[3] = new Color(0, 0, 0, 0); // 透明
            }

            for (int by = 0; by < 4; by++)
            {
                for (int bx = 0; bx < 4; bx++)
                {
                    int code = (int)(lookup & 3);
                    lookup >>= 2;

                    Color final = colors[code];
                    SetPixel(rgba, x + bx, y + by, width, final);
                }
            }
        }

        private static void DecompressBlockDXT3(int x, int y, byte[] data, int offset, byte[] rgba, int width)
        {
            // Alpha 块（8 字节）——每个像素 4 位 Alpha
            ulong alphaData = BitConverter.ToUInt64(data, offset);

            // 颜色块位于 8 字节 Alpha 数据之后
            int colorOffset = offset + 8;
            ushort c0 = BitConverter.ToUInt16(data, colorOffset);
            ushort c1 = BitConverter.ToUInt16(data, colorOffset + 2);
            uint lookup = BitConverter.ToUInt32(data, colorOffset + 4);

            Color[] colors = new Color[4];
            colors[0] = Unpack565(c0);
            colors[1] = Unpack565(c1);
            colors[2] = Lerp(colors[0], colors[1], 1f / 3f);
            colors[3] = Lerp(colors[0], colors[1], 2f / 3f);

            for (int by = 0; by < 4; by++)
            {
                for (int bx = 0; bx < 4; bx++)
                {
                    int code = (int)(lookup & 3);
                    lookup >>= 2;

                    // 提取 4 位 Alpha
                    int alphaIndex = (by * 4) + bx;
                    int alpha4 = (int)((alphaData >> (alphaIndex * 4)) & 0xF);
                    int alpha8 = (alpha4 << 4) | alpha4; // 扩展到 8 位

                    Color final = colors[code];
                    final.A = (byte)alpha8;

                    SetPixel(rgba, x + bx, y + by, width, final);
                }
            }
        }

        private static void DecompressBlockDXT5(int x, int y, byte[] data, int offset, byte[] rgba, int width)
        {
            // Alpha 块（8 字节）——插值 Alpha
            byte a0 = data[offset];
            byte a1 = data[offset + 1];
            ulong alphaLookup = BitConverter.ToUInt64(data, offset) >> 16; // 跳过 a0、a1

            float[] alphas = new float[8];
            alphas[0] = a0;
            alphas[1] = a1;

            if (a0 > a1)
            {
                for (int i = 2; i < 8; i++)
                    alphas[i] = ((8 - i) * a0 + (i - 1) * a1) / 7f;
            }
            else
            {
                for (int i = 2; i < 6; i++)
                    alphas[i] = ((6 - i) * a0 + (i - 1) * a1) / 5f;
                alphas[6] = 0;
                alphas[7] = 255;
            }

            // 颜色块位于 8 字节 Alpha 数据之后
            int colorOffset = offset + 8;
            ushort c0 = BitConverter.ToUInt16(data, colorOffset);
            ushort c1 = BitConverter.ToUInt16(data, colorOffset + 2);
            uint colorLookup = BitConverter.ToUInt32(data, colorOffset + 4);

            Color[] colors = new Color[4];
            colors[0] = Unpack565(c0);
            colors[1] = Unpack565(c1);
            colors[2] = Lerp(colors[0], colors[1], 1f / 3f);
            colors[3] = Lerp(colors[0], colors[1], 2f / 3f);

            for (int by = 0; by < 4; by++)
            {
                for (int bx = 0; bx < 4; bx++)
                {
                    int alphaCode = (int)(alphaLookup & 7);
                    alphaLookup >>= 3;

                    int colorCode = (int)(colorLookup & 3);
                    colorLookup >>= 2;

                    Color final = colors[colorCode];
                    final.A = (byte)alphas[alphaCode];

                    SetPixel(rgba, x + bx, y + by, width, final);
                }
            }
        }

        /// <summary>将 RGB565 格式解包为 Color（RGBA8888）。</summary>
        /// <param name="c">RGB565 像素值。</param>
        /// <returns>对应的 RGBA 颜色。</returns>
        private static Color Unpack565(ushort c)
        {
            return new Color(
                (c & 0xF800) >> 8,  // 红色：位 11-15
                (c & 0x07E0) >> 3,  // 绿色：位 5-10
                (c & 0x001F) << 3   // 蓝色：位 0-4
            );
        }

        /// <summary>计算两个颜色之间的线性插值。</summary>
        /// <param name="c1">起始颜色。</param>
        /// <param name="c2">结束颜色。</param>
        /// <param name="amount">插值比例（0～1）。</param>
        /// <returns>插值后的颜色。</returns>
        private static Color Lerp(Color c1, Color c2, float amount)
        {
            float inv = 1f - amount;
            return new Color(
                (int)(c1.R * inv + c2.R * amount),
                (int)(c1.G * inv + c2.G * amount),
                (int)(c1.B * inv + c2.B * amount)
            );
        }

        /// <summary>把像素写入 RGBA 输出缓冲区。</summary>
        /// <param name="buffer">目标 RGBA8888 缓冲区。</param>
        /// <param name="width">纹理宽度，用于计算目标偏移。</param>
        /// <param name="x">像素横坐标。</param>
        /// <param name="y">像素纵坐标。</param>
        /// <param name="color">要写入的颜色。</param>
        private static void SetPixel(byte[] rgba, int x, int y, int width, Color c)
        {
            // DXT 以 4×4 块为单位处理，纹理可能带有填充；这里假定传入的宽高与纹理尺寸一致。
            int idx = (y * width + x) * 4;
            if (idx + 3 < rgba.Length)
            {
                rgba[idx] = c.R;
                rgba[idx + 1] = c.G;
                rgba[idx + 2] = c.B;
                rgba[idx + 3] = c.A;
            }
        }
    }
}
