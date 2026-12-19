using System;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kaset 1 basketbol topu (B-04). Rigidbody2D Dynamic + CircleCollider2D (PhysicsMaterial2D), layer Freezable2D.
    /// Toplama işini BallThrower yapar; burada yalnız "toplanabilir mi" bilgisi ve geri dönüş uçuşu var.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Freezable))]
    public sealed class Ball : MonoBehaviour
    {
        [Tooltip("Bu hızın altında ve donmamışsa top yerden alınabilir.")]
        [SerializeField] private float restSpeed = 0.5f;
        [Tooltip("Atıştan sonra bu süre geçmeden toplanamaz (elden çıkar çıkmaz geri alınmasın).")]
        [SerializeField] private float minAgeForPickup = 0.4f;
        [Tooltip("Geri dönerken hedefe bu mesafede ulaşılmış sayılır.")]
        [SerializeField] private float arriveDistance = 0.5f;
        [Tooltip("Opsiyonel: yok olurken çıkan puf efekti prefab'ı (kendi kendini yok etmeli).")]
        [SerializeField] private GameObject puffPrefab;

        private Rigidbody2D body;
        private Collider2D[] colliders;
        private Transform returnTarget;
        private float returnSpeed;
        private Action<Ball> onArrived;

        public Freezable Freezable { get; private set; }
        public Rigidbody2D Body => body;
        public float SpawnTime { get; private set; }
        public bool IsFrozen => Freezable != null && Freezable.IsFrozen;
        public bool IsReturning => returnTarget != null;

        public bool CanBePickedUp =>
            !IsFrozen && !IsReturning
            && Time.time - SpawnTime >= minAgeForPickup
            && body.linearVelocity.sqrMagnitude < restSpeed * restSpeed;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            colliders = GetComponents<Collider2D>();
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

        /// <summary>
        /// Topu hedefe (oyuncu) uçurur: yerçekimi kapanır, collider trigger olur (duvardan geçer, kimseye çarpmaz).
        /// Hedefe varınca onArrived çağrılır (BallThrower topu toplar).
        /// </summary>
        public void ReturnTo(Transform target, float speed, Action<Ball> arrived)
        {
            if (target == null || IsFrozen) return;
            returnTarget = target;
            returnSpeed = speed;
            onArrived = arrived;
            body.gravityScale = 0f;
            body.angularVelocity = 0f;
            for (int i = 0; i < colliders.Length; i++) colliders[i].isTrigger = true;
        }

        private void FixedUpdate()
        {
            if (returnTarget == null) return;

            Vector2 toTarget = (Vector2)returnTarget.position - body.position;
            float step = returnSpeed * Time.fixedDeltaTime;
            if (toTarget.magnitude <= Mathf.Max(arriveDistance, step))
            {
                Action<Ball> arrived = onArrived;
                returnTarget = null;
                onArrived = null;
                body.linearVelocity = Vector2.zero;
                arrived?.Invoke(this);
                return;
            }
            body.linearVelocity = toTarget.normalized * returnSpeed;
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
