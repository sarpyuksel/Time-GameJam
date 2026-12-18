using System.Collections.Generic;
using System.Linq;
using Jam.Editor.Setup;
using UnityEditor;
using UnityEngine;
using L = Jam.Editor.Office3D.PS1MaterialLibrary;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Kenney Furniture Kit FBX'lerinin gömülü materyallerini PS1_Lit karşılıklarına eşler (ModelImporter remap).
    /// Renk korunur, palete doğru biraz soldurulur; adı wood/metal/fabric içerenlere ofis dokusu verilir.
    /// Eşlenmiş FBX tekrar ellenmez. Pembe (Built-in Standard) materyal kalmaz.
    /// </summary>
    internal static class KenneyMaterialRemap
    {
        private const float Desaturate = 0.35f;

        public static int Run()
        {
            // 1. geçiş: PS1 materyallerini üret (asset oluşturma toplu içe aktarma dışında olmalı)
            var remaps = new List<(ModelImporter Importer, AssetImporter.SourceAssetIdentifier Id, Material Target)>();
            string[] guids = AssetDatabase.FindAssets("t:Model", new[] { OfficeDressingBuilder.KenneyFolder });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!(AssetImporter.GetAtPath(path) is ModelImporter importer)) continue;
                foreach (Material embedded in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Material>())
                {
                    remaps.Add((importer, new AssetImporter.SourceAssetIdentifier(typeof(Material), embedded.name), ForSource(embedded)));
                }
            }
            AssetDatabase.SaveAssets();

            // 2. geçiş: eşle ve yeniden içe aktar
            var changed = new HashSet<ModelImporter>();
            try
            {
                AssetDatabase.StartAssetEditing();
                foreach (var (importer, id, target) in remaps)
                {
                    importer.AddRemap(id, target);
                    changed.Add(importer);
                }
                foreach (ModelImporter importer in changed) importer.SaveAndReimport();
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
            JamSetupUtil.Log($"Kenney materyal eşleme: {changed.Count} FBX güncellendi ({guids.Length} model).");
            return changed.Count;
        }

        private static Material ForSource(Material source)
        {
            Color color = source.HasProperty("_BaseColor") ? source.GetColor("_BaseColor")
                : source.HasProperty("_Color") ? source.GetColor("_Color") : Color.gray;
            float gray = color.grayscale;
            color = Color.Lerp(color, new Color(gray, gray, gray, 1f), Desaturate);
            color.a = 1f;

            string name = source.name.ToLowerInvariant();
            string key = "Kenney_" + new string(source.name.Where(char.IsLetterOrDigit).ToArray());
            Color light = Color.Lerp(color, Color.white, 0.5f);
            if (name.Contains("wood")) return L.Ensure(key, new L.Spec(L.Wood, light, 1.5f));
            if (name.Contains("metal")) return L.Ensure(key, new L.Spec(L.Metal, light, 2f));
            if (name.Contains("fabric") || name.Contains("cloth") || name.Contains("carpet") || name.Contains("cushion"))
            {
                return L.Ensure(key, new L.Spec(L.Carpet, light, 2f));
            }
            return L.Flat(key, color);
        }
    }
}
