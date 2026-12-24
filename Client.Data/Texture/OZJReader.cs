using System.Text;

using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace Client.Data.Texture
{
    public class OZJReader : BaseReader<TextureData>
    {
        public const int MAX_WIDTH = 1024;
        public const int MAX_HEIGHT = 1024;

        protected override TextureData Read(byte[] buffer)
        {
            // 直接从缓冲区加载数据，无需额外转换为数组。
            var spanBuffer = buffer.AsSpan();

            // 直接从缓冲区读取格式信息。
            uint magicNumber = BitConverter.ToUInt32(spanBuffer.Slice(0, 4));
            short version = BitConverter.ToInt16(spanBuffer.Slice(4, 2));
            string format = Encoding.ASCII.GetString(spanBuffer.Slice(6, 4));

            bool isTopDownSort = BitConverter.ToBoolean(spanBuffer.Slice(17, 1));

            // 从缓冲区提取 JPEG 数据。
            var jpgBuffer = spanBuffer.Slice(24);

            using var image = Image.Load<Rgb24>(jpgBuffer);
            int jpegWidth = image.Width;
            int jpegHeight = image.Height;

            if (jpegWidth > MAX_WIDTH || jpegHeight > MAX_HEIGHT)
            {
                throw new FileLoadException($"Invalid OZJ Dimensions: Width={jpegWidth}, Height={jpegHeight}");
            }

            // 复制解码后的图像数据。
            var data = new byte[jpegWidth * jpegHeight * 3];
            image.CopyPixelDataTo(data);

            // 检查是否需要转换为自上而下的行顺序。
            if (!isTopDownSort)
            {
                int rowSize = jpegWidth * 3;
                for (int y = 0; y < jpegHeight; y++)
                {
                    int topIndex = y * rowSize;
                    int bottomIndex = (jpegHeight - y - 1) * rowSize;

                    for (int i = 0; i < rowSize; i++)
                    {
                        byte temp = data[topIndex + i];
                        data[topIndex + i] = data[bottomIndex + i];
                        data[bottomIndex + i] = temp;
                    }
                }
            }

            return new TextureData
            {
                Width = jpegWidth,
                Height = jpegHeight,
                Components = 3,
                Data = data,
                IsCompressed = false,
                Format = TextureSurfaceFormat.Color
            };
        }
    }
}
