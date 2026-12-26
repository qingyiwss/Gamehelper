# Review 002 — 上游 v1.5.24 对齐

评审对象：`zh-cn` 相对上游 `45aa181`（`v1.5.24`）的 18 个提交 / 49 个文件（+1802 / −300）。
评审时间：2026-12-23。三个视角各自独立出结论，不合并、不互相排序。

---

## 一、规范轴（`code-review` skill，Standards）

### 硬违反

1. `GameHelper/Localization/README.md` 明确禁止「把译文当唯一 ImGui ID」，但 `Plugins/Hiveblood`、`Plugins/SimpleBars`、`Plugins/Autopot` 的 `T()` / `L()` 仍直接作为 Checkbox / Slider / Combo 的 ID；只有 `Plugins/StashUtility` 已改用 `PluginText.Label(...)`。`ZH-CN.md:36` 还把这套做法当成既定约定写下来 → **规范互相冲突，需要裁決**。
2. README「Plugin resources」要求插件以 `en-US.json` 为基准，缺键回退英文；Autopot / Hiveblood / SimpleBars 只有 `zh-CN.json`，回退走代码里的英文 fallback。

### 判断题（不挡合入）

- `GameOffsets/StaticOffsetsPatterns.cs:12` 与 `:36-41` 的签名、name 完全相同，`Core.cs:254` 的 fallback 因此等价，重扫改动实际无效（重复定义 + 死分支）。
- `Plugins/Autopot/AutopotCore.cs:643/650` 已翻好 `statusDetail`，`:210` 又用英文字面再翻一次，中文下不可达。
- `GameHelper/Utils/PatternFinder.cs:104` 的 `foreach` 第一轮必 return，是假循环（多命中只取第一个）。
- `OverlayLocalization.cs:189` 与 `PluginLocalization.cs:98` 的两份 `LoadResources` 合并循环逐行相同，可抽共用 loader。
- `GetForegroundWindow` 在 `PManager.cs:35` 与 `User32.cs:1091` 重复声明，PManager 已有 `CTOUtils` alias 可直接用。

### 处置

- 第 1 条冲突：本分支约定是「插件界面用 `PluginText.Label`，`T()` 只给纯文本」，Hiveblood/SimpleBars/Autopot 是更早的提交，本轮不改；已在 `ZH-CN.md` 记录为遗留，后续按插件逐个换成 `Label`。
- 其余为判断项，不阻塞。

---

## 二、Spec 轴（R1–R6）

| 条目 | 判定 | 说明 |
|---|---|---|
| R1 | 达成 | 改非单档发布后标题为 `v1.5.24`；单档下 `Core.cs:112` 取 `Assembly.Location` 为空会退回 `Dev`（本轮已换发布方式） |
| R2 | 达成（有缺口） | 叠加层正常；1.5.24 新增的插件更新器 64 键官方无 zh-CN，仍英文 |
| R3 | 达成（数目由 15 → 16） | Atlas 1.0.11 / LootTracker 1.0.2 由官方 release 装入，旧版 Atlas2 与新 Atlas 冲突已停用 |
| R4 | 达成 | 18 笔全本地提交，merge-base `45aa181`，无残留冲突 |
| R5 | 达成 | 5 目录清空，覆盖率按新文件集重算并逐键对账 |
| R6 | 达成 | 0 error，`out-full\Plugins` 19 目录与上游一致 |

范围争议（`Atlas2` 89 键 overlay、`MemoryReadDiagnostics.cs`、`PatternFinder.cs`）都是本轮之前的提交带进来的，本轮只做合并与已确认的修补，未扩写。

---

## 三、爆炸半径轴（`surgeon-reviewer` persona）

### 终判：**SHIP WITH FIXES**

3 条发现全部落在合并前就存在的代码上，没有一条由本次 merge 引入；按用户「先装好新版」的要求本次照发，三条都记在这里待单独修。

#### WILL BREAK

1. **AHK 载入失败会覆盖用户规则**
   `Plugins/AutoHotKeyTrigger/AutoHotKeyTriggerCore.cs:454-461` 与 `:472-482`：配置文件解析失败时 `catch` 只记日志，随后仍 `this.Settings = loaded ?? new AutoHotKeyTriggerSettings()`，而 `SaveSettings()` 无条件 `File.WriteAllText`；`PManager.cs:545-558` 的 autosave 会在关设置窗（`SettingsWindow.cs:272`）或退出（`:1074`）时把损坏的配置替换成默认值 → 用户写了几十条的 AHK 规则一次性丢失。
   修法：`loadFailed` 时 `SaveSettings` 直接 return，或写前先留 `.bak`。

2. **F9 热键在游戏里永远不触发**
   `GameHelper/Plugin/PManager.cs:618` 要求 `GetForegroundWindow() == Core.Overlay.Handle`，但 overlay 只在被 hover 时才 clickable（`ThirdParty/ClickableTransparentOverlay/Win32/Utils.cs` 的 `InitTransparency` / `SetOverlayClickable`，其余时间 `WS_EX_TRANSPARENT`），游戏运行时前台永远是游戏窗口 → 判定恒为 false。
   修法：把游戏窗口 handle 也算作合法前台，或换成全局热键。

#### WILL COST

3. **`Game States` 特征码重扫是死分支**
   `GameHelper/Core.cs:250-254` 的 fallback 依赖 `GameStatesCurrentBuild` 与 `StaticOffsetsPatterns.cs:41` 的 `"Game States"` 同名常量，而两处签名逐字节相同；`OnStaticAddressFound` 又只在 `Patterns.Find` 成功后才触发，重扫救不了它宣称要救的场景。
   修法：删掉重复常量（或只当日志输出）并改注释说明。

#### 已排除的顾虑

- `ImportantUiElements.cs` 的 controller 分支全在 `Core.GHSettings.EnableControllerMode` 下，且 `ValidUiElementOrZero` 先挡烂指针、失败回退元素 `[6]`；对普通玩家零影响。
- `.user.json` 叠加层两处 `LoadResources` 都是「基准 + 覆盖」合并，且各自接住 `IOException` / `JsonException`，不会把核心界面打成 key。
- 插件名汉化（`PluginName()`）只动显示字串，未碰 `plugin.Name` 与路径解析。
- `PManager.Install` 只保留 `config/`：第三方插件目录里的 `zh-CN.user.json` 在插件更新时会被覆盖（spec A1 成立），这是「不 fork 第三方插件」的代价，已记录。

---

## 四、遗留清单

| # | 项 | 来源 | 优先级 |
|---|---|---|---|
| 1 | AHK 载入失败覆盖用户规则 | surgeon WILL BREAK | 高 |
| 2 | F9 在游戏内不触发 | surgeon WILL BREAK | 中（改行为，需用户确认） |
| 3 | `Game States` 死分支 / 重复常量 | surgeon + standards | 低 |
| 4 | 核心插件更新器 64 键 + Radar 18 键未译 | spec R2 缺口 | 低 |
| 5 | `PatternFinder.cs:104` 假循环、`AutopotCore.cs:210` 死翻译、重复 `GetForegroundWindow` | standards | 低 |
| 6 | `zh-CN.user.json` 里已删插件的 `plugin.name.*` 孤兒键 | standards | 低 |
| 7 | 本地 `Atlas` / `LootTracker` 副本删除后，官方包每次更新都会覆盖插件内 `.user.json`（目前两者自带中文，暂无影响） | surgeon | 低 |
