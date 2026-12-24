// GodotClient/src/UI/SkillWindow.cs
// MU-style skill window: dark panel with the gold trim listing the character's
// skills with level. Clicking a row assigns it to the first quick-slot — the
// real binding flow (drag to the HUD quick bar) is a placeholder for a later
// increment. Names come from SkillDatabase when the data is available, with
// a built-in fallback table for the classic knight skills.

using System;
using System.Collections.Generic;
using Godot;

namespace MuGodotClient.UI
{
    public partial class SkillWindow : PanelContainer
    {
        /// <summary>Raised when the player picks a skill for the quick bar.</summary>
        public event Action<Net.GameSession.SkillListEntry>? QuickSkillPicked;

        private VBoxContainer _list;

        public override void _Ready()
        {
            // Left of the inventory window, vertically centered. Wide enough
            // for full skill captions ("Twisting Slash 螺旋斩 · Lv 0").
            SetAnchorsAndOffsetsPreset(LayoutPreset.CenterRight);
            OffsetLeft = -610;
            OffsetRight = -320;
            OffsetTop = -240;
            OffsetBottom = 180;
            AddThemeStyleboxOverride("panel", MuTheme.PanelStyle(6));

            var box = new VBoxContainer();
            box.AddThemeConstantOverride("separation", 6);
            AddChild(box);

            var title = new Label { Text = "技能 · SKILLS" };
            title.AddThemeFontSizeOverride("font_size", 15);
            title.AddThemeColorOverride("font_color", MuTheme.Gold);
            box.AddChild(title);

            var scroll = new ScrollContainer
            {
                SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            };
            box.AddChild(scroll);

            _list = new VBoxContainer();
            _list.AddThemeConstantOverride("separation", 3);
            _list.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            scroll.AddChild(_list);
        }

        /// <summary>Rebuilds the list from decoded wire entries.</summary>
        public void SetSkills(IReadOnlyList<Net.GameSession.SkillListEntry> entries)
        {
            foreach (var child in _list.GetChildren())
                child.QueueFree();

            foreach (var entry in entries)
            {
                var name = SkillDisplayName(entry.SkillNumber);

                var row = new Button
                {
                    Text = $"{name}  ·  Lv {entry.Level}",
                    Alignment = HorizontalAlignment.Left,
                };
                var icon = SkillIconAtlas.GetIcon(entry.SkillNumber);
                if (icon != null)
                {
                    row.Icon = icon;
                    row.ExpandIcon = true;
                    row.IconAlignment = HorizontalAlignment.Left;
                    row.CustomMinimumSize = new Vector2(0, 40);
                }
                MuTheme.StyleButton(row);
                row.Pressed += () => QuickSkillPicked?.Invoke(entry);
                _list.AddChild(row);
            }
        }

        internal static string SkillDisplayName(byte number)
        {
            string fallback = FallbackName(number);
            if (!fallback.StartsWith("技能 #"))
                return fallback;
            string name = Client.Main.Core.Utilities.SkillDatabase.GetSkillName(number);
            return name.StartsWith("Unknown") || name.Contains('\uFFFD') ? fallback : name;
        }

        // 数据包缺少可解析的 Local/skill.bmd 时，用 Season 6 原始技能编号兜底。
        private static string FallbackName(byte number) => number switch
        {
            0 => "Attack 普通攻击",
            1 => "Poison 毒咒",
            2 => "Meteorite 陨石术",
            3 => "Lightning 闪电",
            4 => "Fire Ball 火球术",
            5 => "Flame 火焰术",
            6 => "Teleport 瞬间移动",
            7 => "Ice 冰封术",
            8 => "Twister 龙卷风",
            9 => "Evil Spirit 邪灵",
            10 => "Hellfire 地狱火",
            11 => "Power Wave 能量波",
            12 => "Aqua Beam 水波术",
            13 => "Cometfall 流星雨",
            14 => "Inferno 地狱火环",
            15 => "Teleport Ally 队友传送",
            16 => "Soul Barrier 魔法盾",
            17 => "Energy Ball 能量球",
            18 => "Defense 防御",
            19 => "Falling Slash 落斩",
            20 => "Lunge 突刺",
            21 => "Uppercut 上挑",
            22 => "Cyclone 旋风斩",
            23 => "Slash 重斩",
            24 => "Triple Shot 三连射",
            26 => "Heal 治疗",
            27 => "Greater Defense 强化防御",
            28 => "Greater Damage 强化伤害",
            30 => "Summon Goblin 召唤哥布林",
            31 => "Summon Stone Golem 召唤石巨人",
            32 => "Summon Assassin 召唤暗杀者",
            33 => "Summon Elite Yeti 召唤雪人王",
            34 => "Summon Dark Knight 召唤黑暗骑士",
            35 => "Summon Bali 召唤巴里",
            36 => "Summon Soldier 召唤士兵",
            38 => "Decay 腐蚀",
            39 => "Ice Storm 暴风雪",
            40 => "Nova 新星",
            41 => "Twisting Slash 螺旋斩",
            42 => "Rageful Blow 怒斩",
            43 => "Death Stab 致命一击",
            44 => "Crescent Moon Slash 月牙斩",
            45 => "Lance 长矛突刺",
            46 => "Starfall 星落",
            47 => "Impale 穿刺",
            48 => "Swell Life 生命增强",
            49 => "Fire Breath 火龙吐息",
            51 => "Ice Arrow 冰箭",
            52 => "Penetration 穿透箭",
            55 => "Fire Slash 火焰斩",
            56 => "Power Slash 强力斩",
            57 => "Spiral Slash 回旋斩",
            60 => "Force 力量",
            61 => "Fire Burst 火焰爆裂",
            62 => "Earthshake 地震",
            63 => "Summon 召唤",
            64 => "Increase Critical Damage 提升会心一击",
            65 => "Electric Spike 电击",
            66 => "Force Wave 冲击波",
            67 => "Stun 眩晕",
            68 => "Cancel Stun 解除眩晕",
            69 => "Swell Mana 魔力增强",
            70 => "Invisibility 隐身",
            71 => "Cancel Invisibility 解除隐身",
            72 => "Abolish Magic 驱散魔法",
            73 => "Mana Rays 魔力射线",
            74 => "Fire Blast 火焰爆炸",
            76 => "Plasma Storm 等离子风暴",
            77 => "Infinity Arrow 无限箭",
            78 => "Fire Scream 火炎咆哮",
            79 => "Explosion 爆裂",
            _ => $"技能 #{number}",
        };
    }
}
