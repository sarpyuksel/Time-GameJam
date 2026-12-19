using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Muhafız havuz mermisi. Antik kök altında yaşar; çağ değişince OnDisable'da sıfırlanır.
    /// Oyuncuyu vurur; zemin, duvar, PushableBlock veya DiggableWall çarpmasında kapanır.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public sealed class GuardianBolt : MonoBehaviour
    {
        [SerializeField] private float speed = 9f;
        [SerializeField] private float lifetime = 3f;
        [SerializeField] private LayerMask blockerMask;

        private Rigidbody2D body;
        private Vector2 travelVelocity;
        private float expireTime;
        private bool isFlying;

        public bool IsActive => isFlying && gameObject.activeInHierarchy;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.useFullKinematicContacts = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;

            CircleCollider2D col = GetComponent<CircleCollider2D>();
            col.isTrigger = true;
        }

        private void OnEnable()
        {
            if (!isFlying)
            {
                gameObject.SetActive(false);
                return;
            }
            if (body != null) body.linearVelocity = travelVelocity;
        }

        private void OnDisable()
        {
            isFlying = false;
            expireTime = 0f;
            travelVelocity = Vector2.zero;
            if (body != null) body.linearVelocity = Vector2.zero;
        }

        private void FixedUpdate()
        {
            if (!isFlying) return;
            if (Time.time >= expireTime)
            {
                Deactivate();
                return;
            }
            if (body != null) body.linearVelocity = travelVelocity;
        }

        public void Fire(Vector2 origin, Vector2 dir)
        {
            Vector2 normalized = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.left;
            transform.position = new Vector3(origin.x, origin.y, transform.position.z);
            float angle = Mathf.Atan2(normalized.y, normalized.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);

            travelVelocity = normalized * speed;
            expireTime = Time.time + lifetime;
            isFlying = true;
            gameObject.SetActive(true);
            if (body != null) body.linearVelocity = travelVelocity;
        }

        public void Deactivate()
        {
            isFlying = false;
            travelVelocity = Vector2.zero;
            if (body != null) body.linearVelocity = Vector2.zero;
            if (gameObject.activeSelf) gameObject.SetActive(false);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isFlying || other == null) return;

            if (TryGetHitReceiver(other, out C3PlayerHitReceiver receiver))
            {
                receiver.Hit();
                Deactivate();
                return;
            }

            if (IsBlocker(other)) Deactivate();
        }

        private bool IsBlocker(Collider2D other)
        {
            if (other.TryGetComponent<PushableBlock>(out _) || other.TryGetComponent<DiggableWall>(out _))
                return true;
            if (other.attachedRigidbody != null && other.attachedRigidbody.TryGetComponent<PushableBlock>(out _))
                return true;
            return !other.isTrigger && (blockerMask.value & (1 << other.gameObject.layer)) != 0;
        }

        private static bool TryGetHitReceiver(Collider2D other, out C3PlayerHitReceiver receiver)
        {
            if (other.TryGetComponent(out receiver)) return true;
            return other.attachedRigidbody != null && other.attachedRigidbody.TryGetComponent(out receiver);
        }
    }
}
