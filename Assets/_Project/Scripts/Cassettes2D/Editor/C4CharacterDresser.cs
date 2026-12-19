using System.Collections.Generic;
using Jam.Cassettes2D.C4;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// K4 kapsüllerine insan gövdesi giydirir (Man in Suit, CC BY 4.0). Model T-pozda ve iskeletsiz:
    /// kollar omuz etrafında aşağı bükülür, başsız olduğu için baş + saç eklenir, takım elbise renklendirilir.
    /// Kök nesnenin merkezi kapsül ortası (ayaklar 1 m aşağıda) varsayılır.
    /// </summary>
    internal static class C4CharacterDresser
    {
        public const string ModelPath = "Assets/ThirdParty/Sketchfab_ManInSuit/source/suit_character.fbx";
        private const float PersonHeight = 1.8f;
        private const string BodyName = "Body";
        private static string Gen => C4GardenTextures.Gen + "/Characters";

        private static readonly Dictionary<Material, Material> tintCache = new Dictionary<Material, Material>();
        private static readonly Dictionary<Mesh, Mesh> armCache = new Dictionary<Mesh, Mesh>();

        public static void BeginBatch()
        {
            tintCache.Clear();
            armCache.Clear();
            C4GardenTextures.EnsureFolder(Gen);
        }

        public static void Dress(Transform root, GameObject model, Color? clothTint, bool shadowsOnly, bool bob, string tag)
        {
            Transform old = root.Find(BodyName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            if (root.TryGetComponent(out MeshRenderer capsule)) capsule.enabled = false;

            GameObject body = Object.Instantiate(model, root);
            body.name = BodyName;
            body.transform.localPosition = Vector3.zero;
            body.transform.localRotation = Quaternion.identity;
            body.transform.localScale = Vector3.one;
            foreach (Collider c in body.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
            LowerArms(body);

            Bounds b = LocalBounds(root, body);
            float scale = b.size.y > 0.001f ? PersonHeight / b.size.y : 1f;
            body.transform.localScale = Vector3.one * scale;
            b = LocalBounds(root, body);
            body.transform.localPosition += new Vector3(-b.center.x, -1f - b.min.y, -b.center.z);
            b = LocalBounds(root, body);
            AddHead(root, body.transform, b);

            foreach (Renderer r in body.GetComponentsInChildren<Renderer>())
            {
                r.shadowCastingMode = shadowsOnly ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
                if (clothTint.HasValue) r.sharedMaterials = Tinted(r.sharedMaterials, clothTint.Value, tag);
            }
            if (bob) body.AddComponent<C4WalkBob>();
        }

        private static void AddHead(Transform root, Transform body, Bounds b)
        {
            Material skin = C4GardenTextures.Lit("Characters/Skin", null, new Color(0.86f, 0.66f, 0.54f), 0.25f);
            Material hair = C4GardenTextures.Lit("Characters/Hair", null, new Color(0.12f, 0.08f, 0.06f), 0.3f);
            Vector3 neck = root.TransformPoint(new Vector3(0f, b.max.y + 0.02f, 0f));
            Part(body, PrimitiveType.Cylinder, "Neck", neck + Vector3.up * 0.02f, new Vector3(0.1f, 0.05f, 0.1f), skin);
            Vector3 head = neck + Vector3.up * 0.14f;
            Part(body, PrimitiveType.Sphere, "Head", head, new Vector3(0.18f, 0.23f, 0.2f), skin);
            Part(body, PrimitiveType.Sphere, "Hair", head + Vector3.up * 0.045f, new Vector3(0.195f, 0.17f, 0.215f), hair);
        }

        private static void Part(Transform parent, PrimitiveType type, string name, Vector3 worldPos, Vector3 worldSize, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            go.transform.position = worldPos;
            go.transform.localScale = worldSize;
            go.transform.SetParent(parent, true);
        }

        /// <summary>Koyu malzemeleri (takım elbise) boyar; gömlek gibi açık renkler kalır. Sonuç URP Lit.</summary>
        private static Material[] Tinted(Material[] source, Color tint, string tag)
        {
            var result = new Material[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                Material src = source[i];
                result[i] = src;
                if (src == null) continue;
                Color c = src.HasProperty("_BaseColor") ? src.GetColor("_BaseColor")
                    : src.HasProperty("_Color") ? src.GetColor("_Color") : Color.white;
                if (c.grayscale >= 0.3f) continue;
                if (tintCache.TryGetValue(src, out Material done)) { result[i] = done; continue; }

                string path = $"{Gen}/{tag}_{C4GardenTextures.Sanitize(src.name)}.mat";
                AssetDatabase.DeleteAsset(path);
                var m = new Material(src);
                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", new Color(tint.r * 0.8f, tint.g * 0.8f, tint.b * 0.8f, c.a));
                if (m.HasProperty("_Color")) m.SetColor("_Color", new Color(tint.r * 0.8f, tint.g * 0.8f, tint.b * 0.8f, c.a));
                AssetDatabase.CreateAsset(m, path);
                tintCache[src] = m;
                result[i] = m;
            }
            return result;
        }

        /// <summary>T-pozdaki kolları omuz pivotu etrafında 80° aşağı döndürür (mesh kopyası Generated'a yazılır).</summary>
        private static void LowerArms(GameObject body)
        {
            const float dropAngle = 80f;
            Transform reference = body.transform;
            Bounds b = LocalBounds(reference, body);
            bool alongX = b.size.x >= b.size.z;
            float h = b.size.y;

            float armY = b.center.y, reach = 0f;
            var all = new List<(MeshFilter mf, Matrix4x4 m)>();
            foreach (MeshFilter mf in body.GetComponentsInChildren<MeshFilter>())
            {
                if (mf.sharedMesh == null) continue;
                Matrix4x4 m = reference.worldToLocalMatrix * mf.transform.localToWorldMatrix;
                all.Add((mf, m));
                foreach (Vector3 v in mf.sharedMesh.vertices)
                {
                    Vector3 p = m.MultiplyPoint3x4(v);
                    float a = Mathf.Abs(alongX ? p.x - b.center.x : p.z - b.center.z);
                    if (a > reach) { reach = a; armY = p.y; }
                }
            }
            float torso = 0f;
            foreach (var (mf, m) in all)
            foreach (Vector3 v in mf.sharedMesh.vertices)
            {
                Vector3 p = m.MultiplyPoint3x4(v);
                if (p.y < armY - 0.2f * h || p.y > armY - 0.1f * h) continue;
                torso = Mathf.Max(torso, Mathf.Abs(alongX ? p.x - b.center.x : p.z - b.center.z));
            }
            float pivot = torso;
            float pivotY = armY + 0.02f * h;
            if (reach < pivot + 0.1f * h) return;

            foreach (var (mf, m) in all)
            {
                Mesh src = mf.sharedMesh;
                if (!armCache.TryGetValue(src, out Mesh copy))
                {
                    copy = Object.Instantiate(src);
                    copy.name = "APose_" + src.name;
                    Matrix4x4 inv = m.inverse;
                    Vector3[] verts = copy.vertices;
                    Vector3[] normals = copy.normals;
                    for (int i = 0; i < verts.Length; i++)
                    {
                        Vector3 p = m.MultiplyPoint3x4(verts[i]);
                        float rel = alongX ? p.x - b.center.x : p.z - b.center.z;
                        float side = Mathf.Sign(rel);
                        float a = Mathf.Abs(rel);
                        if (p.y < armY - 0.12f * h) continue;
                        float w = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(pivot - 0.01f * h, pivot + 0.04f * h, a));
                        if (w <= 0f) continue;
                        float ang = dropAngle * w * Mathf.Deg2Rad;
                        float cos = Mathf.Cos(ang), sin = Mathf.Sin(ang);
                        float dx = a - pivot, dy = p.y - pivotY;
                        float nx = dx * cos + dy * sin, ny = -dx * sin + dy * cos;
                        float newRel = side * (pivot + nx);
                        if (alongX) p.x = b.center.x + newRel; else p.z = b.center.z + newRel;
                        p.y = pivotY + ny;
                        verts[i] = inv.MultiplyPoint3x4(p);

                        if (normals.Length != verts.Length) continue;
                        Vector3 n = m.MultiplyVector(normals[i]);
                        float na = (alongX ? n.x : n.z) * side;
                        float rnx = na * cos + n.y * sin, rny = -na * sin + n.y * cos;
                        if (alongX) n.x = rnx * side; else n.z = rnx * side;
                        n.y = rny;
                        normals[i] = inv.MultiplyVector(n).normalized;
                    }
                    copy.vertices = verts;
                    if (normals.Length == verts.Length) copy.normals = normals;
                    copy.RecalculateBounds();
                    string path = $"{Gen}/{C4GardenTextures.Sanitize(copy.name)}.asset";
                    AssetDatabase.DeleteAsset(path);
                    AssetDatabase.CreateAsset(copy, path);
                    armCache[src] = copy;
                }
                mf.sharedMesh = copy;
            }
        }

        private static Bounds LocalBounds(Transform root, GameObject body)
        {
            Matrix4x4 toRoot = root.worldToLocalMatrix;
            bool any = false;
            var bounds = new Bounds();
            foreach (Renderer r in body.GetComponentsInChildren<Renderer>())
            {
                Mesh mesh = r is SkinnedMeshRenderer smr ? smr.sharedMesh :
                    r.TryGetComponent(out MeshFilter mf) ? mf.sharedMesh : null;
                if (mesh == null) continue;
                Matrix4x4 m = toRoot * r.transform.localToWorldMatrix;
                Bounds mb = mesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 corner = mb.center + Vector3.Scale(mb.extents,
                        new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    Vector3 p = m.MultiplyPoint3x4(corner);
                    if (!any) { bounds = new Bounds(p, Vector3.zero); any = true; }
                    else bounds.Encapsulate(p);
                }
            }
            return bounds;
        }
    }
}
