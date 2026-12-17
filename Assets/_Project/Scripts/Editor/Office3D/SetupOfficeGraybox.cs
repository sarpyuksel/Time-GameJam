using Jam.Editor.Setup;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Office_3D'ye küplerle graybox kurar: OfficeSceneRoot / OfficeRoot / {Graybox, Markers, Lights, Player}.
    /// Ölçüler OfficeGrayboxLayout'ta. Tekrar çalıştırmak güvenli: GB_* objeleri ölçüye göre yeniden konumlanır,
    /// elle eklenen objelere (ENV_Office dahil) dokunulmaz.
    /// </summary>
    internal static class SetupOfficeGraybox
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";
        private const float LightRange = 7f;
        private const float LightIntensity = 1.2f;
        private static readonly Color FluorescentCool = new Color(0.82f, 0.9f, 1f);

        [MenuItem(JamSetupUtil.MenuRoot + "9 - Office_3D Graybox Kur", priority = 109)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            SetupControls3D.Run();
            PlayerRigBuilder.EnsureConfigAsset();

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Transform sceneRoot = EnsureChild(scene, null, "OfficeSceneRoot");
            Transform officeRoot = EnsureChild(scene, sceneRoot, "OfficeRoot");
            Transform graybox = EnsureChild(scene, officeRoot, "Graybox");
            Transform markers = EnsureChild(scene, officeRoot, "Markers");
            Transform lights = EnsureChild(scene, officeRoot, "Lights");

            int interactableLayer = LayerMask.NameToLayer("Interactable");
            foreach (OfficeGrayboxLayout.Box box in OfficeGrayboxLayout.Shell) EnsureBox(scene, graybox, box, interactableLayer);
            foreach (OfficeGrayboxLayout.Box box in OfficeGrayboxLayout.Props) EnsureBox(scene, graybox, box, interactableLayer);
            foreach (var (name, position) in OfficeGrayboxLayout.Markers)
            {
                EnsureChild(scene, markers, name).position = position;
            }
            foreach (var (name, position) in OfficeGrayboxLayout.Lights) EnsureLight(scene, lights, name, position);

            Vector3 spawn = markers.Find("Spawn_Elevator").position;
            PlayerRigBuilder.Ensure(scene, officeRoot, spawn);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            JamSetupUtil.Log("Office_3D graybox hazır. Play: asansörden çık, koridordan odaya yürü; masa, otomat, telefon, kapı.");
        }

        private static Transform EnsureChild(Scene scene, Transform parent, string objectName)
        {
            GameObject go = PlayerRigBuilder.Find(scene, parent, objectName);
            if (go == null)
            {
                go = new GameObject(objectName);
                if (parent != null) go.transform.SetParent(parent, false);
                else SceneManager.MoveGameObjectToScene(go, scene);
            }
            return go.transform;
        }

        private static void EnsureBox(Scene scene, Transform parent, OfficeGrayboxLayout.Box box, int interactableLayer)
        {
            GameObject go = PlayerRigBuilder.Find(scene, parent, box.Name);
            if (go == null)
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = box.Name;
                go.transform.SetParent(parent, false);
            }
            go.transform.position = box.Center;
            go.transform.rotation = Quaternion.identity;
            go.transform.localScale = box.Size;
            go.layer = box.Interactable ? interactableLayer : 0;
        }

        private static void EnsureLight(Scene scene, Transform parent, string objectName, Vector3 position)
        {
            Transform t = EnsureChild(scene, parent, objectName);
            t.position = position;
            var light = PlayerRigBuilder.GetOrAdd<Light>(t.gameObject);
            light.type = LightType.Point;
            light.range = LightRange;
            light.intensity = LightIntensity;
            light.color = FluorescentCool;
            light.shadows = LightShadows.None;
        }
    }
}
