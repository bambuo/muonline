// GodotClient/src/TerrainSpike.cs
// Spike: renders a MU world terrain (256x256 tiles) from raw client data.
// EncTerrain*.map -> tile indices, TerrainHeight.OZB -> heights, per-texture surfaces.

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Client.Data.MAP;
using Client.Data.OZB;
using Client.Data.Texture;
using Godot;

namespace MuGodotClient
{
    public partial class TerrainSpike : MeshInstance3D
    {
        public const int Size = 256;
        public const float Scale = 100f;

        private static readonly Dictionary<int, string> TileFiles = new()
        {
            { 0, "TileGrass01.ozj" }, { 1, "TileGrass02.ozj" },
            { 2, "TileGround01.ozj" }, { 3, "TileGround02.ozj" }, { 4, "TileGround03.ozj" },
            { 5, "TileWater01.ozj" }, { 6, "TileWood01.ozj" },
            { 7, "TileRock01.ozj" }, { 8, "TileRock02.ozj" }, { 9, "TileRock03.ozj" },
            { 10, "TileRock04.ozj" }, { 11, "TileRock05.ozj" }, { 12, "TileRock06.ozj" },
            { 13, "TileRock07.ozj" },
            { 30, "TileGrass01.ozt" }, { 31, "TileGrass02.ozt" }, { 32, "TileGrass03.ozt" },
        };

        private OZB _height;

        // Terrain height (MU z-up -> Godot y-up after the mesh remap) at a tile corner.
        public float SampleHeight(int x, int y)
        {
            if (_height?.Data == null || x < 0 || y < 0 || x >= Size || y >= Size)
                return 0f;
            return _height.Data[Math.Min(y, Size - 1) * Size + Math.Min(x, Size - 1)].R;
        }

        public async Task LoadAsync(string worldFolder)
        {
            var map = await new MapReader().Load(Path.Combine(worldFolder, "EncTerrain1.map"));
            OZB height = null;
            var heightPath = Path.Combine(worldFolder, "TerrainHeight.OZB");
            if (File.Exists(heightPath))
                height = await new OZBReader().Load(heightPath);
            _height = height;

            float HeightAt(int x, int y) => SampleHeight(x, y);

            // Dual-layer terrain, mirroring TerrainRenderer.RenderTile (Client.Main/
            // Controls/Terrain/TerrainRenderer.cs:911-933): sample the 4 tile-corner
            // alphas; fully-opaque tiles draw Layer2 alone, otherwise Layer1 is the
            // opaque base and Layer2 is drawn again as an alpha-blended overlay
            // whose per-corner blend factor is the corner alpha (NonPremultiplied
            // blending there; Godot equivalent: transparent material + vertex-color
            // alpha). Group by (texture, isAlphaOverlay) -> one surface each.
            byte AlphaAt(int x, int y)
            {
                if (map.Alpha == null || x < 0 || y < 0 || x >= Size || y >= Size)
                    return 0;
                return map.Alpha[Math.Min(y, Size - 1) * Size + Math.Min(x, Size - 1)];
            }

            int ResolveTexture(int tex, int fallback)
            {
                if (!TileFiles.ContainsKey(tex) && (tex < 14 || tex > 29))
                    return fallback;
                return tex;
            }

            var groups = new Dictionary<(int tex, bool alphaLayer), List<(int x, int y, byte a1, byte a2, byte a3, byte a4)>>();
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    int i = y * Size + x;
                    byte a1 = AlphaAt(x, y), a2 = AlphaAt(x + 1, y);
                    byte a3 = AlphaAt(x + 1, y + 1), a4 = AlphaAt(x, y + 1);
                    bool isOpaque = (a1 & a2 & a3 & a4) == 255;
                    bool hasAlpha = (a1 | a2 | a3 | a4) != 0;

                    void Add(int tex, bool alphaLayer)
                    {
                        tex = ResolveTexture(tex, map.Layer1[i]);
                        var key = (tex, alphaLayer);
                        if (!groups.TryGetValue(key, out var list))
                            groups[key] = list = new();
                        list.Add((x, y, a1, a2, a3, a4));
                    }

                    if (isOpaque)
                    {
                        Add(map.Layer2[i], alphaLayer: false);
                    }
                    else
                    {
                        Add(map.Layer1[i], alphaLayer: false);
                        if (hasAlpha)
                            Add(map.Layer2[i], alphaLayer: true);
                    }
                }
            }

            var textures = new Dictionary<string, Texture2D>();
            var arrMesh = new ArrayMesh();
            int surfaces = 0, alphaSurfaces = 0;
            foreach (var ((texIdx, alphaLayer), tiles) in groups)
            {
                string file = TileFiles.TryGetValue(texIdx, out var f) ? f : $"ExtTile{texIdx - 13:00}.ozj";
                string path = Path.Combine(worldFolder, file);
                if (!textures.TryGetValue(file, out var texture))
                {
                    texture = await LoadTextureAsync(path);
                    textures[file] = texture;
                }
                if (texture == null)
                    continue;

                int vertCount = tiles.Count * 4;
                var positions = new Vector3[vertCount];
                var normals = new Vector3[vertCount];
                var uvs = new Vector2[vertCount];
                var colors = new Color[vertCount];
                var indices = new int[tiles.Count * 6];

                // Lift the blended overlay slightly so it wins the depth test over
                // the co-planar base quad (the original relies on drawing the alpha
                // pass after the opaque one with equal Z).
                float lift = alphaLayer ? 1.5f : 0f;

                int v = 0, t = 0;
                foreach (var tile in tiles)
                {
                    int x = tile.x, y = tile.y;
                    float wx = x * Scale, wy = y * Scale;
                    // MU ground plane is (x, y) with Z up -> remap to Godot (x, -z) with Y up.
                    Vector3 p0 = new(wx, HeightAt(x, y) + lift, wy);
                    Vector3 p1 = new(wx + Scale, HeightAt(x + 1, y) + lift, wy);
                    Vector3 p2 = new(wx + Scale, HeightAt(x + 1, y + 1) + lift, wy + Scale);
                    Vector3 p3 = new(wx, HeightAt(x, y + 1) + lift, wy + Scale);

                    positions[v] = p0; positions[v + 1] = p1; positions[v + 2] = p2; positions[v + 3] = p3;
                    var n = (p1 - p0).Cross(p3 - p0).Normalized();
                    normals[v] = n; normals[v + 1] = n; normals[v + 2] = n; normals[v + 3] = n;

                    uvs[v] = new Vector2(0, 0); uvs[v + 1] = new Vector2(1, 0);
                    uvs[v + 2] = new Vector2(1, 1); uvs[v + 3] = new Vector2(0, 1);

                    // Opaque base is full white; the overlay's per-corner color
                    // alpha is the Layer1<->Layer2 blend factor (TerrainRenderer
                    // ApplyAlphaToLights keeps RGB = light, only A = blend).
                    colors[v] = new Color(1, 1, 1, tile.a1 / 255f);
                    colors[v + 1] = new Color(1, 1, 1, tile.a2 / 255f);
                    colors[v + 2] = new Color(1, 1, 1, tile.a3 / 255f);
                    colors[v + 3] = new Color(1, 1, 1, tile.a4 / 255f);

                    indices[t] = v; indices[t + 1] = v + 2; indices[t + 2] = v + 1;
                    indices[t + 3] = v; indices[t + 4] = v + 3; indices[t + 5] = v + 2;
                    v += 4; t += 6;
                }

                var surface = new Godot.Collections.Array();
                surface.Resize((int)Mesh.ArrayType.Max);
                surface[(int)Mesh.ArrayType.Vertex] = positions;
                surface[(int)Mesh.ArrayType.Normal] = normals;
                surface[(int)Mesh.ArrayType.TexUV] = uvs;
                surface[(int)Mesh.ArrayType.Color] = colors;
                surface[(int)Mesh.ArrayType.Index] = indices;
                arrMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surface);
                arrMesh.SurfaceSetMaterial(surfaces, new StandardMaterial3D
                {
                    AlbedoTexture = texture,
                    VertexColorUseAsAlbedo = true,
                    CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                    Transparency = alphaLayer
                        ? BaseMaterial3D.TransparencyEnum.Alpha
                        : BaseMaterial3D.TransparencyEnum.Disabled,
                });
                surfaces++;
                if (alphaLayer) alphaSurfaces++;
            }

            Mesh = arrMesh;
            GD.Print($"terrain loaded: {groups.Count} groups, {surfaces} surfaces ({alphaSurfaces} alpha-blended Layer2 overlays)");
        }

        private static async Task<Texture2D> LoadTextureAsync(string path)
        {
            if (!File.Exists(path))
            {
                GD.PrintErr($"missing tile texture: {path}");
                return null;
            }
            try
            {
                var data = await new OZJReader().Load(path);
                byte[] rgba = data.Components == 3
                    ? RgbToRgba(data.Data, data.Width * data.Height)
                    : data.Data;
                var img = Image.CreateFromData(data.Width, data.Height, false, Image.Format.Rgba8, rgba);
                return ImageTexture.CreateFromImage(img);
            }
            catch (Exception e)
            {
                GD.PrintErr($"tile texture failed {path}: {e.Message}");
                return null;
            }
        }

        private static byte[] RgbToRgba(byte[] rgb, int pixels)
        {
            var rgba = new byte[pixels * 4];
            for (int i = 0; i < pixels; i++)
            {
                rgba[i * 4 + 0] = rgb[i * 3 + 0];
                rgba[i * 4 + 1] = rgb[i * 3 + 1];
                rgba[i * 4 + 2] = rgb[i * 3 + 2];
                rgba[i * 4 + 3] = 255;
            }
            return rgba;
        }
    }
}
