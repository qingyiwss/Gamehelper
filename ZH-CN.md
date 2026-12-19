# GameHelper 简体中文版（zh-cn 分支）

基于 [MordWraith/Gamehelper](https://github.com/MordWraith/Gamehelper) 的简体中文汉化分支，**只做简体中文**，不新增其他语言；除汉化外只有让 1.5.16 可用的适配修复（见「1.5.16 适配修复」）。

当前基线：上游 `v1.5.16`（`c98156f`）；完整差异统计见 `git diff --stat upstream/main HEAD`。

## 分支约定

| 分支 | 用途 | 规则 |
|---|---|---|
| `main` | 官方同步 | 与上游**完全一致**，从不提交本地改动（fast-forward 跟随） |
| `zh-cn` | 汉化发布 | 上游每个版本后 rebase 过去，只保留汉化提交 |

## 汉化方式：.user.json 叠加层

核心官方语言包已经自带 `zh-CN.json`（139 键，上游自 `4e753c8` 起维护）。本项目**不修改核心官方语言包**，而是让程序在读完后**再读一个同名 `.user.json` 叠加覆盖**：

```
<安装目录>/Localization/zh-CN.user.json
<安装目录>/Plugins/<插件名>/Localization/zh-CN.user.json
```

文件不存在 → 跳过，行为与原生完全一致；文件损坏 → 打一行 `Failed to parse ...` 警告后回落到官方译文，不崩。

这样 `git rebase upstream/main` 时官方语言包永远不冲突。汉化叠加机制本身只改下面这 4 个 `.cs` 文件。

## 汉化叠加层改动（4 个文件，约 30 行）

| 文件 | 改动 |
|---|---|
| `GameHelper/Localization/PluginLocalization.cs` | `LoadResources` 由「读到一个文件就 return」改为累加合并 |
| `GameHelper/Localization/OverlayLocalization.cs` | `LanguageCodes()` 返回 `{lang, lang.user}` 两个文件名 |
| `GameHelper/Settings/SettingsWindow.cs` | 插件名走 `PluginName()` 显示翻译（导航 / 页头 / 插件管理表 3 处） |
| `Plugins/PickupHelper/PickupHelperCore.cs` | 类别勾选框只翻译显示文本，`##cat_{cat}` 仍用英文原值 |

**不变量**：程序集名、目录名、`configs/plugins.json` 的键、`settings.txt` 里的类别原值、ImGui ID 全部保持英文——旧配置照常生效。

另有 4 个原先没接本地化的插件（Autopot、Hiveblood、SimpleBars、StashValueByZx0）把硬编码 ImGui 字面量改走 `PluginText.T/F`，各自新增 `Localization/zh-CN.json`；`AutoHotKeyTrigger/Localization/zh-CN.json` 改了 1 条措辞。相对上游的全部差异是 44 个文件（25 个 `.cs`、17 个 `.json`、1 个 `.csproj`、1 个 `.md`）。

## 当前覆盖（2026-12-19 按源文件对账）

核心 + 17 个带 `en-US.json` 的插件共 1266 键；`zh-CN.json` 与 `zh-CN.user.json` 合并后覆盖 1265 键，缺 1 键（`AutoHotKeyTrigger` 的 `debug.pause_menu`，回退英文）。

叠加层文件（12 个 `zh-CN.user.json`，294 键）：

| 位置 | 键数 |
|---|---|
| 核心（插件名 22 + 设置覆盖 5） | 27 |
| StashUtility | 131 |
| RunecraftHelper | 45 |
| LootValue | 20 |
| PickupHelper（17 个拾取类别） | 17 |
| LootTracker | 14 |
| Atlas | 13 |
| Atlas2 | 12 |
| RitualWispAlert | 10 |
| Radar | 3 |
| PlayerBuffBar | 1 |
| SekhemaHelper | 1 |

4 个新增 `zh-CN.json` 的插件（190 键）：

| 插件 | 键数 |
|---|---|
| Autopot | 68 |
| Hiveblood | 31 |
| SimpleBars | 70 |
| StashValueByZx0 | 21 |

## 1.5.16 适配修复

除汉化外，为了让分支在 1.5.16 上可用，还包含这些修复：

- `e5027c7` Atlas：插件自带的字体切换与运行中的 ThirdParty overlay 版本不兼容（`MissingFieldException`），改为不换字体并引用同一份 overlay 构建。
- `597d30d` AutoHotKeyTrigger：配置里的 `$type` 在可回收 AssemblyLoadContext 下解析失败，改用插件程序集自己的 serialization binder；坏配置回退默认值。
- `0f0d1b1` F9：只在 overlay 是前台窗口时才切换全部插件渲染。
- `540d6c4` / `05f5691` Game States：诊断指针未命中状态表，并按当前游戏版本重扫特征码。
- `7ced8e6` AHK 模板允许 1–5 号药剂槽；`d6c5710` 让插件加载上下文共享同一个 `ClickableTransparentOverlay`；`eaa303f` 删掉未用的 using。
- 第一批 (`19430b8`) 还包含 controller-mode 的 viewport 修复与 LootTracker fallback。

## 更新到上游新版本

```bash
git fetch upstream
git checkout zh-cn
git rebase upstream/main
git push --force-with-lease origin zh-cn
```

冲突通常落在 `SettingsWindow.cs` 的 `DrawNavigationItem(..., container.Name)` 那一行，解法是包一层 `PluginName(...)`。

上游新增的 `en-US.json` 键不会自动翻译，需要补进对应的 `zh-CN.user.json`。

## 构建

```bash
dotnet build GameOverlay.sln -c Release
dotnet publish GameHelper/GameHelper.csproj -c Release -r win-x64 \
  -p:PublishSingleFile=true -p:SelfContained=true \
-p:IncludeNativeLibrariesForSelfExtract=true \
-p:GenerateDocumentationFile=false -p:DebugType=none \
-p:ApplicationManifest=../packaging/app-asinvoker.manifest -o out
robocopy GameHelper/bin/Release/net10.0-windows/win-x64/Plugins out/Plugins /MIR
```

`../packaging/app-asinvoker.manifest` 位于工作区根的 `packaging/`（源仓库的 `GameHelper/app.manifest` 要求管理员权限，发布时会报 elevation 错误）。

只跑 publish 会得到没有 `Plugins` 目录的残包（插件的语言包靠 `Plugins/Directory.Build.targets` 在 build 阶段拷进 bin）。

## 免责

本项目只翻译界面文本，不改变任何游戏行为。使用第三方工具的风险自负。
