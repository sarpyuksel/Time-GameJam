using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Oda 4 sunak kapısı. Tüm fosiller toplanınca kalıcı olarak açılır;
    /// eksik fosille yaklaşılınca OSD uyarısı ve ses verir.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class FossilGate : MonoBehaviour
    {
        [SerializeField] private IntEventSO collected;
        [SerializeField] private FossilTracker tracker;
        [SerializeField] private int requiredCount = 4;
        [SerializeField] private Collider2D blocker;
        [SerializeField] private Transform visual;
        [SerializeField] private SpriteRenderer[] slotSprites;
        [SerializeField] private Color emptySlotColor = new Color(0.14f, 0.12f, 0.11f, 0.85f);
        [SerializeField] private Color filledSlotColor = new Color(0.95f, 0.78f, 0.25f, 1f);
        [SerializeField] private float openOffsetY = 4.5f;
        [SerializeField] private float openSeconds = 1f;
        [SerializeField] private AudioCueSO openSfx;
        [SerializeField] private AudioCueSO deniedSfx;
        [SerializeField] private AudioCueEventSO playSfx;
        [SerializeField] private StringEventSO osdTextRequested;
        [SerializeField] private string deniedFormat = "{0} FOSİL DAHA GEREK";

        private float closedVisualY;
        private int playerLayer;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            playerLayer = LayerMask.NameToLayer("Player2D");

            if (collected == null) Debug.LogError($"{name}: collected atanmamış", this);
            if (tracker == null) Debug.LogError($"{name}: tracker atanmamış", this);
            if (blocker == null) Debug.LogError($"{name}: blocker atanmamış", this);
            if (visual == null) Debug.LogError($"{name}: visual atanmamış", this);
            else closedVisualY = visual.localPosition.y;
            if (playSfx == null) Debug.LogError($"{name}: playSfx atanmamış", this);
            if (osdTextRequested == null) Debug.LogError($"{name}: osdTextRequested atanmamış", this);
        }

        private void OnEnable()
        {
            RefreshSlots();
            if (tracker != null && tracker.Count >= requiredCount)
                ApplyImmediateOpen();
            if (collected != null) collected.Raised += OnFossilCollected;
        }

        private void OnDisable()
        {
            if (collected != null) collected.Raised -= OnFossilCollected;
            if (visual != null) visual.DOKill();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsOpen) return;
            if (other == null || playerLayer < 0 || other.gameObject.layer != playerLayer) return;

            int current = tracker != null ? tracker.Count : 0;
            if (current >= requiredCount)
            {
                OpenGate();
                return;
            }

            int missing = Mathf.Max(1, requiredCount - current);
            if (deniedSfx != null && playSfx != null) playSfx.Raise(deniedSfx);
            if (osdTextRequested != null && !string.IsNullOrEmpty(deniedFormat))
                osdTextRequested.Raise(string.Format(deniedFormat, missing));
        }

        private void OnFossilCollected(int _)
        {
            RefreshSlots();
            if (!IsOpen && tracker != null && tracker.Count >= requiredCount)
                OpenGate();
        }

        private void RefreshSlots()
        {
            if (slotSprites == null) return;
            for (int i = 0; i < slotSprites.Length; i++)
            {
                if (slotSprites[i] == null) continue;
                bool has = tracker != null && tracker.Has(i);
                slotSprites[i].color = has ? filledSlotColor : emptySlotColor;
            }
        }

        private void OpenGate()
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

        private void ApplyImmediateOpen()
        {
            IsOpen = true;
            if (blocker != null) blocker.enabled = false;
            if (visual == null) return;
            visual.DOKill();
            Vector3 pos = visual.localPosition;
            pos.y = closedVisualY + openOffsetY;
            visual.localPosition = pos;
        }
    }
}
