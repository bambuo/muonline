// GodotClient/src/ItemIconLoader.cs
// Item slot icons: this data set has no standalone 2D icon atlas (those live
// in the missing Local/item.bmd references), so each item renders the texture
// referenced by its 3D model — the same OZJ/OZT pipeline the world uses.
// Textures are cached per model path.

using System.Collections.Generic;
using System.IO;
using Client.Data.BMD;
using Godot;

namespace MuGodotClient
{
    public static class ItemIconLoader
    {
        private static readonly Dictionary<string, Texture2D> Cache = new();

        /// <summary>Maps an item (group, number) onto a model whose texture
        /// becomes the slot icon; null when no known model matches.</summary>
        public static string ResolveModelPath(string dataRoot, byte group, byte number)
        {
            string Candidate(string dir, string prefix, int n) => $"{dataRoot}/{dir}/{prefix}{n:D2}.bmd";
            string result = (group, number) switch
            {
                (0, > 0) => Candidate("Item", "Sword", number),
                (7, > 0) => Candidate("Player", "HelmClass", number),
                (8, > 0) => Candidate("Player", "ArmorClass", number),
                (9, > 0) => Candidate("Player", "PantClass", number),
                (14, 0) => $"{dataRoot}/Item/EXPpotion_red.bmd",
                _ => null,
            };
            return result != null && File.Exists(result) ? result : null;
        }

        /// <summary>Loads (and caches) the first texture of the given model.</summary>
        public static async System.Threading.Tasks.Task<Texture2D> LoadAsync(string modelPath, string dataRoot)
        {
            if (modelPath == null)
                return null;
            if (Cache.TryGetValue(modelPath, out var cached) && GodotObject.IsInstanceValid(cached))
                return cached;

            var bmd = await new BMDReader().Load(modelPath);
            foreach (var mesh in bmd?.Meshes ?? [])
            {
                if (string.IsNullOrEmpty(mesh?.TexturePath))
                    continue;
                var texture = await BmdTextureLoader.LoadAsync(mesh.TexturePath, Path.GetDirectoryName(modelPath), dataRoot);
                if (texture != null)
                {
                    Cache[modelPath] = texture;
                    return texture;
                }
            }
            return null;
        }
    }
}
