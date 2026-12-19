using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using U = Jam.Cassettes2D.Setup.K1SetupUtil;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// Kaset 2 baskı oyununun sprite'larını kodla çizer (yalnız Editor, PNG olarak kaydeder): 8 kalıp şekli (kenarı hafif koyu,
    /// mürekkep rengiyle boyanır), yuvarlak köşeli panel (9-slice), daire, dalga halkası, parıltı, kenar gölgesi, bant deseni.
    /// Şekil ölçüleri Paint Press'in canvas çizimleriyle aynı oranlarda. Faruk'un çizimleri gelince değiştirilebilir.
    /// </summary>
    internal static class K2PressArt
    {
        public const string Folder = U.PrefabFolder + "/K2/Sprites";
        public static readonly string[] StencilIds = { "disc", "ring", "square", "diamond", "triangle", "star", "cross", "band" };

        private const int ShapeSize = 256;
        private const float Half = 120f;   // şeklin yarı boyu (px), Paint Press'teki h
        private const float Edge = 5f;     // koyu kenar kalınlığı (px)

        public static Sprite Stencil(int index) => Ensure("STN_" + StencilIds[index], ShapeSize, ShapeSize, 0, p => ShapeSd(StencilIds[index], p), true);
        public static Sprite Round => Ensure("UI_Round", 64, 64, 20, p => RoundBox(p, new Vector2(32f, 32f), 16f), false);
        public static Sprite Circle => Ensure("UI_Circle", 128, 128, 0, p => p.magnitude - 62f, false);
        public static Sprite WaveRing => Ensure("UI_Wave", 128, 128, 0, p => Mathf.Abs(p.magnitude - 58f) - 4f, false);
        public static Sprite Glow => Soft("UI_Glow", 128, r => Mathf.Pow(Mathf.Clamp01(1f - r), 2f));
        public static Sprite Vignette => Soft("UI_Vignette", 256, r => Mathf.Clamp01((r - 0.55f) / 0.6f));

        /// <summary>Bant oku: 34×48 tile, yatayda tekrar eder (RawImage uvRect ile kaydırılır).</summary>
        public static Texture2D BeltTile
        {
            get
            {
                Sprite s = Ensure("UI_Belt", 34, 48, 0, p => Chevron(p), false, TextureWrapMode.Repeat);
                return s != null ? s.texture : null;
            }
        }

        private static float ShapeSd(string id, Vector2 p)
        {
            float h = Half;
            switch (id)
            {
                case "disc": return p.magnitude - h;
                case "ring": return Mathf.Abs(p.magnitude - h * 0.78f) - h * 0.22f;
                case "square": return RoundBox(p, new Vector2(h * 0.86f, h * 0.86f), h * 0.16f);
                case "diamond": return Polygon(p, new Vector2(0, h * 1.02f), new Vector2(h * 0.86f, 0), new Vector2(0, -h * 1.02f), new Vector2(-h * 0.86f, 0));
                case "triangle": return Polygon(p, new Vector2(0, h * 0.98f), new Vector2(h, -h * 0.82f), new Vector2(-h, -h * 0.82f));
                case "star": return Polygon(p, Star(h));
                case "cross":
                    float t = h * 0.34f;
                    return Polygon(p, new Vector2(-t, h), new Vector2(t, h), new Vector2(t, t), new Vector2(h, t), new Vector2(h, -t), new Vector2(t, -t),
                        new Vector2(t, -h), new Vector2(-t, -h), new Vector2(-t, -t), new Vector2(-h, -t), new Vector2(-h, t), new Vector2(-t, t));
                default: return RoundBox(p, new Vector2(h, h * 0.34f), h * 0.2f); // band
            }
        }

        private static Vector2[] Star(float h)
        {
            var v = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float a = Mathf.PI / 2f - i * Mathf.PI / 5f;
                float r = i % 2 == 0 ? h : h * 0.46f;
                v[i] = new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r);
            }
            return v;
        }

        private static float Chevron(Vector2 p)
        {
            // Sağa bakan ok (">"): tile merkezine göre (34×48).
            Vector2 q = new Vector2(p.x, Mathf.Abs(p.y));
            return Polygon(q, new Vector2(6f, 0f), new Vector2(0f, 0f), new Vector2(-6f, 15f), new Vector2(0f, 15f)) - 0.5f;
        }

        private static float RoundBox(Vector2 p, Vector2 b, float r)
        {
            Vector2 q = new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y)) - b + new Vector2(r, r);
            return Vector2.Max(q, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - r;
        }

        /// <summary>Çokgene işaretli uzaklık (içeride negatif), Inigo Quilez sdPolygon.</summary>
        private static float Polygon(Vector2 p, params Vector2[] v)
        {
            float d = Vector2.Dot(p - v[0], p - v[0]);
            float s = 1f;
            for (int i = 0, j = v.Length - 1; i < v.Length; j = i, i++)
            {
                Vector2 e = v[j] - v[i];
                Vector2 w = p - v[i];
                Vector2 b = w - e * Mathf.Clamp01(Vector2.Dot(w, e) / Vector2.Dot(e, e));
                d = Mathf.Min(d, Vector2.Dot(b, b));
                bool c1 = p.y >= v[i].y, c2 = p.y < v[j].y, c3 = e.x * w.y > e.y * w.x;
                if ((c1 && c2 && c3) || (!c1 && !c2 && !c3)) s = -s;
            }
            return s * Mathf.Sqrt(d);
        }

        private static Sprite Ensure(string spriteName, int w, int h, int border, Func<Vector2, float> sd, bool darkEdge,
            TextureWrapMode wrap = TextureWrapMode.Clamp)
        {
            string path = $"{Folder}/{spriteName}.png";
            if (!File.Exists(path))
            {
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                var center = new Vector2(w * 0.5f, h * 0.5f);
                for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float d = sd(new Vector2(x + 0.5f, y + 0.5f) - center);
                    float alpha = Mathf.Clamp01(0.5f - d);
                    float shade = darkEdge ? Mathf.Lerp(0.72f, 1f, Mathf.Clamp01((-d - Edge) / 1.5f)) : 1f;
                    tex.SetPixel(x, y, new Color(shade, shade, shade, alpha));
                }
                Save(tex, path, border, wrap);
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static Sprite Soft(string spriteName, int size, Func<float, float> alphaAtRadius)
        {
            string path = $"{Folder}/{spriteName}.png";
            if (!File.Exists(path))
            {
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                float half = size * 0.5f;
                for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float r = new Vector2(x + 0.5f - half, y + 0.5f - half).magnitude / half;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alphaAtRadius(r)));
                }
                Save(tex, path, 0, TextureWrapMode.Clamp);
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void Save(Texture2D tex, string path, int border, TextureWrapMode wrap)
        {
            U.EnsureFolder(Folder);
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = new Vector4(border, border, border, border);
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = wrap;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
            U.Log($"Oluşturuldu: {path}");
        }
    }
}
