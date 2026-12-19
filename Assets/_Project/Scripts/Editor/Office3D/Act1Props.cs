using UnityEngine;
using B = Jam.Editor.Office3D.OfficeDressingBuilder;
using L = Jam.Editor.Office3D.PS1MaterialLibrary;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Perde 1 referans görsellerine yakın, kutulardan yapılmış PS1 eşyaları (yer tutucu; sonra modelle değişir):
    /// ahşap kaplı asansör + kubbe lamba + kat göstergesi, koridor kapıları, çıkış tabelası, yangın tüpü, tüplü monitör,
    /// mühür, çekmece dolabı, otomat kutuları, kırmızı ışıklı kilitli kapı paneli, saat sütunu.
    /// </summary>
    internal static class Act1Props
    {
        public static Material CrtBeige => L.Flat("CrtBeige", new Color(0.78f, 0.74f, 0.63f));
        public static Material DoorMetal => L.Flat("DoorMetal", new Color(0.2f, 0.21f, 0.23f));
        public static Material Red => L.Glow("AlarmRed", new Color(1f, 0.12f, 0.08f), 2.4f);

        public const float CrtFrontZ = -0.35f;
        public const float CrtGlassY = 0.25f;

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        private static GameObject Box(Transform parent, string name, Vector3 center, Vector3 size, Material material, bool collider = false)
        {
            GameObject go = B.Box(parent, name, center, size, "Housing", collider);
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            return go;
        }

        private static GameObject Prim(Transform parent, PrimitiveType type, string name, Vector3 center, Vector3 scale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.position = center;
            go.transform.localScale = scale;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            return go;
        }

        /// <summary>Asansör içi: ahşap kaplama, metal süpürgelik, kubbe lamba. Kubbe döner (titreme bunu söndürür).</summary>
        public static Renderer Elevator(Transform parent)
        {
            Material wood = OfficeMaterials.Get("Wood");
            Material metal = OfficeMaterials.Get("Metal");
            Box(parent, "Wood_Back", V(0f, 1.4f, -11.985f), V(1.9f, 2.1f, 0.02f), wood);
            Box(parent, "Wood_Left", V(-0.985f, 1.4f, -11f), V(0.02f, 2.1f, 1.9f), wood);
            Box(parent, "Wood_Right", V(0.985f, 1.4f, -11f), V(0.02f, 2.1f, 1.9f), wood);
            Box(parent, "Kick_Back", V(0f, 0.17f, -11.98f), V(1.96f, 0.34f, 0.03f), metal);
            Box(parent, "Kick_Left", V(-0.98f, 0.17f, -11f), V(0.03f, 0.34f, 1.96f), metal);
            Box(parent, "Kick_Right", V(0.98f, 0.17f, -11f), V(0.03f, 0.34f, 1.96f), metal);
            Box(parent, "ButtonPanel", V(0.965f, 1.25f, -10.35f), V(0.02f, 0.5f, 0.16f), metal);
            for (int i = 0; i < 4; i++) Prim(parent, PrimitiveType.Sphere, $"Button{i}", V(0.952f, 1.1f + i * 0.1f, -10.35f), V(0.02f, 0.035f, 0.035f), i == 3 ? Red : metal);
            Box(parent, "DomeRim", V(0f, 2.555f, -11f), V(0.5f, 0.02f, 0.5f), metal);
            return Prim(parent, PrimitiveType.Sphere, "Dome", V(0f, 2.5f, -11f), V(0.38f, 0.1f, 0.38f), L.Glow("ElevatorDome", new Color(1f, 0.88f, 0.68f), 2.2f)).GetComponent<Renderer>();
        }

        /// <summary>7-segment "4" kat göstergesi; normal yönü -z (asansör içi) ya da +z (koridor).</summary>
        public static void FloorIndicator(Transform parent, string name, Vector3 center, float facing)
        {
            Transform g = B.Group(parent, name);
            Box(g, "Plate", center, V(0.3f, 0.15f, 0.02f), OfficeMaterials.Get("Housing"));
            Material seg = OfficeMaterials.Get("ClockSegment");
            float z = center.z + facing * 0.012f;
            const float w = 0.05f, h = 0.09f, t = 0.012f;
            Box(g, "Seg_F", V(center.x - w * 0.5f, center.y + h * 0.25f, z), V(t, h * 0.5f, 0.006f), seg);
            Box(g, "Seg_B", V(center.x + w * 0.5f, center.y + h * 0.25f, z), V(t, h * 0.5f, 0.006f), seg);
            Box(g, "Seg_C", V(center.x + w * 0.5f, center.y - h * 0.25f, z), V(t, h * 0.5f, 0.006f), seg);
            Box(g, "Seg_G", V(center.x, center.y, z), V(w, t, 0.006f), seg);
        }

        /// <summary>Koridor yan duvarına kapalı ofis kapısı: kasa + koyu ahşap kanat + kol. side = -1 sol, +1 sağ duvar.</summary>
        public static void CorridorDoor(Transform parent, string name, float side, float z)
        {
            Transform g = B.Group(parent, name);
            float x = side * 1.19f;
            Box(g, "Frame", V(x, 1.08f, z), V(0.03f, 2.16f, 1.02f), OfficeMaterials.Get("Metal"));
            Box(g, "Slab", V(x - side * 0.012f, 1.03f, z), V(0.02f, 2.04f, 0.9f), OfficeMaterials.Get("Wood"));
            Box(g, "Handle", V(x - side * 0.035f, 1.0f, z + 0.33f), V(0.03f, 0.03f, 0.14f), OfficeMaterials.Get("Metal"));
            Box(g, "Sign", V(x - side * 0.025f, 1.6f, z), V(0.01f, 0.12f, 0.3f), OfficeMaterials.Get("Paper"));
        }

        public static void ExitSign(Transform parent, Vector3 center)
        {
            Transform g = B.Group(parent, "ExitSign");
            Box(g, "Rod", center + V(0f, 0.14f, 0f), V(0.02f, 0.14f, 0.02f), OfficeMaterials.Get("Metal"));
            Box(g, "Body", center, V(0.42f, 0.15f, 0.05f), OfficeMaterials.Get("Housing"));
            Material green = L.Glow("ExitGreen", new Color(0.15f, 1f, 0.35f), 2.2f);
            Box(g, "Face_Front", center + V(0f, 0f, -0.027f), V(0.38f, 0.11f, 0.005f), green);
            Box(g, "Face_Back", center + V(0f, 0f, 0.027f), V(0.38f, 0.11f, 0.005f), green);
        }

        public static void Extinguisher(Transform parent, Vector3 floor, float side)
        {
            Transform g = B.Group(parent, "FireExtinguisher");
            Material red = L.Flat("ExtinguisherRed", new Color(0.75f, 0.08f, 0.06f));
            Material black = OfficeMaterials.Get("DarkPlastic");
            Prim(g, PrimitiveType.Cylinder, "Body", floor + V(0f, 0.58f, 0f), V(0.16f, 0.23f, 0.16f), red);
            Prim(g, PrimitiveType.Cylinder, "Cap", floor + V(0f, 0.84f, 0f), V(0.07f, 0.04f, 0.07f), black);
            Box(g, "Handle", floor + V(0f, 0.9f, 0f), V(0.03f, 0.03f, 0.14f), black);
            Box(g, "Hose", floor + V(-side * 0.07f, 0.62f, 0.05f), V(0.025f, 0.4f, 0.025f), black);
            Box(g, "Bracket", floor + V(side * 0.09f, 0.6f, 0f), V(0.02f, 0.3f, 0.1f), OfficeMaterials.Get("Metal"));
            Box(g, "Placard", floor + V(side * 0.1f, 1.25f, 0f), V(0.01f, 0.22f, 0.16f), red);
        }

        /// <summary>Tüplü (CRT) monitör: bej kasa, arka çıkıntı, ayak, mavimsi cam. Ön yüz yerel z = 0, -z'ye bakar.</summary>
        public static void Crt(Transform parent)
        {
            Transform g = B.Group(parent, "CRT");
            g.localPosition = new Vector3(0f, 0f, CrtFrontZ); // bölme paneline girmesin diye öne alınır
            g.localRotation = Quaternion.identity;
            Material beige = CrtBeige;
            Local(g, "Stand", V(0f, 0.015f, 0.16f), V(0.3f, 0.03f, 0.26f), beige);
            Local(g, "Neck", V(0f, 0.045f, 0.16f), V(0.12f, 0.04f, 0.12f), beige);
            Local(g, "Case", V(0f, CrtGlassY - 0.01f, 0.15f), V(0.56f, 0.42f, 0.3f), beige);
            Local(g, "Back", V(0f, CrtGlassY - 0.02f, 0.37f), V(0.38f, 0.3f, 0.16f), beige);
            Local(g, "Glass", V(0f, CrtGlassY, -0.004f), V(0.44f, 0.32f, 0.01f), OfficeMaterials.Get("MonitorScreen"));
        }

        // Tutucunun yerel uzayında kutu (dönük monitörler için).
        internal static void Local(Transform parent, string name, Vector3 local, Vector3 size, Material material)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = local;
            go.AddComponent<MeshFilter>().sharedMesh = SubdividedBoxMesh.Get(size);
            go.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        public static void Stamp(Transform parent, Vector3 deskTop)
        {
            Transform g = B.Group(parent, "Stamp");
            Box(g, "InkPad", deskTop + V(0.12f, 0.01f, 0f), V(0.12f, 0.02f, 0.08f), L.Flat("InkBlue", new Color(0.1f, 0.13f, 0.35f)));
            Prim(g, PrimitiveType.Cylinder, "Base", deskTop + V(0f, 0.02f, 0f), V(0.06f, 0.02f, 0.06f), OfficeMaterials.Get("Wood"));
            Prim(g, PrimitiveType.Cylinder, "Grip", deskTop + V(0f, 0.07f, 0f), V(0.025f, 0.035f, 0.025f), OfficeMaterials.Get("Wood"));
            Prim(g, PrimitiveType.Sphere, "Knob", deskTop + V(0f, 0.115f, 0f), V(0.04f, 0.035f, 0.04f), L.Flat("StampRed", new Color(0.55f, 0.08f, 0.06f)));
        }

        public static void Pedestal(Transform parent, string name, Vector3 floor)
        {
            Transform g = B.Group(parent, name);
            Box(g, "Body", floor + V(0f, 0.3f, 0f), V(0.4f, 0.6f, 0.5f), CrtBeige);
            for (int i = 0; i < 3; i++) Box(g, $"Pull{i}", floor + V(0f, 0.14f + i * 0.19f, -0.255f), V(0.12f, 0.015f, 0.01f), OfficeMaterials.Get("Metal"));
        }

        /// <summary>Otomat camının arkasında 4 raf × 5 renkli kutu; cam yüzü +x'e bakar.</summary>
        public static void VendingCans(Transform parent, Vector3 glassCenter)
        {
            Transform g = B.Group(parent, "VendingCans");
            Color[] colors = { new Color(0.8f, 0.15f, 0.12f), new Color(0.85f, 0.8f, 0.75f), new Color(0.2f, 0.4f, 0.8f), new Color(0.9f, 0.7f, 0.15f), new Color(0.3f, 0.7f, 0.35f) };
            for (int row = 0; row < 4; row++)
            {
                float y = glassCenter.y - 0.42f + row * 0.26f;
                Box(g, $"Shelf{row}", V(glassCenter.x + 0.02f, y - 0.065f, glassCenter.z), V(0.03f, 0.012f, 0.5f), OfficeMaterials.Get("Metal"));
                for (int i = 0; i < 5; i++)
                {
                    Color c = colors[(row * 2 + i) % colors.Length];
                    Prim(g, PrimitiveType.Cylinder, $"Can{row}_{i}", V(glassCenter.x + 0.04f, y, glassCenter.z - 0.2f + i * 0.1f), V(0.06f, 0.055f, 0.06f), L.Glow($"Can{(row * 2 + i) % colors.Length}", c, 0.9f));
                }
            }
        }

        /// <summary>Kilitli ofis kapısının yanında üç kırmızı lambalı panel (kapı yüzü -x'e bakar).</summary>
        public static void AlarmPanel(Transform parent, Vector3 center)
        {
            Transform g = B.Group(parent, "AlarmPanel");
            Box(g, "Box", center, V(0.04f, 0.34f, 0.14f), OfficeMaterials.Get("Housing"));
            Box(g, "Conduit", center + V(0f, 0.75f, 0f), V(0.03f, 1.2f, 0.03f), OfficeMaterials.Get("Metal"));
            for (int i = 0; i < 3; i++) Prim(g, PrimitiveType.Sphere, $"Lamp{i}", center + V(-0.025f, 0.1f - i * 0.1f, 0f), V(0.04f, 0.06f, 0.06f), Red);
        }

        public static GameObject Pillar(Transform parent, Vector3 center, Vector3 size) => Box(parent, "Pillar", center, size, OfficeMaterials.Get("Wall"), true);

        public static Light PointLight(Transform parent, string name, Vector3 position, Color color, float range, float intensity)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.range = range;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            return light;
        }
    }
}
