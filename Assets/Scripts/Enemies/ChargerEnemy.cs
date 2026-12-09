using UnityEngine;
using Eradication.Audio;
using Eradication.Core;

namespace Eradication.Enemies
{
    public enum ChargerState { Patrol, Aim, Shoot, Cooldown }

    // The Charger/Brute now walks back and forth on patrol and, when it notices the
    // player within range, stops to fire a single toxic shot before going back to
    // patrolling - rather than dashing or forming a zone. attackCooldown is tuned
    // deliberately slow so the player has time to react and dodge each shot.
    public class ChargerEnemy : EnemyBase
    {
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private Transform muzzle;

        public ChargerState State { get; private set; } = ChargerState.Patrol;
        private float _timer;

        private void Update()
        {
            switch (State)
            {
                case ChargerState.Patrol: TickPatrol(); break;
                case ChargerState.Aim: TickAim(); break;
                case ChargerState.Shoot: TickShoot(); break;
                case ChargerState.Cooldown: TickCooldown(); break;
            }
        }

        private void TickPatrol()
        {
            if (player != null && CanSeePlayer() &&
                Vector2.Distance(transform.position, player.position) <= stats.attackRange)
            {
                State = ChargerState.Aim;
                _timer = stats.windUpTime;
                Stop();
                FacePlayer();
                AudioManager.Instance?.PlayEnemyWindUp();
                return;
            }

            float distToTarget = Mathf.Abs(transform.position.x - currentPatrolTarget.x);
            if (distToTarget < 0.1f)
                currentPatrolTarget = currentPatrolTarget == patrolA ? patrolB : patrolA;
            else
                MoveToward(currentPatrolTarget, stats.moveSpeed);
        }

        private void TickAim()
        {
            Stop();
            FacePlayer();

            if (sprite != null)
            {
                float t = 1f - Mathf.Clamp01(_timer / Mathf.Max(0.01f, stats.windUpTime));
                sprite.color = Color.Lerp(Color.white, new Color(0.5f, 0.9f, 0.3f), t);
            }

            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                if (sprite != null) sprite.color = Color.white;
                // Always fire once the windup finishes - don't re-check line of sight here.
                // The Brute is stationary during the whole windup while the player keeps
                // moving, so a fresh CanSeePlayer() check very often fails right at this
                // instant (player stepped behind cover or just out of the cone/range),
                // which silently cancelled the shot every time: the windup tint would run
                // but no projectile ever left. TickShoot() below re-aims at the player's
                // live position anyway, so firing unconditionally here is still accurate.
                State = player != null ? ChargerState.Shoot : ChargerState.Patrol;
            }
        }

        private void TickShoot()
        {
            if (projectilePrefab != null && player != null)
            {
                // With no muzzle assigned, spawn the bolt a bit in front of the body
                // rather than dead-center on it. The Brute's own BoxCollider2D is solid
                // (not a trigger), so a projectile spawned overlapping it was hitting that
                // very collider on the same physics step and returning to the pool before
                // it ever became visible - the shot "fired" internally but nothing was
                // ever seen or could ever reach the player.
                Vector3 spawnPos;
                if (muzzle != null)
                {
                    spawnPos = muzzle.position;
                }
                else
                {
                    float facingSign = facingRight ? 1f : -1f;
                    spawnPos = transform.position + new Vector3(facingSign * 0.85f, 0.1f, 0f);
                }

                Vector2 dir = ((Vector2)player.position - (Vector2)spawnPos).normalized;
                var proj = PoolManager.Instance != null
                    ? PoolManager.Instance.Get(projectilePrefab, spawnPos, Quaternion.identity)
                    : Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
                proj.Launch(dir, stats.projectileSpeed, stats.contactDamage);
            }
            State = ChargerState.Cooldown;
            _timer = stats.attackCooldown;
        }

        private void TickCooldown()
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0f) State = ChargerState.Patrol;
        }
    }
}
