using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Office3D.Diagnostics
{
    /// <summary>
    /// GEÇİCİ: SceneFlowController (B-03) gelene kadar EVT_CassetteEnterRequested'ı yalnızca Console'a yazar.
    /// Beat'i İLERLETMEZ. B-03 sahneye gelince bu bileşeni KAPAT (enabled = false).
    /// </summary>
    public sealed class CassetteEnterStub : MonoBehaviour
    {
        [SerializeField] private CassetteEventSO cassetteEnterRequested;

        private void Awake()
        {
            if (cassetteEnterRequested == null) Debug.LogError($"{name}: cassetteEnterRequested atanmamış", this);
        }

        private void OnEnable()
        {
            if (cassetteEnterRequested != null) cassetteEnterRequested.Raised += OnEnterRequested;
        }

        private void OnDisable()
        {
            if (cassetteEnterRequested != null) cassetteEnterRequested.Raised -= OnEnterRequested;
        }

        private void OnEnterRequested(CassetteDefinitionSO cassette)
        {
            int n = cassette != null ? (int)cassette.Id : 0;
            string suffix = n == 2 ? "'ye" : "'e"; // 1'e, 2'ye, 3'e
            Debug.Log($"Kaset {n}{suffix} geçiş: B-03 bekleniyor", this);
        }
    }
}
