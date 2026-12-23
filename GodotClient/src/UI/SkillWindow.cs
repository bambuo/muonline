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
        public event Action<string>? QuickSkillPicked;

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
                var name = Client.Main.Core.Utilities.SkillDatabase.GetSkillName(entry.SkillNumber);
                if (name.StartsWith("Unknown"))
                    name = FallbackName(entry.SkillNumber);

                var row = new Button
                {
                    Text = $"{name}  ·  Lv {entry.Level}",
                    Alignment = HorizontalAlignment.Left,
                };
                MuTheme.StyleButton(row);
                string picked = name;
                row.Pressed += () => QuickSkillPicked?.Invoke(picked);
                _list.AddChild(row);
            }
        }

        // Classic knight/dark-wizard skill numbers — used when skill.bmd
        // (Local/) is absent from the data set.
        private static string FallbackName(byte number) => number switch
        {
            0 => "Impact 冲击",
            1 => "Falling Slash 落斩",
            2 => "Lunge 突刺",
            3 => "Uppercut 上勾斩",
            4 => "Cyclone 旋风斩",
            5 => "Slash 重斩",
            6 => "Twisting Slash 螺旋斩",
            7 => "Death Stab 致命刺击",
            8 => "Energy Ball 能量球",
            9 => "Fire Ball 火球术",
            10 => "Power Wave 冲击波",
            _ => $"技能 #{number}",
        };
    }
}
