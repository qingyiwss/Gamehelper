# Tasks 002 — 对齐 v1.5.24

- [ ] T1 取上游并合并：`git fetch upstream --tags` → `git merge upstream/main --no-ff`
      验收：`git status` 显示冲突清单，`git log --oneline -1` 为 merge commit
- [ ] T2 接受 5 个插件目录被删除（Atlas/LootTracker/RunecraftHelper/StashValueByZx0/RitualHelper）
      验收：`git status` 无该 5 目录的 D/M 冲突
- [ ] T3 核心文件解冲突（PManager/Core/RemoteObjects/Ui/Settings/Utils/StaticOffsetsPatterns/CTO）
      验收：`git diff upstream/main -- GameHelper GameOffsets ThirdParty` 只剩我们有意保留的 hunk
- [ ] T4 本地化文件解冲突：JSON 取上游、`.cs` 保留本地、`zh-CN.user.json` 保留
      验收：`git diff --stat upstream/main -- GameHelper/Localization` 出现 zh-CN.user.json
- [ ] T5 Release 构建
      验收：`dotnet build GameOverlay.sln -c Release` 0 error，插件输出目录与上游一致
- [ ] T6 备份现有安装并覆盖
      验收：`backups/gameh-1.5.21-before-1.5.24-<ts>/` 存在；`configs/` 与 `Plugins/*/config/` SHA256 不变
- [ ] T7 装 Atlas 1.0.11 与 LootTracker
      验收：`Plugins/Atlas/Atlas.dll` 版本 ≥1.0.11；插件页显示中文
- [ ] T8 端到端验证 R1–R6
      验收：标题显示 1.5.24、15 插件载入、Atlas 不崩溃、中文不回退
- [ ] T9 更新 ZH-CN.md / README.md / spec 状态
      验收：覆盖率数字可由 `git ls-files` 复核一致
- [ ] T10 产物 review.md + 双层评审
      验收：`docs/specs/002-upstream-1.5.24-alignment/review.md` 存在且含结论
