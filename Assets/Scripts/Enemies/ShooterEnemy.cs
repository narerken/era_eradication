using UnityEngine;
using Eradication.Audio;
using Eradication.Player;

namespace Eradication.Enemies
{
    public enum ShooterState { Priming, Active, Fading, Cooldown }

    // The Shooter/Turret is a stationary emplacement that breathes a forbidden zone in and
    // out on a fixed clock: no zone for a while (Cooldown), then it grows (Priming), holds
    // dangerous (Active), shrinks away (Fading), and repeats - forever, regardless of
    // whether it can see or is facing the player.
    //
    // This used to be gated on CanSeePlayer()/distance, and FacePlayer() (which flips the
    // sprite) ran at the very same instant a cycle could start - so the zone appearing and
    // the sprite turning always happened together, making it look like the turning itself
    // was what summoned the aura, with no predictable rhythm underneath. Decoupling the
    // zone from vision and facing entirely removes that: it's now a plain timer, same cadence
    // every time, independent of the player's position.
    public class ShooterEnemy : EnemyBase
    {
        [Tooltip("Child SpriteRenderer (danger_zone sprite) scaled to telegraph the forbidden zone.")]
        [SerializeField] private SpriteRenderer zoneVisual;

        // World diameter of the zoneVisual sprite at localScale 1 (danger_zone.png is
        // 64px at 48 pixels-per-unit = 1.3333 world units across).
        private const float ZoneSpriteNativeDiameter = 64f / 48f;

        public ShooterState State { get; private set; } = ShooterState.Cooldown;
        private float _timer;
        private bool _hasDamagedThisActivation;

        protected override void Awake()
        {
            base.Awake();
            rb.bodyType = RigidbodyType2D.Kinematic;
            if (zoneVisual != null) zoneVisual.gameObject.SetActive(false);
            // Stagger multiple turrets in the same level so they don't all pulse in lockstep.
            _timer = Random.Range(0.3f, Mathf.Max(0.5f, stats.attackCooldown));
        }

        private void Update()
        {
            switch (State)
            {
                case ShooterState.Cooldown: TickCooldown(); break;
                case ShooterState.Priming: TickPriming(); break;
                case ShooterState.Active: TickActive(); break;
                case ShooterState.Fading: TickFading(); break;
            }
        }

        private void TickCooldown()
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0f) EnterPriming();
        }

        private void EnterPriming()
        {
            State = ShooterState.Priming;
            _timer = stats.windUpTime;
            AudioManager.Instance?.PlayEnemyWindUp();
            if (zoneVisual != null) zoneVisual.gameObject.SetActive(true);
            SetZoneFraction(0f);
        }

        // Grows the forbidden zone into view - a clear telegraph before it turns dangerous.
        private void TickPriming()
        {
            float t = 1f - Mathf.Clamp01(_timer / Mathf.Max(0.01f, stats.windUpTime));
            SetZoneFraction(t);

            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                State = ShooterState.Active;
                _timer = stats.chargeDuration;
                _hasDamagedThisActivation = false;
                SetZoneFraction(1f);
            }
        }

        // The zone is fully formed: standing inside it while it's active hurts, once per activation.
        private void TickActive()
        {
            float pulse = 0.92f + 0.08f * Mathf.Sin(Time.time * 10f);
            SetZoneFraction(pulse);

            if (!_hasDamagedThisActivation) TryDamagePlayerInZone();

            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                State = ShooterState.Fading;
                _timer = stats.windUpTime * 0.6f;
            }
        }

        private void TryDamagePlayerInZone()
        {
            if (player == null) return;
            float dist = Vector2.Distance(transform.position, player.position);
            if (dist > stats.attackRange) return;

            var ph = player.GetComponent<PlayerHealth>();
            if (ph == null || ph.IsInvulnerable) return;

            ph.TakeDamage(stats.contactDamage, transform.position);
            _hasDamagedThisActivation = true;
        }

        // Shrinks back out of view before the zone fully disappears.
        private void TickFading()
        {
            float fadeDuration = Mathf.Max(0.01f, stats.windUpTime * 0.6f);
            float t = Mathf.Clamp01(_timer / fadeDuration);
            SetZoneFraction(t);

            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                State = ShooterState.Cooldown;
                _timer = stats.attackCooldown;
                SetZoneFraction(0f);
                if (zoneVisual != null) zoneVisual.gameObject.SetActive(false);
            }
        }

        private void SetZoneFraction(float t)
        {
            if (zoneVisual == null) return;
            float targetDiameter = stats.attackRange * 2f;
            float fullScale = targetDiameter / ZoneSpriteNativeDiameter;
            float s = fullScale * Mathf.Max(0f, t);
            zoneVisual.transform.localScale = new Vector3(s, s, 1f);
        }
    }
}
