using System.Linq;
using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using U = Jam.Shell.Setup.ShellSetupUtil;

namespace Jam.Shell.Setup
{
    /// <summary>
    /// _Boot sahnesini kurar (B-03): GameBootstrap, SceneFlowController, AudioManager, tek EventSystem ve
    /// UIRoot (PF_DialogueUI 100, PF_OsdUI 100, PF_VhsTransition 200, PF_PauseMenu 300). Sahne bizim; her çalıştırmada sıfırdan kurulur.
    /// Bitince açık olan sahneye geri döner.
    /// </summary>
    internal static class BootSceneBuilder
    {
        public const string ContinueEvent = "EVT_ContinueRequested";

        private const string BootPath = U.Root + "/Scenes/_Boot.unity";
        private const string TimelinePath = U.Root + "/ScriptableObjects/State/TimelineState.asset";

        [MenuItem(U.Menu + "_Boot Sahnesini Kur (B-03)", priority = 0)]
        private static void Menu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { U.Error("Önce Play'den çık."); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string previous = SceneManager.GetActiveScene().path;
            if (!Build()) return;
            if (!string.IsNullOrEmpty(previous) && previous != BootPath) EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
            U.Log("_Boot hazır. Hangi sahnede Play'e basarsan bas _Boot otomatik eklenir. " +
                  "Ofisten kasete giriş testi: Office_3D'de Play → Jam > Shell > Test (Play'de) > Kaset 1'e gir.");
        }

        /// <summary>Prefab'ları ve _Boot sahnesini kurar. Çağıran, açık sahnelerin kaydedildiğinden emin olmalı.</summary>
        public static bool Build()
        {
            if (!DialogueUiBuilder.Build() || !VhsUiBuilder.Build() || !PauseUiBuilder.Build()) return false;

            Scene scene = EditorSceneManager.OpenScene(BootPath, OpenSceneMode.Single);
            foreach (GameObject old in scene.GetRootGameObjects()) Object.DestroyImmediate(old);

            // Asset'ler sahne açıldıktan sonra yüklenir (OpenScene kullanılmayanları bellekten atar).
            var timeline = U.Load<TimelineStateSO>(TimelinePath);
            var inputLock = U.Load<InputLockSO>(U.InputLockPath);

            Transform ui = new GameObject("UIRoot").transform;
            Instantiate(DialogueUiBuilder.PrefabPath, ui);
            Instantiate(VhsUiBuilder.OsdPath, ui);
            var vhs = Instantiate(VhsUiBuilder.VhsPath, ui).GetComponent<VhsTransition>();
            Instantiate(PauseUiBuilder.PrefabPath, ui);

            var bootstrap = new GameObject("GameBootstrap").AddComponent<GameBootstrap>();
            var flow = new GameObject("SceneFlow").AddComponent<SceneFlowController>();
            var audio = new GameObject("AudioManager").AddComponent<AudioManager>();

            U.Set(bootstrap, "timeline", timeline);
            U.Set(bootstrap, "inputLock", inputLock);
            U.SetArray(bootstrap, "cassettes", Cassettes());
            U.Set(bootstrap, "flow", flow);

            U.Set(flow, "timeline", timeline);
            U.Set(flow, "inputLock", inputLock);
            U.Set(flow, "bootstrap", bootstrap);
            U.Set(flow, "vhs", vhs);
            U.Set(flow, "newGameRequested", U.Evt<GameEventSO>("EVT_NewGameRequested"));
            U.Set(flow, "continueRequested", MenuKit.EnsureGameEvent(ContinueEvent));
            U.Set(flow.gameObject.AddComponent<SaveRecorder>(), "beatChanged", U.Evt<StoryBeatEventSO>("EVT_BeatChanged"));
            U.Set(flow, "gameFinished", U.Evt<GameEventSO>("EVT_GameFinished"));
            U.Set(flow, "creditsRequested", U.Evt<GameEventSO>("EVT_CreditsRequested"));
            U.Set(flow, "cassetteEnterRequested", U.Evt<CassetteEventSO>("EVT_CassetteEnterRequested"));
            U.Set(flow, "cassetteCompleted", U.Evt<CassetteEventSO>("EVT_CassetteCompleted"));
            U.Set(flow, "officeActiveChanged", U.Evt<BoolEventSO>("EVT_OfficeActiveChanged"));
            U.Set(flow, "timeWarp", U.Evt<FloatEventSO>("EVT_TimeWarp"));
            U.Set(flow, "playMusic", U.Evt<AudioCueEventSO>("EVT_PlayMusic"));

            AudioMixer mixer = FindMixer();
            U.Set(audio, "mixer", mixer);
            U.Set(audio, "playSfx", U.Evt<AudioCueEventSO>("EVT_PlaySfx"));
            U.Set(audio, "playMusic", U.Evt<AudioCueEventSO>("EVT_PlayMusic"));
            U.Set(audio, "timeWarp", U.Evt<FloatEventSO>("EVT_TimeWarp"));
            U.Set(audio, "dialogueRequested", U.Evt<StringEventSO>("EVT_DialogueRequested"));
            U.Set(audio, "dialogueFinished", U.Evt<StringEventSO>("EVT_DialogueFinished"));
            U.Set(audio, "musicVolume", MenuKit.EnsureFloatEvent(MenuKit.MusicVolumeEvent));
            U.Set(audio, "sfxVolume", MenuKit.EnsureFloatEvent(MenuKit.SfxVolumeEvent));
            if (mixer == null) U.Log("Audio/Mixers altında mikser yok: AudioManager sesleri doğrudan ayarlayacak (pitch, kısma çalışır).");

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return true;
        }

        private static GameObject Instantiate(string prefabPath, Transform parent)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            return instance;
        }

        private static Object[] Cassettes()
        {
            return AssetDatabase.FindAssets("t:CassetteDefinitionSO", new[] { U.Root + "/ScriptableObjects/Cassettes" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<CassetteDefinitionSO>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(c => c != null)
                .OrderBy(c => (int)c.Id)
                .Cast<Object>()
                .ToArray();
        }

        private static AudioMixer FindMixer()
        {
            string guid = AssetDatabase.FindAssets("t:AudioMixer", new[] { U.Root + "/Audio/Mixers" }).FirstOrDefault();
            return guid == null ? null : AssetDatabase.LoadAssetAtPath<AudioMixer>(AssetDatabase.GUIDToAssetPath(guid));
        }
    }
}
