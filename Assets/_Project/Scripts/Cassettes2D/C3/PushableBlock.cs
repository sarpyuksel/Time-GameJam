using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// İtilebilir taş blok (K3 Oda 2). Layer: Ground2D (üstüne çıkılabilir platform).
    /// S-05a: IRoomResettable yok; S-05b'de B-04 ile bağlanacak.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class PushableBlock : MonoBehaviour
    {
        [SerializeField] private float mass = 6f;
        [SerializeField] private float maxHorizontalSpeed = 3.5f;
        [SerializeField] private float scrapeMinSpeed = 0.25f;
        [SerializeField] private float scrapeCooldown = 0.4f;
        [SerializeField] private float groundNormalThreshold = 0.5f;
        [SerializeField] private AudioCueSO scrapeSfx;
        [SerializeField] private AudioCueEventSO playSfx;

        private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];
        private Rigidbody2D body;
        private Vector2 startPosition;
        private float nextScrapeTime;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.sleepMode = RigidbodySleepMode2D.NeverSleep;
            body.mass = mass;

            startPosition = body.position;
            if (playSfx == null) Debug.LogError($"{name}: playSfx atanmamış", this);
        }

        private void FixedUpdate()
        {
            Vector2 velocity = body.linearVelocity;
            if (Mathf.Abs(velocity.x) > maxHorizontalSpeed)
            {
                velocity.x = Mathf.Sign(velocity.x) * maxHorizontalSpeed;
                body.linearVelocity = velocity;
            }

            if (scrapeSfx != null && playSfx != null
                && Time.time >= nextScrapeTime
                && Mathf.Abs(velocity.x) >= scrapeMinSpeed
                && IsGrounded())
            {
                playSfx.Raise(scrapeSfx);
                nextScrapeTime = Time.time + scrapeCooldown;
            }
        }

        public void ResetBlock()
        {
            if (body == null) return;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            body.position = startPosition;
            transform.position = startPosition;
            nextScrapeTime = 0f;
        }

        private bool IsGrounded()
        {
            int count = body.GetContacts(contacts);
            for (int i = 0; i < count; i++)
            {
                if (contacts[i].normal.y >= groundNormalThreshold) return true;
            }
            return false;
        }
    }
}
