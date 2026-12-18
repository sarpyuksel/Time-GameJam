using UnityEditor;

namespace Jam.Editor.Setup
{
    /// <summary>ARCHITECTURE §3 klasör ağacını kurar. Eksikleri ekler, var olana dokunmaz.</summary>
    internal static class SetupFolders
    {
        [MenuItem(JamSetupUtil.MenuRoot + "1 - Klasörleri Kur", priority = 101)]
        public static void Run()
        {
            int created = 0;
            foreach (string folder in JamSetupPaths.Folders)
            {
                if (JamSetupUtil.EnsureFolder(folder)) created++;
                JamSetupUtil.WriteKeepFile(folder);
            }
            AssetDatabase.Refresh();
            JamSetupUtil.Log($"Klasörler tamam. Yeni: {created}, toplam kontrol: {JamSetupPaths.Folders.Length}.");
        }
    }
}
