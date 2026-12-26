# Spec：三個插件的硬編碼英文 UI 漢化

## 背景

locale key 已覆蓋 1431/1431，但 Atlas2、RunecraftHelper、StashUtility 仍有直接寫在
ImGui 呼叫中的玩家可見英文。本輪按使用者確認的順序 1→2→3 完成，不改遊戲資料名。

## 範圍（In scope）

1. **Atlas2 `DrawSettings()`**：搜尋、路徑、Atlas 顯示選項、Uncharted Waters、Ritual
   Atlas Line、Layout 設定、分類管理區的文字、tooltip、按鈕與輸入框提示。內建分類的
   `Name` 不動（`Atlas2.cs:447` 以 `Name == "Towers"` 判斷），只改顯示；`BuiltInKey`、
   `BuiltInTargets` 字典 key、ImGui `##`/`###` id 全部保留。
2. **RunecraftHelper**：`DrawMonolithRewardsWindow()`、Expedition 的
   `DrawRewardWeightTable()` / `ExpProfileNamePopup()`，以及 RuneChain 設定表的標題、
   tooltip、加符文控制與 34 條 `RuneEffects` 顯示描述。
3. **StashUtility**：Jewel Manager 可見區（tab、profile group、mod 操作）與 Tablet 區的
   `Req. Min Roll`。Sapphire/Ruby/… 的 tab 只改顯示，`Settings.JewelCategoryGroups`
   的 key 保持英文。profile 名稱是持久化資料，不自動翻譯。另補齊 19 條程式已用
   `PluginText` 但所有 locale 檔都缺的 key（Jewel Manager 開關、顏色、Tablet 等）。

## 非範圍（Out of scope）

- 遊戲資料名（地圖名、詞綴名、符文名、通貨名）與使用者輸入的 profile/category 名稱。
- StashUtility `EnableDebugProbe` 區塊；Runecraft Monolith Debug / Overlay Debug /
  BugReport / Expedition Debug 視窗；Atlas2 `if (false && ...)` 的 Legacy Map Groups。
- 不改官方 `zh-CN.json`/`en-US.json`；翻譯一律加在對應 `zh-CN.user.json` overlay。

## 驗收條件

- `Plugins/Atlas2/Localization/zh-CN.user.json`、
  `Plugins/RunecraftHelper/Localization/zh-CN.user.json`、
  `Plugins/StashUtility/Localization/zh-CN.user.json` 為合法 UTF-8 JSON，新增 key 有值；
  `en-US` fallback 與原硬編碼英文一致，所有 `{0}` 類佔位符與原格式一一對應。
- 上述可見區不再有未包 `PluginText.T/F/Label` 的玩家可見英文字面量（純 `##` id、
  格式字串如 `"%.1f"`、資料值不計）。
- `dotnet build GameOverlay.sln -c Release -m:1 -v:minimal` 0 error；插件輸出目錄的
  overlay JSON 含新增 key。
- 本輪在三個 `zh-CN.user.json` 共新增 175 條（Atlas2 +72 → 89、RunecraftHelper
  +63 → 113、StashUtility +40 → 171），其中 StashUtility 有 19 條是上述補漏；
  14 個 user overlay 合計 620 鍵。RunecraftHelper 的 1 條是評審發現的既有
  `exp.monolith_min_sockets`（程式已調用但所有 locale 都缺）。
- 原 1431 個 key 的 100% 覆蓋不退化；`ZH-CN.md` 與根 `README.md` 的最終 commit/測試
  數據同批更新；前後 drift-check、`code-review` 與 `surgeon-reviewer` 評審齊全。

## 假設／默認決定（AI 自報）

- 使用者已以「用開發工作流 按建議順序執行 1 2 3」確認本輪三個插件範圍與順序。
- 新增大量 UI 文字屬一個跨插件功能，判 **L**；無行為變更，驗證用 build + JSON/字串
  檢查，不新增測試框架。
- 「大部分是玩家可見」的 debug/diagnostic 視窗暫不翻，以免擴大範圍。

## 實作結果（2026-12-19）

- 實作位置：Atlas2 `DrawSettings()`／分類管理；RunecraftHelper Monolith Rewards、
  RuneChain（34 條 rune effect）與 Expedition 權重表；StashUtility Jewel Manager、
  Tablet `Req. Min Roll` 與 19 條補漏 key。
- 全部 key 走 existing `zh-CN.user.json` overlay；`Name`、`BuiltInKey`、
  `BuiltInTargets`、`JewelCategoryGroups` 等資料值與 ImGui `##`/`###` id 未改。
- Release build 0 errors / 24 warnings（全部既有）；JSON 無重複 key、手動引用的 key
  無缺、佔位符與英文 fallback 對應、輸出目錄 overlay 已更新。覆蓋維持 1431/1431。
- 評審與對賬紀錄見同目錄 `review.md`、`tasks.md`。
