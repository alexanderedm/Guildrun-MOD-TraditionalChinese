# Guildrun MOD - Traditional Chinese

Guildrun Demo 的繁體中文化補強模組。

## 功能

- 🌏 **補強翻譯**:補強 Guildrun Demo 繁體中文版的缺失或未翻譯字串
- 🔄 **F8 切換**:開發中 - F8 熱鍵切換繁中 / 英文
- 📦 **可擴充**:JSON 格式翻譯檔,任何人可貢獻

## 系統需求

- Guildrun Demo (Steam)
- [BepInEx 6 IL2CPP](https://builds.bepinex.dev/projects/bepinex_be)
- [Guildrun-MOD-Core](https://github.com/alexanderedm/Guildrun-MOD-Core) ← 必須先裝

## 安裝

1. 確認已安裝 Core 模組
2. 下載 `build/plugins/Guildrun.Modules/Guildrun.MOD.TraditionalChinese.dll`
3. 放到 `Guildrun Demo/BepInEx/plugins/Guildrun.Modules/`
4. 啟動遊戲,看見 `已載入 N 筆繁中補強字串` 表示成功

## 貢獻翻譯

編輯 `Translations/zh-TW-patch.json`,加入新條目:

```json
{
  "原始Key.English": "繁體中文翻譯"
}
```

範例:
```json
{
  "Hero.Ability.Fireball.Name": "火球術",
  "Hero.Ability.Fireball.Description": "對敵人造成 8 點火焰傷害"
}
```

## 授權

MIT
