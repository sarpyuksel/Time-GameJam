using System;
using System.Collections.Generic;
using Jam.Core.Data;
using UnityEngine;

namespace Jam.Shell
{
    /// <summary>
    /// DialogueDatabaseSO'daki tüm JSON dosyalarını okur; konuşma ve konuşmacıları id ile bulur (B-02).
    /// Bozuk dosya → LogError ve atlanır. Tekrarlanan id → LogWarning, ilki kalır.
    /// </summary>
    public sealed class DialogueRepository
    {
        private readonly Dictionary<string, ConversationData> conversations = new Dictionary<string, ConversationData>();
        private readonly Dictionary<string, SpeakerData> speakers = new Dictionary<string, SpeakerData>();

        public DialogueRepository(DialogueDatabaseSO database)
        {
            if (database == null || database.Files == null)
            {
                Debug.LogError("[Dialogue] DialogueDatabase atanmamış ya da boş");
                return;
            }
            foreach (TextAsset file in database.Files) Load(file);
        }

        public int ConversationCount => conversations.Count;

        public bool TryGetConversation(string id, out ConversationData conversation)
        {
            conversation = null;
            return !string.IsNullOrEmpty(id) && conversations.TryGetValue(id, out conversation);
        }

        /// <summary>Konuşmacı yoksa id'yi isim olarak kullanan yedek döner (akış bozulmasın).</summary>
        public SpeakerData GetSpeaker(string id)
        {
            if (!string.IsNullOrEmpty(id) && speakers.TryGetValue(id, out SpeakerData speaker)) return speaker;
            return new SpeakerData { id = id, displayName = id ?? string.Empty, color = string.Empty };
        }

        public static Color ParseColor(string hex, Color fallback)
        {
            return !string.IsNullOrEmpty(hex) && ColorUtility.TryParseHtmlString(hex, out Color color) ? color : fallback;
        }

        private void Load(TextAsset file)
        {
            if (file == null) return;

            DialogueFile data;
            try
            {
                data = JsonUtility.FromJson<DialogueFile>(file.text);
            }
            catch (Exception e)
            {
                Debug.LogError($"[Dialogue] {file.name}.json okunamadı, atlandı: {e.Message}");
                return;
            }
            if (data == null)
            {
                Debug.LogError($"[Dialogue] {file.name}.json boş, atlandı");
                return;
            }

            if (data.speakers != null)
                foreach (SpeakerData s in data.speakers) Add(speakers, s?.id, s, file.name, "konuşmacı");
            if (data.conversations != null)
                foreach (ConversationData c in data.conversations) Add(conversations, c?.id, c, file.name, "konuşma");
        }

        private static void Add<T>(Dictionary<string, T> map, string id, T value, string file, string kind)
        {
            if (string.IsNullOrEmpty(id))
            {
                Debug.LogWarning($"[Dialogue] {file}.json: id'siz {kind} atlandı");
                return;
            }
            if (map.ContainsKey(id))
            {
                Debug.LogWarning($"[Dialogue] {file}.json: '{id}' {kind} id'si tekrarlanmış, ilki kalır");
                return;
            }
            map.Add(id, value);
        }
    }
}
