using Client.Main.Controls.UI;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MuAndroid
{
    public class AndroidTextFieldControl : TextFieldControl
    {
        public override void OnFocus()
        {
            base.OnFocus();

            Task.Run(async () =>
            {
                var result = await KeyboardInput.Show(
                    title: Label,
                    description: Placeholder,
                    defaultText: Value,
                    usePasswordMode: MaskValue
                );

                if (result != null)
                    Value = result;
            }).ConfigureAwait(false);


            //// 订阅 Android 文本输入事件（对软键盘和 scrcpy 至关重要）。
            //AndroidKeyboard.TextInput += OnTextInput;
            //AndroidKeyboard.Show();
        }

        public override void OnBlur()
        {
            base.OnBlur();

            //AndroidKeyboard.TextInput -= OnTextInput;
            //AndroidKeyboard.Hide();
        }

        private void OnTextInput(object sender, TextInputEventArgs e)
        {
            bool textChanged = false;

            // 按字符或按键代码处理控制键。
            if (e.Character == '\r' || e.Key == Keys.Enter)
            {
                OnEnterKeyPressed();
                OnValueChanged();
                return; // 回车键通常会消费该事件。
            }
            else if (e.Character == '\b' || e.Key == Keys.Back)
            {
                // 退格键：删除最后一个字符。
                if (_inputText.Length > 0)
                {
                    _inputText.Remove(_inputText.Length - 1, 1);
                    textChanged = true;
                }
            }
            else if (e.Character != '\0' && !char.IsControl(e.Character))
            {
                // 输入普通可打印字符。
                _inputText.Append(e.Character);
                textChanged = true;
            }

            if (textChanged)
            {
                UpdateScrollOffset();
                MoveCursorToEnd();
                OnValueChanged();
            }
        }
    }
}
