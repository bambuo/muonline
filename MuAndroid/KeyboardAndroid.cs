using Android.App;
using Android.Content;
using Android.Views.InputMethods;
using Client.Main;
using Microsoft.Xna.Framework.Input;
using System;

namespace MuAndroid
{
    /// <summary>
    /// Android 文本输入事件参数。
    /// </summary>
    public class TextInputEventArgs : EventArgs
    {
        public char Character { get; }
        public Keys Key { get; }

        public TextInputEventArgs(char character, Keys key)
        {
            Character = character;
            Key = key;
        }
    }

    /// <summary>
    /// 用于显示和隐藏 Android 软键盘的辅助类。
    /// </summary>
    public static class AndroidKeyboard
    {
        /// <summary>
        /// 获取或设置用于访问 InputMethodManager 的 Activity。
        /// </summary>
        public static Activity Activity { get; set; }

        /// <summary>
        /// 在 Android 上输入文本时触发的事件，来源可以是软键盘或物理键盘。
        /// </summary>
        public static event EventHandler<TextInputEventArgs> TextInput;

        /// <summary>
        /// 显示软键盘。
        /// </summary>
        public static void Show()
        {
            if (Activity == null)
            {
                return;
            }

            // 键盘相关方法必须在 Android UI 线程上调用。
            Activity.RunOnUiThread(() =>
            {
                var imm = Activity.GetSystemService(Context.InputMethodService) as InputMethodManager;
                var view = Activity.CurrentFocus ?? Activity.Window?.DecorView;

                if (imm != null && view != null)
                {
                    // 修复：强制视图在触摸模式下接受焦点。
                    // MonoGame 的 SurfaceView 有时默认不会在触摸模式下接受焦点，
                    // 这会导致 RequestFocus() 失败，并使键盘立即显示后又隐藏。
                    view.Focusable = true;
                    view.FocusableInTouchMode = true;

                    // 请求焦点，确保视图可以接收键盘输入。
                    view.RequestFocus();
                    // 使用 Forced 标志，确保即使系统判断不应显示也会显示键盘。
                    imm.ShowSoftInput(view, ShowFlags.Forced);
                }
            });
        }

        /// <summary>
        /// 隐藏软键盘。
        /// </summary>
        public static void Hide()
        {
            if (Activity == null) return;

            // 键盘相关方法必须在 Android UI 线程上调用。
            Activity.RunOnUiThread(() =>
            {
                var imm = Activity.GetSystemService(Context.InputMethodService) as InputMethodManager;
                var view = Activity.CurrentFocus ?? Activity.Window?.DecorView;

                if (imm != null && view != null)
                {
                    imm.HideSoftInputFromWindow(view.WindowToken, HideSoftInputFlags.None);
                }
            });
        }

        /// <summary>
        /// 触发 <see cref="TextInput"/> 事件，由 MainActivity 的键盘处理器调用。
        /// </summary>
        public static void RaiseTextInput(char character, Keys key)
        {
            var args = new TextInputEventArgs(character, key);

            // Android Activity 回调运行在 UI 线程上；访问游戏或界面状态前
            // 需要切换回游戏线程，避免与更新和绘制循环发生竞争。
            if (MuGame.Instance == null)
            {
                TextInput?.Invoke(null, args);
                return;
            }

            MuGame.ScheduleOnMainThread(() => TextInput?.Invoke(null, args));
        }
    }
}
