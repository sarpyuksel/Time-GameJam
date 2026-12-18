using UnityEngine;

namespace Jam.Office3D.Director
{
    /// <summary>
    /// "HH:MM" metnini 4 haneli 7-segment emissive göstergede gösterir. segments: hane başına a,b,c,d,e,f,g sırasıyla
    /// 7 renderer (toplam 28). Sönük segmentler tamamen kaybolmaz, offColor ile hafif görünür (gerçek LED hissi).
    /// </summary>
    public sealed class SevenSegmentDisplay : MonoBehaviour
    {
        private const int SegmentsPerDigit = 7;
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        // Bit 0 = a ... bit 6 = g
        private static readonly byte[] DigitMasks = { 0x3F, 0x06, 0x5B, 0x4F, 0x66, 0x6D, 0x7D, 0x07, 0x7F, 0x6F };

        [SerializeField] private Renderer[] segments;
        [SerializeField] private Renderer[] colon;
        [SerializeField, ColorUsage(false, true)] private Color onColor = new Color(3f, 0.35f, 0.2f);
        [SerializeField, ColorUsage(false, true)] private Color offColor = new Color(0.08f, 0.01f, 0.01f);

        private MaterialPropertyBlock block;

        private void Awake()
        {
            if (segments == null || segments.Length == 0 || segments.Length % SegmentsPerDigit != 0)
            {
                Debug.LogError($"{name}: segments 7'nin katı olmalı (hane başına a-g)", this);
            }
        }

        public void SetText(string clock)
        {
            if (segments == null) return;
            block ??= new MaterialPropertyBlock();
            int digitCount = segments.Length / SegmentsPerDigit;
            int digitIndex = 0;
            foreach (char c in clock ?? string.Empty)
            {
                if (c < '0' || c > '9' || digitIndex >= digitCount) continue;
                byte mask = DigitMasks[c - '0'];
                for (int s = 0; s < SegmentsPerDigit; s++)
                {
                    Paint(segments[digitIndex * SegmentsPerDigit + s], (mask & (1 << s)) != 0);
                }
                digitIndex++;
            }
            if (colon == null) return;
            bool colonOn = (clock ?? string.Empty).Contains(":");
            foreach (Renderer dot in colon) Paint(dot, colonOn);
        }

        private void Paint(Renderer target, bool on)
        {
            if (target == null) return;
            target.GetPropertyBlock(block);
            block.SetColor(EmissionId, on ? onColor : offColor);
            target.SetPropertyBlock(block);
        }
    }
}
