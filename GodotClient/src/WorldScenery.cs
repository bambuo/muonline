using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Client.Data.OBJS;
using Client.Main.Core.Utilities;
using Godot;
using Numerics = System.Numerics;

namespace MuGodotClient
{
    internal static class WorldScenery
    {
        // Lorencia 用这些摆放类型表示可交互休息点和可选灯光。
        // 原版 LorenciaWorld 不会为它们生成模型。
        private static readonly HashSet<short> NonVisualPlacementTypes = [130, 131, 132, 133];

        public static async Task PopulateAsync(TerrainSpike terrain, string dataRoot, int worldIndex,
            BmdCompositeCharacter hero)
        {
            var batches = new SceneryBatches();
            var occlusion = new SceneryOcclusion(worldIndex, terrain, hero) { Name = "SceneryOcclusion" };
            var animated = new AnimatedScenery { Name = "AnimatedScenery" };
            var fires = new List<WorldFireEffects.FireSource>();
            PlacementResult? placement = await LoadPlacementsAsync(batches, occlusion, animated, fires, dataRoot, worldIndex);
            int? placedObjects = placement?.Rendered;
            if (placement == null)
                TerrainDressing.Populate(batches, terrain, worldIndex);

            terrain.AddChild(batches.Build());
            if (occlusion.ItemCount > 0)
            {
                occlusion.BuildClusters();
                terrain.AddChild(occlusion);
            }
            if (animated.InstanceCount > 0)
            {
                animated.FinalizeGroups();
                terrain.AddChild(animated);
            }
            var ambient = await WorldAmbientEffects.CreateAsync(dataRoot, worldIndex, hero);
            if (ambient != null)
                terrain.AddChild(ambient);
            var fireEffects = await WorldFireEffects.CreateAsync(dataRoot, hero, fires);
            if (fireEffects != null)
                terrain.AddChild(fireEffects);
            string source = placedObjects.HasValue
                ? $"{placedObjects.Value} from placement data" +
                  (placement.Value.NonVisual > 0 ? $" ({placement.Value.NonVisual} non-visual markers)" : "")
                : "generated scenery";
            GD.Print($"scenery: World{worldIndex} {source}, {batches.InstanceCount} static instances in {batches.BatchCount} batches, {occlusion.ItemCount} occluders, {animated.InstanceCount} animated flags");
        }

        private static async Task<PlacementResult?> LoadPlacementsAsync(SceneryBatches batches,
            SceneryOcclusion occlusion, AnimatedScenery animated, List<WorldFireEffects.FireSource> fires,
            string dataRoot, int worldIndex)
        {
            int nonVisualCount = 0;
            string worldFolder = Path.Combine(dataRoot, $"World{worldIndex}");
            string path = Directory.EnumerateFiles(worldFolder).FirstOrDefault(file =>
                string.Equals(Path.GetFileName(file), $"EncTerrain{worldIndex}.obj", StringComparison.OrdinalIgnoreCase));
            if (path == null)
                return null;

            OBJ placements;
            try
            {
                placements = await new OBJReader().Load(path);
            }
            catch (InvalidOperationException ex)
            {
                GD.PushWarning($"Cannot load scene placements {path}: {ex.InnerException?.Message ?? ex.Message}");
                return null;
            }

            string objectFolder = Path.Combine(dataRoot, $"Object{worldIndex}");
            if (placements.Objects.Length == 0)
                return new PlacementResult(0, 0);
            if (!Directory.Exists(objectFolder))
            {
                GD.PushWarning($"Missing scenery model directory {objectFolder}");
                return null;
            }

            var files = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var file in Directory.EnumerateFiles(objectFolder))
                files.TryAdd(Path.GetFileName(file), file);

            var materials = new Dictionary<string, StandardMaterial3D>(StringComparer.OrdinalIgnoreCase);
            int count = 0;
            foreach (var group in placements.Objects.GroupBy(placement => placement.Type))
            {
                if (NonVisualPlacementTypes.Contains(group.Key))
                {
                    nonVisualCount += group.Count();
                    continue;
                }

                string name = $"Object{group.Key + 1:00}.bmd";
                if (!files.TryGetValue(name, out string model) && worldIndex == 1)
                    files.TryGetValue(GetNamedModel(group.Key), out model);
                if (model == null)
                {
                    GD.PushWarning($"World{worldIndex}: no model for placement type {group.Key} ({group.Count()} placements)");
                    continue;
                }

                try
                {
                    if (AnimatedScenery.IsAnimated(worldIndex, group.Key))
                    {
                        await animated.AddModelAsync(group.Key, model, dataRoot, materials, files);
                        foreach (var placement in group)
                        {
                            if (!float.IsFinite(placement.Scale) || placement.Scale <= 0)
                                continue;
                            var transform = ToTransform(placement);
                            if (!transform.IsFinite())
                                continue;
                            animated.AddInstance(group.Key, transform);
                            count++;
                        }
                        continue;
                    }

                    var mesh = await BmdModel.BakeStaticAsync(model, dataRoot, materials, files);
                    if (mesh.GetSurfaceCount() == 0)
                        continue;
                    foreach (var placement in group)
                    {
                        if (!float.IsFinite(placement.Scale) || placement.Scale <= 0)
                            continue;
                        var transform = ToTransform(placement);
                        if (!transform.IsFinite())
                            continue;
                        if (worldIndex == 1 && group.Key is 50 or 51 or 52)
                            fires.Add(new WorldFireEffects.FireSource(transform.Origin, group.Key));
                        if (SceneryOcclusion.IsFadeable(worldIndex, group.Key))
                            occlusion.Add(mesh, transform, group.Key);
                        else
                            batches.Add(mesh, transform);
                        count++;
                    }
                }
                catch (Exception ex)
                {
                    GD.PushWarning($"Cannot load scenery model {model}: {ex.Message}");
                }
            }

            int expected = placements.Objects.Length - nonVisualCount;
            if (count < expected)
                GD.PushWarning($"World{worldIndex} rendered {count} of {expected} visual scene placements");
            return count == 0 ? null : new PlacementResult(count, nonVisualCount);
        }

        private readonly record struct PlacementResult(int Rendered, int NonVisual);

        private static Transform3D ToTransform(IMapObject placement)
        {
            var radians = placement.Angle * (MathF.PI / 180f);
            var rotation = Numerics.Matrix4x4.CreateFromQuaternion(MathUtils.AngleQuaternion(radians));
            // 模型和世界坐标都交换 MU 的 Y、Z 轴。
            var basis = new Basis(
                BmdModel.ToGodotAxes(new Numerics.Vector3(rotation.M11, rotation.M12, rotation.M13)) * placement.Scale,
                BmdModel.ToGodotAxes(new Numerics.Vector3(rotation.M31, rotation.M32, rotation.M33)) * placement.Scale,
                BmdModel.ToGodotAxes(new Numerics.Vector3(rotation.M21, rotation.M22, rotation.M23)) * placement.Scale);
            return new Transform3D(basis, BmdModel.ToGodotAxes(placement.Position));
        }

        // 旧版 Lorencia 数据会按类型使用 LorenciaWorld 注册的命名模型文件。
        private static string GetNamedModel(short type)
        {
            var (prefix, firstType) = type switch
            {
                >= 0 and <= 12 => ("Tree", 0),
                >= 20 and <= 27 => ("Grass", 20),
                >= 30 and <= 34 => ("Stone", 30),
                >= 40 and <= 42 => ("StoneStatue", 40),
                43 => ("SteelStatue", 43),
                >= 44 and <= 46 => ("Tomb", 44),
                >= 50 and <= 51 => ("FireLight", 50),
                52 => ("Bonfire", 52),
                55 => ("DoungeonGate", 55),
                >= 56 and <= 57 => ("MerchantAnimal", 56),
                58 => ("TreasureDrum", 58),
                59 => ("TreasureChest", 59),
                60 => ("Ship", 60),
                >= 65 and <= 67 => ("SteelWall", 65),
                68 => ("SteelDoor", 68),
                >= 69 and <= 74 => ("StoneWall", 69),
                >= 75 and <= 78 => ("StoneMuWall", 75),
                80 => ("Bridge", 80),
                >= 81 and <= 84 => ("Fence", 81),
                85 => ("BridgeStone", 85),
                90 => ("StreetLight", 90),
                >= 91 and <= 93 => ("Cannon", 91),
                95 => ("Curtain", 95),
                >= 96 and <= 97 => ("Sign", 96),
                >= 98 and <= 101 => ("Carriage", 98),
                >= 102 and <= 103 => ("Straw", 102),
                105 => ("WaterSpout", 105),
                >= 106 and <= 109 => ("Well", 106),
                110 => ("Hanging", 110),
                111 => ("Stair", 111),
                >= 115 and <= 119 => ("House", 115),
                120 => ("Tent", 120),
                >= 121 and <= 126 => ("HouseWall", 121),
                >= 127 and <= 129 => ("HouseEtc", 127),
                133 => ("RestPlace", 133),
                >= 140 and <= 146 => ("Furniture", 140),
                150 => ("Candle", 150),
                >= 151 and <= 153 => ("Beer", 151),
                _ => ("Object", 0),
            };
            return $"{prefix}{type - firstType + 1:00}.bmd";
        }
    }

    internal sealed class SceneryBatches
    {
        private const float ChunkSize = 32 * TerrainSpike.TileSize;
        private readonly Dictionary<(Mesh Mesh, int X, int Z), List<Transform3D>> _batches = new();

        public int BatchCount => _batches.Count;
        public int InstanceCount { get; private set; }

        public void Add(Mesh mesh, Transform3D transform)
        {
            var key = (mesh, Mathf.FloorToInt(transform.Origin.X / ChunkSize), Mathf.FloorToInt(transform.Origin.Z / ChunkSize));
            if (!_batches.TryGetValue(key, out var transforms))
                _batches.Add(key, transforms = new List<Transform3D>());
            transforms.Add(transform);
            InstanceCount++;
        }

        public Node3D Build()
        {
            var root = new Node3D { Name = "Scenery" };
            foreach (var (key, transforms) in _batches)
            {
                var instances = new MultiMesh
                {
                    TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
                    Mesh = key.Mesh,
                    InstanceCount = transforms.Count,
                };
                for (int i = 0; i < transforms.Count; i++)
                    instances.SetInstanceTransform(i, transforms[i]);
                root.AddChild(new MultiMeshInstance3D { Multimesh = instances });
            }
            return root;
        }
    }
}
