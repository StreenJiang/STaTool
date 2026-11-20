using Newtonsoft.Json;
using STaTool.utils;

namespace STaTool.Tests;

public class CaptureFlowLoaderTests {
    [Fact]
    public void Load_MissingFile_ReturnsBuiltInDefault() {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");

        var result = CaptureFlowLoader.Load(path);

        Assert.True(result.UsedDefault);
        Assert.Null(result.Error);
        var flow = Assert.IsType<CaptureFlow>(result.Flow);
        Assert.Equal(7, flow.Steps.Count);
        Assert.Equal(new[] { 3, 2 }, flow.Steps[2].Fallback);
        Assert.Equal(new[] { 3 }, flow.Steps[3].Fallback);
        Assert.True(flow.Steps[0].ClickTwice);
        Assert.Equal(0, flow.Steps[0].PreClickDelayMs);
        Assert.True(flow.Steps[1].ClickBelow);
        Assert.Equal(2000, flow.Steps[1].PreClickDelayMs);
        Assert.Equal(2000, flow.Steps[3].PreClickDelayMs);
        Assert.True(flow.Steps[4].IsSaveStep);
        Assert.Equal("appear", flow.Steps[2].Verify.Mode);
        Assert.Equal("blm", flow.Steps[2].Verify.Image);
        Assert.Equal("save", flow.Steps[3].Verify.Image);
        Assert.Equal("update", flow.Steps[6].Verify.Image);
        Assert.Equal(3, flow.Engine.LocateRetries);
        Assert.Equal(100, flow.Engine.LocateRetryDelayMs);
        Assert.Equal(2000, flow.Engine.VerifyTimeoutMs);
        Assert.Equal(3, flow.MaxStepRetries);
        Assert.Equal(10, flow.AfterRound.CheckAttempts);
        Assert.Equal(100, flow.AfterRound.CheckDelayMs);
    }

    [Fact]
    public void Load_ValidJson_ReadsAllFieldsAndKeepsDefaults() {
        string json = """
        {
          // 允许注释
          "engine": { "locateRetries": 5, "locateRetryDelayMs": 50, "verifyTimeoutMs": 4000 },
          "maxStepRetries": 2,
          "steps": [
            { "name": "先导出", "button": "export",
              "verify": { "mode": "appear", "image": "blm" }, "preClickDelayMs": 10, "fallback": [1] },
            { "name": "后更新", "button": "update", "clickTwice": true }
          ],
          "afterRound": { "curveFiles": [ "a.crv" ], "checkAttempts": 5, "checkDelayMs": 20 }
        }
        """;
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        File.WriteAllText(path, json);

        var result = CaptureFlowLoader.Load(path);

        Assert.Null(result.Error);
        Assert.False(result.UsedDefault);
        var flow = result.Flow!;
        Assert.Equal(5, flow.Engine.LocateRetries);
        Assert.Equal(50, flow.Engine.LocateRetryDelayMs);
        Assert.Equal(4000, flow.Engine.VerifyTimeoutMs);
        Assert.Equal(2, flow.MaxStepRetries);
        Assert.Equal(2, flow.Steps.Count);

        Assert.Equal("先导出", flow.Steps[0].Name);
        Assert.Equal("export", flow.Steps[0].Button);
        Assert.Equal("appear", flow.Steps[0].Verify.Mode);
        Assert.Equal("blm", flow.Steps[0].Verify.Image);
        Assert.Equal(10, flow.Steps[0].PreClickDelayMs);
        Assert.Equal(new[] { 1 }, flow.Steps[0].Fallback);

        Assert.Equal("click", flow.Steps[1].Action);
        Assert.Equal("none", flow.Steps[1].Verify.Mode);
        Assert.Null(flow.Steps[1].Verify.Image);
        Assert.Equal(500, flow.Steps[1].PreClickDelayMs);
        Assert.Empty(flow.Steps[1].Fallback);

        Assert.Equal("a.crv", Assert.Single(flow.AfterRound.CurveFiles));
        Assert.Equal(5, flow.AfterRound.CheckAttempts);
        Assert.Equal(20, flow.AfterRound.CheckDelayMs);
    }

    private static CaptureFlowLoadResult LoadJson(string json) {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        File.WriteAllText(path, json);
        return CaptureFlowLoader.Load(path);
    }

    [Theory]
    [InlineData("""{ "steps": [ { "name": "x", "button": "update", "action": "type" } ] }""", "第 1 步", "action")]
    [InlineData("""{ "steps": [ { "button": "foo", "verify": { "mode": "none" } } ] }""", "第 1 步", "button")]
    [InlineData("""{ "steps": [ { "button": "update", "verify": { "mode": "wait" } } ] }""", "第 1 步", "verify.mode")]
    [InlineData("""{ "steps": [ { "button": "export", "verify": { "mode": "appear" } } ] }""", "第 1 步", "image")]
    [InlineData("""{ "steps": [ { "button": "export", "verify": { "mode": "appear", "image": "foo" } } ] }""", "第 1 步", "image")]
    [InlineData("""{ "steps": [ { "button": "blm", "verify": { "mode": "none" }, "fallback": [ 7, 9 ] } ] }""", "第 1 步", "fallback")]
    [InlineData("""{ "steps": [ { "button": "update", "verify": { "mode": "none" }, "preClickDelayMs": -1 } ] }""", "第 1 步", "preClickDelayMs")]
    [InlineData("""{ "steps": [ { "button": "update", "verify": { "mode": "none" } } ], "maxStepRetries": -1 }""", "maxStepRetries", "maxStepRetries")]
    [InlineData("""{ "steps": [ { "button": "update", "verify": { "mode": "none" } } ], "engine": { "verifyTimeoutMs": -1 } }""", "engine.verifyTimeoutMs", "负数")]
    [InlineData("""{ "steps": [ { "button": "update", "verify": { "mode": "none" } } ], "engine": { "locateRetryDelayMs": 0 } }""", "engine.locateRetryDelayMs", "大于 0")]
    [InlineData("""{ "steps": [ { "button": "update", "verify": { "mode": "none" } } ], "engine": { "locateRetries": 0 } }""", "engine.locateRetries", "大于 0")]
    [InlineData("""{ "steps": [ { "button": "update", "verify": { "mode": "none" }, "fallbak": [1] } ] }""", "fallbak", "读取或解析流程文件失败")]
    [InlineData("""{ "steps": [ { "button": "export", "verify": { "image": "blm" } } ] }""", "第 1 步", "image")]
    [InlineData("""{ "steps": [] }""", "steps", "steps")]
    [InlineData("""{ "steps": null }""", "steps", "steps")]
    public void Load_InvalidFlow_ReturnsErrorWithoutFlow(string json, string expectA, string expectB) {
        var result = LoadJson(json);

        Assert.Null(result.Flow);
        Assert.False(result.UsedDefault);
        Assert.NotNull(result.Error);
        Assert.Contains(expectA, result.Error);
        Assert.Contains(expectB, result.Error);
    }

    [Fact]
    public void Load_MalformedJson_ReturnsErrorWithoutFlow() {
        var result = LoadJson("{ \"steps\": [");

        Assert.Null(result.Flow);
        Assert.NotNull(result.Error);
    }

    [Fact]
    public void ShippedFlow_MatchesBuiltInDefault() {
        // 测试输出目录为 STaTool.Tests/bin/<Configuration>/net6.0-windows，上溯四层到仓库根
        string repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        string shipped = Path.Combine(repoRoot, "STaTool", "capture-flow.json");

        var result = CaptureFlowLoader.Load(shipped);

        Assert.Null(result.Error);
        Assert.False(result.UsedDefault);
        Assert.Equal(JsonConvert.SerializeObject(CaptureFlowLoader.CreateDefault()),
                     JsonConvert.SerializeObject(result.Flow));
    }

    [Fact]
    public void Describe_RendersOneLinePerStepWithFallback() {
        var lines = CaptureFlowLoader.Describe(CaptureFlowLoader.CreateDefault());

        Assert.Equal(7, lines.Count);
        Assert.Contains("更新", lines[0]);
        Assert.Contains("update", lines[0]);
        Assert.Contains("回退=3,2", lines[2]);
        Assert.DoesNotContain("回退", lines[1]);
    }
}
