using Newtonsoft.Json;

namespace STaTool.utils {
    public static class CaptureFlowLoader {
        public const string FileName = "capture-flow.json";

        private static readonly JsonSerializerSettings _settings = new() {
            // 集合属性默认追加到初始值，导致 curveFiles/fallback 混入默认项；改为整体替换
            ObjectCreationHandling = ObjectCreationHandling.Replace,
            // 现场手改时拼错字段名必须报错，不能被静默忽略后跑错流程
            MissingMemberHandling = MissingMemberHandling.Error,
            // 显式 null 视为未写，保留属性的默认值
            NullValueHandling = NullValueHandling.Ignore,
        };

        public static string DefaultPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, FileName);

        public static CaptureFlowLoadResult Load(string? path = null) {
            string filePath = path ?? DefaultPath;
            if (!File.Exists(filePath)) {
                return new CaptureFlowLoadResult { Flow = CreateDefault(), UsedDefault = true };
            }

            try {
                CaptureFlow? flow = Deserialize(File.ReadAllText(filePath));
                if (flow == null) {
                    return new CaptureFlowLoadResult { Error = "流程文件内容为空" };
                }

                try {
                    Validate(flow);
                } catch (InvalidDataException ex) {
                    return new CaptureFlowLoadResult { Error = ex.Message };
                }

                return new CaptureFlowLoadResult { Flow = flow };
            } catch (Exception ex) {
                return new CaptureFlowLoadResult { Error = $"读取或解析流程文件失败：{ex.Message}" };
            }
        }

        private static CaptureFlow? Deserialize(string json) {
            return JsonConvert.DeserializeObject<CaptureFlow>(json, _settings);
        }

        /// <summary>
        /// 校验流程配置，失败时抛出带 1 基步骤序号与字段名的中文错误。
        /// </summary>
        public static void Validate(CaptureFlow flow) {
            if (flow.Steps.Count == 0) {
                throw new InvalidDataException("steps 不能为空");
            }
            if (flow.MaxStepRetries < 0) {
                throw new InvalidDataException("maxStepRetries 不能为负数");
            }
            if (flow.Engine.LocateRetries <= 0) {
                throw new InvalidDataException("engine.locateRetries 必须大于 0");
            }
            if (flow.Engine.LocateRetryDelayMs <= 0) {
                // 为 0 时点击后校验的等待循环无法推进，会在后台永久挂起
                throw new InvalidDataException("engine.locateRetryDelayMs 必须大于 0");
            }
            if (flow.Engine.VerifyTimeoutMs < 0) {
                throw new InvalidDataException("engine.verifyTimeoutMs 不能为负数");
            }
            if (flow.AfterRound.CheckAttempts < 0) {
                throw new InvalidDataException("afterRound.checkAttempts 不能为负数");
            }
            if (flow.AfterRound.CheckDelayMs < 0) {
                throw new InvalidDataException("afterRound.checkDelayMs 不能为负数");
            }

            for (int i = 0; i < flow.Steps.Count; i++) {
                FlowStep step = flow.Steps[i];
                string prefix = StepPrefix(i, step);

                if (step.Action != "click") {
                    throw new InvalidDataException($"{prefix}action 只支持 \"click\"");
                }
                if (!ButtonRoles.TryGetIndex(step.Button, out _)) {
                    throw new InvalidDataException(
                        $"{prefix}button \"{step.Button}\" 不是有效角色（{string.Join("/", ButtonRoles.Names)}）");
                }

                if (!VerifyModes.IsValid(step.Verify.Mode)) {
                    throw new InvalidDataException($"{prefix}verify.mode 必须是 none/disappear/appear");
                }
                if (step.Verify.Mode == VerifyModes.Appear) {
                    if (string.IsNullOrEmpty(step.Verify.Image)) {
                        throw new InvalidDataException($"{prefix}verify.mode 为 appear 时必须指定 image");
                    }
                    if (!ButtonRoles.TryGetIndex(step.Verify.Image, out _)) {
                        throw new InvalidDataException($"{prefix}verify.image \"{step.Verify.Image}\" 不是有效角色");
                    }
                }
                if (!string.IsNullOrEmpty(step.Verify.Image) && step.Verify.Mode != VerifyModes.Appear) {
                    throw new InvalidDataException($"{prefix}verify.image 已指定时 mode 必须为 appear");
                }

                if (step.PreClickDelayMs < 0) {
                    throw new InvalidDataException($"{prefix}preClickDelayMs 不能为负数");
                }

                foreach (int target in step.Fallback) {
                    if (target < 1 || target > flow.Steps.Count) {
                        throw new InvalidDataException(
                            $"{prefix}fallback 中的步骤序号 {target} 超出范围 1..{flow.Steps.Count}");
                    }
                }
            }
        }

        private static string StepPrefix(int index, FlowStep step) {
            return string.IsNullOrEmpty(step.Name)
                ? $"第 {index + 1} 步："
                : $"第 {index + 1} 步「{step.Name}」：";
        }

        /// <summary>
        /// 生成可写入日志的生效流程描述，每步一行。
        /// </summary>
        public static IReadOnlyList<string> Describe(CaptureFlow flow) {
            var lines = new List<string>();
            for (int i = 0; i < flow.Steps.Count; i++) {
                FlowStep step = flow.Steps[i];

                string line = $"步骤 {i + 1}/{flow.Steps.Count}：{step.Name} [{step.Button}]"
                            + $" 校验={VerifyModes.Describe(step.Verify)} 延迟={step.PreClickDelayMs}ms";
                if (step.ClickTwice) {
                    line += " 点击两次";
                }
                if (step.ClickBelow) {
                    line += " 点击模板下方";
                }
                if (step.Fallback.Count > 0) {
                    line += $" 回退={string.Join(",", step.Fallback)}";
                }
                lines.Add(line);
            }
            return lines;
        }

        /// <summary>
        /// 内置默认流程：读取编译进程序集的 capture-flow.json，与随包文件同源。
        /// </summary>
        public static CaptureFlow CreateDefault() {
            using Stream? stream = typeof(CaptureFlowLoader).Assembly
                .GetManifestResourceStream(typeof(CaptureFlowLoader), FileName);
            if (stream == null) {
                throw new InvalidOperationException($"内嵌默认流程 {FileName} 缺失");
            }

            using var reader = new StreamReader(stream);
            return Deserialize(reader.ReadToEnd())
                ?? throw new InvalidOperationException($"内嵌默认流程 {FileName} 为空");
        }
    }
}
