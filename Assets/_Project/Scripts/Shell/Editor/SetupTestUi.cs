using Jam.Core.Events;
using Jam.Core.State;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using U = Jam.Shell.Setup.ShellSetupUtil;

namespace Jam.Shell.Setup
{
    /// <summary>
    /// B-02 test sahnesi: Test_UI'ı sıfırdan kurar (kamera + PF_DialogueUI). Play'deyken Jam > Shell > Test menüsü
    /// konuşmaları tetikler; Test_UI açıkken InputLock ve DialogueFinished olayları Console'a yazılır.
    /// </summary>
    [InitializeOnLoad]
    internal static class SetupTestUi
    {
        private const string ScenePath = U.Root + "/Scenes/Sandbox/Test_UI.unity";
        private const string TestMenu = U.Menu + "Test (Play'de)/";

        private static StringEventSO finished;
        private static InputLockSO inputLock;

        static SetupTestUi()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        [MenuItem(U.Menu + "Test_UI Sahnesini Kur", priority = 2)]
        private static void Setup()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { U.Error("Önce Play'den çık."); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!DialogueUiBuilder.Build()) return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            foreach (GameObject old in scene.GetRootGameObjects()) Object.DestroyImmediate(old);

            var cameraGo = new GameObject("Main Camera");
            var cam = cameraGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = UiKit.Hex("#3B2519"); // masa ahşabı: UI'ın okunurluğunu koyu zeminde görmek için
            cam.orthographic = true;
            cameraGo.AddComponent<AudioListener>();

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(DialogueUiBuilder.PrefabPath);
            PrefabUtility.InstantiatePrefab(prefab, scene);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            U.Log("Test_UI hazır. Play'e bas, sonra Jam > Shell > Test (Play'de) menüsünden bir konuşma seç. " +
                  "Space / E / sol tık: yazıyı tamamla → sonraki satır.");
        }

        [MenuItem(TestMenu + "SMS: a1_elevator_sms")] private static void TestSms() => Request("a1_elevator_sms");
        [MenuItem(TestMenu + "Diyalog: a1_coworker")] private static void TestDialogue() => Request("a1_coworker");

        [MenuItem(TestMenu + "Peş peşe iki istek (SMS + diyalog)")]
        private static void TestQueue()
        {
            Request("a1_elevator_sms");
            Request("a1_coworker");
        }

        [MenuItem(TestMenu + "Bilinmeyen id (akış kilitlenmemeli)")] private static void TestUnknown() => Request("yok_boyle_bir_id");

        [MenuItem(TestMenu + "Etkileşim yazısını göster")]
        private static void TestPromptShow() => Prompt("[E] Türkçe: ğ ş ı İ ö ç ü");

        [MenuItem(TestMenu + "Etkileşim yazısını gizle")]
        private static void TestPromptHide() => Prompt(string.Empty);

        private static void Request(string id)
        {
            if (!InPlayMode()) return;
            U.Log($"İstek → {id}");
            U.Evt<StringEventSO>("EVT_DialogueRequested")?.Raise(id);
        }

        private static void Prompt(string text)
        {
            if (InPlayMode()) U.Evt<StringEventSO>("EVT_InteractPromptChanged")?.Raise(text);
        }

        // Menüler hep tıklanabilir; Play dışında yalnız uyarı yazar (gri menü kafa karıştırıyordu).
        private static bool InPlayMode()
        {
            if (EditorApplication.isPlaying) return true;
            U.Error("Test menüleri yalnız Play'deyken çalışır: önce Play'e bas (Test_UI sahnesi açıkken).");
            return false;
        }

        // --- Kabul kriteri gözlemi: kilit ve Finished olayları Console'da ---
        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.EnteredPlayMode && SceneManager.GetSceneByPath(ScenePath).isLoaded)
            {
                finished = AssetDatabase.LoadAssetAtPath<StringEventSO>($"{U.Events}/EVT_DialogueFinished.asset");
                inputLock = AssetDatabase.LoadAssetAtPath<InputLockSO>(U.InputLockPath);
                if (finished != null) finished.Raised += LogFinished;
                if (inputLock != null) inputLock.Changed += LogLock;
            }
            else if (change == PlayModeStateChange.ExitingPlayMode)
            {
                if (finished != null) finished.Raised -= LogFinished;
                if (inputLock != null) inputLock.Changed -= LogLock;
                finished = null;
                inputLock = null;
            }
        }

        private static void LogFinished(string id) => U.Log($"DialogueFinished ← {id}");

        private static void LogLock(bool locked) => U.Log(locked ? "InputLock: KİLİTLİ" : "InputLock: açık");
    }
}
