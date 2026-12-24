// GodotClient/src/BmdTextureLoader.cs
// Shared BMD texture loading for the composite character (OZT/OZJ/OZD + DXT
// software decode through Godot ImageTexture). Extracted from the BmdModel
// spike so multi-part characters can reuse it without touching that file.

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Client.Data.Texture;
using Godot;

namespace MuGodotClient
{
    internal static class BmdTextureLoader
    {
        private static Texture2D _fallbackTexture;
        private static readonly Dictionary<string, Dictionary<string, string>> FolderFiles =
            new(StringComparer.Ordinal);

        public static Texture2D FallbackTexture
        {
            get
            {
                if (_fallbackTexture != null) return _fallbackTexture;
                var img = Image.CreateEmpty(4, 4, false, Image.Format.Rgba8);
                img.Fill(new Color(0.7f, 0.7f, 0.7f, 1f));
                _fallbackTexture = ImageTexture.CreateFromImage(img);
                return _fallbackTexture;
            }
        }

        // BMDs usually reference "xxx.jpg" while the packed file is "xxx.ozt"/"xxx.ozj".
        private static readonly string[] Extensions = [".ozt", ".ozj", ".ozd", ".tga", ".jpg", ".bmp", ".png"];

        public static async Task<Texture2D> LoadAsync(string texturePath, string bmdDir, string dataRoot,
            IReadOnlyDictionary<string, string> siblingFiles = null)
        {
            string raw = texturePath.Replace('\\', '/');
            string stem = Path.GetFileNameWithoutExtension(raw);
            string dir = Path.GetDirectoryName(raw);

            if (!string.IsNullOrEmpty(dir))
            {
                foreach (string ext in Extensions)
                {
                    var tex = await TryLoadFileAsync(Path.Combine(dataRoot, dir, stem + ext));
                    if (tex != null)
                        return tex;
                }
            }

            foreach (string ext in Extensions)
            {
                string name = stem + ext;
                string path;
                if (siblingFiles == null)
                    path = Path.Combine(bmdDir, name);
                else if (!siblingFiles.TryGetValue(name, out path))
                    continue;

                var tex = await TryLoadFileAsync(path);
                if (tex != null)
                    return tex;
            }

            // 道具图标常引用 Item/texture 下的贴图，头盔等旧模型也可能引用
            // Player 贴图。逐个常见素材目录回退，避免真实图标退化成灰白底模。
            foreach (string folder in new[] { "Item/texture", "Item", "Player", "NPC", "Monster" })
            {
                string normalizedFolder = folder.Replace('/', Path.DirectorySeparatorChar);
                var tex = await TryLoadFromFolderAsync(Path.Combine(dataRoot, normalizedFolder), stem);
                if (tex != null)
                    return tex;
            }

            GD.PrintErr($"texture not found: '{texturePath}' (bmdDir={bmdDir})");
            return FallbackTexture;
        }

        private static async Task<Texture2D> TryLoadFromFolderAsync(string folder, string stem)
        {
            if (!Directory.Exists(folder))
                return null;

            Dictionary<string, string> files;
            lock (FolderFiles)
            {
                if (!FolderFiles.TryGetValue(folder, out files))
                {
                    files = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    foreach (string file in Directory.EnumerateFiles(folder))
                        files.TryAdd(Path.GetFileName(file), file);
                    FolderFiles.Add(folder, files);
                }
            }

            foreach (string ext in Extensions)
            {
                if (files.TryGetValue(stem + ext, out string path))
                {
                    var texture = await TryLoadFileAsync(path);
                    if (texture != null)
                        return texture;
                }
            }
            return null;
        }

        internal static async Task<Texture2D> TryLoadFileAsync(string path)
        {
            if (!File.Exists(path))
                return null;
            try
            {
                TextureData data;
                string ext = Path.GetExtension(path).ToLowerInvariant();
                if (ext == ".ozt") data = await new OZTReader().Load(path);
                else if (ext == ".ozj") data = await new OZJReader().Load(path);
                else if (ext == ".ozd") data = await new OZDReader().Load(path);
                else
                {
                    var image = Image.LoadFromFile(path);
                    return image == null ? null : ImageTexture.CreateFromImage(image);
                }

                if (data.IsCompressed)
                    return DecodeCompressed(data);

                // OZJ readers emit tightly packed RGB24; convert to RGBA8 for Godot.
                byte[] rgba = data.Components == 3
                    ? Rgb24ToRgba(data.Data, data.Width * data.Height)
                    : PadToSize(data.Data, data.Width * data.Height * 4);
                var img = Image.CreateFromData(data.Width, data.Height, false, Image.Format.Rgba8, rgba);
                return ImageTexture.CreateFromImage(img);
            }
            catch (Exception e)
            {
                GD.PrintErr($"texture load failed {path}: {e.Message}");
                return null;
            }
        }

        private static byte[] Rgb24ToRgba(byte[] rgb, int pixelCount)
        {
            var rgba = new byte[pixelCount * 4];
            for (int i = 0; i < pixelCount; i++)
            {
                rgba[i * 4 + 0] = rgb[i * 3 + 0];
                rgba[i * 4 + 1] = rgb[i * 3 + 1];
                rgba[i * 4 + 2] = rgb[i * 3 + 2];
                rgba[i * 4 + 3] = 255;
            }
            return rgba;
        }

        // OZT pads dimensions up to power-of-two but may keep the raw pixel count;
        // Godot requires the buffer to match width*height*4 exactly.
        private static byte[] PadToSize(byte[] src, int required)
        {
            if (src.Length == required)
                return src;
            var dst = new byte[required];
            Array.Copy(src, dst, Math.Min(src.Length, required));
            return dst;
        }

        private static Texture2D DecodeCompressed(TextureData data)
        {
            byte[] rgba = data.Format switch
            {
                TextureSurfaceFormat.Dxt1 => DxtDecoder.DecompressDXT1(data.Data, data.Width, data.Height),
                TextureSurfaceFormat.Dxt3 => DxtDecoder.DecompressDXT3(data.Data, data.Width, data.Height),
                _ => DxtDecoder.DecompressDXT5(data.Data, data.Width, data.Height),
            };
            var img = Image.CreateFromData(data.Width, data.Height, false, Image.Format.Rgba8, rgba);
            return ImageTexture.CreateFromImage(img);
        }
    }
}
