using UnityEngine;
using UnityEngine.UI;

namespace Eradication.Localization
{
    /// <summary>
    /// Put on the same GameObject as a legacy UI Text. Set key to one of the keys in
    /// LocalizationManager's tables (e.g. "play", "settings", "back"). For text that
    /// needs a dynamic suffix (the score number), use prefixOnly and append the rest
    /// in code - see HUDController.OnScoreChanged for the pattern.
    /// </summary>
    [RequireComponent(typeof(Text))]
    public class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string key;

        private Text _text;

        private void Awake() => _text = GetComponent<Text>();

        private void OnEnable()
        {
            LocalizationManager.LanguageChanged += Refresh;
            Refresh();
        }

        private void OnDisable() => LocalizationManager.LanguageChanged -= Refresh;

        private void Refresh()
        {
            if (_text == null) return;
            if (!string.IsNullOrEmpty(key)) _text.text = LocalizationManager.Get(key);

            var font = LocalizationManager.FontForCurrentLanguage;
            if (font != null) _text.font = font;
        }
    }
}
