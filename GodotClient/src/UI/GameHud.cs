// GodotClient/src/UI/GameHud.cs
// MU-style HUD laid out with responsive anchors: HP orb bottom-left, MP orb
// bottom-right, skill/exp bars along the frame. Dark panels with gold trim,
// matching the original client's palette. All values are placeholder until
// CharacterState is wired into the scene flow.

using Godot;

namespace MuGodotClient.UI
{
    public partial class GameHud : Control
    {
        private Label _info;
        private ProgressBar _expBar;
        private ProgressBar _hpBar;
        private ProgressBar _mpBar;
        private Label _hpText;
        private Label _mpText;
        private HBoxContainer _skillBar;

        private static readonly Color Gold = new(0.83f, 0.69f, 0.33f);
        private static readonly Color PanelBg = new(0.05f, 0.06f, 0.10f, 0.82f);

        public override void _Ready()
        {
            // Anchors AND offsets: a code-created root Control under a CanvasLayer
            // gets no size from anchors alone.
            SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            MouseFilter = MouseFilterEnum.Ignore;

            BuildTopExpBar();
            BuildBottomBar();
            BuildInfoLabel();
        }

        private void BuildTopExpBar()
        {
            var exp = new Control();
            exp.SetAnchorsAndOffsetsPreset(LayoutPreset.TopWide);
            exp.OffsetTop = 24;
            exp.OffsetLeft = 200;
            exp.OffsetRight = -200;
            exp.OffsetBottom = 42;
            AddChild(exp);

            _expBar = MakeBar(new Color(0.85f, 0.66f, 0.18f), new Color(0.12f, 0.10f, 0.05f));
            _expBar.ShowPercentage = false;
            _expBar.Value = 34.7;
            exp.AddChild(_expBar);
            _expBar.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

            var caption = MakeCaption("EXP 34.70%", Gold);
            caption.HorizontalAlignment = HorizontalAlignment.Center;
            caption.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.85f));
            caption.AddThemeConstantOverride("shadow_offset_x", 1);
            caption.AddThemeConstantOverride("shadow_offset_y", 1);
            exp.AddChild(caption);
            caption.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            caption.OffsetTop = -18;
        }

        private void BuildBottomBar()
        {
            var bottom = new HBoxContainer();
            bottom.SetAnchorsPreset(LayoutPreset.BottomWide);
            bottom.OffsetBottom = -10;
            bottom.OffsetTop = -66;
            bottom.OffsetLeft = 16;
            bottom.OffsetRight = -16;
            bottom.AddThemeConstantOverride("separation", 14);
            AddChild(bottom);

            // HP orb (bottom-left)
            var hpPanel = MakePanel();
            bottom.AddChild(hpPanel);
            var hpBox = new VBoxContainer();
            hpBox.SetAnchorsPreset(LayoutPreset.FullRect);
            hpPanel.AddChild(hpBox);
            var hpLabel = MakeCaption("HP", new Color(0.95f, 0.35f, 0.35f));
            hpBox.AddChild(hpLabel);
            _hpBar = MakeBar(new Color(0.62f, 0.12f, 0.12f), new Color(0.10f, 0.04f, 0.04f));
            _hpBar.CustomMinimumSize = new Vector2(180, 14);
            hpBox.AddChild(_hpBar);
            _hpText = MakeValueText();
            hpBox.AddChild(_hpText);

            // Skill quick slots (center)
            var center = MakePanel();
            center.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            bottom.AddChild(center);
            _skillBar = new HBoxContainer();
            _skillBar.SetAnchorsPreset(LayoutPreset.Center);
            _skillBar.AddThemeConstantOverride("separation", 6);
            center.AddChild(_skillBar);
            for (int i = 0; i < 8; i++)
                _skillBar.AddChild(MakeSlot(i == 0 ? "Q" : (i + 1).ToString()));

            // MP orb (bottom-right)
            var mpPanel = MakePanel();
            bottom.AddChild(mpPanel);
            var mpBox = new VBoxContainer();
            mpBox.SetAnchorsPreset(LayoutPreset.FullRect);
            mpPanel.AddChild(mpBox);
            var mpLabel = MakeCaption("MP", new Color(0.35f, 0.55f, 0.98f));
            mpBox.AddChild(mpLabel);
            _mpBar = MakeBar(new Color(0.10f, 0.25f, 0.62f), new Color(0.04f, 0.05f, 0.10f));
            _mpBar.CustomMinimumSize = new Vector2(180, 14);
            mpBox.AddChild(_mpBar);
            _mpText = MakeValueText();
            mpBox.AddChild(_mpText);
        }

        private void BuildInfoLabel()
        {
            _info = new Label
            {
                Position = new Vector2(16, 26),
                Text = "loading...",
            };
            _info.AddThemeFontSizeOverride("font_size", 15);
            _info.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.8f));
            _info.AddThemeConstantOverride("shadow_offset_x", 1);
            _info.AddThemeConstantOverride("shadow_offset_y", 1);
            AddChild(_info);
        }

        public void SetInfoText(string text) => _info.Text = text;

        public void SetVitals(float hp, float maxHp, float mp, float maxMp, float expPercent)
        {
            _hpBar.MaxValue = Mathf.Max(maxHp, 1);
            _hpBar.Value = hp;
            _hpText.Text = $"{(int)hp} / {(int)maxHp}";
            _mpBar.MaxValue = Mathf.Max(maxMp, 1);
            _mpBar.Value = mp;
            _mpText.Text = $"{(int)mp} / {(int)maxMp}";
            _expBar.Value = Mathf.Clamp(expPercent, 0, 100);
        }

        // ───────────────────────── style helpers ─────────────────────────

        private static PanelContainer MakePanel()
        {
            var style = new StyleBoxFlat
            {
                BgColor = PanelBg,
                BorderColor = Gold,
                BorderWidthTop = 1, BorderWidthBottom = 1,
                BorderWidthLeft = 1, BorderWidthRight = 1,
                CornerRadiusTopLeft = 4, CornerRadiusTopRight = 4,
                CornerRadiusBottomLeft = 4, CornerRadiusBottomRight = 4,
                ContentMarginLeft = 10, ContentMarginRight = 10,
                ContentMarginTop = 4, ContentMarginBottom = 4,
            };
            var panel = new PanelContainer();
            panel.AddThemeStyleboxOverride("panel", style);
            return panel;
        }

        private static ProgressBar MakeBar(Color fill, Color bg)
        {
            var bar = new ProgressBar
            {
                ShowPercentage = false,
                MouseFilter = Control.MouseFilterEnum.Ignore,
            };
            var fillStyle = new StyleBoxFlat
            {
                BgColor = fill,
                CornerRadiusTopLeft = 3, CornerRadiusTopRight = 3,
                CornerRadiusBottomLeft = 3, CornerRadiusBottomRight = 3,
            };
            var bgStyle = new StyleBoxFlat
            {
                BgColor = bg,
                BorderColor = new Color(Gold.R, Gold.G, Gold.B, 0.55f),
                BorderWidthTop = 1, BorderWidthBottom = 1,
                BorderWidthLeft = 1, BorderWidthRight = 1,
                CornerRadiusTopLeft = 3, CornerRadiusTopRight = 3,
                CornerRadiusBottomLeft = 3, CornerRadiusBottomRight = 3,
            };
            bar.AddThemeStyleboxOverride("fill", fillStyle);
            bar.AddThemeStyleboxOverride("background", bgStyle);
            return bar;
        }

        private static Label MakeCaption(string text, Color tint)
        {
            var label = new Label { Text = text };
            label.AddThemeFontSizeOverride("font_size", 12);
            label.AddThemeColorOverride("font_color", tint);
            return label;
        }

        private static Label MakeValueText()
        {
            var label = new Label { Text = "0 / 0", HorizontalAlignment = HorizontalAlignment.Center };
            label.AddThemeFontSizeOverride("font_size", 11);
            label.AddThemeColorOverride("font_color", Colors.White);
            return label;
        }

        private static Panel MakeSlot(string key)
        {
            var style = new StyleBoxFlat
            {
                BgColor = new Color(0.08f, 0.09f, 0.14f, 0.85f),
                BorderColor = new Color(Gold.R, Gold.G, Gold.B, 0.6f),
                BorderWidthTop = 1, BorderWidthBottom = 1,
                BorderWidthLeft = 1, BorderWidthRight = 1,
                CornerRadiusTopLeft = 3, CornerRadiusTopRight = 3,
                CornerRadiusBottomLeft = 3, CornerRadiusBottomRight = 3,
            };
            var slot = new Panel { CustomMinimumSize = new Vector2(34, 34) };
            slot.AddThemeStyleboxOverride("panel", style);

            var keyLabel = new Label
            {
                Name = "KeyLabel",
                Text = key,
                Position = new Vector2(3, 1),
                MouseFilter = Control.MouseFilterEnum.Ignore,
            };
            keyLabel.AddThemeFontSizeOverride("font_size", 10);
            keyLabel.AddThemeColorOverride("font_color", new Color(Gold.R, Gold.G, Gold.B, 0.9f));
            keyLabel.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.9f));
            keyLabel.AddThemeConstantOverride("shadow_offset_x", 1);
            keyLabel.AddThemeConstantOverride("shadow_offset_y", 1);
            slot.AddChild(keyLabel);
            return slot;
        }

        /// <summary>Quick-bar slot: draws the original skill icon when available
        /// (slot index 0..7, the Q slot is 0), otherwise a text caption.</summary>
        public void SetQuickSkill(int slotIndex, string caption, Texture2D icon = null)
        {
            if (slotIndex < 0 || slotIndex >= _skillBar.GetChildCount())
                return;
            if (_skillBar.GetChild(slotIndex) is Panel panel)
            {
                var iconRect = panel.GetNodeOrNull<TextureRect>("SkillIcon");
                if (iconRect == null)
                {
                    iconRect = new TextureRect
                    {
                        Name = "SkillIcon",
                        ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                        StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                        MouseFilter = MouseFilterEnum.Ignore,
                    };
                    iconRect.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                    iconRect.OffsetLeft = 3;
                    iconRect.OffsetTop = 3;
                    iconRect.OffsetRight = -3;
                    iconRect.OffsetBottom = -3;
                    panel.AddChild(iconRect);
                }
                iconRect.Texture = icon;
                iconRect.Visible = icon != null;

                var skillLabel = panel.GetNodeOrNull<Label>("SkillLabel");
                if (skillLabel == null)
                {
                    skillLabel = new Label
                    {
                        Name = "SkillLabel",
                        Position = new Vector2(3, 16),
                        MouseFilter = MouseFilterEnum.Ignore,
                    };
                    skillLabel.AddThemeFontSizeOverride("font_size", 8);
                    skillLabel.AddThemeColorOverride("font_color", Colors.White);
                    skillLabel.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.9f));
                    panel.AddChild(skillLabel);
                }
                skillLabel.Visible = icon == null && caption.Length > 0;
                skillLabel.Text = caption.Length > 8 ? caption[..8] : caption;
                // 图标是后加的节点，默认会盖住先创建的快捷键字母；把按键标签
                // 移回最上层，和原版一样始终显示在图标左上角。
                if (panel.GetNodeOrNull<Label>("KeyLabel") is { } keyLabel)
                    panel.MoveChild(keyLabel, panel.GetChildCount() - 1);
            }
        }
    }
}
