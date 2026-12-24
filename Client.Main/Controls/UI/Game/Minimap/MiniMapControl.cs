using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Client.Main.Content;
using Client.Main.Controllers;
using Client.Main.Models;
using Client.Main.Objects.Player;
using Client.Main.Scenes;
using Client.Main.MathTypes;
using System.Numerics;
using GameTime = Microsoft.Xna.Framework.GameTime;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Client.Main.Controls.UI.Game
{
    public class MiniMapControl : UIControl, IUiTexturePreloadable
    {
        // --- 常量（按需调整） ---
        private const int MAP_DISPLAY_SIZE = 200; // On-screen size of the map view
        private const float MAP_ROTATION_DEGREES = 0f; // C++ uses 45, set to 0 for simpler start
        private const float PLAYER_ICON_ROTATION_OFFSET_DEGREES = -90f; // Adjust if player icon faces wrong way
        private const float ZOOM_STEP = 200f;
        private const float MIN_ZOOM = 600f;
        private const float MAX_ZOOM = 3000f;
        private const int TOOLTIP_HOVER_RADIUS_SQ = 10 * 10; // Squared radius for tooltip hover

        // --- 纹理 ---
        private Texture2D _texMap;
        private Texture2D _texFrameCorner;
        private Texture2D _texFrameLine;
        private Texture2D _texPlayerIcon;
        private Texture2D _texPortalIcon;
        private Texture2D _texNpcIcon;
        private Texture2D _texExitButton;
        private static readonly string[] s_minimapUiTextures =
        {
            "Interface/mini_map_ui_corner.tga",
            "Interface/mini_map_ui_line.jpg",
            "Interface/mini_map_ui_cha.tga",
            "Interface/mini_map_ui_portal.tga",
            "Interface/mini_map_ui_npc.tga",
            "Interface/mini_map_ui_cancel.tga"
        };

        // --- 子控件 ---
        private SpriteControl _playerMarker;
        private SpriteControl _exitButton;
        private LabelControl _tooltipLabel;

        // --- 状态 ---
        private List<MiniMapMarker> _markers = new List<MiniMapMarker>();
        private Dictionary<int, Vector2> _markerScreenPositions = new Dictionary<int, Vector2>(); // Cache screen pos for tooltips
        private float _currentZoom = 2500f; // Represents the size of the map area shown
        private Vector2 _mapTextureSize = Vector2.Zero; // Actual size of the loaded map texture

        // --- 引用 ---
        private GameScene _gameScene; // Reference to the main game scene

        public MiniMapControl(GameScene scene)
        {
            _gameScene = scene ?? throw new ArgumentNullException(nameof(scene));

            // 基础设置。
            Align = ControlAlign.HorizontalCenter | ControlAlign.VerticalCenter; // Set alignment to center
            Margin = Margin.Empty; // Reset margins for centering
            AutoViewSize = false;
            Visible = false;
            Interactive = true;

            ViewSize = new Point(MAP_DISPLAY_SIZE + 35 * 2, MAP_DISPLAY_SIZE + 35 * 2);
            ControlSize = ViewSize;
            CreateChildControls();
        }

        public IEnumerable<string> GetPreloadTexturePaths() => s_minimapUiTextures;

        private void CreateChildControls()
        {
            // 玩家标记，固定在中心。
            _playerMarker = new SpriteControl
            {
                Name = "PlayerMarker",
                TexturePath = "Interface/mini_map_ui_cha.tga", // Initial texture path
                TileWidth = 12, // From C++ RenderImage call
                TileHeight = 12,
                BlendState = BlendState.AlphaBlend,
                Interactive = false,
                Visible = true // Always visible when map is visible
            };
            // 不将玩家标记加入 Controls，而是手动绘制。

            // 退出按钮。
            _exitButton = new SpriteControl
            {
                Name = "ExitButton",
                TexturePath = "Interface/mini_map_ui_cancel.tga", // Initial texture path
                TileWidth = 30, // From C++ SetBtnPos
                TileHeight = 25,
                BlendState = BlendState.AlphaBlend,
                Interactive = true,
                Visible = true
            };
            _exitButton.Click += (s, e) => Hide();
            Controls.Add(_exitButton);

            // 提示标签。
            _tooltipLabel = new LabelControl
            {
                Name = "Tooltip",
                Visible = false,
                BackgroundColor = Color.Black * 0.7f,
                TextColor = Color.White,
                FontSize = 10f,
                Padding = new Margin { Left = 3, Right = 3, Top = 1, Bottom = 1 },
                BorderColor = Color.Gray,
                BorderThickness = 1,
                UseManualPosition = true // We position it manually
            };
            Controls.Add(_tooltipLabel); // Add so it gets drawn
        }

        public async Task LoadContentForWorld(short worldIndex)
        {
            try
            {
                // 1. 加载地图纹理。
                string worldFolder = $"World{worldIndex}";
                // 原版 C++ 使用 .ozt 但加载 .tga，请检查 TextureLoader 逻辑。
                string mapTexturePath = Path.Combine(worldFolder, "mini_map.tga");
                if (!File.Exists(Path.Combine(Constants.DataPath, mapTexturePath)))
                {
                    mapTexturePath = Path.Combine(worldFolder, "mini_map.ozj"); // Try OZJ as fallback
                }
                if (!File.Exists(Path.Combine(Constants.DataPath, mapTexturePath)))
                {
                    mapTexturePath = Path.Combine(worldFolder, "mini_map.ozt"); // Try OZT as fallback
                }


                if (!File.Exists(Path.Combine(Constants.DataPath, mapTexturePath)))
                {
                    Console.WriteLine($"[MiniMap] Map texture not found for World {worldIndex} at '{mapTexturePath}'");
                    _texMap = null; // Indicate failure
                    _mapTextureSize = Vector2.Zero;

                }
                else
                {
                    _texMap = await TextureLoader.Instance.PrepareAndGetTexture(mapTexturePath);
                    _mapTextureSize = _texMap != null ? new Vector2(_texMap.Width, _texMap.Height) : Vector2.Zero;
                }


                // 2. 加载界面纹理，只加载一次或先检查是否已加载。
                if (_texFrameCorner == null)
                    _texFrameCorner = await TextureLoader.Instance.PrepareAndGetTexture("Interface/mini_map_ui_corner.tga");
                if (_texFrameLine == null)
                    _texFrameLine = await TextureLoader.Instance.PrepareAndGetTexture("Interface/mini_map_ui_line.jpg");
                if (_texPlayerIcon == null)
                    _texPlayerIcon = await TextureLoader.Instance.PrepareAndGetTexture("Interface/mini_map_ui_cha.tga");
                if (_texPortalIcon == null)
                    _texPortalIcon = await TextureLoader.Instance.PrepareAndGetTexture("Interface/mini_map_ui_portal.tga");
                if (_texNpcIcon == null)
                    _texNpcIcon = await TextureLoader.Instance.PrepareAndGetTexture("Interface/mini_map_ui_npc.tga");
                if (_texExitButton == null)
                    _texExitButton = await TextureLoader.Instance.PrepareAndGetTexture("Interface/mini_map_ui_cancel.tga");

                // 3. 为控件分配纹理。
                _playerMarker.SetTexture(_texPlayerIcon);
                _exitButton.SetTexture(_texExitButton); // Use SetTexture helper

                // 4. 加载标记数据，当前为模拟数据。
                LoadSimulatedMarkerData(worldIndex);

                // 5. 更新布局。
                UpdateLayout();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MiniMap] Error loading content for World {worldIndex}: {ex.Message}");
                _texMap = null; // Ensure map isn't rendered if loading failed
            }
        }

        // 为 SpriteControl 设置纹理并更新视图尺寸的辅助方法。
        private void SetTexture(SpriteControl control, Texture2D texture)
        {
            control?.SetTexture(texture); // Assuming SpriteControl has such a method or handles it via TexturePath
            if (control != null && texture != null)
            {
                // 如有需要可根据纹理调整大小，但按钮的 TileWidth 和 TileHeight 固定。
            }
        }

        private void LoadSimulatedMarkerData(short worldIndex)
        {
            _markers.Clear();
            int idCounter = 0;

            // 示例数据，可按需添加更多世界。
            switch (worldIndex)
            {
                case 1: // Lorencia
                    _markers.Add(new MiniMapMarker { ID = idCounter++, Kind = MiniMapMarkerKind.NPC, Location = new Vector2(138, 124), Rotation = 0, Name = "NPC Liaman" });
                    _markers.Add(new MiniMapMarker { ID = idCounter++, Kind = MiniMapMarkerKind.NPC, Location = new Vector2(120, 111), Rotation = 0, Name = "NPC Potion Girl" });
                    _markers.Add(new MiniMapMarker { ID = idCounter++, Kind = MiniMapMarkerKind.Portal, Location = new Vector2(130, 240), Rotation = 0, Name = "-> Noria" });
                    _markers.Add(new MiniMapMarker { ID = idCounter++, Kind = MiniMapMarkerKind.Portal, Location = new Vector2(1, 130), Rotation = 0, Name = "-> Devias" });
                    _markers.Add(new MiniMapMarker { ID = idCounter++, Kind = MiniMapMarkerKind.Portal, Location = new Vector2(143, 4), Rotation = 0, Name = "-> Dungeon" });
                    break;
                case 4: // Noria
                    _markers.Add(new MiniMapMarker { ID = idCounter++, Kind = MiniMapMarkerKind.NPC, Location = new Vector2(173, 125), Rotation = 0, Name = "Elf Lala" });
                    _markers.Add(new MiniMapMarker { ID = idCounter++, Kind = MiniMapMarkerKind.NPC, Location = new Vector2(195, 124), Rotation = 0, Name = "Eo the Craftsman" });
                    _markers.Add(new MiniMapMarker { ID = idCounter++, Kind = MiniMapMarkerKind.NPC, Location = new Vector2(171, 104), Rotation = 0, Name = "Charon" });
                    _markers.Add(new MiniMapMarker { ID = idCounter++, Kind = MiniMapMarkerKind.Portal, Location = new Vector2(192, 244), Rotation = 0, Name = "-> Lorencia" });
                    break;
                case 3: // Devias
                    _markers.Add(new MiniMapMarker { ID = idCounter++, Kind = MiniMapMarkerKind.Portal, Location = new Vector2(228, 243), Rotation = 0, Name = "-> Lorencia" });
                    _markers.Add(new MiniMapMarker { ID = idCounter++, Kind = MiniMapMarkerKind.Portal, Location = new Vector2(3, 19), Rotation = 0, Name = "-> Elbeland" });
                    break;
                    // 在此添加其他世界的分支。
            }
        }

        private void UpdateLayout()
        {
            if (GraphicsDevice == null) return;

            // 小地图主区域尺寸。
            int frameThickness = 10; // Approximate thickness based on C++ UI texture sizes
            int totalWidth = MAP_DISPLAY_SIZE + frameThickness * 2;
            int totalHeight = MAP_DISPLAY_SIZE + frameThickness * 2;

            ViewSize = new Point(totalWidth, totalHeight);
            ControlSize = ViewSize; // Update control size

            // 根据新尺寸重新对齐，通常位于右上角。
            AlignControl();

            // 定位退出按钮，例如放在边框右上角。
            if (_exitButton != null)
            {
                // 相对于 MiniMapControl 右上角定位。
                _exitButton.X = ViewSize.X - _exitButton.ViewSize.X - frameThickness / 2;
                _exitButton.Y = frameThickness / 2;
            }

            // 玩家标记居中绘制，此处无需布局。
            // 提示标签的位置是动态计算的。
        }

        public void Show()
        {
            if (!Visible)
            {
                if (_texMap == null && _gameScene?.World != null)
                {
                    // 地图尚未加载时尝试加载内容，例如首次显示时。
                    _ = LoadContentForWorld(_gameScene.World.WorldIndex);
                }
                Visible = true;
                BringToFront();
            }
        }

        public void Hide()
        {
            if (Visible)
            {
                Visible = false;
                _tooltipLabel.Visible = false; // Hide tooltip when map closes
            }
        }

        public override void Update(GameTime gameTime)
        {
            if (!Visible || Status != GameControlStatus.Ready || _texMap == null)
            {
                _tooltipLabel.Visible = false; // Ensure tooltip is hidden if map is not visible/ready
                return;
            }

            base.Update(gameTime); // Update children (exit button)

            HandleInput();
            UpdateTooltips();
        }

        private void HandleInput()
        {
            // 键盘输入。
            if (MuGame.Instance.Keyboard.IsKeyDown(Keys.Escape) && MuGame.Instance.PrevKeyboard.IsKeyUp(Keys.Escape))
            {
                Hide();
            }

            // 鼠标滚轮缩放。
            int scrollDelta = MuGame.Instance.UiMouseState.ScrollWheelValue - MuGame.Instance.PrevUiMouseState.ScrollWheelValue;
            if (scrollDelta != 0)
            {
                _currentZoom -= scrollDelta / 120f * ZOOM_STEP; // Divide by 120 (standard wheel delta)
                _currentZoom = Math.Clamp(_currentZoom, MIN_ZOOM, MAX_ZOOM);
            }
        }

        private void UpdateTooltips()
        {
            if (!Visible || !_tooltipLabel.Visible) _tooltipLabel.Visible = false; // Default hide

            Point mousePos = MuGame.Instance.UiMouseState.Position;

            // 仅当鼠标大致位于地图显示区域时处理。
            Rectangle mapScreenRect = GetMapScreenRect();
            if (!mapScreenRect.Contains(mousePos))
            {
                _tooltipLabel.Visible = false;
                return;
            }


            MiniMapMarker hoveredMarker = null;
            float closestDistSq = TOOLTIP_HOVER_RADIUS_SQ;

            foreach (var kvp in _markerScreenPositions)
            {
                int markerId = kvp.Key;
                Vector2 screenPos = kvp.Value;
                float distSq = Vector2.DistanceSquared(mousePos.ToVector2(), screenPos);

                if (distSq < closestDistSq)
                {
                    closestDistSq = distSq;
                    hoveredMarker = _markers.FirstOrDefault(m => m.ID == markerId);
                }
            }

            if (hoveredMarker != null)
            {
                _tooltipLabel.Text = hoveredMarker.Name;
                _tooltipLabel.Visible = true;
                // 将提示标签定位在鼠标附近。
                _tooltipLabel.X = mousePos.X + 10;
                _tooltipLabel.Y = mousePos.Y + 10;
                // 确保提示标签显示在屏幕内，进行基础检查。
                if (_tooltipLabel.X + _tooltipLabel.ViewSize.X > UiScaler.VirtualSize.X)
                    _tooltipLabel.X = mousePos.X - _tooltipLabel.ViewSize.X - 5;
                if (_tooltipLabel.Y + _tooltipLabel.ViewSize.Y > UiScaler.VirtualSize.Y)
                    _tooltipLabel.Y = mousePos.Y - _tooltipLabel.ViewSize.Y - 5;

                _tooltipLabel.BringToFront(); // Make sure tooltip is drawn over other map elements
            }
            else
            {
                _tooltipLabel.Visible = false;
            }
        }

        public override void Draw(GameTime gameTime)
        {
            if (!Visible || Status != GameControlStatus.Ready) return;

            var spriteBatch = GraphicsManager.Instance.Sprite;

            // 绘制背景，可选半透明遮罩。
            // spriteBatch.Begin();
            // spriteBatch.Draw(GraphicsManager.Instance.Pixel, DisplayRectangle, Color.Black * 0.5f);
            // spriteBatch.End();

            // 绘制地图内容。
            DrawMap(spriteBatch);

            // 在地图内容上方居中绘制玩家标记。
            DrawPlayerMarker(spriteBatch);

            // 围绕地图区域绘制边框。
            DrawFrame(spriteBatch);


            // 基类绘制调用会绘制子控件，即退出按钮和提示标签。
            base.Draw(gameTime);
        }

        private Rectangle GetMapScreenRect()
        {
            // 计算地图本身在屏幕上显示的矩形区域。
            // 该区域取决于边框绘制逻辑，这里假定边框增加 frameThickness 内边距。
            int frameThickness = 10; // Match UpdateLayout calculation
            return new Rectangle(
                DisplayRectangle.X + frameThickness,
                DisplayRectangle.Y + frameThickness,
                MAP_DISPLAY_SIZE,
                MAP_DISPLAY_SIZE);
        }

        private void DrawMap(SpriteBatch spriteBatch)
        {
            // 安全获取 Walker。
            if (_texMap == null || !(_gameScene?.World is WalkableWorldControl walkableWorld) || walkableWorld.Walker == null)
            {
                spriteBatch.Begin();
                spriteBatch.Draw(GraphicsManager.Instance.Pixel, GetMapScreenRect(), Color.DarkSlateGray);
                spriteBatch.End();
                return;
            }
            PlayerObject player = (PlayerObject)walkableWorld.Walker;
            Vector2 playerWorldPos = new Vector2(player.Position.X, player.Position.Y);

            // 1. 计算玩家在世界中的相对位置（0.0 到 1.0）。
            float mapWorldSize = Constants.TERRAIN_SIZE * Constants.TERRAIN_SCALE;
            float playerRelX_World = playerWorldPos.X / mapWorldSize; // Relative position along the world's X axis
            float playerRelY_World = playerWorldPos.Y / mapWorldSize; // Relative position along the world's Y axis

            // 2. 计算地图纹理上源矩形的中心。
            // 将世界 Y 轴映射到纹理 U 轴，即水平方向。
            // 将世界 X 轴映射到纹理 V 轴，即垂直方向。
            float sourceCenterX = playerRelY_World * _mapTextureSize.X;
            float sourceCenterY = playerRelX_World * _mapTextureSize.Y;

            // 3. 根据缩放比例计算源矩形尺寸。
            float sourceWidth = (_currentZoom / mapWorldSize) * _mapTextureSize.X;
            float sourceHeight = (_currentZoom / mapWorldSize) * _mapTextureSize.Y;

            // 4. 计算源矩形边界。
            Rectangle sourceRect = new Rectangle(
               (int)(sourceCenterX - sourceWidth / 2f),
               (int)(sourceCenterY - sourceHeight / 2f),
               (int)sourceWidth,
               (int)sourceHeight
           );

            // 将 sourceRect 限制在地图纹理边界内。
            sourceRect.X = Math.Clamp(sourceRect.X, 0, _texMap.Width - 1);
            sourceRect.Y = Math.Clamp(sourceRect.Y, 0, _texMap.Height - 1);
            sourceRect.Width = Math.Clamp(sourceRect.Width, 1, _texMap.Width - sourceRect.X);
            sourceRect.Height = Math.Clamp(sourceRect.Height, 1, _texMap.Height - sourceRect.Y);

            // 5. 定义屏幕上的目标矩形。
            Rectangle destRect = GetMapScreenRect();

            // 6. 计算旋转角度，为简化起见保持为 0。
            float rotationRadians = MathHelper.ToRadians(MAP_ROTATION_DEGREES); // Should be 0

            // 7. 绘制地图纹理。
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Opaque, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            spriteBatch.Draw(
                _texMap,
                new Vector2(destRect.Center.X, destRect.Center.Y), // Destination position (center)
                sourceRect,      // Source rectangle from map texture
                Color.White,
                rotationRadians, // Rotation angle
                new Vector2(sourceRect.Width / 2f, sourceRect.Height / 2f), // Origin = center of sourceRect
                new Vector2((float)destRect.Width / sourceRect.Width, (float)destRect.Height / sourceRect.Height), // Scale to fit destRect
                SpriteEffects.None,
                0f               // Layer depth
            );
            spriteBatch.End();

            // 8. 绘制标记，标记逻辑同样需要处理坐标轴交换。
            DrawMarkers(spriteBatch, playerWorldPos, sourceRect, destRect, rotationRadians);
        }

        private void DrawMarkers(SpriteBatch spriteBatch, Vector2 playerWorldPos, Rectangle mapSourceRect, Rectangle screenDestRect, float mapRotationRadians)
        {
            if (_texNpcIcon == null || _texPortalIcon == null) return;

            _markerScreenPositions.Clear();

            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);

            float mapWorldSize = Constants.TERRAIN_SIZE * Constants.TERRAIN_SCALE; // Add map world size calculation

            foreach (var marker in _markers)
            {
                // 1. 标记的世界位置。
                Vector2 markerWorldPos = marker.Location * Constants.TERRAIN_SCALE;

                // 2. 标记在地图纹理上的位置，使用交换后的坐标轴。
                // 将标记的世界 Y 轴映射到纹理 U 轴。
                // 将标记的世界 X 轴映射到纹理 V 轴。
                Vector2 markerTexPos = new Vector2(
                     (markerWorldPos.Y / mapWorldSize) * _mapTextureSize.X, // World Y -> Texture U
                     (markerWorldPos.X / mapWorldSize) * _mapTextureSize.Y  // World X -> Texture V
                 );

                // 3. 标记相对于地图源矩形中心的纹理像素位置。
                Vector2 sourceCenterTexPos = new Vector2(mapSourceRect.X + mapSourceRect.Width / 2f, mapSourceRect.Y + mapSourceRect.Height / 2f);
                Vector2 relativeTexPos = markerTexPos - sourceCenterTexPos;

                // 4. 缩放该相对纹理位置以匹配屏幕坐标。
                float scaleX = (float)screenDestRect.Width / mapSourceRect.Width;
                float scaleY = (float)screenDestRect.Height / mapSourceRect.Height;
                Vector2 relativeScreenPos = new Vector2(relativeTexPos.X * scaleX, relativeTexPos.Y * scaleY);

                // 5. 旋转相对屏幕位置，前提是 mapRotationRadians != 0。
                Matrix4x4 rotationMatrix = Matrix4x4.CreateRotationZ(-mapRotationRadians);
                Vector2 rotatedRelativeScreenPos = Vector2.Transform(relativeScreenPos, rotationMatrix);

                // 6. 计算最终屏幕位置。
                Vector2 finalScreenPos = new Vector2(screenDestRect.Center.X, screenDestRect.Center.Y) + rotatedRelativeScreenPos;

                // 7. 检查是否位于边界内并绘制。
                if (screenDestRect.Contains(finalScreenPos))
                {
                    Texture2D iconTexture = null;
                    if (marker.Kind == MiniMapMarkerKind.NPC) iconTexture = _texNpcIcon;
                    else if (marker.Kind == MiniMapMarkerKind.Portal) iconTexture = _texPortalIcon;

                    if (iconTexture != null)
                    {
                        // 8. 根据交换后的坐标轴和地图旋转调整标记角度。
                        // 标记的世界旋转围绕 Z 轴。
                        // 地图无旋转（rotationRadians=0）时，世界旋转 0（指向 +Y）应对应纹理的 +X。
                        // 世界旋转 +90 度（指向 +X）应对应纹理的 +Y。
                        // 因此需要在标记角度上增加 90 度，即 PI/2。
                        float markerRotation = MathHelper.ToRadians(marker.Rotation) - mapRotationRadians + MathHelper.PiOver2;

                        Vector2 iconOrigin = new Vector2(iconTexture.Width / 2f, iconTexture.Height / 2f);
                        float iconScale = 0.6f;

                        spriteBatch.Draw(
                            iconTexture,
                            finalScreenPos,
                            null,
                            Color.White,
                            markerRotation, // Use the adjusted rotation
                            iconOrigin,
                            iconScale,
                            SpriteEffects.None,
                            0f
                        );
                        _markerScreenPositions[marker.ID] = finalScreenPos;
                    }
                }
            }
            spriteBatch.End();
        }

        private void DrawPlayerMarker(SpriteBatch spriteBatch)
        {
            // 安全获取 Walker。
            if (_playerMarker == null || _playerMarker.Texture == null || !(_gameScene?.World is WalkableWorldControl walkableWorld) || walkableWorld.Walker == null)
            {
                return;
            }
            PlayerObject player = (PlayerObject)walkableWorld.Walker;

            Rectangle destRect = GetMapScreenRect();
            Vector2 centerPos = new Vector2(destRect.Center.X, destRect.Center.Y);

            // --- 获取玩家的世界旋转 ---
            float playerWorldRotationZ = player.Angle.Z;

            // --- 将旋转调整到地图坐标系 ---
            // 世界旋转 0（指向 +Y）对应纹理 +X，即 mapRotation=0 时屏幕角度为 0 度。
            // 世界旋转 +PI/2（指向 +X）对应纹理 +Y，即 mapRotation=0 时屏幕角度为 +90 度。
            // 玩家的世界 Z 轴旋转似乎需要偏移 +90 度（PI/2），
            // 以匹配地图的屏幕方向，并叠加固定的图标偏移。
            float mapRotationRadians = MathHelper.ToRadians(MAP_ROTATION_DEGREES); // Should be 0
            float finalPlayerRotationOnMap = playerWorldRotationZ + MathHelper.PiOver2 - mapRotationRadians + MathHelper.ToRadians(PLAYER_ICON_ROTATION_OFFSET_DEGREES);

            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
            spriteBatch.Draw(
                _playerMarker.Texture,
                centerPos,
                null,
                Color.White,
                finalPlayerRotationOnMap, // Use the adjusted final rotation
                new Vector2(_playerMarker.Texture.Width / 2f, _playerMarker.Texture.Height / 2f),
                1.0f,
                SpriteEffects.None,
                0f);
            spriteBatch.End();
        }

        private void DrawFrame(SpriteBatch spriteBatch)
        {
            if (_texFrameCorner == null || _texFrameLine == null) return;

            int cornerSize = 35; // Example size, adjust based on texture
            int lineThickness = 6; // Example size

            Rectangle outerRect = DisplayRectangle; // The whole control area
            Rectangle innerRect = GetMapScreenRect(); // The map display area

            int top = outerRect.Y;
            int left = outerRect.X;
            int right = outerRect.Right;
            int bottom = outerRect.Bottom;
            int width = outerRect.Width;
            int height = outerRect.Height;


            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);

            // 边角，假定纹理尺寸为 35x35。
            spriteBatch.Draw(_texFrameCorner, new Rectangle(left, top, cornerSize, cornerSize), new Rectangle(0, 0, _texFrameCorner.Width, _texFrameCorner.Height), Color.White); // TL
            spriteBatch.Draw(_texFrameCorner, new Rectangle(right - cornerSize, top, cornerSize, cornerSize), new Rectangle(0, 0, _texFrameCorner.Width, _texFrameCorner.Height), Color.White, 0f, Vector2.Zero, SpriteEffects.FlipHorizontally, 0f); // TR
            spriteBatch.Draw(_texFrameCorner, new Rectangle(left, bottom - cornerSize, cornerSize, cornerSize), new Rectangle(0, 0, _texFrameCorner.Width, _texFrameCorner.Height), Color.White, 0f, Vector2.Zero, SpriteEffects.FlipVertically, 0f); // BL
            spriteBatch.Draw(_texFrameCorner, new Rectangle(right - cornerSize, bottom - cornerSize, cornerSize, cornerSize), new Rectangle(0, 0, _texFrameCorner.Width, _texFrameCorner.Height), Color.White, 0f, Vector2.Zero, SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically, 0f); // BR


            // 边线，假定线条纹理可在水平方向平铺。
            // 顶边。
            spriteBatch.Draw(_texFrameLine, new Rectangle(left + cornerSize, top, width - cornerSize * 2, lineThickness), Color.White);
            // 底边。
            spriteBatch.Draw(_texFrameLine, new Rectangle(left + cornerSize, bottom - lineThickness, width - cornerSize * 2, lineThickness), null, Color.White, 0f, Vector2.Zero, SpriteEffects.FlipVertically, 0f);
            // 左边：需要旋转或使用垂直纹理，此处旋转水平纹理。
            spriteBatch.Draw(_texFrameLine, new Rectangle(left + lineThickness, top + cornerSize, height - cornerSize * 2, lineThickness), null, Color.White, MathHelper.PiOver2, new Vector2(0, 0), SpriteEffects.None, 0f);
            // 右边。
            spriteBatch.Draw(_texFrameLine,
                new Rectangle(right, top + cornerSize, height - cornerSize * 2, lineThickness), // Position and size on screen
                null, // Use the entire source texture
                Color.White,
                MathHelper.PiOver2, // Rotation angle
                new Vector2(0, _texFrameLine.Height), // Origin: Bottom-left corner of the source texture
                SpriteEffects.FlipVertically, // Flip vertically
                0f); // Layer depth


            spriteBatch.End();
        }


        public override void Dispose()
        {
            base.Dispose();
        }
    }
}
