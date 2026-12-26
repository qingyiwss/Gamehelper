# 評審紀錄：Atlas2／RunecraftHelper／StashUtility 硬編碼 UI 漢化

- 初始基點：`1a19913`（`upstream/main` = `73a3203`）
- 初審提交：`0fb8ad7 Local: zh-CN UI text for Atlas2, RunecraftHelper and StashUtility`
- 評審軸各自獨立：`code-review` 子代理（Standards、Spec 分開）＋ `surgeon-reviewer` persona。
- 標準來源：`GameHelper/Localization/README.md` 的 §ImGui labels（L25–30）；repo 沒有
  AGENTS.md／CLAUDE.md／CONTRIBUTING.md／CODING_STANDARDS.md，plugin README 是功能文件。

## Standards 軸（code-review skill）

### 初審（0fb8ad7）

HARD VIOLATION — `Plugins/Atlas2/Atlas2.cs`：

- README L25「Do not use translated text as the only ImGui ID」、L29 要求有 `##id` 的互動控件
  用 `OverlayLocalization.Label(...)`。33 個改／新增的互動控件當時直接用 `L(...)` 當 label，
  沒有 hidden ID，等於 ImGui ID 隨語言改變（有 state loss／碰撞風險）。
- 例子：L166 SmallButton "Clear"、L171 SliderFloat path thickness、L181–183/186/190/194/197/202
  Checkboxes、L204 TreeNode "Biome Settings"、L278 ColorEdit4 leyline color、L311 SliderFloat2
  layout nudge、L1649 InputText category name、L1689 Button "Add category"。
- 可接受的裸 `L(...)`：純 `SeparatorText`、tooltip、hint 文字（4 個 SeparatorText 與 2 個
  InputTextWithHint 的 hint-only 用法）。

修正：33 個控件全部改成 `Loc.Label(key, fallback, stableId)`，並給每個分配唯一 stable ID
（例：`atlas2ClearSearch`、`atlas2PathThickness`、`atlas2HideCompletedMaps`、
`atlas2CategoryUp`／`Down`／`CategoryName`／`AddMap`／`DeleteCategory`／`AddCategory`）。
修正後 grep 沒有任何 `ImGui.Checkbox|SliderFloat|...|TreeNode` 直接吃裸 `L(` 的呼叫。
**複審：PASS** — 33 個新 ID 全部唯一；`PushID(i)` 覆蓋分類迴圈的 Up/Down；
其餘 `L(...)` 只作用在 SeparatorText／tooltip／hint 等顯示文字，無剩餘硬違規。

SOFTER DOCUMENTED DEVIATION（判斷題，不阻塞；穩定 ID 意圖已達成）：

- `RunecraftHelperCore.Expedition.cs:4349,4414,4416`、`StashUtilityCore.cs:911,950` 用
  `$"{this.L("prof.save", "Save")}##{popupId}"`、`$"{JewelCategoryLabel(cat)}###{cat}"`
  手動拼 hidden ID，未用 Label／Title helper；ID 本身穩定、無碰撞。

JUDGEMENT CALLS（Fowler smells，不阻塞）：

- Primitive Obsession／Repeated Switch：`Atlas2.cs:1582` `CategoryDisplayName` on `BuiltInKey`、
  `Atlas2.cs:1609` `BuiltInTargetDisplay`、`StashUtilityCore.cs:3377` `JewelCategoryLabel`
  on category string、`RuneChain.cs:633` `RuneEffectText` 用 `ToLowerInvariant()`；改顯示文案
  若忘同步 translation key 會靜默失去翻譯（未來可改 enum／typed keys）。
- Duplicated Code：Runecraft `zh-CN.user.json` 的「从表格移除」「＋ 添加…」與 Stash 的
  「所需最低数值」各有重複 key 值；可接受的小重複。

## Spec 軸（code-review skill）

### 初審（0fb8ad7）

1. **文件收尾未完成**：`ZH-CN.md` 仍是 1431/1431、445 overlay keys、Stash 131／Runecraft 50／
   Atlas2 17；`review.md` 不存在、`tasks.md` T9/T10 未勾。
2. **Scope creep**：無。所有 `.cs`／JSON 改動都在 spec 的 in-scope 區塊與新 spec docs 內。
3. **Atlas2 的 33 個直接 `L(...)` 控件**：與 Standards 軸同一件 HARD VIOLATION（初審時修正
   還沒有 commit，只在工作樹）；必須 commit 並複審，不能只留 dirty tree。新的 explicit IDs
   （如 `expAddRewardType`、window `RunecraftMonolithRewards`、`profile##{id}`→`配置##{id}` 保留
   後綴）是穩定且不碰撞的，不算失敗。
4. 其餘全部通過：174→（本輪最後新增的既有缺漏後為 175）新增 keys、14 overlay／620 keys、
   JSON UTF-8 合法且無重複 key、沒有清空／移除既有值、placeholder 與 fallback 一致、
   in-scope `PluginText` 引用無 missing、舊英文 fallback 同原字面量、資料 key／Name／
   `JewelCategoryGroups` key 未動、範圍內無未包 wrapper 的可見英文、輸出 overlay 已更新。
   唯一 pre-existing out-of-scope gap：`exp.monolith_min_sockets`。

### 跟進（lead 對賬；修正已寫入工作樹 / 後續 commit）

- ZH-CN.md 改為 175 條新增、620 overlay keys、Runecraft 113；同時補了評審發現的
  `exp.monolith_min_sockets`（1 條既有缺漏）到 Runecraft `zh-CN.user.json`。
- `review.md`（本檔）已建立；`tasks.md` T1–T11 已完成，T12 為上述補漏。
- 33 個 Atlas2 控件已改 `Loc.Label`，Standards 複審 PASS（見上）。
- 根 `README.md` 的 commit／檔案數在最後一次 commit 後以實際 `git diff --shortstat` 更新；
  該資料與本輪 commit 同批送出。
- `zh-user-overlay.patch` 以同一 commit 重導並在乾淨 worktree 驗證 `git apply --check` 後更新。

## 爆炸半徑軸（surgeon-reviewer persona）

**終判：SHIP** — 無 WILL BREAK／WILL COST／WILL ROT、無必改項。

已核對的證據：

- Atlas2 的顯示 helper 保留 `BuiltInKey`、`BuiltInTargets` 與既有 hidden ID（`##category`、
  `##fixed`、`##map{j}` 等），`Name == "Towers"` 判斷未動。
- Runecraft Monolith 四個 header 的 placeholder 數／順序同 fallback，`###m{EntityId}` 原樣保留；
  `RuneEffectText` 無對應時回空字串；`ExpProfileNamePopup` 改 instance 後所有呼叫點都在
  instance，持久化仍用 `profiles[sel].Name`，不是顯示字串。
- StashUtility 類別 tab 的 `###{cat}`、group header 僅改顯示；`JewelCategoryGroups`、
  settings key 全部未動；34 條 rune effect key 與 `RuneEffects` 一一對應。

## 結論

- Standards 軸：初審有 1 類 HARD，修正後複審 **PASS**；剩餘是判斷題。
- Spec 軸：初審的缺件／未 commit 修正已對賬完成；功能面無失敗。
- 爆炸半徑軸：**SHIP**。
- 本輪無阻塞問題可合入。
