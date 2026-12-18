using System;
using System.Collections;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Office3D.Sequences
{
    /// <summary>
    /// Bir kasetten dönüş sekansı (ARCHITECTURE §7.2). OfficeDirector Return beat'ini duyunca Play çağırır:
    /// startDelay → beforeDialogue adımları → conversationId (bitmesini bekler) → afterDialogue adımları → done.
    /// AdvanceTo'yu bu sınıf ÇAĞIRMAZ; bitince OfficeDirector nextBeat'e geçer. Sekans boyunca input kilitlidir.
    /// </summary>
    public sealed class ReturnSequence : MonoBehaviour
    {
        [SerializeField] private StoryBeat returnBeat;
        [SerializeField] private StoryBeat nextBeat;
        [SerializeField] private string conversationId;
        [SerializeField] private StringEventSO dialogueRequested;
        [SerializeField] private StringEventSO dialogueFinished;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private float startDelay = 1.2f;
        [SerializeField] private float dialogueTimeout = 60f;
        [SerializeField] private SequenceEffect[] beforeDialogue;
        [SerializeField] private SequenceEffect[] afterDialogue;

        private Coroutine routine;
        private Action<ReturnSequence> done;
        private bool dialogueDone;
        private bool locked;

        public StoryBeat ReturnBeat => returnBeat;
        public StoryBeat NextBeat => nextBeat;

        private void Awake()
        {
            if (returnBeat == StoryBeat.None) Debug.LogError($"{name}: returnBeat atanmamış", this);
            if (nextBeat == StoryBeat.None) Debug.LogError($"{name}: nextBeat atanmamış", this);
            if (dialogueRequested == null) Debug.LogError($"{name}: dialogueRequested atanmamış", this);
            if (dialogueFinished == null) Debug.LogError($"{name}: dialogueFinished atanmamış", this);
            if (inputLock == null) Debug.LogError($"{name}: inputLock atanmamış", this);
        }

        private void OnDisable() => Stop();

        public void Play(Action<ReturnSequence> onDone)
        {
            Stop();
            done = onDone;
            routine = StartCoroutine(Routine());
        }

        public void Stop()
        {
            if (routine != null) StopCoroutine(routine);
            routine = null;
            done = null;
            if (dialogueFinished != null) dialogueFinished.Raised -= OnDialogueFinished;
            Unlock();
        }

        private IEnumerator Routine()
        {
            if (inputLock != null && !locked) { inputLock.Acquire(this); locked = true; }
            yield return new WaitForSeconds(startDelay);
            yield return RunAll(beforeDialogue);
            if (!string.IsNullOrEmpty(conversationId)) yield return PlayDialogue();
            yield return RunAll(afterDialogue);

            Action<ReturnSequence> callback = done;
            routine = null;
            done = null;
            Unlock();
            callback?.Invoke(this);
        }

        private static IEnumerator RunAll(SequenceEffect[] effects)
        {
            if (effects == null) yield break;
            foreach (SequenceEffect effect in effects) if (effect != null) yield return effect.Run();
        }

        private IEnumerator PlayDialogue()
        {
            dialogueDone = false;
            dialogueFinished.Raised += OnDialogueFinished;
            dialogueRequested.Raise(conversationId);
            float waited = 0f;
            while (!dialogueDone && waited < dialogueTimeout)
            {
                waited += Time.deltaTime;
                yield return null;
            }
            if (!dialogueDone) Debug.LogWarning($"{name}: '{conversationId}' bitmedi, zaman aşımı", this);
            dialogueFinished.Raised -= OnDialogueFinished;
        }

        private void OnDialogueFinished(string id)
        {
            if (id == conversationId) dialogueDone = true;
        }

        private void Unlock()
        {
            if (inputLock != null && locked) inputLock.Release(this);
            locked = false;
        }
    }
}
