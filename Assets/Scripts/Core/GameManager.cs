using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Eradication.Data;
using Eradication.Save;

namespace Eradication.Core
{

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("All levels, in order")]
        public LevelData[] allLevels;

        public LevelData CurrentLevel { get; private set; }
        public int RunScore { get; private set; }
        public int RunHearts { get; private set; }

        /// Cumulative score across every level of one continuous playthrough - reset only
        /// when (re)starting from level 1, unlike RunScore which resets every level.
        /// Used for the end-of-run results screen.
        public int TotalRunScore { get; private set; }

        // Which ember pickups have been collected this run, tracked by a synthetic
        // per-pickup id ("{levelIndex}_{index}") rather than by score amount, so an
        // unrelated score source (like the rewarded-ad bonus) can never fake progress
        // toward "every ember collected". Reset on the same rule as TotalRunScore.
        private readonly HashSet<string> _collectedEmberIds = new HashSet<string>();
        public int CoinsCollectedThisRun => _collectedEmberIds.Count;

        /// Total number of ember pickups across every level, computed once from
        /// allLevels so it always matches whatever is actually placed in the levels.
        public int TotalCoinsInGame { get; private set; }

        public bool AllEmbersCollected => TotalCoinsInGame > 0 && CoinsCollectedThisRun >= TotalCoinsInGame;

        [Tooltip("Whether the player has already used their one rewarded-ad revive this attempt.")]
        public bool HasUsedRevive { get; private set; }

        private const string MenuSceneName = "MainMenu";
        private const string GameSceneName = "Game";

        [Tooltip("Score needed, cumulatively, to earn one bonus heart. Gives the " +
                 "score counter a real in-run consequence instead of only affecting " +
                 "the saved best-score number.")]
        public const int ScoreHeartMilestone = 200;
        private int _nextHeartMilestone;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            TotalCoinsInGame = 0;
            if (allLevels != null)
                foreach (var level in allLevels)
                    if (level != null) TotalCoinsInGame += level.pickups.Count;
        }

        public void LoadLevel(LevelData level)
        {
            CurrentLevel = level;
            RunScore = 0;
            if (level.levelIndex <= 1)
            {
                TotalRunScore = 0;
                _collectedEmberIds.Clear();
            }
            _nextHeartMilestone = ScoreHeartMilestone;
            HasUsedRevive = false;
            SceneManager.LoadScene(GameSceneName);
        }

        // One free rewarded-ad revive per level attempt - called from HUDController once
        // the reward callback has actually fired, so it can't be re-triggered by just
        // reopening the game-over screen.
        public void MarkRevivedUsed() => HasUsedRevive = true;

        public void ReloadCurrentLevel()
        {
            if (CurrentLevel != null) LoadLevel(CurrentLevel);
        }

        public void ReturnToMenu() => SceneManager.LoadScene(MenuSceneName);

        public void AddScore(int amount)
        {
            RunScore += amount;
            TotalRunScore += amount;
            GameEvents.RaiseScoreChanged(RunScore);

            // Score now does something mid-run, not just at the save screen: every
            // ScoreHeartMilestone points earns a bonus heart (PlayerHealth listens
            // for this), so chasing pickups/kills directly buys survivability.
            while (RunScore >= _nextHeartMilestone)
            {
                GameEvents.RaiseBonusHeartEarned();
                _nextHeartMilestone += ScoreHeartMilestone;
            }
        }

        // Marks one specific ember pickup (by its synthetic id) as collected this run.
        // Idempotent and safe to call even if the same id is somehow reported twice.
        public void MarkCoinCollected(string pickupId)
        {
            if (!string.IsNullOrEmpty(pickupId)) _collectedEmberIds.Add(pickupId);
        }

        public void CompleteCurrentLevel()
        {
            if (CurrentLevel == null) return;
            SaveManager.Instance?.SubmitScore(RunScore);
            int next = CurrentLevel.levelIndex + 1;
            if (next <= allLevels.Length) SaveManager.Instance?.UnlockLevel(next);
            else SaveManager.Instance?.SubmitTotalScore(TotalRunScore);
        }
    }
}
