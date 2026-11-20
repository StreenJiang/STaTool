using STaTool.utils;

namespace STaTool.Tests;

public class FallbackTrackerTests {
    [Fact]
    public void ExportStep_WalksSelfThenCurveHeaderThenGivesUp() {
        var flow = CaptureFlowLoader.CreateDefault();
        var tracker = new FallbackTracker(flow);
        var targets = new List<(int Index, int Attempt, int From)>();

        for (int k = 0; k < 10; k++) {
            int index = tracker.NextRetry(2, out int attempt);
            if (index < 0) break;
            targets.Add((index, attempt, index + 1));
        }

        Assert.Equal(new[] {
            (2, 1, 3), (2, 2, 3), (2, 3, 3),
            (1, 1, 2), (1, 2, 2), (1, 3, 2),
        }, targets);
    }

    [Fact]
    public void StepWithoutFallback_GivesUpImmediately() {
        var flow = CaptureFlowLoader.CreateDefault();
        var tracker = new FallbackTracker(flow);

        Assert.Equal(-1, tracker.NextRetry(0, out _));
    }

    [Fact]
    public void CountersArePerStep() {
        var flow = CaptureFlowLoader.CreateDefault();
        var tracker = new FallbackTracker(flow);

        Assert.Equal(2, tracker.NextRetry(3, out int attempt));
        Assert.Equal(1, attempt);
        Assert.Equal(2, tracker.NextRetry(2, out attempt));
        Assert.Equal(1, attempt);
    }
}
