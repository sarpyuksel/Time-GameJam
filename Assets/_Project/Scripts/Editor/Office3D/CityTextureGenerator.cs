using System.IO;
using Jam.Editor.Setup;
using UnityEditor;
using UnityEngine;
using P = Jam.Editor.Office3D.OfficePalette;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Pencere arkası gece şehri: prosedürel 256×96 doku (harici varlık değil). Gökyüzü gradyanı, iki sıra bina
    /// silüeti, rastgele yanan pencereler (kehribar/krem/soğuk) ve birkaç kırmızı çatı ışığı. Sabit tohum → hep aynı.
    /// </summary>
    internal static class CityTextureGenerator
    {
        private const int Width = 256;
        private const int Height = 96;
        private const int Seed = 1129; // 01:29

        public static void EnsureTexture()
        {
            string path = OfficeMaterials.CityTexturePath;
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(path) != null) return;

            JamSetupUtil.EnsureFolder(PS1MaterialLibrary.GeneratedFolder);
            File.WriteAllBytes(path, Generate().EncodeToPNG());
            AssetDatabase.ImportAsset(path);
            PS1MaterialLibrary.LoadTexture(path);
            JamSetupUtil.Log($"Oluşturuldu: {path}");
        }

        private static Texture2D Generate()
        {
            var random = new System.Random(Seed);
            var pixels = new Color[Width * Height];
            Color skyLow = Color.Lerp(P.SteelGray, P.NightNavy, 0.3f);
            for (int y = 0; y < Height; y++)
            {
                Color sky = Color.Lerp(skyLow, Color.black, Mathf.Pow(y / (float)Height, 0.7f)) * 0.5f;
                for (int x = 0; x < Width; x++) pixels[y * Width + x] = sky;
            }
            DrawSkyline(pixels, random, 30, 70, P.NightNavy * 0.6f, 0.08f);
            DrawSkyline(pixels, random, 10, 50, new Color(0.02f, 0.025f, 0.035f), 0.22f);

            var texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }

        private static void DrawSkyline(Color[] pixels, System.Random random, int minHeight, int maxHeight, Color body, float litChance)
        {
            Color[] windowColors = { P.Amber, P.WarmCream, P.PaleFluorescent, P.Amber * 0.7f };
            int x = 0;
            while (x < Width)
            {
                int w = random.Next(8, 26);
                int h = random.Next(minHeight, maxHeight);
                for (int bx = x; bx < Mathf.Min(x + w, Width); bx++)
                {
                    for (int by = 0; by < h; by++)
                    {
                        bool windowCell = (bx - x) % 3 == 1 && by % 3 == 1 && bx < x + w - 1 && by < h - 2;
                        Color c = body;
                        if (windowCell && random.NextDouble() < litChance) c = windowColors[random.Next(windowColors.Length)];
                        pixels[by * Width + bx] = c;
                    }
                }
                if (random.NextDouble() < 0.2 && h < Height) pixels[h * Width + Mathf.Min(x + w / 2, Width - 1)] = P.SunsetOrange;
                x += w + random.Next(0, 3);
            }
        }
    }
}
