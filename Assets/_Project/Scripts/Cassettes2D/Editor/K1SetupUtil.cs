using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>Kaset 1 kurulum menülerinin ortak yardımcıları (yalnız Editor).</summary>
    internal static class K1SetupUtil
    {
        public const string Menu = "Jam/Kaset 1/";
        public const string Root = "Assets/_Project";
        public const string Events = Root + "/ScriptableObjects/Events";
        public const string PrefabFolder = Root + "/Prefabs/Cassettes2D";
        public const string PlaceholderFolder = PrefabFolder + "/Placeholder";

        public static void Log(string m) => Debug.Log("[Jam/Kaset 1] " + m);
        public static void Error(string m) => Debug.LogError("[Jam/Kaset 1] " + m);

        public static T Load<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null) Error($"Bulunamadı: {path}. Önce Jam > Setup > Hepsini Çalıştır (1-5).");
            return asset;
        }

        public static T Evt<T>(string assetName) where T : Object => Load<T>($"{Events}/{assetName}.asset");

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        public static int Layer(string layerName)
        {
            int layer = LayerMask.NameToLayer(layerName);
            if (layer < 0) Error($"Layer yok: {layerName}. Jam > Setup > 2 çalıştır.");
            return Mathf.Max(0, layer);
        }

        public static T GetOrAdd<T>(GameObject go) where T : Component
        {
            return go.TryGetComponent(out T c) ? c : go.AddComponent<T>();
        }

        /// <summary>[field: SerializeField] auto-property'nin serileştirilmiş adı.</summary>
        public static string Backing(string property) => $"<{property}>k__BackingField";

        // --- SerializedObject ile private [SerializeField] alanlarını doldurma ---
        public static void Set(Object t, string field, Object value) => Edit(t, field, p => p.objectReferenceValue = value);
        public static void SetFloat(Object t, string field, float v) => Edit(t, field, p => p.floatValue = v);
        public static void SetInt(Object t, string field, int v) => Edit(t, field, p => p.intValue = v);
        public static void SetBool(Object t, string field, bool v) => Edit(t, field, p => p.boolValue = v);
        public static void SetString(Object t, string field, string v) => Edit(t, field, p => p.stringValue = v);

        public static void SetArray(Object t, string field, params Object[] values) => Edit(t, field, p =>
        {
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        });

        private static void Edit(Object target, string field, Action<SerializedProperty> apply)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(field);
            if (p == null) { Error($"{target.GetType().Name}.{field} alanı bulunamadı"); return; }
            apply(p);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>16×16 beyaz kare / daire yer tutucu sprite (PPU 16 = 1 tile). Faruk'un çizimleri gelince değişir.</summary>
        public static Sprite PlaceholderSprite(string spriteName, bool circle)
        {
            string path = $"{PlaceholderFolder}/{spriteName}.png";
            if (!File.Exists(path))
            {
                EnsureFolder(PlaceholderFolder);
                var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
                for (int y = 0; y < 16; y++)
                for (int x = 0; x < 16; x++)
                {
                    float dx = x - 7.5f, dy = y - 7.5f;
                    bool inside = !circle || dx * dx + dy * dy <= 7.6f * 7.6f;
                    tex.SetPixel(x, y, inside ? Color.white : Color.clear);
                }
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(path);

                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 16;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
                Log($"Oluşturuldu: {path}");
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
