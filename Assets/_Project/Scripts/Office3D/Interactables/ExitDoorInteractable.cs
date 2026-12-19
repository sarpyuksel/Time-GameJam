using DG.Tweening;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;
using UnityEngine.Events;

namespace Jam.Office3D.Interactables
{
    /// <summary>
    /// Ofis kapısı (S-07). A1_Chores'ta yalnız Arm() sonrası denenebilir: ilk deneme kilitlenmeyi başlatır (Attempted).
    /// Kilitliyken (lockedFrom ≤ beat &lt; openFrom) her deneme kapıyı sarsar; ilk seferinde kısa iç ses ister.
    /// openFrom'da (A3_Confrontation) kapının önünde hayalet bekler; etkileşim S-06'nındır.
    /// </summary>
    public sealed class ExitDoorInteractable : InteractableBase
    {
        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private StringEventSO dialogueRequested;
        [SerializeField] private string lockedConversationId = "a1_door_locked";
        [SerializeField] private AudioSource rattleSound;
        [SerializeField] private Transform doorVisual;
        [SerializeField] private float rattleStrength = 0.02f;
        [SerializeField] private float rattleSeconds = 0.35f;
        [SerializeField] private int rattleVibrato = 30;
        [SerializeField] private StoryBeat lockedFrom = StoryBeat.A2_C1_Ready;
        [SerializeField] private StoryBeat openFrom = StoryBeat.A3_Confrontation;
        [SerializeField] private UnityEvent attempted = new UnityEvent();

        private bool armed;
        private bool lockedLinePlayed;

        public UnityEvent Attempted => attempted;

        protected override void Awake()
        {
            base.Awake();
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (dialogueRequested == null) Debug.LogError($"{name}: dialogueRequested atanmamış", this);
            if (rattleSound == null) Debug.LogError($"{name}: rattleSound atanmamış", this);
            if (doorVisual == null) doorVisual = transform;
        }

        /// <summary>Act1Exit: "çıkabilirim" iç sesi bitti, kapı denenebilir.</summary>
        public void Arm() => armed = true;

        public override bool CanInteract(GameObject interactor)
        {
            if (timeline == null) return false;
            StoryBeat beat = timeline.CurrentBeat;
            if (beat == StoryBeat.A1_Chores) return armed;
            return beat >= lockedFrom && beat < openFrom;
        }

        protected override void OnInteract(GameObject interactor)
        {
            Rattle();
            if (timeline.CurrentBeat == StoryBeat.A1_Chores)
            {
                armed = false;
                attempted.Invoke();
                return;
            }
            if (lockedLinePlayed || string.IsNullOrEmpty(lockedConversationId)) return;
            lockedLinePlayed = true;
            dialogueRequested.Raise(lockedConversationId);
        }

        private void Rattle()
        {
            if (rattleSound != null) rattleSound.Play();
            if (doorVisual == null || doorVisual == transform) return; // kendi ölçek "punch"ını InteractableBase yapıyor
            doorVisual.DOKill(true);
            doorVisual.DOShakePosition(rattleSeconds, rattleStrength, rattleVibrato).SetLink(doorVisual.gameObject);
        }
    }
}
