using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;
using UnityEngine.Events;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Basınç plakası (K3 Oda 2). PushableBlock (veya blockOnly=false ise Player2D) basınca tetiklenir.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class PressurePlate : MonoBehaviour
    {
        [SerializeField] private bool blockOnly = true;
        [SerializeField] private bool latch = true;
        [SerializeField] private Transform visual;
        [SerializeField] private float pressDepth = 0.12f;
        [SerializeField] private float pressDuration = 0.12f;
        [SerializeField] private AudioCueSO pressSfx;
        [SerializeField] private AudioCueEventSO playSfx;
        [SerializeField] private UnityEvent onPressed;
        [SerializeField] private UnityEvent onReleased;

        private int contactCount;
        private float restVisualY;
        private int playerLayer;

        public bool IsPressed { get; private set; }
#if UNITY_EDITOR
        public UnityEvent EditorOnPressed => onPressed ??= new UnityEvent();
#endif

        private void Awake()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
            playerLayer = LayerMask.NameToLayer("Player2D");

            if (visual == null) Debug.LogError($"{name}: visual atanmamış", this);
            else restVisualY = visual.localPosition.y;
            if (playSfx == null) Debug.LogError($"{name}: playSfx atanmamış", this);
        }

        private void OnDisable()
        {
            if (visual != null) visual.DOKill();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsValidPresser(other)) return;
            contactCount++;
            if (IsPressed) return;

            IsPressed = true;
            if (visual != null)
            {
                visual.DOKill();
                visual.DOLocalMoveY(restVisualY - pressDepth, pressDuration).SetLink(visual.gameObject);
            }
            if (pressSfx != null && playSfx != null) playSfx.Raise(pressSfx);
            onPressed?.Invoke();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsValidPresser(other)) return;
            contactCount = Mathf.Max(0, contactCount - 1);
            if (contactCount > 0 || !IsPressed || latch) return;

            IsPressed = false;
            if (visual != null)
            {
                visual.DOKill();
                visual.DOLocalMoveY(restVisualY, pressDuration).SetLink(visual.gameObject);
            }
            onReleased?.Invoke();
        }

        public void ResetPlate()
        {
            contactCount = 0;
            IsPressed = false;
            if (visual == null) return;
            visual.DOKill();
            Vector3 pos = visual.localPosition;
            pos.y = restVisualY;
            visual.localPosition = pos;
        }

        private bool IsValidPresser(Collider2D other)
        {
            if (other == null) return false;
            Rigidbody2D rb = other.attachedRigidbody;
            if (rb != null && rb.TryGetComponent<PushableBlock>(out _)) return true;
            return !blockOnly && playerLayer >= 0 && other.gameObject.layer == playerLayer;
        }
    }
}
