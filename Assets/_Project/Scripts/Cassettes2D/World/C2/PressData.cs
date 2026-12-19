using System;
using UnityEngine;

namespace Jam.Cassettes2D
{
    // Kaset 2 "Sanat Atölyesi" verileri (B-06). Editör kurulumu doldurur; metinler Inspector'dan düzenlenir.

    [Serializable]
    public sealed class PressInk
    {
        [SerializeField] private string displayName;
        [SerializeField] private Color color = Color.white;

        public PressInk() { }
        public PressInk(string displayName, Color color) { this.displayName = displayName; this.color = color; }

        public string DisplayName => displayName;
        public Color Color => color;
    }

    [Serializable]
    public sealed class PressStencil
    {
        [SerializeField] private string displayName;
        [SerializeField] private Sprite sprite;

        public PressStencil() { }
        public PressStencil(string displayName, Sprite sprite) { this.displayName = displayName; this.sprite = sprite; }

        public string DisplayName => displayName;
        public Sprite Sprite => sprite;
    }

    /// <summary>Bir katman: hangi kalıp (stencil index) hangi mürekkeple (ink index).</summary>
    [Serializable]
    public struct PressLayer
    {
        [SerializeField] private int stencil;
        [SerializeField] private int ink;

        public PressLayer(int stencil, int ink) { this.stencil = stencil; this.ink = ink; }

        public int Stencil => stencil;
        public int Ink => ink;
        public bool Matches(PressLayer other) => stencil == other.stencil && ink == other.ink;
    }

    [Serializable]
    public sealed class PressOrder
    {
        [SerializeField] private string displayName;
        [SerializeField] private PressLayer[] layers;

        public PressOrder() { }
        public PressOrder(string displayName, PressLayer[] layers) { this.displayName = displayName; this.layers = layers; }

        public string DisplayName => displayName;
        public PressLayer[] Layers => layers;
    }

    /// <summary>Bir tur: kaç mürekkep/kalıp açık, sipariş süresi, ezber süresi, geçmek için kaç doğru teslim.</summary>
    [Serializable]
    public sealed class PressRound
    {
        [SerializeField] private string title;
        [SerializeField] private string subtitle;
        [SerializeField] private int inkCount = 4;
        [SerializeField] private int stencilCount = 4;
        [Tooltip("Her siparişin süresi (sn). Süre biterse sipariş kaçar.")]
        [SerializeField] private float orderSeconds = 20f;
        [Tooltip("0 = bilet hep açık. >0 = bilet bu kadar sn görünür, sonra kapanır (ezber turu).")]
        [SerializeField] private float memorySeconds;
        [Tooltip("Turu geçmek için gereken doğru teslim sayısı; yetmezse tur baştan.")]
        [SerializeField] private int passCount = 3;
        [Tooltip("Kağıtta sıradaki katmanın silik ipucu her siparişte görünsün mü (yalnız ilk siparişte hep görünür).")]
        [SerializeField] private bool ghostEveryOrder;
        [SerializeField] private PressOrder[] orders;

        public PressRound() { }
        public PressRound(string title, string subtitle, int inkCount, int stencilCount, float orderSeconds,
            float memorySeconds, int passCount, bool ghostEveryOrder, PressOrder[] orders)
        {
            this.title = title;
            this.subtitle = subtitle;
            this.inkCount = inkCount;
            this.stencilCount = stencilCount;
            this.orderSeconds = orderSeconds;
            this.memorySeconds = memorySeconds;
            this.passCount = passCount;
            this.ghostEveryOrder = ghostEveryOrder;
            this.orders = orders;
        }

        public string Title => title;
        public string Subtitle => subtitle;
        public int InkCount => inkCount;
        public int StencilCount => stencilCount;
        public float OrderSeconds => orderSeconds;
        public float MemorySeconds => memorySeconds;
        public int PassCount => passCount;
        public bool GhostEveryOrder => ghostEveryOrder;
        public PressOrder[] Orders => orders;
    }
}
