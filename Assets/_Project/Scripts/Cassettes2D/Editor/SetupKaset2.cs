using Jam.Core.Events;
using Jam.Core.State;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using U = Jam.Cassettes2D.Setup.K1SetupUtil;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// Kaset 2 "Sanat Atölyesi"ni Cassette_2 sahnesine kurar (B-06; Paint Press'ten Unity'ye çevrildi, zorlaştırıldı).
    /// Sahnedeki her şeyi silip yeniden kurar: kamera, 1920×1080 Overlay canvas (Sort Order 10), oyun + görünümler,
    /// katalog/yazı asset'leri ve Controls_2D_UI → Press haritası. Sprite'lar ilk çalıştırmada çizilir.
    /// </summary>
    internal static class SetupKaset2
    {
        private const string ScenePath = U.Root + "/Scenes/Cassette_2.unity";

        [MenuItem("Jam/Kaset 2/Baskı Oyununu Kur (Cassette_2)", priority = 1)]
        private static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { U.Error("Önce Play'den çık."); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            K2PressContent.EnsureControls();
            K2PressContent.Catalog();
            K2PressContent.Texts();

            // Sahne açılınca bellekteki asset'ler boşaltılabilir: referansları açıldıktan sonra diskten al.
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var catalog = U.Load<PressCatalogSO>(K2PressContent.CatalogPath);
            var texts = U.Load<PressTextsSO>(K2PressContent.TextsPath);
            foreach (GameObject old in scene.GetRootGameObjects()) Object.DestroyImmediate(old);

            var root = new GameObject("K2_Press");
            SceneManager.MoveGameObjectToScene(root, scene);
            Camera(root.transform);
            // Sahne 1920×1080 sabit bir çerçevede (Stage) kurulur; geniş/dar ekranda çerçeve sığar, zemin taşar.
            Transform canvas = K2Ui.At(Canvas(root.transform), "Stage", 0f, 0f, 1280f, 720f);

            var game = root.AddComponent<PressGame>();
            var hints = root.AddComponent<PressHints>();
            U.Set(hints, "game", game);
            var dock = canvas.gameObject.AddComponent<PressDockView>();

            K2PressStation.Background(canvas);
            K2PressStation.Belt(canvas, game, root.transform);
            PressSplash splash = K2PressPanels.Splash(canvas, root.transform);
            RectTransform paper = K2PressStation.Board(canvas, game, hints, splash, dock, root.transform);
            U.Set(splash, "origin", paper);
            K2Ui.Bleed(K2Ui.Img(K2Ui.Stretch(canvas, "Vignette"), K2PressArt.Vignette, K2Ui.Hex("#000000", 0.35f)).rectTransform);
            K2PressStation.Ticket(canvas, game, hints, texts, root.transform);
            K2PressPanels.Dock(canvas, dock, game, texts);
            canvas.Find("Fx").SetAsLastSibling(); // damlalar her şeyin üstünde
            K2PressPanels.Hud(canvas, game, texts, root.transform);
            K2PressPanels.TaskBar(canvas, game, texts, root.transform);
            K2PressPanels.Cards(canvas, game, texts, root.transform);
            PressFinale finale = K2PressPanels.Finale(canvas, game);

            U.Set(game, "catalog", catalog);
            U.Set(game, "finale", finale);
            Audio(root, game);
            Input(root, game);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Selection.activeGameObject = root;
            U.Log("Cassette_2 hazır (Sanat Atölyesi). Play: 1-7 mürekkep, Q-I kalıp, Boşluk bas, Enter teslim, Geri Sil temizle.");
        }

        private static void Camera(Transform root)
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(0f, 0f, -10f);
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = K2Ui.Hex("#140e0c");
            go.AddComponent<AudioListener>();
        }

        private static Transform Canvas(Transform root)
        {
            var go = new GameObject("PressCanvas", typeof(RectTransform));
            go.transform.SetParent(root, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            go.AddComponent<GraphicRaycaster>();
            return go.transform;
        }

        private static void Audio(GameObject root, PressGame game)
        {
            var audio = root.AddComponent<PressAudio>();
            U.Set(audio, "game", game);
            U.Set(audio, "playSfx", U.Evt<AudioCueEventSO>("EVT_PlaySfx"));
        }

        private static void Input(GameObject root, PressGame game)
        {
            var input = root.AddComponent<PressInput>();
            U.Set(input, "game", game);
            U.Set(input, "inputLock", U.Load<InputLockSO>(U.Root + "/ScriptableObjects/State/InputLock.asset"));
            U.Set(input, "inkAction", SetupControls2D.Ref("Press/Ink"));
            U.Set(input, "stencilAction", SetupControls2D.Ref("Press/Stencil"));
            U.Set(input, "stampAction", SetupControls2D.Ref("Press/Stamp"));
            U.Set(input, "deliverAction", SetupControls2D.Ref("Press/Deliver"));
            U.Set(input, "clearAction", SetupControls2D.Ref("Press/Clear"));
        }
    }
}
