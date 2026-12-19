# 方法呼叫結構（本輪變更）

```text
Atlas2.DrawSettings()
├─ DrawUnifiedCategories()
│  ├─ CategoryDisplayName(MapGroupSettings)   [新增；只影響顯示，Name 欄位不變]
│  └─ BuiltInTargetDisplay(target)            [新增；3 個非地圖 target 的顯示]
├─ DrawRewardWeightsTable()                   [既有；未改]
└─ PluginText.T / F / Label（繼承自 PluginLocalization）

RunecraftHelperCore.DrawMonolithRewardsWindow()
├─ L(key, fallback) / LF(key, fallback, args) / Loc.Label(...)   [既有 helper]
└─ RuneChain.RunecraftHelperCore.DrawRuneChain(...)
   ├─ RuneEffectText(rune)   [新增；查 zh-CN key，fallback 取原 RuneEffects 英文]
   └─ L / F / Loc.Label

RunecraftHelperCore.DrawRewardWeightTable()
├─ L / F / Loc.Label
└─ ExpProfileNamePopup()  [原 static，改 instance；L / F]

StashUtilityCore.DrawSettings()
├─ DrawJewelManager...（inline 877-1088）
│  ├─ PluginText.T/F/Label
│  └─ JewelCategoryLabel(category)   [新增；只改 tab 顯示，key 仍為英文]
└─ Tablet mod 區 (3366) → PluginText.Label

PluginLocalization.LoadResources()
├─ 讀 `zh-CN.json`（官方）
└─ 讀 `zh-CN.user.json`（本輪新增 keys）並 merge
```

無新增跨模組 API；不變更序列化欄位、`BuiltInKey`、`BuiltInTargets` 或
`JewelCategoryGroups` 的 key。唯一新增顯示 helper 為 plugin private。
