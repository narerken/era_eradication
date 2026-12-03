using UnityEngine;
using Eradication.Core;
using Eradication.Player;

namespace Eradication.Enemies
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float lifetime = 4f;
        private int _damage;
        private bool _returned;

        public void Launch(Vector2 direction, float speed, int damage)
        {
            _damage = damage;
            _returned = false;
            GetComponent<Rigidbody2D>().linearVelocity = direction.normalized * speed;

            if (PoolManager.Instance != null) PoolManager.Instance.Release(this, lifetime);
            else Destroy(gameObject, lifetime); // fallback if no PoolManager exists in the scene
        }

        private void OnTriggerEnter2D(Collider2D other) => HandleHit(other);
        private void OnCollisionEnter2D(Collision2D other) => HandleHit(other.collider);

        private void HandleHit(Collider2D other)
        {
            if (_returned) return;

            var playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(_damage, transform.position);
                ReturnToPool();
                return;
            }
            if (other.GetComponent<Projectile>() == null && !other.isTrigger)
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
