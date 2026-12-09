using UnityEngine;
using Eradication.Audio;
using Eradication.Core;
using Eradication.Data;
using Eradication.Input;

namespace Eradication.Player
{
    [RequireComponent(typeof(PlayerController2D))]
    public class PlayerAttack : MonoBehaviour
    {
        [SerializeField] private PlayerStats stats;
        [SerializeField] private PlayerProjectile projectilePrefab;
        [Tooltip("Local offset from the player's position the shot spawns from, before facing is applied to X.")]
        [SerializeField] private Vector2 muzzleOffset = new Vector2(0.55f, 0.05f);

        private PlayerController2D _controller;
        private float _cooldownTimer;

        private void Awake() => _controller = GetComponent<PlayerController2D>();

        private void Update()
        {
            _cooldownTimer -= Time.deltaTime;

            if (!MobileInput.FirePressedThisFrame) return;
            MobileInput.ConsumeFirePressed();

            if (_controller.State == PlayerState.Dead || _controller.State == PlayerState.LevelComplete) return;
            if (_cooldownTimer > 0f) return;
            if (projectilePrefab == null || stats == null) return;

            Fire();
        }

        private void Fire()
        {
            _cooldownTimer = stats.fireCooldown;

            bool facingRight = _controller.FacingRight;
            Vector3 spawnPos = transform.position + new Vector3(facingRight ? muzzleOffset.x : -muzzleOffset.x, muzzleOffset.y, 0f);
            Vector2 direction = facingRight ? Vector2.right : Vector2.left;

            var proj = PoolManager.Instance != null
                ? PoolManager.Instance.Get(projectilePrefab, spawnPos, Quaternion.identity)
                : Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
            proj.Launch(direction, stats.fireProjectileSpeed, stats.fireDamage);

            AudioManager.Instance?.PlayShoot();
        }
    }
}
