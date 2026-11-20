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
        private volatile bool _roundInProgress = false;
        private volatile bool _waitFlagClear = false;
        private int _roundNumber = 0;
        private const int _checkDelay = 500;
        private const int _stepDelay = 500;
        private const int _curveHeaderPreClickDelay = 2000;
        // 与 1.0.10 之前的默认点击间隔一致：弹出 BLM 列表后需等 2 秒才能稳定点中
        private const int _blmPreClickDelay = 2000;
        private const int _updateDoubleClickGap = 500;
        // 导出未弹出 BLM、BLM 点空时，各自每轮最多回退的次数
        private const int _maxStepRetries = 3;
        private const int _curveFileCheckAttempts = 10;
        private const int _curveFileCheckDelay = 100;
        private static readonly string[] _curveFiles = { "Curves graph_ang.crv", "Curves graph.crv" };

        /// <summary>
        /// 单个步骤的点击与校验行为。
        /// </summary>
        private sealed class StepDefinition {
            public string Name { get; init; } = "";
            public ClickVerifyMode VerifyMode { get; init; }
            public bool ClickTwice { get; init; }
            public bool ClickBelow { get; init; }
            public bool IsSaveStep { get; init; }
            public int PreClickDelay { get; init; } = _stepDelay;
            public int? RetryFromStepIndex { get; init; }
        }

        /// <summary>
        /// 按钮顺序与 MainForm.ButtonStartFetch_Click 中构造的按钮列表一致。
        /// Appear 校验统一等待「下一步」的按钮图片出现（最后一步回绕到第一步）。
        /// </summary>
        private static readonly StepDefinition[] _steps = {
            new() { Name = "更新", ClickTwice = true },                                          // 不校验，点两次
            new() { Name = "曲线表头", VerifyMode = ClickVerifyMode.Disappear, ClickBelow = true,
                    PreClickDelay = _curveHeaderPreClickDelay },                                  // 弹出新界面后按钮不可见
            new() { Name = "导出到crv", VerifyMode = ClickVerifyMode.Appear,
                    RetryFromStepIndex = 2 },                                                     // 等 BLM 出现；没弹出则重点导出
            new() { Name = "BLM Curve", VerifyMode = ClickVerifyMode.Appear,
                    PreClickDelay = _blmPreClickDelay, RetryFromStepIndex = 2 },                 // 等保存按钮出现；点空则回退导出
            new() { Name = "保存", VerifyMode = ClickVerifyMode.Disappear, IsSaveStep = true },      // 保存
            new() { Name = "确认", VerifyMode = ClickVerifyMode.Disappear },                         // 确认
            new() { Name = "关闭", VerifyMode = ClickVerifyMode.Appear },                            // 等待更新按钮重新出现
        };

        public ImageButtonClickerToolForm(MainForm mainForm,
                                          List<string> imageButtons,
                                          FetchConfig fetchConfig,
                                          Action resetControls) {
            log = LogManager.GetLogger(GetType());
            _mainForm = mainForm;

            _proc = HookCallback;
            try {
                _hookID = SetHook(_proc);
            } catch (Exception ex) {
                _hookID = IntPtr.Zero;
                log.Warn($"安装全局键盘钩子失败，F10 停止功能不可用: {ex.Message}", ex);
            }

            InitializeComponent();

            Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
            Location = new Point(
                workingArea.Right - Width,
                workingArea.Bottom - Height
            );
            Config config = FileUtil.LoadConfig();
            if (config.CheckInterval != 0) {
                textBox_check_interval.Text = config.CheckInterval.ToString();
            }

            // 浮窗日志与主界面日志同步显示
            WidgetUtils.FloatingLogBox = textBox_tool_log;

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
            try {
                _resetControls();
            } catch (Exception ex) {
                log.Warn($"恢复主界面控件失败: {ex.Message}", ex);
            }
            StopFetch();
            base.OnHandleDestroyed(e);
        }

        private void ButtonStartFetch_Click(object? sender, EventArgs e) {
            string checkIntervalStr = textBox_check_interval.Text;
            if (string.IsNullOrWhiteSpace(checkIntervalStr)) {
                WidgetUtils.ShowWarningPopUp("请填入所有必须信息！");
                return;
            }

            if (!int.TryParse(checkIntervalStr, out int checkInterval) || checkInterval <= 0) {
                WidgetUtils.ShowWarningPopUp("标识检查间隔必须是正整数！");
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

            Config config = FileUtil.LoadConfig();

            _cts = new CancellationTokenSource();
            CancellationToken token = _cts.Token;

            ActionsBeforeStarting(checkInterval, config);

            WidgetUtils.AppendMsg(
                $"抓取配置：PLC {_plcIp}:{_plcPort}，标识检查间隔 {checkInterval}ms，曲线目录 {_curveStoragePath}");

            // 每次点击后鼠标停到浮窗标题栏，避免悬停在目标按钮上弹出 tooltip 干扰识别
            Point parkPoint = new Point(Left + (Width / 2), Top + 10);

            Task.Run(async () => {
                WidgetUtils.AppendMsg("开始自动抓取曲线数据...");
                log.Info("Start fetching curve data...");

                var plcService = new PlcPollingService(fx5UModbusClient);
                var clicker = new ImageRecognitionClicker { ParkPoint = parkPoint };

                if (!clicker.InitOk) {
                    WidgetUtils.AppendMsg("图像识别初始化失败，请检查截图是否正确！");
                    return;
                }

                try {
                    // 启动 PLC 轮询服务（心跳与标识检测）
                    _ = plcService.StartPollingAsync(
                        checkInterval,
                        config.PlcFlagPos,
                        config.PlcHeartBeatPos,
                        flag => {
                            if (!flag) {
                                _plcFlagDetected = false;
                                _waitFlagClear = false;
                                return;
                            }

                            // 抓取进行中、或上一轮结果写入后还没看到 PLC 清零，均不接受新指令
                            if (!_roundInProgress && !_waitFlagClear) {
                                _plcFlagDetected = true;
                                WidgetUtils.AppendMsg("收到PLC抓取曲线指令，正在进行曲线抓取...");
                            }
                        },
                        token);
                    WidgetUtils.AppendMsg("PLC 轮询已启动，等待抓取指令...");

                    // 主循环：单轮失败只中止本轮，继续等待下一条 PLC 指令，保持心跳
                    while (!token.IsCancellationRequested) {
                        try {
                            if (_plcFlagDetected) {
                                // 先消费标志位，避免本轮结束后重复触发
                                _plcFlagDetected = false;
                                _roundInProgress = true;
                                bool flagWriteOk = true;

                                try {
                                    bool roundSucceeded = await RunRoundAsync(
                                        clicker, config.EnableSaveDialogNavigation, token);

                                    // 成功时重置 PLC 标志位；失败时向 PLC 报错，跳过本轮
                                    flagWriteOk = TrySetFlag(fx5UModbusClient, config.PlcFlagPos, !roundSucceeded);
                                    WidgetUtils.AppendMsg(roundSucceeded
                                        ? "曲线抓取完成。已重置PLC标识。"
                                        : "本轮曲线抓取失败，已跳过本轮抓取。");
                                } catch (OperationCanceledException) {
                                    throw;
                                } catch (Exception ex) {
                                    // 单轮异常不能结束整个抓取流程，否则 PLC 心跳会丢失
                                    log.Error($"本轮曲线抓取发生异常，已跳过本轮: {ex.Message}", ex);
                                    WidgetUtils.AppendMsg($"本轮曲线抓取发生异常，已跳过本轮: {ex.Message}");
                                    WidgetUtils.ShowErrorPopUp(
                                        $"本轮曲线抓取发生异常，已跳过本轮！\n\n{ex.Message}");
                                    flagWriteOk = TrySetFlag(fx5UModbusClient, config.PlcFlagPos, true);
                                } finally {
                                    _roundInProgress = false;
                                    // 写成功时等 PLC 清零后再接受下一条指令；写失败则不等待，避免收不到指令
                                    _waitFlagClear = flagWriteOk;
                                }
                            }
                        } catch (OperationCanceledException) {
                            break;
                        }

                        await Task.Delay(_checkDelay, token);
                    }
                } catch (OperationCanceledException) {
                    WidgetUtils.AppendMsg("曲线抓取已取消。");
                } catch (Exception ex) {
                    log.Error($"曲线抓取过程中发生异常: {ex.Message}", ex);
                    WidgetUtils.AppendMsg($"发生错误: {ex.Message}");
                } finally {
                    // 确保资源释放
                    try {
                        fx5UModbusClient.Disconnect();
                        WidgetUtils.AppendMsg("PLC连接已断开...");
                    } catch (Exception ex) {
                        log.Warn($"断开PLC连接失败: {ex.Message}", ex);
                    }

                    ActionsAfterStopping();
                }
            }, CancellationToken.None);
        }

        /// <summary>
        /// 执行一轮按钮点击流程。任一环节失败会弹窗并返回 false。
        /// </summary>
        private async Task<bool> RunRoundAsync(ImageRecognitionClicker clicker,
                                               bool enableSaveDialogNavigation, CancellationToken token) {
            DateTime roundStart = DateTime.Now;
            _roundNumber++;
            Stopwatch roundWatch = Stopwatch.StartNew();
            WidgetUtils.AppendMsg($"========== 第 {_roundNumber} 轮曲线抓取开始 ==========");

            // 每个步骤每轮最多回退 _maxStepRetries 次（导出、BLM 各自独立计数）
            int[] stepRetryCount = new int[_imageButtons.Count];

            void LogRoundFailure() => WidgetUtils.AppendMsg(
                $"========== 第 {_roundNumber} 轮曲线抓取失败（耗时 {roundWatch.ElapsedMilliseconds}ms）==========");

            for (int i = 0; i < _imageButtons.Count; i++) {
                token.ThrowIfCancellationRequested();
                StepDefinition step = _steps[i];
                WidgetUtils.AppendMsg($"── 步骤 {i + 1}/{_imageButtons.Count}：{step.Name}");

                // 每个步骤点击前按各自配置等待，给界面留出状态切换时间
                if (i > 0) {
                    WidgetUtils.AppendMsg($"    点击前等待 {step.PreClickDelay}ms");
                    await Task.Delay(step.PreClickDelay, token);
                }

                // 点击"保存"前一步：先把另存为对话框导航到配置目录，再删除旧曲线文件
                if (step.IsSaveStep && !string.IsNullOrEmpty(_curveStoragePath)) {
                    if (enableSaveDialogNavigation) {
                        clicker.NavigateSaveDialogTo(_curveStoragePath);
                    } else {
                        WidgetUtils.AppendMsg("    已关闭另存为路径导航，跳过该步骤");
                    }

                    foreach (var file in _curveFiles) {
                        string filePath = Path.Combine(_curveStoragePath, file);
                        try {
                            if (File.Exists(filePath)) {
                                File.Delete(filePath);
                                if (File.Exists(filePath)) {
                                    throw new IOException("文件删除后仍然存在");
                                }
                                WidgetUtils.AppendMsg($"    已删除旧曲线文件：{file}");
                            } else {
                                WidgetUtils.AppendMsg($"    旧曲线文件不存在：{file}");
                            }
                        } catch (Exception ex) {
                            log.Warn($"删除曲线文件失败: {filePath}", ex);
                            WidgetUtils.AppendMsg($"    删除曲线文件失败：{filePath}，{ex.Message}");
                            WidgetUtils.ShowWarningPopUp(
                                $"曲线文件被占用，无法删除！\n\n" +
                                $"文件: {file}\n" +
                                $"路径: {_curveStoragePath}\n\n" +
                                $"请手动关闭占用该文件的程序后重试。");
                            LogRoundFailure();
                            return false;
                        }
                    }
                }

                string btnImg = FileUtil.GetImagePath(_imageButtons[i]);
                string? appearImg = step.VerifyMode == ClickVerifyMode.Appear
                    ? FileUtil.GetImagePath(_imageButtons[(i + 1) % _imageButtons.Count])
                    : null;

                WidgetUtils.AppendMsg($"    模板图片：{Path.GetFileName(btnImg)}"
                    + (step.ClickBelow ? "（点击模板下方）" : ""));
                WidgetUtils.AppendMsg($"    校验方式：{DescribeVerify(step, appearImg)}"
                    + (step.ClickTwice ? "；点击两次" : ""));

                Stopwatch stepWatch = Stopwatch.StartNew();
                bool clicked = await clicker.ClickButtonByImage(btnImg, step.VerifyMode, appearImg,
                                                                clickBelow: step.ClickBelow);
                stepWatch.Stop();

                if (!clicked) {
                    WidgetUtils.AppendMsg(
                        $"    步骤 {i + 1} 失败：{step.Name}，耗时 {stepWatch.ElapsedMilliseconds}ms");

                    // 导出点空不弹出 BLM 列表，BLM 点空时列表同样消失——两者都回退「导出」重新弹出再试
                    if (step.RetryFromStepIndex is int retryFrom && stepRetryCount[i] < _maxStepRetries) {
                        stepRetryCount[i]++;
                        log.Warn($"按钮点击失败，回退到步骤 {retryFrom + 1} 重试（第 {stepRetryCount[i]}/{_maxStepRetries} 次）: {_imageButtons[i]}, 图片: {btnImg}");
                        WidgetUtils.AppendMsg(
                            $"    回退到步骤 {retryFrom + 1} 重新执行（第 {stepRetryCount[i]}/{_maxStepRetries} 次）");
                        i = retryFrom - 1;
                        continue;
                    }

                    log.Warn($"按钮点击失败: {_imageButtons[i]}, 图片: {btnImg}");
                    WidgetUtils.ShowErrorPopUp(
                        $"按钮操作失败，已中止本轮抓取！\n\n" +
                        $"按钮: {_imageButtons[i]}\n" +
                        $"图片: {btnImg}\n\n" +
                        $"请检查界面状态后重新触发。");
                    LogRoundFailure();
                    return false;
                }

                WidgetUtils.AppendMsg(
                    $"    步骤 {i + 1} 完成：{step.Name}，耗时 {stepWatch.ElapsedMilliseconds}ms");

                // 部分步骤点两次保险（当前仅更新）；第二次点击失败只记日志，不中止本轮
                if (step.ClickTwice) {
                    WidgetUtils.AppendMsg($"    执行第 2 次点击（间隔 {_updateDoubleClickGap}ms）");
                    await Task.Delay(_updateDoubleClickGap, token);
                    if (!await clicker.ClickButtonByImage(btnImg, ClickVerifyMode.None)) {
                        log.Warn($"按钮第二次点击失败: {_imageButtons[i]}, 图片: {btnImg}");
                        WidgetUtils.AppendMsg("    第 2 次点击失败（仅记录，不中止本轮）");
                    }
                }
            }

            // 全部按钮点击完成后校验：配置目录中的曲线文件必须已在本轮被重新写入
            if (!string.IsNullOrEmpty(_curveStoragePath)
                && !await WaitForCurveFileSaved(_curveStoragePath, roundStart)) {
                log.Warn($"保存后未在配置目录中发现新的曲线文件: {_curveStoragePath}");
                WidgetUtils.AppendMsg($"    保存校验失败：{_curveStoragePath} 下未发现本轮写入的曲线文件");
                WidgetUtils.ShowErrorPopUp(
                    $"保存失败：配置目录中未发现新的曲线文件！\n\n" +
                    $"路径: {_curveStoragePath}\n\n" +
                    $"请检查「另存为」对话框中的路径是否正确。");
                LogRoundFailure();
                return false;
            }

            roundWatch.Stop();
            WidgetUtils.AppendMsg(
                $"========== 第 {_roundNumber} 轮曲线抓取成功，总耗时 {roundWatch.ElapsedMilliseconds}ms ==========");
            return true;
        }

        /// <summary>
        /// 将步骤的校验方式转成日志可读文本。
        /// </summary>
        private static string DescribeVerify(StepDefinition step, string? appearImg) => step.VerifyMode switch {
            ClickVerifyMode.Disappear => "点击后等待按钮图片消失",
            ClickVerifyMode.Appear => $"点击后等待「{Path.GetFileNameWithoutExtension(appearImg ?? string.Empty)}」图片出现",
            _ => "不校验",
        };

        private void ActionsBeforeStarting(int checkInterval, Config config) {
            // Update config
            config.CheckInterval = checkInterval;
            FileUtil.SaveConfig(config);

            button_start_fetch.Enabled = false;
            button_stop_fetch.Enabled = true;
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
        /// 写入抓取结果失败时只记录日志，不影响后续轮询（否则心跳会停止）。
        /// </summary>
        private bool TrySetFlag(Fx5uModbusClient client, int pos, bool failed) {
            try {
                SetValueByResult(client, pos, failed);
                return true;
            } catch (Exception ex) {
                log.Warn($"向PLC写入抓取结果失败: {ex.Message}", ex);
                WidgetUtils.AppendMsg($"向PLC写入抓取结果失败: {ex.Message}");
                return false;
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
                        if (!File.Exists(filePath)) {
                            continue;
                        }
                        DateTime lastWrite = File.GetLastWriteTime(filePath);
                        if (lastWrite >= roundStart) {
                            WidgetUtils.AppendMsg(
                                $"    保存校验通过：{file}（写入时间 {lastWrite:HH:mm:ss}）");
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
            if (IsDisposed || Disposing) {
                return;
            }

            if (InvokeRequired) {
                try {
                    BeginInvoke(new Action(ActionsAfterStopping));
                } catch (InvalidOperationException) {
                    // 窗口正在销毁，忽略
                }
                return;
            }

            try {
                fetchingCurveData = false;

                button_start_fetch.Enabled = true;
                button_stop_fetch.Enabled = false;
                textBox_check_interval.Enabled = true;

                // Normalize MainForm
                if (_mainForm != null && !_mainForm.IsDisposed) {
                    _mainForm.WindowState = FormWindowState.Normal;
                }
            } catch (InvalidOperationException) {
                // 窗口正在/已经销毁（含 ObjectDisposedException），忽略
            }
        }

        // 设置钩子
        private IntPtr SetHook(LowLevelKeyboardProc proc) {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule? curModule = curProcess.MainModule) {
                if (curModule == null) {
                    return IntPtr.Zero;
                }

                return SetWindowsHookEx(WH_KEYBOARD_LL, proc,
                    GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        // 卸载钩子
        protected override void OnFormClosed(FormClosedEventArgs e) {
            if (_hookID != IntPtr.Zero) {
                UnhookWindowsHookEx(_hookID);
                _hookID = IntPtr.Zero;
            }

            if (WidgetUtils.FloatingLogBox == textBox_tool_log) {
                WidgetUtils.FloatingLogBox = null;
            }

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
