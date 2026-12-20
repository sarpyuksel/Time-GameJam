using System.Collections.Generic;
using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

namespace Jam.Office3D.Diagnostics
{
    /// <summary>
    /// GEÇİCİ: B-02 DialogueService gelene kadar diyalog/SMS'i oynatır. EVT_DialogueRequested'ı dinler, satırları
    /// Console'a ve ekranın altına (IMGUI) basar; Advance ile ya da lineDuration sonra ilerler. InputLock'u alır/bırakır,
    /// bitince EVT_DialogueFinished(id) yayınlar. Gerçek DialogueService sahneye gelince bu bileşeni KAPAT (enabled = false).
    /// </summary>
    public sealed class DialogueStub : MonoBehaviour
    {
        [SerializeField] private DialogueDatabaseSO database;
        [SerializeField] private StringEventSO dialogueRequested;
        [SerializeField] private StringEventSO dialogueFinished;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private InputActionReference advanceAction;
        [SerializeField] private float lineDuration = 1.5f;
        [SerializeField] private float minLineTime = 0.2f;   // aynı tuşla hem etkileşip hem atlamayı önler
        [SerializeField] private Rect box = new Rect(0.15f, 0.78f, 0.7f, 0.16f); // ekran oranı
        [SerializeField] private int fontSize = 26;

        private readonly Dictionary<string, ConversationData> conversations = new Dictionary<string, ConversationData>();
        private readonly Dictionary<string, SpeakerData> speakers = new Dictionary<string, SpeakerData>();
        private readonly Queue<string> pending = new Queue<string>();
        private ConversationData current;
        private string currentId;
        private int lineIndex;
        private float lineShownAt;
        private float waitUntil;
        private string shownText;
        private GUIStyle style;

        private void Awake()
        {
            if (database == null) Debug.LogError($"{name}: database atanmamış", this);
            if (dialogueRequested == null) Debug.LogError($"{name}: dialogueRequested atanmamış", this);
            if (dialogueFinished == null) Debug.LogError($"{name}: dialogueFinished atanmamış", this);
            if (inputLock == null) Debug.LogError($"{name}: inputLock atanmamış", this);
            if (advanceAction == null) Debug.LogError($"{name}: advanceAction atanmamış", this);
            Load();
        }

        private void OnEnable()
        {
            // Oyun _Boot'tan açıldıysa gerçek DialogueService orada; ikisi birden çalışırsa satırlar iki kez görünür
            // ve stub'ın erken "bitti"si hikâyeyi öne alır. Yalnız Office_3D tek başına oynatılınca çalışır.
            if (SceneManager.GetSceneByName(SceneNames.Boot).isLoaded)
            {
                enabled = false;
                return;
            }
            if (dialogueRequested != null) dialogueRequested.Raised += OnRequested;
            if (advanceAction == null) return;
            advanceAction.action.Enable();
            advanceAction.action.performed += OnAdvance;
        }

        private void OnDisable()
        {
            if (dialogueRequested != null) dialogueRequested.Raised -= OnRequested;
            if (advanceAction != null) advanceAction.action.performed -= OnAdvance;
            if (currentId != null) Finish();
            pending.Clear();
        }

        private void Load()
        {
            if (database == null || database.Files == null) return;
            foreach (TextAsset file in database.Files)
            {
                if (file == null) continue;
                DialogueFile parsed = JsonUtility.FromJson<DialogueFile>(file.text);
                if (parsed == null) continue;
                if (parsed.speakers != null) foreach (SpeakerData s in parsed.speakers) speakers[s.id] = s;
                if (parsed.conversations != null) foreach (ConversationData c in parsed.conversations) conversations[c.id] = c;
            }
        }

        private void OnRequested(string id)
        {
            pending.Enqueue(id);
            if (currentId == null) StartNext();
        }

        private void StartNext()
        {
            if (pending.Count == 0) return;
            currentId = pending.Dequeue();
            conversations.TryGetValue(currentId, out current);
            lineIndex = -1;
            if (inputLock != null) inputLock.Acquire(this);
            if (current == null) Debug.LogWarning($"[DialogueStub] JSON'da yok: {currentId}", this);
            ShowNextLine();
        }

        private void ShowNextLine()
        {
            lineIndex++;
            bool hasLines = current != null && current.lines != null;
            if (!hasLines && lineIndex == 0)
            {
                Show($"({currentId})", lineDuration, 0f); // JSON'da yoksa id'yi göster
                return;
            }
            if (!hasLines || lineIndex >= current.lines.Length) { Finish(); return; }
            LineData line = current.lines[lineIndex];
            string who = speakers.TryGetValue(line.speaker, out SpeakerData s) ? s.displayName : line.speaker;
            string prefix = current.type == ConversationTypes.Sms ? $"[SMS {current.clock}] " : string.Empty;
            Show($"{prefix}<b>{who}:</b> {line.text}", lineDuration, Mathf.Max(0f, line.delay));
        }

        private void Show(string text, float duration, float delay)
        {
            shownText = text;
            lineShownAt = Time.unscaledTime + delay;
            waitUntil = lineShownAt + duration;
            Debug.Log($"[DialogueStub] {currentId}: {text}", this);
        }

        private void Update()
        {
            if (currentId != null && Time.unscaledTime >= waitUntil) ShowNextLine();
        }

        private void OnAdvance(InputAction.CallbackContext _)
        {
            if (currentId == null || Time.unscaledTime < lineShownAt + minLineTime) return;
            ShowNextLine();
        }

        private void Finish()
        {
            string finishedId = currentId;
            currentId = null;
            current = null;
            shownText = null;
            if (inputLock != null) inputLock.Release(this);
            if (dialogueFinished != null && finishedId != null) dialogueFinished.Raise(finishedId);
            if (isActiveAndEnabled) StartNext();
        }

        private void OnGUI()
        {
            if (currentId == null || shownText == null || Time.unscaledTime < lineShownAt) return;
            style ??= new GUIStyle(GUI.skin.box) { fontSize = fontSize, wordWrap = true, richText = true, alignment = TextAnchor.MiddleLeft };
            var rect = new Rect(box.x * Screen.width, box.y * Screen.height, box.width * Screen.width, box.height * Screen.height);
            GUI.Box(rect, shownText, style);
        }
    }
}
