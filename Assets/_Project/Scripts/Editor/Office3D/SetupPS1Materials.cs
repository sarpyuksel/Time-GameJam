using Jam.Editor.Setup;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using P = Jam.Editor.Office3D.OfficePalette;
using L = Jam.Editor.Office3D.PS1MaterialLibrary;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Office_3D'deki tüm Mesh renderer materyallerini Jam/PS1_Lit karşılığına çevirir (rengi/dokusu korunur,
    /// "M_PS1_Auto_*"), Kenney FBX'lerini eşler. TMP, UI ve partikül renderer'larına dokunmaz.
    /// </summary>
    internal static class SetupPS1Materials
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";

        [MenuItem(JamSetupUtil.MenuRoot + "15 - Ofis Materyallerini PS1'e Çevir", priority = 115)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            KenneyMaterialRemap.Run();
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            int converted = 0;
            foreach (GameObject root in scene.GetRootGameObjects()) converted += ConvertScene(root.transform);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            JamSetupUtil.Log($"PS1 çevirme: {converted} renderer güncellendi.");
        }

        public static int ConvertScene(Transform root)
        {
            int converted = 0;
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                if (!(renderer is MeshRenderer || renderer is SkinnedMeshRenderer)) continue;
                if (PrefabUtility.IsPartOfPrefabInstance(renderer)) continue; // ENV_Office ve Kenney zaten PS1
                Material[] materials = renderer.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < materials.Length; i++)
                {
                    Material m = materials[i];
                    if (L.IsPS1(m) || IsExcluded(m)) continue;
                    materials[i] = ForObject(renderer.gameObject, m);
                    changed = true;
                }
                if (!changed) continue;
                renderer.sharedMaterials = materials;
                converted++;
            }
            return converted;
        }

        private static bool IsExcluded(Material m)
        {
            if (m == null || m.shader == null) return false;
            string shader = m.shader.name;
            return shader.Contains("TextMeshPro") || shader.Contains("Particles") || shader.StartsWith("UI/");
        }

        private static Material ForObject(GameObject go, Material source)
        {
            if (go.name.StartsWith("GB_Cassette")) return L.Ensure("Cassette", new L.Spec(null, P.WarmCream, 0f, P.Hdr(P.WarmCream, 0.35f)));
            if (go.name.StartsWith("Coworker")) return L.Flat("Silhouette", P.SteelGray);
            if (source == null) return L.Flat("Auto_Default", P.SteelGray);

            string key = "Auto_" + new string(System.Array.FindAll(source.name.ToCharArray(), char.IsLetterOrDigit));
            Color color = source.HasProperty("_BaseColor") ? source.GetColor("_BaseColor")
                : source.HasProperty("_Color") ? source.GetColor("_Color") : Color.white;
            Texture texture = source.HasProperty("_BaseMap") ? source.GetTexture("_BaseMap")
                : source.HasProperty("_MainTex") ? source.GetTexture("_MainTex") : null;
            Material made = L.Flat(key, color);
            if (texture != null && made.GetTexture("_BaseMap") == null)
            {
                made.SetTexture("_BaseMap", texture);
                EditorUtility.SetDirty(made);
            }
            return made;
        }
    }
}
