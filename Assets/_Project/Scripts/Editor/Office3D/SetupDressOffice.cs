using Jam.Core.Events;
using Jam.Core.State;
using Jam.Editor.Setup;
using Jam.Office3D.Director;
using Jam.Office3D.Interactables;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// "Ofisi Giydir": ENV_Office'i kurar ve Prefabs/Environment/ENV_Office.prefab olarak kaydeder; graybox'ı silmez,
    /// kapatır (etkileşimli GB objeleri collider + Interactable layer ile kalır, yalnız görünmez olur). Kapı/saat/chore
    /// görsellerini ENV'ye bağlar, atmosferi ve post-FX'i uygular. İlk geçiş Sarp'ın oturumu; sonrası Faruk'un prefab'ı.
    /// </summary>
    internal static class SetupDressOffice
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";
        private const string PrefabPath = JamSetupPaths.Root + "/Prefabs/Environment/ENV_Office.prefab";
        private const string BeatChangedPath = JamSetupPaths.Events + "/EVT_BeatChanged.asset";
        private const string CassetteName = "GB_Cassette1";

        [MenuItem(JamSetupUtil.MenuRoot + "14 - Ofisi Giydir (ENV_Office)", priority = 114)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (PS1MaterialLibrary.Shader == null)
            {
                JamSetupUtil.Error($"Shader bulunamadı: {PS1MaterialLibrary.ShaderName}. Settings/Rendering/PS1/PS1_Lit.shader derlendi mi?");
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject sceneRoot = PlayerRigBuilder.Find(scene, null, "OfficeSceneRoot");
            Transform officeRoot = sceneRoot != null ? sceneRoot.transform.Find("OfficeRoot") : null;
            Transform graybox = officeRoot != null ? officeRoot.Find("Graybox") : null;
            if (graybox == null)
            {
                JamSetupUtil.Error("Office_3D'de OfficeRoot/Graybox yok. Önce 9, 10 ve 13 numaralı menüleri çalıştır.");
                return;
            }

            CityTextureGenerator.EnsureTexture();
            KenneyMaterialRemap.Run();
            GameObject env = EnsureEnv(officeRoot);
            if (env == null) return;

            HideGraybox(graybox);
            Rewire(sceneRoot.transform, graybox, env);
            var timeline = AssetDatabase.LoadAssetAtPath<TimelineStateSO>(JamSetupPaths.TimelineState);
            var beatChanged = AssetDatabase.LoadAssetAtPath<StoryBeatEventSO>(BeatChangedPath);
            Camera cam = officeRoot.Find("Player") != null ? officeRoot.Find("Player").GetComponentInChildren<Camera>(true) : null;
            OfficeAtmosphereBuilder.Apply(officeRoot, env, cam, timeline, beatChanged);
            OfficeVolumeProfiles.ApplyArtPass();
            SetupPS1Materials.ConvertScene(sceneRoot.transform);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            JamSetupUtil.Log("Ofis giydirildi: ENV_Office + PS1_Lit + sis/ışık/post-FX. Play ile asansör, koridor ve masayı kontrol et.");
        }

        private static GameObject EnsureEnv(Transform officeRoot)
        {
            Transform existing = officeRoot.Find(OfficeDressingBuilder.RootName);
            bool prefabExists = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null;
            if (prefabExists)
            {
                int choice = EditorUtility.DisplayDialogComplex("ENV_Office zaten var",
                    "ENV_Office.prefab var. Yeniden üretirsen Faruk'un prefab üzerindeki değişiklikleri gider.",
                    "Yalnız bağla", "Vazgeç", "Yeniden üret");
                if (choice == 1) return null;
                if (choice == 0)
                {
                    if (existing != null) return existing.gameObject;
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
                    return (GameObject)PrefabUtility.InstantiatePrefab(prefab, officeRoot);
                }
            }
            if (existing != null) Object.DestroyImmediate(existing.gameObject);

            JamSetupUtil.EnsureFolder(System.IO.Path.GetDirectoryName(PrefabPath)?.Replace('\\', '/'));
            GameObject env = OfficeDressingBuilder.Build(officeRoot);
            PrefabUtility.SaveAsPrefabAssetAndConnect(env, PrefabPath, InteractionMode.AutomatedAction);
            JamSetupUtil.Log($"Kaydedildi: {PrefabPath}");
            return env;
        }

        /// <summary>Etkileşimli GB objeleri açık kalır ama görünmez; diğerleri kapanır. Kaset kutusu görünür kalır.</summary>
        private static void HideGraybox(Transform graybox)
        {
            int interactable = LayerMask.NameToLayer("Interactable");
            foreach (Transform child in graybox)
            {
                bool keep = child.gameObject.layer == interactable || child.name == CassetteName;
                if (!keep)
                {
                    child.gameObject.SetActive(false);
                    continue;
                }
                if (child.TryGetComponent(out MeshRenderer r)) r.enabled = child.name == CassetteName;
            }
        }

        private static void Rewire(Transform sceneRoot, Transform graybox, GameObject env)
        {
            Transform act1 = sceneRoot.Find("OfficeRoot/Act1");
            ElevatorDoors doors = act1 != null ? act1.GetComponentInChildren<ElevatorDoors>(true) : null;
            if (doors != null)
            {
                var so = new SerializedObject(doors);
                so.FindProperty("leftDoor").objectReferenceValue = env.transform.Find("Elevator/Door_L");
                so.FindProperty("rightDoor").objectReferenceValue = env.transform.Find("Elevator/Door_R");
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            WallClockDisplay clock = act1 != null ? act1.GetComponentInChildren<WallClockDisplay>(true) : null;
            var segments = env.GetComponentInChildren<SevenSegmentDisplay>(true);
            if (clock != null && segments != null)
            {
                var so = new SerializedObject(clock);
                so.FindProperty("segmentDisplay").objectReferenceValue = segments;
                so.ApplyModifiedPropertiesWithoutUndo();
                if (clock.TryGetComponent(out TextMeshPro text)) text.enabled = false;
            }

            foreach (ChoreInteractable chore in graybox.GetComponentsInChildren<ChoreInteractable>(true))
            {
                Transform visual = env.transform.Find("Props/" + chore.name.Replace("GB_", ""));
                if (visual == null) continue;
                var so = new SerializedObject(chore);
                SerializedProperty list = so.FindProperty("fadeRenderers");
                Renderer[] renderers = visual.GetComponentsInChildren<Renderer>(true);
                list.arraySize = renderers.Length;
                for (int i = 0; i < renderers.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = renderers[i];
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}
