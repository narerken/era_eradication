using UnityEngine;

namespace Eradication.CameraCtrl
{
    /// <summary>Simple smoothed 2D follow with optional level bounds. No Cinemachine dependency.</summary>
    public class CameraFollow2D : MonoBehaviour
    {
        public static CameraFollow2D Instance { get; private set; }

        public Transform target;
        public float smoothTime = 0.18f;
        public Vector2 offset = new Vector2(0f, 1.2f);
        public bool useBounds;
        public Vector2 minBounds;
        public Vector2 maxBounds;

        private Vector3 _velocity;
        private float _shakeTimer;
        private float _shakeDuration;
        private float _shakeMagnitude;

        private void Awake() => Instance = this;

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <summary>Called on strong hits. Uses unscaledDeltaTime so the shake still plays out even
        /// while HitStopManager has Time.timeScale pinned near zero.</summary>
        public void Shake(float duration, float magnitude)
        {
            _shakeTimer = duration;
            _shakeDuration = duration;
            _shakeMagnitude = magnitude;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desired = target.position + (Vector3)offset;
            desired.z = transform.position.z;

            if (useBounds)
            {
                desired.x = Mathf.Clamp(desired.x, minBounds.x, maxBounds.x);
                desired.y = Mathf.Clamp(desired.y, minBounds.y, maxBounds.y);
            }

            transform.position = Vector3.SmoothDamp(transform.position, desired, ref _velocity, smoothTime);

            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.unscaledDeltaTime;
                float t = _shakeDuration > 0f ? Mathf.Clamp01(_shakeTimer / _shakeDuration) : 0f;
                Vector2 offsetShake = Random.insideUnitCircle * (_shakeMagnitude * t);
                transform.position += (Vector3)offsetShake;
            }
        }
    }
}
