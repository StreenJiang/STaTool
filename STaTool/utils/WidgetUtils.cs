using System.Runtime.InteropServices;

namespace STaTool.utils {
    public class WidgetUtils {
        private static readonly ErrorProvider errorProvider;
        private static readonly ToolTip toolTip;
        public static TextBox? TextBox_realtime_log { get; set; }

        /// <summary>
        /// 可选的第二个日志显示窗口（曲线抓取浮窗），与主界面日志同步显示。
        /// </summary>
        public static TextBox? FloatingLogBox { get; set; }

        // 弹窗统一置顶，避免抓取过程中弹窗被其他窗口挡住而找不到
        private const uint MB_OK = 0x00000000;
        private const uint MB_YESNO = 0x00000004;
        private const uint MB_ICONERROR = 0x00000010;
        private const uint MB_ICONQUESTION = 0x00000020;
        private const uint MB_ICONWARNING = 0x00000030;
        private const uint MB_ICONINFORMATION = 0x00000040;
        private const uint MB_SETFOREGROUND = 0x00010000;
        private const uint MB_TOPMOST = 0x00040000;

        static WidgetUtils() {
            errorProvider = new ErrorProvider();
            toolTip = new ToolTip();
        }

        public static void AppendMsg(string msg) {
            string line = $"[{DateTime.Now:HH:mm:ss}] {msg.Replace("\0", "")}\r\n";
            AppendToLog(TextBox_realtime_log, line);
            AppendToLog(FloatingLogBox, line);
        }

        private static void AppendToLog(TextBox? box, string line) {
            if (box == null || box.IsDisposed) {
                return;
            }

            void Append() {
                if (box.IsDisposed) {
                    return;
                }
                box.AppendText(line);
            }

            try {
                if (box.InvokeRequired) {
                    box.BeginInvoke((Action) Append);
                } else {
                    Append();
                }
            } catch (InvalidOperationException) {
                // 窗口正在/已经销毁（含 ObjectDisposedException），忽略本次日志
            }
        }

        public static void SetError(Control ctrl, string message) {
            // Set error to control
            errorProvider.SetIconPadding(ctrl, 3);
            errorProvider.SetError(ctrl, message);

            // Show pop up message
            if (!string.IsNullOrEmpty(message)) {
                toolTip.Show(message, ctrl, 0, 30, 3000);
            }
        }

        public static bool ShowConfirmPopUp(string message)
            => ShowTopMostPopUp(message, "请确认", MB_YESNO, MB_ICONQUESTION) == DialogResult.Yes;

        public static DialogResult ShowNoticePopUp(string message)
            => ShowTopMostPopUp(message, "提示", MB_OK, MB_ICONINFORMATION);

        public static DialogResult ShowWarningPopUp(string message)
            => ShowTopMostPopUp(message, "警告", MB_OK, MB_ICONWARNING);

        public static DialogResult ShowErrorPopUp(string message)
            => ShowTopMostPopUp(message, "错误", MB_OK, MB_ICONERROR);

        private static DialogResult ShowTopMostPopUp(string message, string caption, uint buttons, uint icon) {
            int result = MessageBox(IntPtr.Zero, message, caption, buttons | icon | MB_TOPMOST | MB_SETFOREGROUND);
            return result switch {
                1 => DialogResult.OK,
                2 => DialogResult.Cancel,
                6 => DialogResult.Yes,
                7 => DialogResult.No,
                _ => DialogResult.None,
            };
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);
    }
}
