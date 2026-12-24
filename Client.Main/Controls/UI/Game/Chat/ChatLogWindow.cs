using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Client.Main.Content;
using Client.Main.Controllers;
using Client.Main.Models;
using Client.Main.MathTypes;
using System.Numerics;
using GameTime = Microsoft.Xna.Framework.GameTime;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Client.Main.Controls.UI
{
    public class ChatLogWindow : UIControl, IUiTexturePreloadable
    {
        public const int CHATLOG_WIDTH = 281;
        private const int MAX_TOTAL_MESSAGES = 200;
        private const int MAX_MESSAGES_PER_TYPE = 200;
        private const int DEFAULT_SHOWING_LINES = 6;
        private const int MIN_SHOWING_LINES = 3;
        private const int MAX_SHOWING_LINES = 15;
        private const int FONT_LEADING = 4;
        private const int WND_TOP_BOTTOM_EDGE = 2;
        private const int WND_LEFT_RIGHT_EDGE = 4;
        private const int RESIZING_BTN_HEIGHT = 10;
        private const int SCROLL_BAR_WIDTH = 7;
        private const int SCROLL_BTN_WIDTH = 15;
        private const int SCROLL_BTN_HEIGHT = 30;
        private const float DEFAULT_BACK_ALPHA = 0.6f;
        private const int SCROLL_WHEEL_STEP = 120; // standard mouse wheel delta
        private const float LINE_HEIGHT_FALLBACK = 15f;

        // --- 界面纹理 ---
        private Texture2D _texScrollTop;
        private Texture2D _texScrollMiddle;
        private Texture2D _texScrollBottom;
        private Texture2D _texScrollThumb; // SCROLLBAR_ON
        private Texture2D _texResizeHandle; // DRAG_BTN
        private static readonly string[] s_chatLogTexturePaths =
        {
            "Interface/newui_scrollbar_up.tga",
            "Interface/newui_scrollbar_m.tga",
            "Interface/newui_scrollbar_down.tga",
            "Interface/newui_scroll_on.tga",
            "Interface/newui_scrollbar_stretch.jpg"
        };

        // --- 状态 ---
        private readonly Dictionary<MessageType, List<ChatMessage>> _messages;
        // private readonly List<string> _filters; // 暂省略过滤器。
        private SpriteFont _font;
        private SpriteFont _fontBold;
        private float _fontScale = 0.40f; // Font scale if needed

        private int _showingLines;
        private int _scrollOffset; // Number of lines scrolled UP from the bottom (0 = at bottom)
        private MessageType _currentViewType;
        private float _backgroundAlpha;
        private int _hoveredMessageGlobalIndex = -1; // Index in _messages[_currentViewType]
        private bool _isDraggingScrollbar = false;
        private bool _isDraggingResize = false;
        private float _dragStartOffsetY;

        private Rectangle _scrollBarArea;
        private Rectangle _scrollThumbArea;
        private Rectangle _resizeHandleArea;
        private float _lineHeight; // Calculated line height from the font

        // --- 公共属性 ---
        public int Width { get; private set; }
        public MessageType CurrentViewType => _currentViewType;
        public int NumberOfShowingLines => _showingLines;
        private bool _showFrame; // Internal state for frame visibility
        private bool _isSysMsgVisible = true; // Internal state for system messages
        private bool _isChatLogVisible = true; // Internal state for chat log messages
        public bool IsFrameVisible => _showFrame; // Read-only public accessor
        public bool IsSysMsgVisible => _isSysMsgVisible; // Read-only public accessor
        public bool IsChatLogVisible => _isChatLogVisible; // Read-only public accessor

        // --- 构造函数 ---
        public ChatLogWindow(int width = CHATLOG_WIDTH)
        {
            Width = width;
            _messages = new Dictionary<MessageType, List<ChatMessage>>();
            // _filters = new List<string>(); // 暂省略过滤器。

            // 为所有消息类型初始化列表。
            foreach (MessageType type in Enum.GetValues(typeof(MessageType)))
            {
                if (type != MessageType.Unknown)
                {
                    _messages[type] = new List<ChatMessage>();
                }
            }

            _showingLines = DEFAULT_SHOWING_LINES;
            _scrollOffset = 0;
            _currentViewType = MessageType.All;
            _showFrame = false;
            _backgroundAlpha = DEFAULT_BACK_ALPHA;
            Interactive = true; // Enable mouse interaction

            UpdateLayout(); // Initial layout calculation
        }

        public IEnumerable<string> GetPreloadTexturePaths() => s_chatLogTexturePaths;

        // --- 加载资源 ---
        public override async Task Load()
        {
            _font = GraphicsManager.Instance.Font; // Use default font
            // TODO：如果存在粗体字体则加载。
            // _fontBold = MuGame.Instance.Content.Load<SpriteFont>("Fonts/YourBoldFont");
            _fontBold = _font; // Fallback to default

            CalculateLineHeight(); // Calculate line height after loading font

            // --- 加载纹理 ---
            try
            {
                TextureLoader tl = TextureLoader.Instance;

                _texScrollTop = await tl.PrepareAndGetTexture("Interface/newui_scrollbar_up.tga") ?? GraphicsManager.Instance.Pixel;
                _texScrollMiddle = await tl.PrepareAndGetTexture("Interface/newui_scrollbar_m.tga") ?? GraphicsManager.Instance.Pixel;
                _texScrollBottom = await tl.PrepareAndGetTexture("Interface/newui_scrollbar_down.tga") ?? GraphicsManager.Instance.Pixel;
                _texScrollThumb = await tl.PrepareAndGetTexture("Interface/newui_scroll_on.tga") ?? GraphicsManager.Instance.Pixel;
                _texResizeHandle = await tl.PrepareAndGetTexture("Interface/newui_scrollbar_stretch.jpg") ?? GraphicsManager.Instance.Pixel;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ChatLogWindow] Error loading textures: {ex.Message}");
                // 使用默认像素作为兜底。
                _texScrollTop = _texScrollMiddle = _texScrollBottom = _texScrollThumb = _texResizeHandle = GraphicsManager.Instance.Pixel;
            }
            // --- 纹理加载结束 ---

            UpdateLayout(); // Recalculate layout after resources are loaded
            await base.Load();
        }

        // --- 公共控件方法 ---

        /// <summary>
        /// 将消息加入对应列表。后续网络数据也通过此入口写入。
        /// </summary>
        public void AddMessage(string senderId, string text, MessageType type)
        {
            if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(senderId)) return;
            if (!_messages.ContainsKey(type)) return; // Ignore unknown types

            // TODO：后续在此添加过滤逻辑（CheckFilterText）。
            // 原版 C++ 会为匹配过滤条件的传入聊天消息播放密语提示音。
            // 当前仅在启用对应选项时，为传入的密语消息播放提示音。
            // 实现过滤器并需要原版行为时，可调整此逻辑。
            if (type == MessageType.Whisper) // && (MuGame.Instance.GameOptions?.IsWhisperSoundEnabled ?? false)) // Assuming GameOptions exists and has this property
            {
                SoundController.Instance.PlayBuffer("Sound/iWhisper.wav");
            }


            // 文本过长时拆分为多行。
            List<ChatMessage> splitLines = SplitText(senderId, text, type);
            if (splitLines.Count == 0) return; // Nothing to add

            // 加入对应类型列表，除非当前查看“全部”。
            if (type != MessageType.All)
            {
                AddSplitLinesInternal(_messages[type], splitLines, MAX_MESSAGES_PER_TYPE);
                // 仅在该类型处于活动状态时更新滚动位置。
                if (_currentViewType == type)
                {
                    if (_scrollOffset == 0) ScrollToBottom(); // Auto-scroll if at bottom
                    UpdateScrollbar();
                }
            }

            // 始终加入“全部”列表。
            AddSplitLinesInternal(_messages[MessageType.All], splitLines, MAX_TOTAL_MESSAGES);
            // “全部”处于活动状态时更新滚动位置。
            if (_currentViewType == MessageType.All && type != MessageType.All)
            {
                if (_scrollOffset == 0) ScrollToBottom();
                UpdateScrollbar();
            }
            else if (_currentViewType == MessageType.All && type == MessageType.All)
            {
                if (_scrollOffset == 0) ScrollToBottom();
                UpdateScrollbar();
            }

        }

        // 按需添加控制可见状态的方法，由 ChatInputBoxControl 调用。
        public void ShowSystemMessages(bool show)
        {
            if (_isSysMsgVisible != show)
            {
                _isSysMsgVisible = show;
                // TODO：如果系统消息会根据此标志被过滤或隐藏，在此添加逻辑。
                Console.WriteLine($"[ChatLog] System Messages Visible set to: {show}");
            }
        }

        public void ShowChatLogMessages(bool show)
        {
            if (_isChatLogVisible != show)
            {
                _isChatLogVisible = show;
                // TODO：如果聊天消息会根据此标志被过滤或隐藏，在此添加逻辑。
                Console.WriteLine($"[ChatLog] Chat Log Messages Visible set to: {show}");
            }
        }

        /// <summary>
        /// 切换当前显示的消息类型。
        /// </summary>
        public void ChangeViewType(MessageType newType)
        {
            if (_messages.ContainsKey(newType) && _currentViewType != newType)
            {
                _currentViewType = newType;
                ScrollToBottom(); // Reset scroll when changing type
                UpdateScrollbar();
            }
        }

        /// <summary>
        /// 循环切换显示行数，对应原版 C++ 的 F4 或按钮操作。
        /// </summary>
        public void CycleSize()
        {
            int newLines = _showingLines + 3;
            if (newLines > MAX_SHOWING_LINES)
            {
                newLines = MIN_SHOWING_LINES;
            }
            SetShowingLines(newLines);
        }

        /// <summary>
        /// 设置指定的显示行数。
        /// </summary>
        public void SetShowingLines(int lines)
        {
            int newLinesClamped = Math.Clamp(lines, MIN_SHOWING_LINES, MAX_SHOWING_LINES);
            if (_showingLines != newLinesClamped)
            {
                _showingLines = newLinesClamped;
                ClampScrollOffset();
                UpdateLayout();
                UpdateScrollbar();
            }
        }

        /// <summary>
        /// 显示或隐藏边框，包括滚动条和拖动手柄。
        /// </summary>
        public void ShowFrame(bool show)
        {
            if (_showFrame != show)
            {
                _showFrame = show;
                UpdateLayout();
                if (!show)
                {
                    ScrollToBottom(); // Auto-scroll to bottom when hiding frame
                }
                UpdateScrollbar();
            }
        }

        /// <summary>
        /// 切换边框可见性。
        /// </summary>
        public void ToggleFrame() => ShowFrame(!_showFrame);

        /// <summary>
        /// 循环切换背景透明度，对应原版 C++ 按钮操作。
        /// </summary>
        public void CycleBackgroundAlpha()
        {
            _backgroundAlpha += 0.2f;
            if (_backgroundAlpha > 0.91f) // Safely more than 0.9f
            {
                _backgroundAlpha = 0.2f;
            }
        }

        /// <summary>
        /// 设置指定的背景透明度。
        /// </summary>
        public void SetBackgroundAlpha(float alpha)
        {
            _backgroundAlpha = Math.Clamp(alpha, 0f, 1f);
        }

        /// <summary>
        /// 按指定行数滚动视图，例如 PageUp 和 PageDown。
        /// </summary>
        public void ScrollLines(int lineDelta)
        {
            if (!_showFrame) return; // Only when frame is visible

            _scrollOffset += lineDelta;
            ClampScrollOffset();
            UpdateScrollbar();
        }

        /// <summary>
        /// 清除指定类型的消息。
        /// </summary>
        public void Clear(MessageType type)
        {
            if (_messages.ContainsKey(type))
            {
                _messages[type].Clear();
                if (type == _currentViewType)
                {
                    _scrollOffset = 0;
                    UpdateScrollbar();
                }
            }
        }

        /// <summary>
        /// 清除所有列表中的全部消息。
        /// </summary>
        public void ClearAll()
        {
            foreach (var list in _messages.Values)
            {
                list.Clear();
            }
            _scrollOffset = 0;
            UpdateScrollbar();
        }

        // --- 更新与绘制 ---

        public override void Update(GameTime gameTime)
        {
            if (Status != GameControlStatus.Ready || !Visible || _font == null) return;

            base.Update(gameTime); // Updates IsMouseOver among other things

            var mouse = MuGame.Instance.UiMouseState;
            var prevMouse = MuGame.Instance.PrevUiMouseState;

            _hoveredMessageGlobalIndex = -1; // Reset hover state

            bool mouseInInteractableArea = DisplayRectangle.Contains(mouse.Position) || (_showFrame && _resizeHandleArea.Contains(mouse.Position));

            // --- 鼠标输入处理 ---
            if (mouseInInteractableArea || _isDraggingScrollbar || _isDraggingResize)
            {
                // 鼠标滚轮，仅在主窗口中生效。
                if (DisplayRectangle.Contains(mouse.Position) && mouse.ScrollWheelValue != prevMouse.ScrollWheelValue)
                {
                    int wheelDelta = mouse.ScrollWheelValue - prevMouse.ScrollWheelValue; // positive when wheel up
                    int lines = wheelDelta / SCROLL_WHEEL_STEP;
                    if (lines == 0)
                        lines = Math.Sign(wheelDelta); // at least one line

                    _scrollOffset += lines; // positive -> scroll up (older messages)
                    ClampScrollOffset();
                    UpdateScrollbar();
                    Scene?.SetMouseInputConsumed(); // prevent world zoom while scrolling chat
                }

                // 边框交互，仅在自身可见时生效。
                if (_showFrame)
                {
                    HandleScrollbarInteraction(mouse, prevMouse);
                    HandleResizeInteraction(mouse, prevMouse);
                }

                // 鼠标悬停消息并右键单击，仅在未拖动界面时生效。
                if (DisplayRectangle.Contains(mouse.Position) && !_isDraggingScrollbar && !_isDraggingResize)
                {
                    DetectHoveredMessage(mouse.Position);

                    // 占位实现：处理右键密语操作。
                    if (_hoveredMessageGlobalIndex != -1 && mouse.RightButton == ButtonState.Pressed && prevMouse.RightButton == ButtonState.Released)
                    {
                        var msgList = _messages[_currentViewType];
                        if (_hoveredMessageGlobalIndex < msgList.Count)
                        {
                            ChatMessage msg = msgList[_hoveredMessageGlobalIndex];
                            // 检查该消息类型是否允许发送密语。
                            if (!string.IsNullOrEmpty(msg.SenderID) && msg.Type != MessageType.System && msg.Type != MessageType.Error && msg.Type != MessageType.Unknown)
                            {
                                // TODO：调用 ChatInputBox 中的方法设置密语目标。
                                Console.WriteLine($"[ChatLog] PLACEHOLDER: Set Whisper Target -> {msg.SenderID}");
                            }
                        }
                    }
                }
            }
            else
            {
                // 鼠标离开区域时停止拖动。
                if (_isDraggingScrollbar && mouse.LeftButton == ButtonState.Released) _isDraggingScrollbar = false;
                if (_isDraggingResize && mouse.LeftButton == ButtonState.Released) _isDraggingResize = false;
            }
        }

        public override void Draw(GameTime gameTime)
        {
            if (Status != GameControlStatus.Ready || !Visible || _font == null)
                return;

            var spriteBatch = GraphicsManager.Instance.Sprite;
            var currentMsgList = _messages[_currentViewType];
            int totalLinesInView = currentMsgList.Count;

            float startY = DisplayRectangle.Y + WND_TOP_BOTTOM_EDGE;
            float startX = DisplayRectangle.X + WND_LEFT_RIGHT_EDGE;
            float clientWidth = CalculateClientWidth();

            // 1. 绘制背景，仅在边框可见时执行。
            if (_showFrame)
            {
                Color bg = new Color(0, 0, 0) * _backgroundAlpha;
                spriteBatch.Draw(GraphicsManager.Instance.Pixel, DisplayRectangle, bg);
            }

            // 2. 绘制消息。
            if (totalLinesInView > 0 && _lineHeight > 0)
            {
                int first = Math.Max(0, totalLinesInView - _showingLines - _scrollOffset);
                int last = Math.Min(totalLinesInView - 1, first + _showingLines - 1);
                float y = startY;

                // 消息数量少于可用空间时底部对齐。
                int drawCount = last - first + 1;
                if (drawCount < _showingLines)
                    y += (_showingLines - drawCount) * _lineHeight;

                for (int i = first; i <= last; i++)
                {
                    var msg = currentMsgList[i];
                    var font = msg.Type == MessageType.GM ? _fontBold : _font;
                    var text = msg.DisplayText;
                    var textPos = new Vector2(startX, y);
                    var txtCol = GetMessageColor(msg.Type);
                    var bgCol = GetMessageBackgroundColor(msg.Type, _showFrame);

                    // 如果存在消息背景则绘制。
                    if (bgCol.A > 0)
                    {
                        // MeasureString 可能较慢，可考虑缓存或估算。
                        float textWidth = font.MeasureString(text).ToNumerics().X * _fontScale;
                        float bgWidth = Math.Min(clientWidth, textWidth);
                        spriteBatch.Draw(GraphicsManager.Instance.Pixel,
                                new Rectangle((int)textPos.X, (int)textPos.Y, (int)bgWidth, (int)_lineHeight),
                                bgCol);
                    }

                    // 悬停效果，仅在边框可见时显示。
                    if (_showFrame && i == _hoveredMessageGlobalIndex)
                    {
                        // 始终绘制悬停高亮，用于测试。
                        var hoverRect = new Rectangle(
                            (int)startX, (int)y,
                            (int)clientWidth, (int)_lineHeight);
                        spriteBatch.Draw(GraphicsManager.Instance.Pixel, hoverRect, new Color(30, 30, 30, 180));
                        txtCol = new Color(255, 128, 255); // Hover text color
                    }

                    // 绘制文本。
                    spriteBatch.DrawString(font, text, textPos, txtCol, 0f, Vector2.Zero, _fontScale, SpriteEffects.None, 0f);

                    y += _lineHeight;
                }
            }

            // 3. 绘制边框，仅在可见时执行。
            if (_showFrame)
            {
                DrawScrollbar(spriteBatch);
                DrawResizeHandle(spriteBatch);
            }
        }

        // --- 私有辅助方法 ---

        private void CalculateLineHeight()
        {
            if (_font != null)
            {
                _lineHeight = (_font.LineSpacing + FONT_LEADING) * _fontScale;
            }
            else
            {
                _lineHeight = LINE_HEIGHT_FALLBACK; // Fallback value
            }
        }

        private float CalculateClientWidth()
        {
            float clientWidth = Width - (WND_LEFT_RIGHT_EDGE * 2);
            if (_showFrame)
            {
                clientWidth -= SCROLL_BAR_WIDTH + WND_LEFT_RIGHT_EDGE;
            }
            return Math.Max(10, clientWidth); // Minimum width
        }

        private void HandleScrollbarInteraction(MouseState mouse, MouseState prevMouse)
        {
            if (_scrollBarArea.IsEmpty) return;

            bool hoverScrollTrack = _scrollBarArea.Contains(mouse.Position);
            bool hoverThumb = !_scrollThumbArea.IsEmpty && _scrollThumbArea.Contains(mouse.Position);

            if (mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton == ButtonState.Released && hoverThumb)
            {
                _isDraggingScrollbar = true;
                _dragStartOffsetY = mouse.Y - _scrollThumbArea.Y;
            }
            else if (_isDraggingScrollbar && mouse.LeftButton == ButtonState.Pressed)
            {
                float trackHeight = _scrollBarArea.Height - SCROLL_BTN_HEIGHT;
                if (trackHeight <= 0) { _isDraggingScrollbar = false; return; }

                float newThumbTopY = mouse.Y - _dragStartOffsetY;
                float clampedThumbTopY = Math.Clamp(newThumbTopY, _scrollBarArea.Y, _scrollBarArea.Y + trackHeight);

                // 此处调整：先根据位置计算 scrollRatio，再取反。
                float visualScrollRatio = (clampedThumbTopY - _scrollBarArea.Y) / trackHeight;
                float logicalScrollRatio = 1.0f - visualScrollRatio; // Invert ratio

                int maxScrollOffset = Math.Max(0, _messages[_currentViewType].Count - _showingLines);
                _scrollOffset = (int)Math.Round(maxScrollOffset * logicalScrollRatio); // Use inverted ratio

                ClampScrollOffset();
                UpdateScrollbar(); // Update the visual thumb position
            }
            else if (_isDraggingScrollbar && mouse.LeftButton == ButtonState.Released)
            {
                _isDraggingScrollbar = false;
            }
            else if (hoverScrollTrack && !hoverThumb && mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton == ButtonState.Released)
            {
                int lineDelta = _showingLines;
                // 点击滑块上方，即视觉位置更低处，向上滚动。
                // 点击滑块下方，即视觉位置更高处，向下滚动。
                _scrollOffset += (mouse.Y > _scrollThumbArea.Center.Y) ? lineDelta : -lineDelta; // Corrected Y check relative to thumb
                ClampScrollOffset();
                UpdateScrollbar();
            }
        }

        private void HandleResizeInteraction(MouseState mouse, MouseState prevMouse)
        {
            if (_resizeHandleArea.IsEmpty) return;
            bool hoverResize = _resizeHandleArea.Contains(mouse.Position);

            // 目前点击拖动手柄即调整大小，行为与 F4 相同。
            if (hoverResize && mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton == ButtonState.Released)
            {
                CycleSize();
                // 按下 F4 或点击按钮时由 ChatInputBoxControl 播放音效。
            }
            // 如需拖动逻辑可在此添加。
            else if (_isDraggingResize && mouse.LeftButton == ButtonState.Pressed) { }
            else if (_isDraggingResize && mouse.LeftButton == ButtonState.Released) { _isDraggingResize = false; }
            else if (hoverResize && mouse.LeftButton == ButtonState.Pressed && prevMouse.LeftButton != ButtonState.Pressed)
            {
                _isDraggingResize = true; // Start dragging if clicked
            }
        }

        private void DetectHoveredMessage(Point mousePos)
        {
            if (_lineHeight <= 0) return;

            float clientWidth = CalculateClientWidth();
            float areaStartY = DisplayRectangle.Y + WND_TOP_BOTTOM_EDGE;
            float lineStartX = DisplayRectangle.X + WND_LEFT_RIGHT_EDGE;

            var currentMsgList = _messages[_currentViewType];
            int totalLinesInView = currentMsgList.Count;
            int firstVisibleLineGlobalIndex = Math.Max(0, totalLinesInView - _showingLines - _scrollOffset);
            int actualMessagesToDraw = Math.Max(0, Math.Min(_showingLines, totalLinesInView - firstVisibleLineGlobalIndex));

            float drawingStartY = areaStartY;
            if (actualMessagesToDraw < _showingLines)
            {
                drawingStartY += (_showingLines - actualMessagesToDraw) * _lineHeight;
            }
            float drawingEndY = drawingStartY + actualMessagesToDraw * _lineHeight;

            if (mousePos.Y >= drawingStartY && mousePos.Y < drawingEndY && mousePos.X >= lineStartX && mousePos.X < lineStartX + clientWidth)
            {
                int relativeIndex = (int)((mousePos.Y - drawingStartY) / _lineHeight);
                int globalIndex = firstVisibleLineGlobalIndex + relativeIndex;
                if (globalIndex >= 0 && globalIndex < totalLinesInView)
                {
                    _hoveredMessageGlobalIndex = globalIndex;
                    return; // Found
                }
            }
            // 未找到目标或鼠标位于 X 范围之外。
            _hoveredMessageGlobalIndex = -1;
        }

        // 添加分行并裁剪列表。
        private void AddSplitLinesInternal(List<ChatMessage> list, List<ChatMessage> linesToAdd, int maxSize)
        {
            list.AddRange(linesToAdd);
            int removeCount = list.Count - maxSize;
            if (removeCount > 0)
            {
                list.RemoveRange(0, removeCount);
                // 当前视图列表被裁剪时调整偏移。
                if (list == _messages[_currentViewType])
                {
                    _scrollOffset -= removeCount;
                }
            }
            // 裁剪后限制范围，因为偏移可能变为负数。
            if (list == _messages[_currentViewType])
            {
                ClampScrollOffset();
            }
        }


        private void ScrollToBottom()
        {
            _scrollOffset = 0;
            // 此处无需调用 UpdateScrollbar，AddMessage 完成后会再调用。
        }

        private void ClampScrollOffset()
        {
            if (!_messages.ContainsKey(_currentViewType)) return;
            int maxScrollOffset = Math.Max(0, _messages[_currentViewType].Count - _showingLines);
            _scrollOffset = Math.Clamp(_scrollOffset, 0, maxScrollOffset);
        }

        private void UpdateLayout()
        {
            CalculateLineHeight(); // Ensure line height is up to date
            if (_lineHeight <= 0) return; // Cannot layout without line height

            // --- 变更：记录旧高度 ---
            int oldHeight = ViewSize.Y;

            // 根据行数计算新尺寸。
            int newHeight = (int)(_lineHeight * _showingLines) + WND_TOP_BOTTOM_EDGE * 2;
            ViewSize = new Point(Width, newHeight);
            ControlSize = ViewSize; // Sync ControlSize

            // --- 变更：计算高度差 ---
            int deltaHeight = newHeight - oldHeight;

            // --- 变更：调整 Y 以固定底边 ---
            // 高度增加（deltaHeight > 0）时上移窗口，即减小 Y。
            // 高度减少（deltaHeight < 0）时下移窗口，即增大 Y。
            Y -= deltaHeight; // Adjust upper-edge Y

            // --- 更新交互区域（滚动条和拖动手柄） ---
            // 这些计算已使用更新后的 DisplayRectangle，其中包含新的 Y 和 ViewSize。
            if (_showFrame)
            {
                int scrollX = DisplayRectangle.X + Width - WND_LEFT_RIGHT_EDGE - SCROLL_BAR_WIDTH;
                int scrollY = DisplayRectangle.Y + WND_TOP_BOTTOM_EDGE;
                int scrollHeight = DisplayRectangle.Height - WND_TOP_BOTTOM_EDGE * 2;
                _scrollBarArea = new Rectangle(scrollX, scrollY, SCROLL_BAR_WIDTH, scrollHeight);

                int resizeX = DisplayRectangle.X;
                // 拖动手柄始终位于窗口上边缘之上。
                int resizeY = DisplayRectangle.Y - RESIZING_BTN_HEIGHT;
                _resizeHandleArea = new Rectangle(resizeX, resizeY, Width, RESIZING_BTN_HEIGHT);

                UpdateScrollbar(); // Update thumb position based on new layout
            }
            else
            {
                _scrollBarArea = Rectangle.Empty;
                _scrollThumbArea = Rectangle.Empty;
                _resizeHandleArea = Rectangle.Empty;
            }
        }

        private void UpdateScrollbar()
        {
            if (!_showFrame || _scrollBarArea.Height <= 0)
            {
                _scrollThumbArea = Rectangle.Empty;
                return;
            }

            int totalLines = _messages[_currentViewType].Count;
            int maxScrollOffset = Math.Max(0, totalLines - _showingLines);
            float scrollRatio = (maxScrollOffset == 0) ? 0 : (float)_scrollOffset / maxScrollOffset;

            int trackHeight = _scrollBarArea.Height - SCROLL_BTN_HEIGHT;

            if (trackHeight <= 0)
            {
                _scrollThumbArea = Rectangle.Empty;
                return;
            }

            int thumbTopY = _scrollBarArea.Y + (int)(trackHeight * (1.0f - scrollRatio)); // Inverted ratio

            int thumbX = _scrollBarArea.X - 4; // Adjust to C++ positions

            _scrollThumbArea = new Rectangle(thumbX, thumbTopY, SCROLL_BTN_WIDTH, SCROLL_BTN_HEIGHT);
        }

        private Color GetMessageColor(MessageType type)
        {
            // 文本颜色与原版 C++ 保持一致。
            switch (type)
            {
                case MessageType.Whisper: return Color.Black;
                case MessageType.System: return new Color(100, 150, 255);
                case MessageType.Error: return new Color(255, 30, 0);
                case MessageType.Chat: return new Color(205, 220, 239);
                case MessageType.Party: return Color.Black;
                case MessageType.Guild: return Color.Black;
                case MessageType.Union: return Color.Black;
                case MessageType.Gens: return Color.Black;
                case MessageType.GM: return new Color(250, 200, 50);
                case MessageType.Info: return Color.Goldenrod; // For GoldenCenter etc.
                default: return Color.White;
            }
        }

        private Color GetMessageBackgroundColor(MessageType type, bool frameVisible)
        {
            // 消息背景颜色与原版 C++ 保持一致。
            byte chatAlpha = (byte)(frameVisible ? 100 : 150);
            switch (type)
            {
                case MessageType.Whisper: return new Color(255, 200, 50, 150);
                case MessageType.System: return new Color(0, 0, 0, 150);
                case MessageType.Error: return new Color(0, 0, 0, 150);
                case MessageType.Chat: return new Color(0, 0, 0, (int)chatAlpha);
                case MessageType.Party: return new Color(0, 200, 255, 150);
                case MessageType.Guild: return new Color(0, 255, 150, 200);
                case MessageType.Union: return new Color(200, 200, 0, 200);
                case MessageType.Gens: return new Color(150, 200, 100, 200);
                case MessageType.GM: return new Color(30, 30, 30, 200);
                case MessageType.Info: return Color.Transparent; // Info usually has no background
                default: return Color.Transparent;
            }
        }

        private List<ChatMessage> SplitText(string senderId, string text, MessageType type)
        {
            var lines = new List<ChatMessage>();
            string originalText = text ?? string.Empty; // Preserve the original text
            string currentSenderId = senderId;

            if (_font == null) // If font not loaded
            {
                if (!string.IsNullOrEmpty(currentSenderId) || !string.IsNullOrEmpty(originalText))
                    lines.Add(new ChatMessage(currentSenderId, originalText, type));
                return lines;
            }

            float maxLineWidth = CalculateClientWidth();
            string remainingText = originalText;

            while (true)
            {
                string prefix = "";
                float prefixWidth = 0f;
                if (!string.IsNullOrEmpty(currentSenderId))
                {
                    prefix = $"{currentSenderId} : ";
                    prefixWidth = _font.MeasureString(prefix).ToNumerics().X * _fontScale;
                }

                float availableWidth = maxLineWidth - prefixWidth;
                string lineContent;

                // 如果没有剩余文本但存在发送者，则添加一条仅含发送者的空行。
                if (string.IsNullOrEmpty(remainingText))
                {
                    if (!string.IsNullOrEmpty(currentSenderId))
                    {
                        lines.Add(new ChatMessage(currentSenderId, string.Empty, type));
                    }
                    break;
                }

                Vector2 measuredSize = _font.MeasureString(remainingText).ToNumerics() * _fontScale;

                if (measuredSize.X <= availableWidth)
                {
                    // 完整文本可以容纳。
                    lineContent = remainingText;
                    remainingText = string.Empty;
                }
                else
                {
                    // 需要拆分。
                    int splitIndex = -1;
                    for (int i = remainingText.Length - 1; i >= 0; i--)
                    {
                        string sub = remainingText.Substring(0, i + 1);
                        if (_font.MeasureString(sub).ToNumerics().X * _fontScale <= availableWidth)
                        {
                            int lastSpace = sub.LastIndexOf(' ');
                            // 如果空格位置不会回退太远，优先在空格处换行。
                            splitIndex = (lastSpace > 0 && (i - lastSpace < 15)) ? lastSpace : i + 1;
                            break;
                        }
                    }

                    if (splitIndex <= 0)
                    {
                        // 查找最后一个能够容纳的字符。
                        for (int k = 1; k < remainingText.Length; k++)
                        {
                            if (_font.MeasureString(remainingText.Substring(0, k)).X * _fontScale > availableWidth)
                            {
                                splitIndex = k - 1;
                                break;
                            }
                        }
                        if (splitIndex <= 0) splitIndex = 1; // At least one character
                    }

                    lineContent = remainingText.Substring(0, splitIndex);
                    remainingText = remainingText.Substring(splitIndex).TrimStart();
                }

                lines.Add(new ChatMessage(currentSenderId, lineContent.TrimEnd(), type));
                currentSenderId = string.Empty; // Subsequent lines have no sender

                if (string.IsNullOrEmpty(remainingText)) break;
            }

            return lines;
        }

        // 绘制滚动条和拖动手柄。
        private void DrawScrollbar(SpriteBatch spriteBatch)
        {
            if (_scrollBarArea.IsEmpty) return;

            Color barColor = Color.White; // Use textures, so white tint
            Color thumbColor = _isDraggingScrollbar ? new Color(0.7f, 0.7f, 0.7f) : Color.White;

            int scrollX = _scrollBarArea.X;
            int scrollY = _scrollBarArea.Y;
            int scrollW = _scrollBarArea.Width;
            int scrollH = _scrollBarArea.Height;

            int topH = _texScrollTop?.Height ?? 3;
            int botH = _texScrollBottom?.Height ?? 3;
            int midScrollPartH = _texScrollMiddle?.Height ?? 15;
            int midAreaH = Math.Max(0, scrollH - topH - botH);

            // 顶部。
            if (_texScrollTop != null)
                spriteBatch.Draw(_texScrollTop, new Rectangle(scrollX, scrollY, scrollW, topH), barColor);

            // 中部，平铺绘制。
            if (_texScrollMiddle != null && midAreaH > 0 && midScrollPartH > 0)
            {
                Rectangle middleSourceRect = new Rectangle(0, 0, _texScrollMiddle.Width, _texScrollMiddle.Height);
                for (int yOffset = 0; yOffset < midAreaH; yOffset += midScrollPartH)
                {
                    int currentPartH = Math.Min(midScrollPartH, midAreaH - yOffset);
                    Rectangle destRect = new Rectangle(scrollX, scrollY + topH + yOffset, scrollW, currentPartH);
                    Rectangle sourceRect = new Rectangle(middleSourceRect.X, middleSourceRect.Y, middleSourceRect.Width, (int)(middleSourceRect.Height * ((float)currentPartH / midScrollPartH)));
                    spriteBatch.Draw(_texScrollMiddle, destRect, sourceRect, barColor);
                }
            }

            // 底部。
            if (_texScrollBottom != null)
                spriteBatch.Draw(_texScrollBottom, new Rectangle(scrollX, scrollY + topH + midAreaH, scrollW, botH), barColor);

            // 滑块。
            if (!_scrollThumbArea.IsEmpty && _texScrollThumb != null)
            {
                spriteBatch.Draw(_texScrollThumb, _scrollThumbArea, thumbColor);
            }
        }

        private void DrawResizeHandle(SpriteBatch spriteBatch)
        {
            if (_resizeHandleArea.IsEmpty || _texResizeHandle == null) return;
            Color handleColor = _isDraggingResize ? new Color(0.7f, 0.7f, 0.7f) : Color.White;
            spriteBatch.Draw(_texResizeHandle, _resizeHandleArea, handleColor);
        }

        public override bool ProcessMouseScroll(int scrollDelta)
        {
            if (!Visible || !IsMouseOver) return false; // not handled if not visible or mouse not over

            // 检查鼠标是否位于滚动条区域；这里不是独立的 _scrollBar 控件，而是内部区域和逻辑。
            if (_showFrame && !_scrollBarArea.IsEmpty && _scrollBarArea.Contains(MuGame.Instance.UiMouseState.Position))
            {
                int lines = scrollDelta / SCROLL_WHEEL_STEP;
                if (lines == 0)
                    lines = Math.Sign(scrollDelta);
                // 鼠标悬停在滑块上时视为已处理，模拟滚动条逻辑。
                if (!_scrollThumbArea.IsEmpty && _scrollThumbArea.Contains(MuGame.Instance.UiMouseState.Position))
                {
                    // 模拟滑块滚动：每个滚轮事件滚动一行。
                    _scrollOffset += lines; // one line per wheel step
                    ClampScrollOffset();
                    UpdateScrollbar();
                    return true;
                }
                // 位于滚动条上但不在滑块上时仍视为已处理。
                _scrollOffset += lines; // one line per wheel step
                ClampScrollOffset();
                UpdateScrollbar();
                return true;
            }
            // 不在滚动条上时按主内容区域处理。
            int linesOutside = scrollDelta / SCROLL_WHEEL_STEP;
            if (linesOutside == 0)
                linesOutside = Math.Sign(scrollDelta);
            _scrollOffset += linesOutside; // Wheel delta positive = scroll up (older messages)
            ClampScrollOffset();
            UpdateScrollbar();
            return true; // scroll handled
        }
    }
}
