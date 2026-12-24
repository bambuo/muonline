// GodotClient/src/UI/InventoryWindow.cs
// MU-style inventory window: dark panel with the gold trim, 8×8 slot grid
// (slots 12..75 in S6 numbering). Each occupied slot renders the item's real
// BMD model as a cached 64×64 thumbnail; until it is ready (or when the data
// pack has no icon model) the slot shows its group tint and item number.

using System.Collections.Generic;
using Godot;

namespace MuGodotClient.UI
{
    public partial class InventoryWindow : PanelContainer
    {
        private const int FirstBagSlot = 12;   // 0..11 = equipped, 12.. = bag
        private const int Columns = 8;
        private const int Rows = 8;

        private readonly Dictionary<byte, Panel> _slots = new();

        /// <summary>Raised when the player drags an item between slots:
        /// (fromSlot, toSlot, itemData) — the host sends the 0x32 request.</summary>
        public event System.Action<byte, byte, byte[]>? ItemMoveRequested;

        private Client.Main.Core.Client.CharacterState _state;
        internal ItemIconViewport IconRenderer { get; set; }

        public override void _Ready()
        {
            AddThemeStyleboxOverride("panel", MuTheme.PanelStyle(6));

            // Right side of the screen, vertically centered — the original
            // client docks the inventory on the right.
            SetAnchorsAndOffsetsPreset(LayoutPreset.CenterRight);
            OffsetLeft = -300;
            OffsetRight = -20;
            OffsetTop = -240;
            OffsetBottom = 220;

            var box = new VBoxContainer();
            box.AddThemeConstantOverride("separation", 6);
            AddChild(box);

            var header = new HBoxContainer();
            var title = new Label { Text = "背包 · INVENTORY" };
            title.AddThemeFontSizeOverride("font_size", 15);
            title.AddThemeColorOverride("font_color", MuTheme.Gold);
            header.AddChild(title);
            var zen = new Label { Text = "" };
            zen.AddThemeFontSizeOverride("font_size", 13);
            zen.AddThemeColorOverride("font_color", new Color(1f, 0.85f, 0.4f));
            header.AddChild(zen);
            zen.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            zen.HorizontalAlignment = HorizontalAlignment.Right;
            box.AddChild(header);

            var grid = new GridContainer { Columns = Columns };
            grid.AddThemeConstantOverride("h_separation", 3);
            grid.AddThemeConstantOverride("v_separation", 3);
            box.AddChild(grid);

            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                {
                    byte slot = (byte)(FirstBagSlot + row * Columns + col);
                    var cell = new Panel { CustomMinimumSize = new Vector2(32, 32) };
                    cell.AddThemeStyleboxOverride("panel", MakeSlotStyle());

                    var icon = new TextureRect
                    {
                        ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                        StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                        MouseFilter = MouseFilterEnum.Ignore,
                    };
                    icon.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                    cell.AddChild(icon);

                    var caption = new Label
                    {
                        Text = "",
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        MouseFilter = MouseFilterEnum.Ignore,
                    };
                    caption.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
                    caption.AddThemeFontSizeOverride("font_size", 10);
                    caption.AddThemeColorOverride("font_color", Colors.White);
                    caption.AddThemeColorOverride("font_shadow_color", new Color(0, 0, 0, 0.9f));
                    cell.AddChild(caption);

                    MakeSlotDraggable(cell, slot);
                    grid.AddChild(cell);
                    _slots[slot] = cell;
                }
            }
        }

        /// <summary>Re-renders the grid from the shared CharacterState.</summary>
        public void RefreshFrom(Client.Main.Core.Client.CharacterState state)
        {
            _state = state;
            var items = state.GetInventoryItems();
            foreach (var (slot, cell) in _slots)
            {
                var style = MakeSlotStyle();
                string text = "";
                if (items.TryGetValue(slot, out var data) && data.Length >= 6)
                {
                    byte group = (byte)(data[5] >> 4);
                    byte number = data[0];
                    style.BgColor = GroupColor(group);
                    style.BorderColor = MuTheme.GoldDim;
                    text = number.ToString();
                    if (cell.GetChildOrNull<TextureRect>(0) is { } pendingIcon)
                        pendingIcon.Texture = null;
                    if (cell.GetChildOrNull<Label>(1) is { } pendingCaption)
                        pendingCaption.Visible = true;
                    LoadIconAsync(cell, group, number);
                }
                else
                {
                    if (cell.GetChildOrNull<TextureRect>(0) is { } icon)
                        icon.Texture = null;
                    if (cell.GetChildOrNull<Label>(1) is { } emptyCaption)
                        emptyCaption.Visible = true;
                }
                cell.AddThemeStyleboxOverride("panel", style);
                if (cell.GetChildOrNull<Label>(1) is { } caption)
                    caption.Text = text;
            }
        }

        // 用 item.bmd 对应 BMD 模型渲染真实缩略图，加载前保留编号与分组色作为占位。
        private async void LoadIconAsync(Panel cell, byte group, byte number)
        {
            var icon = cell.GetChildOrNull<TextureRect>(0);
            if (icon == null)
                return;
            string key = $"{group}:{number}";
            cell.SetMeta("icon_key", key);
            var texture = await ItemIconLoader.LoadIconAsync(_dataRoot, group, number, IconRenderer);
            if (GodotObject.IsInstanceValid(cell) && cell.HasMeta("icon_key")
                && cell.GetMeta("icon_key").AsString() == key && GodotObject.IsInstanceValid(icon))
            {
                icon.Texture = texture;
                if (cell.GetChildOrNull<Label>(1) is { } caption)
                    caption.Visible = texture == null;
                if (texture != null)
                {
                    var style = MakeSlotStyle();
                    style.BgColor = new Color(0.08f, 0.09f, 0.13f, 0.9f);
                    style.BorderColor = MuTheme.GoldDim;
                    cell.AddThemeStyleboxOverride("panel", style);
                }
            }
        }

        // ── drag & drop: Godot control drag protocol ──

        private void MakeSlotDraggable(Panel cell, byte slot)
        {
            // _GetDragData/_CanDropData/_DropData are instance methods on the
            // control itself — hook them through a thin subclass.
            var hook = new SlotCell(this, slot)
            {
                CustomMinimumSize = new Vector2(32, 32),
            };
            cell.AddChild(hook);
            hook.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            hook.MouseFilter = MouseFilterEnum.Stop;
        }

        private sealed partial class SlotCell : Control
        {
            private readonly InventoryWindow _window;
            private readonly byte _slot;

            public SlotCell(InventoryWindow window, byte slot)
            {
                _window = window;
                _slot = slot;
            }

            public override Variant _GetDragData(Vector2 atPosition)
            {
                var items = _window._state?.GetInventoryItems();
                if (items == null || !items.TryGetValue(_slot, out var data))
                    return default;

                // Drag preview: the slot icon follows the cursor.
                var preview = new TextureRect
                {
                    Texture = GetParent().GetChildOrNull<TextureRect>(0)?.Texture,
                    CustomMinimumSize = new Vector2(28, 28),
                    StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                    Modulate = new Color(1, 1, 1, 0.85f),
                };
                SetDragPreview(preview);
                return new Godot.Collections.Dictionary
                {
                    ["slot"] = (long)_slot,
                    ["data"] = data,
                };
            }

            public override bool _CanDropData(Vector2 atPosition, Variant data)
            {
                return data.As<Godot.Collections.Dictionary>() is { } dict
                    && dict.ContainsKey("slot") && (byte)(long)dict["slot"] != _slot;
            }

            public override void _DropData(Vector2 atPosition, Variant data)
            {
                if (data.As<Godot.Collections.Dictionary>() is { } dict && dict.ContainsKey("slot"))
                {
                    byte fromSlot = (byte)(long)dict["slot"];
                    if (fromSlot != _slot && dict["data"].AsByteArray() is { Length: > 0 } itemData)
                        _window.ItemMoveRequested?.Invoke(fromSlot, _slot, itemData);
                }
            }
        }

        private string _dataRoot = "";
        public string DataRoot { get => _dataRoot; set => _dataRoot = value; }

        private static StyleBoxFlat MakeSlotStyle() => new()
        {
            BgColor = new Color(0.07f, 0.08f, 0.11f, 0.85f),
            BorderColor = new Color(0.35f, 0.30f, 0.18f, 0.8f),
            BorderWidthTop = 1, BorderWidthBottom = 1,
            BorderWidthLeft = 1, BorderWidthRight = 1,
        };

        /// <summary>Distinguishing tint per classic item group.</summary>
        private static Color GroupColor(byte group) => group switch
        {
            0 => new Color(0.55f, 0.30f, 0.25f),   // swords
            1 => new Color(0.30f, 0.45f, 0.55f),   // axes/spears
            2 => new Color(0.30f, 0.55f, 0.35f),   // bows
            4 => new Color(0.60f, 0.50f, 0.20f),   // scepters
            5 => new Color(0.45f, 0.30f, 0.55f),   // staves
            7 => new Color(0.70f, 0.45f, 0.20f),   // helms
            8 => new Color(0.20f, 0.45f, 0.60f),   // armor
            9 => new Color(0.25f, 0.40f, 0.55f),   // pants
            10 => new Color(0.55f, 0.40f, 0.60f),  // gloves
            11 => new Color(0.45f, 0.35f, 0.25f),  // boots
            13 => new Color(0.80f, 0.55f, 0.15f),  // jewels
            14 => new Color(0.75f, 0.25f, 0.25f),  // potions
            _ => new Color(0.45f, 0.45f, 0.48f),
        };
    }
}
