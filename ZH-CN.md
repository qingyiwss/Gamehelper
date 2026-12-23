# GameHelper 简体中文版（zh-cn 分支）

基于 [MordWraith/Gamehelper](https://github.com/MordWraith/Gamehelper) 的简体中文汉化分支，**只做简体中文**，不新增其他语言；除汉化外只有让各版本可用的适配修复（见「版本适配修复」）。

当前基线：上游 `v1.5.21`（tag 指向 `73a3203`；上游的 csproj 版本号仍写 1.5.20）；完整差异统计见 `git diff --stat upstream/main HEAD`。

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

**不变量**：程序集名、目录名、`configs/plugins.json` 的键、`settings.txt` 里的类别原值保持英文；`PickupHelper` 的类别 ID `##cat_{cat}` 仍用英文原值——旧配置照常生效。翻译后的普通控件标签会作为 ImGui ID 使用；只有显式带 `##id` 的控件保持英文 ID。

另有 4 个原先没接本地化的插件（Autopot、Hiveblood、SimpleBars、StashValueByZx0）把硬编码 ImGui 字面量改走 `PluginText.T/F`，各自新增 `Localization/zh-CN.json`；`AutoHotKeyTrigger/Localization/zh-CN.json` 改了 1 条措辞。

2026-12-19 再把三个插件（Atlas2、RunecraftHelper、StashUtility）剩余的玩家可见硬编码字面量改走 `PluginText` / `zh-CN.user.json` overlay，新增 175 条译名（含 1 条既有缺漏 `exp.monolith_min_sockets`），详见 `docs/specs/001-hardcoded-ui-zh-cn/`。相对上游的全部差异是 56 个文件（30 个 `.cs`、19 个 `.json`、1 个 `.csproj`、6 个 `.md`）。

2026-12-20 补 StashUtility 的**碑牌与界石词缀名**：`ModDatabase.cs` 里 `TabletMod` 93 条、`WaystoneMod` 34 条原本是数据层硬编码英文（不走 `en-US.json` 字典），现在渲染时用 `stashutility.tablet.mod.<Id>` / `stashutility.waystone.mod.<Id>` 查译名，命中不到回落原文；搜索框同时匹配中文名与英文 Id。顺带把碑牌分页标题与分页搜索提示也接进 `zh-CN.user.json`（`stashutility.tablet.category.<Id>`），免得出现「Search Abyss Tablet 词缀…」这种中英混排。珠宝词缀（`stashutility.jewel.mod.*`，690 条）仍是英文。

## 当前覆盖（2026-12-20 按源文件对账）

核心 + 18 个带 `en-US.json` 的插件共 1431 键；`zh-CN.json` 与 `zh-CN.user.json` 合并后覆盖 1431 键，**缺 0 键**（1.5.21 新增的 165 键中官方 zh-CN 已覆盖 15 键；余下 150 键加上原先缺的 `AutoHotKeyTrigger` `debug.pause_menu`，已全部补进 `.user.json`）。

叠加层文件（14 个 `zh-CN.user.json`，747 键）：

| 位置 | 键数 |
|---|---|
| 核心（插件名 22 + 设置覆盖 5） | 27 |
| StashUtility | 298 |
| Atlas | 126 |
| RunecraftHelper | 113 |
| Atlas2 | 89 |
| Conquerors | 26 |
| LootValue | 20 |
| PickupHelper（18 个拾取类别） | 18 |
| LootTracker | 14 |
| RitualWispAlert | 10 |
| Radar | 3 |
| AutoHotKeyTrigger | 1 |
| PlayerBuffBar | 1 |
| SekhemaHelper | 1 |

上面与 1.5.21 首轮对照：Atlas2 +72、RunecraftHelper +63、StashUtility +40（其中 StashUtility 19 条与 RunecraftHelper 1 条是程式早已引用、但原本字典缺失的 key）。新增的全是显示字符串；`category.Name`、`BuiltInKey`、`BuiltInTargets`、`JewelCategoryGroups` 等数据 key 与 ImGui `##`/`###` id 都没动。

### 2026-12-19 硬编码 UI 补完

- **Atlas2**：`DrawSettings()` 的搜索、路径、地图集开关、生物群系、Uncharted Waters、Ritual Atlas Line、Layout、分类管理以及 `DrawUnifiedCategories()` 全走 `L/F/Loc.Label`；互动控件均加稳定 hidden id。
- **RunecraftHelper**：Monolith Rewards 窗口（标题、tooltip、四种 header、表头、空状态）、RuneChain 表（表头、Add rune、34 条 rune effect 描述）、Expedition weight profile 的 reward 表与新建/重命名 popup。
- **StashUtility**：Jewel Manager 的 tab/group/mod 操作、Tablet 的 `Req. Min Roll`，以及 19 条有引用但缺字典的 key。Bejeweled 类别 tab 只翻显示（`JewelCategoryLabel`），`JewelCategoryGroups` 的 key 不动。
- 验证：Release build 0 errors / 24 warnings（全部既有）；JSON 无重复 key、所有引用 key 存在、占位符与英文 fallback 对应；覆盖率保持 1431/1431、缺 0。审查记录见 `docs/specs/001-hardcoded-ui-zh-cn/review.md`（Surgeon：SHIP）。

4 个新增 `zh-CN.json` 的插件（190 键）：

| 插件 | 键数 |
|---|---|
| Autopot | 68 |
| Hiveblood | 31 |
| SimpleBars | 70 |
| StashValueByZx0 | 21 |

## 版本适配修复

除汉化外，为了让分支在各版本上可用，还包含这些修复（提交号随 rebase 会变，可用 `git log --oneline upstream/main..HEAD` 对照）：

- `ca94a16` Atlas：插件自带的字体切换与运行中的 ThirdParty overlay 版本不兼容（`MissingFieldException`），改为不换字体并引用同一份 overlay 构建。
- `31d8744` AutoHotKeyTrigger：配置里的 `$type` 在可回收 AssemblyLoadContext 下解析失败，改用插件程序集自己的 serialization binder；坏配置回退默认值。
- `1af1d19` F9：只在 overlay 是前台窗口时才切换全部插件渲染。
- `9f2910c` / `4da099d` Game States：诊断指针未命中状态表，并按当前游戏版本重扫特征码。
- `a99d602` AHK 模板允许 1–5 号药剂槽；`7eb2b04` 让插件加载上下文共享同一个 `ClickableTransparentOverlay`；`1f131d4` 删掉未用的 using。
- 第一批 (`0282c6a`) 还包含 controller-mode 的 viewport 修复与 LootTracker fallback。
- 1.5.21 rebase 的冲突解法：`ImportantUiElements.cs` 保留上游新增的暂停菜单识别，同时接上 controller-mode 的 viewport 更新；`PickupHelperCore.cs` 的类别标签接上上游新增的 `assassin_coins`。

## 更新到上游新版本

```bash
git fetch upstream
git checkout zh-cn
git rebase upstream/main
git push --force-with-lease origin zh-cn
```

1.5.21 的冲突落在 `ImportantUiElements.cs`（上游暂停菜单识别 vs controller viewport）与 `PickupHelperCore.cs`（上游新类别 vs 类别标签翻译）；`SettingsWindow.cs` 已自动合并，之前在这里解过 `DrawNavigationItem(..., container.Name)` 要包一层 `PluginName(...)`。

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
