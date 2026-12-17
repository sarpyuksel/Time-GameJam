using System.IO;
using UnityEditor;
using UnityEngine;

namespace Jam.Editor.Setup
{
    /// <summary>Kurulum komutlarının ortak yardımcıları. Hepsi idempotent: varsa dokunmaz.</summary>
    internal static class JamSetupUtil
    {
        public const string MenuRoot = "Jam/Setup/";
        private const string LogPrefix = "[Jam/Setup] ";

        public static void Log(string message) => Debug.Log(LogPrefix + message);
        public static void Warn(string message) => Debug.LogWarning(LogPrefix + message);
        public static void Error(string message) => Debug.LogError(LogPrefix + message);

        /// <summary>"Assets/a/b/c" klasörünü parça parça oluşturur. Oluşturduysa true.</summary>
        public static bool EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return false;

            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);

            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
            WriteKeepFile(path);
            return true;
        }

        /// <summary>Git boş klasör tutmaz; .keep dosyası klasörün (ve .meta'sının) repoda kalmasını sağlar.
        /// Unity noktayla başlayan dosyaları import etmez.</summary>
        public static void WriteKeepFile(string assetFolder)
        {
            string full = Path.Combine(Directory.GetCurrentDirectory(), assetFolder, ".keep");
            if (!File.Exists(full)) File.WriteAllText(full, string.Empty);
        }

        /// <summary>Yoksa T tipinde asset oluşturur, varsa mevcut olanı döndürür.</summary>
        public static T EnsureAsset<T>(string assetPath, ref int created) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            if (existing != null) return existing;

            if (AssetDatabase.LoadMainAssetAtPath(assetPath) != null)
            {
                Error($"{assetPath} var ama tipi {typeof(T).Name} değil. Elle kontrol et.");
                return null;
            }

            EnsureFolder(Path.GetDirectoryName(assetPath)?.Replace('\\', '/'));
            var asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, assetPath);
            created++;
            Log($"Oluşturuldu: {assetPath}");
            return asset;
        }

        /// <summary>[field: SerializeField] auto-property'nin serileştirilmiş adı.</summary>
        public static string Backing(string propertyName) => $"<{propertyName}>k__BackingField";
    }
}
