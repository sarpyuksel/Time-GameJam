using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;
using T = Jam.Cassettes2D.Setup.C4GardenTextures;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// K4 arazisi: bahçe (±13 m) düz, dışarıda yumuşak tepeler; çim/toprak katmanları kodla üretilen
    /// döşenebilir dokularla, üstünde rüzgârda sallanan çim. URP Terrain/Lit malzemesini kullanır.
    /// </summary>
    internal static class C4GardenTerrain
    {
        public static Terrain Build(Transform root, float size, float height)
        {
            string dataPath = T.Gen + "/C4_Terrain.asset";
            AssetDatabase.DeleteAsset(dataPath);
            var data = new TerrainData { heightmapResolution = 257 };
            data.size = new Vector3(size, height, size);
            AssetDatabase.CreateAsset(data, dataPath); // önce kaydet: alfa/detay haritaları alt varlık olarak eklensin

            int res = data.heightmapResolution;
            var heights = new float[res, res];
            for (int z = 0; z < res; z++)
            for (int x = 0; x < res; x++)
            {
                float wx = x / (float)(res - 1) * size - size * 0.5f;
                float wz = z / (float)(res - 1) * size - size * 0.5f;
                heights[z, x] = HeightAt(wx, wz) / height;
            }
            data.SetHeights(0, 0, heights);

            TerrainLayer grass = Layer("Grass", GrassColor, GrassHeight, 4f);
            TerrainLayer dirt = Layer("Dirt", DirtColor, DirtHeight, 3f);
            data.terrainLayers = new[] { grass, dirt };
            data.alphamapResolution = 256;
            int ar = data.alphamapResolution;
            var alpha = new float[ar, ar, 2];
            for (int z = 0; z < ar; z++)
            for (int x = 0; x < ar; x++)
            {
                float patch = Mathf.Clamp01((T.Fbm(x / (float)ar, z / (float)ar, 12, 4, 3100f) - 0.56f) * 5f);
                alpha[z, x, 0] = 1f - patch;
                alpha[z, x, 1] = patch;
            }
            data.SetAlphamaps(0, 0, alpha);

            data.detailPrototypes = new[]
            {
                new DetailPrototype
                {
                    prototypeTexture = GrassBlade(),
                    renderMode = DetailRenderMode.GrassBillboard,
                    usePrototypeMesh = false,
                    useInstancing = false,
                    minWidth = 0.35f, maxWidth = 0.7f,
                    minHeight = 0.22f, maxHeight = 0.5f,
                    noiseSpread = 0.4f,
                    healthyColor = new Color(0.4f, 0.52f, 0.24f),
                    dryColor = new Color(0.55f, 0.52f, 0.3f),
                }
            };
            data.SetDetailResolution(512, 32);
            data.SetDetailScatterMode(DetailScatterMode.InstanceCountMode);
            int dr = data.detailResolution;
            var detail = new int[dr, dr];
            for (int z = 0; z < dr; z++)
            for (int x = 0; x < dr; x++)
                detail[z, x] = Mathf.RoundToInt(Mathf.Lerp(1f, 7f, T.Fbm(x / (float)dr, z / (float)dr, 24, 3, 5200f)));
            data.SetDetailLayer(0, 0, 0, detail);
            data.wavingGrassStrength = 0.25f;
            data.wavingGrassAmount = 0.35f;
            data.wavingGrassSpeed = 0.35f;
            data.wavingGrassTint = new Color(0.85f, 0.9f, 0.78f);
            EditorUtility.SetDirty(data);

            GameObject go = Terrain.CreateTerrainGameObject(data);
            go.name = "Terrain";
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(-size * 0.5f, 0f, -size * 0.5f);
            Terrain terrain = go.GetComponent<Terrain>();
            terrain.detailObjectDistance = 45f;
            terrain.detailObjectDensity = 1f;
            terrain.heightmapPixelError = 3f;
            terrain.basemapDistance = 250f;
            terrain.shadowCastingMode = ShadowCastingMode.TwoSided;
            Material template = GraphicsSettings.currentRenderPipeline != null
                ? GraphicsSettings.currentRenderPipeline.defaultTerrainMaterial : null;
            if (template != null) terrain.materialTemplate = template;
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
            return terrain;
        }

        /// <summary>Bahçe düz; dışarıda yumuşak tepeler.</summary>
        private static float HeightAt(float wx, float wz)
        {
            float r = Mathf.Sqrt(wx * wx + wz * wz);
            float mask = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(13f, 45f, r));
            float hills = Mathf.PerlinNoise(wx * 0.012f + 300f, wz * 0.012f + 300f) * 0.7f
                          + Mathf.PerlinNoise(wx * 0.04f + 700f, wz * 0.04f + 700f) * 0.3f;
            return mask * (0.6f + hills * 10f);
        }

        private static TerrainLayer Layer(string name, System.Func<float, float, Color> color,
            System.Func<float, float, float> height, float tile)
        {
            string path = T.Gen + "/C4_TL_" + name + ".terrainlayer";
            AssetDatabase.DeleteAsset(path);
            var layer = new TerrainLayer
            {
                diffuseTexture = T.Make("C4_T_" + name, 1024, color),
                normalMapTexture = T.MakeNormal("C4_T_" + name + "_N", 1024, height, 2.5f),
                tileSize = new Vector2(tile, tile),
                smoothness = 0.05f,
                metallic = 0f,
            };
            AssetDatabase.CreateAsset(layer, path);
            return layer;
        }

        private static Color GrassColor(float u, float v)
        {
            float big = T.Fbm(u, v, 3, 4, 1000f);
            float clump = T.Fbm(u, v, 24, 3, 1200f);
            float fine = T.Noise(u, v, 128, 1400f) * 0.6f + T.Noise(u, v, 256, 1500f) * 0.4f;
            Color c = Color.Lerp(new Color(0.15f, 0.25f, 0.08f), new Color(0.3f, 0.43f, 0.15f), clump);
            c = Color.Lerp(c, new Color(0.44f, 0.46f, 0.2f), Mathf.SmoothStep(0.55f, 0.8f, big) * 0.55f);
            float soil = Mathf.Clamp01((T.Fbm(u, v, 16, 3, 1600f) - 0.66f) * 6f);
            c = Color.Lerp(c, new Color(0.3f, 0.24f, 0.16f), soil * 0.7f);
            return c * (0.72f + fine * 0.55f);
        }

        private static float GrassHeight(float u, float v) =>
            T.Fbm(u, v, 24, 3, 1200f) * 0.4f + T.Noise(u, v, 128, 1400f) * 0.4f + T.Noise(u, v, 256, 1500f) * 0.2f;

        private static Color DirtColor(float u, float v)
        {
            Color c = Color.Lerp(new Color(0.3f, 0.23f, 0.15f), new Color(0.43f, 0.35f, 0.24f), T.Fbm(u, v, 8, 4, 2000f));
            float pebble = Mathf.Clamp01((T.Noise(u, v, 64, 2100f) - 0.68f) * 8f);
            c = Color.Lerp(c, new Color(0.55f, 0.52f, 0.47f), pebble * 0.6f);
            return c * (0.85f + T.Noise(u, v, 256, 2200f) * 0.3f);
        }

        private static float DirtHeight(float u, float v) =>
            T.Fbm(u, v, 8, 4, 2000f) * 0.5f + Mathf.Clamp01((T.Noise(u, v, 64, 2100f) - 0.68f) * 8f) * 0.5f;

        private static Texture2D GrassBlade()
        {
            const int size = 256;
            var pixels = new Color[size * size];
            Color fill = new Color(0.55f, 0.68f, 0.35f, 0f);
            for (int i = 0; i < pixels.Length; i++) pixels[i] = fill;

            for (int b = 0; b < 18; b++)
            {
                float x0 = Random.Range(18f, size - 18f);
                float baseWidth = Random.Range(4f, 8f);
                int h = Random.Range(130, 250);
                float bend = Random.Range(-35f, 35f);
                for (int y = 0; y < h; y++)
                {
                    float t = y / (float)h;
                    float cx = x0 + bend * t * t;
                    float w = baseWidth * Mathf.Pow(1f - t, 0.85f);
                    Color col = Color.Lerp(new Color(0.36f, 0.47f, 0.22f), new Color(0.72f, 0.8f, 0.5f), t);
                    for (int x = Mathf.FloorToInt(cx - w); x <= Mathf.CeilToInt(cx + w); x++)
                    {
                        if (x < 0 || x >= size) continue;
                        float edge = 1f - Mathf.Abs(x - cx) / Mathf.Max(w, 0.5f);
                        if (edge <= 0f) continue;
                        pixels[y * size + x] = new Color(col.r * (0.85f + edge * 0.15f), col.g * (0.85f + edge * 0.15f), col.b, 1f);
                    }
                }
            }
            return T.SavePng("C4_T_GrassBlade", size, size, pixels, false, false);
        }
    }
}
