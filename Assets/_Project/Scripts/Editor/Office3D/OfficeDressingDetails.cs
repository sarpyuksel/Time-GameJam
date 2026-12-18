using Jam.Office3D.Director;
using UnityEditor;
using UnityEngine;
using D = Jam.Editor.Office3D.OfficeDressingLayout;
using P = Jam.Editor.Office3D.OfficePalette;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Kenney'de olmayan objeler graybox ölçüsünden dokulu basit modelle: kâğıtlar, telefon, otomat, ofis ve asansör
    /// kapıları, 7-segment duvar saati, floresan armatürler, masa lambası (LampOn), toz partikülleri.
    /// </summary>
    internal static class OfficeDressingDetails
    {
        public const string LampOnName = "LampOn";

        public static void Build(Transform root, Transform props)
        {
            OfficeDressingBuilder.Holder(props, "Papers", out Transform papers);
            Box(papers, "Stack", V(-0.45f, 0.77f, 2.35f), V(0.3f, 0.04f, 0.22f), "Paper");
            Box(papers, "Sheet", V(-0.38f, 0.795f, 2.33f), V(0.22f, 0.01f, 0.3f), "Paper");

            OfficeDressingBuilder.Holder(props, "Phone", out Transform phone);
            Box(phone, "Base", V(-3f, 0.785f, 0.5f), V(0.22f, 0.07f, 0.18f), "DarkPlastic");
            Box(phone, "Handset", V(-3f, 0.835f, 0.56f), V(0.2f, 0.04f, 0.06f), "Housing");
            Box(phone, "Keypad", V(-3f, 0.822f, 0.46f), V(0.1f, 0.005f, 0.07f), "Paper");

            OfficeDressingBuilder.Holder(props, "Vending", out Transform vending);
            Box(vending, "Body", V(-4.55f, 0.95f, 4.8f), V(0.8f, 1.9f, 0.9f), "Housing");
            Box(vending, "Glow", V(-4.145f, 1.2f, 4.68f), V(0.02f, 1.2f, 0.55f), "VendingGlow");
            Box(vending, "Buttons", V(-4.145f, 1.25f, 5.1f), V(0.02f, 0.5f, 0.16f), "Metal");
            Box(vending, "Slot", V(-4.145f, 0.3f, 4.75f), V(0.02f, 0.18f, 0.6f), "DarkPlastic");

            OfficeDressingBuilder.Holder(props, "OfficeDoor", out Transform door);
            Box(door, "Slab", V(5f, 1.05f, 3f), V(0.05f, 2.1f, 1f), "Wood");
            Box(door, "Handle", V(4.955f, 1.0f, 2.62f), V(0.04f, 0.03f, 0.15f), "Metal");
            Box(door, "FrameTop", V(4.99f, 2.13f, 3f), V(0.12f, 0.06f, 1.12f), "Metal");
            Box(door, "FrameL", V(4.99f, 1.05f, 2.47f), V(0.12f, 2.1f, 0.06f), "Metal");
            Box(door, "FrameR", V(4.99f, 1.05f, 3.53f), V(0.12f, 2.1f, 0.06f), "Metal");

            Transform elevator = OfficeDressingBuilder.Group(root, "Elevator");
            ElevatorDoor(elevator, "Door_L", V(-0.3f, 1.05f, -10.12f));
            ElevatorDoor(elevator, "Door_R", V(0.3f, 1.05f, -10.12f));
            Box(elevator, "Handrail", V(0f, 0.95f, -11.97f), V(1.6f, 0.04f, 0.05f), "Metal");

            BuildClock(OfficeDressingBuilder.Group(root, "WallClock"));
            BuildFixtures(OfficeDressingBuilder.Group(root, "Fixtures"));
            BuildLamp(props.Find("DeskLamp"));
            BuildDust(OfficeDressingBuilder.Group(root, "Dust"));
        }

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        private static GameObject Box(Transform parent, string name, Vector3 center, Vector3 size, string material, bool collider = false) =>
            OfficeDressingBuilder.Box(parent, name, center, size, material, collider);

        // ElevatorDoors tutucuyu kaydırır (collider tutucuda); görsel Visual'da, model değişince bağlantı bozulmaz.
        private static void ElevatorDoor(Transform parent, string name, Vector3 center)
        {
            var size = V(0.6f, 2.1f, 0.05f);
            Transform holder = OfficeDressingBuilder.Holder(parent, name, out Transform visual);
            holder.position = center;
            holder.gameObject.AddComponent<BoxCollider>().size = size;
            Box(visual, "Panel", center, size, "ElevatorPanel");
        }

        // Büyük, yüksek kontrastlı 7-segment saat: metal çerçeve + gece laciverti plaka + kalın segmentler.
        private static void BuildClock(Transform clock)
        {
            Vector3 c = D.ClockCenter;
            Box(clock, "Bezel", c, D.ClockBezelSize, "Metal");
            float plateZ = c.z - (D.ClockBezelSize.z + D.ClockPlateSize.z) * 0.5f;
            Box(clock, "Plate", V(c.x, c.y, plateZ), D.ClockPlateSize, "Housing");
            float z = plateZ - D.ClockPlateSize.z * 0.5f - 0.005f;

            float h = D.ClockDigitHeight;
            float w = D.ClockDigitWidth;
            float t = D.ClockSegmentThickness;
            var horizontal = V(w, t, 0.01f);
            var vertical = V(t, h * 0.5f, 0.01f);
            // a, b, c, d, e, f, g (SevenSegmentDisplay sırası)
            Vector3[] offsets = { V(0f, h * 0.5f, 0f), V(w * 0.5f, h * 0.25f, 0f), V(w * 0.5f, -h * 0.25f, 0f), V(0f, -h * 0.5f, 0f),
                                  V(-w * 0.5f, -h * 0.25f, 0f), V(-w * 0.5f, h * 0.25f, 0f), V(0f, 0f, 0f) };
            var segments = new Renderer[D.ClockDigitX.Length * 7];
            for (int d = 0; d < D.ClockDigitX.Length; d++)
            {
                for (int s = 0; s < 7; s++)
                {
                    bool isVertical = s != 0 && s != 3 && s != 6;
                    Vector3 p = V(c.x + D.ClockDigitX[d], c.y, z) + offsets[s];
                    segments[d * 7 + s] = Box(clock, $"D{d}_{(char)('a' + s)}", p, isVertical ? vertical : horizontal, "ClockSegment")
                        .GetComponent<Renderer>();
                }
            }
            var dot = V(t, t, 0.01f);
            Renderer[] colon =
            {
                Box(clock, "ColonTop", V(c.x, c.y + h * 0.22f, z), dot, "ClockSegment").GetComponent<Renderer>(),
                Box(clock, "ColonBottom", V(c.x, c.y - h * 0.22f, z), dot, "ClockSegment").GetComponent<Renderer>(),
            };
            var display = clock.gameObject.AddComponent<SevenSegmentDisplay>();
            var so = new SerializedObject(display);
            Fill(so.FindProperty("segments"), segments);
            Fill(so.FindProperty("colon"), colon);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Fill(SerializedProperty list, Object[] items)
        {
            list.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }

        private static void BuildFixtures(Transform fixtures)
        {
            Transform elevator = OfficeDressingBuilder.Group(fixtures, "Fixture_Elevator");
            Box(elevator, "Housing", D.ElevatorFixture + V(0f, 0.02f, 0f), V(0.7f, 0.04f, 0.7f), "Metal");
            Box(elevator, "Panel", D.ElevatorFixture, V(0.6f, 0.02f, 0.6f), "TubeElevator");
            for (int i = 0; i < D.CorridorFixtures.Length; i++) Fixture(fixtures, $"Fixture_Corridor{i + 1}", D.CorridorFixtures[i]);
            for (int i = 0; i < D.RoomFixtures.Length; i++) Fixture(fixtures, $"Fixture_Room{i + 1}", D.RoomFixtures[i]);
        }

        private static void Fixture(Transform parent, string name, Vector3 center)
        {
            Transform f = OfficeDressingBuilder.Group(parent, name);
            Box(f, "Housing", center + V(0f, 0.025f, 0f), V(0.36f, 0.04f, 1.3f), "Metal");
            Box(f, "TubeA", center + V(-0.08f, -0.005f, 0f), V(0.05f, 0.03f, 1.2f), "Tube");
            Box(f, "TubeB", center + V(0.08f, -0.005f, 0f), V(0.05f, 0.03f, 1.2f), "Tube");
        }

        private static void BuildLamp(Transform lamp)
        {
            if (lamp == null) return;
            var on = new GameObject(LampOnName);
            on.transform.SetParent(lamp, true);
            on.transform.position = D.LampLight;
            Box(on.transform, "Bulb", D.LampLight + V(0f, -0.03f, 0f), V(0.07f, 0.03f, 0.07f), "LampBulb");
            var lightGo = new GameObject("LampLight");
            lightGo.transform.SetParent(on.transform, false);
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = P.Amber;
            light.range = 3.2f;
            light.intensity = 2.2f;
            light.shadows = LightShadows.None;
            on.SetActive(false); // BeatVisibility A2_C2_Return'den itibaren açar
        }

        private static void BuildDust(Transform dust)
        {
            Dust(dust, "Dust_Room", V(0f, 1.5f, 2f), V(9.5f, 2.8f, 7.5f), 160);
            Dust(dust, "Dust_Corridor", V(0f, 1.4f, -6f), V(2.2f, 2.6f, 7.5f), 70);
        }

        private static void Dust(Transform parent, string name, Vector3 center, Vector3 size, int max)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = center;
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.prewarm = true;
            main.startLifetime = 14f;
            main.startSpeed = 0.02f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.008f, 0.02f);
            main.startColor = new Color(P.PaleFluorescent.r, P.PaleFluorescent.g, P.PaleFluorescent.b, 0.35f);
            main.maxParticles = max;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission;
            emission.rateOverTime = max / 14f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = size;
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.04f;
            noise.frequency = 0.2f;
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = DustMaterial.Get();
        }
    }
}
