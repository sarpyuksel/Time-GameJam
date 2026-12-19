using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;
using UnityEngine.Events;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Basınç plakası: üstüne bir top değince basılır (bir kez; oda reset'ine kadar basılı kalır) ve onPressed'i çağırır
    /// (ör. SlidingDoor.Open). Geri uçan top saymaz. Trigger collider bu objede olmalı.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class PressurePlate : MonoBehaviour, IRoomResettable
    {
        [Tooltip("Basılınca aşağı inen ve renk değiştiren görsel.")]
        [SerializeField] private SpriteRenderer plateVisual;
        [SerializeField] private Color idleColor = new Color(1f, 0.8f, 0.2f);
        [SerializeField] private Color pressedColor = new Color(0.4f, 1f, 0.5f);
        [SerializeField] private float pressDepth = 0.12f;
        [SerializeField] private AudioCueSO pressSfx;
        [SerializeField] private AudioCueEventSO playSfx;
        [SerializeField] private UnityEvent onPressed;
        [Tooltip("Opsiyonel: basılınca kıvılcım + halka.")]
        [SerializeField] private FxBurst pressFx;

        private Vector3 visualStart;

        public bool IsPressed { get; private set; }

        private void Awake()
        {
            if (plateVisual == null) Debug.LogError($"{name}: plateVisual atanmamış", this);
            else visualStart = plateVisual.transform.localPosition;
            if (!TryGetComponent(out Collider2D col) || !col.isTrigger) Debug.LogError($"{name}: trigger Collider2D yok", this);
            ApplyVisual();
        }

        private void OnTriggerEnter2D(Collider2D other) => TryPress(other);

        private void OnTriggerStay2D(Collider2D other) => TryPress(other);

        private void TryPress(Collider2D other)
        {
            if (IsPressed) return;
            Rigidbody2D rb = other.attachedRigidbody;
            if (rb == null || !rb.TryGetComponent(out Ball ball) || ball.IsReturning) return;

            IsPressed = true;
            ApplyVisual();
            if (pressSfx != null && playSfx != null) playSfx.Raise(pressSfx);
            if (pressFx != null) pressFx.Play(transform.position);
            onPressed?.Invoke();
        }

        public void ResetRoom()
        {
            IsPressed = false;
            ApplyVisual();
        }

        private void ApplyVisual()
        {
            if (plateVisual == null) return;
            plateVisual.color = IsPressed ? pressedColor : idleColor;
            plateVisual.transform.localPosition = visualStart + (IsPressed ? Vector3.down * pressDepth : Vector3.zero);
        }
    }
}
