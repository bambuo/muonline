using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace MuGodotClient
{
    /// <summary>
    /// 保留原版 Lorencia 和 Devias 的墙体、屋顶淡化规则，
    /// 并将这些物件从静态 MultiMesh 批次中独立出来。
    /// </summary>
    internal partial class SceneryOcclusion : Node3D
    {
        private const float TargetAlpha = 0.3f;
        private const float FadeRate = 20f;
        private const float ClusterDistance = 450f;
        private const float RoofMargin = 250f;
        private const float ExitMargin = 60f;

        private readonly int _worldIndex;
        private readonly TerrainSpike _terrain;
        private readonly BmdCompositeCharacter _hero;
        private readonly List<FadeableItem> _items = new();
        private readonly List<FadeableCluster> _clusters = new();

        public int ItemCount => _items.Count;

        public SceneryOcclusion(int worldIndex, TerrainSpike terrain, BmdCompositeCharacter hero)
        {
            _worldIndex = worldIndex;
            _terrain = terrain;
            _hero = hero;
        }

        public static bool IsFadeable(int worldIndex, short type)
        {
            if (worldIndex == 1)
                return type is >= 121 and <= 126;
            if (worldIndex == 3)
                return type is 76 or 77 or 78 or 81 or 82 or 98 or 99;
            return false;
        }

        public void Add(Mesh mesh, Transform3D transform, short type)
        {
            var materials = new List<StandardMaterial3D>();
            var instance = new MeshInstance3D
            {
                Name = $"Fade_{type}_{_items.Count}",
                Mesh = mesh,
                Transform = transform,
            };
            instance.SetMeta("placement_type", type);
            instance.SetMeta("source_x", transform.Origin.X);
            instance.SetMeta("source_z", transform.Origin.Z);

            for (int surface = 0; surface < mesh.GetSurfaceCount(); surface++)
            {
                if (mesh.SurfaceGetMaterial(surface) is not StandardMaterial3D source)
                    continue;
                var material = (StandardMaterial3D)source.Duplicate();
                material.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
                instance.SetSurfaceOverrideMaterial(surface, material);
                materials.Add(material);
            }

            AddChild(instance);
            _items.Add(new FadeableItem(instance, type, transform.Origin.X, transform.Origin.Z, materials));
        }

        public void BuildClusters()
        {
            var clusterItems = _items.Where(item =>
                _worldIndex == 1 ? item.Type <= 126 : item.Type <= 82).ToList();
            int[] parent = Enumerable.Range(0, clusterItems.Count).ToArray();

            int Find(int index)
            {
                while (parent[index] != index)
                {
                    parent[index] = parent[parent[index]];
                    index = parent[index];
                }
                return index;
            }

            for (int i = 0; i < clusterItems.Count; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    float dx = clusterItems[i].SourceX - clusterItems[j].SourceX;
                    float dz = clusterItems[i].SourceZ - clusterItems[j].SourceZ;
                    if (dx * dx + dz * dz <= ClusterDistance * ClusterDistance)
                        parent[Find(i)] = Find(j);
                }
            }

            foreach (var group in clusterItems.GroupBy(item => Find(clusterItems.IndexOf(item))))
            {
                var items = group.ToList();
                var roofs = items.Where(item =>
                    _worldIndex == 1 ? item.Type is 125 or 126 : item.Type is 81 or 82).ToList();
                var boundsItems = roofs.Count > 0 ? roofs : items;
                float minX = boundsItems.Min(item => item.SourceX) - RoofMargin;
                float maxX = boundsItems.Max(item => item.SourceX) + RoofMargin;
                float minZ = boundsItems.Min(item => item.SourceZ) - RoofMargin;
                float maxZ = boundsItems.Max(item => item.SourceZ) + RoofMargin;
                var cluster = new FadeableCluster(new Rect2(minX, minZ, maxX - minX, maxZ - minZ), items);
                _clusters.Add(cluster);
                foreach (var item in items)
                    item.Cluster = cluster;
            }
        }

        public override void _Process(double delta)
        {
            if (_hero == null || !GodotObject.IsInstanceValid(_hero))
                return;

            Vector3 hero = _hero.GlobalPosition;
            int heroTile = _terrain.GetHeroTile(
                Mathf.FloorToInt(hero.X / TerrainSpike.TileSize),
                Mathf.FloorToInt(hero.Z / TerrainSpike.TileSize));
            float blend = 1f - Mathf.Exp(-FadeRate * (float)delta);

            var heroPosition = new Vector2(hero.X, hero.Z);
            foreach (var cluster in _clusters)
            {
                Rect2 testBounds = cluster.IsInside ? cluster.Bounds.Grow(ExitMargin) : cluster.Bounds;
                cluster.IsInside = testBounds.HasPoint(heroPosition);
            }

            foreach (var item in _items)
            {
                float target;
                if (item.Cluster != null)
                {
                    if (!item.Cluster.IsInside)
                        target = 1f;
                    else
                        target = IsRoof(item.Type) ? 0f : TargetAlpha;
                }
                else
                    target = TargetAlphaForMarker(item.Type, heroTile);
                item.Alpha = Mathf.Lerp(item.Alpha, target, blend);
                bool visible = item.Alpha > 0.01f;
                item.Instance.Visible = visible;
                item.Instance.CastShadow = item.Alpha > 0.95f
                    ? GeometryInstance3D.ShadowCastingSetting.On
                    : GeometryInstance3D.ShadowCastingSetting.Off;
                foreach (var material in item.Materials)
                {
                    Color color = material.AlbedoColor;
                    color.A = item.Alpha;
                    material.AlbedoColor = color;
                }
            }
        }

        private bool IsRoof(short type) =>
            _worldIndex == 1 ? type is 125 or 126 : type is 81 or 82;

        private float TargetAlphaForMarker(short type, int heroTile)
        {
            if (_worldIndex == 3 && type is 98 or 99)
                return heroTile == 3 || heroTile >= 10 ? 0f : 1f;
            return 1f;
        }

        private sealed class FadeableCluster
        {
            public FadeableCluster(Rect2 bounds, List<FadeableItem> items)
            {
                Bounds = bounds;
                Items = items;
            }

            public Rect2 Bounds { get; }
            public List<FadeableItem> Items { get; }
            public bool IsInside { get; set; }
        }

        private sealed class FadeableItem
        {
            public FadeableItem(MeshInstance3D instance, short type, float sourceX, float sourceZ,
                List<StandardMaterial3D> materials)
            {
                Instance = instance;
                Type = type;
                SourceX = sourceX;
                SourceZ = sourceZ;
                Materials = materials;
            }

            public MeshInstance3D Instance { get; }
            public short Type { get; }
            public float SourceX { get; }
            public float SourceZ { get; }
            public List<StandardMaterial3D> Materials { get; }
            public float Alpha { get; set; } = 1f;
            public FadeableCluster Cluster { get; set; }
        }
    }
}
