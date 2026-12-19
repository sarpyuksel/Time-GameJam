using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Savunmacı (B-05). Yerinde durur, kollar açık. Önünden (facing yönünde ±frontAngle) gelen top bloklanır ve geri seker;
    /// üstten ya da arkadan gelen top onu stunSeconds sersemletir. Rigidbody2D Kinematic önerilir.
    /// </summary>
    public sealed class Defender : MonoBehaviour
    {
        [Tooltip("-1 = sola bakar, +1 = sağa bakar.")]
        [SerializeField] private int facing = -1;
        [SerializeField] private Stunnable stun;
        [SerializeField] private float stunSeconds = 3f;
        [SerializeField] private float frontAngle = 60f;
        [Tooltip("Bloklanan topa eklenen geri itme hızı.")]
        [SerializeField] private float blockKick = 4f;
        [SerializeField] private Transform visual;
        [SerializeField] private AudioCueSO blockSfx;
        [SerializeField] private AudioCueSO stunSfx;
        [SerializeField] private AudioCueEventSO playSfx;

        private void Awake()
        {
            if (stun == null) Debug.LogError($"{name}: Stunnable atanmamış", this);
            if (playSfx == null) Debug.LogError($"{name}: EVT_PlaySfx atanmamış", this);
            if (visual != null)
            {
                Vector3 s = visual.localScale;
                s.x = Mathf.Abs(s.x) * Facing;
                visual.localScale = s;
            }
        }

        private int Facing => facing < 0 ? -1 : 1;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (stun == null || stun.IsStunned) return;
            Rigidbody2D rb = collision.rigidbody;
            if (rb == null || !rb.TryGetComponent(out Ball ball)) return;

            Vector2 toBall = rb.position - (Vector2)transform.position;
            bool fromFront = Vector2.Angle(new Vector2(Facing, 0f), toBall) <= frontAngle;

            if (fromFront) Block(ball);
            else
            {
                stun.Stun(stunSeconds);
                Play(stunSfx);
            }
        }

        private void Block(Ball ball)
        {
            if (!ball.IsFrozen) ball.Body.linearVelocity += new Vector2(Facing * blockKick, blockKick * 0.5f);
            Play(blockSfx);
            if (visual != null)
            {
                visual.DOKill(true);
                visual.DOPunchScale(new Vector3(0.2f, -0.1f, 0f), 0.2f, 6, 0.5f).SetLink(gameObject);
            }
        }

        private void Play(AudioCueSO cue)
        {
            if (cue != null && playSfx != null) playSfx.Raise(cue);
        }
    }
}
