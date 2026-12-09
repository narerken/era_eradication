using UnityEngine;
using Eradication.Core;
using Eradication.Enemies;

namespace Eradication.Player
{
    // Mirrors Eradication.Enemies.Projectile but damages EnemyHealth instead of the
    // player, and ignores the Player's own collider. Kept as a separate component
    // (rather than a flag on Projectile) so the two attack directions can never be
    // mixed up by a stray serialized value.
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerProjectile : MonoBehaviour
    {
        [SerializeField] private float lifetime = 2.5f;
        private int _damage;
        private bool _returned;

        public void Launch(Vector2 direction, float speed, int damage)
        {
            _damage = damage;
            _returned = false;
            GetComponent<Rigidbody2D>().linearVelocity = direction.normalized * speed;

            if (PoolManager.Instance != null) PoolManager.Instance.Release(this, lifetime);
            else Destroy(gameObject, lifetime);
        }

        private void OnTriggerEnter2D(Collider2D other) => HandleHit(other);
        private void OnCollisionEnter2D(Collision2D other) => HandleHit(other.collider);

        private void HandleHit(Collider2D other)
        {
            if (_returned) return;
            if (other.GetComponent<PlayerHealth>() != null) return;

            var enemyHealth = other.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(_damage);
                ReturnToPool();
                return;
            }

            if (other.GetComponent<PlayerProjectile>() == null && !other.isTrigger)
                ReturnToPool();
        }

        private void ReturnToPool()
        {
            _returned = true;
            if (PoolManager.Instance != null) PoolManager.Instance.Release(this);
            else Destroy(gameObject);
        }
    }
}
