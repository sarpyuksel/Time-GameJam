using System;

namespace Jam.Core.Data
{
    // JsonUtility uyumlu: public alan, dizi kullanılır; Dictionary/List<T> YOK.
    // Alan adları JSON anahtarlarıyla birebir aynıdır (küçük harf). Değiştirme.

    [Serializable]
    public sealed class DialogueFile
    {
        public int version;
        public SpeakerData[] speakers;
        public ConversationData[] conversations;
    }

    [Serializable]
    public sealed class SpeakerData
    {
        public string id;
        public string displayName;
        public string color; // "#RRGGBB"
    }

    [Serializable]
    public sealed class ConversationData
    {
        public string id;
        public string type;    // ConversationTypes.Dialogue | ConversationTypes.Sms
        public string contact; // sms'te karşıdaki kişinin speaker id'si, diyalogda ""
        public string clock;   // sms'te telefonda görünen saat
        public LineData[] lines;
    }

    [Serializable]
    public sealed class LineData
    {
        public string speaker;
        public string text;
        public float delay; // satırdan önce bekleme (sn); sms'te "yazıyor..." süresi
    }

    public static class ConversationTypes
    {
        public const string Dialogue = "dialogue";
        public const string Sms = "sms";
    }
}
