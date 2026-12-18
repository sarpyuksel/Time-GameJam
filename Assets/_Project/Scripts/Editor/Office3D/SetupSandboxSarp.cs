using Jam.Editor.Setup;
using Jam.Office3D.Diagnostics;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// S-01 test sahnesini kurar: zemin, Interactable layer'ında test küpü ve FPS oyuncu rig'i.
    /// Var olanı yeniden oluşturmaz; bağlantıları her çalıştırmada tazeler.
    /// </summary>
    internal static class SetupSandboxSarp
    {
        private const string ScenePath = JamSetupPaths.SandboxScenes + "/Sandbox_Sarp.unity";
        private static readonly Vector3 Spawn = new Vector3(0f, 0.05f, 0f);
        private static readonly Vector3 GroundScale = new Vector3(3f, 1f, 3f);
        private const float CubeDistance = 3f;
        private const float CubeBelowEye = 0.4f;

        [MenuItem(JamSetupUtil.MenuRoot + "7 - Sandbox_Sarp Kur (S-01)", priority = 107)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            SetupControls3D.Run();
            PlayerRigBuilder.EnsureConfigAsset();

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            EnsureGround(scene);
            EnsureDebugCube(scene);
            PlayerRigBuilder.Ensure(scene, null, Spawn);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            JamSetupUtil.Log("Sandbox_Sarp hazır. Play'e bas: WASD yürü, fare bak, küpe bakıp E.");
        }

        private static void EnsureGround(Scene scene)
        {
            if (PlayerRigBuilder.Find(scene, null, "Ground") != null) return;
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = GroundScale;
            SceneManager.MoveGameObjectToScene(ground, scene);
        }

        private static void EnsureDebugCube(Scene scene)
        {
            GameObject cube = PlayerRigBuilder.Find(scene, null, "DebugCube");
            if (cube == null)
            {
                cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.name = "DebugCube";
                cube.layer = LayerMask.NameToLayer("Interactable");
                cube.AddComponent<DebugInteractable>();
                SceneManager.MoveGameObjectToScene(cube, scene);
            }
            // Göz hizasında dursun: düz bakınca etkileşim ışını küpe değsin.
            cube.transform.position = new Vector3(0f, PlayerRigBuilder.EyeHeight - CubeBelowEye, CubeDistance);
        }
    }
}
