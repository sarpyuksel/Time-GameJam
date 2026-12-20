using Jam.Core.State;
using Jam.Office3D.Director;
using UnityEditor;
using UnityEngine;
using L = Jam.Editor.Office3D.PS1MaterialLibrary;
using P = Jam.Editor.Office3D.OfficePalette;
using X = Jam.Editor.Office3D.OfficeExpandLayout;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Kasetler masada değil, odanın farklı yerlerinde: 1 cam duvarın pervazında, 2 oturma köşesindeki sehpada,
    /// 3 giriş köşesindeki açık karton kutunun içinde. Parlamaları çok hafiftir (saklı); Jam > Setup > 25 oda kilitlenince aranır. Her kaset yalnız kendi "Ready" beat'inde görünür (BeatVisibility)
    /// ve bulununca [E] ile doğrudan oynatılır. Masadaki kasetçalar artık kaset başlatmaz (etkileşim katmanından çıkar).
    /// </summary>
    internal static class HiddenCassettes
    {
        private readonly struct Hide
        {
            public readonly int Number;
            public readonly StoryBeat Ready;
            public readonly StoryBeat Playing;
            public readonly float Yaw;

            public Hide(int number, StoryBeat ready, StoryBeat playing, float yaw)
            {
                Number = number;
                Ready = ready;
                Playing = playing;
                Yaw = yaw;
            }
        }

        private static readonly Hide[] Hides =
        {
            new Hide(1, StoryBeat.A2_C1_Ready, StoryBeat.A2_C1_Playing, 20f),
            new Hide(2, StoryBeat.A2_C2_Ready, StoryBeat.A2_C2_Playing, -35f),
            new Hide(3, StoryBeat.A2_C3_Ready, StoryBeat.A2_C3_Playing, 60f),
        };

        public static void Place(Transform officeRoot)
        {
            Transform graybox = officeRoot.Find("Graybox");
            Transform markers = officeRoot.Find("Markers");
            Transform first = graybox != null ? graybox.Find("GB_Cassette1") : null;
            Transform firstSpot = markers != null ? markers.Find("Cassette1Spot") : null;
            if (first == null || firstSpot == null || !firstSpot.TryGetComponent(out BeatVisibility firstVis))
            {
                Setup.JamSetupUtil.Error("GB_Cassette1 / Markers/Cassette1Spot yok. Önce 13 ve 10 numaralı menüler.");
                return;
            }
            var template = new SerializedObject(firstVis);
            Object timeline = template.FindProperty("timeline").objectReferenceValue;
            Object beatChanged = template.FindProperty("beatChanged").objectReferenceValue;
            Material material = L.Ensure("HiddenCassette", new L.Spec(null, P.Amber, 0f, P.Hdr(P.Amber, 0.1f)));

            foreach (Hide hide in Hides)
            {
                Vector3? position = PositionFor(hide.Number, officeRoot);
                if (position == null) continue;

                Transform cassette = graybox.Find($"GB_Cassette{hide.Number}");
                if (cassette == null)
                {
                    cassette = Object.Instantiate(first.gameObject, graybox).transform;
                    cassette.name = $"GB_Cassette{hide.Number}";
                }
                cassette.SetPositionAndRotation(position.Value, Quaternion.Euler(0f, hide.Yaw, 0f));
                cassette.localScale = X.CassetteSize;
                if (cassette.TryGetComponent(out MeshRenderer r))
                {
                    r.enabled = true;
                    r.sharedMaterial = material;
                }

                Transform spot = markers.Find($"Cassette{hide.Number}Spot");
                if (spot == null)
                {
                    spot = new GameObject($"Cassette{hide.Number}Spot").transform;
                    spot.SetParent(markers, false);
                }
                spot.position = position.Value;
                var vis = spot.TryGetComponent(out BeatVisibility existing) ? existing : spot.gameObject.AddComponent<BeatVisibility>();
                var so = new SerializedObject(vis);
                so.FindProperty("timeline").objectReferenceValue = timeline;
                so.FindProperty("beatChanged").objectReferenceValue = beatChanged;
                so.FindProperty("showFrom").intValue = (int)hide.Ready;
                so.FindProperty("hideFrom").intValue = (int)hide.Playing;
                SerializedProperty targets = so.FindProperty("targets");
                targets.arraySize = 1;
                targets.GetArrayElementAtIndex(0).objectReferenceValue = cassette.gameObject;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            Transform player = graybox.Find("GB_CassettePlayer");
            if (player != null) player.gameObject.layer = 0; // masadaki kasetçalar: artık süs, kaset başlatmaz
        }

        private static Vector3? PositionFor(int number, Transform officeRoot)
        {
            switch (number)
            {
                case 1:
                    return X.Cassette1Position;
                case 2:
                {
                    Bounds? b = BoundsOf(officeRoot, "ENV_Office/Expansion/Props/CoffeeTable");
                    return b == null ? (Vector3?)null : new Vector3(b.Value.center.x + 0.2f, b.Value.max.y + 0.018f, b.Value.center.z);
                }
                case 3:
                {
                    Bounds? b = BoundsOf(officeRoot, "ENV_Office/Props/Box2");
                    return b == null ? (Vector3?)null : new Vector3(b.Value.center.x, b.Value.max.y - 0.07f, b.Value.center.z);
                }
                default:
                    return null;
            }
        }

        private static Bounds? BoundsOf(Transform officeRoot, string path)
        {
            Transform t = officeRoot.Find(path);
            if (t == null)
            {
                Setup.JamSetupUtil.Warn($"{path} yok; o kaset yerleştirilmedi.");
                return null;
            }
            return OfficeDressingBuilder.WorldBounds(t.gameObject);
        }
    }
}
