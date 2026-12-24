using Android;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Provider;
using Android.Util;
using Android.Views;
using Client.Data.Texture;
using Client.Main;
using Client.Main.Content;
using Client.Main.Controls.UI;
using System;
using System.IO;
using AndroidGameActivity = Microsoft.Xna.Framework.AndroidGameActivity;

namespace MuAndroid
{
    [Activity(
        Label = "@string/app_name",
        MainLauncher = true,
        Icon = "@mipmap/ic_launcher",
        AlwaysRetainTaskState = true,
        LaunchMode = LaunchMode.SingleInstance,
        ScreenOrientation = ScreenOrientation.Landscape,
        ConfigurationChanges =
            ConfigChanges.Orientation |
            ConfigChanges.Keyboard |
            ConfigChanges.KeyboardHidden |
            ConfigChanges.ScreenSize)]
    public class MainActivity : AndroidGameActivity
    {
        private Client.Main.MuGame _game;
        private View _view;

        /// <summary>
        /// 获取当前的 <see cref="MainActivity"/> 实例。
        /// </summary>
        public static MainActivity Instance { get; private set; }

        /// <summary>
        /// 实际屏幕宽度，单位为像素；在创建游戏实例之前设置。
        /// </summary>
        public static int ScreenWidth { get; private set; }

        /// <summary>
        /// 实际屏幕高度，单位为像素；在创建游戏实例之前设置。
        /// </summary>
        public static int ScreenHeight { get; private set; }

        const int RequestWrite = 101;

        private void RequestLegacyWritePermission()
        {
            if (Build.VERSION.SdkInt >= BuildVersionCodes.M &&
                Build.VERSION.SdkInt <= BuildVersionCodes.P &&
                CheckSelfPermission(Manifest.Permission.WriteExternalStorage)
                    != Permission.Granted)
            {
                RequestPermissions(
                    new[] { Manifest.Permission.WriteExternalStorage },
                    RequestWrite);
            }
        }

        /// <summary>
        /// 获取实际屏幕尺寸，并计入导航栏、刘海等区域。
        /// </summary>
        private void DetermineScreenSize()
        {
            try
            {
                if (Build.VERSION.SdkInt >= BuildVersionCodes.R) // Android 11+
                {
                    var windowMetrics = WindowManager.CurrentWindowMetrics;
                    var bounds = windowMetrics.Bounds;
                    ScreenWidth = bounds.Width();
                    ScreenHeight = bounds.Height();
                }
                else
                {
                    var displayMetrics = new DisplayMetrics();

                    // 尝试获取真实度量值，其中包含导航栏和状态栏区域。
                    if (Build.VERSION.SdkInt >= BuildVersionCodes.JellyBeanMr1)
                    {
                        WindowManager.DefaultDisplay.GetRealMetrics(displayMetrics);
                    }
                    else
                    {
                        WindowManager.DefaultDisplay.GetMetrics(displayMetrics);
                    }

                    ScreenWidth = displayMetrics.WidthPixels;
                    ScreenHeight = displayMetrics.HeightPixels;
                }

                // 确保采用横向尺寸（宽度大于高度）。
                if (ScreenHeight > ScreenWidth)
                {
                    (ScreenWidth, ScreenHeight) = (ScreenHeight, ScreenWidth);
                }

                Android.Util.Log.Info("MuAndroid", $"Screen size determined: {ScreenWidth}x{ScreenHeight}");
            }
            catch (Exception ex)
            {
                Android.Util.Log.Error("MuAndroid", $"Failed to determine screen size: {ex.Message}");
                // 使用兜底尺寸。
                ScreenWidth = 1920;
                ScreenHeight = 1080;
            }
        }

        private static string EnsureAndroidConfig()
        {
            var ctx = Application.Context!;
            var dst = Path.Combine(ctx.FilesDir!.AbsolutePath, "appsettings.json");

            if (!File.Exists(dst))
            {
                try
                {
                    using var src = ctx.Assets!.Open("appsettings.json");
                    using var trg = File.Create(dst);
                    src.CopyTo(trg);
                }
                catch (Exception copyEx)
                {
                    Android.Util.Log.Error("MuGame", "Cannot copy appsettings.json: " + copyEx);
                }
            }
            return dst;
        }

        private static string SaveCrashLog(string text)
        {
            var ctx = Application.Context!;
            var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var name = $"MuAndroid_crash_{stamp}.txt";
            var dirPath = Android.OS.Environment
                            .GetExternalStoragePublicDirectory(
                                Android.OS.Environment.DirectoryDownloads)
                            .AbsolutePath;
            var filePath = Path.Combine(dirPath, name);

            try
            {
                Directory.CreateDirectory(dirPath);
                File.AppendAllText(filePath, text + System.Environment.NewLine);
                return filePath;
            }
            catch
            {
                if (!OperatingSystem.IsAndroidVersionAtLeast(29))
                {
                    return "FAILED";
                }

                var values = new ContentValues();
                values.Put(MediaStore.IMediaColumns.DisplayName, name);
                values.Put(MediaStore.IMediaColumns.MimeType, "text/plain");
                values.Put(MediaStore.IMediaColumns.RelativePath,
                           Android.OS.Environment.DirectoryDownloads);

                var uri = ctx.ContentResolver!
                               .Insert(MediaStore.Downloads.ExternalContentUri, values);

                if (uri == null)
                {
                    return "FAILED";
                }

                using var stream = ctx.ContentResolver.OpenOutputStream(uri)!;
                using var sw = new StreamWriter(stream);
                sw.Write(text);

                return $"/storage/emulated/0/Download/{name}";
            }
        }
        private void ApplyAndroidDefaults()
        {
            Constants.DRAW_GRASS = false;
            Constants.ENABLE_DYNAMIC_LIGHTS = false;
            Constants.ENABLE_DYNAMIC_LIGHTING_SHADER = true;
            Constants.ENABLE_TERRAIN_GPU_LIGHTING = false;
            Constants.OPTIMIZE_FOR_INTEGRATED_GPU = true;
            Constants.ENABLE_LOW_QUALITY_IN_LOGIN_SCENE = true;
            Constants.ENABLE_ITEM_MATERIAL_SHADER = true;
            Constants.ENABLE_MONSTER_MATERIAL_SHADER = true;
            Constants.ENABLE_WEAPON_TRAIL = false;
            Constants.HIGH_QUALITY_TEXTURES = false;
            Constants.RENDER_SCALE = 0.75f;
            Constants.DYNAMIC_LIGHT_UPDATE_FPS = 30;
            Constants.FOV_SCALE = 0.8f;
        }

        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);
            Constants.SETTINGS_PATH = EnsureAndroidConfig();
            TextFieldControl.ControlType = typeof(AndroidTextFieldControl);

            ApplyAndroidDefaults();
            Instance = this;
            AndroidKeyboard.Activity = this;

            TextureLoader.Instance.CustomDecompressFunction = (textureInfo) =>
            {
                byte[] decompressedData = null;

                if (textureInfo.Format == TextureSurfaceFormat.Dxt1)
                    decompressedData = DxtDecoder.DecompressDXT1(textureInfo.Data, textureInfo.Width, textureInfo.Height);
                else if (textureInfo.Format == TextureSurfaceFormat.Dxt3)
                    decompressedData = DxtDecoder.DecompressDXT3(textureInfo.Data, textureInfo.Width, textureInfo.Height);
                else if (textureInfo.Format == TextureSurfaceFormat.Dxt5)
                    decompressedData = DxtDecoder.DecompressDXT5(textureInfo.Data, textureInfo.Width, textureInfo.Height);
                else
                    throw new NotSupportedException("Unsupported DXT format for decompression.");

                return decompressedData;
            };

            // 设置不依赖 InsetsController 的窗口标志。
            Window.AddFlags(WindowManagerFlags.KeepScreenOn);
            Window.AddFlags(WindowManagerFlags.Fullscreen);
            RequestLegacyWritePermission();

            // 重要：必须在创建游戏实例之前确定屏幕尺寸。
            DetermineScreenSize();

            // 注册全局崩溃处理器。
            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            {
                var exception = (Exception)e.ExceptionObject;
                var msg = $"=== UNHANDLED EXCEPTION ===\n" +
                         $"Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
                         $"Message: {exception.Message}\n" +
                         $"Type: {exception.GetType().FullName}\n" +
                         $"Stack Trace:\n{exception.StackTrace}\n";

                if (exception.InnerException != null)
                {
                    msg += $"\nInner Exception:\n{exception.InnerException}\n";
                }

                var path = SaveCrashLog(msg);
                Android.Util.Log.Error("MuAndroidCrash", $"CRASH! Saved to: {path}\n{msg}");
            };

            try
            {
                var startMsg = $"=== MuAndroid Starting ===\n" +
                              $"Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
                              $"Android Version: {Build.VERSION.SdkInt}\n" +
                              $"Device: {Build.Manufacturer} {Build.Model}\n" +
                              $"Screen: {ScreenWidth}x{ScreenHeight}\n";
                SaveCrashLog(startMsg);

                _game = new Client.Main.MuGame();

                if (!Directory.Exists(Client.Main.Constants.DataPath))
                    Directory.CreateDirectory(Client.Main.Constants.DataPath);

                _view = (View)_game.Services.GetService(typeof(View));
                SetContentView(_view);

                // 重要：必须在 SetContentView 之后配置沉浸模式，
                // 以确保 DecorView 已完成初始化。
                HideSystemUI();

                _game.Run();
            }
            catch (Exception ex)
            {
                var msg = $"=== STARTUP EXCEPTION ===\n" +
                         $"Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
                         $"Exception during startup:\n{ex}\n";
                var path = SaveCrashLog(msg);
                Android.Util.Log.Error("MuAndroidCrash", $"Startup failed! Saved to: {path}\n{msg}");
                throw;
            }
        }

        /// <summary>
        /// 配置沉浸式全屏模式，必须在调用 <c>SetContentView</c> 之后执行。
        /// </summary>
        private void HideSystemUI()
        {
            if (Build.VERSION.SdkInt >= BuildVersionCodes.R)
            {
                Window.SetDecorFitsSystemWindows(false);

                // 优先从视图获取控制器，再回退到窗口。
                var controller = _view?.WindowInsetsController ?? Window.InsetsController;

                if (controller != null)
                {
                    controller.Hide(WindowInsets.Type.SystemBars());
                    controller.SystemBarsBehavior =
                        (int)WindowInsetsControllerBehavior.ShowTransientBarsBySwipe;
                }
            }
            else
            {
#pragma warning disable CS0618 // 在较新的 Android 版本中已过时。
                Window.DecorView.SystemUiVisibility = (StatusBarVisibility)(
                    SystemUiFlags.ImmersiveSticky |
                    SystemUiFlags.Fullscreen |
                    SystemUiFlags.HideNavigation |
                    SystemUiFlags.LayoutStable |
                    SystemUiFlags.LayoutHideNavigation |
                    SystemUiFlags.LayoutFullscreen);
#pragma warning restore CS0618
            }
        }

        public override void OnRequestPermissionsResult(int req, string[] p, Permission[] res)
            => base.OnRequestPermissionsResult(req, p, res);

        /// <summary>
        /// 拦截软键盘按键事件并转发给 <see cref="AndroidKeyboard"/>。
        /// </summary>
        public override bool OnKeyDown(Keycode keyCode, KeyEvent e)
        {
            // 将 Android Keycode 转换为字符。
            char character = GetCharacterFromKeyEvent(keyCode, e);

            // 将 Android Keycode 转换为 MonoGame Keys。
            var mgKey = ConvertToMonoGameKeys(keyCode);

            // 输出调试日志。
            Android.Util.Log.Debug("MainActivity", $"OnKeyDown: keyCode={keyCode}, char='{character}' (0x{(int)character:X2}), mgKey={mgKey}");

            // 触发供 TextFieldControl 使用的事件。
            AndroidKeyboard.RaiseTextInput(character, mgKey);

            // 交由基类处理系统按键（返回键、主页键等）。
            return base.OnKeyDown(keyCode, e);
        }

        private static char GetCharacterFromKeyEvent(Keycode keyCode, KeyEvent e)
        {
            // 先处理不会返回有效 Unicode 字符的特殊按键。
            switch (keyCode)
            {
                case Keycode.Del:
                    return '\b';        // 退格键（ASCII 8）。
                case Keycode.Enter:
                    return '\r';        // 回车键（ASCII 13）。
                case Keycode.Space:
                    return ' ';         // 空格键（ASCII 32）。
            }

            // 使用 KeyCharacterMap 获取普通按键对应的实际字符。
            var unicodeChar = e.GetUnicodeChar(e.MetaState);
            if (unicodeChar > 0 && unicodeChar < 127) // 有效的 ASCII 字符。
            {
                return (char)unicodeChar;
            }

            return '\0'; // 未知或不支持的按键。
        }

        private Microsoft.Xna.Framework.Input.Keys ConvertToMonoGameKeys(Keycode keyCode)
        {
            return keyCode switch
            {
                Keycode.A => Microsoft.Xna.Framework.Input.Keys.A,
                Keycode.B => Microsoft.Xna.Framework.Input.Keys.B,
                Keycode.C => Microsoft.Xna.Framework.Input.Keys.C,
                Keycode.D => Microsoft.Xna.Framework.Input.Keys.D,
                Keycode.E => Microsoft.Xna.Framework.Input.Keys.E,
                Keycode.F => Microsoft.Xna.Framework.Input.Keys.F,
                Keycode.G => Microsoft.Xna.Framework.Input.Keys.G,
                Keycode.H => Microsoft.Xna.Framework.Input.Keys.H,
                Keycode.I => Microsoft.Xna.Framework.Input.Keys.I,
                Keycode.J => Microsoft.Xna.Framework.Input.Keys.J,
                Keycode.K => Microsoft.Xna.Framework.Input.Keys.K,
                Keycode.L => Microsoft.Xna.Framework.Input.Keys.L,
                Keycode.M => Microsoft.Xna.Framework.Input.Keys.M,
                Keycode.N => Microsoft.Xna.Framework.Input.Keys.N,
                Keycode.O => Microsoft.Xna.Framework.Input.Keys.O,
                Keycode.P => Microsoft.Xna.Framework.Input.Keys.P,
                Keycode.Q => Microsoft.Xna.Framework.Input.Keys.Q,
                Keycode.R => Microsoft.Xna.Framework.Input.Keys.R,
                Keycode.S => Microsoft.Xna.Framework.Input.Keys.S,
                Keycode.T => Microsoft.Xna.Framework.Input.Keys.T,
                Keycode.U => Microsoft.Xna.Framework.Input.Keys.U,
                Keycode.V => Microsoft.Xna.Framework.Input.Keys.V,
                Keycode.W => Microsoft.Xna.Framework.Input.Keys.W,
                Keycode.X => Microsoft.Xna.Framework.Input.Keys.X,
                Keycode.Y => Microsoft.Xna.Framework.Input.Keys.Y,
                Keycode.Z => Microsoft.Xna.Framework.Input.Keys.Z,
                Keycode.Num0 => Microsoft.Xna.Framework.Input.Keys.D0,
                Keycode.Num1 => Microsoft.Xna.Framework.Input.Keys.D1,
                Keycode.Num2 => Microsoft.Xna.Framework.Input.Keys.D2,
                Keycode.Num3 => Microsoft.Xna.Framework.Input.Keys.D3,
                Keycode.Num4 => Microsoft.Xna.Framework.Input.Keys.D4,
                Keycode.Num5 => Microsoft.Xna.Framework.Input.Keys.D5,
                Keycode.Num6 => Microsoft.Xna.Framework.Input.Keys.D6,
                Keycode.Num7 => Microsoft.Xna.Framework.Input.Keys.D7,
                Keycode.Num8 => Microsoft.Xna.Framework.Input.Keys.D8,
                Keycode.Num9 => Microsoft.Xna.Framework.Input.Keys.D9,
                Keycode.Space => Microsoft.Xna.Framework.Input.Keys.Space,
                Keycode.Del => Microsoft.Xna.Framework.Input.Keys.Back,
                Keycode.Enter => Microsoft.Xna.Framework.Input.Keys.Enter,
                _ => Microsoft.Xna.Framework.Input.Keys.None
            };
        }
    }
}
