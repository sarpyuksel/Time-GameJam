using System;
using DG.Tweening;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Ortak sersemleme (B-05). Sersemken: başında yıldız/saat, görsel sallanır, gövde collider'ı trigger olur
    /// (oyuncu içinden geçer), öldürücü temas kapalıdır. Oyuncu içindeyken ayılmaz (içinde sıkışıp ölmesin).
    /// IRoomResettable: başlangıç konumu ve durumu geri gelir.
    /// </summary>
    public sealed class Stunnable : MonoBehaviour, IRoomResettable
    {
        [SerializeField] private Collider2D bodyCollider;
        [SerializeField] private Transform visual;
        [Tooltip("Opsiyonel: sersemken açılan yıldız/saat objesi.")]
        [SerializeField] private GameObject stunIndicator;
        [SerializeField] private float wobbleAngle = 12f;
        [SerializeField] private float wobblePeriod = 0.18f;
        [Tooltip("Ayılırken bu layer'larla çakışıyorsa ayılma ertelenir (Player2D).")]
        [SerializeField] private LayerMask blockRecoverMask;
        [SerializeField] private float recoverRetryDelay = 0.15f;

        private readonly Collider2D[] overlapHits = new Collider2D[2];
        private Rigidbody2D body;
        private Vector3 startPosition;
        private float stunEndTime;
        private Tween wobble;

        public bool IsStunned { get; private set; }

        /// <summary>true = sersemledi, false = ayıldı.</summary>
        public event Action<bool> StunChanged;

        /// <summary>Oda reset'inde (aynı objedeki Runner gibi bileşenler durumlarını sıfırlasın diye).</summary>
        public event Action WasReset;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            startPosition = transform.position;
            if (bodyCollider == null) Debug.LogError($"{name}: bodyCollider atanmamış", this);
            if (visual == null) Debug.LogError($"{name}: visual atanmamış", this);
            if (stunIndicator != null) stunIndicator.SetActive(false);
        }

        private void OnDisable()
        {
            wobble?.Kill();
            CancelInvoke();
        }

        public void Stun(float seconds)
        {
            stunEndTime = Mathf.Max(stunEndTime, Time.time + seconds);
            CancelInvoke(nameof(TryRecover));
            Invoke(nameof(TryRecover), stunEndTime - Time.time);
            if (IsStunned) return;

            SetStunned(true);
        }

        public void ResetRoom()
        {
            CancelInvoke();
            if (IsStunned) SetStunned(false);
            stunEndTime = 0f;

            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
                body.position = startPosition;
            }
            transform.position = startPosition;
            WasReset?.Invoke();
        }

        private void TryRecover()
        {
            if (!IsStunned) return;
            if (bodyCollider != null && OverlapsBlocker())
            {
                Invoke(nameof(TryRecover), recoverRetryDelay);
                return;
            }
            SetStunned(false);
        }

        private bool OverlapsBlocker()
        {
            var filter = new ContactFilter2D { useTriggers = false, useLayerMask = true, layerMask = blockRecoverMask };
            return bodyCollider.Overlap(filter, overlapHits) > 0;
        }

        private void SetStunned(bool stunned)
        {
            IsStunned = stunned;
            if (bodyCollider != null) bodyCollider.isTrigger = stunned;
            if (stunIndicator != null) stunIndicator.SetActive(stunned);

            wobble?.Kill();
            if (visual != null)
            {
                visual.localRotation = Quaternion.identity;
                if (stunned)
                {
                    visual.localRotation = Quaternion.Euler(0f, 0f, -wobbleAngle);
                    wobble = visual.DOLocalRotate(new Vector3(0f, 0f, wobbleAngle), wobblePeriod)
                        .SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(gameObject);
                }
            }
            StunChanged?.Invoke(stunned);
        }
    }
}
