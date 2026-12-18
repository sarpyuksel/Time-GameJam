using UnityEngine;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// ENV_Office giydirme verisi: graybox ölçüleri (OfficeGrayboxLayout) üstüne malzeme, Kenney modelleri, pencere,
    /// floresan armatürler ve bölmeler. Konumlar dünya uzayında (ENV_Office kökü orijinde).
    /// Model değiştirme: her prop "Props/{Name}" tutucusu (konum + collider) ve altındaki "Visual" objesidir.
    /// Yeni modeli Visual'ın altına koyup eskisini kaldırmak yeterli; tutucu, collider ve bağlantılar yerinde kalır.
    /// </summary>
    internal static class OfficeDressingLayout
    {
        internal readonly struct Piece
        {
            public readonly string Name;
            public readonly Vector3 Center;
            public readonly Vector3 Size;
            public readonly string Material;

            public Piece(string name, Vector3 center, Vector3 size, string material)
            {
                Name = name;
                Center = center;
                Size = size;
                Material = material;
            }
        }

        /// <summary>Kenney modeli: alt-orta noktası Bottom'a, Fit kutusuna sığacak şekilde eşit ölçeklenir.</summary>
        internal readonly struct Model
        {
            public readonly string Name;
            public readonly string Asset;
            public readonly Vector3 Bottom;
            public readonly Vector3 Fit;
            public readonly float Yaw;
            public readonly bool Collider;

            public Model(string name, string asset, Vector3 bottom, Vector3 fit, float yaw = 0f, bool collider = true)
            {
                Name = name;
                Asset = asset;
                Bottom = bottom;
                Fit = fit;
                Yaw = yaw;
                Collider = collider;
            }
        }

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        /// <summary>Graybox kabuğunda değiştirilen/bölünen parçalar (geri kalanı MaterialFor ile aynen giydirilir).</summary>
        public static readonly Piece[] ShellOverrides =
        {
            new Piece("Floor_Lobby",    V(0f, -0.05f, -9.25f), V(2.4f, 0.1f, 1.5f), "Marble"),
            new Piece("Floor_Corridor", V(0f, -0.05f, -5.25f), V(2.4f, 0.1f, 6.5f), "Carpet"),
            // Sol duvar: pencere boşluğu z[-0.8, 3.6] × y[0.9, 2.5]
            new Piece("Wall_RoomLeft_Bottom", V(-5.05f, 0.45f, 2f),  V(0.1f, 0.9f, 8f),   "Wall"),
            new Piece("Wall_RoomLeft_Top",    V(-5.05f, 2.75f, 2f),  V(0.1f, 0.5f, 8f),   "Wall"),
            new Piece("Wall_RoomLeft_Front",  V(-5.05f, 1.7f, -1.4f),V(0.1f, 1.6f, 1.2f), "Wall"),
            new Piece("Wall_RoomLeft_Back",   V(-5.05f, 1.7f, 4.8f), V(0.1f, 1.6f, 2.4f), "Wall"),
        };

        public static readonly string[] ReplacedShell = { "GB_Floor_Corridor", "GB_Wall_RoomLeft" };

        public static string MaterialFor(string grayboxName)
        {
            if (grayboxName == "GB_Floor_Elevator") return "ElevatorFloor";
            if (grayboxName == "GB_Ceil_Elevator") return "ElevatorPanel";
            if (grayboxName.StartsWith("GB_Floor")) return "Carpet";
            if (grayboxName.StartsWith("GB_Ceil")) return "Ceiling";
            if (grayboxName.StartsWith("GB_Wall_ElevFront") || grayboxName == "GB_Wall_ElevHeader") return "Metal";
            if (grayboxName.StartsWith("GB_Wall_Elev")) return "ElevatorPanel";
            return "Wall";
        }

        public static readonly Piece[] Window =
        {
            new Piece("Sill",       V(-4.93f, 0.88f, 1.4f), V(0.26f, 0.04f, 4.4f), "Metal"),
            new Piece("FrameTop",   V(-5.05f, 2.48f, 1.4f), V(0.12f, 0.04f, 4.4f), "Metal"),
            new Piece("FrameBottom",V(-5.05f, 0.92f, 1.4f), V(0.12f, 0.04f, 4.4f), "Metal"),
            new Piece("Mullion1",   V(-5.05f, 1.7f, 0.667f),V(0.12f, 1.6f, 0.06f), "Metal"),
            new Piece("Mullion2",   V(-5.05f, 1.7f, 2.133f),V(0.12f, 1.6f, 0.06f), "Metal"),
        };

        public static readonly Vector3 WindowGlassCenter = V(-5.05f, 1.7f, 1.4f);
        public static readonly Vector3 WindowGlassSize = V(0.1f, 1.6f, 4.4f);
        public static readonly Vector3 CityCenter = V(-13f, 3.2f, 1.5f);
        public static readonly Vector3 CityScale = V(30f, 12f, 1f);

        /// <summary>Bölmeli masalar (cubicle): masa merkezleri (x, z). İlki oyuncunun masası.</summary>
        public static readonly Vector2[] Desks = { new Vector2(0f, 2.5f), new Vector2(-3f, 0.5f), new Vector2(3f, 0.5f), new Vector2(3f, 4.2f) };

        public static readonly Model[] Models =
        {
            new Model("Desk",        "desk",            V(0f, 0f, 2.5f),     V(1.6f, 0.75f, 0.8f)),
            new Model("Desk2",       "desk",            V(-3f, 0f, 0.5f),    V(1.6f, 0.75f, 0.8f)),
            new Model("Desk3",       "desk",            V(3f, 0f, 0.5f),     V(1.6f, 0.75f, 0.8f)),
            new Model("Desk4",       "desk",            V(3f, 0f, 4.2f),     V(1.6f, 0.75f, 0.8f)),
            new Model("Chair",       "chairDesk",       V(0f, 0f, 1.75f),    V(0.6f, 1f, 0.6f), 180f),
            new Model("Chair2",      "chairDesk",       V(-3f, 0f, -0.25f),  V(0.6f, 1f, 0.6f), 200f),
            new Model("Chair3",      "chairDesk",       V(3f, 0f, -0.25f),   V(0.6f, 1f, 0.6f), 165f),
            new Model("Chair4",      "chairDesk",       V(3.2f, 0f, 3.4f),   V(0.6f, 1f, 0.6f), 210f),
            new Model("Monitor",     "computerScreen",  V(0f, 0.75f, 2.8f),  V(0.6f, 0.45f, 0.25f), 0f, false),
            new Model("Keyboard",    "computerKeyboard",V(0f, 0.75f, 2.35f), V(0.45f, 0.05f, 0.16f), 0f, false),
            new Model("Mouse",       "computerMouse",   V(0.32f, 0.75f, 2.35f), V(0.06f, 0.04f, 0.1f), 0f, false),
            new Model("Monitor2",    "computerScreen",  V(-3.4f, 0.75f, 0.8f),V(0.6f, 0.45f, 0.25f), 10f, false),
            new Model("Monitor3",    "computerScreen",  V(3f, 0.75f, 0.8f),  V(0.6f, 0.45f, 0.25f), 0f, false),
            new Model("Monitor4",    "computerScreen",  V(3f, 0.75f, 4.5f),  V(0.6f, 0.45f, 0.25f), -10f, false),
            new Model("CassettePlayer","radio",         V(0.55f, 0.75f, 2.45f), V(0.35f, 0.14f, 0.25f), 0f, false),
            new Model("Plant",       "pottedPlant",     V(-0.7f, 0.75f, 2.75f), V(0.18f, 0.3f, 0.18f), 0f, false),
            new Model("DeskLamp",    "lampSquareTable", V(0.7f, 0.75f, 2.75f), V(0.15f, 0.4f, 0.15f), 0f, false),
            new Model("Trash",       "trashcan",        V(1.0f, 0f, 2.0f),   V(0.3f, 0.4f, 0.3f)),
            new Model("Bookcase",    "bookcaseClosedWide", V(-2.6f, 0f, 5.75f), V(1.6f, 2f, 0.45f), 180f),
            new Model("PlantCorner", "pottedPlant",     V(4.5f, 0f, 5.5f),   V(0.5f, 1.1f, 0.5f)),
            new Model("PlantLobby",  "pottedPlant",     V(-0.85f, 0f, -9.1f),V(0.4f, 0.9f, 0.4f)),
            new Model("CoatRack",    "coatRackStanding",V(4.5f, 0f, -1.5f),  V(0.5f, 1.8f, 0.5f)),
            new Model("Box1",        "cardboardBoxClosed", V(-4.5f, 0f, -1.4f), V(0.5f, 0.4f, 0.4f)),
            new Model("Box2",        "cardboardBoxOpen",V(-4.45f, 0.4f, -1.4f),V(0.45f, 0.35f, 0.35f), 20f),
        };

        /// <summary>Floresan armatür merkezleri. Elevator kare panel, diğerleri Z boyunca iki tüp.</summary>
        public static readonly Vector3 ElevatorFixture = V(0f, 2.58f, -11f);
        public static readonly Vector3[] CorridorFixtures = { V(0f, 2.78f, -8.5f), V(0f, 2.78f, -6f), V(0f, 2.78f, -3.5f) };
        public static readonly Vector3[] RoomFixtures = { V(-2.5f, 2.98f, 0.5f), V(-2.5f, 2.98f, 3.5f), V(2.5f, 2.98f, 0.5f), V(2.5f, 2.98f, 3.5f) };
        public const int FlickeringCorridorFixture = 2;

        public static readonly Vector3 LampLight = V(0.7f, 1.12f, 2.72f);
        // Duvar saati: 640×360'ta odanın ortasından okunacak boyutta (arka duvar iç yüzü z = 6.0).
        public static readonly Vector3 ClockCenter = V(0f, 2.3f, 5.98f);
        public static readonly Vector3 ClockBezelSize = V(1.2f, 0.64f, 0.04f);
        public static readonly Vector3 ClockPlateSize = V(1.1f, 0.55f, 0.02f);
        public const float ClockDigitHeight = 0.32f;
        public const float ClockDigitWidth = 0.17f;
        public const float ClockSegmentThickness = 0.045f;
        public static readonly float[] ClockDigitX = { -0.39f, -0.17f, 0.17f, 0.39f };
    }
}
