using UnityEditor;

namespace Jam.Editor.Setup
{
    /// <summary>1'den 5'e kadar tüm kurulum adımlarını sırayla çalıştırır, sonunda raporu yazar.</summary>
    internal static class SetupAll
    {
        [MenuItem(JamSetupUtil.MenuRoot + "Hepsini Çalıştır (1-5)", priority = 1)]
        public static void Run()
        {
            SetupFolders.Run();
            SetupLayers.Run();
            SetupEventAssets.Run();
            SetupCassetteAssets.Run();
            SetupScenes.Run();
            SetupReport.Run();
        }
    }
}
