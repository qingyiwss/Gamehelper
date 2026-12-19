# Plan：硬編碼 UI 漢化（Atlas2 → RunecraftHelper → StashUtility）

1. **Atlas2**（`Plugins/Atlas2/Atlas2.cs`）
   - 在 `DrawSettings()` 與 `DrawUnifiedCategories()` 將可見字面量改為 `L(...)` /
     `Loc.Label(...)` / `L(...)`+`##id`；需要的插值用 `Loc.F(...)`。
   - 加 `CategoryDisplayName(MapGroupSettings)`：依 `BuiltInKey` 回傳翻譯顯示名，
     `Name` 與 `BuiltInTargets` 的資料 key 不變；三個非地圖內建 target 只改顯示。
   - 在 `Plugins/Atlas2/Localization/zh-CN.user.json` 補 `atlas.settings.*` /
     `atlas.category.*` / `atlas.target.*` keys。

2. **RunecraftHelper**（3 個 partial 檔）
   - `RunecraftHelperCore.MonolithRewards.cs:457-599`：標題/按鈕/tooltip/表頭/空狀態改
     `L/F/Loc.Label`，保留 `###m{EntityId}` 等 id 後綴。
   - `RunecraftHelperCore.Expedition.cs:4136-4227, 4403-4421`：Reward/Weight、刪除
     tooltip、Add reward type、`+ add…`、Save/Cancel。
   - `RunecraftHelperCore.RuneChain.cs:633-718`：表頭、tooltip、Add rune、`+ add…`、
     effect 顯示；以 rune 名的小寫作 key 後綴（`runecraft.rune_effect.fire`…）。
   - 在 `Plugins/RunecraftHelper/Localization/zh-CN.user.json` 補 keys。

3. **StashUtility**（`Plugins/StashUtility/StashUtilityCore.cs`）
   - Jewel Manager 877-1088 的可見文字改 `PluginText.T/F/Label`；
     tab 以獨立顯示表處理，不改 dictionary key；profile 名稱不動。
     `ExpProfileNamePopup` 由 static 改 instance 以取用 `this.L`。
   - 3366 的 `Req. Min Roll` 改 `PluginText.Label(...)`；另補 19 條程式已引用但
     所有字典都缺的 key（Jewel Manager 開關、顏色、Tablet 等）。
   - 在 `Plugins/StashUtility/Localization/zh-CN.user.json` 補 `stashutility.jewel.*`
     （含 `stashutility.jewel.category.*`）、`stashutility.jewel.req_min_roll` 與
     `stashutility.tablet.req_min_roll`。

4. **驗證**
   - 用 Python json 模組驗證三個 overlay 可解析、無重複 key、佔位符數一致。
   - 用 Python 掃描本次改動的三個 .cs 可見 ImGui 字面量，確認僅剩 id/格式/資料值。
   - `dotnet build GameOverlay.sln -c Release -m:1 -v:minimal`；檢查輸出
     `bin/Release/.../Plugins/*/Localization/*.user.json` 有新 key。
   - 更新 `ZH-CN.md`（新覆蓋/大範圍 UI 說明）與根 `README.md`（commit / 驗證）；
     後置 drift-check；`code-review` + `surgeon-reviewer` 寫入 `review.md`。

5. **交付**
   - 依 commit 慣例提交並 push `origin zh-cn`；確認 PR 狀態與 working tree clean。
