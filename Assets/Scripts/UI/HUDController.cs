using UnityEngine;
using UnityEngine.UI;
using Eradication.Audio;
using Eradication.Core;
using Eradication.Ads;
using Eradication.Localization;

namespace Eradication.UI
{

    public class HUDController : MonoBehaviour
    {
        [SerializeField] private Transform heartsContainer;
        [SerializeField] private Text scoreText;
        [SerializeField] private GameObject levelCompletePanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private PauseController pauseController;

        private void OnEnable()
        {
            GameEvents.HeartsChanged += OnHeartsChanged;
            GameEvents.ScoreChanged += OnScoreChanged;
            GameEvents.LevelCompleted += OnLevelCompleted;
            GameEvents.PlayerDied += OnPlayerDied;
            LocalizationManager.LanguageChanged += OnLanguageChanged;
        }

        private void OnDisable()
        {
            GameEvents.HeartsChanged -= OnHeartsChanged;
            GameEvents.ScoreChanged -= OnScoreChanged;
            GameEvents.LevelCompleted -= OnLevelCompleted;
            GameEvents.PlayerDied -= OnPlayerDied;
            LocalizationManager.LanguageChanged -= OnLanguageChanged;
        }

        private void Start()
        {
            levelCompletePanel.SetActive(false);
            gameOverPanel.SetActive(false);
            OnScoreChanged(0);
        }

        private void OnHeartsChanged(int current, int max)
        {
            for (int i = 0; i < heartsContainer.childCount; i++)
                heartsContainer.GetChild(i).gameObject.SetActive(i < current);
        }

        private int _lastScore;

        private void OnScoreChanged(int score)
        {
            _lastScore = score;
            if (scoreText == null) return;
            scoreText.text = LocalizationManager.Get("score_prefix") + score;
            var font = LocalizationManager.FontForCurrentLanguage;
            if (font != null) scoreText.font = font;
        }

        private void OnLanguageChanged() => OnScoreChanged(_lastScore);

        private void OnLevelCompleted() => levelCompletePanel.SetActive(true);
        private void OnPlayerDied() => gameOverPanel.SetActive(true);

        public void OnPausePressed()
        {
            AudioManager.Instance?.PlayUIClick();
            pauseController.Pause();
        }

        public void OnRetryPressed()
        {
            AudioManager.Instance?.PlayUIClick();
            GameManager.Instance?.ReloadCurrentLevel();
        }

        public void OnMenuFromEndPressed()
        {
            AudioManager.Instance?.PlayUIClick();
            GameManager.Instance?.ReturnToMenu();
        }

        public void OnNextLevelPressed()
        {
            AudioManager.Instance?.PlayUIClick();
            var gm = GameManager.Instance;
            if (gm == null || gm.CurrentLevel == null) return;
            int nextIndex = gm.CurrentLevel.levelIndex;
            foreach (var lvl in gm.allLevels)
                if (lvl.levelIndex == gm.CurrentLevel.levelIndex + 1) { gm.LoadLevel(lvl); return; }
            gm.ReturnToMenu();
        }

        private const int RewardedBonusScore = 50;

        /// Wire this to a "Watch ad for bonus" button (e.g. on levelCompletePanel).
        /// The score bonus is only added inside TryShowRewarded's onRewardEarned
        /// callback, so it is only granted if the player actually earned the reward.
        public void OnWatchAdForBonusPressed()
        {
            AudioManager.Instance?.PlayUIClick();
            AdsManager.Instance?.TryShowRewarded(() => GameManager.Instance?.AddScore(RewardedBonusScore));
        }
    }
}
