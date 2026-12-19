using System.Collections.Generic;
using Jam.Editor.Setup;
using UnityEditor;
using UnityEngine;
using L = Jam.Editor.Office3D.OfficePackLayout;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// "Jam > Ofis > Ofis Paketini Yerleştir" (Bilge): ENV_Office.prefab'ı açar, OfficePackLayout.Swaps'taki tutucuların
    /// Visual'ını Office_Asset_Pack modeliyle değiştirir (collider yeni boyuta göre), PackDressing grubunu baştan kurar.
    /// Tekrar çalıştırılabilir. Sarp'ın "14 - Ofisi Giydir"i "Yeniden üret" ile çalışırsa bu değişiklik gider, menüyü yeniden çalıştır.
    /// Doku: 2k atlas → 512 px Point (PS1 görünümü, atlas okunur kalsın).
    /// </summary>
    internal static class OfficePackDressing
    {
        public const string FbxPath = "Assets/ThirdParty/Office_Asset_Pack/FBX/Office_Asset_Pack.fbx";
        private const string TextureFolder = "Assets/ThirdParty/Office_Asset_Pack/Textures_2k/";
        /// <summary>Paketin iki atlası: FBX malzeme adı "...2" ile bitiyorsa 2. atlas (klavye, telefon, faks...).</summary>
        private const string SecondAtlasSuffix = "2";
        private const string PrefabPath = JamSetupPaths.Root + "/Prefabs/Environment/ENV_Office.prefab";
        private const string GroupName = "PackDressing";
        private const string ScreenGlowName = "ScreenGlow";
        private const int AtlasSize = 512;

        [MenuItem("Jam/Ofis/Ofis Paketini Yerleştir", priority = 1)]
        private static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { JamSetupUtil.Error("Önce Play'den çık."); return; }
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
            if (fbx == null) { JamSetupUtil.Error($"Paket bulunamadı: {FbxPath}"); return; }
            if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) == null) { JamSetupUtil.Error($"ENV_Office yok: {PrefabPath}. Önce Setup 14."); return; }

            var materials = new[] { PackMaterial(1), PackMaterial(2) };
            Dictionary<string, Transform> meshes = MeshIndex(fbx);
            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                Transform props = root.transform.Find("Props");
                int swapped = 0;
                var cleared = new HashSet<string>();
                foreach (L.Item item in L.Swaps)
                {
                    Transform holder = props != null ? props.Find(item.Name) : null;
                    if (holder == null) { JamSetupUtil.Error($"Props/{item.Name} yok, atlandı."); continue; }
                    Transform visual = holder.Find(OfficeDressingBuilder.VisualName);
                    if (visual == null) visual = OfficeDressingBuilder.Group(holder, OfficeDressingBuilder.VisualName);
                    // Aynı tutucuya birden çok parça gidebilir (Papers): Visual'ı sadece ilkinde temizle.
                    if (cleared.Add(item.Name))
                        for (int i = visual.childCount - 1; i >= 0; i--) Object.DestroyImmediate(visual.GetChild(i).gameObject);
                    GameObject placed = Place(visual, item, meshes, materials);
                    if (placed == null) continue;
                    if (item.Collider || holder.GetComponent<BoxCollider>() != null) FitCollider(holder, placed);
                    swapped++;
                }

                Transform old = root.transform.Find(GroupName);
                if (old != null) Object.DestroyImmediate(old.gameObject);
                Transform group = OfficeDressingBuilder.Group(root.transform, GroupName);
                int added = 0;
                foreach (L.Item item in L.Extras)
                {
                    GameObject placed = Place(group, item, meshes, materials);
                    if (placed == null) continue;
                    if (item.Collider) FitCollider(placed.transform, placed);
                    added++;
                }
                if (props != null) foreach (string name in L.GlowingMonitors) AddScreenGlow(props.Find($"{name}/{OfficeDressingBuilder.VisualName}"));

                int panels = OfficePackCubicles.Dress(root.transform, meshes, materials);
                OfficePackCubicles.RestorePapers(props);

                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                JamSetupUtil.Log($"Ofis paketi yerleşti: {swapped} model değişti, {added} parça + {panels} bölme eklendi → {PrefabPath}");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
            OfficePackCubicles.RewireChores();
        }

        /// <summary>FBX'teki her mesh parçası: ad → (yerel dönüş + ölçek taşıyan) Transform.</summary>
        private static Dictionary<string, Transform> MeshIndex(GameObject fbx)
        {
            var index = new Dictionary<string, Transform>();
            foreach (MeshFilter f in fbx.GetComponentsInChildren<MeshFilter>(true)) index[f.name] = f.transform;
            return index;
        }

        /// <summary>Kök (konum + yaw + ölçek) → altında FBX'teki dönüş/ölçekle mesh. Kök pivotu = modelin alt-orta noktası.</summary>
        internal static GameObject Place(Transform parent, L.Item item, Dictionary<string, Transform> meshes, Material[] atlases)
        {
            if (!meshes.TryGetValue(item.Mesh, out Transform source))
            {
                JamSetupUtil.Error($"Pakette yok: {item.Mesh}");
                return null;
            }
            var root = new GameObject(item.Name);
            root.transform.SetParent(parent, false);
            root.transform.SetPositionAndRotation(item.Position, Quaternion.Euler(0f, item.Yaw, 0f));
            root.transform.localScale = item.Scale;

            var mesh = new GameObject("Mesh");
            mesh.transform.SetParent(root.transform, false);
            mesh.transform.localRotation = source.localRotation;
            mesh.transform.localScale = source.lossyScale;
            mesh.AddComponent<MeshFilter>().sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
            var renderer = mesh.AddComponent<MeshRenderer>();
            var sourceRenderer = source.GetComponent<MeshRenderer>();
            Material[] sourceMats = sourceRenderer != null ? sourceRenderer.sharedMaterials : new Material[1];
            var mats = new Material[Mathf.Max(1, sourceMats.Length)];
            for (int i = 0; i < mats.Length; i++)
            {
                bool second = i < sourceMats.Length && sourceMats[i] != null && sourceMats[i].name.EndsWith(SecondAtlasSuffix);
                mats[i] = atlases[second ? 1 : 0];
            }
            renderer.sharedMaterials = mats;
            return root;
        }

        private static void FitCollider(Transform holder, GameObject placed)
        {
            Bounds b = OfficeDressingBuilder.WorldBounds(placed);
            BoxCollider box = holder.GetComponent<BoxCollider>();
            if (box == null) box = holder.gameObject.AddComponent<BoxCollider>();
            // Collider tutucunun yerel uzayında; tutucu döndürülmüş olabilir → dünya kutusunu yerel eksenlere çevir.
            box.center = holder.InverseTransformPoint(b.center);
            Vector3 size = holder.InverseTransformVector(b.size);
            box.size = new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z));
        }

        private static void AddScreenGlow(Transform visual)
        {
            if (visual == null || visual.childCount == 0) return;
            Transform crt = visual.GetChild(0);
            var glow = new GameObject(ScreenGlowName);
            glow.transform.SetParent(crt, false);
            glow.transform.localPosition = L.CrtScreenLocal;
            glow.transform.localRotation = Quaternion.Euler(0f, 90f, 0f); // Quad'ın ön yüzü (-Z) → CRT'nin önü (-X)
            glow.transform.localScale = new Vector3(L.CrtScreenSize.x, L.CrtScreenSize.y, 1f);
            glow.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
            glow.AddComponent<MeshRenderer>().sharedMaterial = OfficeMaterials.Get("MonitorScreen");
        }

        private static Material PackMaterial(int atlas)
        {
            string texturePath = $"{TextureFolder}T_Office_{atlas}_Basecolor_2k.png";
            if (AssetImporter.GetAtPath(texturePath) is TextureImporter importer
                && (importer.maxTextureSize != AtlasSize || importer.filterMode != FilterMode.Point || importer.mipmapEnabled))
            {
                importer.maxTextureSize = AtlasSize;
                importer.filterMode = FilterMode.Point;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
            Material material = PS1MaterialLibrary.Ensure($"OfficePack{atlas}", new PS1MaterialLibrary.Spec(null, Color.white));
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            if (material.GetTexture("_BaseMap") != texture)
            {
                material.SetTexture("_BaseMap", texture);
                EditorUtility.SetDirty(material);
                AssetDatabase.SaveAssets();
            }
            return material;
        }
    }
}
