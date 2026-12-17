using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Office3D.Director
{
    /// <summary>
    /// Hedef objeleri [showFrom, hideFrom) beat aralığında açık tutar. hideFrom = None → hiç kapanmaz.
    /// Kod yazmadan ofisi aşamalı değiştirme aracı (çiçek solgun/canlı, ödüller, portre). Kendi objesini değil,
    /// "targets" listesini açıp kapatır; böylece dinlemeye devam eder.
    /// </summary>
    public sealed class BeatVisibility : MonoBehaviour
    {
        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private StoryBeatEventSO beatChanged;
        [SerializeField] private StoryBeat showFrom = StoryBeat.None;
        [SerializeField] private StoryBeat hideFrom = StoryBeat.None;
        [SerializeField] private GameObject[] targets;

        private void Awake()
        {
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (beatChanged == null) Debug.LogError($"{name}: beatChanged atanmamış", this);
            if (targets == null || targets.Length == 0) Debug.LogError($"{name}: targets boş", this);
        }

        private void OnEnable()
        {
            if (beatChanged != null) beatChanged.Raised += Apply;
            if (timeline != null) Apply(timeline.CurrentBeat);
        }

        private void OnDisable()
        {
            if (beatChanged != null) beatChanged.Raised -= Apply;
        }

        private void Apply(StoryBeat beat)
        {
            bool visible = beat >= showFrom && (hideFrom == StoryBeat.None || beat < hideFrom);
            if (targets == null) return;
            foreach (GameObject target in targets)
            {
                if (target != null && target != gameObject && target.activeSelf != visible) target.SetActive(visible);
            }
        }
    }
}
