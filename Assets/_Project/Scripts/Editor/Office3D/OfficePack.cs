using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using L = Jam.Editor.Office3D.PS1MaterialLibrary;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Oxygen "Game Ready Office Asset Pack" (CC0, Assets/ThirdParty/Oxygen_OfficePack): tek FBX içindeki 131 parçadan
    /// adıyla mesh alır, iki atlas dokusunu PS1 malzemesine bağlar ve parçayı "ayak ucu + baktığı yön" ile yerleştirir.
    /// Paketteki modellerin ön yüzü Unity'de yerel -X'tir.
    /// </summary>
    internal static class OfficePack
    {
        public const string Folder = "Assets/ThirdParty/Oxygen_OfficePack";
        private const string ModelPath = Folder + "/Office_Asset_Pack.fbx";
        private const int AtlasSize = 2048;
        private static readonly Quaternion FrontFix = Quaternion.Euler(0f, 90f, 0f); // yerel -X → +Z

        private static Dictionary<string, Part> cache;

        private readonly struct Part
        {
            public readonly Mesh Mesh; public readonly string[] Mats; public readonly Quaternion Rot; public readonly Vector3 Scale;
            public Part(Mesh mesh, string[] mats, Quaternion rot, Vector3 scale) { Mesh = mesh; Mats = mats; Rot = rot; Scale = scale; }
        }

        public static bool Available => AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath) != null;

        public static Material Atlas(int index)
        {
            string key = $"OfficePack{index}";
            Material m = L.Ensure(key, new L.Spec(null, Color.white));
            string tex = $"{Folder}/T_Office_{index}_Basecolor_2k.png";
            if (AssetImporter.GetAtPath(tex) is TextureImporter imp &&
                (imp.maxTextureSize != AtlasSize || imp.filterMode != FilterMode.Trilinear || !imp.mipmapEnabled))
            {
                imp.maxTextureSize = AtlasSize;
                imp.filterMode = FilterMode.Trilinear;
                imp.anisoLevel = 4;
                imp.mipmapEnabled = true;
                imp.textureCompression = TextureImporterCompression.CompressedHQ;
                imp.SaveAndReimport();
            }
            m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(tex));
            m.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Part Source(string name)
        {
            if (cache == null)
            {
                // Eksen dönüşümü meshe işlensin: parçaların yerel ekseni = Unity ekseni (Y yukarı), düğüm dönüşü yok.
                if (AssetImporter.GetAtPath(ModelPath) is ModelImporter mi && !mi.bakeAxisConversion)
                {
                    mi.bakeAxisConversion = true;
                    mi.SaveAndReimport();
                }
                cache = new Dictionary<string, Part>();
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
                if (model != null)
                    foreach (MeshFilter f in model.GetComponentsInChildren<MeshFilter>(true))
                    {
                        string[] mats = f.GetComponent<MeshRenderer>().sharedMaterials.Select(x => x != null ? x.name : "").ToArray();
                        Quaternion rot = Quaternion.Inverse(model.transform.rotation) * f.transform.rotation;
                        var part = new Part(f.sharedMesh, mats, rot, f.transform.lossyScale);
                        cache[f.name] = part;
                        if (f.sharedMesh != null && !cache.ContainsKey(f.sharedMesh.name)) cache[f.sharedMesh.name] = part;
                    }
            }
            if (cache.TryGetValue(name, out var hit)) return hit;
            foreach (var kv in cache) if (kv.Key.StartsWith(name)) return kv.Value;
            Debug.LogWarning($"[Jam] Ofis paketinde '{name}' yok ({cache.Count} parça: {string.Join(", ", cache.Keys.Take(6))}).");
            return default;
        }

        public static void ResetCache() => cache = null;

        /// <summary>
        /// Parçayı ayak ucu (alt-orta) <paramref name="feet"/>'e gelecek, ön yüzü <paramref name="face"/>'e bakacak şekilde koyar.
        /// fit verilirse (genişlik, yükseklik, derinlik) o boyuta esnetilir; yoksa gerçek boyutu (metre) × scale.
        /// </summary>
        public static GameObject Place(Transform parent, string name, Vector3 feet, Vector3 face, float scale = 1f, Vector3? fit = null, bool collider = false)
        {
            Part part = Source(name);
            if (part.Mesh == null) return null;
            var go = new GameObject(name.Replace("SM_", "").Replace("_001", ""));
            go.transform.SetParent(parent, false);
            face.y = 0f;
            Quaternion rot = Quaternion.LookRotation(face.sqrMagnitude > 0.0001f ? face.normalized : Vector3.forward) * FrontFix;
            Bounds b = NodeBounds(part);
            Vector3 s = Vector3.one * scale;
            if (fit.HasValue)
            {
                Vector3 f = fit.Value; // parça x = derinlik, y = yükseklik, z = genişlik
                s = new Vector3(f.z / Mathf.Max(b.size.x, 0.001f), f.y / Mathf.Max(b.size.y, 0.001f), f.x / Mathf.Max(b.size.z, 0.001f));
            }
            go.transform.rotation = rot;
            go.transform.localScale = s;
            go.transform.position = feet - rot * Vector3.Scale(new Vector3(b.center.x, b.min.y, b.center.z), s);

            var mesh = new GameObject("Mesh");
            mesh.transform.SetParent(go.transform, false);
            mesh.transform.localRotation = part.Rot;
            mesh.transform.localScale = part.Scale;
            mesh.AddComponent<MeshFilter>().sharedMesh = part.Mesh;
            var r = mesh.AddComponent<MeshRenderer>();
            r.sharedMaterials = part.Mats.Select(n => Atlas(n.Contains("2") ? 2 : 1)).ToArray();
            r.shadowCastingMode = ShadowCastingMode.Off;
            if (collider)
            {
                var c = go.AddComponent<BoxCollider>();
                c.center = b.center;
                c.size = b.size;
            }
            return go;
        }

        // Mesh sınırlarının düğüm dönüşü + ölçeğiyle (parça uzayında) hali.
        private static Bounds NodeBounds(Part p)
        {
            Bounds m = p.Mesh.bounds;
            var b = new Bounds(p.Rot * Vector3.Scale(m.center, p.Scale), Vector3.zero);
            for (int i = 0; i < 8; i++)
            {
                var corner = new Vector3((i & 1) == 0 ? m.min.x : m.max.x, (i & 2) == 0 ? m.min.y : m.max.y, (i & 4) == 0 ? m.min.z : m.max.z);
                b.Encapsulate(p.Rot * Vector3.Scale(corner, p.Scale));
            }
            return b;
        }

        /// <summary>Yerleştirilmiş parçanın dünya sınırları.</summary>
        public static Bounds Bounds(GameObject go) => go.GetComponentInChildren<Renderer>().bounds;
    }
}
