using Jam.Core.Data;
using UnityEditor;

namespace Jam.Editor.Setup
{
    /// <summary>CAS_1/2/3 asset'lerini oluşturur, Id ve SceneName boşsa doldurur.
    /// Title ve CollectibleName oyuncunun gördüğü metindir (CLAUDE.md §1.3): Inspector'dan elle yazılır.</summary>
    internal static class SetupCassetteAssets
    {
        [MenuItem(JamSetupUtil.MenuRoot + "4 - Kaset Tanımları (CAS_1-3)", priority = 104)]
        public static void Run()
        {
            int created = 0;
            Ensure("CAS_1_Basketball", CassetteId.Basketball, ref created);
            Ensure("CAS_2_Painting", CassetteId.Painting, ref created);
            Ensure("CAS_3_Archaeology", CassetteId.Archaeology, ref created);
            AssetDatabase.SaveAssets();
            JamSetupUtil.Log($"Kaset tanımları tamam. Yeni: {created}. Title ve CollectibleName'i Inspector'dan yaz.");
        }

        private static void Ensure(string assetName, CassetteId id, ref int created)
        {
            string path = $"{JamSetupPaths.Cassettes}/{assetName}.asset";
            var cassette = JamSetupUtil.EnsureAsset<CassetteDefinitionSO>(path, ref created);
            if (cassette == null) return;

            var so = new SerializedObject(cassette);
            SerializedProperty idProp = so.FindProperty(JamSetupUtil.Backing(nameof(CassetteDefinitionSO.Id)));
            SerializedProperty sceneProp = so.FindProperty(JamSetupUtil.Backing(nameof(CassetteDefinitionSO.SceneName)));
            if (idProp == null || sceneProp == null)
            {
                JamSetupUtil.Error("CassetteDefinitionSO alanları bulunamadı (Core değişmiş olabilir).");
                return;
            }

            if (idProp.intValue == (int)CassetteId.None) idProp.intValue = (int)id;
            if (string.IsNullOrEmpty(sceneProp.stringValue))
            {
                // BuildScenes: [3] Cassette_1, [4] Cassette_2, [5] Cassette_3
                sceneProp.stringValue = JamSetupPaths.BuildScenes[2 + (int)id];
            }
            if (so.ApplyModifiedPropertiesWithoutUndo()) EditorUtility.SetDirty(cassette);

            if (string.IsNullOrEmpty(cassette.Title) || string.IsNullOrEmpty(cassette.CollectibleName))
            {
                JamSetupUtil.Warn($"{assetName}: Title / CollectibleName boş. Inspector'dan yaz.");
            }
        }
    }
}
