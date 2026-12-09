using UnityEngine;
using Eradication.Audio;

namespace Eradication.Enemies
{
    public enum PatrollerState { Patrol, WindUp, Charge, Cooldown }

    // The Patroller is the dedicated pursuer: it patrols, and the moment it notices
    // the player it winds up visibly, then dashes at them in a straight line. The
    // dash is cut short (rather than running the enemy off a ledge) if there's no
    // ground ahead - see EnemyBase.HasGroundAhead - which is what actually caused
    // enemies to fall into pits before.
    public class PatrollerEnemy : EnemyBase
    {
        public PatrollerState State { get; private set; } = PatrollerState.Patrol;

        private float _timer;
        private Vector2 _chargeDir;

        private void Update()
        {
            switch (State)
            {
                case PatrollerState.Patrol: TickPatrol(); break;
                case PatrollerState.WindUp: TickWindUp(); break;
                case PatrollerState.Charge: TickCharge(); break;
                case PatrollerState.Cooldown: TickCooldown(); break;
            }
        }

        private void TickPatrol()
        {
            if (CanSeePlayer())
            {
                State = PatrollerState.WindUp;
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

        private void TickWindUp()
        {
            Stop();
            if (sprite != null)
            {
                transform.position += (Vector3)(Random.insideUnitCircle * 0.03f);
                sprite.color = Color.Lerp(Color.white, new Color(1f, 0.25f, 0.1f), Mathf.PingPong(Time.time * 12f, 1f));
            }

            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                _chargeDir = player != null
                    ? ((Vector2)player.position - (Vector2)transform.position).normalized
                    : (facingRight ? Vector2.right : Vector2.left);
                _chargeDir = new Vector2(Mathf.Sign(_chargeDir.x), 0f);

                State = PatrollerState.Charge;
                _timer = stats.chargeDuration;
                if (sprite != null) sprite.color = Color.white;
            }
        }

        private void TickCharge()
        {
            if (!HasGroundAhead(_chargeDir.x))
            {
                // Don't run off the edge mid-dash - cut the charge short instead.
                State = PatrollerState.Cooldown;
                _timer = stats.attackCooldown;
                Stop();
                return;
            }

            rb.linearVelocity = new Vector2(_chargeDir.x * stats.moveSpeed * stats.chargeSpeedMultiplier, rb.linearVelocity.y);
            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                State = PatrollerState.Cooldown;
                _timer = stats.attackCooldown;
                Stop();
            }
        }

        private void TickCooldown()
        {
            if (sprite != null) sprite.color = new Color(1f, 1f, 1f, 0.6f);
            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                if (sprite != null) sprite.color = Color.white;
                State = PatrollerState.Patrol;
            }
        }
    }
}
