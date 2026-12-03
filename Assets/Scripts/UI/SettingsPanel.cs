using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using Eradication.Audio;
using Eradication.Save;
using Eradication.Localization;

namespace Eradication.UI
{

    public class SettingsPanel : MonoBehaviour
    {
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private MainMenuController menu;

        private void OnEnable()
        {
            var data = SaveManager.Instance != null ? SaveManager.Instance.Data : null;
            if (data == null) return;
            musicSlider.value = data.musicVolume;
            sfxSlider.value = data.sfxVolume;
        }

        public void OnVolumeChanged(float _)
        {
            ApplyToMixer();
            AudioManager.Instance?.SetVolumes(musicSlider.value, sfxSlider.value);
            SaveManager.Instance?.SetVolumes(musicSlider.value, sfxSlider.value);
        }

        private void ApplyToMixer()
        {
            if (mixer == null) return;
            mixer.SetFloat("MusicVolume", LinearToDb(musicSlider.value));
            mixer.SetFloat("SfxVolume", LinearToDb(sfxSlider.value));
        }

        private static float LinearToDb(float v) => v <= 0.0001f ? -80f : Mathf.Log10(v) * 20f;

        public void OnBackPressed()
        {
            AudioManager.Instance?.PlayUIClick();
            menu.ShowMenu();
        }

        /// Wire to 3 buttons (EN/RU/KZ) via the Inspector: index 0 = English,
        /// 1 = Russian, 2 = Kazakh. Persists through SaveManager and immediately
        /// refreshes every LocalizedText in the scene via LanguageChanged.
        public void SetLanguage(int index)
        {
            AudioManager.Instance?.PlayUIClick();
            var language = index switch
            {
                1 => Language.Ru,
                2 => Language.Kz,
                _ => Language.En,
            };
            LocalizationManager.SetLanguage(language);
        }
    }
}
