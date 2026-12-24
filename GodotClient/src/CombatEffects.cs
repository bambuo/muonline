using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Client.Main.Core.Utilities;
using Godot;

namespace MuGodotClient
{
    /// <summary>技能、攻击、受击、升级、经验和传送的视觉反馈入口。</summary>
    internal partial class CombatEffects : Node3D
    {
        private MeshInstance3D _targetRing;
        private float _targetTime;
        private OriginalSkillEffects _original;
        private readonly HashSet<ushort> _loggedFallbackSkills = new();

        /// <summary>预载 Season 20 原版技能贴图与 BMD，供施法链路同步取用。</summary>
        public async Task InitializeAsync(string dataRoot)
        {
            _original?.QueueFree();
            _original = new OriginalSkillEffects { Name = "OriginalSkillEffects" };
            AddChild(_original);
            await _original.InitializeAsync(dataRoot);
        }

        public override void _Ready()
        {
            _targetRing = new MeshInstance3D
            {
                Name = "SelectedTargetRing",
                Mesh = new TorusMesh { InnerRadius = 0.78f, OuterRadius = 1f, Rings = 32, RingSegments = 8 },
                MaterialOverride = Glow(new Color(1f, 0.72f, 0.24f, 0.92f)),
                Scale = new Vector3(42f, 1f, 42f),
                Visible = false,
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            };
            AddChild(_targetRing);
        }

        public override void _Process(double delta)
        {
            if (_targetRing == null || !_targetRing.Visible)
                return;
            _targetTime += (float)delta;
            float pulse = 1f + Mathf.Sin(_targetTime * 4.2f) * 0.08f;
            _targetRing.Scale = new Vector3(42f * pulse, 1f, 42f * pulse);
            _targetRing.RotateY((float)delta * 0.7f);
        }

        public void SelectTarget(Vector3 position)
        {
            if (_targetRing == null)
                return;
            _targetRing.Visible = true;
            _targetRing.GlobalPosition = position + Vector3.Up * 5;
        }

        public void ClearTarget()
        {
            if (_targetRing != null)
                _targetRing.Visible = false;
        }

        public void PlaySkill(ushort skillId, Vector3 origin, Vector3 target, bool fromHero)
        {
            if (_original != null && _original.Play(skillId, origin, target, fromHero))
                return;
            if (skillId > 1 && _loggedFallbackSkills.Add(skillId))
                GD.Print($"skill fx: 技能 {skillId} 使用程序化兜底");

            string name = SkillDatabase.GetSkillName(skillId).ToLowerInvariant();
            Color primary;
            Color secondary;
            if (name.Contains("fire") || name.Contains("flame") || name.Contains("inferno")
                || name.Contains("meteor") || skillId is 9 or 14 or 24 or 40)
            {
                primary = new Color(1f, 0.34f, 0.08f);
                secondary = new Color(1f, 0.82f, 0.28f);
                SpawnProjectile(origin + Vector3.Up * 90, target + Vector3.Up * 60, primary, secondary);
            }
            else if (name.Contains("lightning") || name.Contains("thunder") || skillId is 11 or 17)
            {
                primary = new Color(0.35f, 0.72f, 1f);
                secondary = new Color(0.88f, 0.95f, 1f);
                SpawnPulse(target, primary, secondary, 110f);
                SpawnBolt(origin + Vector3.Up * 100, target + Vector3.Up * 70, primary);
            }
            else if (name.Contains("ice") || name.Contains("frost") || name.Contains("storm") || skillId is 14 or 39)
            {
                primary = new Color(0.35f, 0.78f, 1f);
                secondary = new Color(0.84f, 0.96f, 1f);
                SpawnPulse(target, primary, secondary, 95f);
                SpawnBurst(target + Vector3.Up * 20, secondary, 24, 260f, 0.75f);
            }
            else if (name.Contains("heal") || name.Contains("recovery") || name.Contains("bless")
                || name.Contains("defense") || name.Contains("attack") || name.Contains("regeneration")
                || skillId is 26 or 27 or 31 or 32)
            {
                primary = new Color(0.33f, 1f, 0.55f);
                secondary = new Color(1f, 0.88f, 0.38f);
                SpawnPulse(origin, primary, secondary, 75f);
                SpawnRisingBurst(origin + Vector3.Up * 10, secondary, 22);
            }
            else if (name.Contains("ball") || name.Contains("wave") || name.Contains("spirit")
                || skillId is 8 or 10 or 13 or 21 or 23)
            {
                primary = new Color(0.34f, 0.56f, 1f);
                secondary = new Color(0.62f, 0.95f, 1f);
                SpawnProjectile(origin + Vector3.Up * 90, target + Vector3.Up * 70, primary, secondary);
            }
            else
            {
                primary = fromHero ? new Color(1f, 0.69f, 0.24f) : new Color(0.72f, 0.42f, 1f);
                secondary = new Color(1f, 0.94f, 0.72f);
                Vector3 center = target == origin ? origin : origin.Lerp(target, 0.72f);
                SpawnSlash(center + Vector3.Up * 75, primary, secondary);
                SpawnBurst(center + Vector3.Up * 55, secondary, 16, 180f, 0.42f);
            }
        }

        public void PlayHit(Vector3 position, uint healthDamage, uint shieldDamage, byte damageKind, bool doubleDamage)
        {
            uint total = healthDamage + shieldDamage;
            Color color = damageKind == 1 ? new Color(0.46f, 0.76f, 1f) : new Color(1f, 0.91f, 0.62f);
            string text = total > 0 ? total.ToString() : "MISS";
            if (doubleDamage)
                text = "CRITICAL " + text;
            SpawnFloatingText(position + Vector3.Up * 175, text, color, 0.9f);
            SpawnBurst(position + Vector3.Up * 75, color, 12, 170f, 0.36f);
            SpawnRing(position + Vector3.Up * 6, new Color(1f, 0.36f, 0.18f), 22f, 88f, 0.3f, true);
        }

        public void PlayLevelUp(Vector3 position, ushort level)
        {
            Color gold = new Color(1f, 0.82f, 0.30f);
            Color light = new Color(1f, 0.97f, 0.75f);
            SpawnRing(position + Vector3.Up * 8, gold, 28f, 155f, 0.95f, true);
            SpawnRing(position + Vector3.Up * 20, light, 12f, 105f, 1.15f, true);
            SpawnRisingBurst(position + Vector3.Up * 10, gold, 36, 1.4f);
            SpawnFloatingText(position + Vector3.Up * 205, $"LEVEL UP  {level}", gold, 1.5f, 1.25f);
        }

        public void PlayBuff(Vector3 position, Color color, bool active)
        {
            if (active)
            {
                SpawnRing(position + Vector3.Up * 5, color, 16f, 72f, 0.8f, true);
                SpawnRisingBurst(position + Vector3.Up * 8, color, 16, 0.9f);
            }
            else
            {
                SpawnRing(position + Vector3.Up * 5, color, 65f, 15f, 0.35f, true);
            }
        }

        public void PlayTeleport(Vector3 position)
        {
            Color blue = new Color(0.35f, 0.72f, 1f);
            Color white = new Color(0.84f, 0.95f, 1f);
            SpawnRing(position + Vector3.Up * 5, blue, 15f, 105f, 0.65f, true);
            SpawnRing(position + Vector3.Up * 45, white, 8f, 70f, 0.75f, false);
            SpawnRisingBurst(position + Vector3.Up * 8, white, 28, 0.75f);
        }

        public void PlayExperienceOrb(Vector3 from, Vector3 target, uint amount)
        {
            if (amount == 0)
                return;
            Color color = new Color(0.34f, 0.86f, 1f);
            var material = Glow(color);
            var orb = new MeshInstance3D
            {
                Mesh = new SphereMesh { Radius = 5, Height = 10, RadialSegments = 10, Rings = 5 },
                MaterialOverride = material,
                Position = from + Vector3.Up * 75,
                Scale = Vector3.One * 0.5f,
            };
            AddChild(orb);
            var tween = CreateTween();
            tween.SetParallel(true);
            tween.TweenProperty(orb, "position", target + Vector3.Up * 95, 0.48f)
                .SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
            tween.TweenProperty(orb, "scale", Vector3.One * 1.45f, 0.48f);
            tween.Chain().TweenCallback(Callable.From(() =>
            {
                if (IsInstanceValid(orb))
                    orb.QueueFree();
                SpawnFloatingText(target + Vector3.Up * 170, $"+{amount} EXP", color, 0.8f);
                SpawnBurst(target + Vector3.Up * 70, color, 10, 125f, 0.32f);
            }));
        }

        private void SpawnSlash(Vector3 center, Color primary, Color secondary)
        {
            SpawnRing(center, primary, 18f, 92f, 0.34f, false, new Vector3(0.35f, 0.9f, 1f));
            SpawnRing(center + Vector3.Up * 8, secondary, 8f, 64f, 0.3f, false, new Vector3(1f, 0.22f, 0.72f));
        }

        private void SpawnProjectile(Vector3 from, Vector3 to, Color primary, Color secondary)
        {
            var material = Glow(primary);
            var projectile = new MeshInstance3D
            {
                Mesh = new SphereMesh { Radius = 11, Height = 22, RadialSegments = 16, Rings = 8 },
                MaterialOverride = material,
                Position = from,
                Scale = Vector3.One * 0.4f,
            };
            AddChild(projectile);
            var tween = CreateTween();
            tween.SetParallel(true);
            tween.TweenProperty(projectile, "position", to, 0.24f)
                .SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
            tween.TweenProperty(projectile, "scale", Vector3.One * 1.3f, 0.24f);
            tween.Chain().TweenCallback(Callable.From(() =>
            {
                if (IsInstanceValid(projectile))
                    projectile.QueueFree();
                SpawnPulse(to, primary, secondary, 105f);
            }));
        }

        private void SpawnPulse(Vector3 position, Color primary, Color secondary, float radius)
        {
            SpawnRing(position + Vector3.Up * 5, primary, 12f, radius, 0.5f, true);
            SpawnRing(position + Vector3.Up * 35, secondary, 6f, radius * 0.62f, 0.44f, true);
            SpawnBurst(position + Vector3.Up * 55, primary, 26, 250f, 0.65f);
        }

        private void SpawnBolt(Vector3 from, Vector3 to, Color color)
        {
            Vector3 difference = to - from;
            float length = difference.Length();
            if (length < 1f)
                return;
            var material = Glow(color);
            var bolt = new MeshInstance3D
            {
                Mesh = new CylinderMesh { TopRadius = 2.4f, BottomRadius = 5f, Height = length, RadialSegments = 6 },
                MaterialOverride = material,
                Position = from.Lerp(to, 0.5f),
                Basis = Basis.LookingAt(difference.Normalized(), Vector3.Up).Rotated(Vector3.Right, Mathf.Pi * 0.5f),
            };
            AddChild(bolt);
            var tween = CreateTween();
            tween.TweenProperty(material, "albedo_color", new Color(color.R, color.G, color.B, 0f), 0.24f);
            tween.TweenCallback(Callable.From(() =>
            {
                if (IsInstanceValid(bolt))
                    bolt.QueueFree();
            }));
        }

        private void SpawnRing(Vector3 position, Color color, float startScale, float endScale, float duration,
            bool horizontal, Vector3? squash = null)
        {
            var material = Glow(color);
            var ring = new MeshInstance3D
            {
                Mesh = new TorusMesh { InnerRadius = 0.78f, OuterRadius = 1f, Rings = 32, RingSegments = 8 },
                MaterialOverride = material,
                Position = position,
                Scale = Vector3.One * startScale,
                Rotation = horizontal ? Vector3.Zero : new Vector3(Mathf.Pi * 0.5f, 0, 0.25f),
            };
            if (squash is { } squashValue)
                ring.Scale *= squashValue;
            AddChild(ring);
            var tween = CreateTween();
            tween.SetParallel(true);
            Vector3 targetScale = Vector3.One * endScale;
            if (squash is { } shape)
                targetScale *= shape;
            tween.TweenProperty(ring, "scale", targetScale, duration)
                .SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
            tween.TweenProperty(material, "albedo_color", new Color(color.R, color.G, color.B, 0f), duration);
            tween.Chain().TweenCallback(Callable.From(() =>
            {
                if (IsInstanceValid(ring))
                    ring.QueueFree();
            }));
        }

        private void SpawnBurst(Vector3 position, Color color, int amount, float speed, float lifetime)
        {
            var particles = Particles(position, color, amount, lifetime, new Vector3(0, -90, 0), 180f);
            particles.InitialVelocityMin = speed * 0.45f;
            particles.InitialVelocityMax = speed;
            particles.ScaleAmountMin = 2f;
            particles.ScaleAmountMax = 6f;
            AddChild(particles);
            _ = FreeAfterAsync(particles, lifetime + 0.25f);
        }

        private void SpawnRisingBurst(Vector3 position, Color color, int amount, float lifetime = 1f)
        {
            var particles = Particles(position, color, amount, lifetime, new Vector3(0, 75, 0), 22f);
            particles.Direction = Vector3.Up;
            particles.InitialVelocityMin = 24f;
            particles.InitialVelocityMax = 65f;
            particles.ScaleAmountMin = 2.2f;
            particles.ScaleAmountMax = 5.2f;
            AddChild(particles);
            _ = FreeAfterAsync(particles, lifetime + 0.25f);
        }

        private static CpuParticles3D Particles(Vector3 position, Color color, int amount, float lifetime,
            Vector3 gravity, float spread)
        {
            var material = Glow(new Color(1, 1, 1, 1));
            material.VertexColorUseAsAlbedo = true;
            material.BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles;
            return new CpuParticles3D
            {
                Position = position,
                Amount = amount,
                Lifetime = lifetime,
                OneShot = true,
                Explosiveness = 0.92f,
                Randomness = 0.72f,
                LocalCoords = false,
                Gravity = gravity,
                Spread = spread,
                ScaleAmountMin = 2f,
                ScaleAmountMax = 5f,
                ColorRamp = new Gradient
                {
                    Offsets = [0f, 0.15f, 0.68f, 1f],
                    Colors =
                    [
                        new Color(color.R, color.G, color.B, 0f),
                        new Color(color.R, color.G, color.B, 1f),
                        new Color(color.R, color.G, color.B, 0.76f),
                        new Color(color.R, color.G, color.B, 0f),
                    ],
                },
                Mesh = new QuadMesh { Size = Vector2.One, Material = material },
            };
        }

        private void SpawnFloatingText(Vector3 position, string text, Color color, float duration,
            float scale = 1f)
        {
            var label = new Label3D
            {
                Text = text,
                Position = position,
                Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
                NoDepthTest = true,
                FontSize = 48,
                PixelSize = 0.42f * scale,
                OutlineSize = 8,
                OutlineModulate = new Color(0.05f, 0.04f, 0.03f, 0.95f),
                Modulate = color,
            };
            AddChild(label);
            var tween = CreateTween();
            tween.SetParallel(true);
            tween.TweenProperty(label, "position", position + Vector3.Up * 55, duration)
                .SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
            tween.TweenProperty(label, "modulate", new Color(color.R, color.G, color.B, 0f), duration)
                .SetEase(Tween.EaseType.In);
            tween.Chain().TweenCallback(Callable.From(() =>
            {
                if (IsInstanceValid(label))
                    label.QueueFree();
            }));
        }

        private static StandardMaterial3D Glow(Color color)
        {
            return new StandardMaterial3D
            {
                AlbedoColor = color,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                BlendMode = BaseMaterial3D.BlendModeEnum.Add,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            };
        }

        private async Task FreeAfterAsync(Node node, float seconds)
        {
            if (!IsInsideTree())
                return;
            await ToSignal(GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);
            if (GodotObject.IsInstanceValid(node))
                node.QueueFree();
        }
    }
}
