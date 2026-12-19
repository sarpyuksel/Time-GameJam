using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kayan kapı: Open() ile openOffset kadar kayar (genelde yukarı, duvarın içine). Oda reset'inde kapanır.
    /// Collider hareket ettiği için objede Kinematic Rigidbody2D olmalı.
    /// </summary>
    public sealed class SlidingDoor : MonoBehaviour, IRoomResettable
    {
        [SerializeField] private Vector2 openOffset = new Vector2(0f, 3f);
        [SerializeField] private float duration = 0.6f;
        [SerializeField] private AudioCueSO openSfx;
        [SerializeField] private AudioCueEventSO playSfx;
        [Tooltip("Opsiyonel: açılırken kapının dibinde toz + sarsıntı.")]
        [SerializeField] private FxBurst openFx;

        private Vector3 closedPosition;
        private Tween move;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            closedPosition = transform.localPosition;
            if (!TryGetComponent(out Rigidbody2D body) || body.bodyType != RigidbodyType2D.Kinematic)
                Debug.LogError($"{name}: Kinematic Rigidbody2D yok (hareketli collider)", this);
        }

        private void OnDisable() => move?.Kill();

        public void Open()
        {
            if (IsOpen) return;
            IsOpen = true;
            move?.Kill();
            move = transform.DOLocalMove(closedPosition + (Vector3)openOffset, duration).SetEase(Ease.OutCubic).SetLink(gameObject);
            if (openSfx != null && playSfx != null) playSfx.Raise(openSfx);
            if (openFx != null && TryGetComponent(out Collider2D col)) openFx.Play(new Vector3(col.bounds.center.x, col.bounds.min.y, 0f));
        }

        public void ResetRoom()
        {
            move?.Kill();
            IsOpen = false;
            transform.localPosition = closedPosition;
        }
    }
}
