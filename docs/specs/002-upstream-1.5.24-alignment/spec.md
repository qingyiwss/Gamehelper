# Spec 002 — 对齐上游 v1.5.24 并重整汉化资产

状态：已确认（2026-12-23，D1/D2/D3/D4/D5 全部按「我的倾向」通过）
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
