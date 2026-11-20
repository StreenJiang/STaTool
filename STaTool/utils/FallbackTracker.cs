namespace STaTool.utils {
    /// <summary>
    /// 按步骤记录回退阶段与次数。每个步骤每次失败调用一次 <see cref="NextRetry"/>。
    /// </summary>
    public sealed class FallbackTracker {
        private readonly IReadOnlyList<FlowStep> _steps;
        private readonly int _maxRetries;
        private readonly int[] _stages;
        private readonly int[] _attempts;

        public FallbackTracker(CaptureFlow flow) {
            _steps = flow.Steps;
            _maxRetries = flow.MaxStepRetries;
            _stages = new int[flow.Steps.Count];
            _attempts = new int[flow.Steps.Count];
        }

        /// <summary>
        /// 返回应回退到的 0 基步骤序号；无可用回退时返回 -1。
        /// attempt 为当前阶段第几次重试（1 起）。
        /// </summary>
        public int NextRetry(int stepIndex, out int attempt) {
            List<int> fallback = _steps[stepIndex].Fallback;

            while (_stages[stepIndex] < fallback.Count) {
                if (_attempts[stepIndex] < _maxRetries) {
                    _attempts[stepIndex]++;
                    attempt = _attempts[stepIndex];
                    return fallback[_stages[stepIndex]] - 1;
                }

                _stages[stepIndex]++;
                _attempts[stepIndex] = 0;
            }

            attempt = 0;
            return -1;
        }
    }
}
