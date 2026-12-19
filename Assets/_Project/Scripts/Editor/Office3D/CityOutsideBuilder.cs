using System.Collections.Generic;
using System.IO;
using Jam.Editor.Setup;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Jam > Setup > 17 - Ofis Dışına Şehir. Japanese Otaku City (ZENRIN, Asset Store) Akihabara modelini ofis
    /// penceresinin dışına, birkaç kat aşağıya koyar. Malzemeler PS1 gölgelendiricisine çevrilir ve gece tonuna
    /// boyanır (saat 01:29). Pencere arkasındaki düz şehir resmi (CitySilhouette) sahnede kapatılır.
    /// Paket yoksa hiçbir şeye dokunmaz. Tekrar çalıştırılabilir.
    /// </summary>
    internal static class CityOutsideBuilder
    {
        private const string ModelPath = "Assets/ZRNAssets/005339_08932_25_14/Models/PQ_Remake_AKIHABARA.fbx";
        private const string PrefabPath = "Assets/_Project/Prefabs/Environment/ENV_City.prefab";
        private const string MaterialFolder = "Assets/_Project/Prefabs/Environment/ENV_City_Materials";
        private const string ScenePath = "Assets/_Project/Scenes/Office_3D.unity";
        private const string OfficeRootName = "OfficeRoot";
        private const string SilhouetteName = "CitySilhouette";

        // Pencere batı duvarında (x = -5.05), dışarısı -x yönü. Şehrin en yakın kenarı buradan başlar.
        private const float NearEdgeX = -17f; // pencere (büyük oda) x = -8.05
        private const float WindowCenterZ = 3.1f; // büyük odadaki uzun cam duvarın ortası
        // Ofis yüksek bir katta: sokak seviyesi pencerenin bu kadar altında.
        private const float StreetY = -24f;
        // Paket modeli 1/10 ölçekli içe aktarılıyor (binalar oyuncak boyu): gerçek şehir boyuna büyütülür.
        private const float CityScale = 6f;
        private const float CityYaw = 0f;
        private const float CityFog = 0.3f;

        private static readonly Color NightTint = new Color(0.5f, 0.52f, 0.72f);

        [MenuItem(JamSetupUtil.MenuRoot + "17 - Ofis Disina Sehir (Akihabara)", priority = 117)]
        public static void Run()
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            if (model == null)
            {
                JamSetupUtil.Error("Şehir paketi yok: Asset Store'dan 'Japanese Otaku City' içe aktarılmalı (" + ModelPath + ").");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            BuildPrefab(model);
            PlaceInOffice();
        }

        private static void BuildPrefab(GameObject model)
        {
            JamSetupUtil.EnsureFolder(MaterialFolder);
            var root = new GameObject("ENV_City");
            GameObject city = Object.Instantiate(model, root.transform);
            city.name = "Akihabara";
            city.transform.localRotation = Quaternion.Euler(0f, CityYaw, 0f);
            city.transform.localScale = Vector3.one * CityScale;

            foreach (Collider c in city.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
            foreach (Camera c in city.GetComponentsInChildren<Camera>(true)) Object.DestroyImmediate(c.gameObject);
            foreach (Light l in city.GetComponentsInChildren<Light>(true)) Object.DestroyImmediate(l.gameObject);

            var cache = new Dictionary<Material, Material>();
            foreach (Renderer r in city.GetComponentsInChildren<Renderer>(true))
            {
                Material[] mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++) mats[i] = Night(mats[i], cache);
                r.sharedMaterials = mats;
                r.shadowCastingMode = ShadowCastingMode.Off;
                r.receiveShadows = false;
                r.lightProbeUsage = LightProbeUsage.Off;
                r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            }
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);

            // En yakın kenar pencereden NearEdgeX'te, ortası pencere hizasında, sokak StreetY'de.
            Bounds b = WorldBounds(city);
            JamSetupUtil.Log($"Akihabara boyutu: {b.size} merkez {b.center}");
            city.transform.position += new Vector3(NearEdgeX - b.max.x, StreetY - b.min.y, WindowCenterZ - b.center.z);

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            JamSetupUtil.Log($"ENV_City hazır: {cache.Count} malzeme PS1 gece tonuna çevrildi.");
        }

        /// <summary>Paket malzemesinin dokusunu alır; opak olanlar PS1 (ışıksız, gece tonu), saydam olanlar URP Unlit kesik alfa.</summary>
        private static Material Night(Material src, Dictionary<Material, Material> cache)
        {
            if (src == null) return null;
            if (cache.TryGetValue(src, out Material done)) return done;

            // Paket içinde aynı adlı farklı malzemeler var: sıra numarası çakışmayı önler (sıra her çalıştırmada aynı).
            string path = $"{MaterialFolder}/M_City_{cache.Count:D3}_{Sanitize(src.name)}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            bool cutout = src.name.Contains("TransP") || src.renderQueue >= 2450;
            Shader shader = cutout ? Shader.Find("Universal Render Pipeline/Unlit") : PS1MaterialLibrary.Shader;
            if (m == null)
            {
                m = new Material(shader);
                AssetDatabase.CreateAsset(m, path);
            }
            else m.shader = shader;

            Texture tex = src.HasProperty("_MainTex") ? src.GetTexture("_MainTex") : null;
            Color c = src.HasProperty("_Color") ? src.GetColor("_Color") : Color.white;
            Color tint = new Color(c.r * NightTint.r, c.g * NightTint.g, c.b * NightTint.b, 1f);
            m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", tint);
            if (cutout)
            {
                m.SetFloat("_AlphaClip", 1f);
                m.SetFloat("_Cutoff", 0.5f);
                m.SetFloat("_Cull", 0f);
                m.EnableKeyword("_ALPHATEST_ON");
                m.SetOverrideTag("RenderType", "TransparentCutout");
                m.renderQueue = (int)RenderQueue.AlphaTest;
            }
            else
            {
                m.SetFloat("_Unlit", 1f);
                m.SetFloat("_Cull", 0f);
                m.SetFloat("_SnapStrength", 0.35f); // uzak binalar fazla titremesin
                m.SetFloat("_FogAmount", CityFog); // ofisin yoğun sisi şehri yutmasın, biraz pus kalsın
            }
            EditorUtility.SetDirty(m);
            cache[src] = m;
            return m;
        }

        private static void PlaceInOffice()
        {
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Transform officeRoot = null;
            foreach (GameObject go in scene.GetRootGameObjects())
            {
                officeRoot = go.name == OfficeRootName ? go.transform : FindDeep(go.transform, OfficeRootName);
                if (officeRoot != null) break;
            }
            if (officeRoot == null) { JamSetupUtil.Error("Office_3D'de OfficeRoot yok."); return; }

            Transform old = officeRoot.Find("ENV_City");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, officeRoot);
            instance.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

            Transform silhouette = FindDeep(officeRoot, SilhouetteName);
            if (silhouette != null && silhouette.TryGetComponent(out MeshRenderer mr)) mr.enabled = false;

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            JamSetupUtil.Log("Şehir ofisin dışına kondu (Office_3D > OfficeRoot > ENV_City).");
        }

        private static Transform FindDeep(Transform parent, string name)
        {
            foreach (Transform t in parent.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t;
            return null;
        }

        private static Bounds WorldBounds(GameObject go)
        {
            bool any = false;
            var bounds = new Bounds();
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
            {
                if (!any) { bounds = r.bounds; any = true; }
                else bounds.Encapsulate(r.bounds);
            }
            return bounds;
        }

        private static string Sanitize(string s)
        {
            foreach (char ch in Path.GetInvalidFileNameChars()) s = s.Replace(ch, '_');
            return s.Replace(' ', '_');
        }
    }
}
