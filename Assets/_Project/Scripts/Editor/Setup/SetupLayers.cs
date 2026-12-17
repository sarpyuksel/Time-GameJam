using UnityEditor;
using UnityEngine;

namespace Jam.Editor.Setup
{
    /// <summary>ARCHITECTURE §4 layer'larını (6..12) ve 2D sorting layer'larını ekler.
    /// Dolu bir layer slotunun üzerine ASLA yazmaz; çakışmayı Console'a hata olarak yazar.</summary>
    internal static class SetupLayers
    {
        private const string TagManagerPath = "ProjectSettings/TagManager.asset";

        [MenuItem(JamSetupUtil.MenuRoot + "2 - Layer ve Sorting Layer Ekle", priority = 102)]
        public static void Run()
        {
            Object[] loaded = AssetDatabase.LoadAllAssetsAtPath(TagManagerPath);
            if (loaded == null || loaded.Length == 0)
            {
                JamSetupUtil.Error("TagManager okunamadı.");
                return;
            }

            var tagManager = new SerializedObject(loaded[0]);
            int layersAdded = AddLayers(tagManager.FindProperty("layers"));
            int sortingAdded = AddSortingLayers(tagManager.FindProperty("m_SortingLayers"));
            tagManager.ApplyModifiedPropertiesWithoutUndo();
            ApplyCollisionMatrix();
            AssetDatabase.SaveAssets();

            JamSetupUtil.Log($"Layer: {layersAdded} eklendi. Sorting layer: {sortingAdded} eklendi.");
        }

        /// <summary>Uçan (donmamış) top oyuncuyu itmesin; donunca Ground2D olur ve basamak olarak çarpışır (B-04).</summary>
        private static void ApplyCollisionMatrix()
        {
            int freezable = LayerMask.NameToLayer("Freezable2D");
            int player = LayerMask.NameToLayer("Player2D");
            if (freezable < 0 || player < 0) return;
            if (Physics2D.GetIgnoreLayerCollision(freezable, player)) return;

            Physics2D.IgnoreLayerCollision(freezable, player, true);
            JamSetupUtil.Log("Physics2D: Freezable2D ↔ Player2D çarpışması kapatıldı.");
        }

        private static int AddLayers(SerializedProperty layers)
        {
            int added = 0;
            for (int i = 0; i < JamSetupPaths.Layers.Length; i++)
            {
                int index = JamSetupPaths.FirstLayerIndex + i;
                string wanted = JamSetupPaths.Layers[i];
                SerializedProperty slot = layers.GetArrayElementAtIndex(index);

                if (slot.stringValue == wanted) continue;
                if (!string.IsNullOrEmpty(slot.stringValue))
                {
                    JamSetupUtil.Error($"Layer {index} dolu: '{slot.stringValue}'. Beklenen '{wanted}'. Üzerine yazılmadı; Sarp'a sor.");
                    continue;
                }
                slot.stringValue = wanted;
                added++;
            }
            return added;
        }

        private static int AddSortingLayers(SerializedProperty sorting)
        {
            int added = 0;
            foreach (string wanted in JamSetupPaths.SortingLayers)
            {
                if (HasSortingLayer(sorting, wanted)) continue;

                int at = sorting.arraySize;
                sorting.InsertArrayElementAtIndex(at);
                SerializedProperty entry = sorting.GetArrayElementAtIndex(at);
                entry.FindPropertyRelative("name").stringValue = wanted;
                entry.FindPropertyRelative("uniqueID").longValue = NewUniqueId(sorting);
                SerializedProperty locked = entry.FindPropertyRelative("locked");
                if (locked != null) locked.boolValue = false;
                added++;
            }
            return added;
        }

        private static bool HasSortingLayer(SerializedProperty sorting, string name)
        {
            for (int i = 0; i < sorting.arraySize; i++)
            {
                if (sorting.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == name) return true;
            }
            return false;
        }

        private static long NewUniqueId(SerializedProperty sorting)
        {
            while (true)
            {
                long candidate = Random.Range(1, int.MaxValue);
                bool used = false;
                for (int i = 0; i < sorting.arraySize && !used; i++)
                {
                    used = sorting.GetArrayElementAtIndex(i).FindPropertyRelative("uniqueID").longValue == candidate;
                }
                if (!used) return candidate;
            }
        }
    }
}
