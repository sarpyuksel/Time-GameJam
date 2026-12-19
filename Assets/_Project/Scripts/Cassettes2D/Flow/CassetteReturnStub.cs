using System.Collections;
using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Cassettes2D.Diagnostics
{
    /// <summary>
    /// GEÇİCİ: SceneFlowController (B-03) gelene kadar ARCHITECTURE §7.2'nin sade hâli: EVT_CassetteCompleted'ı duyunca
    /// beat'i StoryBeats.Return(n)'e (K1: A2_C1_Return) ilerletir, Office_3D'yi açar ve bu kaset sahnesini kapatır.
    /// Beat ofis yüklenmeden ÖNCE ilerler; böylece ofis asansör (A1_Elevator) yerine dönüş adımında açılır.
    /// B-03 sahneye gelince bu bileşeni KAPAT (enabled = false), yoksa iki sistem aynı anda sahne yükler.
    /// </summary>
    public sealed class CassetteReturnStub : MonoBehaviour
    {
        [SerializeField] private CassetteEventSO cassetteCompleted;
        [SerializeField] private TimelineStateSO timeline;
        [Tooltip("Ofis zaten yüklüyse (askıdaysa) uyandırmak için.")]
        [SerializeField] private BoolEventSO officeActiveChanged;

        private bool busy;

        private void Awake()
        {
            if (cassetteCompleted == null) Debug.LogError($"{name}: cassetteCompleted atanmamış", this);
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
        }

        private void OnEnable()
        {
            if (cassetteCompleted != null) cassetteCompleted.Raised += OnCompleted;
        }

        private void OnDisable()
        {
            if (cassetteCompleted != null) cassetteCompleted.Raised -= OnCompleted;
        }

        private void OnCompleted(CassetteDefinitionSO cassette)
        {
            if (busy) return;
            busy = true;
            StartCoroutine(ReturnToOffice(cassette));
        }

        private IEnumerator ReturnToOffice(CassetteDefinitionSO cassette)
        {
            if (!Application.CanStreamedLevelBeLoaded(SceneNames.Office))
            {
                Debug.LogError($"[CassetteReturnStub] '{SceneNames.Office}' Build Settings'te yok (Jam > Setup > 5).", this);
                busy = false;
                yield break;
            }

            if (timeline != null && cassette != null)
            {
                StoryBeat ret = StoryBeats.Return(cassette.Id);
                if (timeline.CurrentBeat < ret) timeline.AdvanceTo(ret);
            }

            Scene cassetteScene = gameObject.scene;
            Scene office = SceneManager.GetSceneByName(SceneNames.Office);
            bool wasLoaded = office.isLoaded;
            if (!wasLoaded)
            {
                yield return SceneManager.LoadSceneAsync(SceneNames.Office, LoadSceneMode.Additive);
                office = SceneManager.GetSceneByName(SceneNames.Office);
            }

            Debug.Log($"[CassetteReturnStub] Kaset bitti → Office_3D, beat = {(timeline != null ? timeline.CurrentBeat.ToString() : "?")} (geçici; B-03 gelince SceneFlowController yapacak)", this);
            SceneManager.SetActiveScene(office);
            if (wasLoaded && officeActiveChanged != null) officeActiveChanged.Raise(true);
            SceneManager.UnloadSceneAsync(cassetteScene); // bu obje de kapanır; son adım
        }
    }
}
