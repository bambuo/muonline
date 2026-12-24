// GodotClient/src/UI/ShopWindow.cs
// MU-style NPC shop window: dark panel with the gold trim listing the wares
// of the opened store. Clicking a row sends the buy request; the server's
// ItemBought lands in CharacterState (and the inventory refreshes), the Zen
// balance shows in the header from the shared state.

using System.Collections.Generic;
using Godot;

namespace MuGodotClient.UI
{
    public partial class ShopWindow : PanelContainer
    {
        /// <summary>Raised when the player clicks a ware (shop slot).</summary>
        public event System.Action<byte>? BuyRequested;

        private VBoxContainer _list;
        private Label _zenLabel;
        public string DataRoot { get; set; } = "";
        internal ItemIconViewport IconRenderer { get; set; }

        public override void _Ready()
        {
            // Left of the skill window, vertically centered but lifted so it
            // stays clear of the chat box in the bottom-left corner.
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

        /// <summary>Fills the ware list from the wire data.</summary>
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

        /// <summary>Zen balance caption (from CharacterState.InventoryZen).</summary>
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
