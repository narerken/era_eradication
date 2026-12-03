using System;
using System.Collections.Generic;

namespace Eradication.Save
{

    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public int bestScore = 0;
        public List<int> unlockedLevels = new List<int> { 1 };
        public float musicVolume = 0.8f;
        public float sfxVolume = 0.8f;
        public string language = "en"; // "en" | "ru" | "kz" - see Eradication.Localization.LocalizationManager

        public static SaveData CreateDefault() => new SaveData();
    }
}
