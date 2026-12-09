using UnityEngine;
using UnityEngine.UI;
using Eradication.Audio;
using Eradication.Core;
using Eradication.Ads;
using Eradication.Localization;
using Eradication.Player;
using Eradication.Save;

namespace Eradication.UI
{

    public class HUDController : MonoBehaviour
    {
        [SerializeField] private Transform heartsContainer;
        [SerializeField] private Text scoreText;
        [SerializeField] private GameObject levelCompletePanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject reviveButtonRoot;
        [SerializeField] private PauseController pauseController;

        // Shown only on the final level when not every ember has been collected -
        // repurposed from the old score/best-run results readout into an "embers
        // gathered" hint, pointing the player back to whatever they missed.
        [SerializeField] private GameObject endingTextRoot;
        [SerializeField] private Text resultsText;

        [SerializeField] private StorySequenceController storySequence;
        [SerializeField] private Text nextButtonText;

        // Played instead of levelCompletePanel on the final level when every ember in
        // the game has been collected (GameManager.AllEmbersCollected).
        [SerializeField] private RocketLaunchController rocketLaunch;

        // Shown once, the first time the player reaches level 1 (SaveData.introSeen
        // gates replays). Sets up the world, the problem, and - explicitly - why the
        // player is collecting coins and clearing gates at all.
        private static readonly string[] IntroHeadlineKeys =
            { "intro_headline_1", "intro_headline_2", "intro_headline_3" };
        private static readonly string[] IntroBodyKeys =
            { "intro_body_1", "intro_body_2", "intro_body_3" };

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
            if (reviveButtonRoot != null) reviveButtonRoot.SetActive(false);
            if (endingTextRoot != null) endingTextRoot.SetActive(false);
            OnScoreChanged(0);
            MaybePlayIntro();
        }

        private void MaybePlayIntro()
        {
            if (storySequence == null) return;
            var gm = GameManager.Instance;
            if (gm == null || gm.CurrentLevel == null || gm.CurrentLevel.levelIndex != 1) return;

            var save = SaveManager.Instance;
            if (save != null && save.Data.introSeen) return;

            Time.timeScale = 0f;
            storySequence.Play(IntroHeadlineKeys, IntroBodyKeys, OnIntroComplete);
        }

        private void OnIntroComplete()
        {
            Time.timeScale = 1f;
            SaveManager.Instance?.MarkIntroSeen();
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

        private void OnLevelCompleted()
        {
            var gm = GameManager.Instance;
            bool isFinalLevel = gm != null && gm.CurrentLevel != null && gm.allLevels != null
                && gm.CurrentLevel.levelIndex >= gm.allLevels.Length;

            // Finishing the last level with every ember collected launches the ship
            // cinematic instead of the usual panel - this is the "real" ending.
            if (isFinalLevel && gm != null && gm.AllEmbersCollected && rocketLaunch != null)
            {
                Time.timeScale = 0f;
                rocketLaunch.Play(OnRocketLaunchComplete);
                return;
            }

            // No separate narrative slide on the final level anymore - the panel (and,
            // for the final level, its embers-gathered hint) appears right away, same
            // as every other level. The only thing that still differs is the primary
            // button: there is no next level to go to, so it reads MENU instead of
            // NEXT LEVEL (OnNextLevelPressed already falls back to ReturnToMenu() when
            // there is no next level - this just makes the label match what pressing
            // it does).
            if (nextButtonText != null)
            {
                nextButtonText.text = LocalizationManager.Get(isFinalLevel ? "menu" : "next_level");
                var btnFont = LocalizationManager.FontForCurrentLanguage;
                if (btnFont != null) nextButtonText.font = btnFont;
            }

            if (isFinalLevel)
            {
                PopulateEmbersHint();
                if (endingTextRoot != null) endingTextRoot.SetActive(true);
            }

            levelCompletePanel.SetActive(true);
        }

        private void OnRocketLaunchComplete()
        {
            Time.timeScale = 1f;
            GameManager.Instance?.ReturnToMenu();
        }

        // Shown on the final level only when at least one ember was missed - points
        // the player at how many they still need, rather than a score readout.
        private void PopulateEmbersHint()
        {
            if (resultsText == null) return;

            var gm = GameManager.Instance;
            int collected = gm != null ? gm.CoinsCollectedThisRun : 0;
            int total = gm != null ? gm.TotalCoinsInGame : 0;

            string line = LocalizationManager.Get("embers_gathered_prefix") + collected + " / " + total
                + "\n" + LocalizationManager.Get("embers_gathered_hint");

            resultsText.text = line;
            var font = LocalizationManager.FontForCurrentLanguage;
            if (font != null) resultsText.font = font;
        }

        private void OnPlayerDied()
        {
            gameOverPanel.SetActive(true);
            if (reviveButtonRoot != null)
                reviveButtonRoot.SetActive(GameManager.Instance != null && !GameManager.Instance.HasUsedRevive);
        }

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

        private const int ReviveHearts = 1;

        /// Wired to the "Watch ad to continue" button on gameOverPanel. One use per level
        /// attempt (GameManager.HasUsedRevive); the revive itself - restoring a heart and
        /// moving the player back to solid ground - only happens inside TryShowRewarded's
        /// onRewardEarned callback, same pattern as the score bonus above.
        public void OnWatchAdForRevivePressed()
        {
            AudioManager.Instance?.PlayUIClick();

            var gm = GameManager.Instance;
            if (gm == null || gm.HasUsedRevive) return;

            AdsManager.Instance?.TryShowRewarded(() =>
            {
                gm.MarkRevivedUsed();
                gameOverPanel.SetActive(false);

                var playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj == null) return;

                Vector2 spawnPos = gm.CurrentLevel != null ? gm.CurrentLevel.playerStart : (Vector2)playerObj.transform.position;
                playerObj.GetComponent<PlayerController2D>()?.Revive(spawnPos);
                playerObj.GetComponent<PlayerHealth>()?.Revive(ReviveHearts);
            });
        }
    }
}
