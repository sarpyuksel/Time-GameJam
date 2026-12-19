using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Ölüm bölgesi (B-04): trigger collider, layer Hazard2D. Oyuncu değince <1 sn'de son checkpoint.
    /// İçine düşen top da yok edilir (sonsuza düşmesin).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class KillZone : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (PlayerRespawner.TryFrom(other, out PlayerRespawner respawner))
            {
                respawner.Kill();
                return;
            }

            Rigidbody2D rb = other.attachedRigidbody;
            if (rb != null && rb.TryGetComponent(out Ball ball) && !ball.IsFrozen && !ball.IsReturning) ball.Despawn();
        }
    }
}
