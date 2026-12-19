using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Antik çağda ölümcül dikenli çalılık. Antik kök altına konur;
    /// Yıkık çağda kök kapanınca tehlike kalkar (yerinde zararsız DryBush bulunur).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class ThornHazard : MonoBehaviour
    {
        [SerializeField] private float hitCooldown = 0.5f;

        private float nextHitTime;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other) => TryDamage(other);

        private void OnTriggerStay2D(Collider2D other) => TryDamage(other);

        private void TryDamage(Collider2D other)
        {
            if (other == null || Time.time < nextHitTime) return;

            C3PlayerHitReceiver receiver;
            if (!other.TryGetComponent(out receiver))
            {
                if (other.attachedRigidbody == null || !other.attachedRigidbody.TryGetComponent(out receiver))
                    return;
            }

            nextHitTime = Time.time + hitCooldown;
            receiver.Hit();
        }
    }
}
