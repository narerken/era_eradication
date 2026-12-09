using UnityEngine;

namespace Eradication.World
{
    // A kinematic platform that ping-pongs between its spawn point and spawn+travel, and
    // carries the player along for the ride while they're standing on top of it (otherwise
    // Unity's physics only drags a resting body via collider friction, which is unreliable
    // and tends to let the player slide off a moving platform).
    [RequireComponent(typeof(Rigidbody2D))]
    public class MovingPlatform : MonoBehaviour
    {
        [Tooltip("Offset (world units) from the spawn position to the far end of the patrol.")]
        [SerializeField] private Vector2 travel = new Vector2(0f, 1f);
        [SerializeField] private float speed = 1.2f;

        private Rigidbody2D _rb;
        private Vector2 _pointA;
        private Vector2 _pointB;
        private bool _goingToB = true;
        private Rigidbody2D _passengerRb;

        // Called by LevelSpawner right after Instantiate, same pattern as EnemyBase.Configure.
        public void Configure(Vector2 travelOffset, float moveSpeed)
        {
            if (travelOffset.sqrMagnitude > 0.0001f) travel = travelOffset;
            if (moveSpeed > 0f) speed = moveSpeed;

            _pointA = _rb != null ? _rb.position : (Vector2)transform.position;
            _pointB = _pointA + travel;
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.bodyType = RigidbodyType2D.Kinematic;
            _pointA = _rb.position;
            _pointB = _pointA + travel;
        }

        private void FixedUpdate()
        {
            Vector2 target = _goingToB ? _pointB : _pointA;
            Vector2 current = _rb.position;
            Vector2 newPos = Vector2.MoveTowards(current, target, speed * Time.fixedDeltaTime);
            Vector2 delta = newPos - current;

            _rb.MovePosition(newPos);
            if (_passengerRb != null) _passengerRb.position += delta;

            if ((newPos - target).sqrMagnitude < 0.0004f) _goingToB = !_goingToB;
        }

        private void OnCollisionEnter2D(Collision2D other) => CheckPassenger(other);
        private void OnCollisionStay2D(Collision2D other) => CheckPassenger(other);

        private void OnCollisionExit2D(Collision2D other)
        {
            if (other.rigidbody == _passengerRb) _passengerRb = null;
        }

        private void CheckPassenger(Collision2D other)
        {
            if (other.rigidbody == null) return;

            // Two moving platforms can clip each other mid-patrol (their ranges are
            // allowed to pass close together by design). Without this check, each one's
            // own contact with the other could get misread as "something standing on
            // top of me", and they'd start shoving each other's position around every
            // FixedUpdate - fighting over where they are and freezing in place instead
            // of patrolling. Only an actual rider (the player) can be a passenger.
            if (other.rigidbody.GetComponent<MovingPlatform>() != null) return;

            foreach (var contact in other.contacts)
            {
                if (contact.normal.y > 0.55f)
                {
                    _passengerRb = other.rigidbody;
                    return;
                }
            }
        }
    }
}
