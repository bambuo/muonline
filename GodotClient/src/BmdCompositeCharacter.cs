// GodotClient/src/BmdCompositeCharacter.cs
// Composite character renderer: multiple part BMDs (body/armor/helm/pants/
// gloves/boots/weapons) driven by ONE shared skeleton file (Player/player.bmd,
// 60 bones / 380 actions), aligned by BONE NAME.
//
// Mirrors the MonoGame client's assembly semantics:
//  - Client.Main/Objects/Player/PlayerObject.cs: the player Model is the shared
//    skeleton ("Player/Player.bmd"); body parts are child ModelObjects with
//    LinkParentAnimation = true, i.e. they reuse the parent's bone transforms.
//    Part BMDs repeat the same Bip01 hierarchy (matched here by name, falling
//    back to the part's own bind pose for part-only bones such as dummies).
//  - Weapons are child ModelObjects with LinkParentAnimation = false and
//    ParentBoneLink = hand bone (PlayerObject.LeftHandBoneIndex = 33,
//    RightHandBoneIndex = 42): world = local(identity) * handBone * parent.
//    Here each weapon vertex is transformed by (weapon bind cascade) *
//    (animated hand bone matrix), then baked into the same CPU-deformed mesh.
//
// Rendering keeps the BmdModel spike strategy: per-frame CPU bone cascade +
// vertex transform into a rebuilt ArrayMesh with one surface per texture.

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Client.Data.BMD;
using Godot;
using SNu = System.Numerics;

namespace MuGodotClient
{
    public partial class BmdCompositeCharacter : MeshInstance3D
    {
        public enum PartSlot { Body, Helm, Pants, Gloves, Boots, Weapon1, Weapon2, Wings }

        // Hand-bone anchors (identical to PlayerObject.cs:59-60 in Client.Main).
        public const int LeftHandBoneIndex = 33;   // 'knife_gdf' under Bip01 R Hand
        public const int RightHandBoneIndex = 42;  // 'hand_bofdgne01' under Bip01 L Hand
        public const int WingBoneIndex = 47;       // back anchor shared by wings/capes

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
        /// Keeps the mesh bottom glued to the sampled terrain regardless of
        /// the current pose: the deformed mesh AABB decides the offset, so
        /// no hardcoded "mesh bottom is at y≈87" assumption can sink the
        /// actor into the ground (or float it).
        /// </summary>
        [Export] public bool AutoGroundSnap { get; set; }

        // Stable framing values captured once after all parts loaded: the
        // per-frame AABB min Y and center wobble with each animation frame
        // (a lifted foot or a swinging sword changes the lowest vertex), so
        // grounding/following must use a frozen offset instead of live bounds.
        private float _groundOffset;
        private bool _boundsSealed;
        private MeshInstance3D _groundShadow;

        /// <summary>Local-space look-at point (fixed after SealBounds).</summary>
        public Vector3 FocusOffset { get; private set; } = new(0f, 110f, 0f);

        /// <summary>Freezes the ground offset and framing center from the
        /// current pose — call once all parts are loaded. If the mesh still
        /// needs a rebuild (parts were just added), sealing happens on the
        /// next processed frame.</summary>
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

        // Mounted rider animation indices; defaults are the ground sword set.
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

        // ─────────────────── MOVEMENT INTERPOLATION (scope entities) ───────────────────
        // The shared scope state carries the logical (target) tile; the actor
        // glides there at walk speed with the MU facing quantization and the
        // walk/idle action switch, mirroring UpdateMovement for the hero.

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

        /// <summary>Sets the terrain height lookup (fractional tile x, y) → world Y.</summary>
        public void SetHeightSampler(Func<float, float, float> sampler) => _heightSampler = sampler;

        public void SetGroundShadow(MeshInstance3D shadow)
        {
            _groundShadow = shadow;
            AddChild(shadow);
        }

        /// <summary>
        /// Starts an interpolated move to the given world position, switching
        /// to the walk action; arrival restores the idle action.
        /// </summary>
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

        // ────────────────────────────── LOADING ──────────────────────────────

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

        /// <summary>Removes all attached armor/weapon/wing parts for an equipment refresh.</summary>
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

        /// <summary>
        /// Mirrors MonoGame's safe-zone dismount: the mount is hidden and the
        /// rider switches back to ground animations inside SafeZone tiles.
        /// </summary>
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

        /// <summary>Loads/replaces the visible mount model; -1 removes it.</summary>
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
            _lastMountPosition = GlobalPosition;
            mount.ActionIndex = _mountIdleAction;
            mount.Visible = IsRiding && !_dying && Visible;
            int frames = mount.HasActionInfo ? mount.GetActionInfo().frames : 0;
            GD.Print($"mount: {definition.Value.Name} ({Path.GetFileName(path)}) actions={frames}");
        }

        public void ClearMount() => SetMountAsync(-1).GetAwaiter().GetResult();

        /// <summary>Loads the non-riding companion pet that follows/orbits the actor.</summary>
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

        // Body parts (LinkParentAnimation semantics) and weapons (ParentBoneLink
        // semantics) both come in through here; the slot decides the anchor.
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
            part.Bmd = await new BMDReader().Load(bmdPath);

            // Bone-name alignment: map every part bone onto the shared skeleton.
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

            // Preload all textures asynchronously (sync-waiting async IO on the
            // Godot main thread deadlocks, see BmdModel notes).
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
                // Modern Season 20 wings may ship a separate glow/core BMD in
                // addition to the base wing model (Wing501_core1/_core2, ...).
                // Attach those sibling overlays at the same back-bone anchor.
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

        /// <summary>Applies item material parameters to a part (and recreates its materials).</summary>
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

        // Part's own bind-pose local transforms (frame 0 of its single action).
        // Parts carry one keyframe; the shared skeleton animates the hierarchy.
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

        // ────────────────────────────── ANIMATION ──────────────────────────────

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
            // Glide toward the pending target (same walk speed & facing rules
            // as the hero; terrain-follow via the injected height sampler).
            if (_movingBetweenTiles && !_dying)
            {
                const float speed = 300f; // WalkSpeed, units/s (1 tile = 100)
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
                    Position = pos; // Y handled by the ground snap pass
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
            // Each action has its own bind offset (some attack animations lower
            // the whole skeleton). Cache the offset per action instead of
            // reusing the idle binding, which buried the hero under terrain.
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

        // ────────────────────────────── SKINNING ──────────────────────────────

        // Shared-skeleton bone cascade (same math as BmdModel/ModelObject.Animation:
        // per-bone local transform from keyframes, cascaded with row-vector order).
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

                // Attack animations carry root motion. MonoGame's
                // ModelObject.Animation locks the root bone X/Y and keeps the
                // animated Z, otherwise the hero swings out of frame.
                if (i == 0 && action.LockPositions)
                    local.Translation = new SNu.Vector3(bm.Position[0].X, bm.Position[0].Y, local.M43);

                _skeletonWorld[i] = bone.Parent >= 0 && bone.Parent < bones.Length
                    ? local * _skeletonWorld[bone.Parent]
                    : local;
            }
        }

        // Per-part world matrices. Body parts: bones that exist in the shared
        // skeleton (by name) take the animated skeleton matrix directly; part-only
        // bones cascade their bind local under the (possibly overridden) parent.
        // Weapons: the whole bind cascade roots at the animated hand-bone anchor,
        // matching ModelObject.RecalculateWorldPosition's
        // local * ParentBodyOrigin * parent chain.
        private static void UpdatePartWorld(Part part, SNu.Matrix4x4[] skeletonWorld, SNu.Matrix4x4[] partWorld)
        {
            var anchor = part.ParentBoneLink >= 0 && part.ParentBoneLink < skeletonWorld.Length
                ? skeletonWorld[part.ParentBoneLink]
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
                    : part.BindLocal[i] * anchor;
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

        // ────────────────────────────── MESH BUILD ──────────────────────────────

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
                            // MU world is Z-up; Godot is Y-up. Remap (x, y, z) -> (x, z, y).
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

            // Debug: per-part lowest vertex in model space (MU_SPIKE_DEBUG_SNAP=1),
            // printed once per action — tells which piece defines the ground line.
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
                            // MU Z-up -> Godot Y is old Z
                            pMinY = Mathf.Min(pMinY, p.Z);
                            pMaxY = Mathf.Max(pMaxY, p.Z);
                        }
                    GD.Print($"partbounds: action={ActionIndex} slot={part.Slot} mesh={Path.GetFileName(part.BmdPath)} minY={pMinY:F1} maxY={pMaxY:F1}");
                }
            }

            if (!_aabbLogged)
            {
                _aabbLogged = true;
                // Diagnostic: hand-computed MU-space bbox of every transformed vertex,
                // so skinned bounds can be checked against the raw data offline.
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

        // ─────────────────────── ITEM MATERIAL / WINGS ───────────────────────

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

        // Port of Client.Main/Objects/Player/HelmModelRules.cs: only the helmet
        // shell receives the item material; the face mesh under it stays normal.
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

        // Port of WingObject.DeformVertex: pin the top of a Dark Lord cape and
        // let the bottom flutter with a slow gust + deterministic local waves.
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

        // ───────────────────── WING403 ORNAMENT EFFECTS ─────────────────────

        // Port of Client.Main/Objects/Wings/Wing403.cs: orange Light sprites
        // (Effect/flare01) on eight wing bones plus white cursor-pin sprites
        // (Effect/cursorpin02) on four of them.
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

        // ────────────────────────────── PART STATE ──────────────────────────────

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
            public int ParentBoneLink = -1;      // weapons: skeleton hand-bone index
            public int[] BoneToSkeleton;          // per part bone: skeleton index or -1
            public SNu.Matrix4x4[] BindLocal;     // part's own bind-pose locals
            public SNu.Matrix4x4[] WorldScratch;  // per-frame world matrices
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
