namespace Jam.Cassettes2D.C3.Editor
{
    /// <summary>
    /// K3 Oda 1-3 katı yerleşim verileri (1 tile = 1 birim).
    /// Her tuple: (ad, merkezX, merkezY, genişlik, yükseklik).
    /// </summary>
    internal static class K3RoomLayouts
    {
        // --- ODA 1: "Duvar ve Köprü" (60x17) — Alt labirent koridoru + üst çatı parkuru ---
        public static readonly (string n, float cx, float cy, float w, float h)[] Room1Shared =
        {
            ("Wall_Left", -0.5f, 8.5f, 1f, 17f), ("Ceiling", 30f, 17.5f, 60f, 1f),
            ("Wall_Right_Top", 60.5f, 10f, 1f, 14f), ("Floor_Left", 19f, -0.5f, 38f, 1f),
            ("Floor_Right", 52f, -0.5f, 16f, 1f), ("Pit_SafeFloor", 41f, -4.5f, 10f, 1f),
            ("Pit_Wall_Left", 37.5f, -2.5f, 1f, 3f), ("Pit_Wall_Right", 44.5f, -2.5f, 1f, 3f),
            ("Pit_ReturnStep_L", 38.75f, -2.25f, 1.5f, 0.5f),
            // Üst alternatif yol tırmanış + ara kat tavanı
            ("Entry_Step_1", 9.5f, 1.95f, 3f, 0.5f), ("Wall_Mezzanine", 20f, 6.35f, 5f, 0.5f),
            ("Mid_Deck_Left", 26f, 6.25f, 4f, 0.5f), ("Mid_Deck_Right", 34f, 6.25f, 4f, 0.5f),
            ("Lower_Maze_Step", 30.25f, 0.75f, 1.5f, 1.5f),
            // Çıkış öncesi dikey kule
            ("Tower_Wall", 52f, 3.75f, 1f, 7.5f), ("Tower_Step_1", 47f, 1.95f, 3f, 0.5f),
            ("Tower_Top", 52f, 8.15f, 5f, 0.5f)
        };

        public static readonly (string n, float cx, float cy, float w, float h)[] Room1Ancient =
        {
            ("Ancient_Wall", 20f, 2.5f, 2f, 5f), ("Ancient_Bridge", 41f, -0.5f, 6f, 1f),
            ("Ancient_Entry_Step_2", 14f, 4.15f, 3f, 0.5f),
            ("Ancient_MazeGate_1", 27f, 3f, 1f, 6f),
            ("Ancient_Rafter_Mid", 29.25f, 10.75f, 3.5f, 0.5f),
            ("Ancient_HighBridge", 41.75f, 11.25f, 5.5f, 0.5f),
            ("Ancient_Tower_Step_2", 49.85f, 4.15f, 2.7f, 0.5f)
        };

        public static readonly (string n, float cx, float cy, float w, float h)[] Room1Ruined =
        {
            ("Ruined_Rubble", 20f, 0.75f, 2f, 1.5f),
            ("Ruined_Bridge_Left", 38.5f, -0.5f, 1f, 1f), ("Ruined_Bridge_Right", 43.5f, -0.5f, 1f, 1f),
            ("Ruined_Pit_ExitStep_R", 43.25f, -2.25f, 1.5f, 0.5f),
            ("Ruined_Mid_Deck_Bridge", 30f, 6.25f, 4f, 0.5f),
            ("Ruined_MazeGate_2", 33.5f, 3f, 1f, 6f),
            ("Ruined_Rafter_Left", 24f, 8.55f, 3f, 0.5f), ("Ruined_Rafter_Right", 34.75f, 12.35f, 3.5f, 0.5f),
            ("Ruined_HighBeam", 48f, 9.95f, 3f, 0.5f), ("Ruined_Tower_Step_3", 46.5f, 6.35f, 3f, 0.5f)
        };

        // --- ODA 2: "Blok" (60x24) — 3 kat: alt kripta (blok basamak) + orta blok/plaka + üst kedi yolu ---
        public static readonly (string n, float cx, float cy, float w, float h)[] Room2Shared =
        {
            ("Wall_Left", -0.5f, 12f, 1f, 24f), ("Ceiling", 30f, 24.5f, 60f, 1f),
            ("Floor_Lower", 30f, -0.5f, 60f, 1f), ("Upper_Left", 5f, 7.5f, 10f, 1f),
            ("Upper_Right_1", 46.5f, 7.5f, 13f, 1f), ("Upper_Right_2", 58f, 7.5f, 4f, 1f),
            ("Gate_Wall_Top", 50f, 14.25f, 1f, 6.5f),
            ("Wall_Right_Lower", 60.5f, 4f, 1f, 8f), ("Wall_Right_Top", 60.5f, 17.5f, 1f, 13f),
            // Alt kat dönüş bacası + blok gerektiren yüksek basamak
            ("Lower_Step_1", 3.75f, 1.95f, 3.5f, 0.5f), ("Lower_Step_3", 12f, 5.95f, 3f, 0.5f),
            ("Lower_HighStep", 46.5f, 2.1f, 7f, 4.2f),
            // Üst alternatif kedi yolu (SecretGate duvarının üstünden)
            ("Catwalk_Entry", 4.5f, 9.95f, 3f, 0.5f), ("Catwalk_Mid", 21.5f, 16.25f, 5f, 0.5f),
            ("Catwalk_OverGate", 46.5f, 17.75f, 11f, 0.5f)
        };

        public static readonly (string n, float cx, float cy, float w, float h)[] Room2Ancient =
        {
            ("Upper_Hatch_Left", 12.5f, 7.5f, 5f, 1f),
            ("Upper_Mid_Ancient", 27.5f, 7.5f, 25f, 1f),
            ("Upper_Hatch_Right", 54.5f, 7.5f, 3f, 1f),
            ("Lower_OverheadBeam", 25f, 5.25f, 1f, 3.5f),
            ("Catwalk_Step_2", 9.25f, 12.15f, 3.5f, 0.5f),
            ("Catwalk_Span_A", 28.75f, 17.25f, 4.5f, 0.5f)
        };

        public static readonly (string n, float cx, float cy, float w, float h)[] Room2Ruined =
        {
            ("Lower_Step_2", 8.25f, 4.15f, 3.5f, 0.5f),
            ("Lower_RightClimb", 53.5f, 5.95f, 4f, 0.5f),
            ("Catwalk_Step_3", 14.75f, 14.35f, 3.5f, 0.5f),
            ("Catwalk_Span_R", 35.75f, 18.25f, 4.5f, 0.5f),
            ("Catwalk_RuinedBar", 46f, 21f, 1f, 6f)
        };

        // --- ODA 3: "Bekçi Koridoru" (90x17) — Çift katlı parkur + orta tapınak labirenti + sunak ---
        public static readonly (string n, float cx, float cy, float w, float h)[] Room3Shared =
        {
            ("Wall_Left", -0.5f, 8.5f, 1f, 17f), ("Ceiling", 45f, 17.5f, 90f, 1f),
            ("Wall_Right_Top", 90.5f, 10f, 1f, 14f), ("Floor_Start", 6f, -0.5f, 12f, 1f),
            ("Start_UpperStep", 10f, 1.95f, 3f, 0.5f), ("Gauntlet1_Arch", 26.5f, 8.15f, 4f, 0.5f),
            // Orta 3 katlı tapınak labirenti
            ("Sanctuary_Floor", 47.5f, -0.5f, 13f, 1f), ("Sanctuary_MidDeck", 47.5f, 4.95f, 9f, 0.5f),
            ("Sanctuary_TopDeck", 47.5f, 9.95f, 11f, 0.5f),
            ("Sanctuary_Climb_L", 42f, 2.05f, 2f, 0.5f), ("Sanctuary_Climb_R", 53f, 7.35f, 2f, 0.5f),
            // Sunak bölgesi
            ("Altar_Overlook", 78.75f, 4.35f, 3.5f, 0.5f), ("Floor_Altar", 84f, -0.5f, 12f, 1f)
        };

        public static readonly (string n, float cx, float cy, float w, float h)[] Room3Ancient =
        {
            ("Ancient_Floor_1", 17.75f, -0.5f, 8.5f, 1f), ("Ancient_Floor_2", 37.5f, -0.5f, 6f, 1f),
            ("Ancient_LowerBarrier", 28f, 2.5f, 1f, 5f),
            ("Ancient_Upper_1", 20.25f, 6.35f, 3.5f, 0.5f), ("Ancient_Upper_2", 38.25f, 8.35f, 3.5f, 0.5f),
            ("Ancient_Sanctuary_Low", 46f, 2.35f, 1f, 4.7f), ("Ancient_Sanctuary_Mid", 49f, 7.45f, 1f, 4.5f),
            ("Ancient_Floor_3", 59.5f, -0.5f, 8f, 1f), ("Ancient_Floor_4", 75.75f, 1.1f, 3.5f, 1f),
            ("Ancient_Upper_3", 62.75f, 6.35f, 3.5f, 0.5f), ("Ancient_Upper_4", 73.75f, 6.55f, 3.5f, 0.5f)
        };

        public static readonly (string n, float cx, float cy, float w, float h)[] Room3Ruined =
        {
            ("Ruined_Floor_1", 28.25f, -0.5f, 8.5f, 1f), ("Ruined_Upper_1", 14.75f, 4.15f, 3.5f, 0.5f),
            ("Ruined_Upper_2", 32.75f, 9.95f, 3.5f, 0.5f),
            ("Ruined_Sanctuary_Low", 49f, 2.35f, 1f, 4.7f), ("Ruined_Sanctuary_Mid", 46f, 7.45f, 1f, 4.5f),
            ("Ruined_Floor_2", 69f, -0.5f, 7f, 1f),
            ("Ruined_Upper_3", 57.25f, 4.15f, 3.5f, 0.5f), ("Ruined_Upper_4", 68.25f, 8.55f, 3.5f, 0.5f)
        };
    }
}
