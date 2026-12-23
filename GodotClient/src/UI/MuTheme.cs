// GodotClient/src/UI/MuTheme.cs
// Shared MU look: dark panels with warm gold trim, reused by HUD and dialogs.

using Godot;

namespace MuGodotClient.UI
{
    public static class MuTheme
    {
        public static readonly Color Gold = new(0.83f, 0.69f, 0.33f);
        public static readonly Color GoldDim = new(0.83f, 0.69f, 0.33f, 0.55f);
        public static readonly Color PanelBg = new(0.05f, 0.06f, 0.10f, 0.88f);
        public static readonly Color FieldBg = new(0.09f, 0.10f, 0.14f, 0.95f);

        public static StyleBoxFlat PanelStyle(float radius = 4f)
        {
            return new StyleBoxFlat
            {
                BgColor = PanelBg,
                BorderColor = Gold,
                BorderWidthTop = 1, BorderWidthBottom = 1,
                BorderWidthLeft = 1, BorderWidthRight = 1,
                CornerRadiusTopLeft = (int)radius, CornerRadiusTopRight = (int)radius,
                CornerRadiusBottomLeft = (int)radius, CornerRadiusBottomRight = (int)radius,
                ContentMarginLeft = 12, ContentMarginRight = 12,
                ContentMarginTop = 8, ContentMarginBottom = 8,
            };
        }

        public static StyleBoxFlat FieldStyle()
        {
            return new StyleBoxFlat
            {
                BgColor = FieldBg,
                BorderColor = GoldDim,
                BorderWidthTop = 1, BorderWidthBottom = 1,
                BorderWidthLeft = 1, BorderWidthRight = 1,
                CornerRadiusTopLeft = 3, CornerRadiusTopRight = 3,
                CornerRadiusBottomLeft = 3, CornerRadiusBottomRight = 3,
                ContentMarginLeft = 8, ContentMarginRight = 8,
                ContentMarginTop = 4, ContentMarginBottom = 4,
            };
        }

        public static void StyleButton(Button button)
        {
            var normal = new StyleBoxFlat
            {
                BgColor = new Color(0.13f, 0.12f, 0.09f, 0.95f),
                BorderColor = GoldDim,
                BorderWidthTop = 1, BorderWidthBottom = 1,
                BorderWidthLeft = 1, BorderWidthRight = 1,
                CornerRadiusTopLeft = 3, CornerRadiusTopRight = 3,
                CornerRadiusBottomLeft = 3, CornerRadiusBottomRight = 3,
                ContentMarginLeft = 14, ContentMarginRight = 14,
                ContentMarginTop = 5, ContentMarginBottom = 5,
            };
            var hover = new StyleBoxFlat
            {
                BgColor = new Color(0.24f, 0.20f, 0.10f, 0.98f),
                BorderColor = Gold,
                BorderWidthTop = 1, BorderWidthBottom = 1,
                BorderWidthLeft = 1, BorderWidthRight = 1,
                CornerRadiusTopLeft = 3, CornerRadiusTopRight = 3,
                CornerRadiusBottomLeft = 3, CornerRadiusBottomRight = 3,
                ContentMarginLeft = 14, ContentMarginRight = 14,
                ContentMarginTop = 5, ContentMarginBottom = 5,
            };
            button.AddThemeStyleboxOverride("normal", normal);
            button.AddThemeStyleboxOverride("hover", hover);
            button.AddThemeStyleboxOverride("pressed", hover);
            button.AddThemeColorOverride("font_color", Colors.White);
            button.AddThemeColorOverride("font_hover_color", Gold);
            button.AddThemeColorOverride("font_pressed_color", Gold);
        }

        public static void StyleField(LineEdit field)
        {
            field.AddThemeStyleboxOverride("normal", FieldStyle());
            field.AddThemeColorOverride("font_color", Colors.White);
        }

        public static void StyleList(ItemList list)
        {
            var style = FieldStyle();
            style.ContentMarginLeft = 6;
            list.AddThemeStyleboxOverride("panel", style);
        }
    }
}
