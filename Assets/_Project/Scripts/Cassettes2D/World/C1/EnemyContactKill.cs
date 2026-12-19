using DG.Tweening;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Düşmana değmek = ölüm (B-05). Sersemken öldürmez (Stunnable boşsa her zaman öldürür: Kaptan atışı gibi).
    /// Kafaya basma: oyuncu ÜSTTEN düşerek değerse düşman sersemler, oyuncu yukarı seker (Stunnable gerekir).
    /// </summary>
    public sealed class EnemyContactKill : MonoBehaviour
    {
        [Tooltip("Opsiyonel. Atanırsa sersemken temas öldürmez ve kafaya basılabilir.")]
        [SerializeField] private Stunnable stun;
        [Tooltip("Kafaya basınca sersemleme süresi (0 = kafaya basılamaz).")]
        [SerializeField] private float stompStunSeconds = 3f;
        [Tooltip("Kafaya basınca oyuncunun yukarı sekme hızı.")]
        [SerializeField] private float stompBounceSpeed = 13f;
        [Tooltip("Oyuncunun ayağı düşmanın tepesinin en fazla bu kadar altındaysa 'üstten' sayılır.")]
        [SerializeField] private float stompTolerance = 0.25f;
        [Tooltip("Opsiyonel: kafaya basınca patlayan efekt (sahnede paylaşılan FX_Stomp).")]
        [SerializeField] private FxBurst stompFx;
        [Tooltip("Opsiyonel: kafaya basınca ezilen görsel.")]
        [SerializeField] private Transform visual;

        private void OnCollisionEnter2D(Collision2D collision) => Handle(collision);

        private void OnCollisionStay2D(Collision2D collision) => Handle(collision);

        private void Handle(Collision2D collision)
        {
            if (stun != null && stun.IsStunned) return;
            if (!PlayerRespawner.TryFrom(collision.collider, out PlayerRespawner respawner) || respawner.IsDying) return;
            if (TryStomp(collision)) return;
            respawner.Kill();
        }

        private bool TryStomp(Collision2D collision)
        {
            if (stun == null || stompStunSeconds <= 0f) return false;
            Rigidbody2D rb = collision.rigidbody;
            if (rb == null || !rb.TryGetComponent(out Player2DController player)) return false;
            if (player.Velocity.y > 0.5f) return false; // yükselirken değdi: kafaya basma değil
            if (collision.collider.bounds.min.y < collision.otherCollider.bounds.max.y - stompTolerance) return false;

            stun.Stun(stompStunSeconds);
            player.AddImpulse(new Vector2(0f, stompBounceSpeed - player.Velocity.y));
            Bounds top = collision.otherCollider.bounds;
            if (stompFx != null) stompFx.Play(new Vector3(top.center.x, top.max.y, 0f));
            if (visual != null) visual.DOPunchScale(new Vector3(0.45f, -0.55f, 0f), 0.3f, 6, 0.6f).SetLink(gameObject);
            return true;
        }
    }
}
