using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// Kasetlerin menü katmanları (kaset başı "Nasıl oynanır" kartı UI_Tutorial, kaset sonu ekranı UI_CassetteEnd) için ana menünün
    /// çekmece teması: karanlık bordo zemin, şarap panel, lamba turuncusu başlık, kehribar parıltı yazı. Builder'lar bu sabitleri
    /// kullanır; "Jam > Tutorial > Kaset Menülerini Temaya Boya" kurulu sahnelerdeki eski renkleri yeniden kurmadan değiştirir.
    /// </summary>
    internal static class CassetteMenuTheme
    {
        public static readonly Color Abyss = Hex("#11040E");
        public static readonly Color Maroon = Hex("#25090F");
        public static readonly Color Wine = Hex("#3E0D15");
        public static readonly Color Bark = Hex("#4A1A14");
        public static readonly Color Lamp = Hex("#E69A64");
        public static readonly Color Glow = Hex("#F6C274");
        public static readonly Color Parchment = Hex("#E3C9A2");
        public static readonly Color Blood = Hex("#8C1A1A");

        private static readonly string[] Scenes = { "Cassette_1", "Cassette_2", "Cassette_3", "Cassette_4" };
        private static readonly string[] Roots = { "UI_Tutorial", "UI_CassetteEnd" };

        // Eski (mor/pembe gün batımı) palet → çekmece teması. Alfa korunur.
        private static readonly (Color from, Color to)[] Map =
        {
            (new Color(0.11f, 0.07f, 0.16f), Maroon),   // Ink: panel, koyu yazı
            (new Color(1f, 0.55f, 0.2f), Lamp),         // Orange: başlık şeridi, çerçeve, buton
            (new Color(1f, 0.45f, 0.65f), Glow),        // Pink: başlık yazısı, ödül
            (new Color(1f, 0.85f, 0.3f), Parchment),    // Yellow: ipucu, şerit
            (new Color(0.45f, 0.2f, 0.6f), Blood),      // Purple: şerit
            (new Color(0.97f, 0.91f, 0.78f), Parchment),// Cream: tuş çipi
            (new Color(0.07f, 0.03f, 0.12f), Abyss),    // karartma
            (new Color(1f, 0.35f, 0.55f), Blood),       // panel gölgesi
            (new Color(0.22f, 0.17f, 0.27f), Wine),     // kaset gövdesi
            (new Color(0.07f, 0.04f, 0.1f), Abyss),     // kaset penceresi
            (new Color(0.3f, 0.24f, 0.36f), Bark),      // kaset alt şerit
            (new Color(0.16f, 0.12f, 0.24f), Wine),     // hayalet portre çerçevesi
        };

        public static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;

        public static Color WithAlpha(Color c, float a) => new Color(c.r, c.g, c.b, a);

        [MenuItem("Jam/Tutorial/Kaset Menülerini Temaya Boya (Kaset 1-4)", priority = 2)]
        private static void Recolor()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogError("[Jam] Önce Play'den çık."); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string previous = SceneManager.GetActiveScene().path;
            var report = new List<string>();
            foreach (string sceneName in Scenes)
            {
                string path = $"{K1SetupUtil.Root}/Scenes/{sceneName}.unity";
                if (AssetDatabase.LoadMainAssetAtPath(path) == null) continue;
                Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                int changed = 0;
                foreach (GameObject root in scene.GetRootGameObjects())
                foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                    if (System.Array.IndexOf(Roots, t.name) >= 0) changed += Paint(t);
                if (changed > 0)
                {
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                }
                report.Add($"{sceneName}: {changed}");
            }
            if (!string.IsNullOrEmpty(previous)) EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
            Debug.Log("[Jam] Kaset menüleri çekmece temasına boyandı (değişen renk sayısı) → " + string.Join(", ", report));
        }

        private static int Paint(Transform root)
        {
            int changed = 0;
            foreach (Graphic g in root.GetComponentsInChildren<Graphic>(true))
                if (TryMap(g.color, out Color c)) { Undo.RecordObject(g, "Tema"); g.color = c; EditorUtility.SetDirty(g); changed++; }
            foreach (Shadow s in root.GetComponentsInChildren<Shadow>(true)) // Outline de Shadow'dan türer
                if (TryMap(s.effectColor, out Color c)) { s.effectColor = c; EditorUtility.SetDirty(s); changed++; }
            return changed;
        }

        private static bool TryMap(Color color, out Color mapped)
        {
            foreach ((Color from, Color to) in Map)
                if (Mathf.Abs(color.r - from.r) < 0.02f && Mathf.Abs(color.g - from.g) < 0.02f && Mathf.Abs(color.b - from.b) < 0.02f)
                {
                    mapped = WithAlpha(to, color.a);
                    return true;
                }
            mapped = color;
            return false;
        }
    }
}
