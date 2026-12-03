using System;
using System.Collections.Generic;
using Eradication.Save;

namespace Eradication.Localization
{
    public enum Language { En, Ru, Kz }

    /// <summary>
    /// Assignment 14-15 Part C. Minimal string-table localization for kz/ru/en.
    /// LocalizedText components read keys from here; SettingsPanel calls
    /// SetLanguage() from three language buttons the Editor wires up.
    /// Persists the chosen language through SaveManager/SaveData.language.
    /// </summary>
    public static class LocalizationManager
    {
        public static event Action LanguageChanged;

        /// Wired once by LocalizationFontRegistry. KazakhFont must cover the
        /// extended Kazakh Cyrillic letters (ә ғ қ ң ө ұ ү һ і) - the
        /// project's own pixel display font (DefaultFont) does not.
        public static UnityEngine.Font DefaultFont;
        public static UnityEngine.Font KazakhFont;

        public static void SetFonts(UnityEngine.Font defaultFont, UnityEngine.Font kazakhFont)
        {
            DefaultFont = defaultFont;
            KazakhFont = kazakhFont;
        }

        public static UnityEngine.Font FontForCurrentLanguage =>
            Current == Language.Kz && KazakhFont != null ? KazakhFont : DefaultFont;

        private static Language _current = Language.En;
        private static bool _loadedFromSave;

        public static Language Current
        {
            get
            {
                if (!_loadedFromSave) LoadFromSave();
                return _current;
            }
        }

        private static void LoadFromSave()
        {
            _loadedFromSave = true;
            var data = SaveManager.Instance != null ? SaveManager.Instance.Data : null;
            _current = data != null ? CodeToLanguage(data.language) : Language.En;
        }

        public static void SetLanguage(Language language)
        {
            _current = language;
            _loadedFromSave = true;
            SaveManager.Instance?.SetLanguage(LanguageToCode(language));
            LanguageChanged?.Invoke();
        }

        public static string Get(string key)
        {
            var table = Tables[Current];
            if (table.TryGetValue(key, out var value)) return value;
            if (Tables[Language.En].TryGetValue(key, out var fallback)) return fallback;
            return key;
        }

        private static Language CodeToLanguage(string code) => code switch
        {
            "ru" => Language.Ru,
            "kz" => Language.Kz,
            _ => Language.En,
        };

        private static string LanguageToCode(Language language) => language switch
        {
            Language.Ru => "ru",
            Language.Kz => "kz",
            _ => "en",
        };

        // Keys match the UI text that already exists in MainMenu.unity / Game.unity
        // (see DECISIONS.md 2026-12-02 for how these were catalogued).
        private static readonly Dictionary<Language, Dictionary<string, string>> Tables = new()
        {
            [Language.En] = new Dictionary<string, string>
            {
                ["title"] = "THE ERA OF ERADICATION",
                ["tagline"] = "a small light, a long ruin",
                ["play"] = "PLAY",
                ["settings"] = "SETTINGS",
                ["select_level"] = "SELECT LEVEL",
                ["reset_progress"] = "RESET PROGRESS",
                ["reset_confirm"] = "Reset ALL progress?",
                ["reset_yes"] = "YES, RESET",
                ["cancel"] = "CANCEL",
                ["back"] = "BACK",
                ["quit"] = "QUIT",
                ["music"] = "MUSIC",
                ["sfx"] = "SFX",
                ["menu"] = "MENU",
                ["jump"] = "JUMP",
                ["paused"] = "PAUSED",
                ["resume"] = "RESUME",
                ["restart"] = "RESTART",
                ["game_over_title"] = "THE LIGHT FADES",
                ["retry"] = "RETRY",
                ["level_complete"] = "LEVEL COMPLETE",
                ["next_level"] = "NEXT LEVEL",
                ["score_prefix"] = "SCORE ",
                ["watch_ad_bonus"] = "WATCH AD FOR BONUS",
            },
            [Language.Ru] = new Dictionary<string, string>
            {
                ["title"] = "ЭРА ИСТРЕБЛЕНИЯ",
                ["tagline"] = "маленький свет, долгие руины",
                ["play"] = "ИГРАТЬ",
                ["settings"] = "НАСТРОЙКИ",
                ["select_level"] = "ВЫБОР УРОВНЯ",
                ["reset_progress"] = "СБРОСИТЬ ПРОГРЕСС",
                ["reset_confirm"] = "Сбросить ВЕСЬ прогресс?",
                ["reset_yes"] = "ДА, СБРОСИТЬ",
                ["cancel"] = "ОТМЕНА",
                ["back"] = "НАЗАД",
                ["quit"] = "ВЫХОД",
                ["music"] = "МУЗЫКА",
                ["sfx"] = "ЗВУКИ",
                ["menu"] = "МЕНЮ",
                ["jump"] = "ПРЫЖОК",
                ["paused"] = "ПАУЗА",
                ["resume"] = "ПРОДОЛЖИТЬ",
                ["restart"] = "ЗАНОВО",
                ["game_over_title"] = "СВЕТ ГАСНЕТ",
                ["retry"] = "ПОВТОРИТЬ",
                ["level_complete"] = "УРОВЕНЬ ПРОЙДЕН",
                ["next_level"] = "СЛЕДУЮЩИЙ УРОВЕНЬ",
                ["score_prefix"] = "СЧЁТ ",
                ["watch_ad_bonus"] = "РЕКЛАМА ЗА БОНУС",
            },
            [Language.Kz] = new Dictionary<string, string>
            {
                ["title"] = "ЖОЙЫЛУ ДӘУІРІ",
                ["tagline"] = "кішкентай жарық, ұзақ қирау",
                ["play"] = "ОЙНАУ",
                ["settings"] = "БАПТАУЛАР",
                ["select_level"] = "ДЕҢГЕЙДІ ТАҢДАУ",
                ["reset_progress"] = "ІЛГЕРІЛЕУДІ ТАЗАЛАУ",
                ["reset_confirm"] = "БАРЛЫҚ ілгерілеу тазалансын ба?",
                ["reset_yes"] = "ИӘ, ТАЗАЛАУ",
                ["cancel"] = "БАС ТАРТУ",
                ["back"] = "АРТҚА",
                ["quit"] = "ШЫҒУ",
                ["music"] = "МУЗЫКА",
                ["sfx"] = "ДЫБЫС",
                ["menu"] = "МЕНЮ",
                ["jump"] = "СЕКІРУ",
                ["paused"] = "ТОҚТАТЫЛДЫ",
                ["resume"] = "ЖАЛҒАСТЫРУ",
                ["restart"] = "ҚАЙТА БАСТАУ",
                ["game_over_title"] = "ЖАРЫҚ СӨНДІ",
                ["retry"] = "ҚАЙТАЛАУ",
                ["level_complete"] = "ДЕҢГЕЙ АЯҚТАЛДЫ",
                ["next_level"] = "КЕЛЕСІ ДЕҢГЕЙ",
                ["score_prefix"] = "ҰПАЙ ",
                ["watch_ad_bonus"] = "БОНУСҚА ЖАРНАМА КӨРУ",
            },
        };
    }
}
