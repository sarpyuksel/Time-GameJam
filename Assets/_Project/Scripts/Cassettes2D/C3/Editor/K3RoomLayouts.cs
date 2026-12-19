namespace Jam.Cassettes2D.C3.Editor
{
    /// <summary>
    /// K3 Oda 1 ve Oda 2 katı yerleşim verileri (1 tile = 1 birim).
    /// Her tuple: (ad, merkezX, merkezY, genişlik, yükseklik).
    /// </summary>
    internal static class K3RoomLayouts
    {
        // --- ODA 1: "Savana Girişi" (110x20) ---
        public static readonly (string n, float cx, float cy, float w, float h)[] Room1Shared =
        {
            ("Wall_Left", -0.5f, 10f, 1f, 20f),
            ("Ceiling", 55f, 20.5f, 110f, 1f),
            ("Wall_Right_Top", 110.5f, 12f, 1f, 16f),
            ("Floor_Left", 18f, -0.5f, 36f, 1f),
            ("Floor_Right", 77f, -0.5f, 66f, 1f),
            ("Pit_SafeFloor", 40f, -4.5f, 10f, 1f),
            ("Pit_Wall_L", 35.5f, -2.5f, 1f, 3f),
            ("Pit_Wall_R", 44.5f, -2.5f, 1f, 3f),
            ("Pit_Step_L", 37.25f, -2.25f, 2.5f, 0.5f),
            ("Pit_Step_R", 42.75f, -2.25f, 2.5f, 0.5f),
            ("Dig_Arch_Top", 76f, 11.75f, 2f, 16.5f),
            ("Niche_Ledge", 84f, 4.5f, 6f, 0.5f),
            ("Niche_Back", 87.5f, 2.125f, 1f, 4.25f)
        };

        public static readonly (string n, float cx, float cy, float w, float h)[] Room1Ancient =
        {
            ("Ancient_Wall", 22f, 2.5f, 2f, 5f),
            ("Ancient_Bridge", 40f, -0.5f, 8f, 1f)
        };

        public static readonly (string n, float cx, float cy, float w, float h)[] Room1Ruined =
        {
            ("Ruined_Rubble", 22f, 0.7f, 2f, 1.4f),
            ("Ruined_Bridge_L", 36.5f, -0.5f, 1f, 1f),
            ("Ruined_Bridge_R", 43.5f, -0.5f, 1f, 1f)
        };

        // --- ODA 2: "Vadi ve Kazı" (100x34) ---
        public static readonly (string n, float cx, float cy, float w, float h)[] Room2Shared =
        {
            ("Wall_Left", -0.5f, 17f, 1f, 34f),
            ("Ceiling", 50f, 34.5f, 100f, 1f),
            ("Wall_Right_Lower", 100.5f, 5f, 1f, 10f),
            ("Wall_Right_Top", 100.5f, 24.25f, 1f, 19.5f),
            ("Floor_Lower", 50f, -0.5f, 100f, 1f),
            ("Upper_Entry_L", 4f, 17.5f, 8f, 1f),
            ("Upper_Entry_R", 15f, 17.5f, 2f, 1f),
            ("Upper_ShaftRight", 29f, 17.5f, 10f, 1f),
            ("Shaft_Wall_L", 15.5f, 15.25f, 1f, 3.5f),
            ("Shaft_Wall_R", 24.5f, 15.25f, 1f, 3.5f),
            ("Mid_Left", 13.5f, 9.5f, 5f, 1f),
            ("Mid_PreBridge", 31f, 9.5f, 14f, 1f),
            ("Mid_Right_A", 67f, 9.5f, 10f, 1f),
            ("Mid_Right_B", 89f, 9.5f, 22f, 1f),
            ("Gate1_WallTop", 68f, 25.5f, 1f, 17f),
            ("Gate2_WallTop", 68f, 6.5f, 1f, 6f),
            ("Guardian_Cover", 81f, 10.75f, 1.5f, 1.5f)
        };

        public static readonly (string n, float cx, float cy, float w, float h)[] Room2Ancient =
        {
            ("Ancient_MidBridge", 50f, 9.5f, 24f, 1f),
            ("Ancient_HighSpan", 50f, 17.5f, 14f, 1f)
        };

        public static readonly (string n, float cx, float cy, float w, float h)[] Room2Ruined =
        {
            ("Ruined_LowerStep", 46f, 2.25f, 4f, 0.5f),
            ("Ruined_HighStep", 40f, 4.75f, 4f, 0.5f)
        };
    }
}
