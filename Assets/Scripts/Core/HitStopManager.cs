using System.Collections;
using UnityEngine;

namespace Eradication.Core
{
    /// <summary>
    /// Brief, always-reverting time-freeze on strong hits (~0.05s). Runs on WaitForSecondsRealtime
    /// so the freeze duration itself isn't affected by the timeScale it's setting, and both Awake
    /// and OnDestroy guarantee Time.timeScale/fixedDeltaTime end up back at their normal values even
    /// if the scene changes or the object is destroyed mid-freeze.
    /// </summary>
    public class HitStopManager : MonoBehaviour
    {
        public static HitStopManager Instance { get; private set; }

        private Coroutine _routine;
        private float _normalFixedDelta;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            _normalFixedDelta = Time.fixedDeltaTime;
            Restore();
        }

        public void Trigger(float duration = 0.05f, float scale = 0.03f)
        {
            if (_routine != null) StopCoroutine(_routine);
            _routine = StartCoroutine(Run(duration, scale));
        }

        private IEnumerator Run(float duration, float scale)
        {
            Time.timeScale = scale;
            Time.fixedDeltaTime = _normalFixedDelta * scale;
            yield return new WaitForSecondsRealtime(duration);
            Restore();
            _routine = null;
        }

        private void Restore()
        {
            Time.timeScale = 1f;
            Time.fixedDeltaTime = _normalFixedDelta;
        }

        private void OnDestroy()
        {
            if (Instance == this) Restore();
        }
    }
}
