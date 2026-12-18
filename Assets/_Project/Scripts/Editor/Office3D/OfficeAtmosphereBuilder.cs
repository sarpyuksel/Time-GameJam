using Jam.Core.Events;
using Jam.Core.State;
using Jam.Editor.Setup;
using Jam.Office3D.Director;
using Jam.Office3D.Rendering;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using P = Jam.Editor.Office3D.OfficePalette;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Ofis atmosferi (ART_DIRECTION §3.1–3.3): Exp² sis + bölge yoğunlukları, karanlık ortam ışığı, kamera arka planı,
    /// iki titrek floresan, masa lambası anahtarı (A2_C2_Return), Forward render yolu (PS1_Lit vertex ışığı için).
    /// Sahne tarafındaki objeler OfficeRoot/Lighting altında; ENV_Office içindekilere referans verir.
    /// </summary>
    internal static class OfficeAtmosphereBuilder
    {
        private const string ElevatorLight = "GB_Light_Elevator";
        private const float FogElevator = 0.06f;
        private const float FogCorridor = 0.11f;
        private const float FogRoom = 0.04f;
        private const int IgnoreRaycastLayer = 2;

        public static void Apply(Transform officeRoot, GameObject env, Camera mainCamera, TimelineStateSO timeline, StoryBeatEventSO beatChanged)
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = P.NightNavy;
            RenderSettings.fogDensity = FogElevator;
            Color ambient = Color.Lerp(P.NightNavy, P.SteelGray, 0.6f);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = ambient;
            var probe = new SphericalHarmonicsL2();
            probe.AddAmbientLight(ambient);
            RenderSettings.ambientProbe = probe;

            if (mainCamera != null)
            {
                mainCamera.clearFlags = CameraClearFlags.SolidColor;
                mainCamera.backgroundColor = P.NightNavy;
            }

            Transform lighting = SetupRetroScreen.Child(officeRoot, "Lighting").transform;
            Transform lights = officeRoot.Find("Lights");
            Light elevatorLight = lights != null ? lights.Find(ElevatorLight)?.GetComponent<Light>() : null;
            if (elevatorLight != null) elevatorLight.color = new Color(0.72f, 0.92f, 0.78f);

            Flicker(lighting, "Flicker_Elevator", elevatorLight, env.transform.Find("Fixtures/Fixture_Elevator/Panel"));
            Transform corridor = env.transform.Find($"Fixtures/Fixture_Corridor{OfficeDressingLayout.FlickeringCorridorFixture + 1}");
            Flicker(lighting, "Flicker_Corridor", null, corridor?.Find("TubeA"), corridor?.Find("TubeB"));

            Transform zones = SetupRetroScreen.Child(lighting, "FogZones").transform;
            FogZoneAt(zones, "Fog_Elevator", new Vector3(0f, 1.3f, -11f), new Vector3(2f, 2.6f, 2f), FogElevator);
            FogZoneAt(zones, "Fog_Corridor", new Vector3(0f, 1.4f, -6f), new Vector3(2.4f, 2.8f, 7.6f), FogCorridor);
            FogZoneAt(zones, "Fog_Room", new Vector3(0f, 1.5f, 2.2f), new Vector3(10f, 3f, 7.6f), FogRoom);

            Transform lampOn = env.transform.Find($"Props/DeskLamp/{OfficeDressingDetails.LampOnName}");
            if (lampOn != null) LampSwitch(lighting, lampOn.gameObject, timeline, beatChanged);
            UseForwardPath();
        }

        private static void Flicker(Transform parent, string name, Light light, params Transform[] tubes)
        {
            var flicker = PlayerRigBuilder.GetOrAdd<FluorescentFlicker>(SetupRetroScreen.Child(parent, name));
            var so = new SerializedObject(flicker);
            so.FindProperty("targetLight").objectReferenceValue = light;
            SerializedProperty list = so.FindProperty("tubes");
            list.arraySize = 0;
            foreach (Transform tube in tubes)
            {
                if (tube == null || !tube.TryGetComponent(out Renderer r)) continue;
                list.arraySize++;
                list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = r;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void FogZoneAt(Transform parent, string name, Vector3 center, Vector3 size, float density)
        {
            GameObject go = SetupRetroScreen.Child(parent, name);
            go.layer = IgnoreRaycastLayer;
            go.transform.position = center;
            var box = PlayerRigBuilder.GetOrAdd<BoxCollider>(go);
            box.isTrigger = true;
            box.size = size;
            var zone = PlayerRigBuilder.GetOrAdd<FogZone>(go);
            var so = new SerializedObject(zone);
            so.FindProperty("density").floatValue = density;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void LampSwitch(Transform parent, GameObject lampOn, TimelineStateSO timeline, StoryBeatEventSO beatChanged)
        {
            var vis = PlayerRigBuilder.GetOrAdd<BeatVisibility>(SetupRetroScreen.Child(parent, "DeskLampSwitch"));
            var so = new SerializedObject(vis);
            so.FindProperty("timeline").objectReferenceValue = timeline;
            so.FindProperty("beatChanged").objectReferenceValue = beatChanged;
            so.FindProperty("showFrom").intValue = (int)StoryBeat.A2_C2_Return;
            so.FindProperty("hideFrom").intValue = (int)StoryBeat.None;
            SerializedProperty targets = so.FindProperty("targets");
            targets.arraySize = 1;
            targets.GetArrayElementAtIndex(0).objectReferenceValue = lampOn;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>PS1_Lit ek ışıkları vertex'te Forward döngüsüyle okur; Forward+ bunları vermez.</summary>
        private static void UseForwardPath()
        {
            for (int i = 0; i < QualitySettings.count; i++)
            {
                if (!(QualitySettings.GetRenderPipelineAssetAt(i) is UniversalRenderPipelineAsset urp)) continue;
                urp.maxAdditionalLightsCount = 8;
                var so = new SerializedObject(urp);
                SerializedProperty mode = so.FindProperty("m_AdditionalLightsRenderingMode");
                if (mode != null && mode.intValue == (int)LightRenderingMode.Disabled) mode.intValue = (int)LightRenderingMode.PerPixel;
                SerializedProperty perObject = so.FindProperty("m_AdditionalLightsPerObjectLimit");
                if (perObject != null) perObject.intValue = 8;
                so.ApplyModifiedPropertiesWithoutUndo();
                SerializedProperty list = so.FindProperty("m_RendererDataList");
                for (int r = 0; r < list.arraySize; r++)
                {
                    if (!(list.GetArrayElementAtIndex(r).objectReferenceValue is UniversalRendererData data)) continue;
                    if (data.renderingMode == RenderingMode.Forward) continue;
                    data.renderingMode = RenderingMode.Forward;
                    EditorUtility.SetDirty(data);
                    JamSetupUtil.Log($"{data.name}: render yolu Forward yapıldı (PS1_Lit vertex ışığı).");
                }
                EditorUtility.SetDirty(urp);
            }
            AssetDatabase.SaveAssets();
        }
    }
}
