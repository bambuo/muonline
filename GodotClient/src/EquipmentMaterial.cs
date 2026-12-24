using System.Collections.Generic;
using Godot;

namespace MuGodotClient
{
    /// <summary>装备材质流光参数：等级 +7/+9/+10、卓越、古代（可选完整远古套）。</summary>
    internal readonly record struct ItemMaterialOptions(int Level, bool Excellent, bool Ancient, bool FullAncientSet = false)
    {
        public bool IsActive => Level >= 7 || Excellent || Ancient;

        public static ItemMaterialOptions None => new(0, false, false);
    }

    /// <summary>
    /// Godot 版 ItemMaterial 着色器。移植自 Client.Main/MGContent/ItemMaterial.fx：
    /// +7/+9/+10 金色残影、卓越装备彩虹流光与边缘光、古代装备蓝色扫光。
    /// 着色器使用 Godot 自带 PBR 光照，效果叠加在 EMISSION 上。
    /// </summary>
    internal static class EquipmentMaterial
    {
        private static readonly Dictionary<(Texture2D Texture, int Level, bool Excellent, bool Ancient, bool Full), ShaderMaterial> Cache = new();
        private static Shader _shader;

        private const string ShaderCode = """
shader_type spatial;
render_mode blend_mix, depth_draw_opaque, cull_disabled, diffuse_burley, specular_schlick_ggx;

uniform sampler2D albedo_texture : source_color, filter_linear, repeat_enable;
uniform float item_level : hint_range(0.0, 15.0) = 0.0;
uniform bool is_excellent = false;
uniform bool is_ancient = false;
uniform bool full_ancient_set = false;

vec3 custom_spectrum(float phase, float blue_scale) {
    phase = fract(phase) * 3.0;
    if (phase < 1.0) {
        return mix(vec3(0.0, 0.3, 1.0) * vec3(1.0, 1.0, blue_scale), vec3(1.0, 0.5, 0.0), fract(phase));
    }
    if (phase < 2.0) {
        return mix(vec3(1.0, 0.5, 0.0), vec3(0.6, 0.0, 0.8), fract(phase));
    }
    return mix(vec3(0.6, 0.0, 0.8), vec3(0.0, 0.3, 1.0) * vec3(1.0, 1.0, blue_scale), fract(phase));
}

vec3 sample_rgb(vec2 uv) {
    return texture(albedo_texture, uv).rgb;
}

void fragment() {
    vec4 base = texture(albedo_texture, UV);
    if (base.a < 0.1) {
        discard;
    }

    vec3 tex = base.rgb;
    float level = item_level;
    float t = TIME;
    float excellent_enabled = is_excellent ? 1.0 : 0.0;
    float ancient_enabled = is_ancient ? 1.0 : 0.0;
    float ancient_set_boost = full_ancient_set ? 1.25 : 1.0;

    // +7/+9/+10 base brightness and golden ghosting.
    vec3 glow_color = vec3(0.6, 0.5, 0.0);
    float brightness = 1.0;
    float ghost_intensity = 0.0;
    if (level >= 10.0) {
        brightness = 1.18 + (level - 10.0) * 0.02;
        ghost_intensity = 0.85 + level / 60.0;
    } else if (level >= 9.0) {
        brightness = 1.16 + (level - 9.0) * 0.02;
        ghost_intensity = 0.72;
    } else if (level >= 7.0) {
        brightness = 1.08 + (level - 7.0) * 0.03;
        ghost_intensity = 0.35;
    }

    float subtle_pulse = (1.0 + sin(t * 0.8)) * 0.03 + 0.97;
    float shimmer = (1.0 + sin(t * 8.0 + NORMAL.x * 12.0)) * 0.15 + 0.85;

    vec3 albedo = tex * brightness;
    vec3 emission = vec3(0.0);

    if (level >= 7.0) {
        vec2 g1 = vec2(sin(t * 0.8), cos(t * 0.7)) * 0.035 * ghost_intensity;
        vec2 g2 = vec2(sin(t * 1.0 + 2.1), cos(t * 0.9 + 1.8)) * 0.025 * ghost_intensity;
        vec2 g3 = vec2(sin(t * 1.2 + 4.2), cos(t * 1.1 + 3.7)) * 0.02 * ghost_intensity;
        vec2 g4 = vec2(sin(t * 0.6 + 1.1), cos(t * 1.3 + 2.3)) * 0.015 * ghost_intensity;
        albedo = tex * mix(vec3(1.0), glow_color * 1.8, 0.28) * brightness * subtle_pulse;
        float ghost_scale = ghost_intensity * 0.20;
        emission += sample_rgb(UV + g1) * glow_color * (0.8 * ghost_scale) * shimmer;
        emission += sample_rgb(UV + g2) * glow_color * (0.6 * ghost_scale) * shimmer;
        emission += sample_rgb(UV + g3) * glow_color * (0.5 * ghost_scale) * shimmer;
        emission += sample_rgb(UV + g4) * glow_color * (0.4 * ghost_scale) * shimmer;
    }

    if (level >= 10.0) {
        float extra_glow = (level - 9.0) * 0.1;
        float glow_pulse = (1.0 + sin(t)) * 0.03 + 0.2;
        emission += glow_color * glow_pulse * extra_glow * 0.22;
    }

    // Ancient: fast blue sweep with pause and a subtle persistent blue glow.
    if (ancient_enabled > 0.0) {
        float cycle_speed = 0.1;
        float cycle_progress = fract(t * cycle_speed);
        float sweep_progress = clamp(cycle_progress / 0.15, 0.0, 1.0);
        float dist_from_beam = abs(UV.x - sweep_progress);
        float beam_intensity = pow(max(0.0, 1.0 - clamp(dist_from_beam / 0.15, 0.0, 1.0)), 2.0) * 3.0;
        beam_intensity *= 1.0 - smoothstep(0.85, 1.0, sweep_progress);
        float wave2 = sin(t * 3.0 + UV.y * 6.0) * 0.3 + 0.7;
        float combined_wave = beam_intensity * wave2;
        float level_boost = (level >= 9.0) ? 2.0 : 1.0;
        vec3 ancient_color = vec3(0.3, 0.5, 1.0);
        vec2 a1 = vec2(sin(t * 0.5), cos(t * 0.4)) * 0.02;
        vec2 a2 = vec2(sin(t * 0.7 + 1.0), cos(t * 0.6 + 1.5)) * 0.015;
        emission += sample_rgb(UV + a1) * ancient_color * combined_wave * 1.5 * level_boost * ancient_set_boost * 0.10;
        emission += sample_rgb(UV + a2) * ancient_color * combined_wave * 1.1 * level_boost * ancient_set_boost * 0.10;
        float base_glow = sin(t * 0.8) * 0.08 + 0.15;
        float base_intensity = (level >= 9.0) ? 0.5 : 0.25;
        emission += albedo * ancient_color * base_glow * base_intensity * ancient_set_boost * 0.35;
    }

    // Excellent: colour-cycling rim light, rainbow ghost layers and diagonal beams.
    if (excellent_enabled > 0.0) {
        vec3 view_dir = normalize(VIEW);
        vec3 normal = normalize(NORMAL);
        float fresnel = 1.0 - clamp(dot(view_dir, normal), 0.0, 1.0);
        fresnel = pow(fresnel, 2.5);

        float hue_base = fract(t * 0.15);
        float hue_spatial = UV.x * 0.3 + UV.y * 0.2;
        float hue_normal = (normal.x + normal.y) * 0.1;
        float blue_scale = (level >= 7.0) ? 0.01 : 1.0;
        float ex_scale = 1.8;

        vec3 rainbow1 = custom_spectrum(hue_base + hue_spatial, blue_scale);
        vec3 rainbow2 = custom_spectrum(hue_base + hue_spatial + 0.33, blue_scale);
        vec3 rainbow3 = custom_spectrum(hue_base + hue_spatial + 0.66, blue_scale);
        vec3 rainbow4 = custom_spectrum(hue_base + hue_normal + 0.5, blue_scale);

        float beam1 = pow(sin((UV.x + UV.y * 0.5) * 6.0 - t * 1.5) * 0.5 + 0.5, 8.0);
        float beam2 = pow(sin((UV.x * 0.7 - UV.y * 0.3) * 8.0 + t * 1.2) * 0.5 + 0.5, 10.0);
        float beam3 = pow(sin((UV.y + UV.x * 0.3) * 5.0 - t * 0.9) * 0.5 + 0.5, 6.0);
        float combined_beams = beam1 * 0.7 + beam2 * 0.5 + beam3 * 0.4;

        float pulse1 = sin(t * 1.2) * 0.5 + 0.5;
        float pulse2 = sin(t * 0.8 + 1.5) * 0.5 + 0.5;
        float pulse3 = sin(t * 1.5 + 3.0) * 0.5 + 0.5;
        float combined_pulse = (pulse1 + pulse2 + pulse3) / 3.0;

        float color_wave1 = sin(t * 0.6 + UV.x * 4.0) * 0.5 + 0.5;
        float color_wave2 = sin(t * 0.5 + UV.y * 3.0 + 1.0) * 0.5 + 0.5;
        vec3 wave_color = rainbow1 * color_wave1 + rainbow2 * color_wave2 + rainbow3 * (1.0 - color_wave1 * color_wave2);
        wave_color = normalize(wave_color) * length(wave_color) * 0.4;

        float ghost_base = (0.2 * combined_pulse + 0.1) * 0.14;
        vec2 e1 = vec2(sin(t * 0.6), cos(t * 0.5)) * 0.03;
        vec2 e2 = vec2(sin(t * 0.8 + 1.2), cos(t * 0.7 + 1.8)) * 0.025;
        vec2 e3 = vec2(sin(t * 1.0 + 2.4), cos(t * 0.9 + 2.6)) * 0.02;
        vec2 e4 = vec2(sin(t * 0.5 + 3.6), cos(t * 1.1 + 3.2)) * 0.015;
        vec2 e5 = vec2(sin(t * 0.7 + 4.8), cos(t * 0.6 + 4.4)) * 0.035;
        vec2 e6 = vec2(sin(t * 0.9 + 6.0), cos(t * 0.8 + 5.5)) * 0.028;

        emission += sample_rgb(UV + e1) * rainbow1 * ghost_base * ex_scale;
        emission += sample_rgb(UV + e2) * rainbow2 * ghost_base * 0.9 * ex_scale;
        emission += sample_rgb(UV + e3) * rainbow3 * ghost_base * 0.8 * ex_scale;
        emission += sample_rgb(UV + e4) * rainbow4 * ghost_base * 0.7 * ex_scale;
        emission += sample_rgb(UV + e5) * wave_color * ghost_base * 0.6 * ex_scale;
        emission += sample_rgb(UV + e6) * rainbow1 * ghost_base * 0.5 * ex_scale;

        vec3 beam_color = mix(rainbow1, rainbow2, sin(t * 0.4) * 0.5 + 0.5);
        vec3 rim_color = mix(rainbow3, rainbow4, fresnel);
        emission += beam_color * combined_beams * 0.032;
        emission += rim_color * fresnel * 0.18;
        emission += albedo * wave_color * 0.02;
        albedo *= mix(1.0, 1.12, excellent_enabled);
    }

    ALBEDO = albedo;
    EMISSION = emission;
    ROUGHNESS = 0.82;
    METALLIC = 0.0;
}
""";

        public static ShaderMaterial Get(Texture2D texture, ItemMaterialOptions options)
        {
            if (texture == null)
                return null;
            var key = (texture, options.Level, options.Excellent, options.Ancient, options.FullAncientSet);
            if (Cache.TryGetValue(key, out ShaderMaterial cached) && GodotObject.IsInstanceValid(cached))
                return cached;

            _shader ??= new Shader { Code = ShaderCode };
            var material = new ShaderMaterial { Shader = _shader };
            material.SetShaderParameter("albedo_texture", texture);
            material.SetShaderParameter("item_level", (float)options.Level);
            material.SetShaderParameter("is_excellent", options.Excellent);
            material.SetShaderParameter("is_ancient", options.Ancient);
            material.SetShaderParameter("full_ancient_set", options.FullAncientSet);
            Cache[key] = material;
            return material;
        }
    }
}

