// GodotClient/src/UI/ChatBox.cs
// MU 风格聊天记录：带金色边框的半透明深色面板，停靠在左下角生命条上方。
// 新消息在到达数秒后淡出；消息颜色随协议消息类型变化
// （金色居中公告、蓝色普通聊天、绿色公会公告）。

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
            // 位于 HUD 生命条上方（底栏约在 -66，状态条在其上方）。
            SetAnchorsAndOffsetsPreset(LayoutPreset.BottomLeft);
            OffsetLeft = 14;
            OffsetTop = -300;
            OffsetRight = 384;
            OffsetBottom = -104;
            MouseFilter = MouseFilterEnum.Ignore;

            var panel = new PanelContainer();
            panel.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            var flat = MuTheme.PanelStyle(6);
            flat.BgColor = new Color(0.02f, 0.02f, 0.04f, 0.55f); // 半透明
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

        /// <summary>添加一行聊天消息（仅可在主线程调用）。</summary>
        /// <param name="text">消息正文。</param>
        /// <param name="type">消息类型，用于选择文字颜色。</param>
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
            // 让旧消息淡出；最近的消息保持完全不透明。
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
                    // 尚未开始淡出：通过每个标签的元数据计时器延迟。
                    double age = (double)(label.GetMeta("age", 0.0)) + delta;
                    label.SetMeta("age", age);
                    if (age >= FadeDelaySeconds)
                        label.Modulate = new Color(1, 1, 1, 0.999f); // 开始淡出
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
