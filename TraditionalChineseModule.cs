using BepInEx.Logging;
using GuildrunMODCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace GuildrunMODTraditionalChinese
{
    /// <summary>
    /// 繁體中文化補強模組
    ///
    /// 利用 Hook 攔截 LocalisationService,在顯示前替換字串。
    /// 若以後官方繁中已包含,則跳過該 key。
    /// </summary>
    public class TraditionalChineseModule : ModuleBase
    {
        public override string Name => "Traditional Chinese Patch";
        public override string Version => "0.1.0";
        public override string Description => "補強 Guildrun Demo 繁體中文化翻譯";
        public override string Author => "edmun";

        // 補強字典
        private Dictionary<string, string> _zhTwPatch = new();
        private bool _hotkeyPressed;

        protected override void OnInitialize()
        {
            LoadTranslations();
            Log($"已載入 {_zhTwPatch.Count} 筆繁中補強字串");

            // 提供 HUD 提示
            Log("提示:按 F8 切換中英文切換 (開發中)");
        }

        /// <summary>
        /// 從內嵌資源載入翻譯
        /// </summary>
        private void LoadTranslations()
        {
            var asm = Assembly.GetExecutingAssembly();
            var resourceName = "GuildrunMODTraditionalChinese.Translations.zh-TW-patch.json";

            using var stream = asm.GetManifestResourceStream(resourceName);
            if (stream == null)
            {
                LogWarning("找不到內嵌翻譯資源,使用預設空字典");
                return;
            }

            try
            {
                using var reader = new StreamReader(stream, Encoding.UTF8);
                var json = reader.ReadToEnd();
                _zhTwPatch = SimpleJson.Parse(json);
            }
            catch (Exception ex)
            {
                LogError($"解析翻譯失敗: {ex.Message}");
            }
        }

        public override void OnUpdate()
        {
            // 熱鍵 F8:切換中英文
            if (Input.GetKeyDown(KeyCode.F8))
            {
                _hotkeyPressed = !_hotkeyPressed;
                Log($"語言切換: {(_hotkeyPressed ? "英文" : "繁中")}");
            }
        }

        public override void OnGUI()
        {
            // 顯示目前狀態
            if (Event.current.type == EventType.Repaint)
            {
                GUI.Label(new Rect(10, Screen.height - 30, 400, 20),
                    $"[Guildrun.MOD.TraditionalChinese] 補強翻譯: {_zhTwPatch.Count} 條 (F8 切換)");
            }
        }

        /// <summary>
        /// 攔截並補強字串
        /// </summary>
        public string? PatchString(string key, string originalValue)
        {
            if (string.IsNullOrEmpty(key)) return null;

            // 強制英文模式
            if (_hotkeyPressed) return null;

            // 已有繁中翻譯且不空
            if (!string.IsNullOrEmpty(originalValue) && !IsBadTranslation(originalValue))
                return null;

            // 套用補強
            if (_zhTwPatch.TryGetValue(key, out var translated))
                return translated;

            return null;
        }

        private bool IsBadTranslation(string s)
        {
            if (string.IsNullOrEmpty(s)) return true;
            if (s.EndsWith("...")) return false; // 可能是 loading
            return false;
        }
    }

    /// <summary>
    /// 簡單 JSON 解析(避免額外依賴)
    /// </summary>
    public static class SimpleJson
    {
        public static Dictionary<string, string> Parse(string json)
        {
            var result = new Dictionary<string, string>();
            // 移除開頭的 { 與結尾的 }
            json = json.Trim();
            if (json.StartsWith("{")) json = json.Substring(1);
            if (json.EndsWith("}")) json = json.Substring(0, json.Length - 1);

            int i = 0;
            while (i < json.Length)
            {
                // 找 "key":
                int keyStart = json.IndexOf('"', i);
                if (keyStart < 0) break;
                int keyEnd = json.IndexOf('"', keyStart + 1);
                if (keyEnd < 0) break;
                var key = json.Substring(keyStart + 1, keyEnd - keyStart - 1);

                int colon = json.IndexOf(':', keyEnd);
                if (colon < 0) break;

                int valStart = json.IndexOf('"', colon);
                if (valStart < 0) break;
                int valEnd = json.IndexOf('"', valStart + 1);
                if (valEnd < 0) break;
                var val = json.Substring(valStart + 1, valEnd - valStart - 1);

                result[key] = val;
                i = valEnd + 1;
            }

            return result;
        }
    }
}
