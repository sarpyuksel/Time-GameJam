using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Jam.Shell
{
    /// <summary>
    /// SMS balonlarını kabın içinde tutar: ekler (büyüyerek belirir), en eskiyi atar, temizler.
    /// Balon prefab'ı: satır → balon gövdesi (pivot köşede) → TMP_Text (+ LayoutElement ile en fazla genişlik).
    /// </summary>
    internal sealed class SmsBubbleStack
    {
        private readonly List<GameObject> bubbles = new List<GameObject>();
        private readonly RectTransform container;
        private readonly float maxWidth;
        private readonly int maxCount;

        public SmsBubbleStack(RectTransform container, float maxWidth, int maxCount)
        {
            this.container = container;
            this.maxWidth = maxWidth;
            this.maxCount = Mathf.Max(1, maxCount);
        }

        public void Add(GameObject prefab, string text)
        {
            if (prefab == null || container == null) return;
            GameObject bubble = Object.Instantiate(prefab, container);
            bubbles.Add(bubble);

            TMP_Text label = bubble.GetComponentInChildren<TMP_Text>();
            if (label != null)
            {
                label.text = text ?? string.Empty;
                if (label.TryGetComponent(out LayoutElement layout))
                    layout.preferredWidth = Mathf.Min(label.GetPreferredValues(label.text).x, maxWidth);
                Transform shape = label.transform.parent;
                shape.localScale = Vector3.zero;
                shape.DOScale(1f, 0.15f).SetEase(Ease.OutBack).SetLink(bubble);
            }

            while (bubbles.Count > maxCount)
            {
                Object.Destroy(bubbles[0]);
                bubbles.RemoveAt(0);
            }
        }

        public void Clear()
        {
            foreach (GameObject bubble in bubbles)
                if (bubble != null) Object.Destroy(bubble);
            bubbles.Clear();
        }
    }
}
