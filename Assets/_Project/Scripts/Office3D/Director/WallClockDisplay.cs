using Jam.Core.Events;
using Jam.Core.State;
using TMPro;
using UnityEngine;

namespace Jam.Office3D.Director
{
    /// <summary>Duvardaki dijital saat: frozenFrom beat'inden itibaren TimelineStateSO.FrozenClock (01:29) gösterir.
    /// TMP etiketi ve/veya 7-segment gösterge (ENV_Office/WallClock) sürülür.</summary>
    public sealed class WallClockDisplay : MonoBehaviour
    {
        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private StoryBeatEventSO beatChanged;
        [SerializeField] private TMP_Text label;
        [SerializeField] private SevenSegmentDisplay segmentDisplay;
        [SerializeField] private StoryBeat frozenFrom = StoryBeat.A1_Chores;
        [SerializeField] private string beforeFreeze = "01:28";

        private void Awake()
        {
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (beatChanged == null) Debug.LogError($"{name}: beatChanged atanmamış", this);
            if (label == null && segmentDisplay == null) Debug.LogError($"{name}: label ya da segmentDisplay atanmalı", this);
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
            string clock = beat >= frozenFrom ? TimelineStateSO.FrozenClock : beforeFreeze;
            if (label != null) label.text = clock;
            if (segmentDisplay != null) segmentDisplay.SetText(clock);
        }
    }
}
