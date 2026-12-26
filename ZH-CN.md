# GameHelper 简体中文版（zh-cn 分支）

基于 [MordWraith/Gamehelper](https://github.com/MordWraith/Gamehelper) 的简体中文汉化分支，**只做简体中文**，不新增其他语言；除汉化外只有让各版本可用的适配修复（见「版本适配修复」）。

当前基线：上游 `v1.5.25`（`07b15eb`，`GameHelper Dev (Gordin 3.0.12)`）；`zh-cn` 相对上游是 51 个文件、+1922/−300（`git diff --stat upstream/main...HEAD`）。合并方式自 1.5.24 起从 rebase 改为 **merge**（见「更新到上游新版本」）。

## 分支约定

| 分支 | 用途 | 规则 |
|---|---|---|
| `main` | 官方同步 | 与上游**完全一致**，从不提交本地改动（fast-forward 跟随） |
| `zh-cn` | 汉化发布 | 上游每个版本后 merge 进来（1.5.24 起，不再 rebase），只保留汉化与适配提交 |

## 汉化方式：.user.json 叠加层

核心官方语言包已经自带 `zh-CN.json`（1.5.24 起 141 键，上游自 `4e753c8` 起维护）。本项目**不修改核心官方语言包**，而是让程序在读完后**再读一个同名 `.user.json` 叠加覆盖**：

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
| `GameHelper/Settings/SettingsWindow.cs` | 插件名走 `PluginName()` 显示翻译（导航 / 页头）；1.5.24 的新插件表在 `SettingsWindow.PluginUpdates.cs` 里也接了同一函数 |
| `Plugins/PickupHelper/PickupHelperCore.cs` | 类别勾选框只翻译显示文本，`##cat_{cat}` 仍用英文原值 |

**不变量**：程序集名、目录名、`configs/plugins.json` 的键、`settings.txt` 里的类别原值保持英文；`PickupHelper` 的类别 ID `##cat_{cat}` 仍用英文原值——旧配置照常生效。翻译后的普通控件标签会作为 ImGui ID 使用；只有显式带 `##id` 的控件保持英文 ID。

另有 4 个原先没接本地化的插件（Autopot、Hiveblood、SimpleBars、StashValueByZx0）把硬编码 ImGui 字面量改走 `PluginText.T/F`，各自新增 `Localization/zh-CN.json`；`AutoHotKeyTrigger/Localization/zh-CN.json` 改了 1 条措辞。

2026-12-19 再把三个插件（Atlas2、RunecraftHelper、StashUtility）剩余的玩家可见硬编码字面量改走 `PluginText` / `zh-CN.user.json` overlay，新增 175 条译名（含 1 条既有缺漏 `exp.monolith_min_sockets`），详见 `docs/specs/001-hardcoded-ui-zh-cn/`。相对上游的全部差异是 56 个文件（30 个 `.cs`、19 个 `.json`、1 个 `.csproj`、6 个 `.md`）。

2026-12-20 补 StashUtility 的**碑牌与界石词缀名**：`ModDatabase.cs` 里 `TabletMod` 93 条、`WaystoneMod` 34 条原本是数据层硬编码英文（不走 `en-US.json` 字典），现在渲染时用 `stashutility.tablet.mod.<Id>` / `stashutility.waystone.mod.<Id>` 查译名，命中不到回落原文；搜索框同时匹配中文名与英文 Id。顺带把碑牌分页标题与分页搜索提示也接进 `zh-CN.user.json`（`stashutility.tablet.category.<Id>`），免得出现「Search Abyss Tablet 词缀…」这种中英混排。珠宝词缀（`stashutility.jewel.mod.*`，690 条）仍是英文。

## 当前覆盖（2026-12-26 按 1.5.25 源文件对账）

核心 + 15 个带 `en-US.json` 的插件共 **1087 键**；`zh-CN.json` 与 `zh-CN.user.json` 合并后覆盖 **932 键**，缺 155（1.5.25 的 `LootValue` 新增 5 键，上游 `zh-CN.json` 已自带译文，缺键数不变）：

| 缺口 | 键数 | 说明 |
|---|---|---|
| 核心 `SettingsWindow` | 64 | 1.5.24 新增的插件更新器（`settings.plugin.updates.*`、`settings.plugin.git.*`、`settings.plugin.column.*`），官方 zh-CN 未覆盖；多是按钮/对话框/错误文案，正常路径已显示中文 |
| PoBCompare | 73 | 上游 1.5.24 新增的整包文案，该插件官方无 `zh-CN.json`；插件当前未启用 |
| Radar | 18 | 新增的 `paths.*` / `content.*` 面板 |

叠加层文件（11 个 `zh-CN.user.json`，494 键）：

| 位置 | 键数 |
|---|---|
| 核心（插件名 + 设置覆盖） | 27 |
| StashUtility | 298 |
| Atlas2 | 89 |
| Conquerors | 26 |
| LootValue | 20 |
| PickupHelper（18 个拾取类别） | 18 |
| RitualWispAlert | 10 |
| Radar | 3 |
| AutoHotKeyTrigger | 1 |
| PlayerBuffBar | 1 |
| SekhemaHelper | 1 |

`.user.json` 里另有 280 个键在 1.5.25 的 `en-US.json` 已找不到（StashUtility 167、Atlas2 73、核心 22、PickupHelper 17、SekhemaHelper 1）——上游删改或改成数据驱动，程式只忽略、不报错，暂未清理。StashUtility 的 167 个孤儿多是 `tablet.mod.*` / `waystone.mod.*`：这类键本来就不在 `en-US.json`（走 `ModDatabase` 的 Id 查表），由 `stashutility.tablet.mod.<Id>` 在渲染时取，所以不算失效。

### 1.5.25 带来的变化

- 上游 1 个提交（`07b15eb Gordin Sync`），46 个文件、+31834/−30844；大头是数据表（`RemoteEnums/GameStats.cs`、`Animation.cs`）与 `LootValue`（商店价格、仓库页总价、千位简写）。
- `LootValue` 新增 5 个 `en-US` 键（`settings.show_stash_tab_total`、`settings.min_stash_total`、`settings.compact_values`、`diagnostics.slots.shop`、`settings.show_shop_overlay`），上游 `zh-CN.json` 已带译文，无需补 `.user.json`。
- 核心 `en-US.json` 只改了 `settings.about.version` 的值（`For PoE2 1.0.1`，`zh-CN.json` 同步为 `适用于 PoE2 1.0.1`）。
- 无新插件、无删除插件；本分支启用的 `Autopot`、`Hiveblood`、`SimpleBars` 的 `zh-CN.json` 未被上游改动。

### 1.5.24 带来的结构性变化

- 上游把 5 个插件移出仓库：`Atlas`、`LootTracker`、`RunecraftHelper`、`RitualHelper`、`StashValueByZx0`。前两个改成官方插件仓库（`yokkenUA/Atlas`、`yokkenUA/LootTracker`），由新版「插件更新器」安装，两者自带 `zh-CN.json`，所以不再需要本地化副本。
- 因此 `Plugins/Atlas`、`Plugins/LootTracker`、`Plugins/RunecraftHelper`、`Plugins/StashValueByZx0` 的本地改动（含 `zh-CN.user.json`）已随之删除；`Atlas2`（异界图旧版）仍在仓库内，overlay 保留。
- 本机安装版：`Atlas 1.0.11`、`LootTracker 1.0.2` 由官方 release zip 装入 `Plugins\`，来源写在 `configs/plugin-updates.json`（`Links` 指向上面的仓库），以后可在插件页用「Check for updates」升级；`Atlas2` 与新 Atlas 声明冲突（`"conflicts": ["Atlas2"]`），已停用。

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

（`StashValueByZx0` 的 21 键随该插件在 1.5.24 被上游移出仓库而删除。）

## 版本适配修复

除汉化外，为了让分支在各版本上可用，还包含这些修复（提交号随历史改写会变，可用 `git log --oneline 45aa181..HEAD` 对照）：

- `ca94a16` Atlas：插件自带的字体切换与运行中的 ThirdParty overlay 版本不兼容（`MissingFieldException`），改为不换字体并引用同一份 overlay 构建。（1.5.24 起 Atlas 由官方仓库自行发布，这条只对旧版安装有效。）
- `31d8744` AutoHotKeyTrigger：配置里的 `$type` 在可回收 AssemblyLoadContext 下解析失败，改用插件程序集自己的 serialization binder；坏配置回退默认值。
- `1af1d19` F9：只在 overlay 是前台窗口时才切换全部插件渲染。
- `9f2910c` / `4da099d` Game States：诊断指针未命中状态表，并按当前游戏版本重扫特征码。
- `a99d602` AHK 模板允许 1–5 号药剂槽；`7eb2b04` 让插件加载上下文共享同一个 `ClickableTransparentOverlay`；`1f131d4` 删掉未用的 using。
- 第一批 (`0282c6a`) 还包含 controller-mode 的 viewport 修复与 LootTracker fallback。
- 1.5.21 的冲突解法：`ImportantUiElements.cs` 保留上游新增的暂停菜单识别，同时接上 controller-mode 的 viewport 更新；`PickupHelperCore.cs` 的类别标签接上上游新增的 `assassin_coins`。
- 1.5.24 merge 的冲突解法：`PManager.cs` 取上游新结构，只补回 `GetForegroundWindow` 与 F9 前台判定；`ImportantUiElements.cs` 取上游，重放 controller-mode 视埠补丁；`SettingsWindow.cs` 取上游新插件表，补回 `PluginName()` 并接到 `SettingsWindow.PluginUpdates.cs` 的插件名列。
- 1.5.25 merge（`b7d6a6f`）：`merge-tree` 预演无冲突；双方同改的 `ImportantUiElements.cs`、`SettingsWindow.cs` 自动合并后已核对——相对 `upstream/main` 只剩本地 hunk（controller-mode 视埠补丁、`PluginName()` 显示名），无冲突解法。首次按 `gamehelper-upstream-merge` skill 全流程执行。

## 更新到上游新版本

全流程见 skill `gamehelper-upstream-merge`（`D:\aicode\nixiangpoe\.dsh\skills\gamehelper-upstream-merge\SKILL.md`）：预检 → `git merge upstream/main --no-ff` → 解冲突（核心 `.cs` 以上游为底重放本地 hunk；官方语言包取上游；本地只在 `zh-CN.user.json`）→ `git clean -xfdq` → 构建 → publish + Plugins → 覆盖率/本地化校验 → 备份并安装到 `D:\poetools\gameh` → 验证 → 更新本文档与 README。

```bash
git fetch upstream --tags
git checkout zh-cn
git merge upstream/main --no-ff
git push origin zh-cn
```

上游新增的 `en-US.json` 键不会自动翻译，需要补进对应的 `zh-CN.user.json`。

## 构建

```bash
dotnet build GameOverlay.sln -c Release
dotnet publish GameHelper/GameHelper.csproj -c Release -r win-x64 \
  -p:SelfContained=true -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:GenerateDocumentationFile=false -p:DebugType=none \
  "-p:ApplicationManifest=D:\aicode\nixiangpoe\packaging\app-asinvoker.manifest" -o out-full
robocopy GameHelper/bin/Release/net10.0-windows/win-x64/Plugins out-full/Plugins /MIR
```

**不要加 `-p:PublishSingleFile=true`**：单档发布下 `Assembly.GetExecutingAssembly().Location` 是空字符串，`GameHelper/Core.cs:112` 的 `FileVersionInfo` 会抛例外并回落成 `Dev`，标题就变成 `Game Overlay 设置 [ Dev ]`。上游 zip 也是非单档布局（`out-full` 208 个文件 / 192.8 MB）。

清单必须写**绝对路径**：`-p:ApplicationManifest=../packaging/...` 会被按项目目录解析成 `GameHelper/../packaging/...`，报 `CS1926 … Could not find a part of the path`。文件在工作区根的 `packaging/`（源仓库的 `GameHelper/app.manifest` 要求管理员权限，发布时会报 elevation 错误）。

只跑 publish 会得到没有 `Plugins` 目录的残包（插件的语言包靠 `Plugins/Directory.Build.targets` 在 build 阶段拷进 bin）。

安装到 `D:\poetools\gameh` 时：`robocopy out-full D:\poetools\gameh /E /XF *.pdb`，再把 `out-full\GameHelper.exe` 复制成 `fgg.exe`；`GameHelper.exe` 本体要一起留着——启动器 `GameHelper.App.exe`（原 Launcher）按 `GameHelperFinder.cs` 的 `AppExeName = "GameHelper.exe"` 找主程序。

## 免责

本项目只翻译界面文本，不改变任何游戏行为。使用第三方工具的风险自负。
