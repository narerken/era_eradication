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
                ["privacy_policy"] = "PRIVACY POLICY",
                ["reset_confirm"] = "Reset ALL progress?",
                ["reset_yes"] = "YES, RESET",
                ["cancel"] = "CANCEL",
                ["back"] = "BACK",
                ["quit"] = "QUIT",
                ["music"] = "MUSIC",
                ["sfx"] = "SFX",
                ["menu"] = "MENU",
                ["jump"] = "JUMP",
                ["fire"] = "FIRE",
                ["paused"] = "PAUSED",
                ["resume"] = "RESUME",
                ["restart"] = "RESTART",
                ["game_over_title"] = "THE LIGHT FADES",
                ["retry"] = "RETRY",
                ["level_complete"] = "LEVEL COMPLETE",
                ["next_level"] = "NEXT LEVEL",
                ["score_prefix"] = "SCORE ",
                ["watch_ad_revive"] = "WATCH AD TO CONTINUE",
                ["story_intro"] = "the gates are going dark, one by one. you are what's left of the light that lit them.",
                ["intro_headline_1"] = "THE LAST SHIP",
                ["intro_headline_2"] = "WHAT IT NEEDS",
                ["intro_headline_3"] = "THE WAY HOME",
                ["intro_body_1"] = "deep in the ruin, a ship still waits - old, scorched, but whole. its tanks stand empty.",
                ["intro_body_2"] = "it will not lift on hope alone. every ember scattered through these gates is fuel - and every single one matters.",
                ["intro_body_3"] = "clear the gates. gather every ember you find. fill the tanks, and the ship will carry you out of here.",
                ["launch_caption_1"] = "every ember found. every tank full.",
                ["launch_caption_2"] = "the ship remembers how to fly.",
                ["launch_caption_3"] = "the ruin goes dark behind you. ahead, only stars.",
                ["embers_gathered_prefix"] = "EMBERS GATHERED ",
                ["embers_gathered_hint"] = "find every one scattered through the ruin, and the ship will fly.",
                ["skip"] = "SKIP",
            },
            [Language.Ru] = new Dictionary<string, string>
            {
                ["title"] = "ЭРА ИСТРЕБЛЕНИЯ",
                ["tagline"] = "маленький свет, долгие руины",
                ["play"] = "ИГРАТЬ",
                ["settings"] = "НАСТРОЙКИ",
                ["select_level"] = "ВЫБОР УРОВНЯ",
                ["reset_progress"] = "СБРОСИТЬ ПРОГРЕСС",
                ["privacy_policy"] = "КОНФИДЕНЦИАЛЬНОСТЬ",
                ["reset_confirm"] = "Сбросить ВЕСЬ прогресс?",
                ["reset_yes"] = "ДА, СБРОСИТЬ",
                ["cancel"] = "ОТМЕНА",
                ["back"] = "НАЗАД",
                ["quit"] = "ВЫХОД",
                ["music"] = "МУЗЫКА",
                ["sfx"] = "ЗВУКИ",
                ["menu"] = "МЕНЮ",
                ["jump"] = "ПРЫЖОК",
                ["fire"] = "ОГОНЬ",
                ["paused"] = "ПАУЗА",
                ["resume"] = "ПРОДОЛЖИТЬ",
                ["restart"] = "ЗАНОВО",
                ["game_over_title"] = "СВЕТ ГАСНЕТ",
                ["retry"] = "ПОВТОРИТЬ",
                ["level_complete"] = "УРОВЕНЬ ПРОЙДЕН",
                ["next_level"] = "СЛЕДУЮЩИЙ УРОВЕНЬ",
                ["score_prefix"] = "СЧЁТ ",
                ["watch_ad_revive"] = "ПРОДОЛЖИТЬ ЗА РЕКЛАМУ",
                ["story_intro"] = "врата гаснут одни за другими. ты — всё, что осталось от света, который их зажигал.",
                ["intro_headline_1"] = "ПОСЛЕДНИЙ КОРАБЛЬ",
                ["intro_headline_2"] = "ЧТО ЕМУ НУЖНО",
                ["intro_headline_3"] = "ПУТЬ ДОМОЙ",
                ["intro_body_1"] = "в глубине руин всё ещё ждёт корабль - старый, обожжённый, но целый. его баки пусты.",
                ["intro_body_2"] = "он не взлетит на одной надежде. каждый уголёк, рассеянный по этим вратам, - топливо. и важен каждый, без исключения.",
                ["intro_body_3"] = "пройди врата. собери каждый найденный уголёк. наполни баки - и корабль унесёт тебя отсюда.",
                ["launch_caption_1"] = "каждый уголёк найден. все баки полны.",
                ["launch_caption_2"] = "корабль ещё помнит, как летать.",
                ["launch_caption_3"] = "руины гаснут позади. впереди - только звёзды.",
                ["embers_gathered_prefix"] = "СОБРАНО УГОЛЬКОВ ",
                ["embers_gathered_hint"] = "найди все, что рассеяны по руинам, - и корабль улетит.",
                ["skip"] = "ПРОПУСТИТЬ",
            },
            [Language.Kz] = new Dictionary<string, string>
            {
                ["title"] = "ЖОЙЫЛУ ДӘУІРІ",
                ["tagline"] = "кішкентай жарық, ұзақ қирау",
                ["play"] = "ОЙНАУ",
                ["settings"] = "БАПТАУЛАР",
                ["select_level"] = "ДЕҢГЕЙДІ ТАҢДАУ",
                ["reset_progress"] = "ІЛГЕРІЛЕУДІ ТАЗАЛАУ",
                ["privacy_policy"] = "ҚҰПИЯЛЫЛЫҚ САЯСАТЫ",
                ["reset_confirm"] = "БАРЛЫҚ ілгерілеу тазалансын ба?",
                ["reset_yes"] = "ИӘ, ТАЗАЛАУ",
                ["cancel"] = "БАС ТАРТУ",
                ["back"] = "АРТҚА",
                ["quit"] = "ШЫҒУ",
                ["music"] = "МУЗЫКА",
                ["sfx"] = "ДЫБЫС",
                ["menu"] = "МЕНЮ",
                ["jump"] = "СЕКІРУ",
                ["fire"] = "ОТ АШУ",
                ["paused"] = "ТОҚТАТЫЛДЫ",
                ["resume"] = "ЖАЛҒАСТЫРУ",
                ["restart"] = "ҚАЙТА БАСТАУ",
                ["game_over_title"] = "ЖАРЫҚ СӨНДІ",
                ["retry"] = "ҚАЙТАЛАУ",
                ["level_complete"] = "ДЕҢГЕЙ АЯҚТАЛДЫ",
                ["next_level"] = "КЕЛЕСІ ДЕҢГЕЙ",
                ["score_prefix"] = "ҰПАЙ ",
                ["watch_ad_revive"] = "ЖАЛҒАСТЫРУ ҮШІН ЖАРНАМА",
                ["story_intro"] = "қақпалар бірінен соң бірі сөнуде. сен — соларды жандырған жарықтан қалған сәулесің.",
                ["intro_headline_1"] = "СОҢҒЫ КЕМЕ",
                ["intro_headline_2"] = "ОҒАН НЕ КЕРЕК",
                ["intro_headline_3"] = "ҮЙГЕ АПАРАТЫН ЖОЛ",
                ["intro_body_1"] = "қирау тереңінде әлі де бір кеме күтіп тұр - ескі, күйген, бірақ бүтін. оның багы бос.",
                ["intro_body_2"] = "ол жай үміттен ұшпайды. осы қақпалар бойына шашылған әр көмір - отын. және әрқайсысы маңызды, қалдырмай.",
                ["intro_body_3"] = "қақпалардан өт. тапқан әр көмірді жина. багты толтыр - кеме сені осы жерден алып кетеді.",
                ["launch_caption_1"] = "әр көмір табылды. барлық баг толы.",
                ["launch_caption_2"] = "кеме ұшуды әлі ұмытпаған.",
                ["launch_caption_3"] = "қирау артта сөнеді. алда - тек жұлдыздар ғана.",
                ["embers_gathered_prefix"] = "ЖИНАЛҒАН КӨМІР ",
                ["embers_gathered_hint"] = "қирау бойына шашылған барлығын тап, сонда кеме ұшады.",
                ["skip"] = "ӨТКІЗІП ЖІБЕРУ",
            },
        };
    }
}
