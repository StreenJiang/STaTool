using log4net;
using OpenCvSharp;
using System.Drawing.Imaging;
using WindowsInput;
using WindowsInput.Native;

namespace STaTool.utils {

    /// <summary>
    /// 点击后的校验方式。
    /// </summary>
    public enum ClickVerifyMode {
        /// <summary>不校验，点击后直接视为成功。</summary>
        None,
        /// <summary>等待按钮图片消失。</summary>
        Disappear,
        /// <summary>等待另一张图片（通常是下一步的按钮）出现。</summary>
        Appear
    }

    public class ImageRecognitionClicker {
        private ILog log;
        private readonly InputSimulator _inputSimulator = new InputSimulator();
        private const int STEP_DELAY = 500;

        /// <summary>定位失败后的重试次数。</summary>
        public int LocateRetries { get; init; } = 3;
        /// <summary>定位重试间隔，同时用于点击后校验的轮询间隔。</summary>
        public int LocateRetryDelayMs { get; init; } = 100;
        /// <summary>点击后校验的最长等待时间。</summary>
        public int VerifyTimeoutMs { get; init; } = 2000;

        public bool InitOk { get; set; } = true;

        /// <summary>
        /// 每次点击后鼠标停留的位置（通常是浮窗标题栏）。
        /// 鼠标若一直悬停在目标按钮上，会弹出同名 tooltip（如悬停「导出到crv」），
        /// 该提示文字会被后续截图识别误匹配，干扰点击与回退。
        /// </summary>
        public System.Drawing.Point? ParkPoint { get; set; }

        public ImageRecognitionClicker() {
            log = LogManager.GetLogger(GetType());
        }

        /// <summary>
        /// 通过图像识别点击按钮。点击前定位失败按 <see cref="LocateRetryDelayMs"/> 间隔重试，最多 <see cref="LocateRetries"/> 次；
        /// 点击后按 verifyMode 校验，校验期间周期轮询，最多等待 <see cref="VerifyTimeoutMs"/>，不会重复点击。
        /// </summary>
        /// <param name="templateImagePath">按钮模板图片路径(PNG)</param>
        /// <param name="verifyMode">点击后的校验方式</param>
        /// <param name="appearImagePath">verifyMode 为 Appear 时，需要等待出现的模板图片路径</param>
        /// <param name="clickBelow">true 时点击模板下方区域（曲线表头专用）</param>
        /// <param name="threshold">匹配阈值(0-1)</param>
        /// <returns>是否成功点击</returns>
        public async Task<bool> ClickButtonByImage(string templateImagePath,
                                                   ClickVerifyMode verifyMode,
                                                   string? appearImagePath = null,
                                                   bool clickBelow = false,
                                                   double threshold = 0.9) {
            using var templateMat = LoadTemplate(templateImagePath);
            if (templateMat == null) {
                return false;
            }

            if (!await ClickOnce(templateMat, templateImagePath, threshold, clickBelow)) {
                return false;
            }

            return verifyMode switch {
                ClickVerifyMode.Disappear => await WaitForDisappear(templateMat, templateImagePath, threshold, clickBelow),
                ClickVerifyMode.Appear => await WaitForAppear(appearImagePath, threshold),
                _ => true,
            };
        }

        /// <summary>
        /// 按 100ms 间隔轮询，直到按钮图片消失；超时返回 false。
        /// </summary>
        private Task<bool> WaitForDisappear(Mat templateMat, string templateImagePath,
                                            double threshold, bool clickBelow) {
            return PollUntil(
                () => FindTemplate(templateMat, templateImagePath, threshold, clickBelow) == null,
                "校验通过：按钮图片已消失",
                $"校验超时：按钮图片在 {VerifyTimeoutMs}ms 内仍未消失");
        }

        /// <summary>
        /// 按 100ms 间隔轮询，直到指定图片出现；超时返回 false。
        /// </summary>
        private async Task<bool> WaitForAppear(string? appearImagePath, double threshold) {
            if (string.IsNullOrEmpty(appearImagePath)) {
                log.Warn("Appear verification requires a template image path.");
                return false;
            }

            using var appearMat = LoadTemplate(appearImagePath);
            if (appearMat == null) {
                return false;
            }

            return await PollUntil(
                () => FindTemplate(appearMat, appearImagePath, threshold, clickBelow: false) != null,
                $"校验通过：目标图片「{Path.GetFileName(appearImagePath)}」已出现",
                $"校验超时：目标图片「{Path.GetFileName(appearImagePath)}」在 {VerifyTimeoutMs}ms 内未出现");
        }

        /// <summary>
        /// 按固定间隔轮询，直到条件成立；超时记录日志并返回 false。
        /// </summary>
        private async Task<bool> PollUntil(Func<bool> condition, string successMessage, string timeoutMessage) {
            // 间隔为 0 时 waited 无法推进，会永久挂起；校验已拒绝该配置，这里再做兜底
            int delay = Math.Max(1, LocateRetryDelayMs);
            for (int waited = 0; waited <= VerifyTimeoutMs; waited += delay) {
                if (condition()) {
                    WidgetUtils.AppendMsg($"    {successMessage}");
                    return true;
                }
                await Task.Delay(delay);
            }

            log.Warn(timeoutMessage);
            WidgetUtils.AppendMsg($"    {timeoutMessage}");
            return false;
        }

        /// <summary>
        /// 将「另存为」对话框导航到指定目录：Ctrl+L 聚焦顶部地址栏，输入路径后回车。
        /// </summary>
        /// <param name="directoryPath">目标目录路径</param>
        public void NavigateSaveDialogTo(string directoryPath) {
            WidgetUtils.AppendMsg($"    另存为路径导航：目标目录 {directoryPath}");

            // 1. 聚焦顶部地址栏
            _inputSimulator.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_L);
            _inputSimulator.Keyboard.Sleep(STEP_DELAY);
            WidgetUtils.AppendMsg($"    Ctrl+L 聚焦地址栏，等待 {STEP_DELAY}ms");

            // 2. 全选并输入目录路径（路径可能含中文，使用 Unicode 输入）
            _inputSimulator.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_A);
            _inputSimulator.Keyboard.Sleep(STEP_DELAY);
            WidgetUtils.AppendMsg($"    Ctrl+A 全选，等待 {STEP_DELAY}ms");

            GlobalInputSimulator.SendUnicodeText(directoryPath);
            WidgetUtils.AppendMsg($"    已输入路径，等待 {STEP_DELAY}ms");
            _inputSimulator.Keyboard.Sleep(STEP_DELAY);

            // 3. 回车导航到该目录
            _inputSimulator.Keyboard.KeyPress(VirtualKeyCode.RETURN);
            WidgetUtils.AppendMsg($"    回车确认路径，等待 {STEP_DELAY}ms");
            _inputSimulator.Keyboard.Sleep(STEP_DELAY);
        }

        /// <summary>
        /// 加载并转换模板图像，加载失败返回 null。
        /// </summary>
        private Mat? LoadTemplate(string templateImagePath) {
            var templateImage = new Mat(templateImagePath, ImreadModes.Color);
            if (templateImage.Empty()) {
                templateImage.Dispose();
                log.Warn($"Cannot load image template, template [{templateImagePath}] is null.");
                WidgetUtils.AppendMsg($"无法加载模板图片：{templateImagePath}");
                return null;
            }

            var templateMat = new Mat();
            if (templateImage.Channels() == 3)
                Cv2.CvtColor(templateImage, templateMat, ColorConversionCodes.BGR2BGRA);
            else
                templateImage.CopyTo(templateMat);

            templateImage.Dispose();
            return templateMat;
        }

        /// <summary>
        /// 定位并点击一次，定位失败按间隔重试，最多 <see cref="LocateRetries"/> 次。
        /// </summary>
        private async Task<bool> ClickOnce(Mat templateMat, string templateImagePath, double threshold, bool clickBelow) {
            for (int attempt = 1; attempt <= LocateRetries; attempt++) {
                var point = FindTemplate(templateMat, templateImagePath, threshold, clickBelow);
                if (point.HasValue) {
                    ClickAt(point.Value.X, point.Value.Y);
                    WidgetUtils.AppendMsg($"    已点击坐标 ({point.Value.X}, {point.Value.Y})");
                    return true;
                }

                if (attempt < LocateRetries) {
                    await Task.Delay(LocateRetryDelayMs);
                }
            }

            log.Warn($"Cannot find matched button with image template [{templateImagePath}] after {LocateRetries} attempts.");
            WidgetUtils.AppendMsg($"    定位失败：连续 {LocateRetries} 次未找到按钮模板");
            return false;
        }

        /// <summary>
        /// 截屏并进行一次模板匹配，返回点击坐标；未匹配到返回 null。
        /// </summary>
        private System.Drawing.Point? FindTemplate(Mat templateMat, string templateImagePath, double threshold, bool clickBelow) {
            try {
                // CaptureScreen 始终返回 8UC4，与转换后的模板类型一致
                using var screenMat = CaptureScreen();

                var matchResult = MatchTemplate(screenMat, templateMat, threshold);
                if (!matchResult.IsMatchFound) {
                    return null;
                }

                return new System.Drawing.Point(
                    matchResult.Location.X + (templateMat.Width / 2),
                    clickBelow
                        ? matchResult.Location.Y + (int) Math.Abs(templateMat.Height * 1.5)
                        : matchResult.Location.Y + (templateMat.Height / 2)
                );
            } catch (Exception ex) {
                // 记录异常，由调用方决定是否重试
                log.Warn($"Attempt to match button with image template [{templateImagePath}] failed at {DateTime.Now:HH:mm:ss.fff}. Error: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 截取屏幕图像
        /// </summary>
        private Mat CaptureScreen() {
            var bounds = Screen.PrimaryScreen.Bounds;
            using var bitmap = new Bitmap(bounds.Width, bounds.Height);

            using (var graphics = Graphics.FromImage(bitmap)) {
                graphics.CopyFromScreen(bounds.X, bounds.Y, 0, 0, bounds.Size);
            }

            return BitmapToMat(bitmap);
        }

        /// <summary>
        /// 将Bitmap转换为Mat
        /// </summary>
        private Mat BitmapToMat(Bitmap bitmap) {
            // CaptureScreen 始终产生 32bppArgb 位图，直接锁定位图数据，避免再复制一整屏
            var bitmapData = bitmap.LockBits(
                new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                ImageLockMode.ReadOnly,
                PixelFormat.Format32bppArgb);

            try {
                // FromPixelData 只包装指针、不复制像素。必须 Clone 到 OpenCV 管理的内存，
                // 否则 UnlockBits / 位图被回收后 Mat 仍指向已释放内存，模板匹配时会导致进程闪退。
                using var wrapped = Mat.FromPixelData(bitmap.Height, bitmap.Width,
                        MatType.CV_8UC4,
                        bitmapData.Scan0,
                        bitmapData.Stride);
                return wrapped.Clone();
            } finally {
                bitmap.UnlockBits(bitmapData);
            }
        }

        /// <summary>
        /// 模板匹配
        /// </summary>
        private (bool IsMatchFound, OpenCvSharp.Point Location) MatchTemplate(Mat source, Mat template, double threshold) {
            // 确保图像类型一致
            if (source.Type() != template.Type()) {
                // 将模板图像转换为源图像类型
                using var convertedTemplate = new Mat();
                template.ConvertTo(convertedTemplate, source.Type());
                template = convertedTemplate;
            }

            using var result = new Mat();
            Cv2.MatchTemplate(source, template, result, TemplateMatchModes.CCoeffNormed);

            Cv2.MinMaxLoc(result, out _, out double maxVal, out _, out OpenCvSharp.Point maxLoc);

            return (maxVal >= threshold, maxLoc);
        }

        /// <summary>
        /// 在指定坐标模拟鼠标点击
        /// </summary>
        private void ClickAt(int x, int y) {
            // 移动鼠标到目标位置
            Cursor.Position = new System.Drawing.Point(x, y);

            // 模拟鼠标点击
            //GlobalInputSimulator.GlobalClick(x, y);
            _inputSimulator.Mouse
                .LeftButtonDown()
                .Sleep(50)
                .LeftButtonUp();

            // 点击后立即把鼠标移开（浮窗标题栏），避免悬停 tooltip 干扰后续截图识别
            if (ParkPoint is System.Drawing.Point park) {
                Cursor.Position = park;
            }
        }
    }
}
