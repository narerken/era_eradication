using UnityEngine;
using UnityEngine.UI;
using Eradication.Audio;
using Eradication.Core;
using Eradication.Data;
using Eradication.Save;

namespace Eradication.UI
{

    public class LevelSelectController : MonoBehaviour
    {
        [SerializeField] private MainMenuController menu;
        [SerializeField] private Transform buttonContainer;
        [SerializeField] private GameObject levelButtonPrefab;

        public void Refresh()
        {
            foreach (Transform child in buttonContainer) Destroy(child.gameObject);

            var gm = GameManager.Instance;
            if (gm == null || gm.allLevels == null) return;

            foreach (var level in gm.allLevels)
            {
                bool unlocked = SaveManager.Instance == null || SaveManager.Instance.IsUnlocked(level.levelIndex);
                var buttonGO = Instantiate(levelButtonPrefab, buttonContainer);

                var label = buttonGO.transform.Find("Label")?.GetComponent<Text>();
                if (label != null) label.text = unlocked ? level.displayName : "LOCKED";

                var lockIcon = buttonGO.transform.Find("Lock");
                if (lockIcon != null) lockIcon.gameObject.SetActive(!unlocked);

                var button = buttonGO.GetComponent<Button>();
                button.interactable = unlocked;
                if (unlocked)
                {
                    LevelData captured = level;
                    button.onClick.AddListener(() =>
                    {
                        AudioManager.Instance?.PlayUIClick();
                        gm.LoadLevel(captured);
                    });
                }
            }
        }

        public void OnBackPressed()
        {
            AudioManager.Instance?.PlayUIClick();
            menu.ShowMenu();
        }
    }
}
