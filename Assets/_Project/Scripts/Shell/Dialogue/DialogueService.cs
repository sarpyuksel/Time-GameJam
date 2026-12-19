using System.Collections;
using System.Collections.Generic;
using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Shell
{
    /// <summary>
    /// Diyalog/SMS yöneticisi (B-02). EVT_DialogueRequested(id) gelince konuşmayı türüne uygun görünüme verir,
    /// oynarken input'u kilitler, bitince EVT_DialogueFinished(id) yayınlar. Oynarken gelen istekler sıraya girer.
    /// Bilinmeyen id ya da uygun görünüm yok → LogError ve anında Finished (akış kilitlenmesin).
    /// Hikâye sıfırlanınca (beat None: ana menüye dönüş) yarım konuşma ve sıra iptal edilir, her biri için Finished yayınlanır.
    /// </summary>
    public sealed class DialogueService : MonoBehaviour
    {
        [SerializeField] private DialogueDatabaseSO database;
        [SerializeField] private StringEventSO dialogueRequested;
        [SerializeField] private StringEventSO dialogueFinished;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private StoryBeatEventSO beatChanged;
        [Tooltip("IConversationView uygulayan bileşenler (DialogueView, SmsView).")]
        [SerializeField] private MonoBehaviour[] views;
        [Tooltip("Opsiyonel: her konuşma açılırken çalan ses.")]
        [SerializeField] private AudioCueSO openSfx;
        [SerializeField] private AudioCueEventSO playSfx;

        private readonly Dictionary<string, IConversationView> viewsByType = new Dictionary<string, IConversationView>();
        private readonly Queue<string> queue = new Queue<string>();
        private DialogueRepository repository;
        private Coroutine running;
        private IConversationView currentView;
        private bool isPlaying;
        private string currentId;

        public bool IsPlaying => isPlaying;

        private void Awake()
        {
            if (database == null) Debug.LogError($"{name}: database atanmamış", this);
            if (dialogueRequested == null) Debug.LogError($"{name}: dialogueRequested atanmamış", this);
            if (dialogueFinished == null) Debug.LogError($"{name}: dialogueFinished atanmamış", this);
            if (inputLock == null) Debug.LogError($"{name}: inputLock atanmamış", this);

            repository = new DialogueRepository(database);
            if (views == null) return;
            foreach (MonoBehaviour view in views)
            {
                if (!(view is IConversationView v)) { Debug.LogError($"{name}: {view} IConversationView değil", this); continue; }
                if (viewsByType.ContainsKey(v.Type)) { Debug.LogWarning($"{name}: '{v.Type}' için iki görünüm var, ilki kalır", this); continue; }
                viewsByType.Add(v.Type, v);
            }
        }

        private void OnEnable()
        {
            if (dialogueRequested != null) dialogueRequested.Raised += OnRequested;
            if (beatChanged != null) beatChanged.Raised += OnBeatChanged;
        }

        private void OnDisable()
        {
            if (dialogueRequested != null) dialogueRequested.Raised -= OnRequested;
            if (beatChanged != null) beatChanged.Raised -= OnBeatChanged;
            Abort(false);
        }

        private void OnBeatChanged(StoryBeat beat)
        {
            if (beat == StoryBeat.None) Abort(true);
        }

        /// <summary>Oynayan konuşmayı durdurur, sırayı boşaltır. notify: her iptal edilen id için Finished (müzik kısma sayacı vb.).</summary>
        private void Abort(bool notify)
        {
            if (running != null) StopCoroutine(running);
            currentView?.HideImmediate();
            if (isPlaying && inputLock != null) inputLock.Release(this);
            string aborted = isPlaying ? currentId : null;
            running = null;
            currentView = null;
            currentId = null;
            isPlaying = false;
            if (!notify) { queue.Clear(); return; }
            if (aborted != null) Finish(aborted);
            while (queue.Count > 0) Finish(queue.Dequeue());
        }

        private void OnRequested(string id)
        {
            queue.Enqueue(id);
            PlayNextFromQueue();
        }

        private void PlayNextFromQueue()
        {
            while (!isPlaying && queue.Count > 0 && isActiveAndEnabled) TryStart(queue.Dequeue());
        }

        private void TryStart(string id)
        {
            if (repository == null || !repository.TryGetConversation(id, out ConversationData conversation))
            {
                Debug.LogError($"[Dialogue] Bilinmeyen konuşma id'si: '{id}'", this);
                Finish(id);
                return;
            }
            if (!viewsByType.TryGetValue(conversation.type ?? string.Empty, out IConversationView view))
            {
                Debug.LogError($"[Dialogue] '{id}' türü '{conversation.type}' için görünüm yok", this);
                Finish(id);
                return;
            }

            isPlaying = true; // coroutine ilk karede bitse bile durum doğru kalsın diye önce
            currentView = view;
            currentId = id;
            if (inputLock != null) inputLock.Acquire(this);
            if (openSfx != null && playSfx != null) playSfx.Raise(openSfx);
            running = StartCoroutine(Run(id, conversation, view));
        }

        private IEnumerator Run(string id, ConversationData conversation, IConversationView view)
        {
            yield return view.Play(conversation, repository);

            if (inputLock != null) inputLock.Release(this);
            running = null;
            currentView = null;
            currentId = null;
            isPlaying = false;
            Finish(id);
            PlayNextFromQueue();
        }

        private void Finish(string id)
        {
            if (dialogueFinished != null) dialogueFinished.Raise(id);
        }
    }
}
