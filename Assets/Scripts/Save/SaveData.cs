using System;
using System.Collections.Generic;

namespace Eradication.Save
{

    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public int bestScore = 0;
        public int bestTotalScore = 0; // best cumulative score across one full 3-level run
        public bool introSeen = false; // one-time opening story sequence, gated to the first playthrough
        public List<int> unlockedLevels = new List<int> { 1 };
        public float musicVolume = 0.8f;
        public float sfxVolume = 0.8f;
        public string language = "en"; // "en" | "ru" | "kz" - see Eradication.Localization.LocalizationManager

        public static SaveData CreateDefault() => new SaveData();
    }
}
