# 抓取流程 JSON 化 实施计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 把抓取流程的 7 步点击表从 C# 常量搬到 `capture-flow.json`，现场改文件即可调整顺序、等待、校验与回退。

**Architecture:** 新增 `CaptureFlow` 模型与 `CaptureFlowLoader`（加载/校验/描述），`FallbackTracker` 负责有序回退调度；`ImageButtonClickerToolForm` 每次开始抓取时加载流程并驱动原有循环；`ImageRecognitionClicker` 的重试与超时改为可传参。

**Tech Stack:** .NET 6 / WinForms / C# 10 / Newtonsoft.Json 13.0.3 / xUnit（仅测试工程）

**Spec:** `docs/superpowers/specs/2026-11-20-capture-flow-json-design.md`

## Global Constraints

- 目标框架 `net6.0-windows`，`Nullable` 与 `ImplicitUsings` 均为 enable，保持现有代码风格。
- JSON 文件路径固定为 `{BaseDirectory}/capture-flow.json`，与 `config.json` 同目录。
- 不新增运行时依赖；测试工程可引入 xUnit 与 `Microsoft.NET.Test.Sdk`。
- `config.json` 的 `EnableSaveDialogNavigation` 保持不动，不复制进流程 JSON。
- 默认流程相对现状的唯一行为变化：导出的回退从 `[3]` 变为 `[3, 2]`。
- 角色名固定为 `update`/`crvHeader`/`export`/`blm`/`save`/`ok`/`close`，顺序与 MainForm 传入的 7 张图片顺序一致。
- 所有面向用户的日志与错误信息使用中文，风格与现有代码一致（`WidgetUtils.AppendMsg`、`ShowErrorPopUp`）。
- 内置默认流程与随包 `capture-flow.json` 必须逐字段一致。

## Review Focus

- 老安装环境没有 `capture-flow.json`：必须用内置默认照常启动，不能弹错或崩溃（Task 1 测试）。
- 现场手改 JSON 拼错（角色名、`verify.mode`）：拒绝开始并指出第几步哪个字段，不允许静默跑错流程（Task 3 测试）。
- `fallback` 使用 1 基步骤序号，最容易差一位导致回退到错误步骤（Task 4 测试钉死）。
- 步骤换序或删减后，`appear` 校验必须按显式 `image` 工作，不能隐含“下一步的按钮”（Task 2 测试）。
- JSON 中显式写 `null`（如 `"steps": null`）不能让程序崩溃，应转成校验错误（Task 3 测试）。

---

### Task 1: 测试工程、流程模型与内置默认流程

**Files:**
- Create: `STaTool.Tests/STaTool.Tests.csproj`
- Create: `STaTool.Tests/CaptureFlowLoaderTests.cs`
- Create: `STaTool/utils/CaptureFlow.cs`
- Create: `STaTool/utils/CaptureFlowLoader.cs`
- Modify: `STaTool.sln`（`dotnet sln add`）

**Interfaces:**
- Produces:
  - `STaTool.utils.CaptureFlow { FlowEngineOptions Engine; int MaxStepRetries; List<FlowStep> Steps; AfterRoundOptions AfterRound; }`
  - `STaTool.utils.FlowEngineOptions { int LocateRetries = 3; int LocateRetryDelayMs = 100; int VerifyTimeoutMs = 2000; }`
  - `STaTool.utils.FlowStep { string Name; string Action = "click"; string Button; VerifySpec Verify; bool ClickTwice; bool ClickBelow; int PreClickDelayMs = 500; bool IsSaveStep; List<int> Fallback; }`
  - `STaTool.utils.VerifySpec { string Mode = "none"; string? Image; }`
  - `STaTool.utils.AfterRoundOptions { List<string> CurveFiles; int CheckAttempts = 10; int CheckDelayMs = 100; }`
  - `STaTool.utils.CaptureFlowLoader { const string FileName = "capture-flow.json"; static string DefaultPath; static CaptureFlowLoadResult Load(string? path = null); static CaptureFlow CreateDefault(); }`
  - `STaTool.utils.CaptureFlowLoadResult { CaptureFlow? Flow; bool UsedDefault; string? Error; }`
  - `STaTool.utils.ButtonRoles { static readonly string[] Names = { "update", "crvHeader", "export", "blm", "save", "ok", "close" }; static bool TryGetIndex(string? role, out int index); static int IndexOf(string role); }`

- [ ] **Step 1: 创建测试工程**

`STaTool.Tests/STaTool.Tests.csproj` 内容：

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net6.0-windows</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.5.0" />
    <PackageReference Include="xunit" Version="2.4.2" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.4.5" />
  </ItemGroup>
  <ItemGroup>
    <Using Include="Xunit" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\STaTool\STaTool.csproj" />
  </ItemGroup>
</Project>
```

运行 `dotnet sln STaTool.sln add STaTool.Tests/STaTool.Tests.csproj`，确认解决方案中出现该工程。

- [ ] **Step 2: 写失败的测试**

`STaTool.Tests/CaptureFlowLoaderTests.cs`：

```csharp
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
}
```

- [ ] **Step 3: 运行测试确认失败**

Run: `dotnet test STaTool.Tests/STaTool.Tests.csproj -v q`
Expected: 编译失败，`CaptureFlowLoader` / `CaptureFlow` 不存在。

- [ ] **Step 4: 实现模型与内置默认流程**

`STaTool/utils/CaptureFlow.cs`：按 Interfaces 定义模型类；`CaptureFlowLoader.CreateDefault()` 返回：

| # | Name | Button | Verify | 其他 |
|---|---|---|---|---|
| 1 | 更新 | update | none | `ClickTwice = true`，`PreClickDelayMs = 0` |
| 2 | 曲线表头 | crvHeader | disappear | `ClickBelow = true`，`PreClickDelayMs = 2000` |
| 3 | 导出到crv | export | appear / blm | `Fallback = [3, 2]` |
| 4 | BLM Curve | blm | appear / save | `PreClickDelayMs = 2000`，`Fallback = [3]` |
| 5 | 保存 | save | disappear | `IsSaveStep = true` |
| 6 | 确认 | ok | disappear | — |
| 7 | 关闭 | close | appear / update | — |

`STaTool/utils/CaptureFlowLoader.cs`：`DefaultPath` 为 `Path.Combine(AppDomain.CurrentDomain.BaseDirectory, FileName)`；`Load` 在 `path ?? DefaultPath` 不存在时返回 `new CaptureFlowLoadResult { Flow = CreateDefault(), UsedDefault = true }`。文件存在的情况本任务先返回 `Error = "尚未实现"`，Task 2 补齐。

`ButtonRoles.TryGetIndex` 使用 `StringComparer.OrdinalIgnoreCase` 匹配 `Names`；`IndexOf` 在未知角色时抛 `ArgumentException`。

- [ ] **Step 5: 运行测试确认通过**

Run: `dotnet test STaTool.Tests/STaTool.Tests.csproj -v q`
Expected: PASS（1 个测试）。

- [ ] **Step 6: 提交**

```bash
git add STaTool.sln STaTool.Tests STaTool/utils/CaptureFlow.cs STaTool/utils/CaptureFlowLoader.cs
git commit -m "feat(flow): add capture flow model and built-in default"
```

---

### Task 2: 解析有效 JSON

**Files:**
- Modify: `STaTool/utils/CaptureFlowLoader.cs`
- Modify: `STaTool.Tests/CaptureFlowLoaderTests.cs`

**Interfaces:**
- Consumes: Task 1 的模型与 `Load` 签名。
- Produces: `Load` 对已存在且可解析的文件返回 `Flow`、`UsedDefault = false`、`Error = null`；未写的字段取模型默认值。

- [ ] **Step 1: 写失败的测试**

在 `CaptureFlowLoaderTests` 追加：

```csharp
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
```

- [ ] **Step 2: 运行测试确认失败**

Run: `dotnet test STaTool.Tests/STaTool.Tests.csproj -v q`
Expected: FAIL，`result.Error` 为“尚未实现”。

- [ ] **Step 3: 实现反序列化**

在 `Load` 的文件存在分支用 `JsonConvert.DeserializeObject<CaptureFlow>(json)`（Newtonsoft 原生支持 `//` 注释）。反序列化后做空值归一化：`Engine`、`Steps`、`AfterRound`、每步的 `Verify`/`Fallback`/`Name` 为 null 时替换为默认实例或空值。本任务不调用校验。

- [ ] **Step 4: 运行测试确认通过**

Run: `dotnet test STaTool.Tests/STaTool.Tests.csproj -v q`
Expected: PASS（2 个测试）。

- [ ] **Step 5: 提交**

```bash
git add STaTool/utils/CaptureFlowLoader.cs STaTool.Tests/CaptureFlowLoaderTests.cs
git commit -m "feat(flow): parse capture-flow.json"
```

---

### Task 3: 校验与错误信息

**Files:**
- Modify: `STaTool/utils/CaptureFlowLoader.cs`
- Modify: `STaTool.Tests/CaptureFlowLoaderTests.cs`

**Interfaces:**
- Produces: `public static void Validate(CaptureFlow flow)`（校验失败抛 `InvalidDataException`，消息中文并带 1 基步骤序号）；`Load` 捕获该异常，返回 `Flow = null, UsedDefault = false, Error = ex.Message`。

- [ ] **Step 1: 写失败的测试**

在 `CaptureFlowLoaderTests` 追加（使用 `Theory` 表）：

```csharp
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
```

注意第 6 个用例：只有 1 步时 `fallback` 的合法范围是 1..1，`[7, 9]` 中第一个越界值即触发错误。

- [ ] **Step 2: 运行测试确认失败**

Run: `dotnet test STaTool.Tests/STaTool.Tests.csproj -v q`
Expected: FAIL，`Error` 为 null 或流程被接受。

- [ ] **Step 3: 实现 `Validate` 并接入 `Load`**

规则（顺序执行，遇错即抛）：

| 检查 | 错误消息（示意） |
|---|---|
| `Steps` 为空 | `steps 不能为空` |
| `MaxStepRetries < 0` | `maxStepRetries 不能为负数` |
| `Engine.*` 任一 `< 0` | `engine.{字段} 不能为负数` |
| `AfterRound.CheckAttempts/CheckDelayMs < 0` | `afterRound.{字段} 不能为负数` |
| `Action != "click"` | `第 {i} 步「{name}」：action 只支持 "click"` |
| `Button` 非角色 | `第 {i} 步「{name}」：button "{v}" 不是有效角色（update/crvHeader/export/blm/save/ok/close）` |
| `Verify.Mode` 非 none/disappear/appear | `第 {i} 步「{name}」：verify.mode 必须是 none/disappear/appear` |
| `Mode == "appear"` 且无 `Image` | `第 {i} 步「{name}」：verify.mode 为 appear 时必须指定 image` |
| `Verify.Image` 非角色 | `第 {i} 步「{name}」：verify.image "{v}" 不是有效角色` |
| `PreClickDelayMs < 0` | `第 {i} 步「{name}」：preClickDelayMs 不能为负数` |
| `Fallback` 值不在 1..`Steps.Count` | `第 {i} 步「{name}」：fallback 中的步骤序号 {v} 超出范围 1..{n}` |

`{i}` 为 1 基步骤序号；`name` 为空时该段省略。`Load` 中捕获 `InvalidDataException` 写入 `Error`；`JsonReaderException`/IO 异常写入 `读取或解析流程文件失败：{ex.Message}`。

- [ ] **Step 4: 运行测试确认通过**

Run: `dotnet test STaTool.Tests/STaTool.Tests.csproj -v q`
Expected: PASS（14 个测试）。

- [ ] **Step 5: 提交**

```bash
git add STaTool/utils/CaptureFlowLoader.cs STaTool.Tests/CaptureFlowLoaderTests.cs
git commit -m "feat(flow): validate capture flow and report step-level errors"
```

---

### Task 4: 有序回退调度

**Files:**
- Create: `STaTool/utils/FallbackTracker.cs`
- Create: `STaTool.Tests/FallbackTrackerTests.cs`

**Interfaces:**
- Consumes: `CaptureFlow`、`FlowStep.Fallback`、`CaptureFlow.MaxStepRetries`。
- Produces:
  - `STaTool.utils.FallbackTracker(int stepCount)`
  - `int NextRetry(CaptureFlow flow, int stepIndex, out int attempt, out int retryFrom1Based)`——返回 0 基步骤序号表示应回退到哪一步；无可用回退返回 `-1`。`attempt` 为当前阶段第几次重试（1 起）。

- [ ] **Step 1: 写失败的测试**

`STaTool.Tests/FallbackTrackerTests.cs`：

```csharp
using STaTool.utils;

namespace STaTool.Tests;

public class FallbackTrackerTests {
    [Fact]
    public void ExportStep_WalksSelfThenCurveHeaderThenGivesUp() {
        var flow = CaptureFlowLoader.CreateDefault();
        var tracker = new FallbackTracker(flow.Steps.Count);
        var targets = new List<(int Index, int Attempt, int From)>();

        for (int k = 0; k < 10; k++) {
            int index = tracker.NextRetry(flow, 2, out int attempt, out int from);
            if (index < 0) break;
            targets.Add((index, attempt, from));
        }

        Assert.Equal(new[] {
            (2, 1, 3), (2, 2, 3), (2, 3, 3),
            (1, 1, 2), (1, 2, 2), (1, 3, 2),
        }, targets);
    }

    [Fact]
    public void StepWithoutFallback_GivesUpImmediately() {
        var flow = CaptureFlowLoader.CreateDefault();
        var tracker = new FallbackTracker(flow.Steps.Count);

        Assert.Equal(-1, tracker.NextRetry(flow, 0, out _, out _));
    }

    [Fact]
    public void CountersArePerStep() {
        var flow = CaptureFlowLoader.CreateDefault();
        var tracker = new FallbackTracker(flow.Steps.Count);

        Assert.Equal(2, tracker.NextRetry(flow, 3, out int attempt, out int from));
        Assert.Equal((1, 3), (attempt, from));
        Assert.Equal(2, tracker.NextRetry(flow, 2, out attempt, out from));
        Assert.Equal((1, 3), (attempt, from));
    }
}
```

- [ ] **Step 2: 运行测试确认失败**

Run: `dotnet test STaTool.Tests/STaTool.Tests.csproj -v q`
Expected: 编译失败，`FallbackTracker` 不存在。

- [ ] **Step 3: 实现 `FallbackTracker`**

内部维护两个长度 `stepCount` 的数组：`_stage[stepIndex]`、`_attempts[stepIndex]`。`NextRetry` 逻辑：

```csharp
var fallback = flow.Steps[stepIndex].Fallback;
while (_stage[stepIndex] < fallback.Count) {
    if (_attempts[stepIndex] < flow.MaxStepRetries) {
        _attempts[stepIndex]++;
        attempt = _attempts[stepIndex];
        retryFrom1Based = fallback[_stage[stepIndex]];
        return retryFrom1Based - 1;
    }
    _stage[stepIndex]++;
    _attempts[stepIndex] = 0;
}
attempt = 0;
retryFrom1Based = 0;
return -1;
```

- [ ] **Step 4: 运行测试确认通过**

Run: `dotnet test STaTool.Tests/STaTool.Tests.csproj -v q`
Expected: PASS（17 个测试）。

- [ ] **Step 5: 提交**

```bash
git add STaTool/utils/FallbackTracker.cs STaTool.Tests/FallbackTrackerTests.cs
git commit -m "feat(flow): add ordered fallback scheduler"
```

---

### Task 5: 随包默认 JSON、日志描述与发布验证

**Files:**
- Create: `STaTool/capture-flow.json`
- Modify: `STaTool/STaTool.csproj`
- Modify: `STaTool/utils/CaptureFlowLoader.cs`
- Modify: `STaTool.Tests/CaptureFlowLoaderTests.cs`

**Interfaces:**
- Produces: `public static IReadOnlyList<string> Describe(CaptureFlow flow)`——每个步骤一行，包含 `步骤 i/n：{name} [{button}]`、校验方式、`延迟={ms}ms`，并附加 `点击两次`/`点击模板下方`/`回退={a,b}`（仅非空时）。

- [ ] **Step 1: 创建随包默认文件**

`STaTool/capture-flow.json` 内容与 `CreateDefault()` 完全一致（允许 `//` 注释；字段按 spec 示例）。第一步 `"preClickDelayMs": 0`。

- [ ] **Step 2: 让构建与发布都复制该文件**

在 `STaTool/STaTool.csproj` 的 `<Project>` 内加入：

```xml
<ItemGroup>
  <None Update="capture-flow.json" CopyToOutputDirectory="PreserveNewest" CopyToPublishDirectory="PreserveNewest" />
</ItemGroup>
```

- [ ] **Step 3: 写失败的测试**

在 `CaptureFlowLoaderTests` 追加（文件顶部补 `using Newtonsoft.Json;` 与 `using System.Runtime.CompilerServices;`；Newtonsoft 经 ProjectReference 传递可用）：

```csharp
[Fact]
public void ShippedFlow_MatchesBuiltInDefault([CallerFilePath] string thisFile = "") {
    string repoRoot = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(thisFile)!, ".."));
    string shipped = Path.Combine(repoRoot, "STaTool", "capture-flow.json");

    var result = CaptureFlowLoader.Load(shipped);

    Assert.Null(result.Error);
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
```

- [ ] **Step 4: 运行测试确认失败**

Run: `dotnet test STaTool.Tests/STaTool.Tests.csproj -v q`
Expected: 编译失败（`Describe` 不存在）。

- [ ] **Step 5: 实现 `Describe`**

按 Interfaces 的格式生成；校验方式文案沿用现有 `DescribeVerify`：`none` → `不校验`，`disappear` → `等待按钮消失`，`appear` → `等待 {image} 出现`。

- [ ] **Step 6: 运行测试确认通过**

Run: `dotnet test STaTool.Tests/STaTool.Tests.csproj -v q`
Expected: PASS（19 个测试）。

- [ ] **Step 7: 验证发布输出包含该文件**

Run: `dotnet publish STaTool/STaTool.csproj -c Release -p:PublishProfile=FolderProfile`
Expected: 输出无错误；随后 `Test-Path STaTool/bin/Release/net6.0-windows/publish/win-x64/capture-flow.json` 返回 `True`。

说明：安装器 `StaToolSetup.vdproj` 使用 `PublishItems` 输出组，publish 目录中的文件会被自动收录，无需改 vdproj；用 Visual Studio 构建安装包时确认其被包含即可（需人工验证）。

- [ ] **Step 8: 提交**

```bash
git add STaTool/capture-flow.json STaTool/STaTool.csproj STaTool/utils/CaptureFlowLoader.cs STaTool.Tests/CaptureFlowLoaderTests.cs
git commit -m "feat(flow): ship default capture-flow.json"
```

---

### Task 6: `ImageRecognitionClicker` 参数化

**Files:**
- Modify: `STaTool/utils/ImageRecognitionClicker.cs`

**Interfaces:**
- Produces: `public int LocateRetries { get; init; } = 3;`、`public int LocateRetryDelayMs { get; init; } = 100;`、`public int VerifyTimeoutMs { get; init; } = 2000;`
- Consumes: 无（Task 7 通过对象初始化器传入流程中的 `engine` 值）。

- [ ] **Step 1: 替换常量**

- 删除 `RETRY_DELAY`、`LOCATE_RETRIES`、`VERIFY_TIMEOUT` 常量（`STEP_DELAY` 保留，供另存为导航使用）。
- 新增上述三个 `init` 属性，默认值保持现行为。
- `ClickOnce` 的循环上限与等待改用属性；`PollUntil` 的循环上限与超时文案改用 `VerifyTimeoutMs`；`WaitForDisappear`/`WaitForAppear` 的文案插值同步改为 `VerifyTimeoutMs`。

- [ ] **Step 2: 构建确认**

Run: `dotnet build STaTool/STaTool.csproj -v q`
Expected: 0 个错误（既有警告可保留）。

- [ ] **Step 3: 提交**

```bash
git add STaTool/utils/ImageRecognitionClicker.cs
git commit -m "refactor(clicker): make retry and timeout limits configurable"
```

---

### Task 7: 窗体接入流程 JSON

**Files:**
- Modify: `STaTool/utils/ImageButtonClickerToolForm.cs`
- Modify: `docs/verification.md`

**Interfaces:**
- Consumes: `CaptureFlowLoader.Load/Describe`、`FallbackTracker`、`ButtonRoles.IndexOf`、`FlowStep` 全部字段、`AfterRoundOptions`。
- Produces: 无对外新接口。

- [ ] **Step 1: 开始抓取时加载并校验流程**

在 `ButtonStartFetch_Click` 的 `checkInterval` 校验之后、创建 `Fx5uModbusClient` 之前：

```csharp
var flowResult = CaptureFlowLoader.Load();
if (flowResult.Error != null) {
    WidgetUtils.ShowErrorPopUp(
        $"抓取流程配置有误，已拒绝开始：\n\n{flowResult.Error}\n\n文件：{CaptureFlowLoader.DefaultPath}");
    return;
}

CaptureFlow flow = flowResult.Flow!;
if (flowResult.UsedDefault) {
    WidgetUtils.AppendMsg("未找到 capture-flow.json，使用内置默认流程");
}
foreach (string line in CaptureFlowLoader.Describe(flow)) {
    WidgetUtils.AppendMsg(line);
}
```

把 `flow` 传入 `Task.Run` 闭包，并在构造 clicker 时传入参数：

```csharp
var clicker = new ImageRecognitionClicker {
    ParkPoint = parkPoint,
    LocateRetries = flow.Engine.LocateRetries,
    LocateRetryDelayMs = flow.Engine.LocateRetryDelayMs,
    VerifyTimeoutMs = flow.Engine.VerifyTimeoutMs,
};
```

- [ ] **Step 2: 删除硬编码步骤表**

删除嵌套类 `StepDefinition`、静态字段 `_steps`，以及 `_stepDelay`、`_curveHeaderPreClickDelay`、`_blmPreClickDelay`、`_maxStepRetries`、`_curveFileCheckAttempts`、`_curveFileCheckDelay`、`_curveFiles`。保留 `_checkDelay`、`_updateDoubleClickGap`。

- [ ] **Step 3: 用流程驱动单轮循环**

`RunRoundAsync` 参数改为 `(ImageRecognitionClicker clicker, CaptureFlow flow, bool enableSaveDialogNavigation, CancellationToken token)`；主循环调用处同步修改。

循环内：
- 上限改为 `flow.Steps.Count`，变量类型 `FlowStep step = flow.Steps[i];`
- 点击前等待改为 `if (step.PreClickDelayMs > 0)`（不再有 `i > 0` 限制）
- 保存步：旧文件列表改用 `flow.AfterRound.CurveFiles`
- 模板图片：`FileUtil.GetImagePath(_imageButtons[ButtonRoles.IndexOf(step.Button)])`
- 校验方式：`step.Verify.Mode` 映射到 `ClickVerifyMode`；`appear` 的图片为 `step.Verify.Image` 非空时取对应角色图片，否则 `null`
- 步骤失败的回退：

```csharp
int retryIndex = fallback.NextRetry(flow, i, out int attempt, out int retryFrom);
if (retryIndex >= 0) {
    log.Warn($"按钮点击失败，回退到步骤 {retryFrom} 重试（第 {attempt}/{flow.MaxStepRetries} 次）: {_imageButtons[i]}, 图片: {btnImg}");
    WidgetUtils.AppendMsg($"    回退到步骤 {retryFrom} 重新执行（第 {attempt}/{flow.MaxStepRetries} 次）");
    i = retryIndex - 1;   // for 循环随后 +1
    continue;
}
```

`FallbackTracker` 在 `RunRoundAsync` 开头按 `flow.Steps.Count` 创建，每轮新建（计数每轮清零）。

现有的 `DescribeVerify(StepDefinition, string?)` 改为接收 `FlowStep`，按 `step.Verify.Mode` 生成文案：`none` → 不校验；`disappear` → 点击后等待按钮图片消失；`appear` → 点击后等待「{图片名}」出现。

- [ ] **Step 4: 保存后校验改用流程配置**

`WaitForCurveFileSaved(string storagePath, DateTime roundStart, AfterRoundOptions options)`：循环 `options.CheckAttempts` 次、间隔 `options.CheckDelayMs`、文件列表 `options.CurveFiles`。调用处传 `flow.AfterRound`。

- [ ] **Step 5: 构建与测试**

Run: `dotnet build STaTool/STaTool.csproj -v q` → 0 错误。
Run: `dotnet test STaTool.Tests/STaTool.Tests.csproj -v q` → 全部通过。

- [ ] **Step 6: 更新待验证清单**

在 `docs/verification.md` 的“自动抓取：BLM 校验与回退”表后追加“导出 → 曲线表头 回退”一行（未验证；注明曲线表头与曲线窗口是不同 tab，窗口打开时该回退必然定位失败并中止本轮），并新增“抓取流程 JSON”小节，列出：文件缺失回退内置默认、JSON 校验失败拒绝开始、角色映射、回退列表语义、首步延迟为 0。把原“点击前等待 / 步骤间隔 / 定位重试 / 点击后校验”等行的参数说明改为“由 capture-flow.json 控制”。

- [ ] **Step 7: 提交**

```bash
git add STaTool/utils/ImageButtonClickerToolForm.cs docs/verification.md
git commit -m "feat(capture): drive capture flow from capture-flow.json"
```

---

## 手工验收清单（现场前）

- [ ] 把 `capture-flow.json` 改坏一个角色名，启动抓取 → 弹窗指出第几步、哪个字段，抓取不开始。
- [ ] 删除 `capture-flow.json`，启动抓取 → 日志显示“使用内置默认流程”，流程正常。
- [ ] 把导出的 `fallback` 改为 `[3]` 并制造导出失败 → 只重试导出，不再回退曲线表头。
- [ ] 把曲线表头 `preClickDelayMs` 改为 4000 → 日志中的等待时间同步变化。
