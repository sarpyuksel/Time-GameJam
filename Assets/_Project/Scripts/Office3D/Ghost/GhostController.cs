using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Office3D.Ghost
{
    /// <summary>
    /// GhostStage'e göre hayaletin ofisteki davranışı (ARCHITECTURE §5.3 tablosu):
    /// Hidden/Silent = görünmez · Fear = GhostHaunting (siluet, adım, titreme) · Support = uzakta sakin · Waiting = kapıda bekler.
    /// Fear evresinde GhostHaunting yalnız hauntFrom beat'inden sonra çalışır (görevler bitip oda kilitlenince gelir).
    /// Yüzün açılması ve [E] etkileşimi S-06'dır.
    /// </summary>
    public sealed class GhostController : MonoBehaviour
    {
        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private StoryBeatEventSO beatChanged;
        [SerializeField] private GameObject visual;
        [SerializeField] private GhostHaunting haunting;
        [SerializeField] private Transform supportSpot;
        [SerializeField] private Transform waitSpot;
        [SerializeField] private StoryBeat hauntFrom = StoryBeat.A2_C1_Ready;

        private GhostStage? applied;

        private void Awake()
        {
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (beatChanged == null) Debug.LogError($"{name}: beatChanged atanmamış", this);
            if (visual == null) Debug.LogError($"{name}: visual atanmamış", this);
            if (haunting == null) Debug.LogError($"{name}: haunting atanmamış", this);
            if (supportSpot == null) Debug.LogError($"{name}: supportSpot atanmamış", this);
            if (waitSpot == null) Debug.LogError($"{name}: waitSpot atanmamış", this);
        }

        private void OnEnable()
        {
            if (beatChanged != null) beatChanged.Raised += OnBeatChanged;
            if (timeline != null) Apply(timeline.CurrentBeat);
        }

        private void OnDisable()
        {
            if (beatChanged != null) beatChanged.Raised -= OnBeatChanged;
            applied = null;
        }

        private void OnBeatChanged(StoryBeat beat) => Apply(beat);

        /// <summary>İdempotent: aynı evre tekrar gelirse hiçbir şey yapmaz.</summary>
        private void Apply(StoryBeat beat)
        {
            GhostStage stage = StoryBeats.GhostStageOf(beat);
            if (haunting != null) haunting.enabled = stage == GhostStage.Fear && beat >= hauntFrom;
            if (applied == stage) return;
            applied = stage;
            if (visual == null) return;
            switch (stage)
            {
                case GhostStage.Support: Place(supportSpot); break;
                case GhostStage.Waiting: Place(waitSpot); break;
                case GhostStage.Fear: break; // GhostHaunting yönetir
                default: visual.SetActive(false); break;
            }
        }

        private void Place(Transform spot)
        {
            if (spot == null) return;
            visual.transform.SetPositionAndRotation(spot.position, spot.rotation);
            visual.SetActive(true);
        }
    }
}
