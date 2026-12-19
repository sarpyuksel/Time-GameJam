using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// K4 bahçesi için kodla doku üretimi (döşenebilir gürültü, normal haritası) ve URP malzeme yardımcıları.
    /// Çıktılar Prefabs/Cassettes2D/C4/Generated altına yazılır.
    /// </summary>
    internal static class C4GardenTextures
    {
        public const string Gen = "Assets/_Project/Prefabs/Cassettes2D/C4/Generated";
        private const string LitShader = "Universal Render Pipeline/Lit";

        /// <summary>Kenarları birleşen (döşenebilir) Perlin gürültüsü; u,v 0..1.</summary>
        public static float Noise(float u, float v, int freq, float seed)
        {
            float x = u * freq, y = v * freq;
            float a = Mathf.PerlinNoise(x + seed, y + seed);
            float b = Mathf.PerlinNoise(x - freq + seed, y + seed);
            float c = Mathf.PerlinNoise(x + seed, y - freq + seed);
            float d = Mathf.PerlinNoise(x - freq + seed, y - freq + seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);
        }

        public static float Fbm(float u, float v, int freq, int octaves, float seed)
        {
            float sum = 0f, amp = 0.5f, norm = 0f;
            for (int o = 0; o < octaves; o++)
            {
                sum += Noise(u, v, freq, seed + o * 37f) * amp;
                norm += amp;
                amp *= 0.5f;
                freq *= 2;
            }
            return Mathf.Clamp01((sum / norm - 0.5f) * 1.6f + 0.5f);
        }

        public static Texture2D Make(string name, int size, Func<float, float, Color> color)
        {
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                Color c = color(x / (float)size, y / (float)size);
                c.a = 1f;
                pixels[y * size + x] = c;
            }
            return SavePng(name, size, size, pixels, false, true);
        }

        public static Texture2D MakeNormal(string name, int size, Func<float, float, float> height, float strength)
        {
            var h = new float[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                h[y * size + x] = height(x / (float)size, y / (float)size);

            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float l = h[y * size + (x + size - 1) % size], r = h[y * size + (x + 1) % size];
                float d = h[((y + size - 1) % size) * size + x], u = h[((y + 1) % size) * size + x];
                Vector3 n = new Vector3((l - r) * strength * 8f, (d - u) * strength * 8f, 1f).normalized;
                pixels[y * size + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
            }
            return SavePng(name, size, size, pixels, true, true);
        }

        public static Texture2D SavePng(string name, int w, int h, Color[] pixels, bool normal, bool repeat)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.SetPixels(pixels);
            tex.Apply();
            string path = Gen + "/" + name + ".png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            importer.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            importer.alphaIsTransparency = !normal && !repeat;
            importer.mipmapEnabled = true;
            importer.anisoLevel = 8;
            importer.isReadable = !repeat; // çim detay dokusu terrain için okunabilir olmalı
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        public static Material LoadOrCreate(string path, string shaderName)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new InvalidOperationException("Shader yok: " + shaderName);
            m = new Material(shader);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        /// <summary>URP Lit malzeme: renk dokusu, isteğe bağlı normal haritası, isteğe bağlı kesik alfa (yaprak).</summary>
        public static Material Lit(string name, Texture baseMap, Color color, float smoothness,
            Texture normal = null, bool cutout = false, Vector2? tiling = null)
        {
            Material m = LoadOrCreate(Gen + "/" + name + ".mat", LitShader);
            m.SetTexture("_BaseMap", baseMap);
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Smoothness", smoothness);
            m.SetFloat("_Metallic", 0f);
            if (tiling.HasValue) m.SetTextureScale("_BaseMap", tiling.Value);
            if (normal != null)
            {
                m.SetTexture("_BumpMap", normal);
                m.EnableKeyword("_NORMALMAP");
            }
            if (cutout)
            {
                m.SetFloat("_AlphaClip", 1f);
                m.SetFloat("_Cutoff", 0.5f);
                m.SetFloat("_Cull", 0f); // iki yüz: yapraklar arkadan da görünsün
                m.EnableKeyword("_ALPHATEST_ON");
                m.SetOverrideTag("RenderType", "TransparentCutout");
                m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        public static string Sanitize(string s)
        {
            foreach (char ch in Path.GetInvalidFileNameChars()) s = s.Replace(ch, '_');
            return s.Replace(' ', '_');
        }
    }
}
