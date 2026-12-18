using Jam.Editor.Setup;
using UnityEngine;
using L = Jam.Editor.Office3D.PS1MaterialLibrary;

namespace Jam.Editor.Office3D
{
    /// <summary>S-04 graybox objeleri (fatura, 3 ödül, gri Excel ekranı, masa lambası ışığı, hayalet) ve AudioSource'lar.
    /// Transform/materyal yalnız OLUŞTURULURKEN yazılır; sonradan elle yapılan yerleşim tekrar çalıştırmada bozulmaz.</summary>
    internal static class S04Props
    {
        private static readonly Color Paper = new Color(0.9f, 0.88f, 0.8f);
        private static readonly Color DriedFlower = new Color(0.85f, 0.55f, 0.25f);
        private static readonly Color Watercolor = new Color(0.35f, 0.7f, 0.75f);
        private static readonly Color Amber = new Color(1f, 0.65f, 0.15f);
        private static readonly Color ExcelGray = new Color(0.6f, 0.62f, 0.6f);
        private static readonly Color GhostPale = new Color(0.7f, 0.8f, 0.9f);
        private static readonly Color LampWarm = new Color(1f, 0.72f, 0.42f);
        private const float AmberGlow = 1.4f;
        private const float ExcelGlow = 0.7f;
        private const float LampIntensity = 2f;
        private const float LampRange = 3.5f;
        private const float GhostHeight = 1.8f;
        private const float GhostRadius = 0.3f;

        public static GameObject Bill(Transform parent) => Block(parent, "GB_Bill", PrimitiveType.Sphere, new Vector3(0f, 1f, 0f), Vector3.zero, Vector3.one * 0.1f, L.Flat("S04_Paper", Paper));
        public static GameObject RewardC1(Transform parent) => Block(parent, "GB_Reward_C1", PrimitiveType.Cube, new Vector3(-0.1f, 0.77f, 2.6f), Vector3.zero, new Vector3(0.12f, 0.04f, 0.12f), L.Flat("S04_DriedFlower", DriedFlower));
        public static GameObject RewardC2(Transform parent) => Block(parent, "GB_Reward_C2", PrimitiveType.Cube, new Vector3(0.37f, 0.87f, 2.74f), new Vector3(-10f, 0f, 0f), new Vector3(0.18f, 0.24f, 0.015f), L.Flat("S04_Watercolor", Watercolor));
        public static GameObject RewardC3(Transform parent) => Block(parent, "GB_Reward_C3", PrimitiveType.Cube, new Vector3(0.55f, 0.79f, 2.2f), new Vector3(0f, 30f, 0f), new Vector3(0.08f, 0.04f, 0.08f), L.Glow("S04_Amber", Amber, AmberGlow));
        public static GameObject ExcelScreen(Transform parent) => Block(parent, "GB_ExcelScreen", PrimitiveType.Cube, new Vector3(0f, 0.95f, 2.77f), Vector3.zero, new Vector3(0.5f, 0.34f, 0.01f), L.Glow("S04_Excel", ExcelGray, ExcelGlow));

        public static AudioSource Audio(Transform parent, string name, Vector3 position, bool loop)
        {
            GameObject go = SetupRetroScreen.Child(parent, name);
            if (go.GetComponent<AudioSource>() == null) go.transform.position = position;
            var src = PlayerRigBuilder.GetOrAdd<AudioSource>(go);
            src.playOnAwake = false;
            src.loop = loop;
            src.spatialBlend = 1f;
            return src;
        }

        /// <summary>Masa lambasının sıcak ışığı; başta KAPALI (LampOnEffect yakar). Ayarlar yalnız oluşturulurken yazılır.</summary>
        public static Light DeskLampLight(Transform parent)
        {
            Transform existing = parent.Find("GB_DeskLamp_Light");
            if (existing != null) return existing.GetComponent<Light>();
            GameObject go = SetupRetroScreen.Child(parent, "GB_DeskLamp_Light");
            go.transform.position = new Vector3(0.7f, 1.2f, 2.75f);
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = LampWarm;
            light.intensity = LampIntensity;
            light.range = LampRange;
            light.shadows = LightShadows.None;
            light.enabled = false;
            return light;
        }

        /// <summary>Ayak ucu pivot'lu hayalet görseli: boş "GhostVisual" + içinde kapsül. Başta kapalıdır.</summary>
        public static GameObject GhostVisual(Transform parent)
        {
            Transform existing = parent.Find("GhostVisual");
            if (existing != null) return existing.gameObject;
            var root = new GameObject("GhostVisual");
            root.transform.SetParent(parent, false);
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "GB_Ghost";
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0f, GhostHeight * 0.5f, 0f);
            body.transform.localScale = new Vector3(GhostRadius * 2f, GhostHeight * 0.5f, GhostRadius * 2f);
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.GetComponent<Renderer>().sharedMaterial = L.Flat("S04_Ghost", GhostPale);
            root.SetActive(false);
            return root;
        }

        private static GameObject Block(Transform parent, string name, PrimitiveType type, Vector3 position, Vector3 euler, Vector3 scale, Material material)
        {
            Transform existing = parent.Find(name);
            if (existing != null) return existing.gameObject;
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(euler));
            go.transform.localScale = scale;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = material;
            go.SetActive(false);
            return go;
        }
    }
}
