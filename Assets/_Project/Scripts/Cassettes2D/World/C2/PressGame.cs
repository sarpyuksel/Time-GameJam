using System;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kaset 2 "Sanat Atölyesi" akışı (B-06, Paint Press'ten çevrildi). Kurallar PressSession'da; burası zamanlar ve olaylar:
    /// her siparişin süresi işler (biterse sipariş kaçar), yanlış baskı süre keser ve presi kilitler.
    /// Bilet/ipucu görünürlüğü PressHints'te, sesler PressAudio'da. Global zaman değişmez; pause'ta deltaTime 0 olduğu için durur.
    /// </summary>
    public sealed class PressGame : MonoBehaviour
    {
        [SerializeField] private PressCatalogSO catalog;
        [SerializeField] private PressFinale finale;
        [SerializeField] private float introAutoSeconds = 3f, inboundSeconds = 0.45f, outboundSeconds = 1.1f;
        [SerializeField] private float outboundSkipAfter = 0.28f, stampLock = 0.09f;
        [SerializeField] private float jamLock = 0.5f;
        [Tooltip("Yanlış baskı siparişin süresinden bu kadar sn keser (zorluk).")]
        [SerializeField] private float mistakeSeconds = 2f;
        [SerializeField] private float finaleAutoSeconds = 4f; // son resimden sonra kaset kendiliğinden biter → ofis

        private float phaseT, lockT;

        public PressSession Session { get; private set; }
        public PressPhase Phase { get; private set; }
        public float TimeLeft { get; private set; }
        public float TimeLimit => Session.Round.OrderSeconds;
        public PressResult LastResult { get; private set; }
        private bool CanSelect => Phase == PressPhase.Play || Phase == PressPhase.Inbound;

        public event Action Changed;
        public event Action<PressPhase> PhaseChanged;
        public event Action<int> Stamped;
        public event Action<PressLayer> Rejected;
        public event Action<PressNotice> Noticed;
        public event Action<PressResult> Delivered;

        private void Awake()
        {
            if (catalog == null) { Debug.LogError($"{name}: PressCatalogSO atanmamış", this); enabled = false; return; }
            if (finale == null) Debug.LogError($"{name}: PressFinale atanmamış", this);
            Session = new PressSession(catalog);
        }

        private void Start() => StartRound(0);

        private void Update()
        {
            float dt = Time.deltaTime;
            phaseT += dt;
            lockT -= dt;
            if (Phase == PressPhase.Intro && phaseT >= introAutoSeconds) SetPhase(PressPhase.Inbound);
            else if (Phase == PressPhase.Inbound && phaseT >= inboundSeconds) BeginPlay();
            else if (Phase == PressPhase.Outbound && phaseT >= outboundSeconds) Advance();
            else if (Phase == PressPhase.Play) TickOrder(dt);
            else if (Phase == PressPhase.Finale && phaseT >= finaleAutoSeconds && finale != null) finale.Confirm();
        }

        public void SelectInk(int index) { if (CanSelect && Session.SelectInk(index)) Changed?.Invoke(); }
        public void SelectStencil(int index) { if (CanSelect && Session.SelectStencil(index)) Changed?.Invoke(); }

        public void Stamp()
        {
            if (Phase != PressPhase.Play || lockT > 0f) return;
            PressNotice notice = Session.TryStamp(out PressLayer attempted);
            if (notice == PressNotice.None || notice == PressNotice.Ready)
            {
                lockT = stampLock;
                Stamped?.Invoke(Session.Committed.Count - 1);
            }
            else if (notice >= PressNotice.WrongColor && notice <= PressNotice.WrongLayer)
            {
                lockT = jamLock; // pres sıkışır
                TimeLeft = Mathf.Max(0f, TimeLeft - mistakeSeconds);
                Rejected?.Invoke(attempted);
            }
            if (notice != PressNotice.None) Noticed?.Invoke(notice);
            Changed?.Invoke();
        }

        public void Clear()
        {
            if (Phase != PressPhase.Play) return;
            Noticed?.Invoke(Session.Clear() ? PressNotice.Cleared : PressNotice.Empty);
            Changed?.Invoke();
        }

        public void Deliver()
        {
            if (Phase != PressPhase.Play) return;
            if (!Session.IsSheetFull) { Noticed?.Invoke(PressNotice.Empty); return; } // eksik resim teslim edilmez
            Finish(false);
        }

        /// <summary>Boşluk/Enter/tık: kartı geç, giden kağıdı hızlandır, tur sonunda devam et/tekrarla.</summary>
        public void Continue()
        {
            if (Phase == PressPhase.Intro) SetPhase(PressPhase.Inbound);
            else if (Phase == PressPhase.Outbound && phaseT > outboundSkipAfter) Advance();
            else if (Phase == PressPhase.Finale && finale != null) finale.Confirm();
        }

        private void StartRound(int index) { Session.StartRound(index); SetPhase(PressPhase.Intro); }

        private void BeginPlay()
        {
            TimeLeft = TimeLimit;
            SetPhase(PressPhase.Play);
            if (Session.Round.MemorySeconds > 0f) Noticed?.Invoke(PressNotice.Memory);
            else if (Session.OrderIndex == 0) Noticed?.Invoke(PressNotice.FirstLayer);
        }

        private void TickOrder(float dt)
        {
            TimeLeft = Mathf.Max(0f, TimeLeft - dt);
            if (TimeLeft > 0f) return;
            Noticed?.Invoke(PressNotice.TimeUp);
            Finish(true);
        }

        private void Finish(bool late)
        {
            LastResult = Session.Deliver(TimeLeft, TimeLimit, late);
            SetPhase(PressPhase.Outbound);
            Delivered?.Invoke(LastResult);
        }

        private void Advance()
        {
            if (LastResult.Late) Session.RetryOrder();
            else if (!Session.NextOrder())
            {
                if (Session.IsLastRound) { SetPhase(PressPhase.Finale); return; }
                StartRound(Session.RoundIndex + 1);
                return;
            }
            SetPhase(PressPhase.Inbound);
        }

        private void SetPhase(PressPhase phase)
        {
            Phase = phase;
            phaseT = 0f;
            PhaseChanged?.Invoke(phase);
            Changed?.Invoke();
        }
    }
}
