using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;
using T = Jam.Cassettes2D.Setup.C4GardenTextures;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// K4 meşe ormanı ve çitin dibindeki çalılar. Big Oak Tree paketinin malzemeleri yerleşik (Built-in) gölgelendirici
    /// kullandığı için URP'de pembe çıkar: her örneğe URP Lit kopyaları takılır (paket dosyalarına dokunulmaz).
    /// Paket yoksa kodla yapılan basit ağaçlar dikilir.
    /// </summary>
    internal static class C4GardenTrees
    {
        private const int TreeCount = 170;
        // Projenin kalite ayarında lodBias 2: ağaçlar uzakta erken sadeleşsin diye geçişler bununla çarpılır.
        private const float LodScale = 2f;

        private static readonly Dictionary<Material, Material> urpCache = new Dictionary<Material, Material>();

        public static void Plant(Transform root, Terrain terrain, string oakPath)
        {
            urpCache.Clear();
            var oak = AssetDatabase.LoadAssetAtPath<GameObject>(oakPath);
            if (oak == null) Debug.LogWarning("[Jam Setup] Meşe paketi yok, kodla yapılan ağaçlar dikiliyor: " + oakPath);

            Material bark = T.Lit("C4_Bark", T.Make("C4_T_Bark", 256, BarkColor), Color.white, 0.08f, tiling: new Vector2(1f, 3f));
            Material leaves = T.Lit("C4_Leaves", T.Make("C4_T_Leaves", 512, LeafColor), Color.white, 0.08f, tiling: new Vector2(2f, 2f));

            var trees = new GameObject("Trees");
            trees.transform.SetParent(root, false);
            foreach (Vector2 s in Spots(oak != null))
            {
                var pos = new Vector3(s.x, 0f, s.y);
                pos.y = terrain.SampleHeight(pos) - 0.1f;
                if (oak != null) PlaceOak(oak, trees.transform, pos);
                else SimpleTree(trees.transform, pos, bark, leaves, Random.Range(0.8f, 1.35f));
            }
            foreach (Transform t in trees.GetComponentsInChildren<Transform>())
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);

            Bushes(root, terrain, leaves);
        }

        /// <summary>Sık orman: bahçenin hemen dışından başlar, uzağa doğru seyrelir; birbirine çok yakın dikilmez.</summary>
        private static List<Vector2> Spots(bool bigTrees)
        {
            var spots = new List<Vector2>();
            for (int i = 0; i < 4000 && spots.Count < TreeCount; i++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float r = Mathf.Lerp(bigTrees ? 17f : 14f, 105f, Mathf.Pow(Random.value, 1.3f));
                var p = new Vector2(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r);
                float minGap = Mathf.Lerp(3.2f, 6f, Mathf.InverseLerp(14f, 105f, r)) * (bigTrees ? 2f : 1f);
                bool free = true;
                foreach (Vector2 s in spots)
                    if ((s - p).sqrMagnitude < minGap * minGap) { free = false; break; }
                if (free) spots.Add(p);
            }
            return spots;
        }

        private static void PlaceOak(GameObject prefab, Transform parent, Vector3 pos)
        {
            var t = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            t.transform.position = pos;
            t.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            t.transform.localScale = prefab.transform.localScale * Random.Range(0.45f, 0.65f) * HeightScale(prefab);
            Tame(t);
        }

        /// <summary>Paket ağacı ~37 m; bahçeye uygun boya (~17-24 m) indirmek için çarpan.</summary>
        private static float HeightScale(GameObject prefab)
        {
            float top = 0f;
            foreach (Renderer r in prefab.GetComponentsInChildren<Renderer>(true))
                top = Mathf.Max(top, r.bounds.max.y);
            return top > 30f ? 1f : top > 0.1f ? 30f / top : 1f;
        }

        /// <summary>
        /// Çarpışmalar silinir, malzemeler URP'ye çevrilir, uzak "Billboard" seviyesi (URP'de çizilmez) çıkarılır,
        /// düşük detay seviyeleri gölge düşürmez, uzakta erken gizlenir.
        /// </summary>
        private static void Tame(GameObject tree)
        {
            foreach (Collider c in tree.GetComponentsInChildren<Collider>(true))
                UnityEngine.Object.DestroyImmediate(c);
            foreach (Renderer r in tree.GetComponentsInChildren<Renderer>(true))
            {
                Material[] mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++) mats[i] = ToUrp(mats[i]);
                r.sharedMaterials = mats;
            }

            LODGroup group = tree.GetComponent<LODGroup>();
            if (group == null) return;
            var kept = new List<LOD>();
            foreach (LOD lod in group.GetLODs())
            {
                bool billboard = false;
                foreach (Renderer r in lod.renderers)
                    if (r != null && r.name.IndexOf("billboard", StringComparison.OrdinalIgnoreCase) >= 0) billboard = true;
                if (billboard)
                {
                    foreach (Renderer r in lod.renderers) if (r != null) r.gameObject.SetActive(false);
                    continue;
                }
                kept.Add(lod);
            }
            if (kept.Count == 0) return;
            for (int i = 2; i < kept.Count; i++)
                foreach (Renderer r in kept[i].renderers)
                    if (r != null) r.shadowCastingMode = ShadowCastingMode.Off;

            float previous = 1f;
            for (int i = 0; i < kept.Count; i++)
            {
                LOD lod = kept[i];
                float h = lod.screenRelativeTransitionHeight * LodScale;
                if (i == kept.Count - 1) h = Mathf.Max(h, 0.06f);
                lod.screenRelativeTransitionHeight = Mathf.Min(h, previous - 0.02f);
                previous = lod.screenRelativeTransitionHeight;
                kept[i] = lod;
            }
            group.SetLODs(kept.ToArray());
        }

        /// <summary>ALP malzemesinin dokularını URP Lit kopyasına aktarır. Yaprak: kesik alfa, iki yüz, kısık parlaklık.</summary>
        private static Material ToUrp(Material src)
        {
            if (src == null) return null;
            if (src.shader != null && src.shader.name.StartsWith("Universal Render Pipeline")) return src;
            if (urpCache.TryGetValue(src, out Material done)) return done;

            Texture albedo = Tex(src, "_MainAlbedoTex");
            if (albedo == null) albedo = Tex(src, "_MainTex");
            Texture normal = Tex(src, "_MainNormalTex");
            if (normal == null) normal = Tex(src, "_BumpMap");
            bool leaf = src.shader != null && src.shader.name.IndexOf("Cutout", StringComparison.OrdinalIgnoreCase) >= 0;
            Color tint = leaf ? new Color(0.82f, 0.88f, 0.78f) : Color.white;
            Material m = T.Lit("C4_Oak_" + T.Sanitize(src.name), albedo, tint, leaf ? 0.15f : 0.1f, normal, leaf);
            urpCache[src] = m;
            return m;
        }

        private static Texture Tex(Material m, string prop) => m.HasProperty(prop) ? m.GetTexture(prop) : null;

        private static void SimpleTree(Transform parent, Vector3 pos, Material bark, Material leaves, float size)
        {
            var tree = new GameObject("Tree");
            tree.transform.SetParent(parent, false);
            tree.transform.position = pos;
            tree.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            float trunk = Random.Range(2.6f, 4f) * size;
            Shape(tree.transform, PrimitiveType.Cylinder, new Vector3(0f, trunk * 0.5f, 0f),
                new Vector3(0.32f, trunk * 0.5f, 0.32f) * size, Quaternion.identity, bark);
            int blobs = Random.Range(6, 10);
            for (int i = 0; i < blobs; i++)
            {
                Vector3 offset = Vector3.Scale(Random.insideUnitSphere, new Vector3(1.4f, 0.9f, 1.4f)) * size;
                float s = Random.Range(1.6f, 2.6f) * size;
                Shape(tree.transform, PrimitiveType.Sphere, new Vector3(0f, trunk + size, 0f) + offset,
                    new Vector3(s, s * Random.Range(0.75f, 0.95f), s), Random.rotation, leaves);
            }
        }

        private static void Bushes(Transform root, Terrain terrain, Material leaves)
        {
            var bushes = new GameObject("Bushes");
            bushes.transform.SetParent(root, false);
            for (int i = 0; i < 50; i++)
            {
                float angle = i / 50f * Mathf.PI * 2f + Random.Range(-0.05f, 0.05f);
                float r = Random.Range(10f, 12.5f);
                var pos = new Vector3(Mathf.Cos(angle) * r, 0f, Mathf.Sin(angle) * r);
                pos.y = terrain.SampleHeight(pos);
                var bush = new GameObject("Bush");
                bush.transform.SetParent(bushes.transform, false);
                bush.transform.position = pos;
                for (int k = 0; k < 3; k++)
                {
                    float s = Random.Range(0.9f, 1.6f);
                    Shape(bush.transform, PrimitiveType.Sphere,
                        new Vector3(Random.Range(-0.6f, 0.6f), s * 0.35f, Random.Range(-0.6f, 0.6f)),
                        new Vector3(s, s * 0.75f, s), Random.rotation, leaves);
                }
            }
            foreach (Transform t in bushes.GetComponentsInChildren<Transform>())
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);
        }

        private static void Shape(Transform parent, PrimitiveType type, Vector3 localPos, Vector3 scale, Quaternion rot, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = rot;
            go.transform.localScale = scale;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

        private static Color BarkColor(float u, float v)
        {
            float fibers = T.Noise(u, v * 0.125f, 24, 4000f) * 0.6f + T.Noise(u, v, 48, 4100f) * 0.4f;
            float knots = Mathf.Clamp01((T.Fbm(u, v, 6, 3, 4200f) - 0.6f) * 4f);
            Color c = Color.Lerp(new Color(0.2f, 0.15f, 0.11f), new Color(0.38f, 0.31f, 0.24f), fibers);
            return Color.Lerp(c, new Color(0.3f, 0.32f, 0.22f), knots * 0.5f);
        }

        private static Color LeafColor(float u, float v)
        {
            float clumps = T.Fbm(u, v, 16, 3, 4500f);
            float leaf = T.Noise(u, v, 96, 4600f);
            Color c = Color.Lerp(new Color(0.07f, 0.16f, 0.05f), new Color(0.24f, 0.38f, 0.11f), clumps);
            c = Color.Lerp(c, new Color(0.42f, 0.5f, 0.2f), Mathf.Clamp01((leaf - 0.7f) * 4f) * 0.6f);
            return c * (0.7f + leaf * 0.5f);
        }
    }
}
