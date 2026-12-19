using System.Collections.Generic;
using Jam.Editor.Setup;
using Jam.Office3D.Interactables;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using L = Jam.Editor.Office3D.OfficePackLayout;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Ofis paketi (Bilge) ek adımları: cubicle kutu duvarlarının yerine paket bölmesi, ve görünüşü değişen görevli
    /// nesnelerin (Papers, Phone) Office_3D'deki solma bağlantısını yeniden kurma (SetupDressOffice.Rewire ile aynı kural).
    /// </summary>
    internal static class OfficePackCubicles
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";
        private const string PanelsName = "PackPanels";

        /// <summary>Her CubicleN: kutuların görünüşü kapanır (collider durur), Back/SideL/SideR yerine bölme. Kurulan bölme sayısı.</summary>
        public static int Dress(Transform env, Dictionary<string, Transform> meshes, Material[] atlases)
        {
            Transform cubicles = env.Find("Cubicles");
            if (cubicles == null) { JamSetupUtil.Error("ENV_Office/Cubicles yok, bölmeler atlandı."); return 0; }
            float heightScale = L.CubicleHeight / L.PartitionHeight;
            int count = 0;
            foreach (Transform cubicle in cubicles)
            {
                Transform old = cubicle.Find(PanelsName);
                if (old != null) Object.DestroyImmediate(old.gameObject);
                Transform panels = OfficeDressingBuilder.Group(cubicle, PanelsName);
                foreach (string name in L.CubicleBoxes)
                {
                    Transform box = cubicle.Find(name);
                    if (box == null || !box.TryGetComponent(out MeshRenderer renderer)) continue;
                    renderer.enabled = false;
                    bool back = name == "Back";
                    if (!back && name != "SideL" && name != "SideR") continue;
                    float length = box.GetComponent<MeshFilter>().sharedMesh.bounds.size[back ? 0 : 2];
                    var item = new L.Item(name, L.PartitionMesh, new Vector3(box.position.x, 0f, box.position.z),
                        back ? L.FacePlusZ : L.FaceMinusX, new Vector3(1f, heightScale, length / L.PartitionLength));
                    if (OfficePackDressing.Place(panels, item, meshes, atlases) != null) count++;
                }
            }
            return count;
        }

        /// <summary>
        /// Bu menünün önceki bir sürümü Papers'ın görünüşünü silmişti: Visual boşsa OfficeDressingDetails'teki iki
        /// kâğıt kutusunu aynı ölçüyle geri kurar.
        /// </summary>
        public static void RestorePapers(Transform props)
        {
            Transform visual = props != null ? props.Find($"Papers/{OfficeDressingBuilder.VisualName}") : null;
            if (visual == null) return;
            // Önceki sürümün koyduğu paket parçaları (kök adı "Papers") silinir.
            for (int i = visual.childCount - 1; i >= 0; i--)
                if (visual.GetChild(i).name == "Papers") Object.DestroyImmediate(visual.GetChild(i).gameObject);
            if (visual.childCount > 0) return;
            OfficeDressingBuilder.Box(visual, "Stack", new Vector3(-0.45f, 0.77f, 2.35f), new Vector3(0.3f, 0.04f, 0.22f), "Paper", false);
            OfficeDressingBuilder.Box(visual, "Sheet", new Vector3(-0.38f, 0.795f, 2.33f), new Vector3(0.22f, 0.01f, 0.3f), "Paper", false);
        }

        /// <summary>Office_3D'deki ChoreInteractable'ların fadeRenderers'ını ENV_Office/Props/{ad} altındaki yeni renderer'lara bağlar.</summary>
        public static void RewireChores()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }
            GameObject sceneRoot = PlayerRigBuilder.Find(scene, null, "OfficeSceneRoot");
            Transform officeRoot = sceneRoot != null ? sceneRoot.transform.Find("OfficeRoot") : null;
            Transform env = officeRoot != null ? officeRoot.Find("ENV_Office") : null;
            Transform graybox = officeRoot != null ? officeRoot.Find("Graybox") : null;
            if (env == null || graybox == null) { JamSetupUtil.Error("Office_3D'de OfficeRoot/ENV_Office veya Graybox yok; görev bağlantısı kurulmadı."); return; }

            int wired = 0;
            foreach (ChoreInteractable chore in graybox.GetComponentsInChildren<ChoreInteractable>(true))
            {
                Transform visual = env.Find("Props/" + chore.name.Replace("GB_", ""));
                if (visual == null) continue;
                var so = new SerializedObject(chore);
                SerializedProperty list = so.FindProperty("fadeRenderers");
                Renderer[] renderers = visual.GetComponentsInChildren<Renderer>(true);
                list.arraySize = renderers.Length;
                for (int i = 0; i < renderers.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = renderers[i];
                so.ApplyModifiedPropertiesWithoutUndo();
                wired++;
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            JamSetupUtil.Log($"Görev solma bağlantısı yenilendi: {wired} görev, Office_3D kaydedildi.");
        }
    }
}
