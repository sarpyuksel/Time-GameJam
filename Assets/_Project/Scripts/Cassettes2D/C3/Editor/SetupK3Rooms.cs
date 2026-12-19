using Jam.Core.Events;
using Jam.Core.State;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Cassettes2D.C3.Editor
{
    /// <summary>
    /// Jam > K3 > Oda İskeleti (v2): Cassette_3.unity içine 4 oda, kazma/fosil sistemi,
    /// köşe fosil çubuğu, muhafızlar, safari örtüsü, parallax ve TestPlayer kurar.
    /// </summary>
    internal static class SetupK3Rooms
    {
        private const string ScenePath = "Assets/_Project/Scenes/Cassette_3.unity";
        private const string EventsDir = "Assets/_Project/ScriptableObjects/Events/";
        private const string EraChangedPath = EventsDir + "EVT_EraChanged.asset";
        private const string TimeWarpPath = EventsDir + "EVT_TimeWarp.asset";
        private const string PlaySfxPath = EventsDir + "EVT_PlaySfx.asset";
        private const string OsdPath = EventsDir + "EVT_OsdTextRequested.asset";
        private const string FossilCollectedPath = EventsDir + "EVT_FossilCollected.asset";
        private const string InputLockPath = "Assets/_Project/ScriptableObjects/State/InputLock.asset";
        private const float CameraOrthoSize = 8.4375f;

        [MenuItem("Jam/K3/Oda İskeleti")]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogError("[Jam/K3] Play modundayken çalıştırılamaz."); return; }

            int ground = LayerMask.NameToLayer("Ground2D");
            int ancient = LayerMask.NameToLayer("EraAncient");
            int ruined = LayerMask.NameToLayer("EraRuined");
            int playerLayer = LayerMask.NameToLayer("Player2D");
            if (ground < 0 || ancient < 0 || ruined < 0 || playerLayer < 0
                || !HasSorting("Background") || !HasSorting("Ground") || !HasSorting("Props")
                || !HasSorting("Player") || !HasSorting("Foreground") || !HasSorting("UIWorld"))
            {
                Debug.LogError("[Jam/K3] Gerekli layer veya sorting layer eksik. Önce 'Jam > Setup > 2' çalıştır.");
                return;
            }

            if (string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(ScenePath)))
            {
                Debug.LogError($"[Jam/K3] Sahne bulunamadı: {ScenePath}. Önce 'Jam > Setup > 5' çalıştır.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            var eraChanged = AssetDatabase.LoadAssetAtPath<BoolEventSO>(EraChangedPath);
            var timeWarp = AssetDatabase.LoadAssetAtPath<FloatEventSO>(TimeWarpPath);
            var playSfx = AssetDatabase.LoadAssetAtPath<AudioCueEventSO>(PlaySfxPath);
            var osd = AssetDatabase.LoadAssetAtPath<StringEventSO>(OsdPath);
            var inputLock = AssetDatabase.LoadAssetAtPath<InputLockSO>(InputLockPath);
            IntEventSO fossilCollected = EnsureFossilCollectedEvent();
            if (eraChanged == null || timeWarp == null || playSfx == null || osd == null || inputLock == null)
            {
                Debug.LogError("[Jam/K3] Event/State asset'leri eksik. Önce 'Jam > Setup > 3' çalıştır.");
                return;
            }

            Sprite sq = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            Sprite circ = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            if (sq == null) { Debug.LogError("[Jam/K3] Builtin UISprite.psd bulunamadı."); return; }

            GameObject root = EnsureRoot(scene, "LVL_C3_Graybox");
            root.transform.position = Vector3.zero;
            K3GrayboxBuilder.ClearChildren(root.transform);

            Camera cam = EnsureCamera(scene);
            GameObject player = EnsureRoot(scene, "TestPlayer");
            var b = new K3GrayboxBuilder(sq, circ, ground, ancient, ruined, playerLayer, eraChanged, playSfx);

            var r1 = b.CreateRoom(root.transform, 1, new Vector3(0f, 0f, 0f),
                K3RoomLayouts.Room1Shared, K3RoomLayouts.Room1Ancient, K3RoomLayouts.Room1Ruined);
            var r2 = b.CreateRoom(root.transform, 2, new Vector3(120f, 0f, 0f),
                K3RoomLayouts.Room2Shared, K3RoomLayouts.Room2Ancient, K3RoomLayouts.Room2Ruined);
            var r3 = b.CreateRoom(root.transform, 3, new Vector3(230f, 0f, 0f),
                K3RoomLayoutsUpper.Room3Shared, K3RoomLayoutsUpper.Room3Ancient, K3RoomLayoutsUpper.Room3Ruined);
            var r4 = b.CreateRoom(root.transform, 4, new Vector3(360f, 0f, 0f),
                K3RoomLayoutsUpper.Room4Shared, K3RoomLayoutsUpper.Room4Ancient, K3RoomLayoutsUpper.Room4Ruined, true);

            FossilTracker tracker = K3HudAndGateBuilder.BuildTracker(root.transform, fossilCollected, osd);
            FossilBarHud hud = K3HudAndGateBuilder.BuildHud(cam, b, fossilCollected, tracker);

            K3RoomWiring.PopulateRooms(b, r1, r2, r3, r4, tracker, hud, fossilCollected, osd, player.transform);

            K3EnvironmentBuilder.DecorateRoom1(b, r1);
            K3EnvironmentBuilder.DecorateRoom2(b, r2);
            K3EnvironmentBuilder.DecorateRoom3(b, r3);
            K3EnvironmentBuilder.DecorateRoom4(b, r4);
            K3EnvironmentBuilder.BuildParallaxAndAmbience(root.transform, b, cam, r1.Variant);

            K3PuzzleBuilder.BuildTestPlayer(player, b, new[] { r1.Variant, r2.Variant, r3.Variant, r4.Variant }, timeWarp, inputLock, cam.transform);

            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("[Jam/K3] Oda iskeleti v2 hazır (kaydedilmedi, Ctrl+S).");
        }

        private static IntEventSO EnsureFossilCollectedEvent()
        {
            var asset = AssetDatabase.LoadAssetAtPath<IntEventSO>(FossilCollectedPath);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<IntEventSO>();
            AssetDatabase.CreateAsset(asset, FossilCollectedPath);
            AssetDatabase.SaveAssets();
            return asset;
        }

        private static Camera EnsureCamera(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                Camera existing = root.GetComponentInChildren<Camera>(true);
                if (existing != null) return existing;
            }
            GameObject camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            camGo.transform.position = new Vector3(10f, 4f, -10f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = CameraOrthoSize; cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.AddComponent<AudioListener>();
            return cam;
        }

        private static GameObject EnsureRoot(Scene scene, string name)
        {
            foreach (GameObject root in scene.GetRootGameObjects()) if (root.name == name) return root;
            return new GameObject(name);
        }

        private static bool HasSorting(string name)
        {
            foreach (SortingLayer l in SortingLayer.layers) if (l.name == name) return true;
            return false;
        }
    }
}
