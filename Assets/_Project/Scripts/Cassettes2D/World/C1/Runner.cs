using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Koşucu (B-05). A↔B devriye; oyuncuyu baktığı yönde, duvar engellemeden görürse o yöne koşar.
    /// Kenardan düşmez. Hızlı topla vurulursa ya da donmuş topa toslarsa sersemler.
    /// Rigidbody2D Kinematic (yerçekimi yok, MovePosition ile yürür).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class Runner : MonoBehaviour
    {
        [Tooltip("Devriye uçları. Runner'ın child'ı olmasın (Awake'te X'leri okunur).")]
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;
        [SerializeField] private float patrolSpeed = 2.5f;
        [SerializeField] private float chaseSpeed = 6f;
        [SerializeField] private float sightRange = 8f;
        [Tooltip("Görüş ışını: Ground2D + Player2D (duvar görüşü keser).")]
        [SerializeField] private LayerMask sightMask;
        [Tooltip("Zemin/duvar: Ground2D (donmuş top da bu layer'da).")]
        [SerializeField] private LayerMask groundMask;
        [SerializeField] private Collider2D bodyCollider;
        [SerializeField] private Stunnable stun;
        [SerializeField] private float stunSeconds = 3f;
        [Tooltip("Bu hızın üstündeki top çarpması sersemletir.")]
        [SerializeField] private float ballHitSpeed = 3f;
        [SerializeField] private float edgeProbeAhead = 0.3f;
        [SerializeField] private float edgeProbeDepth = 1f;
        [SerializeField] private float skin = 0.05f;
        [SerializeField] private Transform visual;
        [SerializeField] private AudioCueSO stunSfx;
        [SerializeField] private AudioCueEventSO playSfx;

        private readonly RaycastHit2D[] castHits = new RaycastHit2D[4];
        private Rigidbody2D body;
        private ContactFilter2D groundFilter;
        private float minX, maxX;
        private int patrolDir = 1, facing = 1;

        public bool IsChasing { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;

            if (pointA == null || pointB == null) Debug.LogError($"{name}: pointA/pointB atanmamış", this);
            if (bodyCollider == null || stun == null) Debug.LogError($"{name}: bodyCollider / Stunnable atanmamış", this);
            if (playSfx == null) Debug.LogError($"{name}: EVT_PlaySfx atanmamış", this);

            float ax = pointA != null ? pointA.position.x : transform.position.x, bx = pointB != null ? pointB.position.x : transform.position.x;
            minX = Mathf.Min(ax, bx); maxX = Mathf.Max(ax, bx);
            groundFilter = new ContactFilter2D { useTriggers = false, useLayerMask = true, layerMask = groundMask };
        }

        private void OnEnable() { if (stun != null) stun.WasReset += OnReset; }

        private void OnDisable() { if (stun != null) stun.WasReset -= OnReset; }

        private void FixedUpdate()
        {
            if (stun == null || bodyCollider == null || stun.IsStunned) return;

            int dir;
            float speed;
            if (TrySeePlayer(out float playerX))
            {
                IsChasing = true;
                dir = playerX >= body.position.x ? 1 : -1;
                speed = chaseSpeed;
            }
            else
            {
                IsChasing = false;
                if (body.position.x >= maxX) patrolDir = -1;
                else if (body.position.x <= minX) patrolDir = 1;
                dir = patrolDir;
                speed = patrolSpeed;
            }
            SetFacing(dir);

            float step = speed * Time.fixedDeltaTime;
            if (BlockedAhead(dir, step) || NoGroundAhead(dir))
            {
                if (!IsChasing) patrolDir = -dir;
                return;
            }
            body.MovePosition(body.position + new Vector2(dir * step, 0f));
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (stun == null || stun.IsStunned) return;
            Rigidbody2D rb = collision.rigidbody;
            if (rb == null || !rb.TryGetComponent(out Ball ball) || ball.IsFrozen) return;
            if (collision.relativeVelocity.magnitude > ballHitSpeed) StunNow();
        }

        private bool TrySeePlayer(out float playerX)
        {
            playerX = 0f;
            Vector2 eye = bodyCollider.bounds.center;
            RaycastHit2D hit = Physics2D.Raycast(eye, new Vector2(facing, 0f), sightRange, sightMask);
            if (hit.collider == null || !PlayerRespawner.TryFrom(hit.collider, out PlayerRespawner p) || p.IsDying) return false;
            playerX = hit.point.x;
            return true;
        }

        // Duvar ya da donmuş top. Donmuş topa toslamak = sersemleme.
        private bool BlockedAhead(int dir, float step)
        {
            int n = body.Cast(new Vector2(dir, 0f), groundFilter, castHits, step + skin);
            for (int i = 0; i < n; i++)
            {
                Rigidbody2D rb = castHits[i].rigidbody;
                if (rb != null && rb.TryGetComponent(out Ball ball) && ball.IsFrozen)
                {
                    StunNow();
                    return true;
                }
                if (Mathf.Abs(castHits[i].normal.x) > 0.5f) return true; // dikey yüzey = duvar
            }
            return false;
        }

        private bool NoGroundAhead(int dir)
        {
            Bounds b = bodyCollider.bounds;
            Vector2 origin = new Vector2(b.center.x + dir * (b.extents.x + edgeProbeAhead), b.min.y + skin);
            return !Physics2D.Raycast(origin, Vector2.down, edgeProbeDepth, groundMask);
        }

        private void StunNow()
        {
            stun.Stun(stunSeconds); IsChasing = false;
            if (stunSfx != null && playSfx != null) playSfx.Raise(stunSfx);
        }

        private void SetFacing(int dir)
        {
            facing = dir;
            if (visual != null) visual.localScale = new Vector3(Mathf.Abs(visual.localScale.x) * dir, visual.localScale.y, visual.localScale.z);
        }

        private void OnReset() { IsChasing = false; patrolDir = 1; SetFacing(1); }
    }
}
