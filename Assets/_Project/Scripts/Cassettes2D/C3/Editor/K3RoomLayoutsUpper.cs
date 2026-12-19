namespace Jam.Cassettes2D.C3.Editor
{
    /// <summary>
    /// K3 Oda 3 ve Oda 4 katı yerleşim verileri (1 tile = 1 birim).
    /// Her tuple: (ad, merkezX, merkezY, genişlik, yükseklik).
    /// </summary>
    internal static class K3RoomLayoutsUpper
    {
        // --- ODA 3: "Dikenli Çalılık ve Muhafızlar" (120x20) ---
        public static readonly (string n, float cx, float cy, float w, float h)[] Room3Shared =
        {
            ("Wall_Left", -0.5f, 10f, 1f, 20f),
            ("Ceiling", 60f, 20.5f, 120f, 1f),
            ("Wall_Right_Top", 120.5f, 12f, 1f, 16f),
            ("Floor_1", 10f, -0.5f, 20f, 1f),
            ("Floor_2", 57f, -0.5f, 42f, 1f),
            ("Floor_3", 108f, -0.5f, 24f, 1f),
            ("Ledge_Mid_L", 46f, 4.25f, 4f, 0.5f),
            ("Ledge_G3", 62f, 4.5f, 6f, 0.5f),
            ("Ledge_Mid_R", 98f, 4.25f, 4f, 0.5f),
            ("Cover_1", 40f, 0.75f, 1.5f, 1.5f)
        };

        public static readonly (string n, float cx, float cy, float w, float h)[] Room3Ancient =
        {
            ("Ancient_Span_1", 24.5f, -0.5f, 9f, 1f),
            ("Ancient_GuardPillar", 31f, 1f, 3f, 2f),
            ("Ancient_Span_2A", 82f, -0.5f, 8f, 1f),
            ("Ancient_Span_2B", 93f, -0.5f, 6f, 1f)
        };

        public static readonly (string n, float cx, float cy, float w, float h)[] Room3Ruined =
        {
            ("Ruined_Span_1", 31.5f, -0.5f, 9f, 1f),
            ("Ruined_Span_2", 88f, -0.5f, 8f, 1f)
        };

        // --- ODA 4: "Kutsal Oda" (110x28) ---
        public static readonly (string n, float cx, float cy, float w, float h)[] Room4Shared =
        {
            ("Wall_Left", -0.5f, 14f, 1f, 28f),
            ("Ceiling", 55f, 28.5f, 110f, 1f),
            ("Wall_Right", 110.5f, 14f, 1f, 28f),
            ("Floor_Entry", 8f, -0.5f, 16f, 1f),
            ("Pit_SafeFloor", 26f, -4.5f, 22f, 1f),
            ("Pit_Wall_L", 15.5f, -2.5f, 1f, 3f),
            ("Pit_Wall_R", 36.5f, -2.5f, 1f, 3f),
            ("Floor_Mid", 46f, -0.5f, 20f, 1f),
            ("Floor_Sanctuary", 83f, -0.5f, 54f, 1f),
            ("Balcony_Step1", 38f, 2f, 3.5f, 0.5f),
            ("Balcony_Step2", 42f, 4.25f, 3.5f, 0.5f),
            ("Balcony_Main", 54f, 6f, 20f, 1f),
            ("Balcony_East", 76f, 6f, 12f, 1f),
            ("Crypt_Roof", 68f, 3.75f, 6f, 0.5f),
            ("FossilGate_WallTop", 86f, 16.5f, 2f, 23f)
        };

        public static readonly (string n, float cx, float cy, float w, float h)[] Room4Ancient =
        {
            ("Ancient_Bridge_1", 20.5f, -0.5f, 9f, 1f),
            ("Ancient_Bridge_2", 33.5f, -0.5f, 5f, 1f),
            ("Ancient_BalconySpan", 67f, 6f, 6f, 1f)
        };

        public static readonly (string n, float cx, float cy, float w, float h)[] Room4Ruined =
        {
            ("Ruined_Bridge_1", 28f, -0.5f, 8f, 1f),
            ("Ruined_PitStep_L", 18f, -2f, 3f, 0.5f),
            ("Ruined_PitStep_R", 34f, -2f, 3f, 0.5f)
        };
    }
}
