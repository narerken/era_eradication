using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Eradication.Localization;

namespace Eradication.UI
{
    /// <summary>
    /// Full-screen text-only ending sequence, played instead of the usual level-complete
    /// panel when the final level is finished AND every ember in the game has been
    /// collected (GameManager.AllEmbersCollected). Three captions, each held in turn
    /// over a dimmed backdrop, then onComplete (HUDController sends the player back to
    /// the menu).
    ///
    /// This used to also show a ship launch animation (art + CanvasGroup rig), dropped
    /// because the hand-authored sprite assets for it would not resolve in the user's
    /// Editor (Image.sprite kept coming back "Missing" even after a full Library wipe) -
    /// see DECISIONS.md. The caption/localization/skip plumbing below was never the
    /// problem, so it's kept as-is; only the broken visual layers were removed.
    ///
    /// All timing runs on unscaled time (same convention as StorySequenceController),
    /// since the caller freezes gameplay with Time.timeScale = 0 while this plays.
    /// A Skip button lets the player cut straight to onComplete at any point.
    /// </summary>
    public class RocketLaunchController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup stageGroup;

        [Header("Caption")]
        [SerializeField] private CanvasGroup captionGroup;
        [SerializeField] private Text captionText;

        private static readonly string[] CaptionKeys =
            { "launch_caption_1", "launch_caption_2", "launch_caption_3" };

        // Wired from the scene's own SkipButton OnClick (same pattern as
        // StorySequenceController's Skip button) rather than looked up in code.
        private const float StageFadeSeconds = 0.6f;
        private const float CaptionFadeSeconds = 0.35f;
        private const float CaptionHoldSeconds = 2.6f;
        private const float FinalCaptionHoldSeconds = 2.8f;

        private Coroutine _running;
        private bool _skipRequested;
        private Action _onComplete;
        private bool _finished;

        /// Starts the sequence. onComplete fires exactly once, whether it played out in
        /// full or was skipped.
        public void Play(Action onComplete)
        {
            _onComplete = onComplete;
            _finished = false;
            _skipRequested = false;

            gameObject.SetActive(true);

            if (_running != null) StopCoroutine(_running);
            _running = StartCoroutine(RunSequence());
        }

        /// Wired to the sequence's Skip button.
        public void OnSkipPressed() => _skipRequested = true;

        private IEnumerator RunSequence()
        {
            SetAlpha(stageGroup, 0f);
            SetAlpha(captionGroup, 0f);

            yield return Fade(stageGroup, 0f, 1f, StageFadeSeconds);

            for (int i = 0; i < CaptionKeys.Length; i++)
            {
                bool isLast = i == CaptionKeys.Length - 1;

                yield return ShowCaption(CaptionKeys[i]);
                yield return HoldUnscaled(isLast ? FinalCaptionHoldSeconds : CaptionHoldSeconds);
                yield return Fade(captionGroup, captionGroup != null ? captionGroup.alpha : 0f, 0f, CaptionFadeSeconds);
            }

            yield return Fade(stageGroup, 1f, 0f, StageFadeSeconds);

            Finish();
        }

        private IEnumerator ShowCaption(string key)
        {
            if (captionText != null)
            {
                captionText.text = LocalizationManager.Get(key);
                var font = LocalizationManager.FontForCurrentLanguage;
                if (font != null) captionText.font = font;
            }
            yield return Fade(captionGroup, captionGroup != null ? captionGroup.alpha : 0f, 1f, CaptionFadeSeconds);
        }

        private IEnumerator HoldUnscaled(float seconds)
        {
            float t = 0f;
            while (t < seconds && !_skipRequested)
            {
                t += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        private IEnumerator Fade(CanvasGroup group, float from, float to, float seconds)
        {
            if (group == null) yield break;
            if (_skipRequested) { group.alpha = to; yield break; }

            float t = 0f;
            while (t < seconds && !_skipRequested)
            {
                t += Time.unscaledDeltaTime;
                group.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(t / seconds));
                yield return null;
            }
            group.alpha = to;
        }

        private static void SetAlpha(CanvasGroup group, float alpha)
        {
            if (group != null) group.alpha = alpha;
        }

        private void Finish()
        {
            if (_finished) return;
            _finished = true;

            if (_running != null) StopCoroutine(_running);
            gameObject.SetActive(false);
            _onComplete?.Invoke();
        }
    }
}
