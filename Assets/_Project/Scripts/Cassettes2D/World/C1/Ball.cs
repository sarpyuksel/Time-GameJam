using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kaset 1 basketbol topu (B-04). Rigidbody2D Dynamic + CircleCollider2D (PhysicsMaterial2D), layer Freezable2D.
    /// Toplama işini BallThrower yapar; burada yalnız "toplanabilir mi" bilgisi var.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Freezable))]
    public sealed class Ball : MonoBehaviour
    {
        [Tooltip("Bu hızın altında ve donmamışsa top yerden alınabilir.")]
        [SerializeField] private float restSpeed = 0.5f;
        [Tooltip("Atıştan sonra bu süre geçmeden toplanamaz (elden çıkar çıkmaz geri alınmasın).")]
        [SerializeField] private float minAgeForPickup = 0.4f;
        [Tooltip("Opsiyonel: yok olurken çıkan puf efekti prefab'ı (kendi kendini yok etmeli).")]
        [SerializeField] private GameObject puffPrefab;

        private Rigidbody2D body;

        public Freezable Freezable { get; private set; }
        public Rigidbody2D Body => body;
        public float SpawnTime { get; private set; }
        public bool IsFrozen => Freezable != null && Freezable.IsFrozen;

        public bool CanBePickedUp =>
            !IsFrozen
            && Time.time - SpawnTime >= minAgeForPickup
            && body.linearVelocity.sqrMagnitude < restSpeed * restSpeed;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            Freezable = GetComponent<Freezable>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            SpawnTime = Time.time;
        }

        public void Launch(Vector2 velocity)
        {
            SpawnTime = Time.time;
            body.linearVelocity = velocity;
        }

        /// <summary>Puf efekti + yok et.</summary>
        public void Despawn()
        {
            if (this == null) return;
            if (puffPrefab != null) Instantiate(puffPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
