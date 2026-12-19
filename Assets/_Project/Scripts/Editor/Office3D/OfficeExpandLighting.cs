using Jam.Office3D.Rendering;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using X = Jam.Editor.Office3D.OfficeExpandLayout;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Büyük oda ışığı: dört güçlü tavan ışığı (ikisi yeni), daha aydınlık ortam ışığı, daha seyrek oda sisi.
    /// Yeni ışıklar BeatLightPreset'e de eklenir; soğuktan sıcağa geçiş onlarda da çalışır.
    /// </summary>
    internal static class OfficeExpandLighting
    {
        private const string ElevatorLight = "GB_Light_Elevator";

        public static void Apply(Transform officeRoot)
        {
            Transform lights = officeRoot.Find("Lights");
            Transform template = lights != null ? lights.Find("GB_Light_RoomL") : null;
            if (template == null)
            {
                Setup.JamSetupUtil.Warn("Lights/GB_Light_RoomL yok; oda ışıkları atlandı.");
                return;
            }
            foreach (var (name, position) in X.RoomLights)
            {
                Transform t = lights.Find(name);
                if (t == null)
                {
                    t = Object.Instantiate(template.gameObject, lights).transform;
                    t.name = name;
                }
                t.position = position;
                Light light = t.GetComponent<Light>();
                light.intensity = X.RoomLightIntensity;
                light.range = X.RoomLightRange;
            }
            WirePreset(officeRoot, lights);
            Fog(officeRoot.Find("Lighting/FogZones/Fog_Room"));

            // Bölme panelleri koyu lacivertti; açık gri ofis bölmesi (yer tutucu, sonra modelle değişir).
            Material partition = OfficeMaterials.Get("Partition");
            partition.SetColor("_BaseColor", X.PartitionTint);
            EditorUtility.SetDirty(partition);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = X.Ambient;
            var probe = new SphericalHarmonicsL2();
            probe.AddAmbientLight(X.Ambient);
            RenderSettings.ambientProbe = probe;
        }

        internal static void WirePreset(Transform officeRoot, Transform lights)
        {
            Transform lighting = officeRoot.Find("Lighting");
            if (lighting == null || !lighting.TryGetComponent(out BeatLightPreset preset)) return;
            Light[] all = System.Array.FindAll(lights.GetComponentsInChildren<Light>(true), l => l.name != ElevatorLight);
            var so = new SerializedObject(preset);
            SerializedProperty list = so.FindProperty("lights");
            list.arraySize = all.Length;
            for (int i = 0; i < all.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = all[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Fog(Transform zone)
        {
            if (zone == null) return;
            zone.position = X.FogRoomCenter;
            if (zone.TryGetComponent(out BoxCollider box)) box.size = X.FogRoomSize;
            if (!zone.TryGetComponent(out FogZone fog)) return;
            var so = new SerializedObject(fog);
            so.FindProperty("density").floatValue = X.RoomFog;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
