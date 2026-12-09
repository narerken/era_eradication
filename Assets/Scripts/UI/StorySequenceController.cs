using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Eradication.Localization;

namespace Eradication.UI
{
    /// <summary>
    /// Plays a full-screen sequence of fade-in / hold / fade-out narrative slides over a
    /// dimmed backdrop. One shared instance is reused for both the one-time game intro
    /// (HUDController.MaybePlayIntro) and the final-level ending
    /// (HUDController.OnLevelCompleted) - just called with different key arrays.
    ///
    /// All timing runs on unscaled time, so it keeps animating while the caller freezes
    /// gameplay with Time.timeScale = 0 (same pattern PauseController uses for the pause
    /// menu). Advancing is timer-driven; the only interactive control is the "Skip"
    /// button (a normal uGUI Button - no raw Input polling, since this project's Active
    /// Input Handling is Input System Package only and legacy UnityEngine.Input calls
    /// would throw at runtime).
    /// </summary>
    public class StorySequenceController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Text headlineText;
        [SerializeField] private Text bodyText;

        private const float FadeSeconds = 0.6f;
        private const float HoldSeconds = 3.6f;

        private Coroutine _running;
        private bool _skipRequested;

        // NOTE: this object starts inactive in the scene (m_IsActive: 0), so Unity
        // defers Awake() until the first SetActive(true) - which Play() below is what
        // triggers. Awake() must NOT call SetActive(false) itself: that would happen
        // synchronously inside the very activation Play() just triggered, leaving the
        // object inactive again before StartCoroutine runs (which silently no-ops on an
        // inactive object) - the sequence would never show up the first time it's used.
        private void Awake()
        {
            if (canvasGroup != null) canvasGroup.alpha = 0f;
        }

        /// Shows each (headlineKeys[i], bodyKeys[i]) pair in turn (localized at display
        /// time, so the current language is always used), then calls onComplete exactly
        /// once - whether the sequence played out or was skipped.
        public void Play(string[] headlineKeys, string[] bodyKeys, Action onComplete)
        {
            gameObject.SetActive(true);
            _skipRequested = false;

            if (_running != null) StopCoroutine(_running);
            _running = StartCoroutine(RunSequence(headlineKeys, bodyKeys, onComplete));
        }

        /// Wired to the sequence's "Skip" button.
        public void OnSkipPressed() => _skipRequested = true;

        private IEnumerator RunSequence(string[] headlineKeys, string[] bodyKeys, Action onComplete)
        {
            int count = Mathf.Min(headlineKeys?.Length ?? 0, bodyKeys?.Length ?? 0);

            for (int i = 0; i < count && !_skipRequested; i++)
            {
                var font = LocalizationManager.FontForCurrentLanguage;
                if (headlineText != null)
                {
                    headlineText.text = LocalizationManager.Get(headlineKeys[i]);
                    if (font != null) headlineText.font = font;
                }
                if (bodyText != null)
                {
                    bodyText.text = LocalizationManager.Get(bodyKeys[i]);
                    if (font != null) bodyText.font = font;
                }

                yield return Fade(0f, 1f);

                float t = 0f;
                while (t < HoldSeconds && !_skipRequested)
                {
                    t += Time.unscaledDeltaTime;
                    yield return null;
                }

                yield return Fade(1f, 0f);
            }

            gameObject.SetActive(false);
            onComplete?.Invoke();
        }

        private IEnumerator Fade(float from, float to)
        {
            if (canvasGroup == null) yield break;
            float t = 0f;
            while (t < FadeSeconds)
            {
                t += Time.unscaledDeltaTime;
                canvasGroup.alpha = Mathf.Lerp(from, to, t / FadeSeconds);
                yield return null;
            }
            canvasGroup.alpha = to;
        }
    }
}
