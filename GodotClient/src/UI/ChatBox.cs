// GodotClient/src/UI/ChatBox.cs
// MU-style chat log: translucent dark panel with the gold trim, docked above
// the HP bar in the bottom-left corner. Recent messages fade out a few
// seconds after arrival; the message color follows the wire message type
// (golden center notices, blue normal chat, green guild notices).

using System;
using System.Collections.Generic;
using Godot;

namespace MuGodotClient.UI
{
    public partial class ChatBox : Control
    {
        public enum MessageType { GoldenCenter = 0, BlueNormal = 1, GuildNotice = 2 }

        private const int MaxVisibleMessages = 6;
        private const float FadeDelaySeconds = 9f;
        private const float FadeDurationSeconds = 2f;

        private readonly List<Label> _messages = new();
        private LineEdit _input;
        public bool IsTyping => _input.HasFocus();
        public event Action<string> MessageSubmitted;

        public override void _Ready()
        {
            // Above the HUD HP bar (bottom bar sits at ~-66, bars above it).
            SetAnchorsAndOffsetsPreset(LayoutPreset.BottomLeft);
            OffsetLeft = 14;
            OffsetTop = -300;
            OffsetRight = 384;
            OffsetBottom = -104;
            MouseFilter = MouseFilterEnum.Ignore;

            var panel = new PanelContainer();
            panel.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            var flat = MuTheme.PanelStyle(6);
            flat.BgColor = new Color(0.02f, 0.02f, 0.04f, 0.55f); // translucent
            panel.AddThemeStyleboxOverride("panel", flat);
            AddChild(panel);

            _list = new VBoxContainer();
            _list.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            _list.AddThemeConstantOverride("separation", 2);
            _list.MouseFilter = MouseFilterEnum.Ignore;
            _list.SizeFlagsVertical = SizeFlags.ExpandFill;
            var layout = new VBoxContainer();
            panel.AddChild(layout);
            layout.AddChild(_list);

            _input = new LineEdit
            {
                Name = "ChatInput",
                PlaceholderText = "聊天或输入 /move 地图名",
                MaxLength = 200,
                Visible = false,
            };
            MuTheme.StyleField(_input);
            _input.TextSubmitted += text =>
            {
                CloseInput();
                if (!string.IsNullOrWhiteSpace(text))
                    MessageSubmitted?.Invoke(text.Trim());
            };
            layout.AddChild(_input);
        }

        private VBoxContainer _list;

        public void OpenInput()
        {
            _input.Show();
            _input.GrabFocus();
        }

        public void CloseInput()
        {
            _input.ReleaseFocus();
            _input.Clear();
            _input.Hide();
        }

        /// <summary>Adds one chat line (main thread only).</summary>
        public void AddMessage(string text, MessageType type)
        {
            var label = new Label
            {
                Text = text,
                AutowrapMode = TextServer.AutowrapMode.WordSmart,
                MouseFilter = MouseFilterEnum.Ignore,
            };
            label.AddThemeFontSizeOverride("font_size", 13);
            label.AddThemeColorOverride("font_color", type switch
            {
                MessageType.GoldenCenter => MuTheme.Gold,
                MessageType.GuildNotice => new Color(0.45f, 0.85f, 0.45f),
                _ => new Color(0.62f, 0.75f, 1.0f),
            });
            label.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.8f));
            _list.AddChild(label);
            _messages.Add(label);

            while (_messages.Count > MaxVisibleMessages)
            {
                _messages[0].QueueFree();
                _messages.RemoveAt(0);
            }
        }

        public override void _Process(double delta)
        {
            // Fade old messages out; recent ones stay fully opaque.
            for (int i = _messages.Count - 1; i >= 0; i--)
            {
                var label = _messages[i];
                if (!GodotObject.IsInstanceValid(label))
                {
                    _messages.RemoveAt(i);
                    continue;
                }

                float alpha = label.Modulate.A;
                if (alpha >= 1f)
                {
                    // Not yet fading: delay via a per-label meta timer.
                    double age = (double)(label.GetMeta("age", 0.0)) + delta;
                    label.SetMeta("age", age);
                    if (age >= FadeDelaySeconds)
                        label.Modulate = new Color(1, 1, 1, 0.999f); // start fading
                }
                else
                {
                    float next = Mathf.Max(0f, alpha - (float)delta / FadeDurationSeconds);
                    label.Modulate = new Color(1, 1, 1, next);
                }
            }
        }
    }
}
