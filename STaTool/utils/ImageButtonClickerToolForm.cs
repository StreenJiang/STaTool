using log4net;
using StaTool.constants;
using STaTool.plc;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace STaTool.utils {
    public partial class ImageButtonClickerToolForm: Form {
        private ILog log;
        private MainForm _mainForm;

        // 钩子句柄
        private IntPtr _hookID = IntPtr.Zero;
        private LowLevelKeyboardProc _proc;

        private CancellationTokenSource _cts = new CancellationTokenSource();
        private volatile bool fetchingCurveData = false;

        private List<string> _imageButtons;
        private Action _resetControls;

        private string _plcIp;
        private int _plcPort;
        private string _curveStoragePath;
        private volatile bool _plcFlagDetected = false;
        private const int _checkDelay = 500;
        private const int _updateDoubleClickGap = 500;
        private const int _curveFileCheckAttempts = 10;
        private const int _curveFileCheckDelay = 100;
        private static readonly string[] _curveFiles = { "Curves graph_ang.crv", "Curves graph.crv" };

        /// <summary>
        /// 单个步骤的点击与校验行为。
        /// </summary>
        private sealed class StepDefinition {
            public ClickVerifyMode VerifyMode { get; init; }
            public int? AppearStepIndex { get; init; }
            public int ClickCount { get; init; } = 1;
            public int ClickGap { get; init; } = _updateDoubleClickGap;
            public bool ClickBelow { get; init; }
            public bool IsSaveStep { get; init; }
        }

        /// <summary>
        /// 按钮顺序与 MainForm.ButtonStartFetch_Click 中构造的按钮列表一致。
        /// </summary>
        private static readonly StepDefinition[] _steps = {
            new() { ClickCount = 2 },                                             // 更新：不校验，点两次
            new() { VerifyMode = ClickVerifyMode.Disappear, ClickBelow = true },  // 曲线表头：弹出新界面后按钮不可见
            new() { VerifyMode = ClickVerifyMode.Appear, AppearStepIndex = 3 },   // 导出：等待 BLM 按钮出现
            new() { VerifyMode = ClickVerifyMode.Disappear },                     // BLM：被弹窗挡住
            new() { VerifyMode = ClickVerifyMode.Disappear, IsSaveStep = true },  // 保存
            new() { VerifyMode = ClickVerifyMode.Disappear },                     // 确认
            new() { VerifyMode = ClickVerifyMode.Appear, AppearStepIndex = 0 },   // 关闭：等待更新按钮重新出现
        };

        public ImageButtonClickerToolForm(MainForm mainForm,
                                          List<string> imageButtons,
                                          FetchConfig fetchConfig,
                                          Action resetControls) {
            log = LogManager.GetLogger(GetType());
            _mainForm = mainForm;

            _proc = HookCallback;
            _hookID = SetHook(_proc);

            InitializeComponent();

            Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
            Location = new Point(
                workingArea.Right - Width,
                workingArea.Bottom - Height
            );
            Config config = FileUtil.LoadConfig();
            if (config.RepeatTimes != 0) {
                textBox_repeat_times.Text = config.RepeatTimes.ToString();
            }
            if (config.ClickInterval != 0) {
                textBox_click_interval.Text = config.ClickInterval.ToString();
            }

            _imageButtons = imageButtons;
            _plcIp = fetchConfig.PlcIp;
            _plcPort = fetchConfig.PlcPort;
            _curveStoragePath = fetchConfig.CurveStoragePath;
            _resetControls = resetControls;

            button_start_fetch.Click += ButtonStartFetch_Click;
            button_stop_fetch.Click += ButtonStopFetch_Click;
        }

        protected override void OnClosing(CancelEventArgs e) {
            base.OnClosing(e);

            if (fetchingCurveData) {
                if (WidgetUtils.ShowConfirmPopUp("曲线数据抓取中，确定关闭？")) {
                    StopFetch();
                    log.Info("Manually close fetching tool window.");
                } else {
                    e.Cancel = true;
                }
            }
        }

        protected override void OnShown(EventArgs e) {
            base.OnShown(e);
            button_start_fetch.PerformClick();
        }

        protected override void OnHandleDestroyed(EventArgs e) {
            _resetControls();
            StopFetch();
            base.OnHandleDestroyed(e);
        }

        private void ButtonStartFetch_Click(object? sender, EventArgs e) {
            string repeatTimesStr = textBox_repeat_times.Text;
            string clickIntervalStr = textBox_click_interval.Text;
            string checkIntervalStr = textBox_check_interval.Text;
            //string checkIntervalStr = text
            if (string.IsNullOrWhiteSpace(repeatTimesStr) || string.IsNullOrWhiteSpace(clickIntervalStr)
                || string.IsNullOrWhiteSpace(checkIntervalStr)) {
                WidgetUtils.ShowWarningPopUp("请填入所有必须信息！");
                return;
            }

            // Create modbus client
            var fx5UModbusClient = new Fx5uModbusClient();
            try {
                fx5UModbusClient.Connect(_plcIp, _plcPort);
                WidgetUtils.AppendMsg("PLC连接成功！");
            } catch (Exception ex) {
                WidgetUtils.ShowWarningPopUp($"无法使用【ip={_plcIp}，port={_plcPort}】连接到PLC！");
                log.Warn($"无法使用【ip={_plcIp}，port={_plcPort}】连接到PLC！", ex);
                return;
            }

            int repeatTimes = int.Parse(repeatTimesStr);
            int clickInterval = int.Parse(clickIntervalStr);
            int checkInterval = int.Parse(checkIntervalStr);

            Config config = FileUtil.LoadConfig();

            _cts = new CancellationTokenSource();
            CancellationToken token = _cts.Token;

            ActionsBeforeStarting(repeatTimes, clickInterval, checkInterval, config);

            Task.Run(async () => {
                WidgetUtils.AppendMsg("开始自动抓取曲线数据...");
                log.Info("Start fetching curve data...");

                var plcService = new PlcPollingService(fx5UModbusClient);
                var clicker = new ImageRecognitionClicker();

                if (!clicker.InitOk) {
                    WidgetUtils.AppendMsg("图像识别初始化失败，请检查截图是否正确！");
                    return;
                }

                try {
                    // 启动 PLC 轮询服务
                    _ = plcService.StartPollingAsync(
                        checkInterval,
                        config.PlcFlagPos,
                        config.PlcHeartBeatPos,
                        flag => {
                            _plcFlagDetected = flag;
                            if (flag) {
                                WidgetUtils.AppendMsg("收到PLC抓取曲线指令，正在进行曲线抓取...");
                            }
                        },
                        token);

                    // 主循环
                    while (!token.IsCancellationRequested) {
                        if (_plcFlagDetected) {
                            bool roundSucceeded = true;
                            int count = 0;

                            while (count < repeatTimes && !token.IsCancellationRequested) {
                                roundSucceeded = await RunRoundAsync(clicker, clickInterval, config.EnableSaveDialogNavigation, token);
                                if (roundSucceeded) {
                                    count++;
                                    WidgetUtils.AppendMsg($"第 {count} 次曲线抓取完毕，结果：抓取成功");
                                }
                                break;
                            }

                            if (roundSucceeded) {
                                // 重置 PLC 标志位
                                SetValueByResult(fx5UModbusClient, config.PlcFlagPos, false);
                                WidgetUtils.AppendMsg("曲线抓取完成。已重置PLC标识。");
                            } else {
                                // 向 PLC 报错，跳过本轮
                                SetValueByResult(fx5UModbusClient, config.PlcFlagPos, true);
                                WidgetUtils.AppendMsg("本轮曲线抓取失败，已跳过本轮抓取。");
                            }
                        }

                        await Task.Delay(_checkDelay, token);
                    }
                } catch (TaskCanceledException) {
                    WidgetUtils.AppendMsg("曲线抓取已取消。");
                } catch (Exception ex) {
                    log.Error($"曲线抓取过程中发生异常: {ex.Message}", ex);
                    WidgetUtils.AppendMsg($"发生错误: {ex.Message}");
                    SetValueByResult(fx5UModbusClient, config.PlcFlagPos, true);
                } finally {
                    // 确保资源释放
                    fx5UModbusClient.Disconnect();
                    WidgetUtils.AppendMsg("PLC连接已断开...");

                    ActionsAfterStopping();
                }
            }, token); // 将 token 传递到最外层的 Task.Run
        }

        /// <summary>
        /// 执行一轮按钮点击流程。任一环节失败会弹窗并返回 false。
        /// </summary>
        private async Task<bool> RunRoundAsync(ImageRecognitionClicker clicker, int clickInterval,
                                               bool enableSaveDialogNavigation, CancellationToken token) {
            DateTime roundStart = DateTime.Now;

            for (int i = 0; i < _imageButtons.Count; i++) {
                token.ThrowIfCancellationRequested();
                StepDefinition step = _steps[i];

                // 点击"保存"前一步：先把另存为对话框导航到配置目录，再删除旧曲线文件
                if (step.IsSaveStep && !string.IsNullOrEmpty(_curveStoragePath)) {
                    if (enableSaveDialogNavigation) {
                        clicker.NavigateSaveDialogTo(_curveStoragePath);
                    }

                    foreach (var file in _curveFiles) {
                        string filePath = Path.Combine(_curveStoragePath, file);
                        try {
                            if (File.Exists(filePath)) {
                                File.Delete(filePath);
                                if (File.Exists(filePath)) {
                                    throw new IOException("文件删除后仍然存在");
                                }
                                WidgetUtils.AppendMsg($"已删除曲线文件: {file}");
                            }
                        } catch (Exception ex) {
                            log.Warn($"删除曲线文件失败: {filePath}", ex);
                            WidgetUtils.ShowWarningPopUp(
                                $"曲线文件被占用，无法删除！\n\n" +
                                $"文件: {file}\n" +
                                $"路径: {_curveStoragePath}\n\n" +
                                $"请手动关闭占用该文件的程序后重试。");
                            return false;
                        }
                    }
                }

                string btnImg = FileUtil.GetImagePath(_imageButtons[i]);
                string? appearImg = step.AppearStepIndex is int appearIndex
                    ? FileUtil.GetImagePath(_imageButtons[appearIndex])
                    : null;

                if (!await clicker.ClickButtonByImage(btnImg, step.VerifyMode, appearImg,
                                                      clickBelow: step.ClickBelow)) {
                    log.Warn($"按钮点击失败: {_imageButtons[i]}, 图片: {btnImg}");
                    WidgetUtils.ShowErrorPopUp(
                        $"按钮操作失败，已中止本轮抓取！\n\n" +
                        $"按钮: {_imageButtons[i]}\n" +
                        $"图片: {btnImg}\n\n" +
                        $"请检查界面状态后重新触发。");
                    return false;
                }

                // 部分步骤点两次保险（当前仅更新）；第二次点击失败只记日志，不中止本轮
                if (step.ClickCount > 1) {
                    await Task.Delay(step.ClickGap, token);
                    if (!await clicker.ClickButtonByImage(btnImg, ClickVerifyMode.None)) {
                        log.Warn($"按钮第二次点击失败: {_imageButtons[i]}, 图片: {btnImg}");
                    }
                }

                await Task.Delay(clickInterval, token);
            }

            // 全部按钮点击完成后校验：配置目录中的曲线文件必须已在本轮被重新写入
            if (!string.IsNullOrEmpty(_curveStoragePath)
                && !await WaitForCurveFileSaved(_curveStoragePath, roundStart)) {
                log.Warn($"保存后未在配置目录中发现新的曲线文件: {_curveStoragePath}");
                WidgetUtils.ShowErrorPopUp(
                    $"保存失败：配置目录中未发现新的曲线文件！\n\n" +
                    $"路径: {_curveStoragePath}\n\n" +
                    $"请检查「另存为」对话框中的路径是否正确。");
                return false;
            }

            return true;
        }

        private void ActionsBeforeStarting(int repeatTimes, int clickInterval, int checkInterval, Config config) {
            // Update config
            config.RepeatTimes = repeatTimes;
            config.ClickInterval = clickInterval;
            config.CheckInterval = checkInterval;
            FileUtil.SaveConfig(config);

            button_start_fetch.Enabled = false;
            button_stop_fetch.Enabled = true;
            textBox_repeat_times.Enabled = false;
            textBox_click_interval.Enabled = false;
            textBox_check_interval.Enabled = false;

            fetchingCurveData = true;

            // Minimize MainForm
            _mainForm.WindowState = FormWindowState.Minimized;
        }

        private void SetValueByResult(Fx5uModbusClient client, int pos, bool failed) {
            if (!failed) {
                client.WriteRegister(pos, (int) FinishType.OK);
            } else {
                client.WriteRegister(pos, (int) FinishType.ERROR);
            }
        }

        /// <summary>
        /// 轮询检查配置目录中的曲线文件是否已在本轮被重新写入（最多等待约 1 秒）。
        /// </summary>
        private async Task<bool> WaitForCurveFileSaved(string storagePath, DateTime roundStart) {
            for (int attempt = 0; attempt < _curveFileCheckAttempts; attempt++) {
                try {
                    foreach (var file in _curveFiles) {
                        string filePath = Path.Combine(storagePath, file);
                        if (File.Exists(filePath) && File.GetLastWriteTime(filePath) >= roundStart) {
                            return true;
                        }
                    }
                } catch (Exception ex) {
                    log.Warn($"检查曲线文件保存结果失败: {ex.Message}", ex);
                }
                await Task.Delay(_curveFileCheckDelay);
            }
            return false;
        }

        private void ButtonStopFetch_Click(object? sender, EventArgs e) {
            StopFetch();
        }

        private void StopFetch() {
            WidgetUtils.AppendMsg("停止抓取曲线数据...");
            log.Info("Stop fetching curve data...");

            _cts.Cancel();
            ActionsAfterStopping();
        }

        private void ActionsAfterStopping() {
            fetchingCurveData = false;

            button_start_fetch.Enabled = true;
            button_stop_fetch.Enabled = false;
            textBox_repeat_times.Enabled = true;
            textBox_click_interval.Enabled = true;
            textBox_check_interval.Enabled = true;

            // Normalize MainForm
            _mainForm.WindowState = FormWindowState.Normal;
        }

        // 设置钩子
        private IntPtr SetHook(LowLevelKeyboardProc proc) {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule) {
                return SetWindowsHookEx(WH_KEYBOARD_LL, proc,
                    GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        // 卸载钩子
        protected override void OnFormClosed(FormClosedEventArgs e) {
            UnhookWindowsHookEx(_hookID);
            base.OnFormClosed(e);
        }

        // 回调函数
        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam) {
            if (nCode >= 0 && (wParam == (IntPtr) WM_KEYDOWN)) {
                int vkCode = Marshal.ReadInt32(lParam);
                Keys key = (Keys) vkCode;

                if (fetchingCurveData) {
                    if (key == Keys.F10) {
                        StopFetch();
                        return (IntPtr) 1;
                    }
                }

                // 如果你想阻止这个按键传递给系统，返回非零值
                // return (IntPtr)1;
            }
            return CallNextHookEx(_hookID, nCode, wParam, lParam);
        }

        // 钩子类型和 API 定义
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern IntPtr SetWindowsHookEx(int idHook,
            LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll")]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode,
            IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);
    }
}
