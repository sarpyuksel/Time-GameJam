using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// Kaset 1 oyuncusuna çizim animasyonlarını (durma / yürüme / zıplama) ve topa basketbol resmini giydirir.
    /// Kareler 512 px, karakter ~450 px boyunda ve sağa bakıyor. Pivot resimden hesaplanır: yerdeki karelerde ayak,
    /// havadaki karelerde (çizimde yukarı kaymış) baş hizası sabit tutulur; böylece çizimdeki zıplama fiziğe eklenmez.
    /// Sahneyi yeniden kurmaz; Cassette_1 ve Sandbox_Bilge'deki oyuncuyu bulup değiştirir. Tekrar çalıştırmak güvenli.
    /// </summary>
    internal static class K1CharacterArt
    {
        private const string Folder = K1SetupUtil.Root + "/Art/Cassettes2D/C1_Basketball";
        private const string CharacterFolder = Folder + "/Character";
        private const string BallSprite = Folder + "/C1_Ball.png";
        private const float CharacterHeight = 1.65f;   // birim; kapsül 1.5
        private const float FeetY = -0.75f;            // kapsül 1.5 → ayaklar merkezin 0.75 altında
        private const byte AlphaCut = 20;
        private const int HeadRows = 50;

        private static readonly string[] Scenes =
        {
            K1SetupUtil.Root + "/Scenes/Cassette_1.unity",
            K1SetupUtil.Root + "/Scenes/Sandbox/Sandbox_Bilge.unity",
        };

        [MenuItem(K1SetupUtil.Menu + "Karakter Animasyonlarini Kur", priority = 3)]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { K1SetupUtil.Error("Önce Play'den çık."); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!ImportAll()) return;
            DressBall();

            string previous = SceneManager.GetActiveScene().path;
            int dressed = 0;
            foreach (string path in Scenes.Where(File.Exists))
            {
                Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                foreach (Player2DFeedback feedback in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Player2DFeedback>(true)))
                {
                    Dress(feedback.gameObject);
                    dressed++;
                }
                EditorSceneManager.SaveScene(scene);
            }
            if (!string.IsNullOrEmpty(previous) && File.Exists(previous)) EditorSceneManager.OpenScene(previous);
            K1SetupUtil.Log($"Karakter animasyonları {dressed} oyuncuya, basketbol resmi PF_Ball'a giydirildi.");
        }

        /// <summary>K1SandboxActors.BuildPlayer da çağırır: sahne yeniden kurulunca çizimler kaybolmasın.</summary>
        public static void Dress(GameObject player)
        {
            if (!player.TryGetComponent(out Player2DController controller)) return;
            SpriteRenderer body = player.GetComponentsInChildren<SpriteRenderer>(true).FirstOrDefault(r => r.name == "Body");
            if (body == null) { K1SetupUtil.Error($"{player.name}: 'Body' sprite'ı yok."); return; }
            if (Frames("Idle").Length == 0) ImportAll(); // kareler henüz sprite olarak içe alınmadıysa
            Sprite[] idle = Frames("Idle"), walk = Frames("Walk"), jump = Frames("Jump");
            if (idle.Length == 0 || walk.Length == 0 || jump.Length < 14) { K1SetupUtil.Error("Animasyon kareleri eksik: " + CharacterFolder); return; }

            body.transform.localScale = Vector3.one;
            body.transform.localPosition = new Vector3(0f, FeetY, 0f);
            body.sprite = idle[0];
            body.color = Color.white;

            Player2DSpriteAnimator anim = K1SetupUtil.GetOrAdd<Player2DSpriteAnimator>(player);
            K1SetupUtil.Set(anim, "controller", controller);
            K1SetupUtil.Set(anim, "target", body);
            K1SetupUtil.SetArray(anim, "idle", idle.Cast<Object>().ToArray());
            K1SetupUtil.SetArray(anim, "walk", walk.Cast<Object>().ToArray());
            // Zıplama kareleri: 1-8 hazırlık (oyunda tuşa basınca anında kalkıldığı için atlanır), 9-10 kalkış,
            // 11 tepe, 12 düşüş, 13-14 iniş.
            K1SetupUtil.SetArray(anim, "rise", jump[8], jump[9]);
            K1SetupUtil.Set(anim, "peak", jump[10]);
            K1SetupUtil.Set(anim, "fall", jump[11]);
            K1SetupUtil.SetArray(anim, "land", jump[12], jump[13]);
            if (controller.GetComponent<Player2DFeedback>() is Player2DFeedback feedback) K1SetupUtil.Set(feedback, "spriteRenderer", body);
            EditorUtility.SetDirty(player);
        }

        private static Sprite[] Frames(string clip) =>
            AssetDatabase.FindAssets("t:Sprite C1_Player_" + clip, new[] { CharacterFolder })
                .Select(AssetDatabase.GUIDToAssetPath).Distinct().OrderBy(p => p)
                .Select(AssetDatabase.LoadAssetAtPath<Sprite>).Where(s => s != null).ToArray();

        private static bool ImportAll()
        {
            string[] files = Directory.GetFiles(CharacterFolder, "*.png").Select(p => p.Replace('\\', '/')).ToArray();
            if (files.Length == 0) { K1SetupUtil.Error("Kare bulunamadı: " + CharacterFolder); return false; }

            float standingPx = Measure(files.First(f => f.Contains("_Idle_"))).height;
            float ppu = standingPx / CharacterHeight;
            int groundFeet = files.Where(f => f.Contains("_Jump_")).Select(f => Measure(f).feet).Max();
            foreach (string file in files)
            {
                Shape s = Measure(file);
                bool airborne = file.Contains("_Jump_") && s.feet < groundFeet - 10;
                float pivotFromTop = airborne ? s.top + standingPx : s.feet;
                Configure(file, ppu, new Vector2(s.headX / s.width, 1f - pivotFromTop / s.texHeight));
            }

            Shape ball = Measure(BallSprite);
            Configure(BallSprite, ball.feet - ball.top, new Vector2(ball.centerX / ball.width, 1f - (ball.top + ball.feet) * 0.5f / ball.texHeight));
            return true;
        }

        private static void DressBall()
        {
            GameObject root = PrefabUtility.LoadPrefabContents(SetupK1Assets.BallPath);
            if (root.TryGetComponent(out SpriteRenderer sr))
            {
                sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(BallSprite);
                sr.color = Color.white;
            }
            PrefabUtility.SaveAsPrefabAsset(root, SetupK1Assets.BallPath);
            PrefabUtility.UnloadPrefabContents(root);
        }

        /// <summary>Topun prefab'ı yeniden kurulunca da resmi kalsın.</summary>
        public static Sprite BallArt() => AssetDatabase.LoadAssetAtPath<Sprite>(BallSprite);

        private static void Configure(string path, float ppu, Vector2 pivot)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = ppu;
            importer.filterMode = FilterMode.Bilinear;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = pivot;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }

        private struct Shape { public int width, texHeight, top, feet; public float headX, centerX; public float height => feet - top; }

        /// <summary>Saydam olmayan alanı ölçer (satırlar yukarıdan sayılır).</summary>
        private static Shape Measure(string path)
        {
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.LoadImage(File.ReadAllBytes(path));
            Color32[] px = tex.GetPixels32();
            int w = tex.width, h = tex.height, top = h, bottom = -1, minX = w, maxX = -1;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                if (px[y * w + x].a <= AlphaCut) continue;
                int row = h - 1 - y;
                top = Mathf.Min(top, row); bottom = Mathf.Max(bottom, row);
                minX = Mathf.Min(minX, x); maxX = Mathf.Max(maxX, x);
            }
            float sum = 0f; int count = 0;
            for (int row = top; row < top + HeadRows && row < h; row++)
            for (int x = 0; x < w; x++)
                if (px[(h - 1 - row) * w + x].a > AlphaCut) { sum += x; count++; }
            Object.DestroyImmediate(tex);
            return new Shape { width = w, texHeight = h, top = top, feet = bottom, headX = count > 0 ? sum / count : w * 0.5f, centerX = (minX + maxX) * 0.5f };
        }
    }
}
