using Jam.Core.Data;
using Jam.Core.State;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Shell
{
    /// <summary>
    /// _Boot sahnesinin başlatıcısı (B-03). BootLoader _Boot'u AfterSceneLoad'da eklediği için Start'ta diğer sahneler hazırdır.
    /// Yüklü sahneye bakarak başlangıç beat'ini seçer: kaset → Playing(n), ofis → EditorStartBeat, menü → None,
    /// yalnız _Boot (gerçek build) → ana menüyü yükler. Sandbox/test sahneleri → None, akış başlatılmaz.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private CassetteDefinitionSO[] cassettes;
        [SerializeField] private SceneFlowController flow;

        private void Awake()
        {
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (inputLock == null) Debug.LogError($"{name}: inputLock atanmamış", this);
            if (flow == null) Debug.LogError($"{name}: flow atanmamış", this);
        }

        private void Start()
        {
            if (inputLock != null) inputLock.ResetRuntime();
            if (timeline == null || flow == null) return;

            if (cassettes != null)
            {
                foreach (CassetteDefinitionSO cassette in cassettes)
                {
                    if (cassette == null || !SceneOps.IsLoaded(cassette.SceneName)) continue;
                    timeline.ResetRuntime(StoryBeats.Playing(cassette.Id));
                    flow.AdoptCassette(cassette);
                    return;
                }
            }

            if (SceneOps.IsLoaded(SceneNames.Office))
            {
                timeline.ResetRuntime(timeline.EditorStartBeat);
                flow.AdoptOffice();
                return;
            }

            timeline.ResetRuntime(StoryBeat.None);
            if (SceneOps.IsLoaded(SceneNames.MainMenu)) return;

            // Yalnız _Boot yüklüyse gerçek oyun açılışı: menüye git. Başka bir sahne (Sandbox/Test_UI) varsa ona dokunma.
            if (SceneManager.sceneCount == 1) flow.LoadMainMenu();
        }

        /// <summary>Hikâyeyi baştan başlatır (yeni oyun / final). Yalnız SceneFlowController çağırır.</summary>
        public void ResetStory()
        {
            if (inputLock != null) inputLock.ResetRuntime();
            if (timeline != null) timeline.ResetRuntime(StoryBeat.None);
        }
    }
}
