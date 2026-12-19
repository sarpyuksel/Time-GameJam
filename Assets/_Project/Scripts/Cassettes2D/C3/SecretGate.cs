using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Gizli geçit (K3 Oda 2). Çağ köklerinin dışında durur; açılınca iki çağda da açık kalır.
    /// </summary>
    public sealed class SecretGate : MonoBehaviour
    {
        [SerializeField] private Collider2D blocker;
        [SerializeField] private Transform visual;
        [SerializeField] private float openOffsetY = 3f;
        [SerializeField] private float openSeconds = 0.8f;
        [SerializeField] private AudioCueSO openSfx;
        [SerializeField] private AudioCueEventSO playSfx;
        [SerializeField] private bool startOpen;

        private float closedVisualY;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            if (blocker == null) Debug.LogError($"{name}: blocker atanmamış", this);
            if (visual == null) Debug.LogError($"{name}: visual atanmamış", this);
            else closedVisualY = visual.localPosition.y;
            if (playSfx == null) Debug.LogError($"{name}: playSfx atanmamış", this);

            ApplyImmediate(startOpen);
        }

        private void OnDisable()
        {
            if (visual != null) visual.DOKill();
        }

        public void Open()
        {
            if (IsOpen) return;
            IsOpen = true;
            if (blocker != null) blocker.enabled = false;
            if (openSfx != null && playSfx != null) playSfx.Raise(openSfx);
            if (visual != null)
            {
                visual.DOKill();
                visual.DOLocalMoveY(closedVisualY + openOffsetY, openSeconds)
                    .SetEase(Ease.OutCubic)
                    .SetLink(visual.gameObject);
            }
        }

        public void ResetGate()
        {
            ApplyImmediate(startOpen);
        }

        private void ApplyImmediate(bool open)
        {
            IsOpen = open;
            if (blocker != null) blocker.enabled = !open;
            if (visual == null) return;
            visual.DOKill();
            Vector3 pos = visual.localPosition;
            pos.y = open ? closedVisualY + openOffsetY : closedVisualY;
            visual.localPosition = pos;
        }
    }
}
