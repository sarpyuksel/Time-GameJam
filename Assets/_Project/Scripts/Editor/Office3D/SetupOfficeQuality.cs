using Jam.Editor.Setup;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Ofis kalite geçişi (Seçenek A "Premium PS1"): iç çözünürlük 640×360 + OfficeRoot/QualityPass altına masa üstü
    /// dağınıklığı, uyku modundaki monitörler, mantar pano, çıkış tabelası, kat göstergesi, koridor posterleri,
    /// yangın tüpü, kahve köşesi, tavan ızgaraları. ENV_Office prefab'ına (Faruk) DOKUNMAZ.
    /// QualityPass menüye aittir: her çalıştırmada yeniden kurulur, elle düzenleme orada kaybolur.
    /// Önce 9, 10 ve 14 çalışmış olmalı. Sahneyi KAYDETMEZ (Ctrl+S sende).
    /// </summary>
    internal static class SetupOfficeQuality
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";

        [MenuItem(JamSetupUtil.MenuRoot + "19 - Ofis Kalite Geçişi", priority = 119)]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                JamSetupUtil.Error("Play modundayken çalıştırılamaz.");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            GameObject sceneRoot = PlayerRigBuilder.Find(scene, null, "OfficeSceneRoot");
            Transform officeRoot = sceneRoot != null ? sceneRoot.transform.Find("OfficeRoot") : null;
            if (officeRoot == null)
            {
                JamSetupUtil.Error("OfficeSceneRoot/OfficeRoot yok. Önce 'Jam > Setup > 9' ve '10'u çalıştır.");
                return;
            }

            bool res = OfficeQualityBuilder.SetResolution640(sceneRoot);
            int count = OfficeQualityBuilder.Build(officeRoot);

            EditorSceneManager.MarkSceneDirty(scene);
            JamSetupUtil.Log($"Ofis kalite geçişi: {count} detay, çözünürlük {(res ? "640×360" : "DEĞİŞMEDİ (RetroScreen yok)")}. " +
                             "Sahne kaydedilmedi, Ctrl+S. Bir obje yanlış yerdeyse adını (Q_*) yaz, konumunu düzeltirim.");
        }
    }
}
