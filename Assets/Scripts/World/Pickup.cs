using UnityEngine;
using Eradication.Audio;
using Eradication.Core;
using Eradication.Data;
using Eradication.Player;
using Eradication.Visual;

namespace Eradication.World
{
    public class Pickup : MonoBehaviour
    {
        [SerializeField] private ItemData item;
        [SerializeField] private float bobHeight = 0.12f;
        [SerializeField] private float bobSpeed = 2.5f;

        // Synthetic per-pickup id ("{levelIndex}_{index}"), assigned by LevelSpawner at
        // spawn time. Lets GameManager track exactly which embers were collected this run,
        // independent of score (see GameManager._collectedEmberIds).
        private string _pickupId;

        private Vector3 _start;

        private void Awake() => _start = transform.position;
        private void Update() => transform.position = _start + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;

        public void Configure(string pickupId) => _pickupId = pickupId;

        private void OnTriggerEnter2D(Collider2D other)
        {
            var health = other.GetComponent<PlayerHealth>();
            if (health == null) return;

            if (item.kind == ItemKind.EmberShard)
            {
                GameManager.Instance?.AddScore(item.scoreValue);
                GameManager.Instance?.MarkCoinCollected(_pickupId);
            }
            else
                health.Heal(item.healAmount);

            AudioManager.Instance?.PlayPickup();
            VFXManager.Instance?.PlayPickup(transform.position);
            Destroy(gameObject);
        }
    }
}
