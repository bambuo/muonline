// GodotClient/src/UI/ShopWindow.cs
// MU 风格 NPC 商店窗口：带金色边框的深色面板，列出当前商店的商品。
// 点击商品行会发送购买请求；服务端的 ItemBought 结果写入 CharacterState
// （并刷新背包），Zen 余额从共享状态读取并显示在标题栏。

using System.Collections.Generic;
using Godot;

namespace MuGodotClient.UI
{
    public partial class ShopWindow : PanelContainer
    {
        /// <summary>玩家点击商品（商店槽位）时触发。</summary>
        public event System.Action<byte>? BuyRequested;

        private VBoxContainer _list;
        private Label _zenLabel;
        public string DataRoot { get; set; } = "";
        internal ItemIconViewport IconRenderer { get; set; }

        public override void _Ready()
        {
            // 位于技能窗口左侧并垂直居中，同时略向上抬以避免遮挡左下角聊天框。
            SetAnchorsAndOffsetsPreset(LayoutPreset.CenterRight);
            OffsetLeft = -880;
            OffsetRight = -630;
            OffsetTop = -260;
            OffsetBottom = 40;
            AddThemeStyleboxOverride("panel", MuTheme.PanelStyle(6));

            var box = new VBoxContainer();
            box.AddThemeConstantOverride("separation", 6);
            AddChild(box);

            var header = new HBoxContainer();
            var title = new Label { Text = "商店 · SHOP" };
            title.AddThemeFontSizeOverride("font_size", 15);
            title.AddThemeColorOverride("font_color", MuTheme.Gold);
            header.AddChild(title);
            _zenLabel = new Label { Text = "" };
            _zenLabel.AddThemeFontSizeOverride("font_size", 13);
            _zenLabel.AddThemeColorOverride("font_color", new Color(1f, 0.85f, 0.4f));
            _zenLabel.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            _zenLabel.HorizontalAlignment = HorizontalAlignment.Right;
            header.AddChild(_zenLabel);
            box.AddChild(header);

            var scroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
            box.AddChild(scroll);
            _list = new VBoxContainer
            {
                SizeFlagsHorizontal = SizeFlags.ExpandFill,
            };
            _list.AddThemeConstantOverride("separation", 3);
            scroll.AddChild(_list);
        }

        /// <summary>使用协议数据填充商品列表。</summary>
        /// <param name="wares">商店条目列表。</param>
        public void SetWares(IReadOnlyList<Net.GameSession.StoreItem> wares)
        {
            foreach (var child in _list.GetChildren())
                child.QueueFree();

            foreach (var ware in wares)
            {
                byte group = ware.ItemData.Length >= 6 ? (byte)(ware.ItemData[5] >> 4) : (byte)0;
                byte number = ware.ItemData.Length >= 1 ? ware.ItemData[0] : (byte)0;
                var row = new Button
                {
                    Text = $"{Describe(group, number)}",
                    Alignment = HorizontalAlignment.Left,
                };
                MuTheme.StyleButton(row);
                byte slot = ware.ShopSlot;
                row.Pressed += () => BuyRequested?.Invoke(slot);
                _list.AddChild(row);
                LoadIconAsync(row, group, number);
            }
        }

        private async void LoadIconAsync(Button row, byte group, byte number)
        {
            var texture = await ItemIconLoader.LoadIconAsync(DataRoot, group, number, IconRenderer);
            if (!GodotObject.IsInstanceValid(row) || texture == null)
                return;
            row.Icon = texture;
            row.ExpandIcon = true;
            row.IconAlignment = HorizontalAlignment.Left;
            row.CustomMinimumSize = new Vector2(0, 38);
        }

        /// <summary>Zen 余额显示文本（来自 CharacterState.InventoryZen）。</summary>
        /// <param name="zen">当前 Zen 数量。</param>
        public void SetZen(uint zen) => _zenLabel.Text = $"Zen {zen:N0}";

        private static string Describe(byte group, byte number) => group switch
        {
            0 => $"短剑 Sword #{number}",
            2 => $"弓 Bow #{number}",
            6 => $"盾 Shield #{number}",
            7 => $"头盔 Helm #{number}",
            8 => $"铠甲 Armor #{number}",
            9 => $"腿甲 Pants #{number}",
            10 => $"手甲 Gloves #{number}",
            11 => $"靴 Boots #{number}",
            12 => $"翅膀/饰品 Wing #{number}",
            13 => $"珠宝 Jewel #{number}",
            14 => number == 0 ? "苹果 Apple" : $"药水 Potion #{number}",
            _ => $"物品 G{group} #{number}",
        };
    }
}
