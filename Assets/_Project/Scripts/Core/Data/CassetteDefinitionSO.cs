using UnityEngine;

namespace Jam.Core.Data
{
    [CreateAssetMenu(menuName = "Jam/Data/Cassette Definition", fileName = "CAS_")]
    public sealed class CassetteDefinitionSO : ScriptableObject
    {
        [field: SerializeField] public CassetteId Id { get; private set; }
        [field: SerializeField] public string SceneName { get; private set; }        // "Cassette_1"
        [field: SerializeField] public string Title { get; private set; }            // "Son Saniye"
        [field: SerializeField] public string CollectibleName { get; private set; }  // "Kurutulmuş Çiçek & Bileklik"
        [field: SerializeField] public Sprite VhsLabel { get; private set; }
        [field: SerializeField] public Color AccentColor { get; private set; } = Color.white;
        [field: SerializeField] public AudioCueSO Music { get; private set; }

        private void OnValidate()
        {
            if (Id == CassetteId.None) Debug.LogWarning($"{name}: Id None olamaz", this);
            if (string.IsNullOrEmpty(SceneName)) Debug.LogWarning($"{name}: SceneName boş", this);
        }
    }
}
