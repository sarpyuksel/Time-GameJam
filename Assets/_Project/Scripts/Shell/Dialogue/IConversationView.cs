using System.Collections;
using Jam.Core.Data;

namespace Jam.Shell
{
    /// <summary>Bir konuşma türünü (diyalog bandı, SMS telefonu) ekranda oynatan görünüm.</summary>
    public interface IConversationView
    {
        /// <summary>ConversationTypes.Dialogue ya da ConversationTypes.Sms.</summary>
        string Type { get; }

        /// <summary>Konuşmayı baştan sona oynatır; bittiğinde (görünüm kapandıktan sonra) döner.</summary>
        IEnumerator Play(ConversationData conversation, DialogueRepository repository);

        void HideImmediate();
    }
}
