using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Oyun içi dünya uzayında (UIWorld) pikselle hizalı 4 yuvalı fosil çubuğu.
    /// Boş yuva koyu gölge; fosil uçup gelince renkli hale döner.
    /// </summary>
    public sealed class FossilBarHud : MonoBehaviour
    {
        [SerializeField] private IntEventSO collected;
        [SerializeField] private FossilTracker tracker;
        [SerializeField] private Transform anchor;
        [SerializeField] private Vector2 slotSpacing = new Vector2(1.25f, 0f);
        [SerializeField] private SpriteRenderer[] slots;
        [SerializeField] private Sprite[] fossilSprites;
        [SerializeField] private Color silhouetteColor = new Color(0f, 0f, 0f, 0.65f);
        [SerializeField] private Color foundColor = Color.white;
        [SerializeField] private Color[] slotFoundColors;
        [SerializeField] private float flySeconds = 0.6f;
        [SerializeField] private float punchScale = 0.35f;
        [SerializeField] private float punchDuration = 0.25f;
        [SerializeField] private float pixelsPerUnit = 16f;
        [SerializeField] private string uiSortingLayer = "UIWorld";
        [SerializeField] private AudioCueSO arriveSfx;
        [SerializeField] private AudioCueEventSO playSfx;

        private bool[] flyingSlots;

        private void Awake()
        {
            if (collected == null) Debug.LogError($"{name}: collected atanmamış", this);
            if (tracker == null) Debug.LogError($"{name}: tracker atanmamış", this);
            if (anchor == null) Debug.LogError($"{name}: anchor atanmamış", this);
            if (slots == null || slots.Length == 0) Debug.LogError($"{name}: slots atanmamış", this);
            if (playSfx == null) Debug.LogError($"{name}: playSfx atanmamış", this);

            flyingSlots = new bool[slots != null ? slots.Length : 0];
            SnapLayout();
        }

        private void OnEnable()
        {
            SnapLayout();
            SyncAllSlots();
            if (collected != null) collected.Raised += OnFossilCollected;
        }

        private void OnDisable()
        {
            if (collected != null) collected.Raised -= OnFossilCollected;
            if (slots == null) return;
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null) slots[i].transform.DOKill();
                if (flyingSlots != null && i < flyingSlots.Length) flyingSlots[i] = false;
            }
        }

        public void ReserveFly(int index)
        {
            if (flyingSlots != null && index >= 0 && index < flyingSlots.Length) flyingSlots[index] = true;
        }

        public void Fly(int index, SpriteRenderer from)
        {
            if (slots == null || index < 0 || index >= slots.Length || slots[index] == null || anchor == null || from == null)
            {
                FillSlot(index, true);
                if (from != null) from.gameObject.SetActive(false);
                return;
            }

            SpriteRenderer slot = slots[index];
            Transform flyTf = from.transform;
            flyTf.SetParent(anchor, true);
            from.sortingLayerName = uiSortingLayer;
            from.sortingOrder = slot.sortingOrder + 5;

            Sequence seq = DOTween.Sequence().SetLink(flyTf.gameObject);
            seq.Append(flyTf.DOLocalMove(slot.transform.localPosition, flySeconds).SetEase(Ease.InOutCubic));
            seq.Join(flyTf.DOScale(slot.transform.localScale, flySeconds).SetEase(Ease.InOutCubic));
            seq.OnComplete(() =>
            {
                flyTf.gameObject.SetActive(false);
                if (flyingSlots != null && index < flyingSlots.Length) flyingSlots[index] = false;
                FillSlot(index, true);
            });
        }

        private void OnFossilCollected(int index)
        {
            if (flyingSlots != null && index >= 0 && index < flyingSlots.Length && flyingSlots[index]) return;
            FillSlot(index, true);
        }

        private void SyncAllSlots()
        {
            if (slots == null) return;
            for (int i = 0; i < slots.Length; i++)
            {
                SpriteRenderer sr = slots[i];
                if (sr == null) continue;
                if (fossilSprites != null && i < fossilSprites.Length && fossilSprites[i] != null)
                    sr.sprite = fossilSprites[i];
                bool isFound = tracker != null && tracker.Has(i) && (flyingSlots == null || !flyingSlots[i]);
                sr.color = isFound ? ResolveFoundColor(i) : silhouetteColor;
            }
        }

        private void FillSlot(int index, bool animate)
        {
            if (slots == null || index < 0 || index >= slots.Length || slots[index] == null) return;
            SpriteRenderer sr = slots[index];
            sr.color = ResolveFoundColor(index);
            if (!animate) return;
            sr.transform.DOKill();
            sr.transform.DOPunchScale(Vector3.one * punchScale, punchDuration, 1, 0.5f).SetLink(sr.gameObject);
            if (arriveSfx != null && playSfx != null) playSfx.Raise(arriveSfx);
        }

        private Color ResolveFoundColor(int index) =>
            slotFoundColors != null && index >= 0 && index < slotFoundColors.Length ? slotFoundColors[index] : foundColor;

        private void SnapLayout()
        {
            if (anchor == null || pixelsPerUnit <= 0f) return;
            anchor.localPosition = Snap(anchor.localPosition);
            if (slots == null) return;
            for (int i = 0; i < slots.Length; i++)
                if (slots[i] != null)
                    slots[i].transform.localPosition = Snap(new Vector3(slotSpacing.x * i, slotSpacing.y * i, 0f));
        }

        private Vector3 Snap(Vector3 v) =>
            new(Mathf.Round(v.x * pixelsPerUnit) / pixelsPerUnit, Mathf.Round(v.y * pixelsPerUnit) / pixelsPerUnit, v.z);
    }
}
