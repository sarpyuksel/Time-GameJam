using System;
using System.Collections;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Office3D.Director
{
    /// <summary>
    /// Beat canlı olarak bir değere geçince (kayıttan yüklemede değil) delay saniye sonra bir konuşma ister.
    /// Ör. her yeni saklı kaset için hayaletin fısıltı ipucu. Konuşma kuyruğu DialogueService'tedir.
    /// </summary>
    public sealed class BeatConversation : MonoBehaviour
    {
        [Serializable]
        private struct Entry
        {
            public StoryBeat beat;
            public string conversationId;
            public float delay;
        }

        [SerializeField] private StoryBeatEventSO beatChanged;
        [SerializeField] private StringEventSO dialogueRequested;
        [SerializeField] private Entry[] entries;

        private void Awake()
        {
            if (beatChanged == null) Debug.LogError($"{name}: beatChanged atanmamış", this);
            if (dialogueRequested == null) Debug.LogError($"{name}: dialogueRequested atanmamış", this);
            entries ??= new Entry[0];
        }

        private void OnEnable()
        {
            if (beatChanged != null) beatChanged.Raised += OnBeatChanged;
        }

        private void OnDisable()
        {
            if (beatChanged != null) beatChanged.Raised -= OnBeatChanged;
            StopAllCoroutines();
        }

        private void OnBeatChanged(StoryBeat beat)
        {
            foreach (Entry entry in entries)
            {
                if (entry.beat == beat && !string.IsNullOrEmpty(entry.conversationId)) StartCoroutine(Request(entry));
            }
        }

        private IEnumerator Request(Entry entry)
        {
            if (entry.delay > 0f) yield return new WaitForSeconds(entry.delay);
            if (dialogueRequested != null) dialogueRequested.Raise(entry.conversationId);
        }
    }
}
