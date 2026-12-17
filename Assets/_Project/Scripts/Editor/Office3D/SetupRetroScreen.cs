using Jam.Core.Events;
using Jam.Core.State;
using Jam.Editor.Setup;
using Jam.Office3D.Diagnostics;
using Jam.Office3D.Director;
using Jam.Office3D.Player;
using Jam.Office3D.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// S-02: Office_3D'ye RetroScreen (480×270), Volume'lar + BeatLightPreset, OfficeSceneRoot, F1 HUD ve
    /// Kaset 1 için BeatVisibility örneği kurar. Önce "9 - Office_3D Graybox Kur" çalışmış olmalı. Tekrar çalıştırmak güvenli.
    /// </summary>
    internal static class SetupRetroScreen
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";
        private const string BeatChangedPath = JamSetupPaths.Events + "/EVT_BeatChanged.asset";
        private const string OfficeActivePath = JamSetupPaths.Events + "/EVT_OfficeActiveChanged.asset";
        private const float ScreenAspect = 16f / 9f;
        private const float ClearCameraDepth = -100f;
        private static readonly Vector2 ReferenceResolution = new Vector2(1920f, 1080f);

        [MenuItem(JamSetupUtil.MenuRoot + "10 - Retro Ekran ve Işık Kur (S-02)", priority = 110)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            OfficeVolumeProfiles.Ensure();

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject sceneRootGo = PlayerRigBuilder.Find(scene, null, "OfficeSceneRoot");
            Transform officeRoot = sceneRootGo != null ? sceneRootGo.transform.Find("OfficeRoot") : null;
            Transform player = officeRoot != null ? officeRoot.Find("Player") : null;
            Camera cam = player != null ? player.GetComponentInChildren<Camera>(true) : null;
            if (cam == null)
            {
                JamSetupUtil.Error("Office_3D'de OfficeSceneRoot/OfficeRoot/Player/kamera yok. Önce 'Jam > Setup > 9 - Office_3D Graybox Kur'.");
                return;
            }

            var timeline = AssetDatabase.LoadAssetAtPath<TimelineStateSO>(JamSetupPaths.TimelineState);
            var beatChanged = AssetDatabase.LoadAssetAtPath<StoryBeatEventSO>(BeatChangedPath);
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;

            Canvas canvas = EnsureRetroCanvas(sceneRootGo.transform, cam);
            Camera clearCam = EnsureScreenClearCamera(sceneRootGo.transform);
            OfficeLightingBuilder.Ensure(officeRoot, timeline, beatChanged);
            OfficeLightingBuilder.EnsureCassette1Demo(officeRoot, timeline, beatChanged);
            EnsureSceneRoot(sceneRootGo, officeRoot, player, cam, canvas, clearCam);
            EnsureHud(sceneRootGo.transform, timeline);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            JamSetupUtil.Log("Retro ekran hazır. Play: PS1 görünüm; F1 HUD, PageUp sonraki beat (A2_C1_Return'den itibaren ışık ısınır).");
        }

        private static Canvas EnsureRetroCanvas(Transform sceneRoot, Camera cam)
        {
            GameObject go = Child(sceneRoot, "RetroCanvas");
            var canvas = PlayerRigBuilder.GetOrAdd<Canvas>(go);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            var scaler = PlayerRigBuilder.GetOrAdd<CanvasScaler>(go);
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.matchWidthOrHeight = 0.5f;

            var backdrop = PlayerRigBuilder.GetOrAdd<Image>(Child(go.transform, "Backdrop"));
            backdrop.color = Color.black;
            backdrop.raycastTarget = false;
            Stretch(backdrop.rectTransform);

            GameObject screenGo = Child(go.transform, "Screen");
            var raw = PlayerRigBuilder.GetOrAdd<RawImage>(screenGo);
            raw.raycastTarget = false;
            Stretch(raw.rectTransform);
            var fitter = PlayerRigBuilder.GetOrAdd<AspectRatioFitter>(screenGo);
            fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fitter.aspectRatio = ScreenAspect;

            var retro = PlayerRigBuilder.GetOrAdd<RetroScreen>(go);
            var so = new SerializedObject(retro);
            so.FindProperty("sourceCamera").objectReferenceValue = cam;
            so.FindProperty("screen").objectReferenceValue = raw;
            so.ApplyModifiedPropertiesWithoutUndo();
            return canvas;
        }

        private static void EnsureSceneRoot(GameObject sceneRootGo, Transform officeRoot, Transform player, Camera cam, Canvas canvas, Camera clearCam)
        {
            var root = PlayerRigBuilder.GetOrAdd<OfficeSceneRoot>(sceneRootGo);
            Behaviour[] behaviours =
            {
                player.GetComponent<FirstPersonController>(),
                player.GetComponent<PlayerInteractor>(),
                cam,
                cam.GetComponent<AudioListener>(),
                canvas,
                clearCam,
            };
            var so = new SerializedObject(root);
            so.FindProperty("officeActiveChanged").objectReferenceValue = AssetDatabase.LoadAssetAtPath<BoolEventSO>(OfficeActivePath);
            so.FindProperty("audioRoot").objectReferenceValue = officeRoot;
            SerializedProperty list = so.FindProperty("disableWhileSuspended");
            list.arraySize = behaviours.Length;
            for (int i = 0; i < behaviours.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = behaviours[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>
        /// Ofis kamerası RT'ye çizdiği için ekrana çizen kamera kalmıyor (Editor "No cameras rendering" uyarısı ve
        /// tanımsız arka plan). Hiçbir şey çizmeyen, yalnız ekranı siyaha temizleyen ucuz bir kamera.
        /// </summary>
        private static Camera EnsureScreenClearCamera(Transform sceneRoot)
        {
            GameObject go = Child(sceneRoot, "ScreenClearCamera");
            var cam = PlayerRigBuilder.GetOrAdd<Camera>(go);
            cam.cullingMask = 0;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.depth = ClearCameraDepth;
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = false;
            data.renderShadows = false;
            return cam;
        }

        private static void EnsureHud(Transform sceneRoot, TimelineStateSO timeline)
        {
            var hud = PlayerRigBuilder.GetOrAdd<DebugBeatHud>(Child(sceneRoot, "DebugHud"));
            var so = new SerializedObject(hud);
            so.FindProperty("timeline").objectReferenceValue = timeline;
            so.FindProperty("toggleAction").objectReferenceValue = SetupControls3D.FindReference("Debug/ToggleHud");
            so.FindProperty("nextBeatAction").objectReferenceValue = SetupControls3D.FindReference("Debug/NextBeat");
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static GameObject Child(Transform parent, string objectName)
        {
            Transform t = parent.Find(objectName);
            if (t != null) return t.gameObject;
            var go = new GameObject(objectName);
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
