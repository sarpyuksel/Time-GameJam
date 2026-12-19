using System;
using Jam.Core.Events;
using Jam.Office3D.Interactables;
using Jam.Office3D.Sequences;
using UnityEngine;

namespace Jam.Office3D.Director
{
    /// <summary>
    /// S-07 açılış revizyonu: 3 görev bitince "çıkabilirim" iç sesi → ofis kapısı denenebilir → kapı denenince
    /// kilitlenme sekansı (asansör çarpar, ışıklar söner, kilit paneli kırmızı yanar, a1_lockdown).
    /// AdvanceTo ÇAĞIRMAZ: bitince OfficeDirector'ın verdiği geri çağrıyı çalıştırır.
    /// </summary>
    public sealed class Act1Exit : MonoBehaviour
    {
        [SerializeField] private StringEventSO dialogueRequested;
        [SerializeField] private StringEventSO dialogueFinished;
        [SerializeField] private ExitDoorInteractable exitDoor;
        [SerializeField] private ReturnSequence lockdownSequence;
        [SerializeField] private string readyConversationId = "a1_ready_to_leave";

        private Action done;
        private bool waitingReady;

        private void Awake()
        {
            if (dialogueRequested == null) Debug.LogError($"{name}: dialogueRequested atanmamış", this);
            if (dialogueFinished == null) Debug.LogError($"{name}: dialogueFinished atanmamış", this);
            if (exitDoor == null) Debug.LogError($"{name}: exitDoor atanmamış", this);
            if (lockdownSequence == null) Debug.LogError($"{name}: lockdownSequence atanmamış", this);
            if (string.IsNullOrEmpty(readyConversationId)) Debug.LogError($"{name}: readyConversationId boş", this);
        }

        private void OnEnable()
        {
            if (dialogueFinished != null) dialogueFinished.Raised += OnDialogueFinished;
            if (exitDoor != null) exitDoor.Attempted.AddListener(OnExitAttempted);
        }

        private void OnDisable()
        {
            if (dialogueFinished != null) dialogueFinished.Raised -= OnDialogueFinished;
            if (exitDoor != null) exitDoor.Attempted.RemoveListener(OnExitAttempted);
            done = null;
            waitingReady = false;
        }

        /// <summary>OfficeDirector: üç görev bitti. onDone kilitlenme sekansı bitince çağrılır.</summary>
        public void Begin(Action onDone)
        {
            if (done != null) return;
            done = onDone;
            waitingReady = true;
            dialogueRequested.Raise(readyConversationId);
        }

        private void OnDialogueFinished(string id)
        {
            if (!waitingReady || id != readyConversationId) return;
            waitingReady = false;
            exitDoor.Arm();
        }

        private void OnExitAttempted()
        {
            if (done == null || lockdownSequence == null) return;
            lockdownSequence.Play(_ => Finish());
        }

        private void Finish()
        {
            Action callback = done;
            done = null;
            callback?.Invoke();
        }
    }
}
