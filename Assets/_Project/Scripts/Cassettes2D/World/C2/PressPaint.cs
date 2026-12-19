using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Jam.Cassettes2D
{
    /// <summary>Katmanları UI Image'larına boyar (B-06): sprite = kalıp, renk = mürekkep, ölçek = katman sırası.</summary>
    public static class PressPaint
    {
        public static void Layer(Image slot, PressCatalogSO catalog, PressLayer layer, int index)
        {
            if (slot == null) return;
            slot.sprite = catalog.StencilSprite(layer.Stencil);
            slot.color = catalog.InkColor(layer.Ink);
            float s = catalog.LayerScale(index);
            slot.rectTransform.localScale = new Vector3(s, s, 1f);
            slot.gameObject.SetActive(true);
        }

        /// <summary>İlk count katmanı boyar, kalan slotları gizler.</summary>
        public static void Stack(Image[] slots, PressCatalogSO catalog, IReadOnlyList<PressLayer> layers, int count)
        {
            if (slots == null) return;
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] == null) continue;
                if (i < count && i < layers.Count) Layer(slots[i], catalog, layers[i], i);
                else slots[i].gameObject.SetActive(false);
            }
        }
    }
}
