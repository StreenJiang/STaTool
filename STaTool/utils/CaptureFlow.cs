namespace STaTool.utils {
    public class CaptureFlow {
        public FlowEngineOptions Engine { get; set; } = new();
        public int MaxStepRetries { get; set; } = 3;
        public List<FlowStep> Steps { get; set; } = new();
        public AfterRoundOptions AfterRound { get; set; } = new();
    }

    public class FlowEngineOptions {
        public int LocateRetries { get; set; } = 3;
        public int LocateRetryDelayMs { get; set; } = 100;
        public int VerifyTimeoutMs { get; set; } = 2000;
    }

    public class FlowStep {
        public string Name { get; set; } = "";
        public string Action { get; set; } = "click";
        public string Button { get; set; } = "";
        public VerifySpec Verify { get; set; } = new();
        public bool ClickTwice { get; set; }
        public bool ClickBelow { get; set; }
        public int PreClickDelayMs { get; set; } = 500;
        public bool IsSaveStep { get; set; }
        public List<int> Fallback { get; set; } = new();
    }

    public class VerifySpec {
        public string Mode { get; set; } = "none";
        public string? Image { get; set; }
    }

    /// <summary>
    /// verify.mode 的取值与转换，校验、日志和点击器共用同一份定义。
    /// </summary>
    public static class VerifyModes {
        public const string None = "none";
        public const string Disappear = "disappear";
        public const string Appear = "appear";

        public static bool IsValid(string? mode) => mode is None or Disappear or Appear;

        public static ClickVerifyMode ToClickVerifyMode(string? mode) => mode switch {
            Disappear => ClickVerifyMode.Disappear,
            Appear => ClickVerifyMode.Appear,
            _ => ClickVerifyMode.None,
        };

        public static string Describe(VerifySpec verify) => verify.Mode switch {
            Disappear => "点击后等待按钮图片消失",
            Appear => $"点击后等待「{verify.Image}」图片出现",
            _ => "不校验",
        };
    }

    public class AfterRoundOptions {
        public List<string> CurveFiles { get; set; } = new() { "Curves graph_ang.crv", "Curves graph.crv" };
        public int CheckAttempts { get; set; } = 10;
        public int CheckDelayMs { get; set; } = 100;
    }

    public class CaptureFlowLoadResult {
        public CaptureFlow? Flow { get; init; }
        public bool UsedDefault { get; init; }
        public string? Error { get; init; }
    }

    /// <summary>
    /// 按钮角色到 MainForm 中 7 张图片顺序的映射。
    /// </summary>
    public static class ButtonRoles {
        public static readonly string[] Names = { "update", "crvHeader", "export", "blm", "save", "ok", "close" };

        public static bool TryGetIndex(string? role, out int index) {
            index = -1;
            if (string.IsNullOrEmpty(role)) {
                return false;
            }

            for (int i = 0; i < Names.Length; i++) {
                if (string.Equals(Names[i], role, StringComparison.OrdinalIgnoreCase)) {
                    index = i;
                    return true;
                }
            }

            return false;
        }

        public static int IndexOf(string role) {
            return TryGetIndex(role, out int index)
                ? index
                : throw new ArgumentException($"未知的按钮角色: {role}", nameof(role));
        }
    }
}
