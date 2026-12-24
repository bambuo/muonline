using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Godot;

namespace MuGodotClient
{
    /// <summary>
    /// 原版技能特效层：地图加载时预载 Season 20 的贴图与 BMD 模型，施法时按
    /// 原客户端技能资源组装投射物、范围法阵、序列图集和光效。未覆盖的技能仍由
    /// CombatEffects 的程序化兜底接管。
    /// </summary>
    internal partial class OriginalSkillEffects : Node3D
    {
        private static readonly string[] TexturePaths =
        [
            "Effect/Flare.OZJ", "Effect/flare01.OZJ", "Effect/Spark03.OZJ",
            "Effect/firehik01.OZJ", "Effect/Shiny05.OZJ", "Effect/Shiny02.OZJ",
            "Effect/Thunder01.OZJ", "Effect/JointThunder01.OZJ", "Effect/Flame01.OZJ",
            "Effect/Explotion01.OZJ", "Effect/inferno.OZJ", "Effect/Spark01.OZJ",
            "Effect/Spark02.OZJ", "Effect/smoke02.ozt", "Effect/JointSpirit01.OZJ",
        ];

        private static readonly (string Key, string Path, bool Additive, Color Tint)[] ModelPaths =
        [
            ("circle1", "Skill/Circle01.bmd", true, Colors.White),
            ("circle2", "Skill/Circle02.bmd", true, Colors.White),
            ("stone1", "Skill/Stone01.bmd", false, Colors.White),
            ("stone2", "Skill/Stone02.bmd", false, Colors.White),
            ("storm", "Skill/Storm01.bmd", true, Colors.White),
            ("inferno", "Skill/Inferno01.bmd", true, Colors.White),
            ("blizzard", "Skill/Blizzard.bmd", true, Colors.White),
            ("ice2", "Skill/Ice02.bmd", true, Colors.White),
            ("ice0", "Effect/ice_stone00.bmd", true, Colors.White),
            ("ice1", "Effect/ice_stone01.bmd", true, Colors.White),
            ("ice2s", "Effect/ice_stone02.bmd", true, Colors.White),
            ("ice3", "Effect/ice_stone03.bmd", true, Colors.White),
            ("flashing", "Skill/flashing.bmd", true, Colors.White),
            ("tail", "Skill/tail.bmd", true, Colors.White),
            ("earth1", "Skill/EarthQuake01.bmd", true, Colors.White),
            ("earth2", "Skill/EarthQuake02.bmd", true, Colors.White),
            ("earth3", "Skill/EarthQuake03.bmd", true, Colors.White),
            ("earth4", "Skill/EarthQuake04.bmd", true, Colors.White),
            ("earth5", "Skill/EarthQuake05.bmd", true, Colors.White),
            ("earth6", "Skill/EarthQuake06.bmd", true, Colors.White),
            ("earth7", "Skill/EarthQuake07.bmd", true, Colors.White),
            ("earth8", "Skill/EarthQuake08.bmd", true, Colors.White),
            ("ridingSpear", "Skill/RidingSpear01.bmd", true, Colors.White),
        ];

        private static readonly Dictionary<ushort, string> SkillSounds = new()
        {
            [2] = "Sound/eFirebust.wav",
            [3] = "Sound/eThunder.wav",
            [4] = "Sound/Shot_Fire_01.wav",
            [5] = "Sound/sFlame.wav",
            [8] = "Sound/sTornado.wav",
            [9] = "Sound/sEvil.wav",
            [10] = "Sound/sHellFire.wav",
            [12] = "Sound/sAquaFlash.wav",
            [14] = "Sound/sFlame.wav",
            [17] = "Sound/sMagic.wav",
            [39] = "Sound/eSuddenIce_1.wav",
            [41] = "Sound/sKnightSkill1.wav",
            [42] = "Sound/eRageBlow_1.wav",
            [43] = "Sound/eRageBlow_2.wav",
        };

        private readonly Dictionary<string, Texture2D> _textures = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, BakedBmdEffect> _models = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> _fileCache = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _foldersIndexed = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<ushort> _loggedSkills = new();
        private readonly List<EffectRuntime> _active = new();
        private Texture2D[] _explosionFrames = Array.Empty<Texture2D>();
        private readonly Random _random = new(20261223);
        private string _dataRoot;
        private bool _ready;
        private Camera3D _camera;
        private static Shader _particleAddShader;
        private static Shader _particleMixShader;

        public async Task InitializeAsync(string dataRoot)
        {
            _dataRoot = dataRoot;
            foreach (string relative in TexturePaths)
            {
                string path = ResolveFile(relative);
                if (path == null)
                    continue;
                var texture = await BmdTextureLoader.TryLoadFileAsync(path);
                if (texture != null)
                    _textures[relative] = texture;
            }
            BuildExplosionFrames();

            foreach (var spec in ModelPaths)
            {
                string path = ResolveFile(spec.Path);
                if (path == null)
                    continue;
                try
                {
                    _models[spec.Key] = await BmdModel.BakeEffectFramesAsync(path, dataRoot,
                        spec.Additive, spec.Tint);
                }
                catch (Exception ex)
                {
                    GD.PushWarning($"skill fx: 无法烘焙 {spec.Path}: {ex.Message}");
                }
            }

            int frameTotal = 0;
            foreach (var asset in _models.Values)
                frameTotal += asset.Frames.Length;
            _ready = true;
            GD.Print($"skill fx: 已载入 {_textures.Count}/{TexturePaths.Length} 张贴图, "
                + $"{_models.Count}/{ModelPaths.Length} 个原版模型 ({frameTotal} 帧), "
                + $"{_explosionFrames.Length} 帧爆炸序列, 14 个专属技能");
        }

        /// <summary>Explotion01 是 4×4 序列图集，预切成独立贴图，避免运行期 UV 变换丢纹理。</summary>
        private void BuildExplosionFrames()
        {
            var sheet = Texture("Effect/Explotion01.OZJ");
            if (sheet == null)
                return;
            var image = sheet.GetImage();
            if (image == null)
                return;
            int frameWidth = image.GetWidth() / 4;
            int frameHeight = image.GetHeight() / 4;
            if (frameWidth <= 0 || frameHeight <= 0)
                return;
            // Explotion01 的 4×4 图集只有前 10 格带黑底火焰；后 6 格是白色空白。
            var frames = new Texture2D[10];
            for (int i = 0; i < frames.Length; i++)
            {
                int column = i % 4;
                int row = i / 4;
                var cell = image.GetRegion(new Rect2I(column * frameWidth, row * frameHeight,
                    frameWidth, frameHeight));
                frames[i] = ImageTexture.CreateFromImage(cell);
            }
            _explosionFrames = frames;
        }

        /// <summary>播放一个原版技能特效；没有绑定原版资源时返回 false。</summary>
        public bool Play(ushort skillId, Vector3 origin, Vector3 target, bool fromHero)
        {
            if (!_ready)
                return false;

            bool played = skillId switch
            {
                2 => PlayMeteorite(origin, target),
                3 => PlayLightning(origin, target),
                4 => PlayFireBall(origin, target),
                5 => PlayFlame(origin, target),
                8 => PlayTwister(origin, target),
                9 => PlayEvilSpirit(origin, target),
                10 => PlayHellFire(origin, target),
                12 => PlayAquaBeam(origin, target),
                14 => PlayInferno(origin, target),
                17 => PlayEnergyBall(origin, target),
                39 => PlayIceStorm(origin, target),
                41 => PlayTwistingSlash(origin, target),
                42 => PlayRagefulBlow(origin, target),
                43 => PlayDeathStab(origin, target),
                _ => false,
            };

            if (played)
            {
                if (_loggedSkills.Add(skillId))
                    GD.Print($"skill fx: 技能 {skillId} 使用原版资源播放");
                if (fromHero)
                    PlaySkillSound(skillId);
            }
            return played;
        }

        public override void _Process(double delta)
        {
            _camera = GetViewport()?.GetCamera3D();
            float dt = Mathf.Min((float)delta, 0.05f);
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                var runtime = _active[i];
                runtime.Age += dt;
                if (runtime.Age >= runtime.Duration)
                {
                    if (GodotObject.IsInstanceValid(runtime.Root))
                        runtime.Root.QueueFree();
                    _active.RemoveAt(i);
                    continue;
                }
                runtime.Update?.Invoke(runtime.Age, dt);
                if (_camera != null && GodotObject.IsInstanceValid(_camera))
                {
                    foreach (var sprite in runtime.Sprites)
                    {
                        if (GodotObject.IsInstanceValid(sprite))
                            sprite.FollowCamera(_camera);
                    }
                }
            }
        }

        private void PlaySkillSound(ushort skillId)
        {
            if (!SkillSounds.TryGetValue(skillId, out string relative))
                return;
            string path = ResolveFile(relative);
            if (path != null)
                MuAudio.PlaySfx(path);
        }

        private void AddRuntime(Node3D root, float duration, Action<float, float> update,
            List<SkillSprite> sprites = null)
        {
            var runtime = new EffectRuntime(root, duration, update);
            if (sprites != null)
                runtime.Sprites.AddRange(sprites);
            _active.Add(runtime);
        }

        private Node3D CreateRoot(string name)
        {
            var root = new Node3D { Name = name };
            AddChild(root);
            return root;
        }

        private string ResolveFile(string relative)
        {
            string normalized = relative.Replace('\\', '/');
            string key = normalized.ToLowerInvariant();
            if (_fileCache.TryGetValue(key, out string cached))
                return cached;
            if (string.IsNullOrEmpty(_dataRoot))
                return null;

            string full = Path.Combine(_dataRoot, normalized.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(full))
            {
                _fileCache[key] = full;
                return full;
            }

            string directory = Path.GetDirectoryName(full);
            if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
            {
                _fileCache[key] = null;
                return null;
            }
            if (_foldersIndexed.Add(directory))
            {
                foreach (string file in Directory.EnumerateFiles(directory))
                {
                    string folderKey = Path.Combine(directory, Path.GetFileName(file)).ToLowerInvariant();
                    _fileCache.TryAdd(folderKey, file);
                }
            }
            _fileCache.TryGetValue(full.ToLowerInvariant(), out string resolved);
            _fileCache[key] = resolved;
            return resolved;
        }

        private Texture2D Texture(string relative)
        {
            return _textures.TryGetValue(relative, out var texture) ? texture : null;
        }

        private SkillSprite AddSprite(Node3D root, List<SkillSprite> sprites, string texturePath,
            Vector3 position, float width, float height, Color color, bool additive = true,
            float roll = 0f)
        {
            return AddSprite(root, sprites, Texture(texturePath), position, width, height, color,
                additive, roll);
        }

        private SkillSprite AddSprite(Node3D root, List<SkillSprite> sprites, Texture2D texture,
            Vector3 position, float width, float height, Color color, bool additive = true,
            float roll = 0f)
        {
            if (texture == null)
                return null;
            var sprite = new SkillSprite { Position = position, Roll = roll };
            sprite.Initialize(texture, color, width, height, additive);
            root.AddChild(sprite);
            sprites.Add(sprite);
            return sprite;
        }

        private OmniLight3D AddLight(Node3D root, Vector3 position, Color color, float energy, float range)
        {
            var light = new OmniLight3D
            {
                Position = position,
                LightColor = color,
                LightEnergy = energy,
                OmniRange = range,
                ShadowEnabled = false,
            };
            root.AddChild(light);
            return light;
        }

        private ModelFx AddModel(Node3D root, string key, Vector3 position, float scale,
            float rotationY = 0f, float startAge = 0f, float lifetime = 0.6f, float framesPerSecond = 0f,
            bool visible = true)
        {
            if (!_models.TryGetValue(key, out var asset))
                return null;
            var node = new MeshInstance3D
            {
                Name = $"FxModel_{key}",
                Mesh = asset.Frames[0],
                Position = position,
                Scale = Vector3.One * scale,
                Rotation = new Vector3(0f, rotationY, 0f),
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
                Visible = visible && startAge <= 0f,
            };
            root.AddChild(node);
            return new ModelFx(node, asset)
            {
                Position = position,
                CurrentScale = scale,
                RotationY = rotationY,
                StartAge = startAge,
                Lifetime = lifetime,
                FramesPerSecond = framesPerSecond,
            };
        }

        private static void UpdateModels(List<ModelFx> models, float age, float dt)
        {
            if (models == null)
                return;
            foreach (var model in models)
            {
                float localAge = age - model.StartAge;
                if (localAge < 0f || localAge >= model.Lifetime)
                {
                    model.Node.Visible = false;
                    continue;
                }
                float progress = Mathf.Clamp(localAge / Mathf.Max(model.Lifetime, 0.001f), 0f, 1f);
                model.Node.Visible = true;
                if (model.Velocity != Vector3.Zero || model.Gravity != 0f)
                {
                    model.Velocity += Vector3.Up * (model.Gravity * dt);
                    model.Position += model.Velocity * dt;
                    model.Node.Position = model.Position;
                }
                float scale = Mathf.Lerp(model.CurrentScale, model.TargetScale, progress);
                model.Node.Scale = Vector3.One * scale;
                model.RotationY += model.RotationSpeed * dt;
                model.Node.Rotation = new Vector3(0f, model.RotationY, 0f);
                if (model.Asset.Frames.Length > 1 && model.FramesPerSecond > 0f)
                    model.Node.Mesh = model.Asset.FrameAt(localAge, model.FramesPerSecond);

                float fadeIn = model.FadeIn > 0f ? Mathf.Clamp(progress / model.FadeIn, 0f, 1f) : 1f;
                float fadeOut = model.FadeOut > 0f
                    ? Mathf.Clamp((1f - progress) / model.FadeOut, 0f, 1f)
                    : 1f;
                model.Node.Transparency = 1f - Mathf.Clamp(fadeIn * fadeOut, 0f, 1f);
            }
        }

        private CpuParticles3D AddParticleSystem(Node3D root, string texturePath, Vector3 position,
            int amount, float lifetime, bool oneShot, float velocityMin, float velocityMax,
            float spreadDeg, Vector3 gravity, Color startColor, Color endColor,
            float size, bool additive = true, float radius = 8f)
        {
            var texture = Texture(texturePath);
            if (texture == null)
                return null;
            var material = CreateParticleMaterial(texture, additive);
            var particles = new CpuParticles3D
            {
                Position = position,
                Amount = amount,
                Lifetime = lifetime,
                OneShot = oneShot,
                Explosiveness = oneShot ? 0.9f : 0.1f,
                Randomness = 0.75f,
                LocalCoords = false,
                FixedFps = 30,
                EmissionShape = CpuParticles3D.EmissionShapeEnum.Sphere,
                EmissionSphereRadius = radius,
                Direction = Vector3.Up,
                Spread = spreadDeg,
                Gravity = gravity,
                InitialVelocityMin = velocityMin,
                InitialVelocityMax = velocityMax,
                AngularVelocityMin = -90f,
                AngularVelocityMax = 90f,
                AngleMin = 0f,
                AngleMax = 360f,
                ScaleAmountMin = 0.75f,
                ScaleAmountMax = 1.4f,
                ColorRamp = new Gradient
                {
                    Offsets = [0f, 0.18f, 0.72f, 1f],
                    Colors =
                    [
                        new Color(startColor.R, startColor.G, startColor.B, 0f),
                        startColor,
                        new Color(endColor.R, endColor.G, endColor.B, endColor.A * 0.8f),
                        new Color(endColor.R, endColor.G, endColor.B, 0f),
                    ],
                },
                VisibilityAabb = new Aabb(new Vector3(-1000, -1000, -1000), new Vector3(2000, 2000, 2000)),
                Mesh = BuildTexturedParticleMesh(size, material),
            };
            root.AddChild(particles);
            return particles;
        }

        /// <summary>
        /// 粒子使用显式 ShaderMaterial 采样贴图并乘以 ColorRamp 顶点色。
        /// Godot 4.8 的 StandardMaterial3D 在 CpuParticles3D + 无压缩 ImageTexture
        /// 的组合下会丢失黑白径向贴图，只剩纯色方块。
        /// </summary>
        private static ShaderMaterial CreateParticleMaterial(Texture2D texture, bool additive)
        {
            if (_particleAddShader == null || _particleMixShader == null)
            {
                _particleAddShader = new Shader
                {
                    Code = "shader_type spatial;\n"
                        + "render_mode unshaded, cull_disabled, depth_draw_never, blend_add;\n"
                        + "uniform sampler2D tex : source_color, filter_linear;\n"
                        + "varying vec4 particle_color;\n"
                        + "void vertex() { particle_color = COLOR; }\n"
                        + "void fragment() {\n"
                        + "  vec4 t = texture(tex, UV);\n"
                        + "  ALBEDO = t.rgb * particle_color.rgb;\n"
                        + "  ALPHA = t.a * particle_color.a;\n"
                        + "}\n",
                };
                _particleMixShader = new Shader
                {
                    Code = "shader_type spatial;\n"
                        + "render_mode unshaded, cull_disabled, depth_draw_never, blend_mix;\n"
                        + "uniform sampler2D tex : source_color, filter_linear;\n"
                        + "varying vec4 particle_color;\n"
                        + "void vertex() { particle_color = COLOR; }\n"
                        + "void fragment() {\n"
                        + "  vec4 t = texture(tex, UV);\n"
                        + "  ALBEDO = t.rgb * particle_color.rgb;\n"
                        + "  ALPHA = t.a * particle_color.a;\n"
                        + "}\n",
                };
            }
            var material = new ShaderMaterial
            {
                Shader = additive ? _particleAddShader : _particleMixShader,
            };
            material.SetShaderParameter("tex", texture);
            return material;
        }

        /// <summary>
        /// 粒子也使用显式 UV 网格。Godot 的 CpuParticles3D 在部分 Forward+ 路径下
        /// 会忽略 QuadMesh.Material 上的贴图，退化成纯色方块。
        /// </summary>
        private static ArrayMesh BuildTexturedParticleMesh(float size, Material material)
        {
            float h = size * 0.5f;
            var surface = new Godot.Collections.Array();
            surface.Resize((int)Mesh.ArrayType.Max);
            surface[(int)Mesh.ArrayType.Vertex] = new[]
            {
                new Vector3(-h, h, 0f), new Vector3(h, h, 0f), new Vector3(h, -h, 0f),
                new Vector3(-h, h, 0f), new Vector3(h, -h, 0f), new Vector3(-h, -h, 0f),
            };
            surface[(int)Mesh.ArrayType.Normal] = new[]
            {
                Vector3.Back, Vector3.Back, Vector3.Back, Vector3.Back, Vector3.Back, Vector3.Back,
            };
            surface[(int)Mesh.ArrayType.TexUV] = new[]
            {
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f),
            };
            var mesh = new ArrayMesh();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surface);
            mesh.SurfaceSetMaterial(0, material);
            return mesh;
        }

        // ───────────────────────────── 火球 / 能量球 / 陨石 / 闪电 ─────────────────────────────

        private bool PlayFireBall(Vector3 origin, Vector3 target)
        {
            if (Texture("Effect/flare01.OZJ") == null || Texture("Effect/Flare.OZJ") == null)
                return false;
            Vector3 direction = FlatDirection(origin, target);
            Vector3 start = origin + Vector3.Up * 95f + direction * 28f;
            Vector3 end = target + Vector3.Up * 80f;
            if (start.DistanceSquaredTo(end) < 100f)
                end = start + direction * 160f;
            float travel = Mathf.Clamp(start.DistanceTo(end) / 1800f, 0.18f, 1.2f);
            float total = travel + 0.52f;
            Node3D root = CreateRoot("FireBallFx");
            var sprites = new List<SkillSprite>();
            Color hot = new(1f, 0.32f, 0.10f, 1f);
            Color glowColor = new(1f, 0.38f, 0.16f, 0.88f);
            Color tailColor = new(1f, 0.55f, 0.20f, 0.9f);
            var core = AddSprite(root, sprites, "Effect/flare01.OZJ", start, 135f, 135f, hot);
            var glow = AddSprite(root, sprites, "Effect/Flare.OZJ", start, 250f, 250f, glowColor);
            var orbitA = AddSprite(root, sprites, "Effect/flare01.OZJ", start, 78f, 78f, Fade(hot, 0.65f));
            var orbitB = AddSprite(root, sprites, "Effect/flare01.OZJ", start, 78f, 78f, Fade(hot, 0.65f));
            var tailSprites = new List<SkillSprite>();
            for (int i = 0; i < 7; i++)
                tailSprites.Add(AddSprite(root, sprites, "Effect/firehik01.OZJ", start, 100f, 100f,
                    Fade(tailColor, 1f - i / 8f), true, i * 0.35f));
            var impactCore = AddSprite(root, sprites, "Effect/flare01.OZJ", end, 180f, 180f, hot);
            var impactGlow = AddSprite(root, sprites, "Effect/Flare.OZJ", end, 280f, 280f, glowColor);
            if (impactCore != null) impactCore.Visible = false;
            if (impactGlow != null) impactGlow.Visible = false;
            var trail = AddParticleSystem(root, "Effect/Spark03.OZJ", start, 36, 0.34f, false,
                50f, 150f, 55f, new Vector3(0f, -160f, 0f), tailColor, new Color(1f, 0.2f, 0.04f, 1f), 17f);
            if (trail != null)
            {
                trail.Direction = -direction;
                trail.Emitting = true;
            }
            var light = AddLight(root, start, new Color(1f, 0.38f, 0.16f), 1.25f, 430f);
            bool impactSpawned = false;
            Vector3 current = start;
            AddRuntime(root, total, (time, dt) =>
            {
                float spin = time * 6.5f;
                float pulse = 0.86f + 0.14f * Mathf.Sin(time * 18f);
                if (time < travel)
                {
                    current = start.Lerp(end, EaseOut(time / travel));
                    float alpha = Mathf.Clamp((travel - time) / 0.09f + 0.2f, 0f, 1f);
                    float orbitAngle = spin * 1.8f;
                    float radius = 18f + 6f * Mathf.Sin(spin * 1.5f);
                    Vector3 offset = new(Mathf.Cos(orbitAngle) * radius, Mathf.Sin(spin * 1.3f) * 6f,
                        Mathf.Sin(orbitAngle) * radius);
                    if (core != null)
                    {
                        core.Position = current;
                        core.SetBrightness(pulse, alpha);
                        core.Roll = spin * 2.2f;
                    }
                    if (glow != null)
                    {
                        glow.Position = current;
                        glow.SetBrightness(1f, alpha * 0.78f);
                        glow.Roll = -spin * 1.4f;
                    }
                    if (orbitA != null)
                    {
                        orbitA.Position = current + offset;
                        orbitA.SetBrightness(1f, alpha * 0.65f);
                        orbitA.Roll = orbitAngle;
                    }
                    if (orbitB != null)
                    {
                        orbitB.Position = current - offset;
                        orbitB.SetBrightness(1f, alpha * 0.65f);
                        orbitB.Roll = -orbitAngle;
                    }
                    for (int i = 0; i < tailSprites.Count; i++)
                    {
                        var segment = tailSprites[i];
                        if (segment == null)
                            continue;
                        float t = (i + 1) / 8f;
                        segment.Position = current - direction * (220f * t);
                        segment.SetSize(105f * (1f - t * 0.72f), 105f * (1f - t * 0.72f));
                        segment.SetBrightness(1f, alpha * (1f - t) * 0.9f);
                        segment.Roll = spin * 1.3f + t;
                    }
                    if (trail != null)
                    {
                        trail.Position = current;
                        trail.Emitting = true;
                    }
                    if (light != null)
                    {
                        light.Position = current;
                        light.LightEnergy = 1.25f * pulse;
                    }
                }
                else
                {
                    float impactAge = time - travel;
                    float impactT = Mathf.Clamp(impactAge / 0.28f, 0f, 1f);
                    float flash = Mathf.Pow(1f - impactT, 1.6f);
                    if (trail != null)
                        trail.Emitting = false;
                    if (core != null) core.Visible = false;
                    if (glow != null) glow.Visible = false;
                    if (orbitA != null) orbitA.Visible = false;
                    if (orbitB != null) orbitB.Visible = false;
                    foreach (var segment in tailSprites)
                        if (segment != null) segment.Visible = false;
                    if (impactCore != null)
                    {
                        impactCore.Visible = true;
                        float size = Mathf.Lerp(130f, 420f, impactT);
                        impactCore.SetSize(size, size);
                        impactCore.SetBrightness(1f, flash);
                        impactCore.Roll = impactAge * 6f;
                    }
                    if (impactGlow != null)
                    {
                        impactGlow.Visible = true;
                        float size = Mathf.Lerp(260f, 620f, impactT);
                        impactGlow.SetSize(size, size);
                        impactGlow.SetBrightness(1f, flash * 0.72f);
                        impactGlow.Roll = impactAge * 2.2f;
                    }
                    if (light != null)
                    {
                        light.Position = end;
                        light.LightEnergy = 1.35f * flash;
                    }
                    if (!impactSpawned)
                    {
                        impactSpawned = true;
                        AddParticleSystem(root, "Effect/Spark03.OZJ", end, 34, 0.45f, true, 160f, 420f,
                            180f, new Vector3(0f, -240f, 0f), new Color(1f, 0.45f, 0.14f, 1f),
                            new Color(1f, 0.1f, 0.02f, 1f), 19f);
                        AddParticleSystem(root, "Effect/smoke02.ozt", end, 8, 0.8f, true, 20f, 70f,
                            50f, new Vector3(0f, 50f, 0f), new Color(0.28f, 0.24f, 0.22f, 0.6f),
                            new Color(0.15f, 0.15f, 0.15f, 0.1f), 72f, false, 16f);
                    }
                }
            }, sprites);
            return true;
        }

        private bool PlayEnergyBall(Vector3 origin, Vector3 target)
        {
            if (Texture("Effect/Thunder01.OZJ") == null || Texture("Effect/Flare.OZJ") == null)
                return false;
            Vector3 direction = FlatDirection(origin, target);
            Vector3 start = origin + Vector3.Up * 96f + direction * 26f;
            Vector3 end = target + Vector3.Up * 80f;
            if (start.DistanceSquaredTo(end) < 100f)
                end = start + direction * 180f;
            float travel = Mathf.Clamp(start.DistanceTo(end) / 2400f, 0.16f, 1.1f);
            float total = travel + 0.48f;
            Node3D root = CreateRoot("EnergyBallFx");
            var sprites = new List<SkillSprite>();
            Color cyan = new(0.38f, 0.78f, 1f, 1f);
            Color blueGlow = new(0.22f, 0.52f, 1f, 0.8f);
            var core = AddSprite(root, sprites, "Effect/Thunder01.OZJ", start, 155f, 155f, cyan);
            var glow = AddSprite(root, sprites, "Effect/Flare.OZJ", start, 255f, 255f, blueGlow);
            var orbitA = AddSprite(root, sprites, "Effect/Thunder01.OZJ", start, 82f, 82f, Fade(cyan, 0.7f));
            var orbitB = AddSprite(root, sprites, "Effect/Thunder01.OZJ", start, 82f, 82f, Fade(cyan, 0.7f));
            var impactCore = AddSprite(root, sprites, "Effect/Thunder01.OZJ", end, 160f, 160f, cyan);
            var impactGlow = AddSprite(root, sprites, "Effect/Flare.OZJ", end, 280f, 280f, blueGlow);
            if (impactCore != null) impactCore.Visible = false;
            if (impactGlow != null) impactGlow.Visible = false;
            var trail = AddParticleSystem(root, "Effect/Spark03.OZJ", start, 34, 0.32f, false,
                55f, 160f, 60f, new Vector3(0f, -120f, 0f), cyan, new Color(0.2f, 0.4f, 1f, 1f), 17f);
            if (trail != null)
            {
                trail.Direction = -direction;
                trail.Emitting = true;
            }
            var light = AddLight(root, start, new Color(0.26f, 0.58f, 1f), 1.15f, 400f);
            bool impactSpawned = false;
            AddRuntime(root, total, (time, dt) =>
            {
                float spin = time * 7.5f;
                float pulse = 0.86f + 0.14f * Mathf.Sin(time * 18f);
                if (time < travel)
                {
                    Vector3 current = start.Lerp(end, EaseOut(time / travel));
                    float alpha = Mathf.Clamp(1f, 0f, 1f);
                    float angle = spin * 1.6f;
                    float radius = 13f + 4f * Mathf.Sin(spin * 1.4f);
                    Vector3 offset = new(Mathf.Cos(angle) * radius, Mathf.Sin(spin * 1.2f) * 5f,
                        Mathf.Sin(angle) * radius);
                    if (core != null)
                    {
                        core.Position = current;
                        core.SetBrightness(pulse, alpha);
                        core.Roll = spin * 2.2f;
                    }
                    if (glow != null)
                    {
                        glow.Position = current;
                        glow.SetBrightness(1f, alpha * 0.72f);
                        glow.Roll = -spin * 1.2f;
                    }
                    if (orbitA != null)
                    {
                        orbitA.Position = current + offset;
                        orbitA.SetBrightness(1f, alpha * 0.6f);
                        orbitA.Roll = angle;
                    }
                    if (orbitB != null)
                    {
                        orbitB.Position = current - offset;
                        orbitB.SetBrightness(1f, alpha * 0.6f);
                        orbitB.Roll = -angle;
                    }
                    if (trail != null)
                    {
                        trail.Position = current;
                        trail.Emitting = true;
                    }
                    if (light != null)
                    {
                        light.Position = current;
                        light.LightEnergy = 1.15f * pulse;
                    }
                }
                else
                {
                    float impactAge = time - travel;
                    float impactT = Mathf.Clamp(impactAge / 0.22f, 0f, 1f);
                    float flash = Mathf.Pow(1f - impactT, 1.6f);
                    if (trail != null) trail.Emitting = false;
                    if (core != null) core.Visible = false;
                    if (glow != null) glow.Visible = false;
                    if (orbitA != null) orbitA.Visible = false;
                    if (orbitB != null) orbitB.Visible = false;
                    if (impactCore != null)
                    {
                        impactCore.Visible = true;
                        float size = Mathf.Lerp(150f, 460f, impactT);
                        impactCore.SetSize(size, size);
                        impactCore.SetBrightness(1f, flash);
                        impactCore.Roll = impactAge * 6f;
                    }
                    if (impactGlow != null)
                    {
                        impactGlow.Visible = true;
                        float size = Mathf.Lerp(260f, 640f, impactT);
                        impactGlow.SetSize(size, size);
                        impactGlow.SetBrightness(1f, flash * 0.72f);
                        impactGlow.Roll = impactAge * 2.2f;
                    }
                    if (light != null)
                    {
                        light.Position = end;
                        light.LightEnergy = 1.2f * flash;
                    }
                    if (!impactSpawned)
                    {
                        impactSpawned = true;
                        AddParticleSystem(root, "Effect/Spark03.OZJ", end, 30, 0.4f, true, 150f, 380f,
                            180f, new Vector3(0f, -180f, 0f), cyan, new Color(0.15f, 0.35f, 1f, 1f), 18f);
                    }
                }
            }, sprites);
            return true;
        }

        private bool PlayMeteorite(Vector3 origin, Vector3 target)
        {
            if (Texture("Effect/Shiny05.OZJ") == null || Texture("Effect/flare01.OZJ") == null)
                return false;
            const float total = 1.65f;
            const float fall = 0.88f;
            Vector3 ground = target;
            float angle = Range(0f, Mathf.Tau);
            Vector3 start = ground + new Vector3(Mathf.Cos(angle) * 120f, 900f, Mathf.Sin(angle) * 120f);
            Vector3 travelDirection = (ground + Vector3.Up * 35f - start).Normalized();
            Node3D root = CreateRoot("MeteoriteFx");
            var sprites = new List<SkillSprite>();
            Color whiteHot = new(1f, 0.98f, 0.9f, 1f);
            Color orange = new(1f, 0.52f, 0.18f, 1f);
            Color red = new(1f, 0.26f, 0.08f, 0.95f);
            Color magic = new(0.64f, 0.42f, 1f, 0.55f);
            var glowA = AddSprite(root, sprites, "Effect/Flare.OZJ", start, 480f, 480f, magic);
            var glowB = AddSprite(root, sprites, "Effect/Flare.OZJ", start, 390f, 390f, Fade(red, 0.75f));
            var fireA = AddSprite(root, sprites, "Effect/Shiny05.OZJ", start, 300f, 300f, red);
            var fireB = AddSprite(root, sprites, "Effect/Shiny05.OZJ", start, 230f, 230f, orange);
            var core = AddSprite(root, sprites, "Effect/flare01.OZJ", start, 150f, 150f, orange);
            var hotCore = AddSprite(root, sprites, "Effect/flare01.OZJ", start, 68f, 68f, whiteHot);
            var tailGlow = new List<SkillSprite>();
            var tailFire = new List<SkillSprite>();
            for (int i = 0; i < 14; i++)
            {
                float t = (i + 1) / 15f;
                tailGlow.Add(AddSprite(root, sprites, "Effect/Flare.OZJ", start, 140f, 140f,
                    Fade(i < 4 ? orange : red, (1f - t * 0.75f) * 0.85f), true, i * 0.3f));
                tailFire.Add(i < 7
                    ? AddSprite(root, sprites, "Effect/Shiny05.OZJ", start, 110f, 110f,
                        Fade(orange, (1f - t) * 0.75f), true, i * 0.45f)
                    : null);
            }
            var impactCore = AddSprite(root, sprites, "Effect/flare01.OZJ", ground + Vector3.Up * 20f,
                420f, 420f, whiteHot);
            var impactGlow = AddSprite(root, sprites, "Effect/Flare.OZJ", ground + Vector3.Up * 20f,
                760f, 760f, Fade(orange, 0.8f));
            var impactFire = AddSprite(root, sprites, "Effect/Shiny05.OZJ", ground + Vector3.Up * 30f,
                720f, 720f, Fade(red, 0.9f));
            var shockwave = AddSprite(root, sprites, "Effect/Shiny02.OZJ", ground + Vector3.Up * 8f,
                1500f, 430f, new Color(1f, 0.82f, 0.5f, 0.85f));
            if (impactCore != null) impactCore.Visible = false;
            if (impactGlow != null) impactGlow.Visible = false;
            if (impactFire != null) impactFire.Visible = false;
            if (shockwave != null) shockwave.Visible = false;
            var trail = AddParticleSystem(root, "Effect/Shiny05.OZJ", start, 90, 0.55f, false,
                60f, 180f, 65f, new Vector3(0f, -60f, 0f), orange, red, 34f, true, 18f);
            if (trail != null)
            {
                trail.Direction = -travelDirection;
                trail.Emitting = true;
            }
            var light = AddLight(root, start, new Color(1f, 0.52f, 0.25f), 3f, 950f);
            bool impactSpawned = false;
            AddRuntime(root, total, (time, dt) =>
            {
                float pulse = 0.86f + 0.14f * Mathf.Sin(time * 22f);
                if (time < fall)
                {
                    float t = time / fall;
                    float eased = t * t * (3f - 2f * t);
                    Vector3 position = start.Lerp(ground + Vector3.Up * 35f, eased);
                    if (glowA != null) { glowA.Position = position; glowA.Roll = time * 1.2f; glowA.SetBrightness(1f, 0.42f); }
                    if (glowB != null) { glowB.Position = position; glowB.Roll = -time * 0.8f; glowB.SetBrightness(1f, 0.72f); }
                    if (fireA != null) { fireA.Position = position; fireA.Roll = time * 3.5f; fireA.SetBrightness(pulse, 0.95f); }
                    if (fireB != null) { fireB.Position = position; fireB.Roll = -time * 2.8f; fireB.SetBrightness(pulse, 0.9f); }
                    if (core != null) { core.Position = position; core.Roll = time * 5.5f; core.SetBrightness(pulse, 0.95f); }
                    if (hotCore != null) { hotCore.Position = position; hotCore.Roll = -time * 9f; hotCore.SetBrightness(1f, 0.78f); }
                    for (int i = 0; i < tailGlow.Count; i++)
                    {
                        float tailT = (i + 1) / 15f;
                        Vector3 tailPos = position - travelDirection * (380f * tailT * tailT);
                        var segment = tailGlow[i];
                        if (segment != null)
                        {
                            segment.Position = tailPos;
                            float size = Mathf.Lerp(175f, 42f, tailT) * pulse;
                            segment.SetSize(size, size);
                            segment.SetBrightness(1f, (1f - tailT * 0.72f));
                            segment.Roll = time * (3.5f - tailT * 2f) + tailT * 2f;
                        }
                        if (i < tailFire.Count && tailFire[i] is { } fire)
                        {
                            fire.Position = tailPos;
                            float size = Mathf.Lerp(115f, 36f, tailT) * pulse;
                            fire.SetSize(size, size);
                            fire.Roll = time * 4.8f + i;
                        }
                    }
                    if (trail != null) { trail.Position = position; trail.Emitting = true; }
                    if (light != null) { light.Position = position; light.LightEnergy = 3f * pulse; }
                }
                else
                {
                    float impactAge = time - fall;
                    float impactT = Mathf.Clamp(impactAge / (total - fall), 0f, 1f);
                    if (trail != null) trail.Emitting = false;
                    if (glowA != null) glowA.Visible = false;
                    if (glowB != null) glowB.Visible = false;
                    if (fireA != null) fireA.Visible = false;
                    if (fireB != null) fireB.Visible = false;
                    if (core != null) core.Visible = false;
                    if (hotCore != null) hotCore.Visible = false;
                    foreach (var s in tailGlow) if (s != null) s.Visible = false;
                    foreach (var s in tailFire) if (s != null) s.Visible = false;
                    float flash = Mathf.Clamp(1f - impactT / 0.25f, 0f, 1f);
                    if (impactCore != null)
                    {
                        impactCore.Visible = true;
                        float size = Mathf.Lerp(360f, 760f, impactT);
                        impactCore.SetSize(size, size);
                        impactCore.SetBrightness(1f, flash);
                        impactCore.Roll = impactAge * 8f;
                    }
                    if (impactGlow != null)
                    {
                        impactGlow.Visible = true;
                        float size = Mathf.Lerp(700f, 1250f, impactT);
                        impactGlow.SetSize(size, size);
                        impactGlow.SetBrightness(1f, Mathf.Pow(1f - impactT, 1.4f) * 0.68f);
                        impactGlow.Roll = impactAge * 2.5f;
                    }
                    if (impactFire != null)
                    {
                        impactFire.Visible = impactT < 0.72f;
                        float fireT = Mathf.Clamp(impactT / 0.7f, 0f, 1f);
                        float size = Mathf.Lerp(520f, 1020f, fireT);
                        impactFire.SetSize(size, size);
                        impactFire.SetBrightness(1f, Mathf.Pow(1f - fireT, 1.45f));
                        impactFire.Roll = impactAge * 4.5f;
                    }
                    if (shockwave != null)
                    {
                        shockwave.Visible = impactT < 0.62f;
                        float ringT = Mathf.Clamp(impactT / 0.58f, 0f, 1f);
                        shockwave.SetSize(Mathf.Lerp(520f, 1750f, ringT), Mathf.Lerp(170f, 470f, ringT));
                        shockwave.SetBrightness(1f, Mathf.Pow(1f - ringT, 1.7f));
                    }
                    if (light != null)
                    {
                        light.Position = ground + Vector3.Up * 60f;
                        light.OmniRange = 1350f;
                        light.LightEnergy = 7f * Mathf.Pow(1f - impactT, 1.8f) * (0.86f + 0.14f * Mathf.Sin(time * 20f));
                    }
                    if (!impactSpawned)
                    {
                        impactSpawned = true;
                        AddParticleSystem(root, "Effect/Spark03.OZJ", ground + Vector3.Up * 35f, 80, 0.7f,
                            true, 240f, 620f, 170f, new Vector3(0f, -520f, 0f), whiteHot, red, 20f, true, 18f);
                        AddParticleSystem(root, "Effect/Shiny05.OZJ", ground + Vector3.Up * 35f, 45, 0.85f,
                            true, 120f, 360f, 160f, new Vector3(0f, -180f, 0f), orange, red, 42f, true, 25f);
                        AddParticleSystem(root, "Effect/smoke02.ozt", ground + Vector3.Up * 60f, 22, 1.2f,
                            true, 35f, 110f, 40f, new Vector3(0f, 80f, 0f), new Color(0.28f, 0.25f, 0.23f, 0.65f),
                            new Color(0.12f, 0.12f, 0.12f, 0.05f), 110f, false, 42f);
                    }
                }
            }, sprites);
            return true;
        }

        private bool PlayLightning(Vector3 origin, Vector3 target)
        {
            var thunderTexture = Texture("Effect/Thunder01.OZJ");
            if (thunderTexture == null || Texture("Effect/Flare.OZJ") == null)
                return false;
            Vector3 source = origin + Vector3.Up * 100f;
            Vector3 destination = target + Vector3.Up * 82f;
            if (source.DistanceSquaredTo(destination) < 16f)
                destination = source + Vector3.Up * 220f;
            Node3D root = CreateRoot("LightningFx");
            var sprites = new List<SkillSprite>();
            Color blue = new(0.56f, 0.78f, 1f, 1f);
            Color pale = new(0.92f, 0.96f, 1f, 1f);
            var sourceCorona = AddSprite(root, sprites, "Effect/Flare.OZJ", source, 155f, 155f,
                new Color(0.38f, 0.6f, 1f, 0.75f));
            var targetCorona = AddSprite(root, sprites, "Effect/Flare.OZJ", destination, 210f, 210f,
                new Color(0.54f, 0.76f, 1f, 0.85f));
            var targetCore = AddSprite(root, sprites, "Effect/flare01.OZJ", destination, 155f, 155f, pale);
            var ribbon = new LightningRibbon(root, thunderTexture, blue);
            var light = AddLight(root, destination, new Color(0.5f, 0.72f, 1f), 1.9f, 850f);
            AddParticleSystem(root, "Effect/Spark03.OZJ", destination, 26, 0.38f, true, 160f, 420f,
                180f, new Vector3(0f, -240f, 0f), pale, blue, 18f);
            Vector3[] mainPath = null;
            Vector3[][] paths = null;
            float nextReshape = -1f;
            AddRuntime(root, 0.64f, (time, dt) =>
            {
                Vector3 cameraPos = _camera?.GlobalPosition ?? destination + Vector3.Up * 1100f;
                if (mainPath == null || time >= nextReshape)
                {
                    nextReshape = time + Range(0.04f, 0.065f);
                    mainPath = BuildBoltPath(source, destination, 11, 62f);
                    Vector3[] branchA = BuildBranchPath(mainPath, 3, 78f);
                    Vector3[] branchB = BuildBranchPath(mainPath, 6, 64f);
                    paths = [mainPath, branchA, branchB];
                }
                float fade = Mathf.Clamp((0.64f - time) / 0.2f, 0f, 1f);
                float flicker = 0.78f + 0.22f * Mathf.Sin(time * 48f);
                ribbon.Rebuild(paths, cameraPos, 18f * flicker, Fade(blue, fade));
                if (sourceCorona != null)
                {
                    float size = 145f + 22f * Mathf.Sin(time * 18f);
                    sourceCorona.SetSize(size, size);
                    sourceCorona.Roll = -time * 2f;
                    sourceCorona.SetBrightness(1f, fade * 0.8f);
                }
                if (targetCorona != null)
                {
                    float size = 195f + 28f * Mathf.Sin(time * 21f);
                    targetCorona.SetSize(size, size);
                    targetCorona.Roll = time * 2.5f;
                    targetCorona.SetBrightness(1f, fade * flicker);
                }
                if (targetCore != null)
                {
                    float size = 140f + 26f * Mathf.Sin(time * 28f);
                    targetCore.SetSize(size, size);
                    targetCore.Roll = -time * 4f;
                    targetCore.SetBrightness(1f, fade);
                }
                if (light != null)
                    light.LightEnergy = 1.9f * fade * flicker;
            }, sprites);
            return true;
        }

        private Vector3[] BuildBoltPath(Vector3 start, Vector3 end, int segments, float amplitude)
        {
            var points = new Vector3[segments + 1];
            Vector3 direction = end - start;
            Vector3 side = direction.Cross(Vector3.Up);
            side = side.LengthSquared() > 0.01f ? side.Normalized() : Vector3.Right;
            points[0] = start;
            for (int i = 1; i < segments; i++)
            {
                float t = i / (float)segments;
                float fade = 1f - Mathf.Abs(t - 0.5f) * 2f;
                points[i] = start.Lerp(end, t)
                    + side * (Range(-amplitude, amplitude) * fade)
                    + Vector3.Up * (Range(-26f, 26f) * fade);
            }
            points[segments] = end;
            return points;
        }

        private Vector3[] BuildBranchPath(Vector3[] parent, int startIndex, float length)
        {
            startIndex = Mathf.Clamp(startIndex, 1, parent.Length - 2);
            Vector3 start = parent[startIndex];
            Vector3 forward = parent[^1] - parent[0];
            forward = forward.LengthSquared() > 1f ? forward.Normalized() : Vector3.Forward;
            Vector3 side = forward.Cross(Vector3.Up);
            side = side.LengthSquared() > 0.01f ? side.Normalized() : Vector3.Right;
            Vector3 end = start + forward * length * Range(0.45f, 0.7f)
                + side * (Range(0f, 1f) < 0.5f ? -Range(45f, 95f) : Range(45f, 95f))
                + Vector3.Up * Range(-30f, 40f);
            return BuildBoltPath(start, end, 6, length * 0.32f);
        }

        // ───────────────────────────── 火墙 / 地狱火 / 地狱火圈 ─────────────────────────────

        private bool PlayFlame(Vector3 origin, Vector3 target)
        {
            if (Texture("Effect/Flame01.OZJ") == null || Texture("Effect/Spark03.OZJ") == null)
                return false;
            Vector3 center = target;
            if (FlatDirection(origin, target) == Vector3.Forward && origin.DistanceSquaredTo(target) < 1f)
                center = origin;
            const float activeDuration = 1.75f;
            float total = activeDuration + 0.68f;
            Node3D root = CreateRoot("FlameFx");
            var sprites = new List<SkillSprite>();
            Color flame = new(1f, 0.42f, 0.08f, 1f);
            Color deepRed = new(1f, 0.18f, 0.03f, 0.9f);
            var groundFlames = new List<(SkillSprite Sprite, float Phase, float Angle)>();
            for (int i = 0; i < 10; i++)
            {
                float a = i / 10f * Mathf.Tau;
                float radius = 35f * Range(0.86f, 1.05f);
                Vector3 pos = center + new Vector3(Mathf.Cos(a) * radius, 8f, Mathf.Sin(a) * radius);
                float phase = Range(0f, Mathf.Tau);
                var sprite = AddSprite(root, sprites, "Effect/Flame01.OZJ", pos, 48f, 98f,
                    Fade(flame, 0.94f), true, phase);
                if (sprite != null)
                    groundFlames.Add((sprite, phase, a));
            }
            var centralGlow = AddSprite(root, sprites, "Effect/Flare.OZJ", center + Vector3.Up * 132f,
                210f, 210f, new Color(1f, 0.3f, 0.06f, 0.58f));
            var pointFlame = AddParticleSystem(root, "Effect/Flame01.OZJ", center + Vector3.Up * 34f,
                92, 0.84f, false, 360f, 580f, 13f, new Vector3(0f, 130f, 0f), flame, deepRed, 46f, true, 28f);
            if (pointFlame != null)
            {
                pointFlame.AngularVelocityMin = -120f;
                pointFlame.AngularVelocityMax = 120f;
                pointFlame.ScaleAmountMin = 0.75f;
                pointFlame.ScaleAmountMax = 1.28f;
                pointFlame.Emitting = true;
            }
            var sparks = AddParticleSystem(root, "Effect/Spark03.OZJ", center + Vector3.Up * 150f,
                44, 0.62f, false, 180f, 360f, 28f, new Vector3(0f, 110f, 0f),
                new Color(1f, 0.55f, 0.16f, 1f), new Color(1f, 0.14f, 0.02f, 1f), 15f, true, 24f);
            if (sparks != null)
                sparks.Emitting = true;
            var lowerLight = AddLight(root, center + Vector3.Up * 115f, new Color(1f, 0.36f, 0.1f), 1.9f, 560f);
            var topLight = AddLight(root, center + Vector3.Up * 320f, new Color(1f, 0.42f, 0.12f), 1.1f, 380f);
            AddRuntime(root, total, (time, dt) =>
            {
                bool emitting = time < activeDuration - 0.5f;
                if (pointFlame != null) pointFlame.Emitting = emitting;
                if (sparks != null) sparks.Emitting = emitting;
                float fade = time < activeDuration - 0.5f
                    ? 1f
                    : Mathf.Clamp((activeDuration - time) / 0.5f, 0f, 1f);
                float flicker = 0.82f + 0.18f * Mathf.Sin(time * 22f);
                float glowPulse = 0.62f + 0.38f * Mathf.Sin(time * 6f);
                foreach (var item in groundFlames)
                {
                    float pulse = 0.72f + 0.28f * Mathf.Sin(time * 8f + item.Phase);
                    item.Sprite.SetSize(48f * pulse, 98f * pulse);
                    item.Sprite.SetBrightness(1f, fade * (0.78f + 0.22f * Mathf.Sin(time * 15f + item.Phase)));
                    item.Sprite.Roll = time * 1.5f + item.Phase;
                }
                if (centralGlow != null)
                {
                    float size = 185f + 48f * glowPulse;
                    centralGlow.SetSize(size, size);
                    centralGlow.Roll = time * 0.5f;
                    centralGlow.SetBrightness(1f, fade * (0.45f + glowPulse * 0.35f));
                }
                if (lowerLight != null)
                    lowerLight.LightEnergy = 1.9f * fade * flicker;
                if (topLight != null)
                    topLight.LightEnergy = 1.05f * fade * flicker;
            }, sprites);
            return true;
        }

        private bool PlayHellFire(Vector3 origin, Vector3 target)
        {
            if (!_models.ContainsKey("circle1") || !_models.ContainsKey("circle2"))
                return false;
            Vector3 center = origin + Vector3.Up * 70f;
            Node3D root = CreateRoot("HellFireFx");
            var sprites = new List<SkillSprite>();
            var models = new List<ModelFx>();
            var circleA = AddModel(root, "circle1", center, 1f, 0f, 0f, 0.92f);
            if (circleA != null)
            {
                circleA.RotationSpeed = 0.65f;
                circleA.FadeIn = 0.15f;
                circleA.FadeOut = 0.42f;
                models.Add(circleA);
            }
            var circleB = AddModel(root, "circle2", center + Vector3.Up * 2f, 1f, 0.7f, 0f, 0.78f);
            if (circleB != null)
            {
                circleB.RotationSpeed = -1.1f;
                circleB.FadeIn = 0.2f;
                circleB.FadeOut = 0.5f;
                models.Add(circleB);
            }
            for (int i = 0; i < 9; i++)
            {
                float angle = Range(0f, Mathf.Tau);
                float radius = Range(55f, 275f);
                Vector3 stonePos = center + new Vector3(Mathf.Cos(angle) * radius, Range(-30f, 10f),
                    Mathf.Sin(angle) * radius);
                string key = i % 2 == 0 ? "stone1" : "stone2";
                float delay = 0.03f + i * 0.055f;
                var stone = AddModel(root, key, stonePos, Range(0.68f, 0.95f), Range(0f, Mathf.Tau),
                    delay, 0.58f, 0f, delay <= 0f);
                if (stone != null)
                {
                    stone.Velocity = Vector3.Up * Range(65f, 135f);
                    stone.Gravity = -55f;
                    stone.RotationSpeed = Range(-2.2f, 2.2f);
                    stone.FadeIn = 0.08f;
                    stone.FadeOut = 0.4f;
                    models.Add(stone);
                }
            }
            var glow = AddSprite(root, sprites, "Effect/Flare.OZJ", center + Vector3.Up * 28f,
                260f, 260f, new Color(1f, 0.42f, 0.16f, 0.5f));
            var sparks = AddParticleSystem(root, "Effect/Spark03.OZJ", center + Vector3.Up * 12f,
                46, 0.62f, false, 35f, 120f, 22f, new Vector3(0f, 85f, 0f),
                new Color(1f, 0.56f, 0.2f, 1f), new Color(1f, 0.14f, 0.04f, 1f), 17f, true, 190f);
            if (sparks != null)
                sparks.Emitting = true;
            var light = AddLight(root, center, new Color(1f, 0.52f, 0.22f), 1.7f, 700f);
            AddRuntime(root, 1.02f, (time, dt) =>
            {
                UpdateModels(models, time, dt);
                float fade = Mathf.Clamp((1.02f - time) / 0.35f, 0f, 1f);
                float pulse = 0.8f + 0.2f * Mathf.Sin(time * 10f);
                if (glow != null)
                {
                    float size = 230f + 75f * pulse;
                    glow.SetSize(size, size);
                    glow.Roll = time * 1.4f;
                    glow.SetBrightness(1f, fade * pulse * 0.62f);
                }
                if (sparks != null)
                    sparks.Emitting = time < 0.62f;
                if (light != null)
                {
                    light.OmniRange = 600f + 120f * Mathf.Sin(time * 6f);
                    light.LightEnergy = 1.7f * fade * pulse;
                }
            }, sprites);
            return true;
        }

        private bool PlayInferno(Vector3 origin, Vector3 target)
        {
            if (!_models.ContainsKey("inferno") && Texture("Effect/inferno.OZJ") == null)
                return false;
            Vector3 center = origin;
            Node3D root = CreateRoot("InfernoFx");
            var sprites = new List<SkillSprite>();
            var models = new List<ModelFx>();
            Color orange = new(1f, 0.66f, 0.3f, 1f);
            Color red = new(1f, 0.25f, 0.06f, 1f);
            var core = AddModel(root, "inferno", center, 0.9f, 0f, 0f, 0.58f, 4f);
            if (core != null)
            {
                core.FadeIn = 0.08f;
                core.FadeOut = 0.5f;
                models.Add(core);
            }
            var hotGlow = AddSprite(root, sprites, "Effect/inferno.OZJ", center + Vector3.Up * 55f,
                720f, 720f, Fade(orange, 0.75f));
            var whiteCore = AddSprite(root, sprites, "Effect/flare01.OZJ", center + Vector3.Up * 55f,
                260f, 260f, new Color(1f, 0.92f, 0.68f, 0.9f));
            var bursts = new List<SkillSprite>();
            var explosions = new List<SkillSprite>();
            var burstPositions = new List<Vector3>();
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.Pi / 4f;
                Vector3 pos = center + new Vector3(Mathf.Cos(a) * 220f, 80f, Mathf.Sin(a) * 220f);
                burstPositions.Add(pos);
                bursts.Add(AddSprite(root, sprites, "Effect/inferno.OZJ", pos, 265f, 265f,
                    Fade(orange, 0.9f), true, Range(0f, Mathf.Tau)));
                explosions.Add(_explosionFrames.Length > 0
                    ? AddSprite(root, sprites, _explosionFrames[0], pos + Vector3.Up * 10f,
                        280f, 280f, Colors.White, true, 0f)
                    : null);
            }
            for (int i = 0; i < 10; i++)
            {
                int ringIndex = i % 8;
                Vector3 pos = burstPositions[ringIndex] + new Vector3(Range(-20f, 20f), 0f, Range(-20f, 20f));
                string key = i % 2 == 0 ? "stone1" : "stone2";
                var stone = AddModel(root, key, pos, Range(0.55f, 0.9f), Range(0f, Mathf.Tau),
                    Range(0f, 0.08f), 0.58f, 0f, i < 2);
                if (stone != null)
                {
                    Vector3 outward = pos - center;
                    outward.Y = 0f;
                    outward = outward.LengthSquared() > 1f ? outward.Normalized() : Vector3.Right;
                    stone.Velocity = outward * Range(55f, 130f) + Vector3.Up * Range(110f, 220f);
                    stone.Gravity = -360f;
                    stone.RotationSpeed = Range(-5f, 5f);
                    stone.FadeOut = 0.45f;
                    models.Add(stone);
                }
            }
            AddParticleSystem(root, "Effect/Spark03.OZJ", center + Vector3.Up * 62f, 110, 0.52f, true,
                130f, 420f, 180f, new Vector3(0f, -190f, 0f), orange, red, 19f, true, 210f);
            var light = AddLight(root, center + Vector3.Up * 65f, new Color(1f, 0.4f, 0.12f), 3.2f, 1050f);
            AddRuntime(root, 0.62f, (time, dt) =>
            {
                UpdateModels(models, time, dt);
                float fade = Mathf.Clamp((0.62f - time) / 0.42f, 0f, 1f);
                float pulse = 0.8f + 0.2f * Mathf.Sin(time * 22f);
                if (hotGlow != null)
                {
                    float size = Mathf.Lerp(520f, 880f, time / 0.4f);
                    hotGlow.SetSize(size, size);
                    hotGlow.Roll = time * 1.3f;
                    hotGlow.SetBrightness(1f, fade * pulse * 0.7f);
                }
                if (whiteCore != null)
                {
                    float size = Mathf.Lerp(230f, 430f, Mathf.Min(1f, time / 0.24f));
                    whiteCore.SetSize(size, size);
                    whiteCore.Roll = -time * 2.5f;
                    whiteCore.SetBrightness(1f, Mathf.Clamp(1f - time / 0.32f, 0f, 1f));
                }
                int frame = Mathf.Clamp(Mathf.FloorToInt((time / 0.36f) * 9f), 0, 9);
                for (int i = 0; i < bursts.Count; i++)
                {
                    var burst = bursts[i];
                    if (burst != null)
                    {
                        float burstFade = Mathf.Pow(1f - Mathf.Clamp(time / 0.36f, 0f, 1f), 1.2f);
                        float size = 230f + 130f * Mathf.Clamp(time / 0.36f, 0f, 1f);
                        burst.SetSize(size, size);
                        burst.SetBrightness(1f, burstFade);
                        burst.Roll += dt * 0.35f;
                    }
                    var explosion = explosions[i];
                    if (explosion != null)
                    {
                        explosion.Visible = time < 0.38f;
                        explosion.SetTexture(_explosionFrames[frame]);
                        explosion.SetBrightness(1.2f, Mathf.Clamp(1f - time / 0.38f, 0f, 1f));
                    }
                }
                if (light != null)
                {
                    light.OmniRange = Mathf.Lerp(1050f, 780f, time / 0.62f);
                    light.LightEnergy = 3.2f * fade * pulse;
                }
            }, sprites);
            return true;
        }

        // ───────────────────────────── 水波 / 旋风斩 / 邪灵 ─────────────────────────────

        private bool PlayAquaBeam(Vector3 origin, Vector3 target)
        {
            if (Texture("Effect/Spark03.OZJ") == null)
                return false;
            Vector3 direction = FlatDirection(origin, target);
            Vector3 side = direction.Cross(Vector3.Up);
            side = side.LengthSquared() > 0.01f ? side.Normalized() : Vector3.Right;
            Vector3 start = origin + Vector3.Up * 100f + direction * 90f - side * 20f;
            Node3D root = CreateRoot("AquaBeamFx");
            var sprites = new List<SkillSprite>();
            Color aqua = new(0.46f, 0.76f, 1f, 1f);
            var beam = new List<SkillSprite>();
            for (int i = 0; i < 20; i++)
            {
                Vector3 position = start + direction * (i * 50f);
                beam.Add(AddSprite(root, sprites, "Effect/Spark03.OZJ", position, 200f, 200f, aqua,
                    true, i * 0.22f));
            }
            var headGlow = AddSprite(root, sprites, "Effect/Spark03.OZJ", start, 135f, 135f,
                new Color(0.74f, 0.92f, 1f, 0.9f));
            var light = AddLight(root, start + direction * 450f + Vector3.Up * 20f,
                new Color(0.42f, 0.68f, 1f), 1.2f, 650f);
            AddParticleSystem(root, "Effect/Spark03.OZJ", start + direction * 120f, 34, 0.42f, true,
                110f, 310f, 72f, new Vector3(0f, 30f, 0f), aqua, new Color(0.18f, 0.42f, 1f, 1f), 16f, true, 28f);
            AddRuntime(root, 0.38f, (time, dt) =>
            {
                float fade = Mathf.Clamp((0.38f - time) / 0.2f, 0f, 1f);
                float pulse = 0.92f + 0.08f * Mathf.Sin(time * 18f);
                for (int i = 0; i < beam.Count; i++)
                {
                    var segment = beam[i];
                    if (segment == null)
                        continue;
                    float part = 0.92f + 0.08f * Mathf.Sin(time * 22f + i * 0.55f);
                    float size = 198f * part;
                    segment.SetSize(size, size);
                    segment.SetBrightness(1f, fade * pulse);
                    segment.Roll = i * 0.22f + time * 2f;
                }
                if (headGlow != null)
                {
                    float size = 250f + 28f * Mathf.Sin(time * 26f);
                    headGlow.SetSize(size, size);
                    headGlow.SetBrightness(1f, fade);
                    headGlow.Roll = -time * 3f;
                }
                if (light != null)
                    light.LightEnergy = 1.2f * fade * pulse;
            }, sprites);
            return true;
        }

        private bool PlayTwistingSlash(Vector3 origin, Vector3 target)
        {
            if (Texture("Effect/flare01.OZJ") == null || Texture("Effect/Shiny05.OZJ") == null)
                return false;
            const float duration = 0.68f;
            Vector3 center = origin + Vector3.Up * 55f;
            Node3D root = CreateRoot("TwistingSlashFx");
            var sprites = new List<SkillSprite>();
            Color slash = new(1f, 0.62f, 0.32f, 1f);
            Color glow = new(1f, 0.42f, 0.2f, 0.85f);
            Color coreColor = new(1f, 0.86f, 0.46f, 1f);
            var core = AddSprite(root, sprites, "Effect/Shiny05.OZJ", center, 155f, 155f, coreColor);
            var halo = AddSprite(root, sprites, "Effect/Flare.OZJ", center, 300f, 300f, glow);
            var arcs = new List<SkillSprite>();
            for (int i = 0; i < 3; i++)
                arcs.Add(AddSprite(root, sprites, "Effect/flare01.OZJ", center, 310f, 76f, slash,
                    true, i * Mathf.Tau / 3f));
            var orbitGlow = AddSprite(root, sprites, "Effect/Flare.OZJ", center + Vector3.Right * 150f,
                98f, 98f, glow);
            var streaks = new List<SkillSprite>();
            for (int i = 0; i < 5; i++)
                streaks.Add(AddSprite(root, sprites, "Effect/Spark03.OZJ", center + Vector3.Right * 150f,
                    115f, 26f, slash, true, i * 1.25f));
            var trail = AddParticleSystem(root, "Effect/Spark03.OZJ", center + Vector3.Right * 150f,
                42, 0.58f, false, 140f, 340f, 58f, new Vector3(0f, -140f, 0f),
                new Color(1f, 0.86f, 0.36f, 1f), new Color(1f, 0.24f, 0.04f, 1f), 17f, true, 12f);
            if (trail != null)
                trail.Emitting = true;
            var centerLight = AddLight(root, center, new Color(1f, 0.6f, 0.28f), 1.3f, 520f);
            var orbitLight = AddLight(root, center, new Color(1f, 0.72f, 0.36f), 1.4f, 360f);
            AddRuntime(root, duration, (time, dt) =>
            {
                float life = Mathf.Clamp(1f - time / duration, 0f, 1f);
                float pulse = 0.85f + 0.15f * Mathf.Sin(time * 10f);
                float orbitAngle = time * 14f;
                Vector3 orbitPos = center + new Vector3(Mathf.Cos(orbitAngle) * 150f,
                    Mathf.Sin(time * 6f) * 12f, Mathf.Sin(orbitAngle) * 150f);
                if (core != null)
                {
                    float size = Mathf.Lerp(145f, 215f, pulse);
                    core.SetSize(size, size);
                    core.SetBrightness(1f, life * pulse);
                    core.Roll = time * 2.5f;
                }
                if (halo != null)
                {
                    float size = Mathf.Lerp(250f, 460f, 1f - life);
                    halo.SetSize(size, size);
                    halo.SetBrightness(1f, life * 0.62f);
                    halo.Roll = time * 1.2f;
                }
                for (int i = 0; i < arcs.Count; i++)
                {
                    var arc = arcs[i];
                    if (arc == null)
                        continue;
                    float a = orbitAngle + i * Mathf.Tau / 3f + 0.8f;
                    float bob = Mathf.Sin(time * 8f + i) * 12f;
                    arc.Position = center + new Vector3(Mathf.Cos(a) * 150f, bob, Mathf.Sin(a) * 150f);
                    arc.Roll = -a;
                    arc.SetBrightness(1.2f, life * (0.86f - i * 0.15f));
                }
                if (orbitGlow != null)
                {
                    orbitGlow.Position = orbitPos;
                    orbitGlow.Roll = time * 3.5f;
                    orbitGlow.SetBrightness(1f, life * 0.82f);
                }
                for (int i = 0; i < streaks.Count; i++)
                {
                    var streak = streaks[i];
                    if (streak == null)
                        continue;
                    float a = orbitAngle + i * Mathf.Tau / streaks.Count;
                    streak.Position = center + new Vector3(Mathf.Cos(a) * (125f + i * 8f),
                        Mathf.Sin(time * 9f + i) * 18f, Mathf.Sin(a) * (125f + i * 8f));
                    streak.Roll = -a + Mathf.Pi * 0.5f;
                    streak.SetBrightness(1.1f, life * 0.72f);
                }
                if (trail != null)
                {
                    trail.Position = orbitPos;
                    trail.Direction = new Vector3(-Mathf.Sin(orbitAngle), 0.22f, Mathf.Cos(orbitAngle)).Normalized();
                    trail.Emitting = life > 0.12f;
                }
                if (centerLight != null)
                    centerLight.LightEnergy = 1.25f * life * pulse;
                if (orbitLight != null)
                {
                    orbitLight.Position = orbitPos;
                    orbitLight.LightEnergy = 1.45f * life * (0.8f + 0.2f * Mathf.Sin(time * 18f));
                }
            }, sprites);
            return true;
        }

        private bool PlayEvilSpirit(Vector3 origin, Vector3 target)
        {
            if (Texture("Effect/JointSpirit01.OZJ") == null)
                return false;
            const float duration = 0.92f;
            Vector3 center = origin + Vector3.Up * 94f;
            Node3D root = CreateRoot("EvilSpiritFx");
            var sprites = new List<SkillSprite>();
            Color violet = new(0.46f, 0.24f, 0.82f, 0.86f);
            const int spiritCount = 4;
            const int sampleCount = 11;
            var ribbons = new List<TrailRibbon>();
            var heads = new List<SkillSprite>();
            var spiritTexture = Texture("Effect/JointSpirit01.OZJ");
            for (int s = 0; s < spiritCount; s++)
            {
                ribbons.Add(new TrailRibbon(root, spiritTexture, violet));
                heads.Add(AddSprite(root, sprites, "Effect/Flare.OZJ", center, 120f, 120f,
                    new Color(0.52f, 0.28f, 0.9f, 0.36f)));
            }
            var trailMotes = AddParticleSystem(root, "Effect/Spark03.OZJ", center + Vector3.Up * 15f,
                28, 0.65f, false, 35f, 115f, 55f, new Vector3(0f, 30f, 0f),
                new Color(0.56f, 0.3f, 0.9f, 0.8f), new Color(0.18f, 0.08f, 0.42f, 0.35f), 14f, true, 115f);
            if (trailMotes != null)
                trailMotes.Emitting = true;
            var light = AddLight(root, center, new Color(0.42f, 0.24f, 0.92f), 1.15f, 480f);
            AddRuntime(root, duration, (time, dt) =>
            {
                float u = Mathf.Clamp(time / duration, 0f, 1f);
                float fade = Mathf.Clamp((duration - time) / 0.22f, 0f, 1f);
                Vector3 cameraPos = _camera?.GlobalPosition ?? center + Vector3.Up * 1100f;
                for (int s = 0; s < spiritCount; s++)
                {
                    float baseAngle = s * Mathf.Pi * 0.5f;
                    var points = new Vector3[sampleCount];
                    for (int i = 0; i < sampleCount; i++)
                    {
                        float sampleTime = Mathf.Max(0f, time - i * 0.036f);
                        float sampleU = Mathf.Clamp(sampleTime / duration, 0f, 1f);
                        float radius = 20f + 165f * Mathf.Sin(Mathf.Pi * sampleU) + 28f * sampleU;
                        float angle = baseAngle + sampleTime * 4.7f + s * 0.22f;
                        float vertical = 18f * Mathf.Sin(sampleTime * 7.5f + s * 1.3f);
                        points[i] = center + new Vector3(Mathf.Cos(angle) * radius, vertical,
                            Mathf.Sin(angle) * radius);
                    }
                    float headPulse = 0.92f + 0.08f * Mathf.Sin(time * 14f + s);
                    ribbons[s].Rebuild(points, cameraPos, 148f * headPulse, 22f,
                        Fade(violet, fade * Mathf.Clamp(0.35f + u * 1.5f, 0f, 1f)));
                    var head = heads[s];
                    if (head != null)
                    {
                        head.Position = points[0];
                        float size = 105f + 28f * Mathf.Sin(time * 12f + s);
                        head.SetSize(size, size);
                        head.Roll = time * (s % 2 == 0 ? 2.2f : -2.2f);
                        head.SetBrightness(1f, fade * (0.36f + 0.18f * Mathf.Sin(time * 10f + s)));
                    }
                }
                if (trailMotes != null)
                    trailMotes.Emitting = time < duration - 0.24f;
                if (light != null)
                    light.LightEnergy = 1.15f * fade * (0.84f + 0.16f * Mathf.Sin(time * 11f));
            }, sprites);
            return true;
        }

        // ───────────────────────────── 旋风 / 冰暴 ─────────────────────────────

        private bool PlayTwister(Vector3 origin, Vector3 target)
        {
            if (!_models.ContainsKey("storm") || Texture("Effect/JointThunder01.OZJ") == null)
                return false;
            Vector3 direction = FlatDirection(origin, target);
            float targetDistance = origin.DistanceTo(target);
            float targetY = target.Y;
            const float duration = 1.35f;
            Vector3 center = origin;
            Node3D root = CreateRoot("TwisterFx");
            var sprites = new List<SkillSprite>();
            var models = new List<ModelFx>();
            Color stormBlue = new(0.52f, 0.68f, 1f, 1f);
            Color paleBlue = new(0.84f, 0.92f, 1f, 1f);
            var storm = AddModel(root, "storm", center, 1f, 0f, 0f, duration, 7f);
            if (storm != null)
            {
                storm.FadeIn = 0.1f;
                storm.FadeOut = 0.32f;
                storm.RotationSpeed = 8f;
                models.Add(storm);
            }
            Vector3 side = direction.Cross(Vector3.Up);
            side = side.LengthSquared() > 0.01f ? side.Normalized() : Vector3.Right;
            for (int i = 0; i < 4; i++)
            {
                float delay = 0.1f + i * 0.24f;
                Vector3 offset = side * Range(-95f, 95f) + direction * Range(-70f, 70f);
                Vector3 pos = origin + offset + Vector3.Up * 16f;
                string key = i % 2 == 0 ? "stone1" : "stone2";
                var stone = AddModel(root, key, pos, Range(0.6f, 0.92f), Range(0f, Mathf.Tau),
                    delay, 0.58f, 0f, delay <= 0f);
                if (stone != null)
                {
                    Vector3 outward = offset;
                    outward.Y = 0f;
                    outward = outward.LengthSquared() > 1f ? outward.Normalized() : side;
                    stone.Velocity = outward * Range(45f, 95f) + Vector3.Up * Range(100f, 170f)
                        - direction * Range(10f, 40f);
                    stone.Gravity = -360f;
                    stone.RotationSpeed = Range(-4f, 4f);
                    stone.FadeOut = 0.5f;
                    models.Add(stone);
                }
            }
            var smoke = AddParticleSystem(root, "Effect/smoke02.ozt", center + Vector3.Up * 45f,
                38, 0.95f, false, 18f, 72f, 155f, new Vector3(0f, 48f, 0f),
                new Color(0.52f, 0.62f, 0.82f, 0.68f), new Color(0.3f, 0.38f, 0.55f, 0.12f),
                74f, false, 78f);
            if (smoke != null)
            {
                smoke.AngularVelocityMin = -140f;
                smoke.AngularVelocityMax = 140f;
                smoke.Emitting = true;
            }
            var ribbon = new LightningRibbon(root, Texture("Effect/JointThunder01.OZJ"), stormBlue);
            Vector3[][] boltPaths = null;
            float nextBolt = -1f;
            var glow = AddSprite(root, sprites, "Effect/Flare.OZJ", center + Vector3.Up * 55f,
                270f, 270f, new Color(0.32f, 0.48f, 0.86f, 0.34f));
            var light = AddLight(root, center + Vector3.Up * 160f, new Color(0.52f, 0.68f, 1f), 1.2f, 560f);
            AddRuntime(root, duration, (time, dt) =>
            {
                float travel = 240f * time;
                float yProgress = targetDistance > 1f ? Mathf.Clamp(travel / targetDistance, 0f, 1f) : 0f;
                center = origin + direction * travel;
                center.Y = Mathf.Lerp(origin.Y, targetY, yProgress);
                if (storm != null)
                {
                    storm.Position = center;
                    storm.Node.Position = center;
                }
                UpdateModels(models, time, dt);
                float fade = Mathf.Clamp((duration - time) / 0.3f, 0f, 1f);
                if (smoke != null)
                {
                    smoke.Position = center + Vector3.Up * 45f;
                    smoke.Emitting = time < duration - 0.28f;
                }
                if (glow != null)
                {
                    glow.Position = center + Vector3.Up * 55f;
                    glow.Roll = time * 1.8f;
                    glow.SetBrightness(1f, fade * (0.45f + 0.14f * Mathf.Sin(time * 10f)));
                }
                if (time >= nextBolt && time < duration - 0.2f)
                {
                    nextBolt = time + Range(0.09f, 0.14f);
                    var paths = new List<Vector3[]>
                    {
                        BuildBoltPath(center + new Vector3(-200f, 700f, Range(-60f, 60f)),
                            center + new Vector3(Range(-35f, 35f), 8f, Range(-35f, 35f)), 7, 52f),
                        BuildBoltPath(center + new Vector3(200f, 680f, Range(-60f, 60f)),
                            center + new Vector3(Range(-35f, 35f), 12f, Range(-35f, 35f)), 7, 48f),
                    };
                    boltPaths = paths.ToArray();
                }
                if (ribbon != null && boltPaths != null)
                {
                    Vector3 cameraPos = _camera?.GlobalPosition ?? center + Vector3.Up * 1100f;
                    ribbon.Rebuild(boltPaths, cameraPos, 16f,
                        Fade(paleBlue, fade * (0.72f + 0.28f * Mathf.Sin(time * 46f))));
                }
                if (light != null)
                {
                    light.Position = center + Vector3.Up * 170f;
                    light.LightEnergy = 1.15f * fade * (0.76f + 0.24f * Mathf.Sin(time * 12f));
                }
            }, sprites);
            return true;
        }

        private bool PlayIceStorm(Vector3 origin, Vector3 target)
        {
            if (!_models.ContainsKey("blizzard") || !_models.ContainsKey("ice2"))
                return false;
            Vector3 center = target;
            if (origin.DistanceSquaredTo(target) < 1f)
                center = origin;
            const float duration = 2.05f;
            Node3D root = CreateRoot("IceStormFx");
            var sprites = new List<SkillSprite>();
            var falling = new List<FallingIce>();
            var dynamicModels = new List<ModelFx>();
            for (int i = 0; i < 20; i++)
            {
                Vector3 spawn = center + new Vector3(Range(-180f, 180f), 500f + i * 30f,
                    Range(-180f, 180f));
                float scale = Range(0.2f, 0.35f);
                var model = AddModel(root, "blizzard", spawn, scale, 0f, 0f, 2.0f);
                if (model == null)
                    continue;
                model.Velocity = Vector3.Down * Range(430f, 620f);
                model.Gravity = -170f;
                model.RotationSpeed = Range(-1.4f, 1.4f);
                model.TargetScale = scale;
                model.FadeIn = 0.05f;
                model.FadeOut = 0.1f;
                falling.Add(new FallingIce(model));
            }
            var snowMist = AddParticleSystem(root, "Effect/smoke02.ozt", center + Vector3.Up * 18f,
                18, 1.35f, false, 12f, 42f, 175f, new Vector3(0f, 25f, 0f),
                new Color(0.68f, 0.84f, 1f, 0.32f), new Color(0.42f, 0.62f, 1f, 0.05f),
                66f, true, 120f);
            if (snowMist != null)
                snowMist.Emitting = true;
            var light = AddLight(root, center + Vector3.Up * 120f, new Color(0.44f, 0.72f, 1f), 1.2f, 650f);
            int impactCount = 0;
            int debrisIndex = 0;
            AddRuntime(root, duration, (time, dt) =>
            {
                foreach (var state in falling)
                {
                    if (state.Hit || !state.Model.Node.Visible)
                        continue;
                    if (state.Model.Position.Y <= center.Y + 68f)
                    {
                        state.Hit = true;
                        Vector3 hitPosition = state.Model.Position;
                        hitPosition.Y = center.Y + 78f;
                        var impact = AddModel(root, "ice2", hitPosition, 0.5f, Range(0f, Mathf.Tau),
                            0f, 0.36f);
                        if (impact != null)
                        {
                            impact.FadeIn = 0.03f;
                            impact.FadeOut = 0.5f;
                            dynamicModels.Add(impact);
                        }
                        string debrisKey = (debrisIndex++ % 4) switch
                        {
                            0 => "ice0", 1 => "ice1", 2 => "ice2s", _ => "ice3",
                        };
                        var debris = AddModel(root, debrisKey, hitPosition + Vector3.Up * 2f,
                            Range(0.18f, 0.31f), Range(0f, Mathf.Tau), 0f, 0.55f);
                        if (debris != null)
                        {
                            debris.Velocity = new Vector3(Range(-55f, 55f), Range(95f, 180f), Range(-55f, 55f));
                            debris.Gravity = -520f;
                            debris.RotationSpeed = Range(-6f, 6f);
                            debris.FadeOut = 0.5f;
                            dynamicModels.Add(debris);
                        }
                        if (impactCount++ < 12)
                        {
                            AddParticleSystem(root, "Effect/Spark03.OZJ", hitPosition, 9, 0.36f, true,
                                70f, 220f, 180f, new Vector3(0f, -340f, 0f),
                                new Color(0.78f, 0.93f, 1f, 1f), new Color(0.25f, 0.55f, 1f, 1f),
                                15f, true, 12f);
                        }
                    }
                }
                UpdateModels(dynamicModels, time, dt);
                UpdateModels(falling.ConvertAll(item => item.Model), time, dt);
                foreach (var state in falling)
                    if (state.Hit)
                        state.Model.Node.Visible = false;
                if (snowMist != null)
                    snowMist.Emitting = time < 1.25f;
                if (light != null)
                    light.LightEnergy = 1.15f * Mathf.Clamp((duration - time) / 0.45f, 0f, 1f)
                        * (0.8f + 0.2f * Mathf.Sin(time * 8f));
            }, sprites);
            return true;
        }

        private sealed class FallingIce
        {
            public FallingIce(ModelFx model) => Model = model;
            public ModelFx Model { get; }
            public bool Hit { get; set; }
        }

        // ───────────────────────────── 怒斩 / 致命一击 ─────────────────────────────

        private bool PlayRagefulBlow(Vector3 origin, Vector3 target)
        {
            if (!_models.ContainsKey("earth1") && !_models.ContainsKey("flashing"))
                return false;
            Vector3 direction = FlatDirection(origin, target);
            Vector3 impact = origin + direction * 85f;
            impact.Y = origin.Y;
            const float impactTime = 0.18f;
            Node3D root = CreateRoot("RagefulBlowFx");
            var sprites = new List<SkillSprite>();
            var models = new List<ModelFx>();
            Color orange = new(1f, 0.68f, 0.34f, 1f);
            Color red = new(1f, 0.24f, 0.05f, 1f);

            var wave = AddModel(root, "flashing", origin + Vector3.Up * 62f, 0.52f, 0f, 0f, 0.32f);
            if (wave != null)
            {
                wave.Velocity = direction * 155f + Vector3.Up * 20f;
                wave.Gravity = -70f;
                wave.TargetScale = 1.6f;
                wave.FadeOut = 0.65f;
                models.Add(wave);
            }

            Vector3 quakeBurst = impact + Vector3.Up * 70f;
            foreach (var (key, scale, offset) in new[]
                     {
                         ("earth1", 1.5f, Vector3.Zero),
                         ("earth2", 1.5f, Vector3.Zero),
                         ("earth3", 1.5f, Vector3.Up * -24f),
                     })
            {
                var quake = AddModel(root, key, quakeBurst + offset, scale, Range(0f, Mathf.Tau),
                    impactTime, 0.7f, 0f, false);
                if (quake != null)
                {
                    quake.FadeIn = 0.05f;
                    quake.FadeOut = 0.44f;
                    models.Add(quake);
                }
            }
            for (int i = 0; i < 8; i++)
            {
                bool secondColumn = i >= 4;
                Vector3 pos = impact + (secondColumn ? sideForRage(direction) * Range(24f, 55f) : Vector3.Zero)
                    + Vector3.Up * (96f - (i % 4) * 42f);
                var tail = AddModel(root, "tail", pos, 1f, Mathf.Pi * 0.25f,
                    impactTime + 0.11f, 0.3f, 0f, false);
                if (tail != null)
                {
                    tail.FadeIn = 0.05f;
                    tail.FadeOut = 0.5f;
                    models.Add(tail);
                }
            }
            for (int i = 0; i < 10; i++)
            {
                float angle = i / 10f * Mathf.Tau + Range(-0.2f, 0.2f);
                float radius = Range(100f, 250f);
                Vector3 pos = impact + new Vector3(Mathf.Cos(angle) * radius, 4f, Mathf.Sin(angle) * radius);
                string key = i % 2 == 0 ? "earth4" : "earth5";
                var burst = AddModel(root, key, pos, Range(0.45f, 0.9f), Range(0f, Mathf.Tau),
                    impactTime + 0.02f, 0.68f, 0f, false);
                if (burst != null)
                {
                    burst.FadeIn = 0.08f;
                    burst.FadeOut = 0.48f;
                    models.Add(burst);
                }
            }
            for (int i = 0; i < 16; i++)
            {
                float angle = i * 1.37f + Range(-0.2f, 0.2f);
                float radius = Range(70f, 180f);
                Vector3 pos = impact + new Vector3(Mathf.Cos(angle) * radius, 5f, Mathf.Sin(angle) * radius);
                string key = i % 2 == 0 ? "earth7" : "earth8";
                var burst = AddModel(root, key, pos, Range(0.8f, 1.1f), Range(0f, Mathf.Tau),
                    impactTime + 0.32f, 0.7f, 0f, false);
                if (burst != null)
                {
                    burst.FadeIn = 0.06f;
                    burst.FadeOut = 0.48f;
                    models.Add(burst);
                }
            }

            var explosionA = _explosionFrames.Length > 0
                ? AddSprite(root, sprites, _explosionFrames[0], quakeBurst, 390f, 390f, Colors.White, true, 0f)
                : null;
            var explosionB = _explosionFrames.Length > 0
                ? AddSprite(root, sprites, _explosionFrames[0], quakeBurst + direction * 28f,
                    350f, 350f, Colors.White, true, 0f)
                : null;
            if (explosionA != null) explosionA.Visible = false;
            if (explosionB != null) explosionB.Visible = false;
            var impactGlow = AddSprite(root, sprites, "Effect/Flare.OZJ", quakeBurst,
                520f, 520f, new Color(1f, 0.46f, 0.16f, 0.7f));
            if (impactGlow != null) impactGlow.Visible = false;
            var light = AddLight(root, quakeBurst, new Color(1f, 0.56f, 0.22f), 0f, 650f);
            bool impactTriggered = false;
            AddRuntime(root, 1.25f, (time, dt) =>
            {
                UpdateModels(models, time, dt);
                if (time < impactTime)
                    return;
                if (!impactTriggered)
                {
                    impactTriggered = true;
                    if (explosionA != null) explosionA.Visible = true;
                    if (explosionB != null) explosionB.Visible = true;
                    if (impactGlow != null) impactGlow.Visible = true;
                    AddParticleSystem(root, "Effect/Spark01.OZJ", quakeBurst, 34, 0.55f, true,
                        150f, 430f, 180f, new Vector3(0f, -380f, 0f), orange, red, 30f, true, 24f);
                    AddParticleSystem(root, "Effect/Spark02.OZJ", quakeBurst, 58, 0.85f, true,
                        90f, 320f, 165f, new Vector3(0f, -520f, 0f), orange, red, 17f, true, 42f);
                }
                float age = time - impactTime;
                float explosionT = Mathf.Clamp(age / 0.36f, 0f, 1f);
                int frame = Mathf.Clamp(Mathf.FloorToInt(explosionT * 9f), 0, 9);
                float expAlpha = Mathf.Clamp(1f - explosionT, 0f, 1f);
                if (explosionA != null)
                {
                    explosionA.Visible = age < 0.42f;
                    explosionA.SetTexture(_explosionFrames[frame]);
                    explosionA.Roll = age * 0.8f;
                    explosionA.SetSize(360f + 110f * explosionT, 360f + 110f * explosionT);
                    explosionA.SetBrightness(1.2f, expAlpha);
                }
                if (explosionB != null)
                {
                    explosionB.Visible = age < 0.42f;
                    explosionB.SetTexture(_explosionFrames[frame]);
                    explosionB.Roll = -age * 0.7f;
                    explosionB.SetSize(320f + 100f * explosionT, 320f + 100f * explosionT);
                    explosionB.SetBrightness(1.1f, expAlpha * 0.8f);
                }
                if (impactGlow != null)
                {
                    float glowAlpha = Mathf.Clamp(age / 0.06f, 0f, 1f)
                        * Mathf.Clamp((0.82f - age) / 0.45f, 0f, 1f);
                    impactGlow.Roll = age * 1.8f;
                    impactGlow.SetSize(420f + 260f * Mathf.Clamp(age / 0.38f, 0f, 1f), 420f + 260f * Mathf.Clamp(age / 0.38f, 0f, 1f));
                    impactGlow.SetBrightness(1f, glowAlpha * 0.72f);
                }
                if (light != null)
                {
                    float pulse = 0.76f + 0.24f * Mathf.Sin(time * 14f);
                    light.LightEnergy = 2.7f * Mathf.Clamp((1.15f - time) / 0.42f, 0f, 1f) * pulse;
                }
            }, sprites);
            return true;
        }

        private static Vector3 sideForRage(Vector3 direction)
        {
            Vector3 side = direction.Cross(Vector3.Up);
            return side.LengthSquared() > 0.01f ? side.Normalized() : Vector3.Right;
        }

        private bool PlayDeathStab(Vector3 origin, Vector3 target)
        {
            if (!_models.ContainsKey("ridingSpear") || Texture("Effect/JointThunder01.OZJ") == null)
                return false;
            Vector3 direction = FlatDirection(origin, target);
            if (origin.DistanceSquaredTo(target) < 16f)
                target = origin + direction * 280f;
            Vector3 handTip = origin + direction * 300f + Vector3.Up * 120f;
            Vector3 side = sideForRage(direction);
            float heading = Mathf.Atan2(direction.X, direction.Z);
            const float impactTime = 0.2f;
            Node3D root = CreateRoot("DeathStabFx");
            var sprites = new List<SkillSprite>();
            var models = new List<ModelFx>();
            Color iceBlue = new(0.58f, 0.82f, 1f, 1f);
            Color pale = new(0.92f, 0.98f, 1f, 1f);

            for (int i = 0; i < 8; i++)
            {
                Vector3 start = origin - direction * Range(480f, 650f)
                    + side * Range(-300f, 300f) + Vector3.Up * Range(50f, 180f);
                var spear = AddModel(root, "ridingSpear", start, Range(0.85f, 1.15f), heading,
                    0f, 0.19f);
                if (spear == null)
                    continue;
                spear.Velocity = (handTip - start) / 0.17f;
                spear.FadeIn = 0.04f;
                spear.FadeOut = 0.22f;
                models.Add(spear);
            }
            for (int i = 0; i < 6; i++)
            {
                Vector3 pos = origin + direction * (105f + i * 28f) + Vector3.Up * 120f;
                var spike = AddModel(root, "ridingSpear", pos, 1.2f, heading,
                    0.14f + i * 0.035f, 0.22f, 0f, false);
                if (spike == null)
                    continue;
                spike.Velocity = direction * 170f;
                spike.RotationSpeed = 2.2f;
                spike.FadeIn = 0.08f;
                spike.FadeOut = 0.38f;
                models.Add(spike);
            }

            var chargeGlow = AddSprite(root, sprites, "Effect/Flare.OZJ", handTip,
                150f, 150f, new Color(0.42f, 0.68f, 1f, 0.74f));
            var targetCore = AddSprite(root, sprites, "Effect/flare01.OZJ", target + Vector3.Up * 82f,
                175f, 175f, pale);
            var targetHalo = AddSprite(root, sprites, "Effect/Flare.OZJ", target + Vector3.Up * 82f,
                290f, 290f, new Color(0.42f, 0.68f, 1f, 0.74f));
            if (targetCore != null) targetCore.Visible = false;
            if (targetHalo != null) targetHalo.Visible = false;
            var ribbon = new LightningRibbon(root, Texture("Effect/JointThunder01.OZJ"), iceBlue);
            Vector3[][] boltPaths = null;
            float nextReshape = -1f;
            var light = AddLight(root, handTip, new Color(0.5f, 0.74f, 1f), 1.2f, 480f);
            bool impactTriggered = false;
            AddRuntime(root, 0.86f, (time, dt) =>
            {
                UpdateModels(models, time, dt);
                if (time < impactTime)
                {
                    float charge = Mathf.Clamp(time / impactTime, 0f, 1f);
                    if (chargeGlow != null)
                    {
                        float size = Mathf.Lerp(90f, 200f, charge) * (0.9f + 0.1f * Mathf.Sin(time * 28f));
                        chargeGlow.SetSize(size, size);
                        chargeGlow.Roll = time * 4f;
                        chargeGlow.SetBrightness(1.2f, 0.5f + charge * 0.45f);
                    }
                    if (light != null)
                    {
                        light.Position = handTip;
                        light.LightEnergy = 0.8f + charge * 0.7f;
                    }
                    return;
                }

                if (chargeGlow != null) chargeGlow.Visible = false;
                if (!impactTriggered)
                {
                    impactTriggered = true;
                    if (targetCore != null) targetCore.Visible = true;
                    if (targetHalo != null) targetHalo.Visible = true;
                    AddParticleSystem(root, "Effect/Spark03.OZJ", target + Vector3.Up * 82f, 38, 0.45f, true,
                        150f, 390f, 180f, new Vector3(0f, -230f, 0f), pale, iceBlue, 17f, true, 22f);
                }
                float age = time - impactTime;
                if (age >= nextReshape)
                {
                    nextReshape = age + Range(0.055f, 0.085f);
                    var paths = new List<Vector3[]>();
                    for (int i = 0; i < 7; i++)
                    {
                        Vector3 from = target + new Vector3(Range(-38f, 38f), Range(20f, 150f), Range(-38f, 38f));
                        Vector3 to = target + new Vector3(Range(-42f, 42f), Range(20f, 150f), Range(-42f, 42f));
                        paths.Add(BuildBoltPath(from, to, 4, 28f));
                    }
                    boltPaths = paths.ToArray();
                }
                float fade = Mathf.Clamp((0.86f - time) / 0.34f, 0f, 1f);
                if (ribbon != null && boltPaths != null)
                {
                    Vector3 cameraPos = _camera?.GlobalPosition ?? target + Vector3.Up * 1000f;
                    ribbon.Rebuild(boltPaths, cameraPos, 15f,
                        Fade(pale, fade * (0.72f + 0.28f * Mathf.Sin(time * 52f))));
                }
                if (targetCore != null)
                {
                    float size = Mathf.Lerp(165f, 310f, Mathf.Clamp(age / 0.3f, 0f, 1f));
                    targetCore.SetSize(size, size);
                    targetCore.Roll = age * 5f;
                    targetCore.SetBrightness(1.2f, fade);
                }
                if (targetHalo != null)
                {
                    float size = Mathf.Lerp(260f, 470f, Mathf.Clamp(age / 0.38f, 0f, 1f));
                    targetHalo.SetSize(size, size);
                    targetHalo.Roll = -age * 2.4f;
                    targetHalo.SetBrightness(1f, fade * 0.7f);
                }
                if (light != null)
                {
                    light.Position = target + Vector3.Up * 82f;
                    light.LightEnergy = 1.65f * fade * (0.82f + 0.18f * Mathf.Sin(time * 28f));
                }
            }, sprites);
            return true;
        }

        private static Vector3 FlatDirection(Vector3 from, Vector3 to)
        {
            var direction = to - from;
            direction.Y = 0f;
            return direction.LengthSquared() > 1f ? direction.Normalized() : Vector3.Forward;
        }

        private static Color Fade(Color color, float alpha)
        {
            return new Color(color.R, color.G, color.B, color.A * Mathf.Clamp(alpha, 0f, 1f));
        }

        private static float EaseOut(float t)
        {
            t = Mathf.Clamp(t, 0f, 1f);
            return 1f - (1f - t) * (1f - t);
        }

        private float Range(float min, float max)
        {
            return min + (float)_random.NextDouble() * (max - min);
        }

        /// <summary>把多条折线构造成面向摄像机的加法混合光带，用于闪电技能。</summary>
        private sealed class LightningRibbon
        {
            private readonly MeshInstance3D _node;
            private readonly StandardMaterial3D _material;

            public LightningRibbon(Node3D root, Texture2D texture, Color color)
            {
                _material = new StandardMaterial3D
                {
                    AlbedoTexture = texture,
                    AlbedoColor = color,
                    Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                    BlendMode = BaseMaterial3D.BlendModeEnum.Add,
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                    CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                    TextureFilter = BaseMaterial3D.TextureFilterEnum.Linear,
                };
                _node = new MeshInstance3D
                {
                    Name = "SkillLightningRibbon",
                    CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
                };
                root.AddChild(_node);
            }

            public void Rebuild(IReadOnlyList<Vector3[]> paths, Vector3 cameraPosition,
                float width, Color color)
            {
                _material.AlbedoColor = color;
                var vertices = new List<Vector3>(paths.Count * 36);
                var normals = new List<Vector3>(paths.Count * 36);
                var uvs = new List<Vector2>(paths.Count * 36);
                float halfWidth = width * 0.5f;

                foreach (Vector3[] path in paths)
                {
                    for (int i = 0; i + 1 < path.Length; i++)
                    {
                        Vector3 p0 = path[i];
                        Vector3 p1 = path[i + 1];
                        Vector3 segment = p1 - p0;
                        if (segment.LengthSquared() < 0.01f)
                            continue;
                        Vector3 middle = (p0 + p1) * 0.5f;
                        Vector3 toCamera = cameraPosition - middle;
                        if (toCamera.LengthSquared() < 0.01f)
                            toCamera = Vector3.Back;
                        toCamera = toCamera.Normalized();
                        Vector3 side = segment.Normalized().Cross(toCamera);
                        side = side.LengthSquared() > 0.001f
                            ? side.Normalized() * halfWidth
                            : Vector3.Right * halfWidth;
                        Vector3 a = p0 - side;
                        Vector3 b = p0 + side;
                        Vector3 c = p1 + side;
                        Vector3 d = p1 - side;

                        vertices.Add(a); vertices.Add(b); vertices.Add(c);
                        vertices.Add(a); vertices.Add(c); vertices.Add(d);
                        for (int n = 0; n < 6; n++)
                            normals.Add(toCamera);
                        uvs.Add(new Vector2(0f, 1f)); uvs.Add(new Vector2(0f, 0f));
                        uvs.Add(new Vector2(1f, 0f)); uvs.Add(new Vector2(0f, 1f));
                        uvs.Add(new Vector2(1f, 0f)); uvs.Add(new Vector2(1f, 1f));
                    }
                }

                if (vertices.Count == 0)
                {
                    _node.Mesh = null;
                    return;
                }
                using var surface = new Godot.Collections.Array();
                surface.Resize((int)Mesh.ArrayType.Max);
                surface[(int)Mesh.ArrayType.Vertex] = vertices.ToArray();
                surface[(int)Mesh.ArrayType.Normal] = normals.ToArray();
                surface[(int)Mesh.ArrayType.TexUV] = uvs.ToArray();
                var mesh = new ArrayMesh();
                mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surface);
                mesh.SurfaceSetMaterial(0, _material);
                _node.Mesh = mesh;
            }
        }

        /// <summary>连续带状拖尾：沿路径渐变宽度和 UV，用于邪灵等原版长条特效贴图。</summary>
        private sealed class TrailRibbon
        {
            private readonly MeshInstance3D _node;
            private readonly StandardMaterial3D _material;

            public TrailRibbon(Node3D root, Texture2D texture, Color color)
            {
                _material = new StandardMaterial3D
                {
                    AlbedoTexture = texture,
                    AlbedoColor = color,
                    Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                    BlendMode = BaseMaterial3D.BlendModeEnum.Add,
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                    CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                    TextureFilter = BaseMaterial3D.TextureFilterEnum.Linear,
                };
                _node = new MeshInstance3D
                {
                    Name = "SkillTrailRibbon",
                    CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
                };
                root.AddChild(_node);
            }

            public void Rebuild(Vector3[] points, Vector3 cameraPosition, float startWidth, float endWidth,
                Color color)
            {
                _material.AlbedoColor = color;
                if (points == null || points.Length < 2)
                {
                    _node.Mesh = null;
                    return;
                }
                int segments = points.Length - 1;
                var vertices = new List<Vector3>(segments * 6);
                var normals = new List<Vector3>(segments * 6);
                var uvs = new List<Vector2>(segments * 6);
                for (int i = 0; i < segments; i++)
                {
                    Vector3 p0 = points[i];
                    Vector3 p1 = points[i + 1];
                    Vector3 tangent = p1 - p0;
                    if (tangent.LengthSquared() < 0.01f)
                        continue;
                    Vector3 middle = (p0 + p1) * 0.5f;
                    Vector3 toCamera = cameraPosition - middle;
                    toCamera = toCamera.LengthSquared() > 0.01f ? toCamera.Normalized() : Vector3.Back;
                    Vector3 sideDirection = tangent.Normalized().Cross(toCamera);
                    sideDirection = sideDirection.LengthSquared() > 0.001f ? sideDirection.Normalized() : Vector3.Right;
                    float t0 = i / (float)segments;
                    float t1 = (i + 1) / (float)segments;
                    Vector3 side0 = sideDirection * (Mathf.Lerp(startWidth, endWidth, t0) * 0.5f);
                    Vector3 side1 = sideDirection * (Mathf.Lerp(startWidth, endWidth, t1) * 0.5f);
                    Vector3 a = p0 - side0;
                    Vector3 b = p0 + side0;
                    Vector3 c = p1 + side1;
                    Vector3 d = p1 - side1;
                    vertices.Add(a); vertices.Add(b); vertices.Add(c);
                    vertices.Add(a); vertices.Add(c); vertices.Add(d);
                    for (int n = 0; n < 6; n++)
                        normals.Add(toCamera);
                    uvs.Add(new Vector2(t0, 0f)); uvs.Add(new Vector2(t0, 1f)); uvs.Add(new Vector2(t1, 1f));
                    uvs.Add(new Vector2(t0, 0f)); uvs.Add(new Vector2(t1, 1f)); uvs.Add(new Vector2(t1, 0f));
                }
                if (vertices.Count == 0)
                {
                    _node.Mesh = null;
                    return;
                }
                using var surface = new Godot.Collections.Array();
                surface.Resize((int)Mesh.ArrayType.Max);
                surface[(int)Mesh.ArrayType.Vertex] = vertices.ToArray();
                surface[(int)Mesh.ArrayType.Normal] = normals.ToArray();
                surface[(int)Mesh.ArrayType.TexUV] = uvs.ToArray();
                var mesh = new ArrayMesh();
                mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surface);
                mesh.SurfaceSetMaterial(0, _material);
                _node.Mesh = mesh;
            }
        }

        private sealed class EffectRuntime
        {
            public EffectRuntime(Node3D root, float duration, Action<float, float> update)
            {
                Root = root;
                Duration = duration;
                Update = update;
            }

            public Node3D Root { get; }
            public float Duration { get; }
            public Action<float, float> Update { get; }
            public float Age { get; set; }
            public List<SkillSprite> Sprites { get; } = new();
        }

        private sealed class ModelFx
        {
            public ModelFx(MeshInstance3D node, BakedBmdEffect asset)
            {
                Node = node;
                Asset = asset;
            }

            public MeshInstance3D Node { get; }
            public BakedBmdEffect Asset { get; }
            public Vector3 Position { get; set; }
            public Vector3 Velocity { get; set; }
            public float Gravity { get; set; }
            public float CurrentScale { get; set; } = 1f;
            public float TargetScale { get; set; } = 1f;
            public float RotationY { get; set; }
            public float RotationSpeed { get; set; }
            public float StartAge { get; set; }
            public float Lifetime { get; set; } = 0.6f;
            public float FramesPerSecond { get; set; }
            public float FadeIn { get; set; } = 0.08f;
            public float FadeOut { get; set; } = 0.35f;
        }
    }
}
