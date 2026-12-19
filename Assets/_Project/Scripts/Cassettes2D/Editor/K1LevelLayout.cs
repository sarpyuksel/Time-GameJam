using UnityEngine;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// Kaset 1 test parkurunun zemini (yalnız Editor). Birim = tile. Fizik: zıplama 3.2 yukarı, düz zeminde ~4.5 ileri;
    /// donmuş top = havada basamak (en çok 3 top); düşmanın kafasına basmak için en az ~4 tile tavan boşluğu gerekir.
    /// 5 oda, 249 tile (eskisinin ~2 katı):
    ///  1 KULE      (-2..46)   yukarı: top merdiveni, tepede alçak saçak altında Savunmacı (kafaya bas).
    ///  2 KUYU      (46..94)   aşağı: ölüm kuyusu üstünde çıkıntılar; çıkış kapısı basınç plakasıyla açılır.
    ///  3 ÇATILAR   (94..144)  yukarı, İKİ YOL: (a) top merdiveni + çatıda Koşucu, (b) çukur + zeminde Koşucu/Savunmacı + zikzak baca.
    ///  4 TÜNEL     (144..192) İKİ YOL: (a) yüksek adalar: saçaklı Savunmacı, ufak adada Koşucu, sonda top isteyen boşluk;
    ///                         (b) alçak tünelde iki hızlı Koşucu + zikzak tırmanış.
    ///  5 SON SANİYE(192..247) balkondan pota parmaklık ardında GÖRÜNÜR; aşağı in, 5 katlı döner merdivenden çık
    ///                         (her kat daha zor düşman, üst 3 kat top basamağı ister), en üst katta 24 sn'de şut.
    /// </summary>
    internal static class K1LevelLayout
    {
        public const float TopA = 26f;   // Oda 1-2 tavanı
        public const float TopC = 30f;   // Oda 3-4 tavanı
        public const float TopF = 34f;   // Final tavanı
        public const float FloorGap = 5f; // döner merdiven katları arası (4 tile boşluk: kafaya basılabilir)

        private static readonly Color Ground = new Color(0.45f, 0.3f, 0.25f);
        private static readonly Color Dark = new Color(0.3f, 0.2f, 0.18f);
        private static readonly Color Platform = new Color(0.55f, 0.38f, 0.3f);
        private static readonly Color Tower = new Color(0.5f, 0.32f, 0.42f);
        private static readonly Color Grate = new Color(0.75f, 0.85f, 0.95f, 0.35f);

        private static Transform level;
        private static int g;

        /// <summary>Zemini kurar; Oda 2 bulmacasının (plaka + kapı) reset edilecek bileşenlerini döndürür.</summary>
        public static MonoBehaviour[] Build(Transform root, K1Fx fx)
        {
            level = SetupSandboxBilge.Child(root, "Level");
            g = K1SetupUtil.Layer("Ground2D");

            // --- Sınırlar ve tavanlar (tavan yükseklikleri arasında boşluk kalmasın diye kapama blokları) ---
            B("Wall_Left", -2f, 0f, 1f, TopA + 1f, Dark);
            B("Wall_Right", 246f, 0f, 1f, TopF + 1f, Dark);
            B("Ceiling_A", -2f, TopA, 95f, 1f, Dark);     // -2..93
            B("Ceiling_C", 93f, TopC, 99f, 1f, Dark);     // 93..192
            B("Ceiling_F", 192f, TopF, 55f, 1f, Dark);    // 192..247
            B("Seal_CF", 191f, TopC + 1f, 1f, TopF - TopC, Dark);

            // --- Zeminler (47..75 Oda 2 kuyusu, 112..118 Oda 3 çukuru) ---
            B("Floor_A", -1f, 0f, 48f, 1f, Ground);
            B("Floor_B", 75f, 0f, 37f, 1f, Ground);
            B("Floor_C", 118f, 0f, 26f, 1f, Ground);
            B("Floor_D", 144f, 0f, 48f, 1f, Ground);
            B("Floor_F", 192f, 0f, 54f, 1f, Ground);

            // --- ODA 1 KULE ---
            B("R1_Step1", 7f, 1f, 5f, 2.5f, Platform);     // üst 3.5: zıplanır
            B("R1_Step2", 15f, 1f, 5f, 7f, Platform);      // üst 8: 1 top
            B("R1_Step3", 24f, 12f, 4f, 1f, Platform);     // üst 13: 1 top
            B("R1_Summit", 31f, 19f, 17f, 1f, Platform);   // üst 20: 2 top üst üste
            B("R1_LowCeiling", 37f, 23.8f, 11f, TopA - 23.8f, Dark); // Savunmacı'nın üstünden geçilmez → kafasına bas

            // --- ODA 2 KUYU ---
            B("R2_Drop1", 51f, 14f, 4f, 1f, Platform);
            B("R2_Drop2", 58f, 10f, 4f, 1f, Platform);
            B("R2_Drop3", 69f, 6f, 4f, 1f, Platform);      // 7 tile boşluk → havada top basamağı
            B("R2_Overhang", 80f, 9f, 6f, 1f, Dark);       // tepesinde basınç plakası
            MonoBehaviour[] puzzle = K1PuzzleBuilder.Build(level, 83f, 10f, 92f, TopC + 1f, fx);

            // --- ODA 3 ÇATILAR: yol (a) top merdiveni, yol (b) zemin + zikzak baca; ikisi çatı yürüyüş yolunda birleşir ---
            B("R3_Step1", 98f, 1f, 4f, 2.8f, Platform);    // üst 3.8
            B("R3_Step2", 104f, 8f, 3f, 1f, Platform);     // üst 9: 1 top
            B("R3_Step3", 110f, 13f, 3f, 1f, Platform);    // üst 14: 1 top (çukurun üstünden)
            B("R3_Roof", 116f, 16f, 20f, 1f, Platform);    // üst 17: çatı yolu (Koşucu)
            float[] chimney = { 4f, 7f, 10f, 13f, 16f };   // baca basamakları, sağ-sol zikzak
            for (int i = 0; i < chimney.Length; i++)
                B("R3_Chimney" + i, i % 2 == 0 ? 140f : 136f, chimney[i] - 0.5f, 3f, 0.5f, Platform);

            // --- ODA 4 TÜNEL: yol (a) yüksek adalar, yol (b) alçak tünel + zikzak ---
            B("R4_Entry", 144f, 18f, 6f, 1f, Platform);    // üst 19
            B("R4_Isle1", 154f, 18f, 4f, 1f, Platform);
            B("R4_Isle2", 161f, 18f, 6f, 1f, Platform);    // Savunmacı
            B("R4_Isle2Roof", 160f, 22.8f, 8f, 1f, Dark);  // üstünden aşılmaz → kafasına bas
            B("R4_Isle3", 171f, 20f, 4f, 1f, Platform);    // üst 21
            B("R4_Isle4", 177f, 18f, 4f, 1f, Platform);    // dar adada Koşucu
            B("R4_Exit", 187f, 18f, 5f, 1f, Platform);     // 6 tile boşluk → top basamağı
            B("R4_TunnelRoof", 150f, 5f, 30f, 1f, Dark);   // tünel: 4 tile boşluk
            for (int i = 0; i < chimney.Length; i++)
                B("R4_Climb" + i, i % 2 == 0 ? 182f : 187f, chimney[i] - 0.5f, 3f, 0.5f, Platform);

            // --- FİNAL: balkon (pota parmaklık ardında görünür) + 5 katlı döner merdiven ---
            B("F_Balcony", 192f, 18f, 4f, 1f, Platform);   // üst 19 (Oda 4 çıkışının devamı)
            B("F_Lookout", 197f, 21f, 6f, 1f, Platform);   // üst 22: buradan pota görünür
            B("F_TowerWall", 204f, 5f, 2f, 14f, Tower);    // altından (1..5) kuleye geçilir
            GameObject grate = B("F_Grate", 204.5f, 19f, 1f, TopF - 19f, Grate); // görünür ama top geçmez
            grate.GetComponent<SpriteRenderer>().sortingLayerName = "Foreground";
            for (int k = 1; k <= 5; k++)
            {
                bool openRight = k % 2 == 1; // tek katlarda çıkış sağda, çiftlerde solda
                B("F_Floor" + k, openRight ? 206f : 210f, k * FloorGap, 36f, 1f, Tower);
            }
            B("F_Step0", 243f, 1f, 2f, 2f, Platform);      // kat 0→1 basamak (üst 3)
            B("F_Step1", 207f, 6f, 2f, 2f, Platform);      // kat 1→2 basamak (üst 8). Üst katlar: top basamağı

            var kill = new GameObject("KillZone");
            kill.transform.SetParent(level, false);
            kill.layer = K1SetupUtil.Layer("Hazard2D");
            kill.transform.position = new Vector3(120f, -5f, 0f);
            kill.AddComponent<BoxCollider2D>().size = new Vector2(280f, 2f);
            kill.AddComponent<KillZone>();
            return puzzle;
        }

        /// <summary>Döner merdivenin k. katının üst yüzeyi (k=0 zemin).</summary>
        public static float FloorTop(int k) => k == 0 ? 1f : k * FloorGap + 1f;

        private static GameObject B(string name, float x, float y, float w, float h, Color color) =>
            SetupSandboxBilge.Block(level, name, x, y, w, h, color, g);
    }
}
