using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using GoogleMobileAds.Api;
using Eradication.Core;

namespace Eradication.Ads
{
    /// <summary>
    /// Assignment 14-15 Part A. Wraps the Google Mobile Ads Unity plugin with the
    /// store's rules baked into the code itself, not left as "remember to call this
    /// correctly" instructions:
    ///   - Rewarded: the bonus is granted ONLY from inside the reward-earned callback,
    ///     never just because the ad was shown or dismissed.
    ///   - Interstitial: only shown between levels (self-wires to
    ///     GameEvents.LevelCompleted, same convention as AudioManager/VFXManager), and
    ///     never more than once every InterstitialCooldownSeconds (3 minutes).
    ///   - Banner: visible only while a menu scene is active; hidden the instant the
    ///     Game scene loads, so it never sits over actual gameplay.
    ///
    /// Needs the Google Mobile Ads Unity plugin (see Packages/manifest.json -
    /// com.google.ads.mobile / com.google.external-dependency-manager). All ad unit
    /// IDs below are Google's own published test IDs - replace with real AdMob ad
    /// unit IDs only right before publishing (see README "Ads").
    /// </summary>
    public class AdsManager : MonoBehaviour
    {
        public static AdsManager Instance { get; private set; }

        private const string BannerAdUnitId = "ca-app-pub-3940256099942544/6300978111";
        private const string InterstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";
        private const string RewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";

        private const float InterstitialCooldownSeconds = 180f; // 3 minutes
        private const string GameSceneName = "Game";

        private BannerView _bannerView;
        private InterstitialAd _interstitialAd;
        private RewardedAd _rewardedAd;

        private float _lastInterstitialShownAt = -Mathf.Infinity;
        private bool _initialized;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            MobileAds.Initialize(_ =>
            {
                _initialized = true;
                LoadInterstitial();
                LoadRewarded();
                LoadBanner();
            });

            SceneManager.sceneLoaded += OnSceneLoaded;
            GameEvents.LevelCompleted += OnLevelCompleted;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            GameEvents.LevelCompleted -= OnLevelCompleted;
            _bannerView?.Destroy();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            // Banner only in menus - never shown over gameplay itself.
            SetBannerVisible(scene.name != GameSceneName);
        }

        // ---------------- Banner (menus only) ----------------

        private void LoadBanner()
        {
            _bannerView = new BannerView(BannerAdUnitId, AdSize.Banner, AdPosition.Bottom);
            _bannerView.LoadAd(new AdRequest());
            SetBannerVisible(SceneManager.GetActiveScene().name != GameSceneName);
        }

        private void SetBannerVisible(bool visible)
        {
            if (_bannerView == null) return;
            if (visible) _bannerView.Show();
            else _bannerView.Hide();
        }

        // ---------------- Interstitial (between levels, 3-min cooldown) ----------------

        private void LoadInterstitial()
        {
            InterstitialAd.Load(InterstitialAdUnitId, new AdRequest(), (ad, error) =>
            {
                if (error != null || ad == null) return;
                _interstitialAd = ad;
                ad.OnAdFullScreenContentClosed += HandleInterstitialClosed;
                ad.OnAdFullScreenContentFailed += HandleInterstitialFailed;
            });
        }

        private void HandleInterstitialClosed()
        {
            _interstitialAd = null;
            LoadInterstitial();
        }

        private void HandleInterstitialFailed(AdError error)
        {
            _interstitialAd = null;
            LoadInterstitial();
        }

        private void OnLevelCompleted()
        {
            if (!_initialized) return;
            if (Time.unscaledTime - _lastInterstitialShownAt < InterstitialCooldownSeconds) return;
            if (_interstitialAd == null || !_interstitialAd.CanShowAd()) return;

            _lastInterstitialShownAt = Time.unscaledTime;
            _interstitialAd.Show();
        }

        // ---------------- Rewarded (bonus only on earned-reward callback) ----------------

        private void LoadRewarded()
        {
            RewardedAd.Load(RewardedAdUnitId, new AdRequest(), (ad, error) =>
            {
                if (error != null || ad == null) return;
                _rewardedAd = ad;
                ad.OnAdFullScreenContentClosed += HandleRewardedClosed;
                ad.OnAdFullScreenContentFailed += HandleRewardedFailed;
            });
        }

        private void HandleRewardedClosed()
        {
            _rewardedAd = null;
            LoadRewarded();
        }

        private void HandleRewardedFailed(AdError error)
        {
            _rewardedAd = null;
            LoadRewarded();
        }

        public bool RewardedReady => _rewardedAd != null && _rewardedAd.CanShowAd();

        /// <summary>
        /// Call from a "watch ad for bonus" button. onRewardEarned fires ONLY if the
        /// player actually watched to completion and Google's SDK reports the reward -
        /// there is no path from the UI side to grant the bonus on a plain dismiss/skip.
        /// Returns false immediately (no ad shown, no reward) if no rewarded ad is
        /// ready yet.
        /// </summary>
        public bool TryShowRewarded(Action onRewardEarned)
        {
            if (_rewardedAd == null || !_rewardedAd.CanShowAd()) return false;

            _rewardedAd.Show(_ => onRewardEarned?.Invoke());
            return true;
        }
    }
}
