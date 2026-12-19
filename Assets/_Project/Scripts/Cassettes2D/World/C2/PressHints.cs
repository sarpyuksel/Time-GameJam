using System;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Sanat atölyesinde bilet ve ipucu görünürlüğü (B-06). Bilet her resimde aşamanın memorySeconds'ı (5 sn) sonra kapanır,
    /// oyuncu resmi aklında tutar; yanlış baskıdan sonra peekSeconds kadar açılır. Kağıttaki silik "sıradaki katman" ipucu
    /// yalnız bilet açıkken görünür (ilk resimde ya da yanlış baskıdan sonra). Değişince Changed.
    /// </summary>
    public sealed class PressHints : MonoBehaviour
    {
        [SerializeField] private PressGame game;
        [SerializeField] private float peekSeconds = 1.5f;
        [SerializeField] private float ghostSeconds = 1.8f;

        private float orderT, peekT, ghostT;

        public bool TicketVisible { get; private set; } = true;
        public bool GhostVisible { get; private set; }

        public event Action Changed;

        private void Awake()
        {
            if (game == null) Debug.LogError($"{name}: PressGame atanmamış", this);
        }

        private void OnEnable()
        {
            if (game == null) return;
            game.PhaseChanged += OnPhase;
            game.Rejected += OnRejected;
            game.Stamped += OnStamped;
        }

        private void OnDisable()
        {
            if (game == null) return;
            game.PhaseChanged -= OnPhase;
            game.Rejected -= OnRejected;
            game.Stamped -= OnStamped;
        }

        private void Update()
        {
            if (game == null || game.Session == null) return;
            float dt = Time.deltaTime;
            orderT += dt;
            peekT -= dt;
            ghostT -= dt;
            Refresh();
        }

        private void OnPhase(PressPhase phase)
        {
            if (phase == PressPhase.Play) orderT = 0f;
            Refresh();
        }

        private void OnRejected(PressLayer _)
        {
            peekT = peekSeconds;
            ghostT = ghostSeconds;
            Refresh();
        }

        private void OnStamped(int _)
        {
            ghostT = 0f;
            Refresh();
        }

        private void Refresh()
        {
            PressSession s = game.Session;
            float memory = s.Round.MemorySeconds;
            bool ticket = memory <= 0f || game.Phase != PressPhase.Play || orderT < memory || peekT > 0f;
            bool firstOrder = s.RoundIndex == 0 && s.OrderIndex == 0;
            bool ghost = ticket && game.Phase == PressPhase.Play && s.HasNext && (s.Round.GhostEveryOrder || firstOrder || ghostT > 0f);
            if (ticket == TicketVisible && ghost == GhostVisible) return;
            TicketVisible = ticket;
            GhostVisible = ghost;
            Changed?.Invoke();
        }
    }
}
