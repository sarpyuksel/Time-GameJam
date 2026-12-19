using UnityEngine;
using M = Jam.Editor.Office3D.OfficeDressingLayout.Model;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Ofis kalite geçişi (menü 19) yerleşimi: masa üstü dağınıklığı, duvar/koridor detayları, ekran parıltıları.
    /// Birim metre, dünya uzayı. Oda x -5…5, z -2…6, tavan 3; koridor x -1.2…1.2, z -10…-2.
    /// Masa üstü y = 0.75. Masalar: (0, 2.5) oyuncu · (-3, 0.5) telefonlu · (3, 0.5) · (3, 4.2).
    /// </summary>
    internal static class OfficeQualityLayout
    {
        internal readonly struct Prop
        {
            public readonly string Name, Material;
            public readonly PrimitiveType Shape;
            public readonly Vector3 Center, Size;
            public readonly float Yaw;
            public readonly bool Glow;

            public Prop(string name, PrimitiveType shape, Vector3 center, Vector3 size, string material, float yaw = 0f, bool glow = false)
            {
                Name = name; Shape = shape; Center = center; Size = size; Material = material; Yaw = yaw; Glow = glow;
            }
        }

        private const float Top = 0.75f;
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        /// <summary>Kenney modelleri (masa üstü küçükler collider'sız, zemindekiler collider'lı).</summary>
        public static readonly M[] Models =
        {
            // Telefonlu masa (-3, 0.5): telefon ortada, monitör arka-solda
            new M("Q_Books_D2",    "books",              V(-2.45f, Top, 0.75f), V(0.3f, 0.2f, 0.2f), 15f, false),
            new M("Q_Plant_D2",    "plantSmall2",        V(-3.7f, Top, 0.2f),   V(0.16f, 0.28f, 0.16f), 0f, false),
            // Masa 3 (3, 0.5)
            new M("Q_Keyboard_D3", "computerKeyboard",   V(3f, Top, 0.3f),      V(0.45f, 0.05f, 0.16f), 0f, false),
            new M("Q_Plant_D3",    "plantSmall1",        V(3.62f, Top, 0.78f),  V(0.16f, 0.26f, 0.16f), 0f, false),
            new M("Q_Speaker_D3",  "speakerSmall",       V(2.42f, Top, 0.8f),   V(0.12f, 0.2f, 0.12f), 20f, false),
            // Masa 4 (3, 4.2)
            new M("Q_Keyboard_D4", "computerKeyboard",   V(3f, Top, 4.0f),      V(0.45f, 0.05f, 0.16f), -10f, false),
            new M("Q_Laptop_D4",   "laptop",             V(2.4f, Top, 4.05f),   V(0.34f, 0.2f, 0.26f), 25f, false),
            new M("Q_Books_D4",    "books",              V(3.62f, Top, 4.5f),   V(0.3f, 0.2f, 0.2f), -20f, false),
            // Zemin
            new M("Q_Trash_D2",    "trashcan",           V(-1.95f, 0f, 0.15f),  V(0.3f, 0.4f, 0.3f)),
            new M("Q_Trash_D3",    "trashcan",           V(3.95f, 0f, 0.15f),   V(0.3f, 0.4f, 0.3f)),
            new M("Q_Trash_D4",    "trashcan",           V(1.95f, 0f, 4.6f),    V(0.3f, 0.4f, 0.3f)),
            new M("Q_CoffeeTable", "sideTable",          V(1.7f, 0f, 5.62f),    V(0.7f, 0.6f, 0.45f)),
            new M("Q_CoffeeMaker", "kitchenCoffeeMachine", V(1.55f, 0.6f, 5.62f), V(0.24f, 0.34f, 0.24f), 180f, false),
            new M("Q_Microwave",   "kitchenMicrowave",   V(1.88f, 0.6f, 5.64f), V(0.3f, 0.18f, 0.22f), 180f, false),
            new M("Q_BoxStack1",   "cardboardBoxClosed", V(-1.35f, 0f, 5.6f),   V(0.55f, 0.42f, 0.45f), 8f),
            new M("Q_BoxStack2",   "cardboardBoxClosed", V(-1.32f, 0.42f, 5.62f), V(0.45f, 0.35f, 0.38f), -12f),
            new M("Q_Doormat",     "rugDoormat",         V(4.55f, 0.002f, 3f),  V(0.5f, 0.02f, 0.9f), 90f, false),
            new M("Q_PlantDoor",   "pottedPlant",        V(4.5f, 0f, 1.9f),     V(0.45f, 1f, 0.45f)),
            new M("Q_PlantCorr",   "pottedPlant",        V(0.85f, 0f, -2.6f),   V(0.38f, 0.85f, 0.38f)),
        };

        /// <summary>Primitif detaylar (PS1 düz/parlak materyal anahtarları OfficeQualityBuilder'da).</summary>
        public static readonly Prop[] Props =
        {
            // Kahve kupaları ve evrak yığınları
            new Prop("Q_Mug_Player", PrimitiveType.Cylinder, V(-0.78f, Top + 0.05f, 2.25f), V(0.08f, 0.05f, 0.08f), "Mug"),
            new Prop("Q_Mug_D2",     PrimitiveType.Cylinder, V(-2.42f, Top + 0.05f, 0.25f), V(0.08f, 0.05f, 0.08f), "MugRed"),
            new Prop("Q_Mug_D3",     PrimitiveType.Cylinder, V(3.6f, Top + 0.05f, 0.25f),  V(0.08f, 0.05f, 0.08f), "Mug"),
            new Prop("Q_Mug_D4",     PrimitiveType.Cylinder, V(3.62f, Top + 0.05f, 3.98f), V(0.08f, 0.05f, 0.08f), "MugRed"),
            new Prop("Q_Papers_D2",  PrimitiveType.Cube, V(-3.62f, Top + 0.03f, 0.62f), V(0.24f, 0.06f, 0.32f), "Paper", 12f),
            new Prop("Q_Papers_D3",  PrimitiveType.Cube, V(2.4f, Top + 0.04f, 0.3f),   V(0.24f, 0.08f, 0.32f), "Paper", -8f),
            new Prop("Q_Folder_D3",  PrimitiveType.Cube, V(2.42f, Top + 0.09f, 0.32f), V(0.25f, 0.015f, 0.33f), "FolderBlue", -14f),
            new Prop("Q_Papers_D4",  PrimitiveType.Cube, V(2.5f, Top + 0.05f, 4.55f),  V(0.24f, 0.1f, 0.32f), "Paper", 6f),
            // Uyku modundaki monitörler (oyuncunun ekranı S-04'ün Excel'i, ona dokunulmaz)
            new Prop("Q_Screen_D2",  PrimitiveType.Cube, V(-3.42f, 1.04f, 0.67f), V(0.48f, 0.3f, 0.01f), "ScreenSleep", 10f, true),
            new Prop("Q_Screen_D3",  PrimitiveType.Cube, V(3f, 1.04f, 0.67f),     V(0.48f, 0.3f, 0.01f), "ScreenSleep", 0f, true),
            new Prop("Q_Screen_D4",  PrimitiveType.Cube, V(3.02f, 1.04f, 4.37f),  V(0.48f, 0.3f, 0.01f), "ScreenSleep", -10f, true),
            // Duvar: mantar pano + notlar (sağ duvar, kapının solunda)
            new Prop("Q_Corkboard",  PrimitiveType.Cube, V(4.93f, 1.55f, 0.6f),   V(0.03f, 0.8f, 1.3f), "Cork"),
            new Prop("Q_Note1",      PrimitiveType.Cube, V(4.91f, 1.75f, 0.2f),   V(0.01f, 0.22f, 0.18f), "Paper", 0f),
            new Prop("Q_Note2",      PrimitiveType.Cube, V(4.91f, 1.45f, 0.55f),  V(0.01f, 0.3f, 0.22f), "Paper", 0f),
            new Prop("Q_Note3",      PrimitiveType.Cube, V(4.91f, 1.7f, 0.95f),   V(0.01f, 0.14f, 0.14f), "Sticky", 0f),
            new Prop("Q_Note4",      PrimitiveType.Cube, V(4.91f, 1.35f, 1.05f),  V(0.01f, 0.14f, 0.14f), "StickyPink", 0f),
            // Çıkış tabelası (ofis kapısının üstü) ve asansör kat göstergesi
            new Prop("Q_ExitSign",   PrimitiveType.Cube, V(4.92f, 2.4f, 3f),      V(0.04f, 0.16f, 0.42f), "ExitGreen", 0f, true),
            new Prop("Q_FloorPanel", PrimitiveType.Cube, V(0f, 2.38f, -9.93f),    V(0.5f, 0.14f, 0.03f), "DarkPanel"),
            new Prop("Q_FloorDigits",PrimitiveType.Cube, V(0f, 2.38f, -9.91f),    V(0.26f, 0.07f, 0.01f), "FloorAmber", 0f, true),
            // Koridor: posterler, yangın tüpü
            new Prop("Q_Poster1",    PrimitiveType.Cube, V(-1.17f, 1.55f, -6.2f), V(0.02f, 0.75f, 0.55f), "PosterTeal"),
            new Prop("Q_Poster2",    PrimitiveType.Cube, V(1.17f, 1.5f, -4.4f),   V(0.02f, 0.6f, 0.85f), "PosterOrange"),
            new Prop("Q_Extinguisher", PrimitiveType.Cylinder, V(1.07f, 0.32f, -3.2f), V(0.15f, 0.27f, 0.15f), "ExtRed"),
            new Prop("Q_ExtPlaque",  PrimitiveType.Cube, V(1.17f, 0.95f, -3.2f),  V(0.02f, 0.2f, 0.2f), "ExtRed"),
            // Tavan havalandırma ızgaraları
            new Prop("Q_Vent1",      PrimitiveType.Cube, V(0f, 2.985f, 0.4f),     V(0.6f, 0.02f, 0.6f), "Vent"),
            new Prop("Q_Vent2",      PrimitiveType.Cube, V(0f, 2.985f, 4.2f),     V(0.6f, 0.02f, 0.6f), "Vent"),
            new Prop("Q_VentCorr",   PrimitiveType.Cube, V(0f, 2.785f, -4.8f),    V(0.5f, 0.02f, 0.5f), "Vent"),
        };
    }
}
