using Jam.Editor.Setup;
using Jam.Office3D.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// S-07 açılış revizyonu: ofis kapısı (ExitDoorInteractable), 3 lambalı kilit paneli, kilitlenme sekansı (Act1Exit)
    /// ve her dönüş sekansının sonuna "lamba yeşile döner" adımı. Önce 9, 10, 13 ve 16 çalışmış olmalı.
    /// Tekrar çalıştırmak güvenli. Sahneyi KAYDETMEZ, yalnız dirty işaretler (Ctrl+S sende).
    /// </summary>
    internal static class SetupS07Lockdown
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";

        [MenuItem(JamSetupUtil.MenuRoot + "17 - Açılış Kilitlenmesi (S-07)", priority = 117)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            GameObject sceneRoot = PlayerRigBuilder.Find(scene, null, "OfficeSceneRoot");
            Transform officeRoot = sceneRoot != null ? sceneRoot.transform.Find("OfficeRoot") : null;
            Transform graybox = officeRoot != null ? officeRoot.Find("Graybox") : null;
            Transform act1 = officeRoot != null ? officeRoot.Find("Act1") : null;
            Transform sequences = officeRoot != null ? officeRoot.Find("Act2/Sequences") : null;
            if (graybox == null || act1 == null || act1.Find("OfficeDirector") == null || act1.Find("ElevatorDoors") == null)
            {
                JamSetupUtil.Error("Perde 1 hazır değil. Önce 'Jam > Setup > 9', '10' ve '13'ü çalıştır.");
                return;
            }
            if (sequences == null || graybox.Find("GB_OfficeDoor") == null)
            {
                JamSetupUtil.Error("Dönüş sekansları ya da GB_OfficeDoor yok. Önce 'Jam > Setup > 16'yı çalıştır.");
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

            try
            {
                S07Builder.Build(officeRoot, graybox, act1, sequences, fps.CameraPivot, a);
            }
            catch (System.Exception e)
            {
                JamSetupUtil.Error("S-07 kurulumu yarım kaldı: " + e.Message);
                return;
            }

            EditorSceneManager.MarkSceneDirty(scene);
            JamSetupUtil.Log("S-07 hazır (sahne kaydedilmedi, Ctrl+S). Test: EditorStartBeat = A1_Chores → 3 görev → ofis kapısında [E] → kilitlenme.");
        }
    }
}
