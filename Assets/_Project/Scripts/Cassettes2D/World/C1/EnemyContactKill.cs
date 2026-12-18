using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Düşmana değmek = ölüm (B-05). Sersemken öldürmez (Stunnable boşsa her zaman öldürür: Kaptan atışı gibi).
    /// </summary>
    public sealed class EnemyContactKill : MonoBehaviour
    {
        [Tooltip("Opsiyonel. Atanırsa sersemken temas öldürmez.")]
        [SerializeField] private Stunnable stun;

        private void OnCollisionEnter2D(Collision2D collision) => TryKill(collision.collider);

        private void OnCollisionStay2D(Collision2D collision) => TryKill(collision.collider);

        private void TryKill(Collider2D other)
        {
            if (stun != null && stun.IsStunned) return;
            if (PlayerRespawner.TryFrom(other, out PlayerRespawner respawner)) respawner.Kill();
        }
    }
}
