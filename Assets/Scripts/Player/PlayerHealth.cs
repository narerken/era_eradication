using System;
using UnityEngine;
using Eradication.Audio;
using Eradication.CameraCtrl;
using Eradication.Core;
using Eradication.Data;
using Eradication.Visual;

namespace Eradication.Player
{
    [RequireComponent(typeof(PlayerController2D))]
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private PlayerStats stats;
        [SerializeField] private SpriteRenderer sprite;

        public int CurrentHearts { get; private set; }
        public bool IsInvulnerable { get; private set; }

        public event Action<int, int> OnHeartsChanged;

        private PlayerController2D _controller;
        private HitFlash _hitFlash;
        private float _invulnTimer;

        private void Awake()
        {
            _controller = GetComponent<PlayerController2D>();
            _hitFlash = sprite != null ? sprite.GetComponent<HitFlash>() : GetComponentInChildren<HitFlash>();
            CurrentHearts = stats != null ? stats.maxHearts : 3;
        }

        private void OnEnable() => GameEvents.BonusHeartEarned += OnBonusHeartEarned;
        private void OnDisable() => GameEvents.BonusHeartEarned -= OnBonusHeartEarned;

        // Hooked up to GameManager's score-milestone check: score now buys survivability
        // mid-run instead of only showing up on the save screen afterward.
        private void OnBonusHeartEarned()
        {
            if (CurrentHearts >= stats.maxHearts) return; // already full: no sfx spam for a no-op
            Heal(1);
            AudioManager.Instance?.PlayPickup();
        }

        private void Update()
        {
            if (_invulnTimer > 0f)
            {
                _invulnTimer -= Time.deltaTime;
                if (sprite != null) sprite.color = Mathf.PingPong(Time.time * 10f, 1f) > 0.5f
                    ? new Color(1f, 1f, 1f, 0.35f) : Color.white;
                if (_invulnTimer <= 0f)
                {
                    IsInvulnerable = false;
                    if (sprite != null) sprite.color = Color.white;
                }
            }
        }

        public void TakeDamage(int amount, Vector2 sourcePosition)
        {
            if (IsInvulnerable || CurrentHearts <= 0) return;

            CurrentHearts = Mathf.Max(0, CurrentHearts - amount);
            OnHeartsChanged?.Invoke(CurrentHearts, stats.maxHearts);
            GameEvents.RaiseHeartsChanged(CurrentHearts, stats.maxHearts);

            Vector2 away = ((Vector2)transform.position - sourcePosition);
            if (away.sqrMagnitude < 0.01f) away = Vector2.up;
            _controller.EnterHurt(away + Vector2.up * 0.5f);

            VFXManager.Instance?.PlayHit(transform.position);
            _hitFlash?.Flash();
            CameraFollow2D.Instance?.Shake(0.18f, 0.14f);
            HitStopManager.Instance?.Trigger();

            if (CurrentHearts <= 0)
            {
                _controller.EnterDead();
                AudioManager.Instance?.PlayDeath();
                VFXManager.Instance?.PlayDeath(transform.position);
                CameraFollow2D.Instance?.Shake(0.3f, 0.22f);

                Invoke(nameof(RaiseDeathEvent), 0.4f);
            }
            else
            {
                IsInvulnerable = true;
                _invulnTimer = stats.hurtInvulnerability;
                AudioManager.Instance?.PlayHit();
            }
        }

        private void RaiseDeathEvent() => GameEvents.RaisePlayerDied();

        public void Heal(int amount)
        {
            CurrentHearts = Mathf.Min(stats.maxHearts, CurrentHearts + amount);
            OnHeartsChanged?.Invoke(CurrentHearts, stats.maxHearts);
            GameEvents.RaiseHeartsChanged(CurrentHearts, stats.maxHearts);
        }

        // Called from HUDController after a rewarded ad grants a revive on the game-over
        // screen. Restores hearts and a grace window of invulnerability (double the usual
        // hurt-invulnerability, since the player is about to be dropped back into the level
        // and shouldn't be able to die again before they've got their bearings).
        public void Revive(int hearts)
        {
            CurrentHearts = Mathf.Clamp(hearts, 1, stats.maxHearts);
            OnHeartsChanged?.Invoke(CurrentHearts, stats.maxHearts);
            GameEvents.RaiseHeartsChanged(CurrentHearts, stats.maxHearts);

            IsInvulnerable = true;
            _invulnTimer = stats.hurtInvulnerability * 2f;
        }
    }
}
