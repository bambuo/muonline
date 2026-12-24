// GodotClient/src/TerrainSpike.cs
// 地形渲染：从原始客户端数据渲染 MU 世界地形（256×256 地块）。
// EncTerrain*.map → 地块索引，TerrainHeight.OZB → 高度，按纹理分组生成表面。

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Client.Data.ATT;
using Client.Data.MAP;
using Client.Data.OZB;
using Godot;

namespace MuGodotClient
{
    public partial class TerrainSpike : MeshInstance3D
    {
        public const int Size = 256;
        public const float TileSize = 100f;
        private const float TerrainHeightScale = 1.5f;
        private const float SpecialHeight = 1200f;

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
        private TerrainAttribute _attributes;
        private TerrainMapping _mapping;

        public bool IsWalkable(int x, int y) =>
            x >= 0 && y >= 0 && x < Size && y < Size &&
            ((_attributes?.TerrainWall[y * Size + x] ?? TWFlags.None) & (TWFlags.NoMove | TWFlags.NoGround)) == 0;

        /// <summary>地块上的地形安全区标志（TWFlags.SafeZone）。</summary>
        public bool IsSafeZone(int x, int y) =>
            x >= 0 && y >= 0 && x < Size && y < Size &&
            (_attributes != null && (_attributes.TerrainWall[y * Size + x] & TWFlags.SafeZone) != 0);

        public bool IsSafeZoneAtWorld(float worldX, float worldZ) =>
            IsSafeZone(Mathf.FloorToInt(worldX / TileSize), Mathf.FloorToInt(worldZ / TileSize));

        internal bool IsSceneryGround(int x, int y)
        {
            int index = y * Size + x;
            var flags = _attributes?.TerrainWall[index] ?? TWFlags.None;
            return (flags & (TWFlags.NoGround | TWFlags.Water | TWFlags.Action)) == 0
                && GetSurfaceTile(index) != 5;
        }

        internal bool IsGrass(int x, int y) => GetSurfaceTile(y * Size + x) is 0 or 1;

        internal int GetHeroTile(int x, int y)
        {
            if (_mapping.Layer1 == null || x < 0 || y < 0 || x >= Size || y >= Size)
                return -1;
            return _mapping.Layer1[y * Size + x];
        }

        private int GetSurfaceTile(int index) =>
            _mapping.Alpha[index] >= 128 ? _mapping.Layer2[index] : _mapping.Layer1[index];

        // 地块角点的地形高度（网格坐标重映射后，MU 的 Z 轴向上 → Godot 的 Y 轴向上）。
        public float SampleHeight(int x, int y)
        {
            if (_height?.Data == null || x < 0 || y < 0 || x >= Size || y >= Size)
                return 0f;
            int index = y * Size + x;
            float height = _height.Data[index].R * TerrainHeightScale;
            if (_attributes != null && (_attributes.TerrainWall[index] & TWFlags.Height) != 0)
                height += SpecialHeight;
            return height;
        }

        /// <summary>
        /// 使用与地形网格相同的两个三角形进行插值。
        /// </summary>
        public float SampleHeight(float x, float y)
        {
            if (_height?.Data == null)
                return 0f;
            int x0 = Mathf.Clamp((int)Mathf.Floor(x), 0, Size - 1);
            int y0 = Mathf.Clamp((int)Mathf.Floor(y), 0, Size - 1);
            int x1 = Mathf.Min(x0 + 1, Size - 1);
            int y1 = Mathf.Min(y0 + 1, Size - 1);
            float fx = Mathf.Clamp(x - x0, 0f, 1f);
            float fy = Mathf.Clamp(y - y0, 0f, 1f);
            float h00 = SampleHeight(x0, y0);
            float h11 = SampleHeight(x1, y1);
            return fx >= fy
                ? h00 + (SampleHeight(x1, y0) - h00) * (fx - fy) + (h11 - h00) * fy
                : h00 + (SampleHeight(x0, y1) - h00) * (fy - fx) + (h11 - h00) * fx;
        }

        public async Task LoadAsync(string dataRoot, int worldIndex)
        {
            string worldFolder = Path.Combine(dataRoot, $"World{worldIndex}");
            if (!Directory.Exists(worldFolder))
                throw new DirectoryNotFoundException($"缺少 World{worldIndex} ({dataRoot})");

            // 即使在区分大小写的主机上，数据包也使用大小写混合的扩展名。
            var files = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string path in Directory.EnumerateFiles(worldFolder))
                files.TryAdd(Path.GetFileName(path), path);

            string mapName = $"EncTerrain{worldIndex}.map";
            if (!files.TryGetValue(mapName, out string mapPath))
                throw new FileNotFoundException($"缺少 {mapName} ({worldFolder})");
            var map = _mapping = await new MapReader().Load(mapPath);
            if (files.TryGetValue("TerrainHeight.OZB", out string heightPath))
                _height = await new OZBReader().Load(heightPath);
            if (files.TryGetValue($"EncTerrain{worldIndex}.att", out string attributePath))
                _attributes = await new ATTReader().Load(attributePath);
            if (OS.GetEnvironment("MU_SPIKE_DEBUG_ZONE") == "1")
            {
                int safeCount = 0;
                if (_attributes != null)
                    foreach (var flag in _attributes.TerrainWall)
                        if ((flag & TWFlags.SafeZone) != 0) safeCount++;
                TWFlags heroFlags = _attributes?.TerrainWall[128 * Size + 128] ?? TWFlags.None;
                GD.Print($"zone: safeTiles={safeCount} (128,128)={IsSafeZone(128,128)} flags=0x{(int)heroFlags:X}");
                int shown = 0;
                for (int y = 100; y < 160 && shown < 8; y++)
                for (int x = 100; x < 160 && shown < 8; x++)
                    if (IsSafeZone(x, y) && IsWalkable(x, y))
                    {
                        GD.Print($"zone sample: ({x},{y})");
                        shown++;
                    }
            }

            float HeightAt(int x, int y) => SampleHeight(Math.Min(x, Size - 1), Math.Min(y, Size - 1));

            // 双层地形，与 TerrainRenderer.RenderTile（Client.Main/
            // Controls/Terrain/TerrainRenderer.cs:911-933）保持一致：采样 4 个地块角点
            // 的 Alpha 值；完全不透明地块仅绘制 Layer2，否则 Layer1 作为不透明底色，
            // Layer2 再以 Alpha 混合叠加层绘制，其各角点混合系数为角点 Alpha
            // （原实现使用 NonPremultiplied 混合；Godot 等价实现：透明材质 + 顶点色
            // Alpha）。按（纹理, 是否 Alpha 叠加层）分组，每组生成一个表面。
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
                if (!files.TryGetValue(file, out string path))
                    continue;
                if (!textures.TryGetValue(file, out var texture))
                {
                    texture = await BmdTextureLoader.TryLoadFileAsync(path);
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

                // 将混合叠加层略微抬高，使其在深度测试中胜过共面的基础四边形
                // （原实现依赖在相同 Z 值下于不透明通道之后绘制 Alpha 通道）。
                float lift = alphaLayer ? 1.5f : 0f;

                int v = 0, t = 0;
                foreach (var tile in tiles)
                {
                    int x = tile.x, y = tile.y;
                    float wx = x * TileSize, wy = y * TileSize;
                    // MU 地面平面 (x, y) 映射到 Godot 的 (x, z)。
                    Vector3 p0 = new(wx, HeightAt(x, y) + lift, wy);
                    Vector3 p1 = new(wx + TileSize, HeightAt(x + 1, y) + lift, wy);
                    Vector3 p2 = new(wx + TileSize, HeightAt(x + 1, y + 1) + lift, wy + TileSize);
                    Vector3 p3 = new(wx, HeightAt(x, y + 1) + lift, wy + TileSize);

                    positions[v] = p0; positions[v + 1] = p1; positions[v + 2] = p2; positions[v + 3] = p3;
                    var n = (p3 - p0).Cross(p1 - p0).Normalized();
                    normals[v] = n; normals[v + 1] = n; normals[v + 2] = n; normals[v + 3] = n;

                    uvs[v] = new Vector2(0, 0); uvs[v + 1] = new Vector2(1, 0);
                    uvs[v + 2] = new Vector2(1, 1); uvs[v + 3] = new Vector2(0, 1);

                    // 不透明底色的颜色为纯白；叠加层各角点颜色中的 Alpha 即
                    // Layer1↔Layer2 的混合系数（TerrainRenderer.ApplyAlphaToLights
                    // 保持 RGB = 光照，仅用 A 表示混合系数）。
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

            if (surfaces == alphaSurfaces)
                throw new InvalidDataException($"未找到可用的地表贴图 ({worldFolder})");
            if (IsInstanceValid(this))
                Mesh = arrMesh;
            GD.Print($"terrain loaded: {groups.Count} groups, {surfaces} surfaces ({alphaSurfaces} alpha-blended Layer2 overlays)");
        }

    }
}
