using UnityEngine;

namespace Eradication.Localization
{
    /// <summary>
    /// Wires the two fonts LocalizedText needs into LocalizationManager once, at
    /// startup: the project's own pixel display font for EN/RU, and a Unicode font
    /// (NotoSans-Regular, covers Kazakh Cyrillic) used only when Language.Kz is
    /// active. Put on a persistent GameObject (same scene as AudioManager/PoolManager).
    /// </summary>
    public class LocalizationFontRegistry : MonoBehaviour
    {
        [SerializeField] private Font defaultFont;
        [SerializeField] private Font kazakhFont;

        private void Awake() => LocalizationManager.SetFonts(defaultFont, kazakhFont);
    }
}
