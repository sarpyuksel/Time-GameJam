using Jam.Core.Events;
using Jam.Core.State;
using Jam.Editor.Setup;
using Jam.Office3D.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// FPS oyuncu rig'ini (CharacterController + FirstPersonController + PlayerInteractor + kamera) kurar ve
    /// tüm Inspector alanlarını bağlar. Sandbox_Sarp ve Office_3D kurulumları ortak kullanır.
    /// </summary>
    internal static class PlayerRigBuilder
    {
        public const string FpsConfigPath = JamSetupPaths.Root + "/ScriptableObjects/Config/FpsConfig.asset";
        public const float PlayerHeight = 1.8f;
        public const float PlayerRadius = 0.3f;
        public const float EyeHeight = 1.6f;
        private const float NearClip = 0.05f;

        /// <summary>FpsConfig yoksa oluşturur. Sahne açılmadan ÖNCE çağır (OpenScene kullanılmayanı boşaltır).</summary>
        public static void EnsureConfigAsset()
        {
            int created = 0;
            JamSetupUtil.EnsureAsset<FpsConfigSO>(FpsConfigPath, ref created);
            AssetDatabase.SaveAssets();
        }

        /// <param name="parent">null ise sahne kökü.</param>
        /// <param name="spawn">Yalnız oyuncu ilk kez oluşturulurken uygulanır.</param>
        public static GameObject Ensure(Scene scene, Transform parent, Vector3 spawn)
        {
            GameObject player = Find(scene, parent, "Player");
            if (player == null)
            {
                player = new GameObject("Player");
                if (parent != null) player.transform.SetParent(parent, false);
                else SceneManager.MoveGameObjectToScene(player, scene);
                player.transform.position = spawn;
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
            Wire(player, pivot, cam);
            return player;
        }

        private static void Wire(GameObject player, Transform pivot, Camera cam)
        {
            var fps = GetOrAdd<FirstPersonController>(player);
            var interactor = GetOrAdd<PlayerInteractor>(player);
            var config = AssetDatabase.LoadAssetAtPath<FpsConfigSO>(FpsConfigPath);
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

        /// <summary>Sahnedeki kök kamerayı pivot'un altına taşır; yoksa yenisini oluşturur.</summary>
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
            cam.nearClipPlane = NearClip;
            return cam;
        }

        public static GameObject Find(Scene scene, Transform parent, string objectName)
        {
            if (parent != null)
            {
                Transform child = parent.Find(objectName);
                return child != null ? child.gameObject : null;
            }
            foreach (GameObject go in scene.GetRootGameObjects())
            {
                if (go.name == objectName) return go;
            }
            return null;
        }

        public static T GetOrAdd<T>(GameObject go) where T : Component
        {
            return go.TryGetComponent(out T existing) ? existing : go.AddComponent<T>();
        }
    }
}
