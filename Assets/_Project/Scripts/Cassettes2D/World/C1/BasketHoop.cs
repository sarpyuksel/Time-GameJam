using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;
using UnityEngine.Events;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Pota (B-05). Çember içi trigger: top yukarıdan aşağı (linearVelocity.y &lt; 0) geçince BİR KEZ onScored + file sallanır.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class BasketHoop : MonoBehaviour
    {
        [SerializeField] private UnityEvent onScored;
        [Tooltip("Opsiyonel: sallanacak file görseli.")]
        [SerializeField] private Transform net;
        [SerializeField] private AudioCueSO swishSfx;
        [SerializeField] private AudioCueEventSO playSfx;
        [Tooltip("Opsiyonel: sayı olunca efekt.")]
        [SerializeField] private FxBurst scoreFx;

        public bool HasScored { get; private set; }

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (HasScored) return;
            Rigidbody2D rb = other.attachedRigidbody;
            if (rb == null || !rb.TryGetComponent(out Ball ball) || ball.IsFrozen || ball.IsReturning) return;
            if (rb.linearVelocity.y >= 0f) return; // alttan girmek sayılmaz

            HasScored = true;
            if (net != null) net.DOShakeScale(0.5f, new Vector3(0.15f, 0.3f, 0f), 10, 0f).SetLink(gameObject);
            if (swishSfx != null && playSfx != null) playSfx.Raise(swishSfx);
            if (scoreFx != null) scoreFx.Play(transform.position);
            onScored?.Invoke();
        }
    }
}
