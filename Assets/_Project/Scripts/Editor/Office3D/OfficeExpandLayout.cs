using UnityEngine;
using D = Jam.Editor.Office3D.OfficeDressingLayout;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Büyük ofis odası (Jam > Setup > 18): eski oda x[-5,5] z[-2,6] → x[-8,8] z[-2,10].
    /// Yan duvarlar 3 m dışarı, arka duvar 4 m geri gider; duvara yaslı her şey duvarıyla birlikte kayar (Shift).
    /// Yeni masalar, köşe oturma grubu, armatürler ve gizli kaset yerleri buradadır. Eşyalar yer tutucudur.
    /// </summary>
    internal static class OfficeExpandLayout
    {
        public const float ShiftX = 3f;
        public const float ShiftZ = 4f;

        /// <summary>
        /// Eski odanın içindeki bir noktayı yeni yerine taşır: sol/sağ duvar şeridi (|x| ≥ 3.8) yana, arka şerit (z ≥ 4.6) geriye.
        /// Eski odanın dışındaki noktalara dokunmaz; bu yüzden menü iki kez çalışsa da hiçbir şey iki kez kaymaz.
        /// </summary>
        public static Vector3 Shift(Vector3 p)
        {
            bool inOldRoom = p.x >= -5.2f && p.x <= 5.2f && p.z >= -2.3f && p.z <= 6.2f;
            if (!inOldRoom) return p;
            float dx = p.x <= -3.8f ? -ShiftX : p.x >= 3.8f ? ShiftX : 0f;
            float dz = p.z >= 4.6f ? ShiftZ : 0f;
            return p + new Vector3(dx, 0f, dz);
        }

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        /// <summary>ENV_Office/Shell altındaki oda parçalarının yeni ölçüleri (pencere boşluğu z[-0.8, 3.6] aynı).</summary>
        public static readonly D.Piece[] Walls =
        {
            new D.Piece("Floor_Room",           V(0f, -0.05f, 4f),     V(16f, 0.1f, 12f), "Carpet"),
            new D.Piece("Ceil_Room",            V(0f, 3.05f, 4f),      V(16f, 0.1f, 12f), "Ceiling"),
            new D.Piece("Wall_RoomFrontL",      V(-4.6f, 1.5f, -2.05f),V(6.8f, 3f, 0.1f), "Wall"),
            new D.Piece("Wall_RoomFrontR",      V(4.6f, 1.5f, -2.05f), V(6.8f, 3f, 0.1f), "Wall"),
            new D.Piece("Wall_RoomBack",        V(0f, 1.5f, 10.05f),   V(16.2f, 3f, 0.1f), "Wall"),
            new D.Piece("Wall_RoomLeft_Bottom", V(-8.05f, 0.45f, 4f),  V(0.1f, 0.9f, 12f), "Wall"),
            new D.Piece("Wall_RoomLeft_Top",    V(-8.05f, 2.75f, 4f),  V(0.1f, 0.5f, 12f), "Wall"),
            // Sol duvar artık uzun cam duvar: pencere boşluğu z[-1.4, 7.6] × y[0.9, 2.5]
            new D.Piece("Wall_RoomLeft_Front",  V(-8.05f, 1.7f, -1.7f),V(0.1f, 1.6f, 0.6f), "Wall"),
            new D.Piece("Wall_RoomLeft_Back",   V(-8.05f, 1.7f, 8.8f), V(0.1f, 1.6f, 2.4f), "Wall"),
            new D.Piece("Wall_RoomRightA",      V(8.05f, 1.5f, 0.25f), V(0.1f, 3f, 4.5f), "Wall"),
            new D.Piece("Wall_RoomRightB",      V(8.05f, 1.5f, 6.75f), V(0.1f, 3f, 6.5f), "Wall"),
            new D.Piece("Wall_RoomRightTop",    V(8.05f, 2.55f, 3f),   V(0.1f, 0.9f, 1f), "Wall"),
        };

        public const float WindowCenterZ = 3.1f;
        public static readonly D.Piece[] Window =
        {
            new D.Piece("Sill",        V(-7.93f, 0.88f, 3.1f), V(0.26f, 0.04f, 9f), "Metal"),
            new D.Piece("FrameTop",    V(-8.05f, 2.48f, 3.1f), V(0.12f, 0.04f, 9f), "Metal"),
            new D.Piece("FrameBottom", V(-8.05f, 0.92f, 3.1f), V(0.12f, 0.04f, 9f), "Metal"),
        };
        public static readonly float[] MullionZ = { 0.1f, 1.6f, 3.1f, 4.6f, 6.1f };
        public static readonly Vector3 GlassCenter = V(-8.05f, 1.7f, 3.1f);
        public static readonly Vector3 GlassSize = V(0.1f, 1.6f, 9f);

        /// <summary>Yeni bölmeli masalar (x, z); ilk dörtlü OfficeDressingLayout.Desks'te.</summary>
        public static readonly Vector2[] Desks = { new Vector2(-3f, 4.2f), new Vector2(-3f, 7.6f), new Vector2(0f, 7.6f), new Vector2(3f, 7.6f),
                                                     new Vector2(6f, 0.5f), new Vector2(-6f, 1.5f), new Vector2(-6f, 5.5f) };

        public static readonly D.Model[] Models =
        {
            new D.Model("Sofa",          "loungeSofa",      V(5.6f, 0f, 9.35f), V(2.2f, 0.85f, 0.9f), 180f),
            new D.Model("CoffeeTable",   "tableCoffee",     V(5.6f, 0f, 8.1f),  V(1.2f, 0.42f, 0.6f)),
            new D.Model("Bookcase2",     "bookcaseOpen",    V(-5.9f, 0f, 9.75f),V(1.4f, 1.9f, 0.4f), 180f),
            new D.Model("PlantWindow",   "pottedPlant",     V(-7.5f, 0f, 4.3f), V(0.5f, 1.1f, 0.5f)),
            new D.Model("PlantDoor",     "pottedPlant",     V(7.5f, 0f, 4.4f),  V(0.5f, 1.1f, 0.5f)),
            new D.Model("PlantBack",     "pottedPlant",     V(1.6f, 0f, 9.55f), V(0.5f, 1.1f, 0.5f)),
        };

        /// <summary>Ek tavan armatürleri (her biri iki floresan tüp).</summary>
        public static readonly Vector3[] Fixtures =
        {
            V(-2.5f, 2.98f, 6.5f), V(2.5f, 2.98f, 6.5f), V(-6f, 2.98f, 1.5f), V(6f, 2.98f, 1.5f), V(-6f, 2.98f, 6.5f), V(6f, 2.98f, 6.5f),
        };

        /// <summary>Oda nokta ışıkları: eski iki ışık yana açılır, arkaya iki yenisi eklenir. Daha güçlü ve geniş.</summary>
        public static readonly (string Name, Vector3 Position)[] RoomLights =
        {
            ("GB_Light_RoomL",  V(-4f, 2.9f, 1.5f)),
            ("GB_Light_RoomR",  V(4f, 2.9f, 1.5f)),
            ("GB_Light_RoomBL", V(-4f, 2.9f, 7.5f)),
            ("GB_Light_RoomBR", V(4f, 2.9f, 7.5f)),
        };
        public const float RoomLightIntensity = 1.9f;
        public const float RoomLightRange = 9.5f;
        public static readonly Color Ambient = new Color(0.34f, 0.38f, 0.45f);
        public const float RoomFog = 0.018f;
        public static readonly Color PartitionTint = new Color(0.55f, 0.6f, 0.66f);
        public static readonly Vector3 FogRoomCenter = V(0f, 1.5f, 4.1f);
        public static readonly Vector3 FogRoomSize = V(16f, 3f, 12f);
        public static readonly Vector3 DustCenter = V(0f, 1.5f, 4f);
        public static readonly Vector3 DustSize = V(15.5f, 2.8f, 11.5f);
        public const int DustMax = 300;

        /// <summary>Kaset kutusu boyu (yer tutucu kutu; sonra kaset modeliyle değişir).</summary>
        public static readonly Vector3 CassetteSize = V(0.14f, 0.035f, 0.09f);
        /// <summary>Kaset 1: cam duvarın pervazında (kolay, şehre bakarken görülür).</summary>
        public static readonly Vector3 Cassette1Position = V(-7.86f, 0.918f, 2.35f);
    }
}
