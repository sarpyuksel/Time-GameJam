using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using U = Jam.Cassettes2D.Setup.K1SetupUtil;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// Kaset 2 UI kurulum yardımcıları (yalnız Editor). Koordinatlar Paint Press'in 1280×720 pikselleri; S ile 1920×1080'e büyür.
    /// Box: ebeveynin sol üstüne göre (x, y aşağı), pivot ortada (ölçek/sarsıntı merkezden olsun). At: ebeveynin merkezine göre.
    /// </summary>
    internal static class K2Ui
    {
        public const float S = 1.5f;
        public const float BleedPx = 1600f;
        /// <summary>Paint Press pikseliyle taşma payı (Box ile sola/yukarı taşan geniş şeritler için).</summary>
        public const float Wide = 1000f;
        private const string FontPath = U.Root + "/Prefabs/UI/Fonts/FNT_PixelifySans SDF.asset";

        public static TMP_FontAsset Font => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);

        public static RectTransform Box(Transform parent, string name, float x, float y, float w, float h)
        {
            RectTransform rt = New(parent, name);
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2((x + w * 0.5f) * S, -(y + h * 0.5f) * S);
            rt.sizeDelta = new Vector2(w * S, h * S);
            return rt;
        }

        public static RectTransform At(Transform parent, string name, float cx, float cy, float w, float h)
        {
            RectTransform rt = New(parent, name);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(cx * S, -cy * S);
            rt.sizeDelta = new Vector2(w * S, h * S);
            return rt;
        }

        public static RectTransform Stretch(Transform parent, string name)
        {
            RectTransform rt = New(parent, name);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            return rt;
        }

        /// <summary>Stage dışına taşır: tam ekran öğeler (zemin, karartma) her en-boy oranında ekranı doldursun.</summary>
        public static RectTransform Bleed(RectTransform rt)
        {
            rt.offsetMin -= new Vector2(BleedPx, BleedPx);
            rt.offsetMax += new Vector2(BleedPx, BleedPx);
            return rt;
        }

        public static Image Img(RectTransform rt, Sprite sprite, Color color, bool raycast = false)
        {
            var image = rt.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = raycast;
            return image;
        }

        /// <summary>Yuvarlak köşeli panel (9-slice). radius Paint Press pikseli.</summary>
        public static Image Panel(RectTransform rt, Color color, float radius, bool raycast = false)
        {
            Image image = Img(rt, K2PressArt.Round, color, raycast);
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 16f / Mathf.Max(1f, radius * S);
            return image;
        }

        public static TMP_Text Text(RectTransform rt, string text, float size, Color color,
            TextAlignmentOptions align = TextAlignmentOptions.Center, bool bold = false)
        {
            var tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
            tmp.font = Font;
            tmp.text = text;
            tmp.fontSize = size * S;
            tmp.color = color;
            tmp.alignment = align;
            tmp.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.raycastTarget = false;
            return tmp;
        }

        /// <summary>Box + metin kısayolu.</summary>
        public static TMP_Text Label(Transform parent, string name, float x, float y, float w, float h, string text, float size,
            Color color, TextAlignmentOptions align = TextAlignmentOptions.Center, bool bold = false) =>
            Text(Box(parent, name, x, y, w, h), text, size, color, align, bold);

        public static Button Button(Image target, UnityAction onClick)
        {
            target.raycastTarget = true;
            var button = target.gameObject.AddComponent<Button>();
            button.targetGraphic = target;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            if (onClick != null) UnityEventTools.AddPersistentListener(button.onClick, onClick);
            return button;
        }

        public static Button Button(Image target, UnityAction<int> onClick, int arg)
        {
            Button button = Button(target, null);
            UnityEventTools.AddIntPersistentListener(button.onClick, onClick, arg);
            return button;
        }

        public static Color Hex(string hex, float alpha = 1f)
        {
            Color c = ColorUtility.TryParseHtmlString(hex, out Color parsed) ? parsed : Color.magenta;
            c.a = alpha;
            return c;
        }

        /// <summary>Kağıt: gölge + ahşap çerçeve + krem kağıt + count katman Image'ı (alttan üste). size Paint Press pikseli.</summary>
        public static Image[] Paper(RectTransform root, float size, int count, out RectTransform paper)
        {
            Panel(At(root, "Shade", 10f, 16f, size, size), Hex("#140a06", 0.32f), 12f);
            Panel(At(root, "Frame", 0f, 0f, size, size), Hex("#734b33"), 12f);
            float inner = size - 32f * size / 272f;
            Panel(At(root, "PaperSheet", 0f, 0f, inner, inner), Hex("#f6f0e4"), 4f);
            paper = At(root, "Layers", 0f, 0f, inner * 0.9f, inner * 0.9f);
            var layers = new Image[count];
            for (int i = 0; i < count; i++)
            {
                layers[i] = Img(At(paper, $"Layer_{i + 1}", 0f, 0f, inner * 0.9f, inner * 0.9f), null, Color.white);
                layers[i].preserveAspect = true;
                layers[i].gameObject.SetActive(false);
            }
            return layers;
        }

        private static RectTransform New(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }
    }
}
