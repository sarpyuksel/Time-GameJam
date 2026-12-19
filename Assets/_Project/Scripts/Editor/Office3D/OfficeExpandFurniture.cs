using UnityEngine;
using D = Jam.Editor.Office3D.OfficeDressingLayout;
using X = Jam.Editor.Office3D.OfficeExpandLayout;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// ENV_Office/Expansion: büyüyen odaya yeni bölmeli masa sıraları, oturma köşesi, saksılar, ek armatürler ve cam duvar
    /// dikmeleri. Her çalıştırmada silinip yeniden kurulur. Eşyalar yer tutucu; model değiştirme kuralı ENV_Office ile aynı
    /// (tutucu + "Visual").
    /// </summary>
    internal static class OfficeExpandFurniture
    {
        private const float PartitionHeight = 1.3f;

        public static void Build(Transform expansion)
        {
            Transform cubicles = OfficeDressingBuilder.Group(expansion, "Cubicles");
            Transform props = OfficeDressingBuilder.Group(expansion, "Props");
            for (int i = 0; i < X.Desks.Length; i++) Workstation(cubicles, props, i + 5, X.Desks[i]);
            foreach (D.Model model in X.Models) OfficeDressingBuilder.PlaceModel(props, model);

            Transform fixtures = OfficeDressingBuilder.Group(expansion, "Fixtures");
            for (int i = 0; i < X.Fixtures.Length; i++) Fixture(fixtures, $"Fixture_Room{i + 5}", X.Fixtures[i]);

            Transform window = OfficeDressingBuilder.Group(expansion, "Window");
            var mullion = new Vector3(0.12f, 1.6f, 0.06f);
            for (int i = 2; i < X.MullionZ.Length; i++)
            {
                OfficeDressingBuilder.Box(window, $"Mullion{i + 1}", new Vector3(-8.05f, 1.7f, X.MullionZ[i]), mullion, "Metal", false);
            }
        }

        /// <summary>Bölme (arka + iki yan panel), masa, sandalye, monitör, klavye.</summary>
        private static void Workstation(Transform cubicles, Transform props, int number, Vector2 d)
        {
            Transform c = OfficeDressingBuilder.Group(cubicles, $"Cubicle{number}");
            float h = PartitionHeight;
            OfficeDressingBuilder.Box(c, "Back", new Vector3(d.x, h * 0.5f, d.y + 0.5f), new Vector3(1.8f, h, 0.05f), "Partition", true);
            OfficeDressingBuilder.Box(c, "BackTrim", new Vector3(d.x, h + 0.015f, d.y + 0.5f), new Vector3(1.8f, 0.03f, 0.07f), "Metal", false);
            foreach (float side in new[] { -0.92f, 0.92f })
            {
                string s = side < 0f ? "L" : "R";
                OfficeDressingBuilder.Box(c, "Side" + s, new Vector3(d.x + side, h * 0.5f, d.y), new Vector3(0.05f, h, 1.1f), "Partition", true);
                OfficeDressingBuilder.Box(c, "SideTrim" + s, new Vector3(d.x + side, h + 0.015f, d.y), new Vector3(0.07f, 0.03f, 1.1f), "Metal", false);
            }

            float yaw = (number * 37 % 50) - 25f; // sandalyeler hep aynı açıda durmasın
            Place(props, $"Desk{number}", "desk", new Vector3(d.x, 0f, d.y), new Vector3(1.6f, 0.75f, 0.8f), 0f, true);
            Place(props, $"Chair{number}", "chairDesk", new Vector3(d.x + 0.1f, 0f, d.y - 0.75f), new Vector3(0.6f, 1f, 0.6f), 180f + yaw, true);
            Place(props, $"Monitor{number}", "computerScreen", new Vector3(d.x, 0.75f, d.y + 0.3f), new Vector3(0.6f, 0.45f, 0.25f), yaw * 0.3f, false);
            Place(props, $"Keyboard{number}", "computerKeyboard", new Vector3(d.x, 0.75f, d.y - 0.15f), new Vector3(0.45f, 0.05f, 0.16f), 0f, false);
        }

        private static void Place(Transform parent, string name, string asset, Vector3 bottom, Vector3 fit, float yaw, bool collider)
        {
            OfficeDressingBuilder.PlaceModel(parent, new D.Model(name, asset, bottom, fit, yaw, collider));
        }

        private static void Fixture(Transform parent, string name, Vector3 center)
        {
            Transform f = OfficeDressingBuilder.Group(parent, name);
            OfficeDressingBuilder.Box(f, "Housing", center + new Vector3(0f, 0.025f, 0f), new Vector3(0.36f, 0.04f, 1.3f), "Metal", false);
            OfficeDressingBuilder.Box(f, "TubeA", center + new Vector3(-0.08f, -0.005f, 0f), new Vector3(0.05f, 0.03f, 1.2f), "Tube", false);
            OfficeDressingBuilder.Box(f, "TubeB", center + new Vector3(0.08f, -0.005f, 0f), new Vector3(0.05f, 0.03f, 1.2f), "Tube", false);
        }
    }
}
