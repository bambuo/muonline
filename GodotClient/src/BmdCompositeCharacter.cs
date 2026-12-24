// GodotClient/src/BmdCompositeCharacter.cs
// 组合角色渲染器：多个部件 BMD（身体/护甲/头盔/护腿/手套/靴子/武器）由同一个共享骨架文件
// （Player/player.bmd，60 根骨骼 / 380 个动作）驱动，并按骨骼名称对齐。
//
// 与 MonoGame 客户端的装配语义保持一致：
//  - Client.Main/Objects/Player/PlayerObject.cs：玩家 Model 是共享骨架（"Player/Player.bmd"）；
//    身体部件是 LinkParentAnimation = true 的子 ModelObject，即复用父级骨骼变换。
//    部件 BMD 重复相同的 Bip01 层级（此处按名称匹配，仅部件自有的骨骼如 dummy 回退到
//    部件自身绑定姿态）。
//  - 武器是 LinkParentAnimation = false 的子 ModelObject，ParentBoneLink = 手部骨骼
//    （PlayerObject.LeftHandBoneIndex = 33，RightHandBoneIndex = 42）：
//    world = local(identity) * handBone * parent。
//    此处每个武器顶点依次经过（武器绑定级联）*（动画手部骨骼矩阵），
//    再烘焙进同一个 CPU 变形网格。
//
// 渲染沿用 BmdModel 试验策略：逐帧 CPU 骨骼级联 + 顶点变换，
// 重建 ArrayMesh，每个纹理对应一个表面。

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Client.Data.BMD;
using Godot;
using PlayerAction = Client.Main.Models.PlayerAction;
using SNu = System.Numerics;

namespace MuGodotClient
{
    public partial class BmdCompositeCharacter : MeshInstance3D
    {
        public enum PartSlot { Body, Helm, Pants, Gloves, Boots, Weapon1, Weapon2, Wings }

        // 手部骨骼锚点（与 Client.Main 中 PlayerObject.cs:59-60 一致）。
        public const int LeftHandBoneIndex = 33;   // Bip01 R Hand 下的 'knife_gdf'
        public const int RightHandBoneIndex = 42;  // Bip01 L Hand 下的 'hand_bofdgne01'
        public const int WingBoneIndex = 47;       // 翅膀/披风共用的背部锚点

        [Export] public string DataRoot { get; set; } = "";
        [Export] public string SkeletonBmdPath { get; set; } = "";
        private int _actionIndex;
        [Export]
        public int ActionIndex
        {
            get => _actionIndex;
            set
            {
                if (_actionIndex == value)
                    return;
                _actionIndex = value;
                _animTime = 0;
                _surfacesDirty = true;
            }
        }

        public float AnimationSpeed { get; set; } = 6f;
        public bool UsePlayerActionSpeeds { get; set; }

        /// <summary>
        /// 无论当前姿态如何，都让网格底部贴合采样地形：由变形后的网格 AABB 决定偏移，
        /// 避免硬编码“网格底部在 y≈87”导致角色陷入地面或悬空。
        /// </summary>
        [Export] public bool AutoGroundSnap { get; set; }

        // 所有部件加载完成后捕获一次稳定的取景值：逐帧 AABB 的最小 Y 与中心会随动画帧
        // 抖动（抬脚或挥剑会改变最低顶点），因此落地与跟随必须使用冻结的偏移，
        // 而不是实时包围盒。
        private float _groundOffset;
        private bool _boundsSealed;
        private MeshInstance3D _groundShadow;

        /// <summary>局部空间注视点（在 SealBounds 后固定）。</summary>
        public Vector3 FocusOffset { get; private set; } = new(0f, 110f, 0f);

        /// <summary>根据当前姿态冻结地面偏移与取景中心，应在所有部件加载完成后调用。若网格仍需重建（刚添加部件），则在下一处理帧完成冻结。</summary>
        public void SealBounds()
        {
            _boundsSealRequested = true;
            TrySealBounds();
        }

        private bool _boundsSealRequested;

        private void TrySealBounds()
        {
            if (_boundsSealed || !_boundsSealRequested || _surfacesDirty)
                return;
            if (Mesh is Mesh mesh && mesh.GetAabb() is { } aabb && aabb.HasVolume())
            {
                _groundOffset = aabb.Position.Y;
                FocusOffset = aabb.GetCenter();
                _boundsSealed = true;
            }
        }

        private BMD _skeleton;
        private readonly Dictionary<string, int> _skeletonBoneIndex = new();
        private SNu.Matrix4x4[] _skeletonWorld = Array.Empty<SNu.Matrix4x4>();
        private readonly List<Part> _parts = new();
        private float _animTime;
        private float _timeSeconds;
        private bool _flipV = true;
        private bool _surfacesDirty = true;
        private bool _aabbLogged;
        private bool _hasFlutteringPart;
        private WeaponTrail3D _weaponTrail;
        private int _debugLastAction = -1;
        private int _snapOffsetAction = -1;
        private float _actionSnapOffset;
        private Part _boneEffectPart;
        private readonly List<BoneAttachedSprite> _boneSprites = new();
        private BmdModel _mount;
        private int _mountVehicleIndex = -1;
        private int _mountRequestId;
        private float _mountSkillTimer;
        private int _mountIdleAction = 0;
        private int _mountRunAction = 2;
        private int _mountSkillAction = 4;
        private Vector3 _lastMountPosition;
        private bool _inSafeZone;
        private BmdModel _followerPet;
        private int _followerRequestId;
        private FollowerPetDefinition _followerDefinition;
        private float _followerPhase;

        public int VehicleIndex => _mountVehicleIndex;
        public bool IsRiding => _mountVehicleIndex >= 0 && !_inSafeZone;

        // 骑乘者动画索引；默认值为地面持剑动作集。
        public int RidingIdleAction { get; private set; } = 4;
        public int RidingWalkAction { get; private set; } = 17;
        public int RidingRunAction { get; private set; } = 26;
        public int RidingAttackAction { get; private set; } = 39;

        public override void _Ready()
        {
            _weaponTrail = new WeaponTrail3D { Name = "WeaponTrail" };
            AddChild(_weaponTrail);
        }

        public int PartCount => _parts.Count;

        // ─────────────────── 移动插值（视野实体）───────────────────
        // 共享视野状态保存逻辑目标地块；角色以行走速度滑行到目标位置，
        // 朝向按 MU 规则量化，并切换行走/待机动作，与主角的 UpdateMovement 保持一致。

        private Vector3 _moveTarget;
        private bool _movingBetweenTiles;
        private int _idleActionIndex = -1;
        private bool _dying;
        private float _deathElapsed;
        private float _deathDuration = 1.25f;
        private float _deathSink = 34f;
        private Vector3 _deathStartPosition;
        private Vector3 _deathStartScale = Vector3.One;
        private bool _snapLogged;
        private readonly System.Collections.Generic.HashSet<int> _partnerDebugActions = new();
        private Func<float, float, float> _heightSampler;

        public bool IsMoving => _movingBetweenTiles;
        public bool IsDying => _dying;
        public int IdleActionIndex { get; set; } = 0;
        public int WalkActionIndex { get; set; } = 1;

        /// <summary>设置地形高度查询函数（小数地块坐标 x, y → 世界坐标 Y）。</summary>
        public void SetHeightSampler(Func<float, float, float> sampler) => _heightSampler = sampler;

        public void SetGroundShadow(MeshInstance3D shadow)
        {
            _groundShadow = shadow;
            AddChild(shadow);
        }

        /// <summary>开始向指定世界坐标插值移动并切换到行走动作，到达后恢复待机动作。</summary>
        public void BeginMoveTo(Vector3 worldTarget, int walkActionIndex, int idleActionIndex)
        {
            if (!_movingBetweenTiles)
                _idleActionIndex = idleActionIndex;
            _moveTarget = worldTarget;
            _movingBetweenTiles = true;
            if (walkActionIndex >= 0 && ActionIndex != walkActionIndex)
                ActionIndex = walkActionIndex;
        }

        /// <summary>播放倒地动作并短暂下沉淡出，完成后由场景节点释放。</summary>
        public void BeginDeath(int deathActionIndex, float durationSeconds = 1.25f)
        {
            if (_dying)
                return;
            _dying = true;
            _movingBetweenTiles = false;
            AutoGroundSnap = false;
            _deathElapsed = 0f;
            _deathDuration = Mathf.Max(0.45f, durationSeconds);
            _deathStartPosition = Position;
            _deathStartScale = Scale;
            if (_groundShadow != null)
                _groundShadow.Visible = false;
            if (_skeleton != null && deathActionIndex >= 0 && deathActionIndex < _skeleton.Actions.Length)
                ActionIndex = deathActionIndex;
            _animTime = 0f;
        }

        // ────────────────────────────── 加载 ──────────────────────────────

        public async Task LoadSkeletonAsync(string skeletonPath)
        {
            if (_skeleton != null
                && string.Equals(SkeletonBmdPath, skeletonPath, StringComparison.OrdinalIgnoreCase))
                return;
            SkeletonBmdPath = skeletonPath;
            _skeleton = await new BMDReader().Load(skeletonPath);
            _skeletonWorld = new SNu.Matrix4x4[_skeleton.Bones.Length];
            _skeletonBoneIndex.Clear();
            for (int i = 0; i < _skeleton.Bones.Length; i++)
                _skeletonBoneIndex.TryAdd(_skeleton.Bones[i].Name, i);
            if (_skeleton.Actions.Length > 0)
                ActionIndex = Math.Clamp(ActionIndex, 0, _skeleton.Actions.Length - 1);
            GD.Print($"composite skeleton '{Path.GetFileName(skeletonPath)}': bones={_skeleton.Bones.Length} actions={_skeleton.Actions.Length}");
        }

        /// <summary>移除所有已挂载的护甲/武器/翅膀部件，用于换装刷新。</summary>
        public void ClearParts()
        {
            _parts.Clear();
            _surfacesDirty = true;
            _boundsSealed = false;
            _boundsSealRequested = false;
            _hasFlutteringPart = false;
            _aabbLogged = false;
            _snapOffsetAction = -1;
            _boneEffectPart = null;
            foreach (var fx in _boneSprites)
            {
                if (fx.Sprite != null && IsInstanceValid(fx.Sprite))
                    fx.Sprite.QueueFree();
            }
            _boneSprites.Clear();
            Mesh = null;
            _weaponTrail?.ResetTrail();
        }

        public void SetRidingActions(int idleAction, int walkAction, int runAction, int attackAction)
        {
            RidingIdleAction = idleAction;
            RidingWalkAction = walkAction;
            RidingRunAction = runAction;
            RidingAttackAction = attackAction;
        }

        public void ResetRidingActions()
        {
            RidingIdleAction = 4;
            RidingWalkAction = 17;
            RidingRunAction = 26;
            RidingAttackAction = 39;
        }

        /// <summary>与 MonoGame 的安全区下坐骑逻辑一致：在 SafeZone 地块内隐藏坐骑，并将骑乘者切回地面动画。</summary>
        public void SetInSafeZone(bool inSafeZone)
        {
            if (_inSafeZone == inSafeZone)
                return;
            bool wasRiding = IsRiding;
            _inSafeZone = inSafeZone;
            bool nowRiding = IsRiding;
            if (wasRiding == nowRiding)
                return;
            int previousIdle = IdleActionIndex;
            int previousWalk = WalkActionIndex;
            IdleActionIndex = nowRiding ? RidingIdleAction : 4;
            WalkActionIndex = nowRiding ? RidingWalkAction : 17;
            if (ActionIndex == previousIdle)
                ActionIndex = IdleActionIndex;
            else if (ActionIndex == previousWalk)
                ActionIndex = WalkActionIndex;
            if (_mount != null && IsInstanceValid(_mount))
                _mount.Visible = nowRiding && !_dying && Visible;
        }

        /// <summary>加载或替换可见坐骑模型；传入 -1 表示移除。</summary>
        public async Task SetMountAsync(int vehicleIndex, string dataRoot = null)
        {
            if (vehicleIndex >= 0 && vehicleIndex == _mountVehicleIndex
                && _mount != null && IsInstanceValid(_mount))
                return;
            int requestId = ++_mountRequestId;
            if (_mount != null && IsInstanceValid(_mount))
            {
                RemoveChild(_mount);
                _mount.Free();
            }
            _mount = null;
            _mountVehicleIndex = -1;
            _mountSkillTimer = 0f;
            if (vehicleIndex < 0)
                return;

            var definition = MountCatalog.Resolve(vehicleIndex);
            string root = string.IsNullOrEmpty(dataRoot) ? DataRoot : dataRoot;
            string path = MountCatalog.ResolveModelPath(root, vehicleIndex);
            if (definition == null || path == null)
            {
                GD.PushWarning($"mount {vehicleIndex} model missing");
                return;
            }

            var mount = new BmdModel { DataRoot = root, Name = $"Mount_{definition.Value.Name}" };
            AddChild(mount);
            try
            {
                await mount.LoadAsync(path);
            }
            catch (Exception ex)
            {
                GD.PushWarning($"mount {definition.Value.Name} load failed: {ex.Message}");
                if (IsInstanceValid(mount))
                {
                    if (mount.GetParent() != null)
                        RemoveChild(mount);
                    mount.Free();
                }
                return;
            }
            if (requestId != _mountRequestId || !IsInstanceValid(this) || !IsInstanceValid(mount))
            {
                if (IsInstanceValid(mount))
                {
                    if (mount.GetParent() != null)
                        RemoveChild(mount);
                    mount.Free();
                }
                return;
            }
            _mount = mount;
            _mountVehicleIndex = vehicleIndex;
            _mountIdleAction = definition.Value.IdleAction;
            _mountRunAction = definition.Value.RunAction;
            _mountSkillAction = definition.Value.SkillAction;
            mount.SetActionPlaySpeed(_mountIdleAction, definition.Value.IdlePlaySpeed);
            mount.SetActionPlaySpeed(_mountRunAction, definition.Value.RunPlaySpeed);
            mount.SetActionPlaySpeed(_mountSkillAction, definition.Value.SkillPlaySpeed);
            _lastMountPosition = GlobalPosition;
            mount.ActionIndex = _mountIdleAction;
            mount.Visible = IsRiding && !_dying && Visible;
            int frames = mount.HasActionInfo ? mount.GetActionInfo().frames : 0;
            GD.Print($"mount: {definition.Value.Name} ({Path.GetFileName(path)}) actions={frames}");
        }

        public void ClearMount() => SetMountAsync(-1).GetAwaiter().GetResult();

        /// <summary>加载跟随/环绕角色的非骑乘宠物。</summary>
        internal async Task SetFollowerPetAsync(FollowerPetDefinition definition, string dataRoot)
        {
            int requestId = ++_followerRequestId;
            if (_followerPet != null && IsInstanceValid(_followerPet))
            {
                if (_followerPet.GetParent() != null)
                    RemoveChild(_followerPet);
                _followerPet.Free();
            }
            _followerPet = null;
            if (string.IsNullOrEmpty(definition.ModelPath))
                return;
            var pet = new BmdModel
            {
                DataRoot = dataRoot,
                Name = $"Pet_{definition.Name}",
                ForceAdditiveBlend = definition.Additive,
            };
            AddChild(pet);
            try
            {
                await pet.LoadAsync(definition.ModelPath);
            }
            catch (Exception ex)
            {
                GD.PushWarning($"follower pet {definition.Name} load failed: {ex.Message}");
                if (IsInstanceValid(pet))
                {
                    if (pet.GetParent() != null)
                        RemoveChild(pet);
                    pet.Free();
                }
                return;
            }
            if (requestId != _followerRequestId || !IsInstanceValid(this) || !IsInstanceValid(pet))
            {
                if (IsInstanceValid(pet))
                {
                    if (pet.GetParent() != null)
                        RemoveChild(pet);
                    pet.Free();
                }
                return;
            }
            _followerPet = pet;
            _followerDefinition = definition;
            _followerPhase = (definition.HelperIndex * 1.37f) % MathF.Tau;
            pet.Scale = Vector3.One * Mathf.Clamp(definition.Scale, 0.05f, 4f);
            UpdateFollowerPet(0f);
            GD.Print($"follower pet: {definition.Name} ({Path.GetFileName(definition.ModelPath)}) scale={definition.Scale}");
        }

        public void ClearFollowerPet()
        {
            _followerRequestId++;
            if (_followerPet != null && IsInstanceValid(_followerPet))
            {
                if (_followerPet.GetParent() != null)
                    RemoveChild(_followerPet);
                _followerPet.Free();
            }
            _followerPet = null;
        }

        private void UpdateFollowerPet(float delta)
        {
            if (_followerPet == null || !IsInstanceValid(_followerPet))
                return;
            _followerPet.Visible = !_dying && !IsRiding && Visible;
            if (!_followerPet.Visible)
                return;
            float angle = _timeSeconds * _followerDefinition.OrbitSpeed + _followerPhase;
            float bob = _followerDefinition.Floating ? Mathf.Sin(_timeSeconds * 2.2f + _followerPhase) * 7f : 0f;
            float radius = _followerDefinition.OrbitRadius;
            _followerPet.Position = new Vector3(Mathf.Sin(angle) * radius,
                _followerDefinition.Height + bob, Mathf.Cos(angle) * radius);
            _followerPet.Rotation = new Vector3(0f, -angle, 0f);
        }

        public void PlayMountSkillAnimation(float seconds)
        {
            if (_mount == null)
                return;
            _mountSkillTimer = Mathf.Max(_mountSkillTimer, seconds);
            _mount.ActionIndex = _mountSkillAction;
        }

        private void UpdateMountAnimation(float delta)
        {
            if (_mount == null || !IsInstanceValid(_mount))
                return;
            _mount.Visible = IsRiding && !_dying && Visible;
            if (!IsRiding)
            {
                _mountSkillTimer = 0f;
                _mount.ActionIndex = _mountIdleAction;
                _lastMountPosition = GlobalPosition;
                return;
            }
            Vector3 position = GlobalPosition;
            bool moving = _movingBetweenTiles || (position - _lastMountPosition).LengthSquared() > 0.02f;
            _lastMountPosition = position;
            if (_mountSkillTimer > 0f)
            {
                _mountSkillTimer -= delta;
                _mount.ActionIndex = _mountSkillAction;
            }
            else
            {
                _mount.ActionIndex = moving ? _mountRunAction : _mountIdleAction;
            }
        }

        // 身体部件（LinkParentAnimation 语义）与武器（ParentBoneLink 语义）都通过此处挂载；
        // 由槽位决定锚点。
        public async Task AddPartAsync(PartSlot slot, string bmdPath, bool wingOverlay = false)
        {
            if (_skeleton == null)
                throw new InvalidOperationException("call LoadSkeletonAsync first");

            var part = new Part
            {
                Slot = slot,
                BmdPath = bmdPath,
                IsWingOverlay = wingOverlay,
                ParentBoneLink = slot switch
                {
                    PartSlot.Weapon1 => LeftHandBoneIndex,
                    PartSlot.Weapon2 => RightHandBoneIndex,
                    PartSlot.Wings => WingBoneIndex,
                    _ => -1,
                },
            };
            if (slot == PartSlot.Wings)
            {
                // 原版 MuMain 将普通翅膀整体挂在 bone[47]，并施加 (0, 0, 15) 的固定偏移。
                part.HasAttachmentOffset = true;
                part.AttachmentOffset = new SNu.Vector3(0f, 0f, 15f);
            }
            part.Bmd = await new BMDReader().Load(bmdPath);

            // 骨骼名称对齐：把部件的每根骨骼映射到共享骨架。
            part.BoneToSkeleton = new int[part.Bmd.Bones.Length];
            int matched = 0;
            for (int i = 0; i < part.Bmd.Bones.Length; i++)
            {
                part.BoneToSkeleton[i] = _skeletonBoneIndex.TryGetValue(part.Bmd.Bones[i].Name, out int s) ? s : -1;
                if (part.BoneToSkeleton[i] >= 0) matched++;
            }

            ComputeBindLocal(part);
            if (part.IsWeapon)
                ComputeWeaponTip(part);
            if (slot == PartSlot.Wings && Path.GetFileName(bmdPath).Contains("DarkLordRobe", StringComparison.OrdinalIgnoreCase))
            {
                part.IsCapeLike = true;
                ComputeCapeExtents(part);
                _hasFlutteringPart |= part.CapeHasExtents;
            }

            // 异步预加载所有纹理（在 Godot 主线程同步等待异步 IO 会死锁，见 BmdModel 说明）。
            string bmdDir = Path.GetDirectoryName(bmdPath) ?? "";
            foreach (var mesh in part.Bmd.Meshes)
            {
                if (string.IsNullOrEmpty(mesh.TexturePath) || part.Textures.ContainsKey(mesh.TexturePath))
                    continue;
                var tex = await BmdTextureLoader.LoadAsync(mesh.TexturePath, bmdDir, DataRoot);
                part.Textures[mesh.TexturePath] = tex;
                using var image = tex?.GetImage();
                part.HasAlpha[mesh.TexturePath] = image != null && image.DetectAlpha() != Image.AlphaMode.None;
            }

            _parts.Add(part);
            _surfacesDirty = true;
            _snapOffsetAction = -1;
            if (slot == PartSlot.Wings && Path.GetFileName(bmdPath).Contains("Wing403", StringComparison.OrdinalIgnoreCase))
            {
                _boneEffectPart = part;
                await CreateWing403EffectsAsync();
            }
            if (slot == PartSlot.Wings && !wingOverlay)
            {
                // 现代 Season 20 翅膀除基础模型外，可能附带独立的发光/core BMD
                // （Wing501_core1/_core2 等）；将这些同级叠层挂到同一背部骨骼锚点。
                string directory = Path.GetDirectoryName(bmdPath) ?? "";
                string stem = Path.GetFileNameWithoutExtension(bmdPath);
                if (Directory.Exists(directory) && !stem.Contains("_core", StringComparison.OrdinalIgnoreCase))
                {
                    foreach (string suffix in new[] { "_core1", "_core2" })
                    {
                        string candidate = Path.Combine(directory, stem + suffix + ".bmd");
                        if (!File.Exists(candidate))
                            continue;
                        await AddPartAsync(PartSlot.Wings, candidate, wingOverlay: true);
                    }
                }
            }

            int totalTris = 0;
            foreach (var m in part.Bmd.Meshes) totalTris += m.Triangles.Length;
            GD.Print($"part {slot}: '{Path.GetFileName(bmdPath)}' bones={part.Bmd.Bones.Length} " +
                     $"name-matched={matched} meshes={part.Bmd.Meshes.Length} tris={totalTris} " +
                     $"anchor={(part.ParentBoneLink >= 0 ? $"bone[{part.ParentBoneLink}]" : "skeleton")}");
        }

        /// <summary>为部件应用道具材质参数并重建其材质。</summary>
        public void SetPartEffect(PartSlot slot, int itemLevel, bool excellent, bool ancient, bool fullAncientSet = false)
        {
            foreach (var part in _parts)
            {
                if (part.Slot != slot)
                    continue;
                part.Effect = new ItemMaterialOptions(Math.Clamp(itemLevel, 0, 15), excellent, ancient, fullAncientSet);
                part.Materials.Clear();
            }
            _surfacesDirty = true;
        }

        // 部件自身的绑定姿态局部变换（其单一动作的第 0 帧）。
        // 部件只携带一个关键帧，层级动画由共享骨架驱动。
        private static void ComputeBindLocal(Part part)
        {
            var bones = part.Bmd.Bones;
            part.BindLocal = new SNu.Matrix4x4[bones.Length];
            for (int i = 0; i < bones.Length; i++)
            {
                var bone = bones[i];
                var local = SNu.Matrix4x4.Identity;
                if (bone != BMDTextureBone.Dummy && bone.Matrixes != null && bone.Matrixes.Length > 0)
                {
                    var bm = bone.Matrixes[0];
                    if ((bm.Position?.Length ?? 0) > 0 && (bm.Quaternion?.Length ?? 0) > 0)
                    {
                        local = SNu.Matrix4x4.CreateFromQuaternion(bm.Quaternion[0]);
                        local.Translation = bm.Position[0];
                    }
                }
                part.BindLocal[i] = local;
            }
        }

        // ────────────────────────────── 动画 ──────────────────────────────

        public bool HasActionInfo => _skeleton?.Actions.Length > 0;

        public (string name, int frames) GetActionInfo()
        {
            if (_skeleton == null || _skeleton.Actions.Length == 0)
                return ("n/a", 0);
            var action = _skeleton.Actions[Math.Clamp(ActionIndex, 0, _skeleton.Actions.Length - 1)];
            return ($"#{ActionIndex}", action.NumAnimationKeys);
        }

        public void NextAction()
        {
            if (_skeleton == null || _skeleton.Actions.Length == 0) return;
            ActionIndex = (ActionIndex + 1) % _skeleton.Actions.Length;
            _animTime = 0f;
            GD.Print($"action -> {ActionIndex} ({_skeleton.Actions[ActionIndex].NumAnimationKeys} frames)");
        }

        public void PrevAction()
        {
            if (_skeleton == null || _skeleton.Actions.Length == 0) return;
            ActionIndex = (ActionIndex - 1 + _skeleton.Actions.Length) % _skeleton.Actions.Length;
            _animTime = 0f;
            GD.Print($"action -> {ActionIndex} ({_skeleton.Actions[ActionIndex].NumAnimationKeys} frames)");
        }

        public void ToggleFlipV()
        {
            _flipV = !_flipV;
            _surfacesDirty = true;
        }

        public override void _Process(double delta)
        {
            _timeSeconds += (float)delta;
            // 向待到达目标滑行（与主角相同的行走速度与朝向规则；
            // 通过注入的高度采样器贴合地形）。
            if (_movingBetweenTiles && !_dying)
            {
                const float speed = 300f; // 行走速度，单位/秒（1 地块 = 100）
                var pos = Position;
                var to = _moveTarget - pos;
                to.Y = 0;
                float step = speed * (float)delta;
                if (to.Length() <= step)
                {
                    Position = new Vector3(_moveTarget.X, pos.Y, _moveTarget.Z);
                    _movingBetweenTiles = false;
                    if (_idleActionIndex >= 0)
                        ActionIndex = _idleActionIndex;
                }
                else
                {
                    var dir = to.Normalized();
                    pos += dir * step;
                    Position = pos; // Y 坐标由落地吸附流程处理
                    float heading = Mathf.Atan2(dir.X, dir.Z);
                    float snapped = Mathf.Snapped(heading, Mathf.Pi / 8f);
                    Rotation = new Vector3(0, snapped + Mathf.Pi, 0);
                }
                _surfacesDirty = true;
            }

            if (_skeleton != null && _skeleton.Actions.Length > 0 && _parts.Count > 0)
            {
                var action = _skeleton.Actions[Math.Clamp(ActionIndex, 0, _skeleton.Actions.Length - 1)];
                if (action.NumAnimationKeys > 0
                    && (action.NumAnimationKeys > 1 || _surfacesDirty || _hasFlutteringPart))
                {
                    _animTime += (float)delta * AnimationSpeed * GetEffectiveActionSpeed(action, ActionIndex);
                    float frame = _dying
                        ? Mathf.Min(_animTime, Mathf.Max(0f, action.NumAnimationKeys - 1f))
                        : _animTime % action.NumAnimationKeys;
                    int frame0 = (int)frame;
                    int frame1 = _dying
                        ? Mathf.Min(frame0 + 1, action.NumAnimationKeys - 1)
                        : (frame0 + 1) % action.NumAnimationKeys;
                    BuildSurfaces(frame0, frame1, frame - frame0);
                    _surfacesDirty = false;
                    TrySealBounds();
                    if (OS.GetEnvironment("MU_SPIKE_DEBUG_ACTION") == "1" && _debugLastAction != ActionIndex)
                    {
                        _debugLastAction = ActionIndex;
                        GD.Print($"anim action={ActionIndex} lock={action.LockPositions} aabb={Mesh?.GetAabb()} focus={FocusOffset} pos={GlobalPosition}");
                    }
                }
            }

            UpdateWeaponTrail((float)delta);
            UpdateBoneAttachedEffects();
            UpdateMountAnimation((float)delta);
            UpdateFollowerPet((float)delta);

            if (_dying)
                UpdateDeathVisual((float)delta);
            else
                SnapToTerrain();
        }

        private void UpdateDeathVisual(float delta)
        {
            _deathElapsed += delta;
            float t = Mathf.Clamp(_deathElapsed / _deathDuration, 0f, 1f);
            float sink = Mathf.Clamp((t - 0.18f) / 0.82f, 0f, 1f);
            sink *= sink;
            Position = _deathStartPosition - Vector3.Up * (_deathSink * sink);
            Scale = _deathStartScale * Mathf.Lerp(1f, 0.86f, sink);
            Transparency = Mathf.Clamp((t - 0.12f) / 0.78f, 0f, 1f);
            if (t >= 1f)
                Visible = false;
        }

        private float GetEffectiveActionSpeed(BMDTextureAction action, int actionIndex)
        {
            float sourceSpeed = action.PlaySpeed == 0f ? 1f : action.PlaySpeed;
            if (!UsePlayerActionSpeeds)
                return sourceSpeed;

            // 与 PlayerObject.InitializeActionSpeeds 一致：骑乘动作使用独立速度表。
            if (actionIndex >= (int)PlayerAction.PlayerFenrirAttack
                && actionIndex <= (int)PlayerAction.PlayerFenrirWalkOneLeft)
            {
                if (actionIndex is >= (int)PlayerAction.PlayerFenrirRun
                    and <= (int)PlayerAction.PlayerFenrirRunOneLeftElf)
                {
                    return 0.71f;
                }
                if (actionIndex is >= (int)PlayerAction.PlayerFenrirStand
                    and <= (int)PlayerAction.PlayerFenrirStandOneLeft)
                {
                    return 0.40f;
                }
                if (actionIndex is >= (int)PlayerAction.PlayerFenrirWalk
                    and <= (int)PlayerAction.PlayerFenrirWalkOneLeft)
                {
                    return 0.45f;
                }
                return actionIndex switch
                {
                    (int)PlayerAction.PlayerFenrirAttackMagic => 0.30f,
                    (int)PlayerAction.PlayerFenrirAttackDarklordStrike => 0.30f,
                    (int)PlayerAction.PlayerFenrirAttackDarklordSword => 0.28f,
                    (int)PlayerAction.PlayerFenrirAttackDarklordTeleport => 0.30f,
                    (int)PlayerAction.PlayerFenrirAttackDarklordFlash => 0.30f,
                    _ => 0.45f,
                };
            }

            if (actionIndex >= (int)PlayerAction.PlayerRageFenrir
                && actionIndex <= (int)PlayerAction.PlayerRageFenrirAttackRight)
            {
                if (actionIndex is >= (int)PlayerAction.PlayerRageFenrirRun
                    and <= (int)PlayerAction.PlayerRageFenrirRunOneLeft)
                {
                    return 0.355f;
                }
                if (actionIndex is >= (int)PlayerAction.PlayerRageFenrirStandTwoSword
                    and <= (int)PlayerAction.PlayerRageFenrirStandOneLeft)
                {
                    return 0.20f;
                }
                if (actionIndex == (int)PlayerAction.PlayerRageFenrirStand)
                    return 0.21f;
                if (actionIndex is >= (int)PlayerAction.PlayerRageFenrirTwoSword
                    and <= (int)PlayerAction.PlayerRageFenrirOneLeft)
                {
                    return 0.225f;
                }
                return 0.45f;
            }

            if (actionIndex is >= 1 and <= 14)
                return actionIndex switch
                {
                    4 => 0.26f,
                    >= 5 and <= 7 => 0.24f,
                    8 or 9 => 0.22f,
                    3 => 0.24f,
                    10 => 0.30f,
                    _ => 0.28f,
                };
            if (actionIndex is >= 15 and <= 22)
                return 0.38f;
            if (actionIndex == 23)
                return 0.44f;
            if (actionIndex == 24)
                return 0.35f;
            if (actionIndex is >= 25 and <= 37)
                return actionIndex switch
                {
                    32 => 0.76f,
                    33 => 0.35f,
                    _ => 0.34f,
                };
            return sourceSpeed;
        }

        internal void SnapToTerrain()
        {
            if (!AutoGroundSnap || _heightSampler == null || Mesh == null)
                return;

            Vector3 position = GlobalPosition;
            float ground = _heightSampler(position.X / TerrainSpike.TileSize, position.Z / TerrainSpike.TileSize);
            // 每个动作都有自己的绑定偏移（部分攻击动画会整体下沉骨架）。
            // 按动作缓存偏移，而不是复用待机绑定偏移，否则主角会陷入地形。
            if (_snapOffsetAction != ActionIndex)
            {
                _snapOffsetAction = ActionIndex;
                _actionSnapOffset = Mesh.GetAabb().Position.Y;
            }
            float offset = _actionSnapOffset;
            float y = ground - offset;
            if (Mathf.Abs(position.Y - y) > 0.001f)
                GlobalPosition = new Vector3(position.X, y, position.Z);
            if (_groundShadow != null)
                _groundShadow.Position = new Vector3(0, offset + 0.5f, 0);

            if (!_snapLogged && OS.GetEnvironment("MU_SPIKE_DEBUG_SNAP") == "1")
            {
                _snapLogged = true;
                GD.Print($"snap: pos=({position.X:F0},{position.Z:F0}) ground={ground:F1} offset={offset:F1} y={y:F1} action=#{ActionIndex}");
            }
        }

        // ────────────────────────────── 蒙皮 ──────────────────────────────

        // 共享骨架的骨骼级联（与 BmdModel/ModelObject.Animation 相同的数学计算：
        // 逐骨骼由关键帧得到局部变换，并按行向量顺序级联）。
        private void UpdateSkeletonWorld(int frame0, int frame1, float t)
        {
            var bones = _skeleton.Bones;
            var action = _skeleton.Actions[Math.Clamp(ActionIndex, 0, _skeleton.Actions.Length - 1)];
            for (int i = 0; i < bones.Length; i++)
            {
                var bone = bones[i];
                if (bone == BMDTextureBone.Dummy || bone.Matrixes == null || ActionIndex >= bone.Matrixes.Length)
                {
                    _skeletonWorld[i] = SNu.Matrix4x4.Identity;
                    continue;
                }

                var bm = bone.Matrixes[ActionIndex];
                int numPos = bm.Position?.Length ?? 0;
                int numQuat = bm.Quaternion?.Length ?? 0;
                if (numPos == 0 || numQuat == 0)
                {
                    _skeletonWorld[i] = SNu.Matrix4x4.Identity;
                    continue;
                }

                int maxFrame = Math.Min(numPos, numQuat) - 1;
                int f0 = Math.Min(frame0, maxFrame);
                int f1 = Math.Min(frame1, maxFrame);
                float boneT = f0 == f1 ? 0f : t;

                SNu.Matrix4x4 local;
                if (boneT == 0f)
                {
                    local = SNu.Matrix4x4.CreateFromQuaternion(bm.Quaternion[f0]);
                    local.Translation = bm.Position[f0];
                }
                else
                {
                    var q = Nlerp(bm.Quaternion[f0], bm.Quaternion[f1], boneT);
                    var p0 = bm.Position[f0];
                    var p1 = bm.Position[f1];
                    local = SNu.Matrix4x4.CreateFromQuaternion(q);
                    local.M41 = p0.X + (p1.X - p0.X) * boneT;
                    local.M42 = p0.Y + (p1.Y - p0.Y) * boneT;
                    local.M43 = p0.Z + (p1.Z - p0.Z) * boneT;
                }

                // 攻击动画带有根位移。MonoGame 的 ModelObject.Animation 会锁定根骨骼 X/Y，
                // 仅保留动画中的 Z，否则主角挥砍时会移出画面。
                if (i == 0 && action.LockPositions)
                    local.Translation = new SNu.Vector3(bm.Position[0].X, bm.Position[0].Y, local.M43);

                _skeletonWorld[i] = bone.Parent >= 0 && bone.Parent < bones.Length
                    ? local * _skeletonWorld[bone.Parent]
                    : local;
            }
        }

        // 各部件的世界矩阵。身体部件：与共享骨架同名（按名称）的骨骼直接采用动画后的骨架矩阵；
        // 部件独有骨骼则在其（可能被覆盖的）父级下进行绑定局部级联。
        // 武器：整个绑定级联以动画后的手部骨骼为根，
        // 对应 ModelObject.RecalculateWorldPosition 的 local * ParentBodyOrigin * parent 链。
        private static void UpdatePartWorld(Part part, SNu.Matrix4x4[] skeletonWorld, SNu.Matrix4x4[] partWorld)
        {
            var anchor = part.ParentBoneLink >= 0 && part.ParentBoneLink < skeletonWorld.Length
                ? skeletonWorld[part.ParentBoneLink]
                : SNu.Matrix4x4.Identity;
            var attachment = part.HasAttachmentOffset
                ? SNu.Matrix4x4.CreateTranslation(part.AttachmentOffset)
                : SNu.Matrix4x4.Identity;

            var bones = part.Bmd.Bones;
            for (int i = 0; i < bones.Length; i++)
            {
                if (!part.IsAnchored && part.BoneToSkeleton[i] >= 0 && part.BoneToSkeleton[i] < skeletonWorld.Length)
                {
                    partWorld[i] = skeletonWorld[part.BoneToSkeleton[i]];
                    continue;
                }

                var parent = bones[i].Parent;
                partWorld[i] = parent >= 0 && parent < i && parent < partWorld.Length
                    ? part.BindLocal[i] * partWorld[parent]
                    : part.BindLocal[i] * attachment * anchor;
            }
        }

        private static SNu.Quaternion Nlerp(SNu.Quaternion q0, SNu.Quaternion q1, float t)
        {
            float dot = q0.X * q1.X + q0.Y * q1.Y + q0.Z * q1.Z + q0.W * q1.W;
            SNu.Quaternion result;
            if (dot < 0f)
            {
                result = new SNu.Quaternion(q0.X - (q1.X + q0.X) * t, q0.Y - (q1.Y + q0.Y) * t,
                                            q0.Z - (q1.Z + q0.Z) * t, q0.W - (q1.W + q0.W) * t);
            }
            else
            {
                result = new SNu.Quaternion(q0.X + (q1.X - q0.X) * t, q0.Y + (q1.Y - q0.Y) * t,
                                            q0.Z + (q1.Z - q0.Z) * t, q0.W + (q1.W - q0.W) * t);
            }
            return SNu.Quaternion.Normalize(result);
        }

        // ────────────────────────────── 网格构建 ──────────────────────────────

        public void BuildSurfaces(int frame0, int frame1 = -1, float t = 0f)
        {
            if (frame1 < 0) { frame1 = frame0; t = 0f; }
            UpdateSkeletonWorld(frame0, frame1, t);

            var arrMesh = new ArrayMesh();
            foreach (var part in _parts)
            {
                if (part.WorldScratch == null || part.WorldScratch.Length != part.Bmd.Bones.Length)
                    part.WorldScratch = new SNu.Matrix4x4[part.Bmd.Bones.Length];
                UpdatePartWorld(part, _skeletonWorld, part.WorldScratch);

                for (int meshIndex = 0; meshIndex < part.Bmd.Meshes.Length; meshIndex++)
                {
                    var mesh = part.Bmd.Meshes[meshIndex];
                    int count = 0;
                    foreach (var tri in mesh.Triangles)
                        count += tri.Polygon;
                    if (count == 0) continue;

                    var positions = new Vector3[count];
                    var normals = new Vector3[count];
                    var uvs = new Vector2[count];
                    var indices = new int[count];

                    int v = 0;
                    foreach (var tri in mesh.Triangles)
                    {
                        for (int j = 0; j < tri.Polygon; j++)
                        {
                            int vi = tri.VertexIndex[j];
                            var vert = mesh.Vertices[vi];
                            var pos = vert.Node >= 0 && vert.Node < part.WorldScratch.Length
                                ? FastTransform(part.WorldScratch[vert.Node], vert.Position)
                                : vert.Position;
                            if (part.IsCapeLike && part.CapeHasExtents)
                                pos = DeformCape(part, pos, vert.Position, vert.Node);
                            // MU 世界以 Z 为上；Godot 以 Y 为上。坐标重映射为 (x, y, z) → (x, z, y)。
                            positions[v] = new Vector3(pos.X, pos.Z, pos.Y);

                            int ni = tri.NormalIndex[j];
                            var nrm = mesh.Normals[ni].Normal;
                            normals[v] = new Vector3(nrm.X, nrm.Z, nrm.Y).Normalized();

                            var tc = mesh.TexCoords[tri.TexCoordIndex[j]];
                            uvs[v] = _flipV ? new Vector2(tc.U, 1f - tc.V) : new Vector2(tc.U, tc.V);
                            indices[v] = v;
                            v++;
                        }
                    }

                    var surface = new Godot.Collections.Array();
                    surface.Resize((int)Mesh.ArrayType.Max);
                    surface[(int)Mesh.ArrayType.Vertex] = positions;
                    surface[(int)Mesh.ArrayType.Normal] = normals;
                    surface[(int)Mesh.ArrayType.TexUV] = uvs;
                    surface[(int)Mesh.ArrayType.Index] = indices;
                    arrMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surface);

                    if (!part.Materials.TryGetValue(meshIndex, out Material mat))
                    {
                        part.Textures.TryGetValue(mesh.TexturePath ?? string.Empty, out var tex);
                        mat = CreatePartMaterial(part, meshIndex, mesh, tex);
                        part.Materials[meshIndex] = mat;
                    }
                    arrMesh.SurfaceSetMaterial(arrMesh.GetSurfaceCount() - 1, mat);
                }
            }
            Mesh = arrMesh;

            // 调试：在模型空间输出各部件的最低顶点（MU_SPIKE_DEBUG_SNAP=1），
            // 每个动作打印一次，用于判断哪个部件决定地面线。
            if (OS.GetEnvironment("MU_SPIKE_DEBUG_SNAP") == "1" && _partnerDebugActions.Add(ActionIndex * 100 + _parts.Count))
            {
                foreach (var part in _parts)
                {
                    float pMinY = float.MaxValue, pMaxY = float.MinValue;
                    foreach (var mesh in part.Bmd.Meshes)
                        foreach (var v in mesh.Vertices)
                        {
                            var p = v.Node >= 0 && v.Node < part.WorldScratch.Length
                                ? FastTransform(part.WorldScratch[v.Node], v.Position)
                                : v.Position;
                            // MU 的 Z 轴向上 → Godot 的 Y 对应旧 Z
                            pMinY = Mathf.Min(pMinY, p.Z);
                            pMaxY = Mathf.Max(pMaxY, p.Z);
                        }
                    GD.Print($"partbounds: action={ActionIndex} slot={part.Slot} mesh={Path.GetFileName(part.BmdPath)} minY={pMinY:F1} maxY={pMaxY:F1}");
                }
            }

            if (!_aabbLogged)
            {
                _aabbLogged = true;
                // 诊断：手动计算每个变换后顶点的 MU 空间包围盒，
                // 以便离线核对蒙皮边界与原始数据是否一致。
                var min = new SNu.Vector3(float.MaxValue);
                var max = new SNu.Vector3(float.MinValue);
                foreach (var part in _parts)
                    foreach (var mesh in part.Bmd.Meshes)
                        foreach (var v in mesh.Vertices)
                        {
                            var p = v.Node >= 0 && v.Node < part.WorldScratch.Length
                                ? FastTransform(part.WorldScratch[v.Node], v.Position)
                                : v.Position;
                            min = SNu.Vector3.Min(min, p);
                            max = SNu.Vector3.Max(max, p);
                        }
                GD.Print($"composite skinned aabb: {GetAabb()} (surfaces={arrMesh.GetSurfaceCount()}) " +
                         $"f0={frame0} f1={frame1} t={t:F3} action={ActionIndex} " +
                         $"MU bbox min={min} max={max}");
            }
        }

        // ─────────────────────── 道具材质 / 翅膀 ───────────────────────

        private Material CreatePartMaterial(Part part, int meshIndex, BMDTextureMesh mesh, Texture2D texture)
        {
            texture ??= BmdTextureLoader.FallbackTexture;
            bool isWing = part.Slot == PartSlot.Wings;
            if (part.Effect.IsActive && !isWing && ShouldApplyItemMaterial(part, meshIndex))
                return EquipmentMaterial.Get(texture, part.Effect);

            if (isWing && part.IsWingOverlay)
            {
                return new StandardMaterial3D
                {
                    AlbedoTexture = texture,
                    CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                    Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                    BlendMode = BaseMaterial3D.BlendModeEnum.Add,
                    DisableReceiveShadows = true,
                };
            }

            bool hasAlpha = part.HasAlpha.TryGetValue(mesh.TexturePath ?? string.Empty, out bool alpha) && alpha;
            var material = new StandardMaterial3D
            {
                AlbedoTexture = texture,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                ShadingMode = BaseMaterial3D.ShadingModeEnum.PerPixel,
                Roughness = isWing ? 0.78f : 0.92f,
            };
            if (isWing)
                material.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
            else if (hasAlpha)
                material.Transparency = BaseMaterial3D.TransparencyEnum.AlphaScissor;
            return material;
        }

        private static bool ShouldApplyItemMaterial(Part part, int meshIndex)
        {
            if (part.Slot != PartSlot.Helm)
                return true;
            return meshIndex == GetHelmetShellMeshIndex(Path.GetFileNameWithoutExtension(part.BmdPath));
        }

        // 移植自 Client.Main/Objects/Player/HelmModelRules.cs：只有头盔外壳应用道具材质，
        // 其下方的面部网格保持普通材质。
        private static int GetHelmetShellMeshIndex(string modelName)
        {
            string candidate = Path.GetFileNameWithoutExtension(modelName ?? string.Empty);
            if (candidate.Length == 0)
                return 0;
            if (candidate.Equals("HelmMale01", StringComparison.OrdinalIgnoreCase)
                || candidate.Equals("HelmMale03", StringComparison.OrdinalIgnoreCase)
                || candidate.Equals("HelmElf01", StringComparison.OrdinalIgnoreCase)
                || candidate.Equals("HelmElf02", StringComparison.OrdinalIgnoreCase)
                || candidate.Equals("HelmElf03", StringComparison.OrdinalIgnoreCase)
                || candidate.Equals("HelmElf04", StringComparison.OrdinalIgnoreCase)
                || candidate.Equals("HelmMale25", StringComparison.OrdinalIgnoreCase)
                || candidate.StartsWith("new_helm", StringComparison.OrdinalIgnoreCase))
                return 1;
            return 0;
        }

        private static void ComputeWeaponTip(Part part)
        {
            part.TipBone = -1;
            part.TipLocal = SNu.Vector3.Zero;
            if (part.Bmd?.Bones == null || part.Bmd.Bones.Length == 0)
                return;

            var boneWorld = new SNu.Matrix4x4[part.Bmd.Bones.Length];
            for (int i = 0; i < part.Bmd.Bones.Length; i++)
            {
                int parent = part.Bmd.Bones[i].Parent;
                boneWorld[i] = parent >= 0 && parent < i
                    ? part.BindLocal[i] * boneWorld[parent]
                    : part.BindLocal[i];
            }

            SNu.Vector3 reference = new SNu.Vector3(boneWorld[0].M41, boneWorld[0].M42, boneWorld[0].M43);
            if (SelectTipVertex(part, boneWorld, reference, preferSkinned: true, out var tipLocal, out int tipBone)
                || SelectTipVertex(part, boneWorld, reference, preferSkinned: false, out tipLocal, out tipBone))
            {
                part.TipLocal = tipLocal;
                part.TipBone = tipBone;
            }
        }

        private static bool SelectTipVertex(Part part, SNu.Matrix4x4[] boneWorld, SNu.Vector3 reference,
            bool preferSkinned, out SNu.Vector3 tipLocal, out int tipBone)
        {
            bool found = false;
            float best = float.MinValue;
            tipLocal = SNu.Vector3.Zero;
            tipBone = -1;
            foreach (var mesh in part.Bmd.Meshes)
            {
                foreach (var vertex in mesh.Vertices)
                {
                    if (preferSkinned && (vertex.Node < 0 || vertex.Node >= boneWorld.Length))
                        continue;
                    SNu.Vector3 pos = vertex.Node >= 0 && vertex.Node < boneWorld.Length
                        ? SNu.Vector3.Transform(vertex.Position, boneWorld[vertex.Node])
                        : vertex.Position;
                    float distance = SNu.Vector3.DistanceSquared(pos, reference);
                    if (distance > best)
                    {
                        best = distance;
                        tipLocal = vertex.Position;
                        tipBone = vertex.Node;
                        found = true;
                    }
                }
            }
            return found;
        }

        private void UpdateWeaponTrail(float delta)
        {
            if (_weaponTrail == null)
                return;
            Part weapon = null;
            foreach (var part in _parts)
            {
                if (part.Slot == PartSlot.Weapon2)
                {
                    weapon = part;
                    break;
                }
                if (part.Slot == PartSlot.Weapon1)
                    weapon ??= part;
            }
            if (weapon == null || weapon.TipBone < 0 || weapon.WorldScratch == null
                || !IsVisibleInTree() || _dying)
            {
                _weaponTrail.Sample(Vector3.Zero, delta, false);
                return;
            }

            SNu.Vector3 tipMu = FastTransform(weapon.WorldScratch[weapon.TipBone], weapon.TipLocal);
            Vector3 tipLocalGodot = new(tipMu.X, tipMu.Z, tipMu.Y);
            Vector3 tipWorld = GlobalTransform * tipLocalGodot;
            _weaponTrail.SetColor(TrailColor(weapon));
            _weaponTrail.Sample(tipWorld, delta, true);
        }

        private static Color TrailColor(Part weapon)
        {
            if (weapon.Effect.Ancient) return new Color(0.45f, 0.9f, 1f);
            if (weapon.Effect.Excellent) return new Color(0.5f, 1f, 0.6f);
            if (weapon.Effect.Level >= 7) return new Color(1f, 0.82f, 0.55f);
            return new Color(0.8f, 0.9f, 1f);
        }

        private static void ComputeCapeExtents(Part part)
        {
            float minX = float.MaxValue, maxX = float.MinValue;
            float minY = float.MaxValue, maxY = float.MinValue;
            float minZ = float.MaxValue, maxZ = float.MinValue;
            foreach (var mesh in part.Bmd.Meshes)
            foreach (var vertex in mesh.Vertices)
            {
                var p = vertex.Position;
                minX = MathF.Min(minX, p.X); maxX = MathF.Max(maxX, p.X);
                minY = MathF.Min(minY, p.Y); maxY = MathF.Max(maxY, p.Y);
                minZ = MathF.Min(minZ, p.Z); maxZ = MathF.Max(maxZ, p.Z);
            }
            float rangeX = maxX - minX, rangeY = maxY - minY, rangeZ = maxZ - minZ;
            part.CapeVerticalAxis = 2;
            part.CapeMinAxis = minZ;
            part.CapeMaxAxis = maxZ;
            if (rangeY > rangeZ && rangeY >= rangeX)
            {
                part.CapeVerticalAxis = 1;
                part.CapeMinAxis = minY;
                part.CapeMaxAxis = maxY;
            }
            else if (rangeX > rangeZ && rangeX > rangeY)
            {
                part.CapeVerticalAxis = 0;
                part.CapeMinAxis = minX;
                part.CapeMaxAxis = maxX;
            }
            part.CapeHasExtents = part.CapeMinAxis < part.CapeMaxAxis;
            int hash = part.BmdPath?.GetHashCode() ?? 0;
            part.CapeSeed1 = (hash & 0xFF) / 255f * MathF.Tau;
            part.CapeSeed2 = ((hash >> 8) & 0xFF) / 255f * MathF.Tau;
            part.CapeSeed3 = ((hash >> 16) & 0xFF) / 255f * MathF.Tau;
        }

        // 移植自 WingObject.DeformVertex：固定暗黑领主披风顶部，
        // 让底部随缓慢阵风与确定性局部波形飘动。
        private SNu.Vector3 DeformCape(Part part, SNu.Vector3 transformed, SNu.Vector3 localPosition, short node)
        {
            float range = part.CapeMaxAxis - part.CapeMinAxis;
            if (range <= 0.0001f)
                return transformed;
            float coord = GetAxisComponent(localPosition, part.CapeVerticalAxis);
            float t = Mathf.Clamp((part.CapeMaxAxis - coord) / range, 0f, 1f);
            if (t <= 0f)
                return transformed;

            GetLateralAxes(part.CapeVerticalAxis, out int axisA, out int axisB);
            float lateralA = GetAxisComponent(localPosition, axisA);
            float lateralB = GetAxisComponent(localPosition, axisB);
            float localSeed = CapeHash(localPosition, node);
            float baseTime = _timeSeconds;
            float gust = 0.75f + 0.18f * MathF.Sin(baseTime * 0.55f + part.CapeSeed1)
                + 0.12f * MathF.Sin(baseTime * 1.05f + part.CapeSeed2);
            float phase = baseTime * 2.5f * (0.7f + localSeed * 0.6f) + localSeed * MathF.Tau
                + part.CapeSeed3 + lateralA * 0.03f + lateralB * 0.08f;
            float wave = (MathF.Sin(phase)
                + MathF.Sin(phase * 1.7f + part.CapeSeed2 + lateralA * 0.06f) * 0.35f
                + MathF.Sin(phase * 0.5f + part.CapeSeed1 + lateralB * 0.02f) * 0.2f) * gust;
            float amp = MathF.Max(range * 0.1f, 1.5f) * t;
            var offset = new SNu.Vector3();
            AddAxisOffset(ref offset, axisA, wave * amp * 0.4f);
            AddAxisOffset(ref offset, axisB, wave * amp);
            return transformed + offset;
        }

        private static float GetAxisComponent(SNu.Vector3 v, int axis) => axis switch { 0 => v.X, 1 => v.Y, _ => v.Z };

        private static void GetLateralAxes(int verticalAxis, out int axisA, out int axisB)
        {
            switch (verticalAxis)
            {
                case 0: axisA = 1; axisB = 2; break;
                case 1: axisA = 0; axisB = 2; break;
                default: axisA = 0; axisB = 1; break;
            }
        }

        private static void AddAxisOffset(ref SNu.Vector3 v, int axis, float delta)
        {
            switch (axis)
            {
                case 0: v.X += delta; break;
                case 1: v.Y += delta; break;
                default: v.Z += delta; break;
            }
        }

        private static float CapeHash(SNu.Vector3 p, short node)
        {
            float h = p.X * 0.137f + p.Y * 0.713f + p.Z * 1.371f + node * 0.17f;
            float v = MathF.Sin(h) * 43758.5453f;
            return v - MathF.Floor(v);
        }

        // ───────────────────── WING403 饰品特效 ─────────────────────

        // 移植自 Client.Main/Objects/Wings/Wing403.cs：在八根翅膀骨骼上挂橙色 Light 精灵
        // （Effect/flare01），并在其中四根骨骼上挂白色 cursor-pin 精灵（Effect/cursorpin02）。
        private async Task CreateWing403EffectsAsync()
        {
            if (string.IsNullOrEmpty(DataRoot) || _boneEffectPart == null)
                return;
            Texture2D flare = await BmdTextureLoader.TryLoadFileAsync(Path.Combine(DataRoot, "Effect", "flare01.OZJ"));
            Texture2D cursor = await BmdTextureLoader.TryLoadFileAsync(Path.Combine(DataRoot, "Effect", "cursorpin02.OZJ"));
            if (!IsInsideTree() || !_parts.Contains(_boneEffectPart))
                return;

            int[] lightBones = [9, 23, 65, 93, 38, 80, 62, 6];
            if (flare != null)
            {
                for (int i = 0; i < lightBones.Length; i++)
                {
                    var sprite = new SkillSprite { Name = $"WingLight{i}" };
                    AddChild(sprite);
                    sprite.Initialize(flare, new Color(1f, 0.7f, 0.2f, 0.85f), 72f, 72f, additive: true);
                    _boneSprites.Add(new BoneAttachedSprite
                    {
                        Sprite = sprite,
                        Bone = lightBones[i],
                        Phase = i * 0.7f,
                        Cursor = false,
                    });
                }
            }
            int[] cursorBones = [65, 93, 38, 80];
            if (cursor != null)
            {
                for (int i = 0; i < cursorBones.Length; i++)
                {
                    var sprite = new SkillSprite { Name = $"WingCursor{i}" };
                    AddChild(sprite);
                    sprite.Initialize(cursor, new Color(1f, 1f, 1f, 0.9f), 56f, 56f, additive: true);
                    _boneSprites.Add(new BoneAttachedSprite
                    {
                        Sprite = sprite,
                        Bone = cursorBones[i],
                        Phase = i * 1.3f,
                        Cursor = true,
                    });
                }
            }
        }

        private void UpdateBoneAttachedEffects()
        {
            if (_boneSprites.Count == 0)
                return;
            bool visible = IsVisibleInTree() && !_dying;
            bool hasPart = _boneEffectPart != null && _boneEffectPart.WorldScratch != null;
            Camera3D camera = hasPart ? GetViewport()?.GetCamera3D() : null;
            foreach (var fx in _boneSprites)
            {
                if (fx.Sprite == null || !IsInstanceValid(fx.Sprite))
                    continue;
                if (!visible || !hasPart || fx.Bone < 0 || fx.Bone >= _boneEffectPart.WorldScratch.Length || camera == null)
                {
                    fx.Sprite.Visible = false;
                    continue;
                }
                var m = _boneEffectPart.WorldScratch[fx.Bone];
                Vector3 local = new(m.M41, m.M43, m.M42);
                fx.Sprite.Visible = true;
                fx.Sprite.GlobalPosition = GlobalTransform * local;
                fx.Sprite.Roll = _timeSeconds * (fx.Cursor ? -1.2f : 0.8f) + fx.Phase;
                fx.Sprite.FollowCamera(camera);
            }
        }

        private static SNu.Vector3 FastTransform(in SNu.Matrix4x4 m, in SNu.Vector3 p)
        {
            return new SNu.Vector3(
                p.X * m.M11 + p.Y * m.M21 + p.Z * m.M31 + m.M41,
                p.X * m.M12 + p.Y * m.M22 + p.Z * m.M32 + m.M42,
                p.X * m.M13 + p.Y * m.M23 + p.Z * m.M33 + m.M43);
        }

        // ────────────────────────────── 部件状态 ──────────────────────────────

        private sealed class BoneAttachedSprite
        {
            public SkillSprite Sprite;
            public int Bone = -1;
            public float Phase;
            public bool Cursor;
        }

        private sealed class Part
        {
            public PartSlot Slot;
            public string BmdPath;
            public BMD Bmd;
            public int ParentBoneLink = -1;      // 武器：骨架手部骨骼索引
            public int[] BoneToSkeleton;          // 各部件骨骼：对应骨架索引或 -1
            public SNu.Matrix4x4[] BindLocal;     // 部件自身的绑定姿态局部矩阵
            public SNu.Matrix4x4[] WorldScratch;  // 逐帧世界矩阵
            public bool HasAttachmentOffset;
            public SNu.Vector3 AttachmentOffset;
            public readonly Dictionary<string, Texture2D> Textures = new();
            public readonly Dictionary<string, bool> HasAlpha = new(StringComparer.OrdinalIgnoreCase);
            public readonly Dictionary<int, Material> Materials = new();
            public ItemMaterialOptions Effect = ItemMaterialOptions.None;
            public int TipBone = -1;
            public SNu.Vector3 TipLocal;
            public bool IsCapeLike;
            public bool IsWingOverlay;
            public bool CapeHasExtents;
            public int CapeVerticalAxis = 2;
            public float CapeMinAxis;
            public float CapeMaxAxis;
            public float CapeSeed1, CapeSeed2, CapeSeed3;
            public bool IsWeapon => Slot is PartSlot.Weapon1 or PartSlot.Weapon2;
            public bool IsAnchored => Slot is PartSlot.Weapon1 or PartSlot.Weapon2 or PartSlot.Wings;
        }
    }
}
