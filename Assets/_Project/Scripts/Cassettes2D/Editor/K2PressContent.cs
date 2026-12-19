using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using U = Jam.Cassettes2D.Setup.K1SetupUtil;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// Kaset 2 baskı oyununun içeriği (yalnız Editor): katalog (mürekkep, kalıp, 3 tur), ekran yazıları ve
    /// Controls_2D_UI'ye "Press" haritası. Paint Press'ten çevrildi ve zorlaştırıldı: her tura +1 sipariş, sipariş süresi,
    /// son turda ezber, turu geçmek için en az N doğru teslim.
    /// </summary>
    internal static class K2PressContent
    {
        public const string CatalogPath = U.PrefabFolder + "/K2/PressCatalog.asset";
        public const string TextsPath = U.PrefabFolder + "/K2/PressTexts.asset";
        /// <summary>Bir resimdeki en fazla katman: tur 1 = 3, tur 2 = 4, tur 3 = 5 katman.</summary>
        public const int MaxLayers = 5;
        /// <summary>Bilet her resimde bu kadar saniye açık kalır, sonra kapanır (ezber).</summary>
        private const float MemorySeconds = 5f;
        private static readonly float[] LayerScales = { 0.96f, 0.74f, 0.56f, 0.4f, 0.26f };

        // Mürekkep sırası = tuş 1..7 (7 renk, her turda hepsi açık), kalıp sırası = Q..I (yıldız ilk turdan var).
        private const int Kirmizi = 0, Turuncu = 1, Altin = 2, Yaprak = 3, Kobalt = 4, Mor = 5, Kara = 6;
        private const int Daire = 0, Halka = 1, Kare = 2, Karo = 3, Yildiz = 4, Ucgen = 5, Arti = 6, Serit = 7;

        public static PressCatalogSO Catalog()
        {
            var catalog = LoadOrCreate<PressCatalogSO>(CatalogPath);
            var inks = new[]
            {
                Ink("Kırmızı", "#d7383b"), Ink("Turuncu", "#ef7d2a"), Ink("Altın", "#e2b43a"), Ink("Yaprak", "#2f9d62"),
                Ink("Kobalt", "#2f6fe0"), Ink("Mor", "#7b49c9"), Ink("Kara", "#23262e"),
            };
            string[] names = { "Daire", "Halka", "Kare", "Karo", "Yıldız", "Üçgen", "Artı", "Şerit" };
            int[] art = { 0, 1, 2, 3, 5, 4, 6, 7 }; // K2PressArt.StencilIds sırasında: yıldız=5, üçgen=4
            var stencils = new PressStencil[names.Length];
            for (int i = 0; i < names.Length; i++) stencils[i] = new PressStencil(names[i], K2PressArt.Stencil(art[i]));

            var rounds = new[]
            {
                // Toplam 5 resim: 2 kolay (3 katman), 2 orta (4 katman), 1 zor (5 katman). Her resimde bilet 5 sn sonra kapanır. Süre biterse baştan.
                new PressRound("Kolay", "Üç katman. Resmi 5 saniyede ezberle!", 7, 5, 25f, MemorySeconds, 2, false, new[]
                {
                    Order("İlk Resim", Daire, Yaprak, Halka, Kirmizi, Yildiz, Altin),
                    Order("Altın Yıldız", Kare, Mor, Daire, Turuncu, Yildiz, Altin),
                }),
                new PressRound("Orta", "Dört katman. Yeni kalıp: Üçgen.", 7, 6, 28f, MemorySeconds, 2, false, new[]
                {
                    Order("Gece Yıldızı", Daire, Kobalt, Halka, Altin, Yildiz, Kirmizi, Daire, Kara),
                    Order("Katlı Yaprak", Kare, Yaprak, Ucgen, Turuncu, Karo, Mor, Halka, Altin),
                }),
                new PressRound("Zor", "Beş katman. Tüm kalıplar.", 7, 8, 32f, MemorySeconds, 1, false, new[]
                {
                    Order("Çiçek Portresi", Daire, Kobalt, Yildiz, Kirmizi, Halka, Altin, Daire, Turuncu, Yildiz, Altin),
                }),
            };
            catalog.EditorAssign(inks, stencils, rounds, LayerScales);
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            return catalog;
        }

        public static PressTextsSO Texts()
        {
            var texts = LoadOrCreate<PressTextsSO>(TextsPath);
            void T(string prop, string value) => U.SetString(texts, U.Backing(prop), value);
            T("SetupKicker", "HAZIRLIK"); T("SetupText", "Bir mürekkep ve bir kalıp seç");
            T("PickInkKicker", "MÜREKKEP SEÇ"); T("PickInkText", "Kalıba önce renk lazım");
            T("PickStencilKicker", "KALIP SEÇ"); T("PickStencilText", "Basılacak şekli seç");
            T("SheetFullKicker", "KAĞIT DOLU"); T("ReadyKicker", "HAZIR"); T("DeliverText", "Tuvali teslim et (Enter)");
            T("WrongColorKicker", "YANLIŞ RENK"); T("WrongStencilKicker", "YANLIŞ KALIP"); T("WrongLayerKicker", "YANLIŞ KATMAN");
            T("NeedFormat", "Gereken: {0} {1}   (-2 sn)");
            T("ClearedKicker", "TEMİZLENDİ"); T("ClearedText", "Yeni kağıt");
            T("EmptyKicker", "EKSİK"); T("EmptyText", "Önce tüm katmanları bas");
            T("FirstLayerKicker", "İLK KATMAN"); T("LoadedKicker", "YÜKLÜ");
            T("TimeUpKicker", "SÜRE DOLDU"); T("TimeUpText", "Boya kurudu, resim baştan");
            T("MemoryKicker", "EZBERLE"); T("MemoryText", "Resim 5 saniye sonra kaybolacak!");
            T("PairFormat", "{0} {1}");
            T("CleanName", "KUSURSUZ"); T("PerfectName", "TAMAMLANDI"); T("ShortName", "EKSİK BASKI"); T("LateName", "SÜRE DOLDU");
            T("ResultDetailFormat", "{0} katman  +{1}  -{2}"); T("StreakFormat", "SERİ x{0}");
            T("TopBarFormat", "TUR {0}/{1}  {2}   ·   KAĞIT {3}/{4}"); T("TotalFormat", "PUAN {0}");
            T("ProgressFormat", "DOĞRU {0}/{1}"); T("TaskCounterFormat", "RESİM {0}/{1}"); T("MistakesFormat", "HATALI BASKI {0}");
            T("HeaderSelectedFormat", "{0}  ·  {1}"); T("InksHeader", "MÜREKKEPLER"); T("StencilsHeader", "KALIPLAR");
            T("RoundHeaderFormat", "{0}. AŞAMA");
            T("RoundInfoFormat", "{0} resim · her biri {2} sn · süre biterse baştan");
            T("RoundPassed", "TUR TAMAM"); T("RoundFailed", "YETERSİZ — TUR TEKRAR");
            T("RoundSummaryFormat", "{0}/{1} doğru teslim   ·   {2} puan");
            T("ContinueLabel", "DEVAM"); T("RetryLabel", "TEKRAR");
            EditorUtility.SetDirty(texts);
            AssetDatabase.SaveAssets();
            return texts;
        }

        /// <summary>Controls_2D_UI'ye Press haritasını ekler (varsa dokunmaz). Bağlama sırası = mürekkep/kalıp sırası.</summary>
        public static void EnsureControls()
        {
            SetupControls2D.Run();
            string path = SetupControls2D.AssetPath;
            InputActionAsset asset = InputActionAsset.FromJson(File.ReadAllText(path));
            asset.name = "Controls_2D_UI";
            if (asset.FindActionMap("Press") != null) { Object.DestroyImmediate(asset); return; }

            InputActionMap map = asset.AddActionMap("Press");
            Buttons(map, "Ink", "1", "2", "3", "4", "5", "6", "7");
            Buttons(map, "Stencil", "q", "w", "e", "r", "t", "y", "u", "i");
            Buttons(map, "Stamp", "space");
            Buttons(map, "Deliver", "enter", "numpadEnter");
            Buttons(map, "Clear", "backspace", "delete");
            File.WriteAllText(path, asset.ToJson());
            Object.DestroyImmediate(asset);
            AssetDatabase.ImportAsset(path);
            U.Log("Controls_2D_UI: Press haritası eklendi (1-7 mürekkep, Q-I kalıp, Boşluk, Enter, Geri Sil).");
        }

        private static void Buttons(InputActionMap map, string actionName, params string[] keys)
        {
            InputAction action = map.AddAction(actionName, InputActionType.Button);
            foreach (string key in keys) action.AddBinding("<Keyboard>/" + key);
        }

        private static PressInk Ink(string name, string hex) =>
            new PressInk(name, ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta);

        /// <summary>Order("ad", kalıp, mürekkep, kalıp, mürekkep, ...): alttan üste katmanlar.</summary>
        private static PressOrder Order(string name, params int[] pairs)
        {
            var layers = new PressLayer[pairs.Length / 2];
            for (int i = 0; i < layers.Length; i++) layers[i] = new PressLayer(pairs[i * 2], pairs[i * 2 + 1]);
            return new PressOrder(name, layers);
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;
            U.EnsureFolder(Path.GetDirectoryName(path)?.Replace('\\', '/'));
            var created = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(created, path);
            return created;
        }
    }
}
