using Jam.Core.Events;
using Jam.Core.State;
using Jam.Office3D.Director;
using Jam.Office3D.Rendering;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// OfficeRoot/Lighting: iki global Volume (Base + Warm) ve BeatLightPreset (soğuk → sıcak basamakları, STORYBOARD §1/§3).
    /// Ayrıca Kaset 1 için BeatVisibility örneği (A2_C1_Ready'de belirir, A2_C1_Playing'de kaybolur).
    /// </summary>
    internal static class OfficeLightingBuilder
    {
        private readonly struct Step
        {
            public readonly StoryBeat From;
            public readonly Color Color;
            public readonly float Intensity;
            public readonly float Warm;

            public Step(StoryBeat from, Color color, float intensity, float warm)
            {
                From = from;
                Color = color;
                Intensity = intensity;
                Warm = warm;
            }
        }

        // Soğuk floresan → her kaset dönüşünde biraz daha sıcak → Perde 3 tamamen sıcak.
        private static readonly Step[] Steps =
        {
            new Step(StoryBeat.None,         new Color(0.82f, 0.9f, 1f),  1f,    0f),
            new Step(StoryBeat.A2_C1_Return, new Color(0.95f, 0.93f, 0.88f), 1f,  0.33f),
            new Step(StoryBeat.A2_C2_Return, new Color(1f, 0.86f, 0.7f),  1.05f, 0.66f),
            new Step(StoryBeat.A2_C3_Return, new Color(1f, 0.78f, 0.55f), 1.1f,  1f),
        };

        private const string ExcludedLight = "GB_Light_Elevator";
        private static readonly Vector3 CassetteSize = new Vector3(0.12f, 0.03f, 0.08f);

        public static void Ensure(Transform officeRoot, TimelineStateSO timeline, StoryBeatEventSO beatChanged)
        {
            GameObject lighting = SetupRetroScreen.Child(officeRoot, "Lighting");
            EnsureVolume(lighting.transform, "OfficeVolume_Base", OfficeVolumeProfiles.BasePath, 0f, 1f);
            Volume warm = EnsureVolume(lighting.transform, "OfficeVolume_Warm", OfficeVolumeProfiles.WarmPath, 1f, 0f);

            // Asansör ışığı yeşilimsi ve titrek kalır (ART_DIRECTION §3, Jam > Setup > 14): beat renginden muaf.
            Light[] lights = officeRoot.Find("Lights") != null
                ? System.Array.FindAll(officeRoot.Find("Lights").GetComponentsInChildren<Light>(true), l => l.name != ExcludedLight)
                : new Light[0];

            var preset = PlayerRigBuilder.GetOrAdd<BeatLightPreset>(lighting);
            var so = new SerializedObject(preset);
            so.FindProperty("timeline").objectReferenceValue = timeline;
            so.FindProperty("beatChanged").objectReferenceValue = beatChanged;
            so.FindProperty("warmVolume").objectReferenceValue = warm;
            SerializedProperty lightList = so.FindProperty("lights");
            lightList.arraySize = lights.Length;
            for (int i = 0; i < lights.Length; i++) lightList.GetArrayElementAtIndex(i).objectReferenceValue = lights[i];

            SerializedProperty steps = so.FindProperty("steps");
            if (steps.arraySize == 0) // ince ayar yapılmışsa ezme
            {
                steps.arraySize = Steps.Length;
                for (int i = 0; i < Steps.Length; i++)
                {
                    SerializedProperty e = steps.GetArrayElementAtIndex(i);
                    e.FindPropertyRelative("fromBeat").intValue = (int)Steps[i].From;
                    e.FindPropertyRelative("color").colorValue = Steps[i].Color;
                    e.FindPropertyRelative("intensityScale").floatValue = Steps[i].Intensity;
                    e.FindPropertyRelative("warmWeight").floatValue = Steps[i].Warm;
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void EnsureCassette1Demo(Transform officeRoot, TimelineStateSO timeline, StoryBeatEventSO beatChanged)
        {
            Transform spot = officeRoot.Find("Markers/Cassette1Spot");
            Transform graybox = officeRoot.Find("Graybox");
            if (spot == null || graybox == null) return;

            Transform cassette = graybox.Find("GB_Cassette1");
            if (cassette == null)
            {
                GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = "GB_Cassette1";
                go.layer = LayerMask.NameToLayer("Interactable");
                cassette = go.transform;
                cassette.SetParent(graybox, false);
            }
            cassette.position = spot.position;
            cassette.localScale = CassetteSize;

            var vis = PlayerRigBuilder.GetOrAdd<BeatVisibility>(spot.gameObject);
            var so = new SerializedObject(vis);
            so.FindProperty("timeline").objectReferenceValue = timeline;
            so.FindProperty("beatChanged").objectReferenceValue = beatChanged;
            so.FindProperty("showFrom").intValue = (int)StoryBeat.A2_C1_Ready;
            so.FindProperty("hideFrom").intValue = (int)StoryBeat.A2_C1_Playing;
            SerializedProperty targets = so.FindProperty("targets");
            targets.arraySize = 1;
            targets.GetArrayElementAtIndex(0).objectReferenceValue = cassette.gameObject;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Volume EnsureVolume(Transform parent, string objectName, string profilePath, float priority, float weight)
        {
            GameObject go = SetupRetroScreen.Child(parent, objectName);
            bool isNew = !go.TryGetComponent(out Volume volume);
            if (isNew) volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = priority;
            volume.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
            if (isNew) volume.weight = weight;
            return volume;
        }
    }
}
