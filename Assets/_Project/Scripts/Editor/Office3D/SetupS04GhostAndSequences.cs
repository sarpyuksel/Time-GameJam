using Jam.Editor.Setup;
using Jam.Office3D.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// S-04: hayalet (GhostController + GhostHaunting) ve 3 dönüş sekansını Office_3D'ye kurar. Önce 9, 10 ve 13 çalışmış olmalı.
    /// Tekrar çalıştırmak güvenli: var olan objeleri bulur, bağlantıları yeniler, kopya üretmez.
    /// Sahneyi KAYDETMEZ, yalnız dirty işaretler (Ctrl+S sende).
    /// Ses klipleri (fatura, ekran kesme, titreşim, lamba, pop) yer tutucudur: AudioSource'lar boş, klipleri Faruk doldurur.
    /// </summary>
    internal static class SetupS04GhostAndSequences
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";

        [MenuItem(JamSetupUtil.MenuRoot + "16 - Hayalet ve Dönüş Sekansları (S-04)", priority = 116)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            GameObject sceneRoot = PlayerRigBuilder.Find(scene, null, "OfficeSceneRoot");
            Transform officeRoot = sceneRoot != null ? sceneRoot.transform.Find("OfficeRoot") : null;
            Transform graybox = officeRoot != null ? officeRoot.Find("Graybox") : null;
            Transform markers = officeRoot != null ? officeRoot.Find("Markers") : null;
            Transform act1 = officeRoot != null ? officeRoot.Find("Act1") : null;
            if (graybox == null || markers == null || act1 == null || act1.Find("OfficeDirector") == null)
            {
                JamSetupUtil.Error("Perde 1 hazır değil. Önce 'Jam > Setup > 9', '10' ve '13'ü çalıştır.");
                return;
            }
            var fps = officeRoot.GetComponentInChildren<FirstPersonController>(true);
            if (fps == null) fps = sceneRoot.GetComponentInChildren<FirstPersonController>(true);
            if (fps == null || fps.CameraPivot == null)
            {
                JamSetupUtil.Error("FirstPersonController/CameraPivot bulunamadı (Jam > Setup > 10).");
                return;
            }
            var a = Act1Assets.Load();
            if (a == null) return;

            Transform act2 = SetupRetroScreen.Child(officeRoot, "Act2").transform;
            try
            {
                S04Builder.Effects effects = S04Builder.BuildEffects(act2, graybox, fps.CameraPivot, a);
                var sequences = S04Builder.BuildSequences(act2, effects, a);
                S04Builder.BuildGhost(act2, officeRoot, markers, fps.CameraPivot, a);
                S04Builder.WireDirector(act1, sequences);
            }
            catch (System.Exception e)
            {
                JamSetupUtil.Error("S-04 kurulumu yarım kaldı: " + e.Message);
                return;
            }

            EditorSceneManager.MarkSceneDirty(scene);
            JamSetupUtil.Log("S-04 hazır (sahne kaydedilmedi, Ctrl+S). Test: EditorStartBeat = A1_Chores → korku; N (sonraki beat) → A2_C1_Return, A2_C2_Return, A2_C3_Return.");
        }
    }
}
