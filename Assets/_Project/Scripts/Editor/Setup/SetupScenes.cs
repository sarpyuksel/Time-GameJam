using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Jam.Editor.Setup
{
    /// <summary>Eksik sahneleri boş olarak oluşturur ve Build Profiles sahne listesini ARCHITECTURE §2 sırasına koyar.
    /// Var olan sahneyi açmaz, değiştirmez.</summary>
    internal static class SetupScenes
    {
        [MenuItem(JamSetupUtil.MenuRoot + "5 - Sahneler ve Build Sırası", priority = 105)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                JamSetupUtil.Warn("İptal edildi: açık sahne kaydedilmedi.");
                return;
            }

            SceneSetup[] previous = EditorSceneManager.GetSceneManagerSetup();
            int created = 0;

            JamSetupUtil.EnsureFolder(JamSetupPaths.SandboxScenes);
            foreach (string scene in JamSetupPaths.BuildScenes)
            {
                if (EnsureScene($"{JamSetupPaths.Scenes}/{scene}.unity", NewSceneSetup.EmptyScene)) created++;
            }
            foreach (string scene in JamSetupPaths.SandboxSceneNames)
            {
                var setup = scene == "Sandbox_Sarp" ? NewSceneSetup.DefaultGameObjects : NewSceneSetup.EmptyScene;
                if (EnsureScene($"{JamSetupPaths.SandboxScenes}/{scene}.unity", setup)) created++;
            }

            if (created > 0) RestoreSetup(previous);
            SetBuildOrder();
            JamSetupUtil.Log($"Sahneler tamam. Yeni: {created}. Build sırası: {string.Join(", ", JamSetupPaths.BuildScenes)}.");
        }

        private static bool EnsureScene(string path, NewSceneSetup setup)
        {
            if (AssetDatabase.LoadMainAssetAtPath(path) != null) return false;

            var scene = EditorSceneManager.NewScene(setup, NewSceneMode.Single);
            if (!EditorSceneManager.SaveScene(scene, path))
            {
                JamSetupUtil.Error($"Kaydedilemedi: {path}");
                return false;
            }
            JamSetupUtil.Log($"Sahne oluşturuldu: {path}");
            return true;
        }

        private static void RestoreSetup(SceneSetup[] previous)
        {
            if (previous == null || previous.Length == 0) return;
            foreach (SceneSetup s in previous)
            {
                if (string.IsNullOrEmpty(s.path)) return; // kaydedilmemiş sahne vardı; geri açılamaz
            }
            EditorSceneManager.RestoreSceneManagerSetup(previous);
        }

        private static void SetBuildOrder()
        {
            var list = new List<EditorBuildSettingsScene>();
            foreach (string scene in JamSetupPaths.BuildScenes)
            {
                list.Add(new EditorBuildSettingsScene($"{JamSetupPaths.Scenes}/{scene}.unity", true));
            }

            foreach (EditorBuildSettingsScene old in EditorBuildSettings.scenes)
            {
                if (!list.Exists(s => s.path == old.path))
                {
                    JamSetupUtil.Log($"Build listesinden çıkarıldı (dosya silinmedi): {old.path}");
                }
            }
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
