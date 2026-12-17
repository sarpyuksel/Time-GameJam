using Jam.Core.Events;
using Jam.Core.State;
using Jam.Editor.Setup;
using Jam.Office3D.Diagnostics;
using Jam.Office3D.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// S-01 test sahnesini kurar: zemin, Interactable layer'ında test küpü, FPS oyuncu (CharacterController +
    /// FirstPersonController + PlayerInteractor) ve kamera. Tüm Inspector alanlarını bağlar. Var olanı yeniden oluşturmaz.
    /// </summary>
    internal static class SetupSandboxSarp
    {
        private const string ScenePath = JamSetupPaths.SandboxScenes + "/Sandbox_Sarp.unity";
        private const string FpsConfigPath = JamSetupPaths.Root + "/ScriptableObjects/Config/FpsConfig.asset";
        private const float PlayerHeight = 1.8f;
        private const float PlayerRadius = 0.3f;
        private const float EyeHeight = 1.6f;

        [MenuItem(JamSetupUtil.MenuRoot + "7 - Sandbox_Sarp Kur (S-01)", priority = 107)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            SetupControls3D.Run();
            int created = 0;
            JamSetupUtil.EnsureAsset<FpsConfigSO>(FpsConfigPath, ref created);
            AssetDatabase.SaveAssets();

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            // OpenScene kullanılmayan nesneleri boşaltır: asset'i sahne açıldıktan SONRA diskten yükle.
            var config = AssetDatabase.LoadAssetAtPath<FpsConfigSO>(FpsConfigPath);
            EnsureGround(scene);
            EnsureDebugCube(scene);
            EnsurePlayer(scene, config);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            JamSetupUtil.Log("Sandbox_Sarp hazır. Play'e bas: WASD yürü, fare bak, küpe bakıp E.");
        }

        private static GameObject FindRoot(Scene scene, string objectName)
        {
            foreach (GameObject go in scene.GetRootGameObjects())
            {
                if (go.name == objectName) return go;
            }
            return null;
        }

        private static void EnsureGround(Scene scene)
        {
            if (FindRoot(scene, "Ground") != null) return;
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(3f, 1f, 3f);
            SceneManager.MoveGameObjectToScene(ground, scene);
        }

        private static void EnsureDebugCube(Scene scene)
        {
            GameObject cube = FindRoot(scene, "DebugCube");
            if (cube == null)
            {
                cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.name = "DebugCube";
                cube.layer = LayerMask.NameToLayer("Interactable");
                cube.AddComponent<DebugInteractable>();
                SceneManager.MoveGameObjectToScene(cube, scene);
            }
            // Göz hizasında dursun: düz bakınca etkileşim ışını küpe değsin.
            cube.transform.position = new Vector3(0f, EyeHeight - 0.4f, 3f);
        }

        private static void EnsurePlayer(Scene scene, FpsConfigSO config)
        {
            GameObject player = FindRoot(scene, "Player");
            if (player == null)
            {
                player = new GameObject("Player");
                SceneManager.MoveGameObjectToScene(player, scene);
                player.transform.position = new Vector3(0f, 0.05f, 0f);
            }

            var cc = GetOrAdd<CharacterController>(player);
            cc.height = PlayerHeight;
            cc.radius = PlayerRadius;
            cc.center = new Vector3(0f, PlayerHeight * 0.5f, 0f);

            Transform pivot = player.transform.Find("CameraPivot");
            if (pivot == null)
            {
                pivot = new GameObject("CameraPivot").transform;
                pivot.SetParent(player.transform, false);
                pivot.localPosition = new Vector3(0f, EyeHeight, 0f);
            }
            Camera cam = EnsureCamera(scene, pivot);

            var fps = GetOrAdd<FirstPersonController>(player);
            var interactor = GetOrAdd<PlayerInteractor>(player);
            var inputLock = AssetDatabase.LoadAssetAtPath<InputLockSO>(JamSetupPaths.InputLock);
            var prompt = AssetDatabase.LoadAssetAtPath<StringEventSO>(JamSetupPaths.Events + "/EVT_InteractPromptChanged.asset");

            var fpsSo = new SerializedObject(fps);
            fpsSo.FindProperty("config").objectReferenceValue = config;
            fpsSo.FindProperty("cameraPivot").objectReferenceValue = pivot;
            fpsSo.FindProperty("moveAction").objectReferenceValue = SetupControls3D.FindReference("Player3D/Move");
            fpsSo.FindProperty("lookAction").objectReferenceValue = SetupControls3D.FindReference("Player3D/Look");
            fpsSo.FindProperty("inputLock").objectReferenceValue = inputLock;
            fpsSo.ApplyModifiedPropertiesWithoutUndo();

            var intSo = new SerializedObject(interactor);
            intSo.FindProperty("rayOrigin").objectReferenceValue = cam.transform;
            intSo.FindProperty("interactableMask").intValue = LayerMask.GetMask("Interactable");
            intSo.FindProperty("interactAction").objectReferenceValue = SetupControls3D.FindReference("Player3D/Interact");
            intSo.FindProperty("promptChanged").objectReferenceValue = prompt;
            intSo.FindProperty("inputLock").objectReferenceValue = inputLock;
            intSo.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Sahnedeki Main Camera'yı pivot'un altına taşır; yoksa yenisini oluşturur.</summary>
        private static Camera EnsureCamera(Scene scene, Transform pivot)
        {
            Camera cam = pivot.GetComponentInChildren<Camera>(true);
            if (cam == null)
            {
                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    cam = root.GetComponent<Camera>();
                    if (cam != null) break;
                }
            }
            if (cam == null)
            {
                var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
                cam = go.GetComponent<Camera>();
            }
            cam.transform.SetParent(pivot, false);
            cam.transform.localPosition = Vector3.zero;
            cam.transform.localRotation = Quaternion.identity;
            cam.nearClipPlane = 0.05f;
            return cam;
        }

        private static T GetOrAdd<T>(GameObject go) where T : Component
        {
            return go.TryGetComponent(out T existing) ? existing : go.AddComponent<T>();
        }
    }
}
