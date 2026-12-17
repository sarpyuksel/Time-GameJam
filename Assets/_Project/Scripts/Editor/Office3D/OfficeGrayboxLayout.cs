using UnityEngine;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Office_3D graybox ölçüleri (metre, 1 Unity birimi = 1 m). Faruk'un ENV_Office yerleşimi bu ölçülere uyar;
    /// tablo hali docs/ASSET_LIST.md §1'de. Değiştirirsen ikisini birlikte güncelle.
    /// Eksenler: +Z = asansörden ofise doğru, +X = sağ. Zemin y = 0.
    /// Bölgeler: Asansör z[-12,-10] · Koridor z[-10,-2] (genişlik 2.4) · Ofis odası x[-5,5] z[-2,6], tavan 3 m.
    /// </summary>
    internal static class OfficeGrayboxLayout
    {
        internal readonly struct Box
        {
            public readonly string Name;
            public readonly Vector3 Center;
            public readonly Vector3 Size;
            public readonly bool Interactable;

            public Box(string name, Vector3 center, Vector3 size, bool interactable = false)
            {
                Name = name;
                Center = center;
                Size = size;
                Interactable = interactable;
            }
        }

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        /// <summary>Zemin, tavan ve duvarlar (kapı/koridor boşlukları bırakılmış).</summary>
        public static readonly Box[] Shell =
        {
            new Box("GB_Floor_Elevator",   V(0f, -0.05f, -11f), V(2f, 0.1f, 2f)),
            new Box("GB_Floor_Corridor",   V(0f, -0.05f, -6f),  V(2.4f, 0.1f, 8f)),
            new Box("GB_Floor_Room",       V(0f, -0.05f, 2f),   V(10f, 0.1f, 8f)),
            new Box("GB_Ceil_Elevator",    V(0f, 2.65f, -11f),  V(2f, 0.1f, 2f)),
            new Box("GB_Ceil_Corridor",    V(0f, 2.85f, -6f),   V(2.4f, 0.1f, 8f)),
            new Box("GB_Ceil_Room",        V(0f, 3.05f, 2f),    V(10f, 0.1f, 8f)),
            // Asansör kabini (iç 2×2, yükseklik 2.6)
            new Box("GB_Wall_ElevBack",    V(0f, 1.3f, -12.05f),  V(2.2f, 2.6f, 0.1f)),
            new Box("GB_Wall_ElevLeft",    V(-1.05f, 1.3f, -11f), V(0.1f, 2.6f, 2f)),
            new Box("GB_Wall_ElevRight",   V(1.05f, 1.3f, -11f),  V(0.1f, 2.6f, 2f)),
            // Asansör ağzı: kapı boşluğu 1.2 × 2.1
            new Box("GB_Wall_ElevFrontL",  V(-0.9f, 1.4f, -10f),  V(0.6f, 2.8f, 0.1f)),
            new Box("GB_Wall_ElevFrontR",  V(0.9f, 1.4f, -10f),   V(0.6f, 2.8f, 0.1f)),
            new Box("GB_Wall_ElevHeader",  V(0f, 2.45f, -10f),    V(1.2f, 0.7f, 0.1f)),
            // Koridor
            new Box("GB_Wall_CorrLeft",    V(-1.25f, 1.4f, -6f),  V(0.1f, 2.8f, 8f)),
            new Box("GB_Wall_CorrRight",   V(1.25f, 1.4f, -6f),   V(0.1f, 2.8f, 8f)),
            // Oda ön duvarı: koridor ağzı 2.4 genişlik
            new Box("GB_Wall_RoomFrontL",  V(-3.1f, 1.5f, -2.05f), V(3.8f, 3f, 0.1f)),
            new Box("GB_Wall_RoomFrontR",  V(3.1f, 1.5f, -2.05f),  V(3.8f, 3f, 0.1f)),
            new Box("GB_Wall_RoomFrontTop",V(0f, 2.9f, -2.05f),    V(2.4f, 0.2f, 0.1f)),
            new Box("GB_Wall_RoomBack",    V(0f, 1.5f, 6.05f),     V(10.2f, 3f, 0.1f)),
            new Box("GB_Wall_RoomLeft",    V(-5.05f, 1.5f, 2f),    V(0.1f, 3f, 8f)),
            // Sağ duvar: ofis kapısı boşluğu z[2.5,3.5] × 2.1
            new Box("GB_Wall_RoomRightA",  V(5.05f, 1.5f, 0.25f),  V(0.1f, 3f, 4.5f)),
            new Box("GB_Wall_RoomRightB",  V(5.05f, 1.5f, 4.75f),  V(0.1f, 3f, 2.5f)),
            new Box("GB_Wall_RoomRightTop",V(5.05f, 2.55f, 3f),    V(0.1f, 0.9f, 1f)),
        };

        /// <summary>Hikâye objeleri. Interactable olanlar "Interactable" layer'ında.</summary>
        public static readonly Box[] Props =
        {
            // Asansör kapıları KAPALI konumda; ElevatorDoors (S-03) A1_Coworker'da ±0.6 kaydırıp açar (açık: x = ±0.9).
            new Box("GB_ElevatorDoor_L",   V(-0.3f, 1.05f, -10.12f), V(0.6f, 2.1f, 0.05f)),
            new Box("GB_ElevatorDoor_R",   V(0.3f, 1.05f, -10.12f),  V(0.6f, 2.1f, 0.05f)),
            // Oyuncunun masası (üst yüzey 0.75 m)
            new Box("GB_Desk",             V(0f, 0.375f, 2.5f),    V(1.6f, 0.75f, 0.8f)),
            new Box("GB_Monitor",          V(0f, 0.95f, 2.8f),     V(0.55f, 0.4f, 0.05f)),
            new Box("GB_CassettePlayer",   V(0.55f, 0.82f, 2.45f), V(0.35f, 0.14f, 0.25f), true),
            new Box("GB_Papers",           V(-0.45f, 0.77f, 2.35f),V(0.3f, 0.04f, 0.22f), true),
            new Box("GB_Plant",            V(-0.7f, 0.9f, 2.75f),  V(0.18f, 0.3f, 0.18f)),
            new Box("GB_DeskLamp",         V(0.7f, 0.95f, 2.75f),  V(0.15f, 0.4f, 0.15f)),
            new Box("GB_Trash",            V(1.0f, 0.2f, 2.0f),    V(0.3f, 0.4f, 0.3f)),
            // Yan masa + çalan telefon
            new Box("GB_Desk2",            V(-3f, 0.375f, 0.5f),   V(1.6f, 0.75f, 0.8f)),
            new Box("GB_Phone",            V(-3f, 0.8f, 0.5f),     V(0.22f, 0.1f, 0.18f), true),
            // Otomat (sol duvara yaslı, önü +X)
            new Box("GB_Vending",          V(-4.55f, 0.95f, 4.8f), V(0.8f, 1.9f, 0.9f), true),
            // Dijital duvar saati (arka duvar, 01:29)
            new Box("GB_WallClock",        V(0f, 2.3f, 5.97f),     V(0.6f, 0.25f, 0.05f)),
            // Ofis kapısı (sağ duvar, finalde hayalet önünde bekler)
            new Box("GB_OfficeDoor",       V(5f, 1.05f, 3f),       V(0.05f, 2.1f, 1f), true),
        };

        /// <summary>Boş işaret noktaları (kod buralara obje koyar).</summary>
        public static readonly (string Name, Vector3 Position)[] Markers =
        {
            ("Spawn_Elevator",     V(0f, 0.05f, -11f)),
            ("CoworkerSpot",       V(0f, 0f, -5f)),
            ("GhostSpot_Corridor", V(0f, 0f, -9.3f)),
            ("GhostSpot_Door",     V(4.3f, 0f, 3f)),
            ("Cassette1Spot",      V(0.2f, 0.765f, 2.35f)),
        };

        /// <summary>Tavan floresanları (geçici nokta ışıklar; BeatLightPreset S-02'de devralır).</summary>
        public static readonly (string Name, Vector3 Position)[] Lights =
        {
            ("GB_Light_Elevator", V(0f, 2.5f, -11f)),
            ("GB_Light_Corridor", V(0f, 2.7f, -6f)),
            ("GB_Light_RoomL",    V(-2.5f, 2.9f, 2f)),
            ("GB_Light_RoomR",    V(2.5f, 2.9f, 2f)),
        };
    }
}
