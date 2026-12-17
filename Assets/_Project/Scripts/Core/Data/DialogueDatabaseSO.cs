using UnityEngine;

namespace Jam.Core.Data
{
    /// <summary>Faruk tüm diyalog JSON dosyalarını (speakers, act1..3) buraya sürükler.</summary>
    [CreateAssetMenu(menuName = "Jam/Data/Dialogue Database", fileName = "DialogueDatabase")]
    public sealed class DialogueDatabaseSO : ScriptableObject
    {
        [field: SerializeField] public TextAsset[] Files { get; private set; }
    }
}
