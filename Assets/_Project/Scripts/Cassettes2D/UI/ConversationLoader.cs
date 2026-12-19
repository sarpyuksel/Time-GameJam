using System;
using Jam.Core.Data;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kaset içi tek konuşmayı diyalog JSON'undan okur (ARCHITECTURE §8 şeması, Core DTO'ları).
    /// Shell'deki DialogueRepository'ye modül sınırı yüzünden erişilemediği için kasetlerin küçük okuyucusudur.
    /// </summary>
    public static class ConversationLoader
    {
        public static bool TryLoad(TextAsset file, string conversationId, UnityEngine.Object context,
            out ConversationData conversation, out SpeakerData[] speakers)
        {
            conversation = null;
            speakers = null;
            if (file == null || string.IsNullOrEmpty(conversationId)) return false;

            DialogueFile data;
            try { data = JsonUtility.FromJson<DialogueFile>(file.text); }
            catch (Exception e) { Debug.LogError($"{file.name}: bozuk JSON: {e.Message}", context); return false; }

            speakers = data?.speakers;
            if (data?.conversations != null)
                foreach (ConversationData c in data.conversations)
                    if (c.id == conversationId) { conversation = c; return true; }

            Debug.LogError($"'{conversationId}' konuşması {file.name} içinde yok", context);
            return false;
        }

        public static SpeakerData FindSpeaker(SpeakerData[] speakers, string id)
        {
            if (speakers == null) return null;
            foreach (SpeakerData s in speakers) if (s.id == id) return s;
            return null;
        }
    }
}
