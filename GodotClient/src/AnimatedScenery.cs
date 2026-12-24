using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

namespace MuGodotClient
{
    /// <summary>城池旗帜等带骨骼动画的摆放物，同类型实例共享动画网格。</summary>
    internal partial class AnimatedScenery : Node3D
    {
        private const float AnimationSpeed = 4f;
        private const float MeshUpdateInterval = 1f / 15f;

        private readonly Dictionary<short, AnimatedGroup> _groups = new();
        private float _elapsed;

        public int InstanceCount { get; private set; }

        public static bool IsAnimated(int worldIndex, short type) =>
            worldIndex == 3 && type is 83 or 84 or 85;

        public async Task AddModelAsync(short type, string modelPath, string dataRoot,
            Dictionary<string, StandardMaterial3D> materials, IReadOnlyDictionary<string, string> siblingFiles)
        {
            var animator = await BmdModel.LoadSceneryAnimatorAsync(modelPath, dataRoot, materials, siblingFiles);
            var multimesh = new MultiMesh
            {
                TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
                Mesh = animator.Mesh,
            };
            _groups[type] = new AnimatedGroup(animator, multimesh);
        }

        public void AddInstance(short type, Transform3D transform)
        {
            if (!_groups.TryGetValue(type, out var group))
                return;
            group.Transforms.Add(transform);
            group.MultiMeshInstance = group.MultiMeshInstance ?? AddInstanceNode(group.MultiMesh);
            InstanceCount++;
        }

        public void FinalizeGroups()
        {
            foreach (var group in _groups.Values)
            {
                if (group.MultiMeshInstance == null)
                    continue;
                group.MultiMesh.InstanceCount = group.Transforms.Count;
                for (int i = 0; i < group.Transforms.Count; i++)
                    group.MultiMesh.SetInstanceTransform(i, group.Transforms[i]);
            }
        }

        private MultiMeshInstance3D AddInstanceNode(MultiMesh multimesh)
        {
            var instance = new MultiMeshInstance3D { Multimesh = multimesh };
            AddChild(instance);
            return instance;
        }

        public override void _Process(double delta)
        {
            _elapsed += (float)delta;
            if (_elapsed < MeshUpdateInterval)
                return;
            float step = _elapsed;
            _elapsed = 0;
            foreach (var group in _groups.Values)
            {
                if (group.MultiMeshInstance == null)
                    continue;
                group.Animator.AdvanceSceneryAnimation(step, AnimationSpeed);
                group.MultiMesh.Mesh = group.Animator.Mesh;
            }
        }

        public override void _ExitTree()
        {
            foreach (var group in _groups.Values)
                group.Animator.Free();
            _groups.Clear();
        }

        private sealed class AnimatedGroup
        {
            public AnimatedGroup(BmdModel animator, MultiMesh multiMesh)
            {
                Animator = animator;
                MultiMesh = multiMesh;
            }

            public BmdModel Animator { get; }
            public MultiMesh MultiMesh { get; }
            public List<Transform3D> Transforms { get; } = new();
            public MultiMeshInstance3D MultiMeshInstance { get; set; }
        }
    }
}
