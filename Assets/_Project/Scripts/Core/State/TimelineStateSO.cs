using System;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Core.State
{
    /// <summary>
    /// Hikâyenin tek doğruluk kaynağı. Çalışma anı değerleri asset'e YAZILMAZ (NonSerialized).
    /// AdvanceTo'yu yalnızca OfficeDirector (Sarp) ve SceneFlowController (Bilge) çağırır.
    /// </summary>
    [CreateAssetMenu(menuName = "Jam/State/Timeline State", fileName = "TimelineState")]
    public sealed class TimelineStateSO : ScriptableObject
    {
        public const string FrozenClock = "01:29";

        [SerializeField] private StoryBeatEventSO beatChanged;
        [SerializeField] private StoryBeat editorStartBeat = StoryBeat.A1_Elevator;

        [NonSerialized] private StoryBeat currentBeat = StoryBeat.None;

        public StoryBeat CurrentBeat => currentBeat;
        public GhostStage GhostStage => StoryBeats.GhostStageOf(currentBeat);
        public StoryBeat EditorStartBeat => editorStartBeat;

        /// <summary>Yalnız GameBootstrap çağırır. Kuralları atlar ve beatChanged yayınlar.</summary>
        public void ResetRuntime(StoryBeat startBeat)
        {
            currentBeat = startBeat;
            RaiseChanged();
        }

        /// <summary>Yalnız İLERİ gider. Geri ya da aynı beat → false + uyarı.</summary>
        public bool AdvanceTo(StoryBeat next)
        {
            if (!Enum.IsDefined(typeof(StoryBeat), next))
            {
                Debug.LogError($"[Timeline] Tanımsız beat: {(int)next}", this);
                return false;
            }
            if (next <= currentBeat)
            {
                Debug.LogWarning($"[Timeline] Geri/aynı beat reddedildi: {currentBeat} -> {next}", this);
                return false;
            }

            currentBeat = next;
            RaiseChanged();
            return true;
        }

#if UNITY_EDITOR
        /// <summary>Test kısayolu; kuralları atlar. Yalnız Editor.</summary>
        public void DebugForceBeat(StoryBeat beat)
        {
            currentBeat = beat;
            RaiseChanged();
        }
#endif

        private void RaiseChanged()
        {
            if (beatChanged == null)
            {
                Debug.LogError("[Timeline] beatChanged kanalı atanmamış (EVT_BeatChanged)", this);
                return;
            }
            beatChanged.Raise(currentBeat);
        }
    }
}
