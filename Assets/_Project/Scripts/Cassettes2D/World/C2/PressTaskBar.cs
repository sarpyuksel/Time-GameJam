using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Üst görev bandı (B-06): kasetteki tüm resimler (5) sırayla birer küçük kağıt; biten resim boyanmış hâliyle görünür,
    /// sıradaki vurgulanır, ilerleme çubuğu dolar. slotLayers düz dizidir: slot i'nin katmanları [i*layersPerSlot ...].
    /// </summary>
    public sealed class PressTaskBar : MonoBehaviour
    {
        [SerializeField] private PressGame game;
        [SerializeField] private PressTextsSO texts;
        [SerializeField] private CanvasGroup[] slots;
        [SerializeField] private Image[] slotFrames;
        [SerializeField] private Image[] slotLayers;
        [SerializeField] private TMP_Text[] slotLabels;
        [SerializeField] private Image fill;
        [SerializeField] private TMP_Text counter;
        [SerializeField] private int layersPerSlot = 5;
        [SerializeField] private float fillDuration = 0.5f;
        [SerializeField, Range(0f, 1f)] private float todoAlpha = 0.4f;
        [SerializeField] private Color doneFrame = new Color(0.451f, 0.294f, 0.2f);
        [SerializeField] private Color currentFrame = new Color(0.886f, 0.706f, 0.227f);

        private readonly Image[] scratch = new Image[8];
        private int shownDone = -1;

        private void Awake()
        {
            if (game == null || texts == null || slots == null || slotLayers == null) Debug.LogError($"{name}: game / texts / slot'lar atanmamış", this);
        }

        private void OnEnable()
        {
            if (game != null) game.Changed += Refresh;
        }

        private void OnDisable()
        {
            if (game != null) game.Changed -= Refresh;
        }

        private void Refresh()
        {
            PressSession s = game.Session;
            if (s == null) return;
            PressRound[] rounds = s.Catalog.Rounds;
            int total = 0, current = 0;
            for (int r = 0; r < rounds.Length; r++)
            {
                if (r < s.RoundIndex) current += rounds[r].Orders.Length;
                total += rounds[r].Orders.Length;
            }
            current += s.OrderIndex;
            bool justDone = game.Phase == PressPhase.Finale || (game.Phase == PressPhase.Outbound && !game.LastResult.Late);
            int done = current + (justDone ? 1 : 0);

            int index = 0;
            for (int r = 0; r < rounds.Length; r++)
            for (int o = 0; o < rounds[r].Orders.Length; o++, index++)
                PaintSlot(index, rounds[r], rounds[r].Orders[o], s.Catalog, index < done, index == current && !justDone);
            for (int i = index; i < slots.Length; i++) if (slots[i] != null) slots[i].gameObject.SetActive(false);

            if (counter != null) counter.text = string.Format(texts.TaskCounterFormat, Mathf.Min(done, total), total);
            if (fill == null || done == shownDone) return;
            float target = total > 0 ? (float)done / total : 0f;
            fill.DOKill();
            if (shownDone < 0) fill.fillAmount = target;
            else fill.DOFillAmount(target, fillDuration).SetEase(Ease.OutCubic).SetLink(fill.gameObject);
            if (shownDone >= 0 && done > shownDone && done - 1 < slots.Length && slots[done - 1] != null)
                slots[done - 1].transform.DOPunchScale(Vector3.one * 0.25f, 0.4f, 6, 0.5f).SetLink(slots[done - 1].gameObject);
            shownDone = done;
        }

        private void PaintSlot(int index, PressRound round, PressOrder order, PressCatalogSO catalog, bool isDone, bool isCurrent)
        {
            if (index >= slots.Length || slots[index] == null) return;
            slots[index].gameObject.SetActive(true);
            slots[index].alpha = isDone || isCurrent ? 1f : todoAlpha;
            if (slotFrames != null && index < slotFrames.Length && slotFrames[index] != null)
                slotFrames[index].color = isCurrent ? currentFrame : doneFrame;
            if (slotLabels != null && index < slotLabels.Length && slotLabels[index] != null) slotLabels[index].text = round.Title;

            int count = Mathf.Min(layersPerSlot, scratch.Length);
            for (int i = 0; i < count; i++)
            {
                int flat = index * layersPerSlot + i;
                scratch[i] = flat < slotLayers.Length ? slotLayers[flat] : null;
            }
            for (int i = count; i < scratch.Length; i++) scratch[i] = null;
            PressPaint.Stack(scratch, catalog, order.Layers, isDone ? order.Layers.Length : 0);
        }
    }
}
