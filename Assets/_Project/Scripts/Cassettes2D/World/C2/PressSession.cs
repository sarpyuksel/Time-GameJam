using System.Collections.Generic;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Baskı oyununun saf kural durumu (B-06; MonoBehaviour değil, zamanlamayı PressGame yapar).
    /// Tur/sipariş, seçili mürekkep+kalıp, basılan katmanlar, puan ve tur başarısı burada tutulur.
    /// </summary>
    public sealed class PressSession
    {
        private readonly PressCatalogSO catalog;
        private readonly List<PressLayer> committed = new List<PressLayer>();
        private int streak;

        public PressSession(PressCatalogSO catalog) => this.catalog = catalog;

        public int RoundIndex { get; private set; }
        public int OrderIndex { get; private set; }
        public int RoundScore { get; private set; }
        public int TotalScore { get; private set; }
        public int Streak => streak;
        public int Mistakes { get; private set; }
        public int Correct { get; private set; }
        public int SelectedInk { get; private set; } = -1;
        public int SelectedStencil { get; private set; } = -1;
        public bool AllPerfect { get; private set; }
        public bool AllClean { get; private set; }

        public PressCatalogSO Catalog => catalog;
        public PressRound Round => catalog.Rounds[RoundIndex];
        public PressOrder Order => Round.Orders[OrderIndex];
        public IReadOnlyList<PressLayer> Committed => committed;
        public bool IsLastRound => RoundIndex >= catalog.Rounds.Length - 1;
        public bool IsSheetFull => committed.Count >= Order.Layers.Length;
        public bool HasNext => !IsSheetFull;
        public PressLayer Next => Order.Layers[committed.Count];

        public void StartRound(int index)
        {
            RoundIndex = index;
            OrderIndex = 0;
            RoundScore = 0;
            Correct = 0;
            streak = 0;
            AllPerfect = true;
            AllClean = true;
            SelectedInk = -1;
            SelectedStencil = -1;
            LoadOrder();
        }

        /// <summary>Sıradaki siparişe geçer. Tur bittiyse false.</summary>
        public bool NextOrder()
        {
            if (OrderIndex + 1 >= Round.Orders.Length) return false;
            OrderIndex++;
            LoadOrder();
            return true;
        }

        public bool SelectInk(int index)
        {
            if (index < 0 || index >= Round.InkCount) return false;
            SelectedInk = index;
            return true;
        }

        public bool SelectStencil(int index)
        {
            if (index < 0 || index >= Round.StencilCount) return false;
            SelectedStencil = index;
            return true;
        }

        /// <summary>Seçili mürekkep+kalıpla sıradaki katmanı basmayı dener. Doğruysa None/Ready döner, değilse sebebini.</summary>
        public PressNotice TryStamp(out PressLayer attempted)
        {
            attempted = new PressLayer(SelectedStencil, SelectedInk);
            if (SelectedInk < 0 && SelectedStencil < 0) return PressNotice.PickBoth;
            if (SelectedInk < 0) return PressNotice.PickInk;
            if (SelectedStencil < 0) return PressNotice.PickStencil;
            if (IsSheetFull) return PressNotice.SheetFull;

            PressLayer need = Next;
            if (attempted.Matches(need))
            {
                committed.Add(attempted);
                return IsSheetFull ? PressNotice.Ready : PressNotice.None;
            }
            Mistakes++;
            if (attempted.Stencil == need.Stencil) return PressNotice.WrongColor;
            return attempted.Ink == need.Ink ? PressNotice.WrongStencil : PressNotice.WrongLayer;
        }

        /// <summary>Süresi dolan resmi baştan başlatır.</summary>
        public void RetryOrder() => LoadOrder();

        public bool Clear()
        {
            if (committed.Count == 0) return false;
            committed.Clear();
            return true;
        }

        public PressResult Deliver(float timeLeft, float timeLimit, bool late)
        {
            PressResult result = PressScoring.Settle(Order, committed, Mistakes, timeLeft, timeLimit, late, ref streak);
            RoundScore += result.Total;
            if (result.Perfect) Correct++;
            AllPerfect &= result.Perfect;
            AllClean &= result.Clean;
            return result;
        }

        private void LoadOrder()
        {
            committed.Clear();
            Mistakes = 0;
        }
    }
}
