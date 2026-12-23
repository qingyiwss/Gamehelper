# Spec 002 — 对齐上游 v1.5.24 并重整汉化资产

状态：✅ 完成（2026-12-23；双层评审见 [review.md](review.md)，终判 SHIP WITH FIXES，3 条发现全为合并前既有代码，已记入该文件待单独处理）
档位：L（跨主程式/仓库/插件三层，涉及 386 文件上游变更与 4 个插件目录被删）
基线：本地 `zh-cn` = `609d2ec`（基于上游 `73a3203` v1.5.21）；上游 `upstream/main` = `45aa181`（v1.5.24）

## 背景

安装目录 `D:\poetools\gameh` 跑的是 1.5.21 源码构建 + Atlas 插件 1.0.1。上游在 5 天内推进到 v1.5.24：新增内置插件更新器（`GameHelper/Plugin/PluginUpdateService.cs` 等 8 个新文件），并把 Atlas、LootTracker、RunecraftHelper、RitualHelper、StashValueByZx0 移出安装包，改为 Settings → Plugins → Add from GitHub 安装。本地 `zh-cn` 分支领先旧基线 15 个提交（汉化 + 4 处核心补丁），直接合并会产生 4 个目录的 delete/modify 冲突。

## 目标（每条可验证）

- R1 安装目录运行上游 v1.5.24 代码：设置窗口标题显示 1.5.24 与 Gordin 基础版本，插件页出现「Add from GitHub」入口。
- R2 核心中文覆盖层升级后仍生效：`GameHelper/Localization/zh-CN.user.json` 的 `.user` 载入机制保留，抽 3 个覆盖 key 在界面上确认显示中文。
- R3 已启用的 15 个插件中，Atlas、LootTracker、StashUtility、Radar、Conquerors、AutoHotKeyTrigger、AutoPot 全部正常载入且界面为中文。
- R4 本地 `zh-cn` 以 `upstream/main` 为基线，`git log upstream/main..HEAD` 只剩本地独有补丁，无 delete/modify 冲突残留。
- R5 因移出包而失效的插件本地化副本（Atlas / LootTracker / RunecraftHelper / StashValueByZx0 / RitualHelper）从仓库移除或迁移；`ZH-CN.md` 覆盖率按新文件集重算且与实际一致。
- R6 `dotnet build GameOverlay.sln -c Release` 0 error；输出插件目录集合与上游一致。

## 非目标

- 不新增汉化内容（仅修必要的键缺失）。
- 不改 Atlas「查找地图」的多选语义或 chips 换行（另立 spec，且 Atlas 已不在本仓库）。

## AI 自报

### 用户原话（照抄，不占确认额度）

- 「C 用开发工作流推进」
- 「异界图 插件，地图内容筛选功能，昨天还好用， 今天不能用了。你看看是什么原因」

### AI 推断（需逐条确认）

| 编号 | 推断 | 我的倾向 |
|---|---|---|
| D1 | 升级走「合并上游 + 本地源码构建」，不用官方 `GameHelper-1.5.24-full.zip` 覆盖 | 倾向本地构建：官方 fgg.exe 不含我们的 `.user` 覆盖层机制，覆盖会让核心中文失效 |
| D2 | 合并方式用 merge（保留本地历史与冲突记录），不用 rebase | 倾向 merge |
| D3 | 冲突原则「上游优先」：上游已修的本地补丁直接丢弃，其余逐个重放 | 倾向：丢 Atlas 字体补丁（上游 1.0.8 已修）、保 Game States pattern / CTO 共享 / F9 前台判定 / AHK profile 加载 |
| D4 | Atlas、LootTracker 改用官方自带 `zh-CN.json`，删本地副本；未启用的 RunecraftHelper / StashValueByZx0 / RitualHelper 不再维护 | 倾向接受，省维护量 |
| D5 | 官方无中文的插件（如 StashValue）不再本地覆盖，记为遗留 | 倾向记录不处理 |

### 确认结果（2026-12-23 16:32）

- D1 = 本地合并上游 + 源码构建（不用官方 zip 覆盖）
- D2 + D3 = merge，上游优先，本地补丁逐个重放
- D4 = Atlas/LootTracker 等用官方自带中文，删本地副本
- D5 = 未确认单独问答，按 D4 的同一原则执行（不另建 fork）

### 未验证假设

- A1 插件更新器以「整目录替换」方式安装插件（若是，插件目录内的 `zh-CN.user.json` 会在每次更新时丢失）。
- A2 Atlas 1.0.11 官方 `zh-CN.json`（20,025 B）已覆盖全部玩家可见文本。
- A3 各插件仓库 release 提供可直接下载的 zip，更新器能从 GitHub 拉取（本机 TUN 代理，GitHub 直连可用）。

## 验收结果（2026-12-23 17:10）

| 条目 | 结果 | 证据 |
|---|---|---|
| R1 | ✅ | 安装版标题 `Game Overlay 设置 [ v1.5.24 ]`、副标 `GameHelper v1.5.24 (Gordin 3.0.11)`；插件页有 `Add from GitHub` / `Check for updates`。**前提**：必须用非单档发布，单档下 `Assembly.Location` 为空会让 `Core.cs:112` 抛例外并退回 `Dev` |
| R2 | ✅（有缺口） | `.user` 叠加层生效：设置窗、插件页、插件名均为中文。1.5.24 新增的更新器工具栏 64 键官方无 zh-CN，仍为英文（缺口已记入 ZH-CN.md） |
| R3 | ⚠ 由 R3 原文 15 个改为 16 个 | `configs/plugins.json` 启用 16（Atlas 与 LootTracker 由官方仓库装入，旧版 Atlas2 与新 Atlas 声明 `conflicts: ["Atlas2"]`，已停用）。Atlas 1.0.11 / LootTracker 1.0.2 均载入，界面中文 |
| R4 | ✅ | `git log upstream/main..HEAD` 18 笔全为本地提交，merge-base = `45aa181`，无 delete/modify 残留 |
| R5 | ✅ | 5 个已移出插件目录清空；11 个 `.user.json` 共 494 键；ZH-CN.md 覆盖率按新文件集重算（1082 键 / 覆盖 927 / 缺 155）并与實檔逐键吻合 |
| R6 | ✅ | `dotnet build GameOverlay.sln -c Release` 0 error；`out-full\Plugins` 19 个目录，与上游集合一致 |

### 与 spec 原文的偏差（已裁定）

- 非目标写「不新增汉化内容」，但 R3 要求 AutoPot 中文；实际交付保留了仓库里原有的 Autopot 68 / Hiveblood 31 / SimpleBars 70 键 `zh-CN.json`（这些在 1.5.21 之前就存在，不是本轮新增）。裁定：以 R3 为准，非目标的「不新增」理解为「不为 1.5.24 新功能补翻译」。
- `OverlayLocalization.cs:246` 的 `_ => new[]{Lang, Lang + ".user"}` 让所有语言都支持 `.user` 叠加，不是 zh-CN 专属。裁定：这是叠加层的通用机制，文档已按「同名 `.user.json`」描述，不改代码。
- `zh-CN.user.json` 中 `RitualHelper` / `RunecraftHelper` / `StashValueByZx0` 的 `plugin.name.*` 已无对应插件，程式会忽略；清理留待下次批量整理。
