using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// K3 kaset girişinde sıfırdan başlayan gizli fosil sayacı (4 fosil).
    /// </summary>
    public sealed class FossilTracker : MonoBehaviour
    {
        [SerializeField] private IntEventSO collected;
        [SerializeField] private StringEventSO osdTextRequested;
        [SerializeField] private string osdFormat = "FOSİL {0}/{1}";
        [SerializeField] private int totalCount = 4;

        private bool[] found;

        public int Count { get; private set; }
        public int TotalCount => totalCount;

        private void Awake()
        {
            if (collected == null) Debug.LogError($"{name}: collected atanmamış", this);
            if (osdTextRequested == null) Debug.LogError($"{name}: osdTextRequested atanmamış", this);

            found = new bool[Mathf.Max(1, totalCount)];
            Count = 0;
        }

        public bool Has(int index)
        {
            return found != null && index >= 0 && index < found.Length && found[index];
        }

        public bool Collect(int index)
        {
            if (found == null || index < 0 || index >= found.Length || found[index]) return false;

            found[index] = true;
            Count++;

            if (collected != null) collected.Raise(index);
            if (osdTextRequested != null && !string.IsNullOrEmpty(osdFormat))
                osdTextRequested.Raise(string.Format(osdFormat, Count, totalCount));

            return true;
        }
    }
}
