using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace Jam.Shell.Setup
{
    /// <summary>UI hiyerarşisini koddan kurmak için küçük yardımcılar + palet (ART_DIRECTION §2) + font asset'leri.</summary>
    internal static class UiKit
    {
        public static readonly Color Navy = Hex("#0E1420");
        public static readonly Color NavyLight = Hex("#1A2433");
        public static readonly Color Steel = Hex("#2A3644");
        public static readonly Color PaleFluo = Hex("#C9D7DE");
        public static readonly Color Amber = Hex("#F0A04B");
        public static readonly Color Cream = Hex("#FFE6B8");

        // Çekmece teması (ana menü tasarımı, "Ana menü tasarım.zip"): kırmızı lambalı karanlık oda, bordo ahşap, kehribar yazı.
        // Ana menü, Pause, ses paneli ve kasetlerin menü/tutorial kartları bu paleti kullanır.
        public static readonly Color Abyss = Hex("#11040E");
        public static readonly Color Maroon = Hex("#25090F");
        public static readonly Color Wine = Hex("#3E0D15");
        public static readonly Color Rust = Hex("#7A2E1E");
        public static readonly Color Lamp = Hex("#E69A64");
        public static readonly Color Glow = Hex("#F6C274");
        public static readonly Color Parchment = Hex("#E3C9A2");
        public static readonly Color Blood = Hex("#8C1A1A");

        // ASCII + Türkçe + sık noktalama: font asset'e önceden eklenir; eksik glif varsa Console'a yazılır.
        private const string Charset =
            " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~" +
            "çÇğĞıİöÖşŞüÜâÂîÎûÛ…’‘“”–—";

        public static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;

        public static Color WithAlpha(Color c, float a) => new Color(c.r, c.g, c.b, a);

        public static RectTransform Rect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
                                         Vector2 position, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = LayerMask.NameToLayer("UI");
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = position;
            rt.sizeDelta = size;
            return rt;
        }

        /// <summary>Ebeveyni kaplayan, kenarlardan içeri çekilmiş dikdörtgen.</summary>
        public static RectTransform Stretch(Transform parent, string name, float left = 0f, float right = 0f, float top = 0f, float bottom = 0f)
        {
            RectTransform rt = Rect(parent, name, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        public static Image Image(RectTransform rt, Color color, bool rounded = false)
        {
            var image = rt.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            if (rounded)
            {
                image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
                image.type = UnityEngine.UI.Image.Type.Sliced;
                image.pixelsPerUnitMultiplier = 0.5f; // köşeler biraz daha yuvarlak
            }
            return image;
        }

        public static TextMeshProUGUI Text(RectTransform rt, TMP_FontAsset font, float size, Color color, TextAlignmentOptions align)
        {
            var text = rt.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.fontSize = size;
            text.color = color;
            text.alignment = align;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.raycastTarget = false;
            text.text = string.Empty;
            return text;
        }

        /// <summary>Dört ince kenar çizgisinden çerçeve (yarı saydam zeminin altında renk karışmasın diye ayrı objeler).</summary>
        public static void Frame(RectTransform rt, Color color, float thickness)
        {
            Image(Rect(rt, "Frame_Top", new Vector2(0, 1), Vector2.one, new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, thickness)), color);
            Image(Rect(rt, "Frame_Bottom", Vector2.zero, new Vector2(1, 0), new Vector2(0.5f, 0), Vector2.zero, new Vector2(0, thickness)), color);
            Image(Rect(rt, "Frame_Left", Vector2.zero, new Vector2(0, 1), new Vector2(0, 0.5f), Vector2.zero, new Vector2(thickness, 0)), color);
            Image(Rect(rt, "Frame_Right", new Vector2(1, 0), Vector2.one, new Vector2(1, 0.5f), Vector2.zero, new Vector2(thickness, 0)), color);
        }

        /// <summary>TTF'den dinamik TMP font asset'i (varsa yeniden kullanır). Türkçe glifleri önceden ekler.</summary>
        public static TMP_FontAsset EnsureFont(string ttfPath, string assetPath)
        {
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
            if (existing != null) return existing;

            var source = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (source == null) { ShellSetupUtil.Error($"Font bulunamadı: {ttfPath}"); return null; }

            ShellSetupUtil.EnsureFolder(Path.GetDirectoryName(assetPath)?.Replace('\\', '/'));
            TMP_FontAsset font = TMP_FontAsset.CreateFontAsset(source, 64, 6, GlyphRenderMode.SDFAA, 1024, 1024,
                                                               AtlasPopulationMode.Dynamic, true);
            font.name = Path.GetFileNameWithoutExtension(assetPath);
            AssetDatabase.CreateAsset(font, assetPath);
            font.atlasTextures[0].name = font.name + " Atlas";
            AssetDatabase.AddObjectToAsset(font.atlasTextures[0], font);
            font.material.name = font.name + " Material";
            AssetDatabase.AddObjectToAsset(font.material, font);

            if (!font.TryAddCharacters(Charset, out string missing) && !string.IsNullOrEmpty(missing))
                ShellSetupUtil.Error($"{font.name}: şu karakterler fontta yok → {missing}");
            EditorUtility.SetDirty(font);
            AssetDatabase.SaveAssets();
            ShellSetupUtil.Log($"Oluşturuldu: {assetPath}");
            return font;
        }
    }
}
