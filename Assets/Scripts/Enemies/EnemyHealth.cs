using System;
using UnityEngine;
using Eradication.Audio;
using Eradication.CameraCtrl;
using Eradication.Core;
using Eradication.Data;
using Eradication.Visual;

namespace Eradication.Enemies
{
    public class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private EnemyStats stats;
        public event Action OnDied;

        private int _hp;
        private HitFlash _hitFlash;

        private void Awake()
        {
            _hp = stats != null ? stats.maxHP : 30;
            _hitFlash = GetComponentInChildren<HitFlash>();
        }

        public void TakeDamage(int amount)
        {
            _hp -= amount;
            AudioManager.Instance?.PlayHit();
            VFXManager.Instance?.PlayHit(transform.position);
            _hitFlash?.Flash();

            if (_hp <= 0)
            {
                VFXManager.Instance?.PlayDeath(transform.position);
                CameraFollow2D.Instance?.Shake(0.22f, 0.16f);
                HitStopManager.Instance?.Trigger(0.05f);
                OnDied?.Invoke();
                Destroy(gameObject);
            }
        }
    }
}
