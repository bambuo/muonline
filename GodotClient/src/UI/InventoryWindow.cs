// GodotClient/src/UI/InventoryWindow.cs
// MU 风格背包窗口：带金色边框的深色面板，8×8 槽位网格（S6 编号 12..75）。
// 每个已占用槽位都会将道具的真实 BMD 模型渲染为缓存的 64×64 缩略图；
// 在缩略图准备完成前（或数据包没有对应图标模型时），槽位显示分组底色与道具编号。

using System.Collections.Generic;
using Godot;

namespace MuGodotClient.UI
{
    public partial class InventoryWindow : PanelContainer
    {
        private const int FirstBagSlot = 12;   // 0..11 为已装备槽位，12 起为背包
        private const int Columns = 8;
        private const int Rows = 8;

        private readonly Dictionary<byte, Panel> _slots = new();

        /// <summary>玩家在槽位之间拖拽道具时触发：(fromSlot, toSlot, itemData)，宿主据此发送 0x32 请求。</summary>
        public event System.Action<byte, byte, byte[]>? ItemMoveRequested;

        private Client.Main.Core.Client.CharacterState _state;
        internal ItemIconViewport IconRenderer { get; set; }

        public override void _Ready()
        {
            AddThemeStyleboxOverride("panel", MuTheme.PanelStyle(6));

            // 位于屏幕右侧并垂直居中——与原客户端一样停靠在右侧。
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

        /// <summary>根据共享的 CharacterState 重新渲染网格。</summary>
        /// <param name="state">当前角色状态。</param>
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

        // ── 拖放：Godot 控件拖拽协议 ──

        private void MakeSlotDraggable(Panel cell, byte slot)
        {
            // _GetDragData/_CanDropData/_DropData 是控件自身的实例方法，
            // 因此通过一个轻量级子类进行挂接。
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

                // 拖拽预览：槽位图标跟随光标移动。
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

        /// <summary>经典道具分组对应的区分底色。</summary>
        /// <param name="group">道具分组编号。</param>
        /// <returns>该分组的槽位底色。</returns>
        private static Color GroupColor(byte group) => group switch
        {
            0 => new Color(0.55f, 0.30f, 0.25f),   // 剑
            1 => new Color(0.30f, 0.45f, 0.55f),   // 斧/矛
            2 => new Color(0.30f, 0.55f, 0.35f),   // 弓
            4 => new Color(0.60f, 0.50f, 0.20f),   // 权杖
            5 => new Color(0.45f, 0.30f, 0.55f),   // 法杖
            7 => new Color(0.70f, 0.45f, 0.20f),   // 头盔
            8 => new Color(0.20f, 0.45f, 0.60f),   // 铠甲
            9 => new Color(0.25f, 0.40f, 0.55f),   // 护腿
            10 => new Color(0.55f, 0.40f, 0.60f),  // 手套
            11 => new Color(0.45f, 0.35f, 0.25f),  // 靴子
            13 => new Color(0.80f, 0.55f, 0.15f),  // 珠宝
            14 => new Color(0.75f, 0.25f, 0.25f),  // 药水
            _ => new Color(0.45f, 0.45f, 0.48f),
        };
    }
}
