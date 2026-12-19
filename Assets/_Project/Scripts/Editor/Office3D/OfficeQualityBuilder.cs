using System.Collections.Generic;
using Jam.Office3D.Rendering;
using UnityEditor;
using UnityEngine;
using L = Jam.Editor.Office3D.PS1MaterialLibrary;
using P = Jam.Editor.Office3D.OfficePalette;
using Q = Jam.Editor.Office3D.OfficeQualityLayout;

namespace Jam.Editor.Office3D
{
    /// <summary>Menü 19'un kurduğu "OfficeRoot/QualityPass": her çalıştırmada silinip yeniden kurulur (menüye ait).</summary>
    internal static class OfficeQualityBuilder
    {
        public const string RootName = "QualityPass";
        private const float GlowIntensity = 1.2f;

        private static readonly Dictionary<string, Color> Flat = new Dictionary<string, Color>
        {
            { "Mug", P.Hex(0xE8E4DA) }, { "MugRed", P.Hex(0x9C3B30) }, { "Paper", P.Hex(0xE6E1D3) },
            { "FolderBlue", P.Hex(0x35557A) }, { "Cork", P.Hex(0x8A6440) }, { "Sticky", P.Hex(0xE8D35A) },
            { "StickyPink", P.Hex(0xE58FA6) }, { "DarkPanel", P.Hex(0x15181C) }, { "PosterTeal", P.Hex(0x2F6F6A) },
            { "PosterOrange", P.Hex(0xB8602E) }, { "ExtRed", P.Hex(0xB0221C) }, { "Vent", P.Hex(0x7C848C) },
        };

        private static readonly Dictionary<string, Color> Glow = new Dictionary<string, Color>
        {
            { "ScreenSleep", P.Hex(0x1C3A66) }, { "ExitGreen", P.Hex(0x2BD46A) }, { "FloorAmber", P.Amber },
        };

        public static int Build(Transform officeRoot)
        {
            Transform old = officeRoot.Find(RootName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var root = new GameObject(RootName).transform;
            root.SetParent(officeRoot, false);

            int count = 0;
            foreach (OfficeDressingLayout.Model model in Q.Models)
            {
                if (OfficeDressingBuilder.PlaceModel(root, model) != null) count++;
            }
            foreach (Q.Prop prop in Q.Props)
            {
                Place(root, prop);
                count++;
            }
            return count;
        }

        /// <summary>RetroScreen iç çözünürlüğünü 640×360 yapar (PS1 görünümü korunur, detay ~%78 artar).</summary>
        public static bool SetResolution640(GameObject sceneRoot)
        {
            var retro = sceneRoot.GetComponentInChildren<RetroScreen>(true);
            if (retro == null) return false;
            var so = new SerializedObject(retro);
            so.FindProperty("preset").intValue = (int)RetroResolution.Res640x360;
            so.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        private static void Place(Transform root, Q.Prop prop)
        {
            GameObject go = GameObject.CreatePrimitive(prop.Shape);
            go.name = prop.Name;
            go.transform.SetParent(root, false);
            go.transform.SetPositionAndRotation(prop.Center, Quaternion.Euler(0f, prop.Yaw, 0f));
            go.transform.localScale = prop.Size;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = MaterialFor(prop);
            go.isStatic = true;
        }

        private static Material MaterialFor(Q.Prop prop)
        {
            string key = "Q_" + prop.Material;
            if (prop.Glow && Glow.TryGetValue(prop.Material, out Color glow)) return L.Glow(key, glow, GlowIntensity);
            return L.Flat(key, Flat.TryGetValue(prop.Material, out Color flat) ? flat : Color.magenta);
        }
    }
}
