using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Office3D.Interactables
{
    /// <summary>
    /// Kilitli kapı: [lockedFrom, lockedUntil) aralığında [E] ile kol zorlanır, tıkırtı çalar ve kısa iç ses (conversationId) gelir.
    /// lockedUntil = None → hiç açılmaz. Aralık dışında etkileşim kapalıdır.
    /// </summary>
    public sealed class LockedDoorInteractable : InteractableBase
    {
        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private StoryBeat lockedFrom = StoryBeat.A2_C1_Ready;
        [SerializeField] private StoryBeat lockedUntil = StoryBeat.None;
        [SerializeField] private StringEventSO dialogueRequested;
        [SerializeField] private string conversationId;
        [SerializeField] private AudioSource rattleSource;

        protected override void Awake()
        {
            base.Awake();
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (dialogueRequested == null) Debug.LogError($"{name}: dialogueRequested atanmamış", this);
        }

        public override bool CanInteract(GameObject interactor)
        {
            if (timeline == null) return false;
            StoryBeat beat = timeline.CurrentBeat;
            return beat >= lockedFrom && (lockedUntil == StoryBeat.None || beat < lockedUntil);
        }

        protected override void OnInteract(GameObject interactor)
        {
            if (rattleSource != null) rattleSource.Play();
            if (dialogueRequested != null && !string.IsNullOrEmpty(conversationId)) dialogueRequested.Raise(conversationId);
        }
    }
}
