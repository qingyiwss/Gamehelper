# Tasks：硬編碼 UI 漢化

- [ ] T1 Atlas2 `DrawSettings()` 可見字面量本地化，含分類管理與內建顯示名。
     驗收：Atlas2 的 grep/檢查清單無玩家可見 raw 英文；`dotnet build` 通過該專案。
- [ ] T2 Atlas2 user overlay 補 keys；JSON 合法、key 無重複、fallback 同原字面量。
- [ ] T3 Runecraft Monolith Rewards 視窗文字本地化。
     驗收：457-599 可見字面量全部經 `L/F/Loc.Label`；id 後綴保留。
- [ ] T4 Runecraft Expedition reward table / profile popup 與 RuneChain 本地化（含 34 effect）。
     驗收：對應區塊無未本地化的玩家可見英文字面量；`RuneEffects` 每條有 key。
- [ ] T5 Runecraft user overlay 補 keys；JSON 與佔位符檢查通過。
- [ ] T6 StashUtility Jewel Manager 與 Tablet `Req. Min Roll` 本地化，category key 保持不變。
     驗收：877-1088 可見字面量經 `PluginText`；category 資料 key 仍英文。
- [ ] T7 StashUtility user overlay 補 keys；JSON/佔位符檢查通過。
- [ ] T8 Release build、輸出 overlay 抽查、key 覆蓋重算不退化。
- [ ] T9 更新 `ZH-CN.md` 與根 `README.md`；跑 drift-check 後置。
- [ ] T10 完成 `code-review`（Standards+Spec）與 `surgeon-reviewer`，寫 `review.md`。
- [ ] T11 commit + push `origin zh-cn`，確認 PR 與最終狀態。
