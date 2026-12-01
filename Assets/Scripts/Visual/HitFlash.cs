using System.Collections;
using UnityEngine;

namespace Eradication.Visual
{
    /// <summary>
    /// Drives the SpriteHitFlash shader's _FlashAmount property via a MaterialPropertyBlock,
    /// so a sprite briefly flashes a solid color (e.g. white) when it takes damage.
    /// Attach to the same GameObject as the SpriteRenderer that uses the SpriteHitFlash material.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class HitFlash : MonoBehaviour
    {
        [SerializeField] private float flashDuration = 0.1f;
        [SerializeField] private AnimationCurve falloff = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

        private static readonly int FlashAmountId = Shader.PropertyToID("_FlashAmount");

        private SpriteRenderer _sr;
        private MaterialPropertyBlock _mpb;
        private Coroutine _routine;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _mpb = new MaterialPropertyBlock();
        }

        /// <summary>Triggers the flash, restarting it if already in progress.</summary>
        public void Flash()
        {
            if (!isActiveAndEnabled) return;

            if (_routine != null) StopCoroutine(_routine);
            _routine = StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            float t = 0f;
            while (t < flashDuration)
            {
                t += Time.deltaTime;
                float normalized = Mathf.Clamp01(t / flashDuration);
                SetFlashAmount(falloff.Evaluate(normalized));
                yield return null;
            }

            SetFlashAmount(0f);
            _routine = null;
        }

        private void SetFlashAmount(float value)
        {
            _sr.GetPropertyBlock(_mpb);
            _mpb.SetFloat(FlashAmountId, value);
            _sr.SetPropertyBlock(_mpb);
        }

        private void OnDisable()
        {
            if (_routine != null)
            {
                StopCoroutine(_routine);
                _routine = null;
            }
            SetFlashAmount(0f);
        }
    }
}
