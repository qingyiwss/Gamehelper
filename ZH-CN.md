# GameHelper 简体中文版（zh-cn 分支）

基于 [MordWraith/Gamehelper](https://github.com/MordWraith/Gamehelper) 的简体中文汉化分支，**只做简体中文**，不新增其他语言、不改功能逻辑。

## 分支约定

| 分支 | 用途 | 规则 |
|---|---|---|
| `main` | 官方同步 | 与上游**完全一致**，从不提交本地改动（fast-forward 跟随） |
| `zh-cn` | 汉化发布 | 上游每个版本后 rebase 过去，只保留汉化提交 |

## 汉化方式：叠加层，不动官方语言包

官方已经自带 `zh-CN.json`（139 键，上游自 `4e753c8` 起维护）。本项目**从不修改官方文件**，而是让程序在读完后**再读一个同名 `.user.json` 叠加覆盖**：

```
<安装目录>/Localization/zh-CN.user.json
<安装目录>/Plugins/<插件名>/Localization/zh-CN.user.json
```

文件不存在 → 跳过，行为与原生完全一致；文件损坏 → 打一行 `Failed to parse ...` 警告后回落到官方译文，不崩。

这样 `git rebase upstream/main` 时官方语言包永远不冲突，我们的修改面只有下面这 4 个 `.cs` 文件。

## 代码改动面（共 4 个文件，约 30 行）

| 文件 | 改动 |
|---|---|
| `GameHelper/Localization/PluginLocalization.cs` | `LoadResources` 由「读到一个文件就 return」改为累加合并 |
| `GameHelper/Localization/OverlayLocalization.cs` | `LanguageCodes()` 返回 `{lang, lang.user}` 两个文件名 |
| `GameHelper/Settings/SettingsWindow.cs` | 插件名走 `PluginName()` 显示翻译（导航 / 页头 / 插件管理表 3 处） |
| `Plugins/PickupHelper/PickupHelperCore.cs` | 类别勾选框只翻译显示文本，`##cat_{cat}` 仍用英文原值 |

**不变量**：程序集名、目录名、`configs/plugins.json` 的键、`settings.txt` 里的类别原值、ImGui ID 全部保持英文——旧配置照常生效。

## 当前覆盖

核心 27 键 + 11 个插件共 316 键，全部写在各目录的 `zh-CN.user.json`：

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
  -p:ApplicationManifest=packaging/app-asinvoker.manifest -o out
robocopy GameHelper/bin/Release/net10.0-windows/win-x64/Plugins out/Plugins /MIR
```

只跑 publish 会得到没有 `Plugins` 目录的残包（插件的语言包靠 `Plugins/Directory.Build.targets` 在 build 阶段拷进 bin）。

## 免责

本项目只翻译界面文本，不改变任何游戏行为。使用第三方工具的风险自负。