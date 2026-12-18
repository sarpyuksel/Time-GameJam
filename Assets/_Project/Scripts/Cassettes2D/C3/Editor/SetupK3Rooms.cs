using Jam.Core.Events;
using Jam.Core.State;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Cassettes2D.C3.Editor
{
    /// <summary>
    /// Jam > K3 > Oda İskeleti: Cassette_3.unity içine 3 oda graybox, çağ varyantları, bulmaca objeleri,
    /// oda geçiş portalları ve TestPlayer kurar. İdempotenttir; sahneyi kaydetmez, dirty bırakır.
    /// </summary>
    internal static class SetupK3Rooms
    {
        private const string ScenePath = "Assets/_Project/Scenes/Cassette_3.unity";
        private const string EraChangedPath = "Assets/_Project/ScriptableObjects/Events/EVT_EraChanged.asset";
        private const string TimeWarpPath = "Assets/_Project/ScriptableObjects/Events/EVT_TimeWarp.asset";
        private const string PlaySfxPath = "Assets/_Project/ScriptableObjects/Events/EVT_PlaySfx.asset";
        private const string InputLockPath = "Assets/_Project/ScriptableObjects/State/InputLock.asset";
        private const float CameraOrthoSize = 8.4375f; // 270 / 2 / 16

        [MenuItem("Jam/K3/Oda İskeleti")]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("[Jam/K3] Play modundayken Oda İskeleti çalıştırılamaz. Önce Play'i durdur.");
                return;
            }

            int groundLayer = LayerMask.NameToLayer("Ground2D");
            int ancientLayer = LayerMask.NameToLayer("EraAncient");
            int ruinedLayer = LayerMask.NameToLayer("EraRuined");
            int playerLayer = LayerMask.NameToLayer("Player2D");
            if (groundLayer < 0 || ancientLayer < 0 || ruinedLayer < 0 || playerLayer < 0
                || !HasSortingLayer("Ground") || !HasSortingLayer("Player"))
            {
                Debug.LogError("[Jam/K3] Gerekli layer (Ground2D, EraAncient, EraRuined, Player2D) veya sorting layer (Ground, Player) eksik. Önce 'Jam > Setup > 2' çalıştır.");
                return;
            }

            if (string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(ScenePath)))
            {
                Debug.LogError($"[Jam/K3] Sahne bulunamadı: {ScenePath}. Önce 'Jam > Setup > 5' çalıştır.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            // SO asset'leri OpenScene'den SONRA yüklenir; sahne değişimi önceden yüklenen asset'leri unload edebilir.
            var eraChanged = AssetDatabase.LoadAssetAtPath<BoolEventSO>(EraChangedPath);
            var timeWarp = AssetDatabase.LoadAssetAtPath<FloatEventSO>(TimeWarpPath);
            var playSfx = AssetDatabase.LoadAssetAtPath<AudioCueEventSO>(PlaySfxPath);
            var inputLock = AssetDatabase.LoadAssetAtPath<InputLockSO>(InputLockPath);
            if (eraChanged == null || timeWarp == null || playSfx == null || inputLock == null)
            {
                Debug.LogError("[Jam/K3] Event/State asset'leri eksik (EVT_EraChanged, EVT_TimeWarp, EVT_PlaySfx, InputLock). Önce 'Jam > Setup > 3' çalıştır.");
                return;
            }

            Sprite sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            if (sprite == null)
            {
                Debug.LogError("[Jam/K3] Builtin UISprite.psd bulunamadı.");
                return;
            }

            GameObject root = EnsureRoot(scene, "LVL_C3_Graybox");
            root.transform.position = Vector3.zero;

            var builder = new K3GrayboxBuilder(sprite, groundLayer, ancientLayer, ruinedLayer, eraChanged, playSfx);
            var r1 = builder.BuildRoom1(root.transform);
            var r2 = builder.BuildRoom2(root.transform);
            var r3 = builder.BuildRoom3(root.transform);

            K3PuzzleBuilder.ConfigurePortal(builder, r1.exit, r2.checkpoint, new Vector2(1.5f, 2.5f), true, playSfx);
            K3PuzzleBuilder.ConfigurePortal(builder, r2.exit, r3.checkpoint, new Vector2(1.5f, 2.5f), true, playSfx);
            K3PuzzleBuilder.ConfigurePortal(builder, r3.exit, r1.checkpoint, new Vector2(1.5f, 2.5f), true, playSfx);
            K3PuzzleBuilder.ConfigurePortal(builder, r3.pitRecovery, r3.checkpoint, new Vector2(72f, 1.5f), false, playSfx);

            Camera cam = EnsureCamera(scene);
            GameObject player = EnsureRoot(scene, "TestPlayer");
            K3PuzzleBuilder.BuildTestPlayer(player, builder, playerLayer, ancientLayer, ruinedLayer,
                new[] { r1.variant, r2.variant, r3.variant }, eraChanged, timeWarp, playSfx, inputLock, cam.transform);

            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("[Jam/K3] Oda iskeleti hazır (kaydedilmedi, Ctrl+S).");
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
            cam.orthographic = true;
            cam.orthographicSize = CameraOrthoSize;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.11f, 0.10f, 0.13f, 1f);
            camGo.AddComponent<AudioListener>();
            return cam;
        }

        private static GameObject EnsureRoot(Scene scene, string name)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.name == name) return root;
            return new GameObject(name);
        }

        private static bool HasSortingLayer(string name)
        {
            foreach (SortingLayer layer in SortingLayer.layers)
                if (layer.name == name) return true;
            return false;
        }
    }
}
