# Plan 002 — 对齐 v1.5.24

## 决策与理由

| 决策 | 理由 |
|---|---|
| `git merge upstream/main` 而非 rebase | 15 个本地提交逐个解冲突成本高；merge 一次暴露全部冲突点 |
| 上游删除的 5 个插件目录一律接受删除 | 上游已把插件源切到独立仓库 + 更新器；我们保留目录只会让 `dotnet build` 编出「包内已无」的孤儿插件 |
| 核心冲突逐个「上游打底 + 重放本地 hunk」 | 上游 5 天里修了 `StaticOffsetsPatterns.cs`、`PManager`、`Core.cs`；一律取本地会回退这些修复 |
| 丢弃 Atlas 字体补丁（`ca94a16`） | Atlas 1.0.8 已移除自带字体并修掉崩溃；补丁落在已删除目录 |
| 安装前先整目录备份 | 现有安装含 15 插件配置与中文覆盖层，回滚成本低 |

## 步骤

1. **取上游**：`git fetch upstream --tags`，确认 merge-base 与 7 个上游提交。
2. **合并**：`git checkout zh-cn && git merge upstream/main --no-ff`。
3. **解冲突**：
   - 删除类（`Plugins/Atlas`、`LootTracker`、`RunecraftHelper`、`StashValueByZx0`、`RitualHelper`）：`git rm -r` 接受删除。
   - 核心类（`GameHelper/Plugin/PManager.cs`、`Core.cs`、`RemoteObjects/*`、`Ui/*`、`Settings/*`、`Utils/*`、`GameOffsets/StaticOffsetsPatterns.cs`、`ThirdParty/ClickableTransparentOverlay/*`）：以上游为底，重放本地 commit 的 hunk；无法自动重放的人工判断。
   - 本地化类（`GameHelper/Localization/*.json` 与 `zh-CN.user.json`、`PluginLocalization.cs`、`OverlayLocalization.cs`）：JSON 取上游（作者已更新 zh-CN.json），`.cs` 保留本地（上游未改）。
4. **编译**：`dotnet build GameOverlay.sln -c Release`，要求 0 error；核对 `Plugins/` 输出目录集合。
5. **备份并安装**：`backups/gameh-1.5.21-before-1.5.24-<ts>/` 整目录复制 → 覆盖 `D:\poetools\gameh`（保护 `configs/`、`Plugins/*/config/`、`imgui.ini`）。
6. **装插件**：用新更新器装 Atlas 1.0.11（GitHub Releases zip）；LootTracker 同理；确认官方 `zh-CN.json` 随包落地。
7. **验证**：R1–R6 逐条，重点看 Atlas 是否崩溃、中文是否回退、15 个插件是否全部载入。
8. **文档**：`ZH-CN.md` 覆盖率按新文件集重算；根 `README.md` 状态行更新；spec 置 ✅。
9. **评审**：`review.md`（spec 逐条 + 三问核对），双层评审按 AGENTS.md §5.1。

## 风险与回滚

- 风险：上游 `PluginUpdateService` 首次运行会尝试联网拉 release；本机 TUN 可直连 GitHub，失败则手动放 zip。
- 回滚：`git merge --abort` / 恢复备份目录；两步都保留。
