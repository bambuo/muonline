using System;
using System.Collections.Generic;
using Godot;

namespace MuGodotClient
{
    /// <summary>为缺少摆放数据的纯地形素材包生成原创场景。</summary>
    internal sealed class TerrainDressing
    {
        private static readonly Vector2I[] Neighbors = [Vector2I.Up, Vector2I.Right, Vector2I.Down, Vector2I.Left];
        private readonly SceneryBatches _batches;
        private readonly TerrainSpike _terrain;
        private readonly Random _random;
        private readonly bool _snow;
        private readonly HashSet<Vector2I> _plots = new();
        private readonly Mesh _stone;
        private readonly Mesh _wood;
        private readonly Mesh _plaster;
        private readonly Mesh _roof;
        private readonly Mesh _roofCap;
        private readonly Mesh _roofTrim;
        private readonly Mesh _window;
        private readonly Mesh _trunk;
        private readonly Mesh _leaves;
        private readonly Mesh _canopy;
        private readonly Mesh _rock;
        private readonly Mesh _wellBase;
        private readonly Mesh _wellRim;

        private TerrainDressing(SceneryBatches batches, TerrainSpike terrain, int worldIndex)
        {
            _batches = batches;
            _terrain = terrain;
            _random = new Random(61 + worldIndex);
            _snow = worldIndex == 3;
            _stone = new BoxMesh { Size = Vector3.One, Material = Weathered(_snow ? "#828da0" : "#8b8779", 0.12f) };
            _wood = new BoxMesh { Size = Vector3.One, Material = Weathered(_snow ? "#534946" : "#624533", 0.18f) };
            _plaster = new BoxMesh { Size = Vector3.One, Material = Weathered(_snow ? "#bac1c6" : "#cfaf8e", 0.16f) };
            _roof = new PrismMesh { Size = Vector3.One, Material = Weathered(_snow ? "#475c7b" : "#975442", 0.20f) };
            _roofCap = new PrismMesh { Size = Vector3.One, Material = Matte("#cbd6e3") };
            _roofTrim = Box(_snow ? "#aec2d7" : "#a36749");
            _window = Box("#ffd37e");
            var windowMaterial = (StandardMaterial3D)((PrimitiveMesh)_window).Material;
            windowMaterial.EmissionEnabled = true;
            windowMaterial.Emission = new Color("#ffa744");
            windowMaterial.EmissionEnergyMultiplier = 0.65f;
            _trunk = new CylinderMesh
            {
                Height = 1, TopRadius = 0.30f, BottomRadius = 0.5f, RadialSegments = 7, Rings = 0,
                Material = Matte(_snow ? "#5e5451" : "#635039"),
            };
            _leaves = new SphereMesh
            {
                Radius = 0.5f, Height = 1, RadialSegments = 8, Rings = 4,
                Material = Matte(_snow ? "#819b9b" : "#52784b"),
            };
            _canopy = _snow
                ? new CylinderMesh
                {
                    Height = 1, TopRadius = 0, BottomRadius = 0.5f, RadialSegments = 8, Rings = 0,
                    Material = Matte("#405e58"),
                }
                : new SphereMesh
                {
                    Radius = 0.5f, Height = 1, RadialSegments = 9, Rings = 5,
                    Material = Matte("#36573b"),
                };
            _rock = new SphereMesh
            {
                Radius = 0.5f, Height = 1, RadialSegments = 6, Rings = 3,
                Material = Matte(_snow ? "#8e9cad" : "#766e61"),
            };
            _wellBase = new CylinderMesh
            {
                TopRadius = 21, BottomRadius = 23, Height = 19, RadialSegments = 10, Rings = 0,
                Material = ((PrimitiveMesh)_stone).Material,
            };
            _wellRim = new TorusMesh
            {
                InnerRadius = 15, OuterRadius = 23, Rings = 12, RingSegments = 6,
                Material = ((PrimitiveMesh)_stone).Material,
            };
        }

        public static void Populate(SceneryBatches batches, TerrainSpike terrain, int worldIndex)
        {
            var dressing = new TerrainDressing(batches, terrain, worldIndex);
            if (worldIndex == 1)
                dressing.BuildSettlement(new Vector2I(137, 128));
            else if (worldIndex == 3)
                dressing.BuildSettlement(new Vector2I(207, 45));
            dressing.PlantLandscape();
        }

        private void BuildSettlement(Vector2I center)
        {
            if (FindPlot(center + new Vector2I(_snow ? 7 : 3, 0)) is { } well)
            {
                _plots.Add(well);
                BuildWell(At(well.X, well.Y, AngleTowardPath(well)));
            }

            if (FindPlot(center + new Vector2I(_snow ? 9 : -8, -7)) is { } pavilion)
            {
                _plots.Add(pavilion);
                BuildPavilion(At(pavilion.X, pavilion.Y, AngleTowardPath(pavilion)));
            }

            for (int y = center.Y - 10; y <= center.Y + 10; y += 4)
            {
                for (int x = center.X - 16; x <= center.X + 16; x += 4)
                {
                    var target = new Vector2I(x, y);
                    var plot = FindPlot(target);
                    if (plot == null)
                        continue;

                    var tile = plot.Value;
                    _plots.Add(tile);
                    var foundation = At(tile.X, tile.Y, AngleTowardPath(tile));
                    BuildHouse(foundation, _random.Next(3));
                }
            }

            for (int y = center.Y - 10; y <= center.Y + 10; y += _snow ? 2 : 3)
            {
                for (int x = center.X - 17; x <= center.X + 17; x += 3)
                {
                    var tile = new Vector2I(x, y);
                    if (OverlapsPlot(tile) || !_terrain.IsSceneryGround(x, y))
                        continue;

                    var edge = FindPathEdge(tile);
                    if (edge == Vector2I.Zero)
                    {
                        // 保持铺装道路通畅，同时为开阔雪地补充层次。
                        if (_snow && _terrain.IsGrass(x, y) && _random.Next(3) == 0)
                        {
                            var grove = At(x + 0.2f, y - 0.22f, _random.NextSingle() * Mathf.Tau);
                            BuildTree(grove, _random.NextSingle() * 0.21f + 0.42f);
                            Piece(grove, _rock, new Vector3(-25, 5, 20), new Vector3(24, 12, 18));
                        }
                        continue;
                    }

                    float offsetX = x + edge.X * 0.26f;
                    float offsetY = y + edge.Y * 0.26f;
                    var root = At(offsetX, offsetY, Mathf.Atan2(edge.X, edge.Y));
                    if (_snow && _random.Next(3) != 0)
                        BuildTree(root, _random.NextSingle() * 0.24f + 0.42f);
                    else
                        BuildLantern(root);
                }
            }
        }

        private Vector2I FindPathEdge(Vector2I tile)
        {
            bool grass = _terrain.IsGrass(tile.X, tile.Y);
            if (!grass && _terrain.IsWalkable(tile.X, tile.Y))
                return Vector2I.Zero;

            foreach (var direction in Neighbors)
            {
                var next = tile + direction;
                if (_terrain.IsWalkable(next.X, next.Y) && (!grass || !_terrain.IsGrass(next.X, next.Y)))
                    return direction;
            }
            return Vector2I.Zero;
        }

        private void BuildLantern(Transform3D root)
        {
            Piece(root, _stone, new Vector3(0, 4, 0), new Vector3(18, 10, 18));
            Piece(root, _wood, new Vector3(0, 25, 0), new Vector3(6, 52, 6));
            Piece(root, _wood, new Vector3(0, 53, 5), new Vector3(6, 5, 16));
            Piece(root, _window, new Vector3(0, 47, 9), new Vector3(9, 12, 9));
            Piece(root, _wood, new Vector3(0, 40, 9), new Vector3(12, 3, 12));
        }

        private void BuildWell(Transform3D root)
        {
            Piece(root, _wellBase, new Vector3(0, 8, 0), Vector3.One);
            Piece(root, _wellRim, new Vector3(0, 20, 0), Vector3.One);
            Piece(root, _wood, new Vector3(-24, 29, 0), new Vector3(5, 63, 5));
            Piece(root, _wood, new Vector3(24, 29, 0), new Vector3(5, 63, 5));
            Piece(root, _wood, new Vector3(0, 49, 0), new Vector3(51, 4, 4));
            Piece(root, _roof, new Vector3(0, 66, 0), new Vector3(62, 23, 58));
            Piece(root, _wood, new Vector3(1, 37, 1), new Vector3(2, 22, 2));
            Piece(root, _wood, new Vector3(1, 25, 1), new Vector3(8, 9, 8));
        }

        private void BuildPavilion(Transform3D root)
        {
            Piece(root, _stone, new Vector3(0, 5, 0), new Vector3(98, 14, 86));
            Piece(root, _wood, new Vector3(-41, 38, -33), new Vector3(8, 70, 8));
            Piece(root, _wood, new Vector3(41, 38, -33), new Vector3(8, 70, 8));
            Piece(root, _wood, new Vector3(-41, 38, 33), new Vector3(8, 70, 8));
            Piece(root, _wood, new Vector3(41, 38, 33), new Vector3(8, 70, 8));
            Piece(root, _roof, new Vector3(0, 79, 0), new Vector3(108, 36, 96));
            Piece(root, _wood, new Vector3(0, 30, 38), new Vector3(60, 10, 12));
            Piece(root, _window, new Vector3(-28, 55, 37), new Vector3(9, 12, 9));
            Piece(root, _window, new Vector3(28, 55, 37), new Vector3(9, 12, 9));
        }

        private Vector2I? FindPlot(Vector2I target)
        {
            Vector2I? best = null;
            int bestDistance = 10;
            for (int dx = -2; dx <= 2; dx++)
            {
                for (int dy = -2; dy <= 2; dy++)
                {
                    int distance = dx * dx + dy * dy;
                    var tile = target + new Vector2I(dx, dy);
                    if (distance >= bestDistance || _terrain.IsWalkable(tile.X, tile.Y)
                        || !_terrain.IsSceneryGround(tile.X, tile.Y) || OverlapsPlot(tile))
                        continue;

                    bestDistance = distance;
                    best = tile;
                }
            }
            return best;
        }

        private bool OverlapsPlot(Vector2I tile)
        {
            foreach (var plot in _plots)
            {
                if (Math.Abs(tile.X - plot.X) < 2 && Math.Abs(tile.Y - plot.Y) < 2)
                    return true;
            }
            return false;
        }

        private float AngleTowardPath(Vector2I tile)
        {
            if (_terrain.IsWalkable(tile.X, tile.Y + 1))
                return 0;
            if (_terrain.IsWalkable(tile.X + 1, tile.Y))
                return Mathf.Pi * 0.5f;
            if (_terrain.IsWalkable(tile.X - 1, tile.Y))
                return -Mathf.Pi * 0.5f;
            return Mathf.Pi;
        }

        private void BuildHouse(Transform3D root, int variant)
        {
            float width = 108 + variant * 16;
            float height = 79 + variant * 14;
            float depth = 94 + variant * 8;
            float front = depth * 0.5f;
            float edge = width * 0.5f - 8;
            Piece(root, _stone, new Vector3(0, 5, 0), new Vector3(width + 10, 18, depth + 8));
            Piece(root, _plaster, new Vector3(0, height / 2 + 7, 0), new Vector3(width, height, depth));
            Piece(root, _roof, new Vector3(0, height + 25, 0), new Vector3(width + 20, 48, depth + 18));
            if (_snow)
                Piece(root, _roofCap, new Vector3(0, height + 30, 0), new Vector3(width + 17, 43, depth + 12));

            float capHeight = height + (_snow ? 53 : 50);
            Piece(root, _roofTrim, new Vector3(0, capHeight, 0), new Vector3(8, 5, depth + 21));
            Piece(root, _roofTrim, new Vector3(-width / 2 - 9, height + 2, 0), new Vector3(8, 7, depth + 19));
            Piece(root, _roofTrim, new Vector3(width / 2 + 9, height + 2, 0), new Vector3(8, 7, depth + 19));

            AddWall(root, width, height, front);
            for (int face = 1; face < 4; face++)
            {
                var side = root * new Transform3D(new Basis(Vector3.Up, face * Mathf.Pi / 2), Vector3.Zero);
                float span = face == 2 ? width : depth;
                float sideDepth = (face == 2 ? depth : width) * 0.5f;
                AddWall(side, span, height, sideDepth);
                AddWindow(side, -span / 5, height * 0.58f, sideDepth);
                if (variant != 0)
                    AddWindow(side, span / 5, height * 0.58f, sideDepth);
            }
            Piece(root, _wood, new Vector3(-14, 29, front + 3), new Vector3(27, 49, 6));
            AddWindow(root, 23, height * 0.63f, front);
            Piece(root, _stone, new Vector3(-width * 0.28f, height + 38, -depth * 0.23f), new Vector3(15, 43, 15));

            Piece(root, _wood, new Vector3(edge - 6, 10, front + 13), new Vector3(19, 20, 17));
            Piece(root, _wood, new Vector3(-edge + 5, 44, front + 6), new Vector3(7, 30, 7));
            Piece(root, _window, new Vector3(-edge + 5, 51, front + 9), new Vector3(8, 10, 8));
        }

        private void AddWall(Transform3D root, float width, float height, float front)
        {
            float edge = width / 2 - 8;
            Piece(root, _wood, new Vector3(0, height + 3, front), new Vector3(width + 2, 9, 7));
            Piece(root, _wood, new Vector3(0, height * 0.37f, front), new Vector3(width - 9, 5, 4));
            Piece(root, _wood, new Vector3(-edge, height / 2 + 7, front), new Vector3(8, height, 7));
            Piece(root, _wood, new Vector3(edge, height / 2 + 7, front), new Vector3(8, height, 7));
        }

        private void AddWindow(Transform3D root, float x, float y, float front)
        {
            Piece(root, _wood, new Vector3(x, y, front + 3), new Vector3(23, 24, 5));
            Piece(root, _window, new Vector3(x, y, front + 6), new Vector3(14, 16, 1));
            Piece(root, _wood, new Vector3(x, y, front + 7), new Vector3(2, 16, 1));
        }

        private void PlantLandscape()
        {
            const int stride = 3;
            for (int y = 3; y < TerrainSpike.Size - 3; y += stride)
            {
                for (int x = 3; x < TerrainSpike.Size - 3; x += stride)
                {
                    int tx = x + _random.Next(stride);
                    int ty = y + _random.Next(stride);
                    if (!_terrain.IsSceneryGround(tx, ty) || !_terrain.IsGrass(tx, ty))
                        continue;

                    var root = At(tx, ty, _random.NextSingle() * Mathf.Tau);
                    if (!_terrain.IsWalkable(tx, ty) && !OverlapsPlot(new Vector2I(tx, ty)))
                        BuildTree(root, _random.NextSingle() * 0.45f + 0.75f);
                    else if (_random.Next(4) == 0)
                    {
                        // 小型植物和石块可以放在可行走地面上。
                        Piece(root, _leaves, new Vector3(-5, 4, 3), new Vector3(20, 12, 17));
                        Piece(root, _rock, new Vector3(6, 4, -5), new Vector3(16, 9, 14));
                    }
                }
            }
        }

        private void BuildTree(Transform3D root, float size)
        {
            root.Basis *= Basis.FromScale(Vector3.One * size);
            Piece(root, _trunk, new Vector3(0, 40, 0), new Vector3(15, 80, 15));
            if (_snow)
            {
                Piece(root, _canopy, new Vector3(0, 71, 0), new Vector3(76, 72, 76));
                Piece(root, _canopy, new Vector3(0, 101, 0), new Vector3(60, 66, 60));
                Piece(root, _canopy, new Vector3(0, 126, 0), new Vector3(42, 59, 42));
            }
            else
            {
                Piece(root, _canopy, new Vector3(0, 84, 0), new Vector3(87, 68, 79));
                Piece(root, _leaves, new Vector3(19, 96, -11), new Vector3(52, 49, 48));
                Piece(root, _leaves, new Vector3(-20, 95, 12), new Vector3(53, 47, 48));
            }
        }

        private Transform3D At(float x, float y, float angle) => new(
            new Basis(Vector3.Up, angle),
            new Vector3(x * TerrainSpike.TileSize, _terrain.SampleHeight(x, y), y * TerrainSpike.TileSize));

        private void Piece(Transform3D placement, Mesh mesh, Vector3 offset, Vector3 size) =>
            _batches.Add(mesh, placement * new Transform3D(Basis.FromScale(size), offset));

        private static BoxMesh Box(string color) => new() { Size = Vector3.One, Material = Matte(color) };

        private static StandardMaterial3D Matte(string color) => new() { AlbedoColor = new Color(color), Roughness = 0.94f };

        private static StandardMaterial3D Weathered(string color, float frequency)
        {
            var material = Matte(color);
            material.AlbedoTexture = new NoiseTexture2D
            {
                Width = 128,
                Height = 128,
                Seamless = true,
                Noise = new FastNoiseLite { Frequency = frequency, FractalOctaves = 3 },
                ColorRamp = new Gradient
                {
                    Colors = [new Color(0.55f, 0.55f, 0.55f), new Color(1f, 1f, 1f)],
                },
            };
            return material;
        }
    }
}
