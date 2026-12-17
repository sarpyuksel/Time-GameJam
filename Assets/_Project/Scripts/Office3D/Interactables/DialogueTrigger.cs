using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Office3D.Interactables
{
    /// <summary>Trigger hacmine oyuncu girince, beat uygunsa bir kez conversationId ister (ör. koridorda iş arkadaşı).</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class DialogueTrigger : MonoBehaviour
    {
        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private StoryBeat requiredBeat = StoryBeat.A1_Coworker;
        [SerializeField] private string conversationId;
        [SerializeField] private StringEventSO dialogueRequested;

        private bool fired;

        private void Awake()
        {
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (dialogueRequested == null) Debug.LogError($"{name}: dialogueRequested atanmamış", this);
            if (string.IsNullOrEmpty(conversationId)) Debug.LogError($"{name}: conversationId boş", this);
            if (!GetComponent<Collider>().isTrigger) Debug.LogError($"{name}: Collider 'Is Trigger' değil", this);
        }

        private void OnTriggerEnter(Collider other) => TryFire(other);

        private void OnTriggerStay(Collider other) => TryFire(other); // beat oyuncu içerideyken değişirse

        private void TryFire(Collider other)
        {
            if (fired || timeline == null || timeline.CurrentBeat != requiredBeat) return;
            if (!(other is CharacterController)) return;
            fired = true;
            if (dialogueRequested != null) dialogueRequested.Raise(conversationId);
        }
    }
}
