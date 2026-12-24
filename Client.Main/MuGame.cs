using Client.Main.Configuration;
using Client.Main.Content;
using Client.Main.Controllers;
using Client.Main.Controls;
using Client.Main.Core.Client;
using Client.Main.Data;
using Client.Main.Graphics;
using Client.Main.Networking;
using Client.Main.Networking.PacketHandling.Handlers;
using Client.Main.Scenes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Client.Main.MathTypes;
using System.Numerics;
using Game = Microsoft.Xna.Framework.Game;
using GameTime = Microsoft.Xna.Framework.GameTime;
using GraphicsDeviceManager = Microsoft.Xna.Framework.GraphicsDeviceManager;
using GameWindow = Microsoft.Xna.Framework.GameWindow;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;


namespace Client.Main
{
    public class MuGame : Game
    {
        private const string LocalSettingsFileName = "appsettings.local.json";
        // 静态字段。
        private static Controllers.TaskScheduler _taskScheduler;
        private static readonly ConcurrentQueue<IMainThreadAction> _mainThreadActions = new ConcurrentQueue<IMainThreadAction>();

        private interface IMainThreadAction
        {
            void Invoke();
        }

        private sealed class QueuedAction : IMainThreadAction
        {
            private readonly Action _action;

            public QueuedAction(Action action) => _action = action ?? throw new ArgumentNullException(nameof(action));

            public void Invoke() => _action();
        }

        private sealed class QueuedAction<TState> : IMainThreadAction
        {
            private readonly Action<TState> _action;
            private readonly TState _state;

            public QueuedAction(Action<TState> action, TState state)
            {
                _action = action ?? throw new ArgumentNullException(nameof(action));
                _state = state;
            }

            public void Invoke() => _action(_state);
        }

        // 静态属性。
        public static MuGame Instance { get; private set; }
        public static Random Random { get; } = new Random();
        public static IConfiguration AppConfiguration { get; private set; }
        public static ILoggerFactory AppLoggerFactory { get; private set; }
        public static MuOnlineSettings AppSettings { get; private set; }
        public static NetworkManager Network { get; private set; }
        public static string ConfigDirectory { get; private set; }
        public static string LocalSettingsPath => Path.Combine(ConfigDirectory ?? AppContext.BaseDirectory, LocalSettingsFileName);
        public static Controllers.TaskScheduler TaskScheduler => _taskScheduler;
        public static int FrameIndex { get; private set; }

        // 实例字段。
        private readonly GraphicsDeviceManager _graphics;
        private ILogger _logger = AppLoggerFactory?.CreateLogger<MuGame>();
        private bool _networkDisposed = false;
        private float _scaleFactor;
        private bool _effectCacheValid = false;
        private Point _lastEffectTargetSize;
        private Matrix4x4 _cachedEffectOrtho;
        private Vector2 _cachedEffectResolution;
        private Vector2 _lastValidMouseInBackBuffer;

        // 公共实例属性。
        public BaseScene ActiveScene { get; private set; }
        public int Width => _graphics.PreferredBackBufferWidth;
        public int Height => _graphics.PreferredBackBufferHeight;
        public GameWindow GameWindow => this.Window;
        public MouseState PrevMouseState { get; private set; }
        public MouseState Mouse { get; set; }
        public MouseState PrevUiMouseState { get; private set; }
        public MouseState UiMouseState { get; private set; }
        public Point UiMousePosition { get; private set; }
        public KeyboardState PrevKeyboard { get; private set; }
        public KeyboardState Keyboard { get; private set; }
        public TouchCollection PrevTouchState { get; private set; }
        public TouchCollection Touch { get; private set; }
        public Point UiTouchPosition { get; private set; }
        public Ray MouseRay { get; private set; }
        /// <summary>
        /// 转换到后台缓冲区空间的鼠标位置，用于三维射线检测。
        /// 在无边框全屏模式下，窗口尺寸可能与后台缓冲区尺寸不同。
        /// </summary>
        public Vector2 MouseInBackBuffer { get; private set; }
        public GameTime GameTime { get; private set; }
        public DepthStencilState DisableDepthMask { get; } = new DepthStencilState
        {
            DepthBufferEnable = true,
            DepthBufferWriteEnable = false
        };

        // 构造函数。
        public MuGame()
        {
            Instance = this;

            CoreRuntime.AppLoggerFactory = AppLoggerFactory;
            CoreRuntime.ScheduleOnMainThread = ScheduleOnMainThread;
            Core.Utilities.NpcTypeScanner.EnsureScanned();

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            _graphics = new GraphicsDeviceManager(this)
            {
                PreferredBackBufferWidth = 1280,
                PreferredBackBufferHeight = 720,
                PreferMultiSampling = Constants.MSAA_ENABLED,
                HardwareModeSwitch = false // Required for dynamic resolution changes at runtime
            };

            if (OperatingSystem.IsAndroid())
            {
                _graphics.IsFullScreen = true;
                _graphics.SupportedOrientations = Microsoft.Xna.Framework.DisplayOrientation.LandscapeLeft | Microsoft.Xna.Framework.DisplayOrientation.LandscapeRight;
                _graphics.SynchronizeWithVerticalRetrace = true;
                // 屏幕尺寸将在 Initialize() 中通过 GraphicsAdapter 配置。
                IsFixedTimeStep = false;
                TargetElapsedTime = TimeSpan.FromMilliseconds(16.67);
            }
            else if (OperatingSystem.IsIOS())
            {
                _graphics.IsFullScreen = true;
                _graphics.SynchronizeWithVerticalRetrace = true;
                IsFixedTimeStep = false;
                TargetElapsedTime = TimeSpan.FromMilliseconds(16.67);
            }
            else if (Constants.UNLIMITED_FPS)
            {
                _graphics.SynchronizeWithVerticalRetrace = false;
                IsFixedTimeStep = false;
                TargetElapsedTime = TimeSpan.FromMilliseconds(1);
            }

            _graphics.GraphicsProfile = GraphicsProfile.HiDef;
            _graphics.PreferredBackBufferFormat = SurfaceFormat.Color;
            _graphics.ApplyChanges();

            // UiScaler 配置已移至 Initialize()，因为构造函数中的 Window.ClientBounds 可能无效。

            Content.RootDirectory = "Content";

            // 注册游戏退出处理器，包括关闭按钮、Alt+F4 等。
            // 以确保正确清理资源并终止进程。
            this.Exiting += OnGameExiting;
        }

        /// <summary>
        /// 安排一个操作在下一个 Update 周期的主游戏线程上执行。
        /// </summary>
        /// <param name="action">要执行的操作。</param>
        public static void ScheduleOnMainThread(Action action)
        {
            if (action != null)
            {
                _mainThreadActions.Enqueue(new QueuedAction(action));
            }
        }

        /// <summary>
        /// 安排一个有状态操作在主游戏线程上执行，且不创建闭包。
        /// </summary>
        public static void ScheduleOnMainThread<TState>(Action<TState> action, TState state)
        {
            if (action != null)
            {
                _mainThreadActions.Enqueue(new QueuedAction<TState>(action, state));
            }
        }

        private static bool ValidateSettings(MuOnlineSettings settings, ILogger logger)
        {
            // 复用 MuOnlineConsole 的 App.axaml.cs 中的校验逻辑。
            // 确保已为 TargetProtocolVersion 添加必要的 using。
            if (settings == null) { logger.LogError("❌ Failed to load config from 'MuOnlineSettings'."); return false; }
            bool isValid = true;
            if (string.IsNullOrWhiteSpace(settings.ConnectServerHost) || settings.ConnectServerPort == 0) { logger.LogError("❌ Connect Server host/port invalid."); isValid = false; }
            if (string.IsNullOrWhiteSpace(settings.ProtocolVersion) || !Enum.TryParse<TargetProtocolVersion>(settings.ProtocolVersion, true, out _)) // Case-insensitive parse
            { logger.LogError("❌ ProtocolVersion '{V}' invalid. Valid: {Vs}", settings.ProtocolVersion, string.Join(", ", Enum.GetNames<TargetProtocolVersion>())); isValid = false; }
            if (string.IsNullOrWhiteSpace(settings.ClientVersion)) { logger.LogWarning("⚠️ ClientVersion not set."); }
            if (string.IsNullOrWhiteSpace(settings.ClientSerial)) { logger.LogWarning("⚠️ ClientSerial not set."); }
            if (settings.Graphics == null)
            {
                logger.LogError("❌ Graphics settings missing from configuration.");
                isValid = false;
            }
            else
            {
                if (settings.Graphics.Width <= 0 || settings.Graphics.Height <= 0)
                {
                    logger.LogError("❌ Graphics resolution {W}x{H} invalid.", settings.Graphics.Width, settings.Graphics.Height);
                    isValid = false;
                }

                if (settings.Graphics.UiVirtualWidth <= 0 || settings.Graphics.UiVirtualHeight <= 0)
                {
                    logger.LogError("❌ UI virtual resolution {W}x{H} invalid.", settings.Graphics.UiVirtualWidth, settings.Graphics.UiVirtualHeight);
                    isValid = false;
                }
            }
            return isValid;
        }

        public static void DisposeInstance()
        {
            if (Instance != null)
            {
                Instance.Dispose();
                Instance = null;
            }
        }

        // 公共实例方法。
        public void ChangeScene<T>() where T : BaseScene, new()
        {
            if (typeof(T) == typeof(GameScene))
            {
                // GameScene 不应再调用此代码。
                // 可以抛出异常或记录警告。
                throw new InvalidOperationException("GameScene requires parameters. Use ChangeScene(BaseScene newScene) instead.");
            }
            _logger.LogInformation(">>> ChangeScene<{SceneType}>() called (generic)", typeof(T).Name);
            BaseScene newScene = new T(); // Creating an instance using the parameterless constructor
            ChangeSceneInternal(newScene); // Calling the helper method
        }

        // 新增接受场景实例的方法。
        public void ChangeScene(BaseScene newScene)
        {
            if (newScene == null)
            {
                _logger.LogError("Attempted to change scene to a null instance.");
                throw new ArgumentNullException(nameof(newScene));
            }
            _logger.LogInformation(">>> ChangeScene(BaseScene newScene) called with scene type: {SceneType}", newScene.GetType().Name);
            ChangeSceneInternal(newScene); // Calling the helper method
        }

        // 受保护实例方法。
        /// <summary>
        /// 在移动平台上使用 GraphicsAdapter 获取实际屏幕尺寸。
        /// </summary>
        private Point GetActualScreenSize()
        {
            if (OperatingSystem.IsAndroid() || OperatingSystem.IsIOS())
            {
                // 使用 GraphicsAdapter 获取实际显示尺寸。
                var adapter = base.GraphicsDevice?.Adapter ?? GraphicsAdapter.DefaultAdapter;
                if (adapter != null)
                {
                    var displayMode = adapter.CurrentDisplayMode;
                    return new Point(displayMode.Width, displayMode.Height);
                }

                // 回退到配置的尺寸。
                return new Point(_graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
            }
            else
            {
                return new Point(_graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
            }
        }

        protected override void Initialize()
        {
            var fullPath = Path.GetFullPath(Constants.SETTINGS_PATH);
            ConfigDirectory = Path.GetDirectoryName(fullPath)!;
            AppConfiguration = new ConfigurationBuilder()
                .SetBasePath(ConfigDirectory)
                .AddJsonFile(Constants.SETTINGS_PATH, optional: false, reloadOnChange: true)
                .AddJsonFile(LocalSettingsFileName, optional: true, reloadOnChange: true)
                .Build();

            // --- 日志配置 ---
            AppLoggerFactory = LoggerFactory.Create(builder =>
            {
                builder.ClearProviders();
                // 根据 appsettings.json 配置日志。
                builder.AddConfiguration(AppConfiguration.GetSection("Logging"));
                // 添加控制台日志记录器，也可添加调试或文件日志记录器。
                builder.AddSimpleConsole(options =>
                {
                    AppConfiguration.GetSection("Logging:SimpleConsole").Bind(options);
                    options.IncludeScopes = true; // Optional: Include scopes if you use them
                });
            });

            _logger = AppLoggerFactory.CreateLogger<MuGame>();
            var bootLogger = AppLoggerFactory.CreateLogger("MuGame.Boot"); // Logger for startup

            // --- 加载设置 ---
            AppSettings = AppConfiguration.GetSection("MuOnlineSettings").Get<MuOnlineSettings>();
            if (AppSettings == null || !ValidateSettings(AppSettings, bootLogger)) // Add validation
            {
                bootLogger.LogCritical("❌ Invalid application settings found in appsettings.json. Shutting down.");
#if !IOS
                Exit(); // Stop the game if settings are invalid
#endif
                return;
            }
            bootLogger.LogInformation("✅ Configuration loaded.");

            // --- 初始化网络管理器 ---
            // 需要 CharacterState 和 ScopeManager，当前先创建基础实例。
            // 后续可考虑在更集中的位置统一管理。
            var characterState = new CharacterState(AppLoggerFactory);
            var scopeManager = new ScopeManager(AppLoggerFactory, characterState);
            Network = new NetworkManager(
                AppLoggerFactory,
                new MuOnlineSettingsAdapter(AppSettings),
                characterState,
                scopeManager,
                new MonoGameSceneNavigator(),
                new MonoGameUiNotifier(),
                new MonoGameGameWindowApi());

            // 注册仍位于 Client.Main 的引擎侧数据包处理器，
            // 包括视野与世界、角色外观、聊天气泡、任务和商店界面。
            // 注册顺序很重要：CharacterDataHandler 必须先于 ScopeHandler 注册，
            // 这样 0x16 处理器中 ExperienceGained 与 AddMonstersToScope 才能保持
            // 原有的优先级。
            Network.RegisterPlatformPacketHandlers(new IGamePacketHandler[]
            {
                new CharacterDataHandler(AppLoggerFactory, characterState, Network, Network.TargetVersion),
                new ScopeHandler(AppLoggerFactory, scopeManager, characterState, Network, Network.GetPartyManager(), Network.TargetVersion, AppSettings),
                new ChatMessageHandler(AppLoggerFactory),
                new LegacyQuestHandler(AppLoggerFactory, characterState, Network.GetCharacterService()),
                new ShopHandler(AppLoggerFactory, characterState, Network, Network.TargetVersion),
            });
            bootLogger.LogInformation("✅ Network Manager initialized.");

            // 初始化 TaskScheduler。
            _taskScheduler = new Controllers.TaskScheduler(AppLoggerFactory);
            bootLogger.LogInformation("✅ TaskScheduler initialized.");

            IsMouseVisible = false; // Keep this if you want a custom cursor

            ApplyGraphicsConfiguration(AppSettings.Graphics);
            GraphicsQualityManager.ApplyFromSettings(AppSettings.Graphics, GraphicsDevice?.Adapter ?? GraphicsAdapter.DefaultAdapter, _logger);
            ApplyGraphicsOptions();

            // 在图形设备就绪后再为移动平台配置屏幕尺寸。
            if (OperatingSystem.IsAndroid())
            {
                var screenSize = GetActualScreenSize();
                _graphics.PreferredBackBufferWidth = screenSize.X;
                _graphics.PreferredBackBufferHeight = screenSize.Y;
                _graphics.ApplyChanges();

                UiScaler.Configure(
                    screenSize.X,
                    screenSize.Y,
                    Constants.BASE_UI_WIDTH,
                    Constants.BASE_UI_HEIGHT,
                    ScaleMode.Stretch);

                bootLogger.LogInformation("✅ Android UiScaler configured: Screen={Width}x{Height}, Virtual={VWidth}x{VHeight}, ScaleX={ScaleX:F4}, ScaleY={ScaleY:F4}",
                    screenSize.X, screenSize.Y,
                    Constants.BASE_UI_WIDTH, Constants.BASE_UI_HEIGHT,
                    UiScaler.ScaleX, UiScaler.ScaleY);
            }
            else if (OperatingSystem.IsIOS())
            {
                var screenSize = GetActualScreenSize();
                _graphics.PreferredBackBufferWidth = screenSize.X;
                _graphics.PreferredBackBufferHeight = screenSize.Y;
                _graphics.ApplyChanges();

                UiScaler.Configure(
                    screenSize.X,
                    screenSize.Y,
                    Constants.BASE_UI_WIDTH,
                    Constants.BASE_UI_HEIGHT,
                    ScaleMode.Stretch);

                bootLogger.LogInformation("✅ iOS UiScaler configured: Screen={Width}x{Height}, Virtual={VWidth}x{VHeight}, ScaleX={ScaleX:F4}, ScaleY={ScaleY:F4}",
                    screenSize.X, screenSize.Y,
                    Constants.BASE_UI_WIDTH, Constants.BASE_UI_HEIGHT,
                    UiScaler.ScaleX, UiScaler.ScaleY);
            }
            else
            {
                UiScaler.Configure(
                   _graphics.PreferredBackBufferWidth,
                   _graphics.PreferredBackBufferHeight,
                   Constants.BASE_UI_WIDTH,
                   Constants.BASE_UI_HEIGHT,
                   ScaleMode.Uniform);
            }

            _logger?.LogDebug("UI scale factor set to {Scale:F3} (virtual {VirtualWidth}x{VirtualHeight} -> actual {ActualWidth}x{ActualHeight}).",
                UiScaler.Scale,
                UiScaler.VirtualSize.X,
                UiScaler.VirtualSize.Y,
                UiScaler.ActualSize.X,
                UiScaler.ActualSize.Y);

            base.Initialize();
        }

        protected override void UnloadContent()
        {
            base.UnloadContent();
            GraphicsManager.Instance.Dispose();
            DisposeNetworkSafely();   // ← only place called in UnloadContent
            AppLoggerFactory?.Dispose(); // AppLoggerFactory can be null if Initialize failed early
        }

        protected override void Update(GameTime gameTime)
        {
            UPSCounter.Instance.CalcUPS(gameTime);

            // --- 通过 TaskScheduler 处理主线程操作 ---
            while (_mainThreadActions.TryDequeue(out var action))
            {
                _taskScheduler.QueueTask(action.Invoke, Controllers.TaskScheduler.Priority.Normal);
            }

            // 使用任务调度器处理带优先级的任务。
            _taskScheduler.ProcessFrame();

            try // outer try
            {
                GameTime = gameTime;
                FrameIndex++;
                UpdateInputInfo(gameTime);
                CheckShaderToggles();
                SunCycleManager.Update();
                Camera.Instance.UpdateShake((float)gameTime.ElapsedGameTime.TotalSeconds);

                try // inner try for ActiveScene.Update
                {
                    ActiveScene?.Update(gameTime);
                }
                catch (Exception sceneEx)
                {
                    _logger?.LogCritical(sceneEx, "Unhandled exception in ActiveScene.Update ({SceneType})!", ActiveScene?.GetType().Name ?? "null");
                    // 可考虑停止游戏或返回安全场景。
                    // Exit();
                }

                try // inner try for base.Update
                {
                    base.Update(gameTime);
                }
                catch (Exception baseEx)
                {
                    _logger?.LogCritical(baseEx, "Unhandled exception in base.Update!");
                    // 可考虑停止游戏。
                    // Exit();
                }
            }
            catch (Exception e) // Catch other unexpected errors in Update
            {
                _logger?.LogCritical(e, "Unhandled exception in MuGame.Update loop (outside scene/base update)!");
                // Exit();
            }
        }

        protected override void LoadContent()
        {
            GraphicsManager.Instance.Init(GraphicsDevice, Content);

            // --- 加载玩家待机姿态数据 ---
            // 从 Player.bmd 加载骨骼变换，用于背包道具渲染。
            // 装备道具（铠甲、靴子等）使用 LinkParentAnimation，需要玩家骨骼姿态。
            _ = PlayerIdlePoseProvider.EnsureLoadedAsync().ContinueWith(t =>
            {
                if (t.Exception != null)
                    _logger?.LogWarning(t.Exception, "Failed to load player idle pose data for inventory rendering");
                else
                    _logger?.LogDebug("Player idle pose data loaded successfully for inventory");
            });
            // --- 玩家待机姿态数据加载结束 ---

            // --- 开始网络连接 ---
            // 游戏加载时开始连接 Connect Server。
            // 此操作在 GraphicsManager 初始化之后执行，因为部分界面可能依赖它。
            if (Network != null) // Ensure network was initialized
            {
                // 启动连接且不阻塞 LoadContent。
                _ = Network.ConnectToConnectServerAsync();
            }
            else
            {
                _logger?.LogCritical("Network Manager is null during LoadContent. Cannot connect.");
                // 可视情况退出或处理错误。
            }
            // --- 网络连接启动结束 ---

            // 在网络连接启动之后加载初始场景，例如 LoginScene。
            ChangeSceneAsync(Constants.ENTRY_SCENE).ContinueWith(t =>
            {
                if (t.Exception != null)
                    _logger?.LogDebug($"Error changing scene: {t.Exception}");
            });
        }

        protected override void Draw(GameTime gameTime)
        {
            try
            {
                // 初始化基于帧的优化。
                DynamicBufferPool.BeginFrame(FrameIndex);
                BMDLoader.Instance.BeginFrame();

                FPSCounter.Instance.CalcFPS(gameTime);
                DrawSceneToMainRenderTarget(gameTime);
                ApplyPostProcessingEffects();
                base.Draw(gameTime);
            }
            catch (Exception e)
            {
                _logger?.LogDebug(e, "Exception in MuGame");
            }
            finally
            {
                // 确保没有活动的渲染目标，避免 Present 报错。
                GraphicsDevice.SetRenderTarget(null);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                DisposeNetworkSafely();   // ← won't be called a second time
                AppLoggerFactory?.Dispose();
            }
            base.Dispose(disposing);
            Instance = null;
        }

        // 私有实例方法。
        // 用于切换场景的私有辅助方法。
        private async void ChangeSceneInternal(BaseScene newScene)
        {
            _logger.LogInformation("--- ChangeSceneInternal: Starting scene change to {SceneType}...", newScene.GetType().Name);

            // 可选：释放旧场景前显示加载界面。
            // ShowLoadingScreen();

            // 释放旧场景。
            if (ActiveScene != null)
            {
                _logger.LogDebug("--- ChangeSceneInternal: Disposing previous scene ({SceneType})...", ActiveScene.GetType().Name);
                ActiveScene.Dispose();
                _logger.LogDebug("--- ChangeSceneInternal: Previous scene disposed.");
            }
            ActiveScene = null; // Ensure there's no reference while loading the new one

            // 设置新场景。
            ActiveScene = newScene;
            _logger.LogDebug("--- ChangeSceneInternal: ActiveScene set to {SceneType}.", ActiveScene.GetType().Name);

            // 初始化并加载新场景，假定 Initialize 和 Load 为异步操作。
            try
            {
                _logger.LogDebug("--- ChangeSceneInternal: Starting initialization for {SceneType}...", ActiveScene.GetType().Name);

                if (ActiveScene is BaseScene baseScene)
                {
                    await baseScene.InitializeWithProgressReporting(null);
                }
                else
                {
                    await ActiveScene.Initialize();
                }

                _logger.LogDebug("--- ChangeSceneInternal: Initialization completed for {SceneType}.", ActiveScene.GetType().Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "!!! ChangeSceneInternal: Exception during Initialize() for {SceneType}.", ActiveScene.GetType().Name);
                // 处理错误，可考虑返回 LoginScene。
                // ActiveScene = new LoginScene(); // 紧急返回。
                // await ActiveScene.Initialize();
                return; // End scene change after error
            }

            // 可选：新场景加载完成后隐藏加载界面。
            // HideLoadingScreen();
            _logger.LogInformation("<<< ChangeSceneInternal: Scene change to {SceneType} complete.", ActiveScene.GetType().Name);
        }

        private void CheckShaderToggles()
        {
            if (Keyboard.IsKeyDown(Keys.LeftShift))
            {
                if (PrevKeyboard.IsKeyDown(Keys.F1) && Keyboard.IsKeyUp(Keys.F1))
                    GraphicsManager.Instance.IsAlphaRGBEnabled = !GraphicsManager.Instance.IsAlphaRGBEnabled;
                else if (PrevKeyboard.IsKeyDown(Keys.F2) && Keyboard.IsKeyUp(Keys.F2))
                    GraphicsManager.Instance.IsFXAAEnabled = !GraphicsManager.Instance.IsFXAAEnabled;
            }

            if (PrevKeyboard.IsKeyDown(Keys.F8) && Keyboard.IsKeyUp(Keys.F8))
                Constants.DRAW_BOUNDING_BOXES = !Constants.DRAW_BOUNDING_BOXES;
            else if (PrevKeyboard.IsKeyDown(Keys.F9) && Keyboard.IsKeyUp(Keys.F9))
                Constants.DRAW_BOUNDING_BOXES_INTERACTIVES = !Constants.DRAW_BOUNDING_BOXES_INTERACTIVES;
        }

        public void ApplyGraphicsOptions()
        {
#if !(ANDROID || IOS)
            _graphics.SynchronizeWithVerticalRetrace = !Constants.UNLIMITED_FPS && !Constants.DISABLE_VSYNC;
            IsFixedTimeStep = !Constants.UNLIMITED_FPS;
            TargetElapsedTime = Constants.UNLIMITED_FPS
                ? TimeSpan.FromMilliseconds(1)
                : TimeSpan.FromSeconds(1.0 / 60.0);
#endif
            _graphics.PreferMultiSampling = Constants.MSAA_ENABLED;
            _graphics.ApplyChanges();
        }

        private async Task ChangeSceneAsync(Type sceneType)
        {
            ActiveScene?.Dispose();
            ActiveScene = (BaseScene)Activator.CreateInstance(sceneType);
            await ActiveScene.Initialize();
        }

        private void UpdateInputInfo(GameTime gameTime)
        {
            var mouseState = Microsoft.Xna.Framework.Input.Mouse.GetState();
            var touchState = TouchPanel.GetState();

            PrevMouseState = Mouse;
            PrevUiMouseState = UiMouseState;
            PrevKeyboard = Keyboard;
            PrevTouchState = Touch;

            // --- 物理设备 ---
            // 始终更新键盘和触摸状态。
            Keyboard = Microsoft.Xna.Framework.Input.Keyboard.GetState();
            Touch = touchState;

            // 获取后台缓冲区和窗口尺寸。
            int backBufferWidth = GraphicsDevice.PresentationParameters.BackBufferWidth;
            int backBufferHeight = GraphicsDevice.PresentationParameters.BackBufferHeight;

            // 在无边框全屏模式下，Window.ClientBounds 可能返回屏幕尺寸，
            // 而后台缓冲区更小，因此需要检查鼠标坐标是否需要缩放。
            // 使用 Window.ClientBounds 获取鼠标事件实际报告的区域。
            var clientBounds = Window.ClientBounds;
            int inputAreaWidth = clientBounds.Width > 0 ? clientBounds.Width : backBufferWidth;
            int inputAreaHeight = clientBounds.Height > 0 ? clientBounds.Height : backBufferHeight;

            // 计算将输入坐标转换为后台缓冲区坐标的比例。
            float scaleX = (float)backBufferWidth / inputAreaWidth;
            float scaleY = (float)backBufferHeight / inputAreaHeight;

            // 将鼠标位置从窗口空间转换到后台缓冲区空间。
            float mouseBackBufferX = mouseState.X * scaleX;
            float mouseBackBufferY = mouseState.Y * scaleY;
            var mouseBackBufferPos = new Vector2(mouseBackBufferX, mouseBackBufferY);

            // 使用转换后的坐标检查鼠标是否位于后台缓冲区范围内。
            var mouseInWindow = mouseBackBufferX >= 0 && mouseBackBufferX < backBufferWidth &&
                                mouseBackBufferY >= 0 && mouseBackBufferY < backBufferHeight;

            if (!IsActive || !mouseInWindow)
            {
                Mouse = PrevMouseState;
                MouseInBackBuffer = _lastValidMouseInBackBuffer;
#if !ANDROID
                Keyboard = new KeyboardState(); // Clear keyboard on PC when inactive
#endif
            }
            else
            {
                Mouse = mouseState;
                MouseInBackBuffer = mouseBackBufferPos;
                _lastValidMouseInBackBuffer = mouseBackBufferPos;
            }

            // --- 虚拟鼠标（界面） ---

            if (Touch.Count > 0)
            {
                // 情况 1：检测到触摸输入（Android 或触摸屏）。
                var touch = Touch[0];
                var touchPos = touch.Position;

                // 将触摸位置转换为虚拟界面坐标。
                var virtualTouchPos = UiScaler.ToVirtual(new Microsoft.Xna.Framework.Point((int)touchPos.X, (int)touchPos.Y));

                UiTouchPosition = virtualTouchPos;
                UiMousePosition = virtualTouchPos; // Mouse follows finger

                // 将触摸视作鼠标左键。
                var leftButtonState = (touch.State == TouchLocationState.Pressed || touch.State == TouchLocationState.Moved)
                    ? Microsoft.Xna.Framework.Input.ButtonState.Pressed
                    : Microsoft.Xna.Framework.Input.ButtonState.Released;

                UiMouseState = new Microsoft.Xna.Framework.Input.MouseState(
                    virtualTouchPos.X,
                    virtualTouchPos.Y,
                    0,
                    leftButtonState,
                    Microsoft.Xna.Framework.Input.ButtonState.Released, Microsoft.Xna.Framework.Input.ButtonState.Released, Microsoft.Xna.Framework.Input.ButtonState.Released, Microsoft.Xna.Framework.Input.ButtonState.Released);
            }
            else
            {
                if (OperatingSystem.IsAndroid())
                {
                    // 手指抬起后让光标停留在最后一次触摸的位置。
                    // 这可防止界面系统误认为点击发生在控件外部。
                    // 光标会保持在此位置直到下一次触摸，不会移动到 (-1, -1)。

                    UiMousePosition = PrevUiMouseState.Position;
                    UiTouchPosition = PrevUiMouseState.Position;

                    UiMouseState = new Microsoft.Xna.Framework.Input.MouseState(
                        UiMousePosition.X, UiMousePosition.Y,
                        0,
                        Microsoft.Xna.Framework.Input.ButtonState.Released,
                        Microsoft.Xna.Framework.Input.ButtonState.Released, Microsoft.Xna.Framework.Input.ButtonState.Released, Microsoft.Xna.Framework.Input.ButtonState.Released, Microsoft.Xna.Framework.Input.ButtonState.Released);
                }
                else
                {
                    // Windows：使用标准鼠标输入。
                    UiMousePosition = UiScaler.ToVirtual(Mouse.Position);
                    UiTouchPosition = UiMousePosition;

                    UiMouseState = new Microsoft.Xna.Framework.Input.MouseState(
                        UiMousePosition.X,
                        UiMousePosition.Y,
                        Mouse.ScrollWheelValue,
                        Mouse.LeftButton,
                        Mouse.MiddleButton,
                        Mouse.RightButton,
                        Mouse.XButton1,
                        Mouse.XButton2);
                }
            }

            // 鼠标位置或触摸位置变化时更新 MouseRay。
            bool shouldUpdateRay = false;

            if (PrevMouseState.Position != Mouse.Position)
                shouldUpdateRay = true;

            if (PrevTouchState.Count != Touch.Count)
                shouldUpdateRay = true;

            // 检查触摸位置是否变化，即手指是否移动。
            if (Touch.Count > 0 && PrevTouchState.Count > 0)
            {
                if (Touch[0].Position != PrevTouchState[0].Position)
                    shouldUpdateRay = true;
            }

            if (shouldUpdateRay)
                UpdateMouseRay();
        }

        private void UpdateMouseRay()
        {
            // 有触摸位置时使用触摸位置，否则使用后台缓冲区空间中的鼠标位置。
            Vector2 inputPosition;
            if (Touch.Count > 0)
            {
                // 无边框全屏模式下触摸位置需要使用与鼠标相同的缩放。
                var touchPos = Touch[0].Position;
                int backBufferWidth = GraphicsDevice.PresentationParameters.BackBufferWidth;
                int backBufferHeight = GraphicsDevice.PresentationParameters.BackBufferHeight;

                var clientBounds = Window.ClientBounds;
                int inputAreaWidth = clientBounds.Width > 0 ? clientBounds.Width : backBufferWidth;
                int inputAreaHeight = clientBounds.Height > 0 ? clientBounds.Height : backBufferHeight;

                float scaleX = (float)backBufferWidth / inputAreaWidth;
                float scaleY = (float)backBufferHeight / inputAreaHeight;
                inputPosition = new Vector2(touchPos.X * scaleX, touchPos.Y * scaleY);
            }
            else
            {
                // 使用预先计算的后台缓冲区鼠标位置。
                inputPosition = MouseInBackBuffer;
            }

            // 创建与实际后台缓冲区尺寸一致的视口，确保反投影正确。
            // 上一帧的 GraphicsDevice.Viewport 可能仍为渲染目标尺寸。
            var backBufferViewport = new Viewport(
                0, 0,
                GraphicsDevice.PresentationParameters.BackBufferWidth,
                GraphicsDevice.PresentationParameters.BackBufferHeight);

            Vector3 farSource = new Vector3(inputPosition, 1f);
            Vector3 farPoint = backBufferViewport.Unproject(farSource.ToXna(), Camera.Instance.Projection.ToXna(), Camera.Instance.View.ToXna(), Matrix4x4.Identity.ToXna()).ToNumerics();

            Vector3 nearPoint = Camera.Instance.Position;
            Vector3 direction = farPoint - nearPoint;
            direction.Normalize();
            MouseRay = new Ray(nearPoint, direction);
        }

        private void DrawSceneToMainRenderTarget(GameTime gameTime)
        {
            GraphicsDevice.SetRenderTarget(GraphicsManager.Instance.MainRenderTarget);
            GraphicsDevice.Clear(Color.Black);

            // 确保三维模型的剔除正确。
            GraphicsDevice.RasterizerState = RasterizerState.CullCounterClockwise;
            GraphicsDevice.DepthStencilState = DepthStencilState.Default;
            GraphicsDevice.BlendState = BlendState.AlphaBlend;

            ActiveScene?.Draw(gameTime);
            ActiveScene?.DrawAfter(gameTime);

            GraphicsDevice.SetRenderTarget(null);
        }

        private void ApplyPostProcessingEffects()
        {
            RenderTarget2D sourceTarget = GraphicsManager.Instance.MainRenderTarget;
            RenderTarget2D destTarget = GraphicsManager.Instance.TempTarget1;

            if (GraphicsManager.Instance.IsAlphaRGBEnabled && GraphicsManager.Instance.AlphaRGBEffect != null)
            {
                ApplyEffect(GraphicsManager.Instance.AlphaRGBEffect, sourceTarget, destTarget);
                GraphicsManager.Instance.SwapTargets(ref sourceTarget, ref destTarget);
            }

            if (GraphicsManager.Instance.IsFXAAEnabled && GraphicsManager.Instance.FXAAEffect != null)
            {
                ApplyEffect(GraphicsManager.Instance.FXAAEffect, sourceTarget, destTarget);
                GraphicsManager.Instance.SwapTargets(ref sourceTarget, ref destTarget);
            }

            DrawFinalImageToScreen(sourceTarget);
        }

        private void ApplyEffect(Effect effect, RenderTarget2D source, RenderTarget2D destination)
        {
            GraphicsDevice.SetRenderTarget(destination);
            GraphicsDevice.Clear(Color.Transparent);

            EnsureEffectCache(destination.Width, destination.Height);

            if (effect == GraphicsManager.Instance.FXAAEffect)
            {
                effect.Parameters["Resolution"]?.SetValue(_cachedEffectResolution);
            }

            if (effect == GraphicsManager.Instance.FXAAEffect || effect == GraphicsManager.Instance.AlphaRGBEffect)
            {
                effect.Parameters["WorldViewProjection"]?.SetValue(_cachedEffectOrtho);
            }

            GraphicsManager.Instance.Sprite.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, GraphicsManager.GetQualityLinearSamplerState(), DepthStencilState.None, RasterizerState.CullNone, effect);
            GraphicsManager.Instance.Sprite.Draw(source, GraphicsDevice.Viewport.Bounds, Color.White);
            GraphicsManager.Instance.Sprite.End();

            // 每个效果结束后停用渲染目标。
            GraphicsDevice.SetRenderTarget(null);
        }

        private void DrawFinalImageToScreen(RenderTarget2D sourceTarget)
        {
            GraphicsDevice.Clear(Color.Black);

            Effect gammaEffect = Constants.MSAA_ENABLED ? GraphicsManager.Instance.GammaCorrectionEffect : null;

            GraphicsManager.Instance.Sprite.Begin(
                SpriteSortMode.Deferred,
                BlendState.Opaque,
                GraphicsManager.GetQualityLinearSamplerState(),
                DepthStencilState.None,
                RasterizerState.CullNone,
                gammaEffect);

            GraphicsManager.Instance.Sprite.Draw(sourceTarget, GraphicsDevice.Viewport.Bounds, Color.White);
            GraphicsManager.Instance.Sprite.End();
        }

        public void ApplyGraphicsConfiguration(GraphicsSettings graphics)
        {
            if (graphics == null)
            {
                return;
            }

            if (OperatingSystem.IsAndroid())
            {
                // Android 上使用 GraphicsAdapter 获取的实际屏幕尺寸。
                var screenSize = GetActualScreenSize();
                _graphics.PreferredBackBufferWidth = screenSize.X;
                _graphics.PreferredBackBufferHeight = screenSize.Y;
                _graphics.ApplyChanges();

                UiScaler.Configure(
                    screenSize.X,
                    screenSize.Y,
                    Math.Max(1, graphics.UiVirtualWidth),
                    Math.Max(1, graphics.UiVirtualHeight),
                    ScaleMode.Stretch);

                Camera.Instance.AspectRatio = (float)screenSize.X / screenSize.Y;

                _logger?.LogDebug("Android graphics configured: {Width}x{Height}, UiScaler: {ScaleX:F4}x{ScaleY:F4}",
                    screenSize.X, screenSize.Y,
                    UiScaler.ScaleX, UiScaler.ScaleY);
            }
            else if (OperatingSystem.IsIOS())
            {
                // iOS 上使用实际屏幕尺寸，而非配置值。
                var screenSize = GetActualScreenSize();
                _graphics.PreferredBackBufferWidth = screenSize.X;
                _graphics.PreferredBackBufferHeight = screenSize.Y;
                _graphics.ApplyChanges();

                UiScaler.Configure(
                    screenSize.X,
                    screenSize.Y,
                    Math.Max(1, graphics.UiVirtualWidth),
                    Math.Max(1, graphics.UiVirtualHeight),
                    ScaleMode.Stretch);

                Camera.Instance.AspectRatio = (float)screenSize.X / screenSize.Y;

                _logger?.LogDebug("iOS graphics configured: {Width}x{Height}, UiScaler: {ScaleX:F4}x{ScaleY:F4}",
                    screenSize.X, screenSize.Y,
                    UiScaler.ScaleX, UiScaler.ScaleY);
            }
            else
            {
                _graphics.PreferredBackBufferWidth = Math.Max(1, graphics.Width);
                _graphics.PreferredBackBufferHeight = Math.Max(1, graphics.Height);
                _graphics.IsFullScreen = graphics.IsFullScreen;

                // 全屏模式下需要设置 HardwareModeSwitch = true 才能实际更改分辨率。
                // 窗口或无边框模式下保持为 false，避免进入独占全屏。
                _graphics.HardwareModeSwitch = graphics.IsFullScreen;

                _graphics.ApplyChanges();

                // ApplyChanges 后获取实际窗口和后台缓冲区尺寸，结果可能与期望值不同。
                int actualWidth = GraphicsDevice.PresentationParameters.BackBufferWidth;
                int actualHeight = GraphicsDevice.PresentationParameters.BackBufferHeight;

                // 更新视口以匹配实际后台缓冲区尺寸，这是正确进行鼠标射线检测所必需的。
                GraphicsDevice.Viewport = new Viewport(0, 0, actualWidth, actualHeight);

                UiScaler.Configure(
                    actualWidth,
                    actualHeight,
                    Math.Max(1, graphics.UiVirtualWidth),
                    Math.Max(1, graphics.UiVirtualHeight),
                    ScaleMode.Uniform);

                // 分辨率变化后更新摄像机宽高比。
                Camera.Instance.AspectRatio = (float)actualWidth / actualHeight;
            }

            _scaleFactor = UiScaler.Scale;
        }

        private void EnsureEffectCache(int width, int height)
        {
            var size = new Point(width, height);
            if (_effectCacheValid && size == _lastEffectTargetSize)
            {
                return;
            }

            _lastEffectTargetSize = size;
            _cachedEffectResolution = new Vector2(width, height);
            _cachedEffectOrtho = Matrix4x4.CreateOrthographicOffCenter(
                0,
                width,
                height,
                0,
                0,
                1);
            _effectCacheValid = true;
        }

        /// <summary>
        /// 同步释放 <see cref="Network"/>，确保只执行一次，并吞掉因
        /// NetworkManager 内部 CancellationTokenSource 已释放而产生的
        /// <see cref="ObjectDisposedException"/>。
        /// </summary>
        private void DisposeNetworkSafely()
        {
            if (_networkDisposed || Network == null)
                return;

            _networkDisposed = true;

            try
            {
                // 以不等待结果的异步方式释放资源，避免关闭时死锁。
                // 在此阻塞（例如调用 .GetAwaiter().GetResult()）时，如果异步代码需要主线程就会挂起。
                _ = Network.DisposeAsync();
            }
            catch (ObjectDisposedException)
            {
                // 忽略该异常，NetworkManager 已提前完成清理。
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Unexpected error while disposing NetworkManager.");
            }
        }

        public static void PersistConnectSettings(string host, int port)
        {
            if (string.IsNullOrWhiteSpace(host) || port <= 0 || port > 65535)
            {
                return;
            }

            var logger = AppLoggerFactory?.CreateLogger<MuGame>();
            try
            {
                Directory.CreateDirectory(ConfigDirectory ?? AppContext.BaseDirectory);

                JsonObject root = LoadLocalSettings(logger);
                if (root["MuOnlineSettings"] is not JsonObject muSettings)
                {
                    muSettings = new JsonObject();
                    root["MuOnlineSettings"] = muSettings;
                }

                muSettings["ConnectServerHost"] = host;
                muSettings["ConnectServerPort"] = port;

                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(LocalSettingsPath, root.ToJsonString(options));
                logger?.LogInformation("Saved ConnectServer settings to {Path}", LocalSettingsPath);
            }
            catch (Exception ex)
            {
                logger?.LogWarning(ex, "Failed to persist connect server settings to disk.");
            }
        }

        public static void PersistGraphicsPreset(GraphicsQualityPreset preset)
        {
            var logger = AppLoggerFactory?.CreateLogger<MuGame>();
            try
            {
                Directory.CreateDirectory(ConfigDirectory ?? AppContext.BaseDirectory);

                JsonObject root = LoadLocalSettings(logger);
                if (root["MuOnlineSettings"] is not JsonObject muSettings)
                {
                    muSettings = new JsonObject();
                    root["MuOnlineSettings"] = muSettings;
                }

                if (muSettings["Graphics"] is not JsonObject graphics)
                {
                    graphics = new JsonObject();
                    muSettings["Graphics"] = graphics;
                }

                graphics["QualityPreset"] = preset.ToString();

                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(LocalSettingsPath, root.ToJsonString(options));
                logger?.LogInformation("Saved graphics preset to {Path}", LocalSettingsPath);
            }
            catch (Exception ex)
            {
                logger?.LogWarning(ex, "Failed to persist graphics preset to disk.");
            }
        }

        public static void PersistDisplaySettings(int width, int height, bool isFullScreen)
        {
            var logger = AppLoggerFactory?.CreateLogger<MuGame>();
            try
            {
                Directory.CreateDirectory(ConfigDirectory ?? AppContext.BaseDirectory);

                JsonObject root = LoadLocalSettings(logger);
                if (root["MuOnlineSettings"] is not JsonObject muSettings)
                {
                    muSettings = new JsonObject();
                    root["MuOnlineSettings"] = muSettings;
                }

                if (muSettings["Graphics"] is not JsonObject graphics)
                {
                    graphics = new JsonObject();
                    muSettings["Graphics"] = graphics;
                }

                graphics["Width"] = width;
                graphics["Height"] = height;
                graphics["IsFullScreen"] = isFullScreen;

                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(LocalSettingsPath, root.ToJsonString(options));
                logger?.LogInformation("Saved display settings to {Path}", LocalSettingsPath);
            }
            catch (Exception ex)
            {
                logger?.LogWarning(ex, "Failed to persist display settings to disk.");
            }
        }

        private static JsonObject LoadLocalSettings(ILogger logger)
        {
            if (!File.Exists(LocalSettingsPath))
            {
                return new JsonObject();
            }

            try
            {
                var text = File.ReadAllText(LocalSettingsPath);
                return JsonNode.Parse(text) as JsonObject ?? new JsonObject();
            }
            catch (Exception ex)
            {
                logger?.LogWarning(ex, "Failed to read existing local settings; recreating file.");
                return new JsonObject();
            }
        }

        /// <summary>
        /// 处理 Game.Exiting 事件，确保正确清理资源并终止进程。
        /// </summary>
        private void OnGameExiting(object sender, EventArgs e)
        {
            // 释放游戏实例及所有资源。
            DisposeInstance();
            // 强制退出进程，避免后台进程残留。
            Environment.Exit(0);
        }
    }
}
