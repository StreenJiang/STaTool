# 抓取流程脚本化设计（capture-flow.json）

## 意图

现场调试抓取流程（时序、步骤顺序、校验方式、回退目标）时，不重新编译就能调整。
当前 `ImageButtonClickerToolForm._steps` 已经是一张硬编码的步骤表，只是藏在 C# 常量里。

## 目标

- 7 步图像点击流程及每步行为由 exe 目录下的 `capture-flow.json` 描述。
- 文件缺失时退回内置默认流程（与当前行为一致），老安装包照常工作。
- 文件存在但有错误时，明确报出第几步、拒绝开始抓取，不带着错误流程现场跑。
- 每次开始抓取时读取一次，并把生效的步骤表写进日志。
- 失败回退由“单个目标”扩展为“有序回退列表”（新增：导出失败可回退到曲线表头）。

## 非目标

- 不做通用脚本引擎：无条件分支、循环、变量。
- 不支持新增按钮角色，仍为 MainForm 上配置的 7 个（更新/曲线表头/导出/BLM/保存/确认/关闭）。
- PLC 轮询、心跳、标识位、FinishType 写回、F10 停止、浮窗 UI 全部保持现状。

## 已选方案

JSON 步骤表（方案 1）。两个备选方案在讨论中排除：

- 完整动作 DSL（点击/敲键/删文件/校验文件组合成指令流）：为尚未出现的需求提前买单，
  现场填错后的排查成本高。
- 维持纯代码：现场每次调整都要重新构建、重新发安装包。

为以后留的口子：每步带 `action` 字段，当前只接受 `"click"`。将来要加动作类型是增量的。

## JSON 结构

文件路径：`{BaseDirectory}/capture-flow.json`（与 `config.json` 同目录，随安装包发布）。
Newtonsoft 反序列化，允许 `//` 注释。

```json
{
  "engine": {
    "locateRetries": 3,
    "locateRetryDelayMs": 100,
    "verifyTimeoutMs": 2000
  },
  "maxStepRetries": 3,
  "steps": [
    { "name": "更新", "action": "click", "button": "update",
      "verify": { "mode": "none" }, "clickTwice": true, "preClickDelayMs": 0 },

    { "name": "曲线表头", "action": "click", "button": "crvHeader",
      "verify": { "mode": "disappear" }, "clickBelow": true, "preClickDelayMs": 2000 },

    { "name": "导出到crv", "action": "click", "button": "export",
      "verify": { "mode": "appear", "image": "blm" }, "fallback": [3, 2] },

    { "name": "BLM Curve", "action": "click", "button": "blm",
      "verify": { "mode": "appear", "image": "save" }, "preClickDelayMs": 2000, "fallback": [3] },

    { "name": "保存", "action": "click", "button": "save",
      "verify": { "mode": "disappear" }, "isSaveStep": true },

    { "name": "确认", "action": "click", "button": "ok",
      "verify": { "mode": "disappear" } },

    { "name": "关闭", "action": "click", "button": "close",
      "verify": { "mode": "appear", "image": "update" } }
  ],
  "afterRound": {
    "curveFiles": ["Curves graph_ang.crv", "Curves graph.crv"],
    "checkAttempts": 10,
    "checkDelayMs": 100
  }
}
```

### 字段说明

| 字段 | 说明 |
|---|---|
| `steps[].name` | 仅用于日志 |
| `steps[].action` | 当前只支持 `"click"` |
| `steps[].button` | 按钮角色：`update` / `crvHeader` / `export` / `blm` / `save` / `ok` / `close`；角色到图片名的映射仍来自 MainForm 的 7 个下拉框（config.json 中各自的队列） |
| `steps[].verify` | `{ "mode": "none" \| "disappear" \| "appear", "image": 角色 }`；`appear` 必须给 `image`，不再隐含“下一步的按钮” |
| `steps[].clickTwice` | 点击两次（第二次失败只记日志） |
| `steps[].clickBelow` | 点击模板下方 1.5 倍模板高度处 |
| `steps[].preClickDelayMs` | 点击前等待，缺省 500 |
| `steps[].isSaveStep` | 保存步：先做另存为路径导航（受 config.json 的 `EnableSaveDialogNavigation` 控制）并删除旧曲线文件 |
| `steps[].fallback` | 1 基步骤序号的有序回退列表 |
| `engine.*` | 定位重试次数/间隔、点击后校验超时（原 `ImageRecognitionClicker` 常量） |
| `maxStepRetries` | 每个回退阶段最多重试次数 |
| `afterRound.*` | 全部步骤完成后的曲线文件保存校验 |

### 回退语义

某步失败时：按 `fallback` 顺序，先从 `fallback[0]` 重跑，最多 `maxStepRetries` 次；
仍失败则从 `fallback[1]` 重跑，依此类推；全部用尽才中止本轮（弹窗、向 PLC 写 ERROR）。

回退到第 N 步意味着从第 N 步开始按顺序重新执行（包括该步的 `preClickDelayMs`、
`isSaveStep` 副作用等）。计数按步独立、每轮清零，与当前实现一致。

默认流程相对现状的唯一行为变化：导出的回退从 `[3]` 变为 `[3, 2]`。

### UI 事实（2026-11-20 用户确认）

曲线表头按钮与曲线窗口分属**不同 tab**。曲线窗口打开时，曲线表头模板必然找不到。
因此「导出 → 回退曲线表头」只会在曲线窗口尚未打开时成功；窗口已打开时该阶段
会定位失败（约 300ms），随后用尽回退、中止本轮。

## 加载与校验

- 在 `ButtonStartFetch_Click` 里 `FileUtil.LoadConfig()` 之后加载一次。
- 文件不存在 → 内置默认流程，日志注明“使用内置默认流程”。
- 文件存在但校验失败 → 错误弹窗列出第几项什么错，拒绝开始抓取。校验项：
  `action` 只允许 `click`；`button`/`verify.image`/`fallback` 中的角色必须在 7 个角色内；
  `verify.mode` 三选一；`appear` 必须带 `image`；延迟与次数非负；`fallback` 序号在 1..steps.Count。
- 开始抓取时把生效步骤表逐条写入日志（名称、角色、校验方式、延迟、回退），
  沿用现有“模板图片 / 校验方式”的日志风格。

## 代码改动

1. 新增 `STaTool/utils/CaptureFlow.cs`：模型类、`Load()`、内置默认值、`Validate()`、日志输出。
2. `ImageButtonClickerToolForm`：
   - 删除 `_steps` 与 `StepDefinition` 及硬编码常量（`_maxStepRetries`、`_curveFileCheckAttempts` 等）；
   - 改为使用加载的流程；角色 → 图片名通过现有 `List<string>` 按固定角色顺序映射；
   - 回退逻辑由单一 `RetryFromStepIndex` 改为阶段列表。
3. `ImageRecognitionClicker`：定位重试次数/间隔、校验超时改为可传入参数，默认值不变。
4. `MainForm` 不变（仍构造 7 个图片名并传列表）。
5. 发布：`capture-flow.json` 复制到输出目录（csproj `CopyToOutputDirectory`）；
   `StaToolSetup.vdproj` 安装包需增加该文件条目（需 VS 构建，单独步骤）。

## 风险与待验证

- 曲线表头与曲线窗口是不同的 tab：导出失败且曲线窗口已打开时，回退到曲线表头
  必然定位失败并中止本轮（安全，不会误点）。现场需确认：这种情况下中止本轮
  是否可接受，还是应当优先重试导出。
- 现场手改 JSON 出错时的报错必须能看懂（含步骤序号与字段名）。
- 安装包若不包含默认 `capture-flow.json`，新装机器会走内置默认，行为仍正确。
