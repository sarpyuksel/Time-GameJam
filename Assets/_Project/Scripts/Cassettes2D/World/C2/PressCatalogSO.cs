using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>Kaset 2 baskı oyununun bütün içeriği (B-06): mürekkepler, kalıplar, turlar ve siparişler.</summary>
    [CreateAssetMenu(menuName = "Jam/Kaset 2/Baskı Kataloğu", fileName = "PressCatalog")]
    public sealed class PressCatalogSO : ScriptableObject
    {
        [SerializeField] private PressInk[] inks;
        [SerializeField] private PressStencil[] stencils;
        [SerializeField] private PressRound[] rounds;
        [Tooltip("Katman sırasına göre kağıttaki boyut (kağıdın oranı). Alttaki büyük, üstteki küçük.")]
        [SerializeField] private float[] layerScales = { 0.96f, 0.74f, 0.56f, 0.4f, 0.26f };

        public PressInk[] Inks => inks;
        public PressStencil[] Stencils => stencils;
        public PressRound[] Rounds => rounds;

        public float LayerScale(int index) =>
            layerScales == null || layerScales.Length == 0 ? 1f : layerScales[Mathf.Clamp(index, 0, layerScales.Length - 1)];

        public Color InkColor(int index) => index >= 0 && index < inks.Length ? inks[index].Color : Color.magenta;
        public Sprite StencilSprite(int index) => index >= 0 && index < stencils.Length ? stencils[index].Sprite : null;

#if UNITY_EDITOR
        /// <summary>Yalnız editör kurulumu (Jam > Kaset 2) çağırır.</summary>
        public void EditorAssign(PressInk[] newInks, PressStencil[] newStencils, PressRound[] newRounds, float[] newLayerScales)
        {
            layerScales = newLayerScales;
            inks = newInks;
            stencils = newStencils;
            rounds = newRounds;
        }
#endif
    }
}
