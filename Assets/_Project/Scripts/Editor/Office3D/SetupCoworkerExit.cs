using Jam.Core.State;
using Jam.Editor.Setup;
using Jam.Office3D.Director;
using Jam.Office3D.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// İş arkadaşı (Murat) konuşmadan sonra anında kaybolmak yerine yürüyüp asansöre biner, kapı kapanır (CoworkerExit).
    /// Coworker kökündeki BeatVisibility'yi KAPATIR (yoksa Murat'ı A1_Chores'ta anında gizler ya da geri açar).
    /// Önce 9, 10 ve 13 çalışmış olmalı. Tekrar çalıştırmak güvenli; yol noktaları yalnız ilk kez konumlanır.
    /// Sahneyi KAYDETMEZ, yalnız dirty işaretler (Ctrl+S sende).
    /// </summary>
    internal static class SetupCoworkerExit
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";
        private static readonly Vector3[] PathPoints =
        {
            new Vector3(0.7f, 0f, -8.6f),   // koridorun sağından, oyuncunun yanından geçer
            new Vector3(0f, 0f, -9.7f),     // kapı ağzı
            new Vector3(0f, 0f, -11.2f),    // kabinin içi
        };
        private static readonly Vector3 FacePoint = new Vector3(0f, 0f, -7f);
        private static readonly Vector3 DoorLinePoint = new Vector3(0f, 0f, -10.12f);

        [MenuItem(JamSetupUtil.MenuRoot + "18 - Murat Asansörle Çıkar", priority = 118)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            GameObject sceneRoot = PlayerRigBuilder.Find(scene, null, "OfficeSceneRoot");
            Transform officeRoot = sceneRoot != null ? sceneRoot.transform.Find("OfficeRoot") : null;
            Transform act1 = officeRoot != null ? officeRoot.Find("Act1") : null;
            Transform coworker = act1 != null ? act1.Find("Coworker") : null;
            Transform doorsTf = act1 != null ? act1.Find("ElevatorDoors") : null;
            if (coworker == null || doorsTf == null)
            {
                JamSetupUtil.Error("Act1/Coworker ya da Act1/ElevatorDoors yok. Önce 'Jam > Setup > 9', '10' ve '13'ü çalıştır.");
                return;
            }
            var fps = sceneRoot.GetComponentInChildren<FirstPersonController>(true);
            if (fps == null)
            {
                JamSetupUtil.Error("FirstPersonController bulunamadı (Jam > Setup > 10).");
                return;
            }
            var a = Act1Assets.Load();
            if (a == null) return;

            var visibility = coworker.GetComponent<BeatVisibility>();
            if (visibility != null)
            {
                visibility.enabled = false;
                EditorUtility.SetDirty(visibility);
            }

            Transform pathRoot = SetupRetroScreen.Child(act1, "CoworkerPath").transform;
            var points = new Object[PathPoints.Length];
            for (int i = 0; i < PathPoints.Length; i++) points[i] = Spot(pathRoot, $"P{i + 1}", PathPoints[i]);
            Transform face = Spot(pathRoot, "FaceTarget", FacePoint);
            Transform doorLine = Spot(pathRoot, "DoorLine", DoorLinePoint);
            AudioSource ding = S04Props.Audio(pathRoot, "Aud_ElevatorDing", DoorLinePoint + Vector3.up * 2f, false);

            var hide = new Object[coworker.childCount];
            for (int i = 0; i < coworker.childCount; i++) hide[i] = coworker.GetChild(i).gameObject;

            var exit = PlayerRigBuilder.GetOrAdd<CoworkerExit>(coworker.gameObject);
            var so = S04Wire.Edit(exit);
            S04Wire.Ref(so, "timeline", a.Timeline);
            S04Wire.Ref(so, "beatChanged", a.BeatChanged);
            S04Wire.Ref(so, "elevatorDoors", doorsTf.GetComponent<ElevatorDoors>());
            S04Wire.Refs(so, "path", points);
            S04Wire.Ref(so, "faceTarget", face);
            S04Wire.Refs(so, "hideOnExit", hide);
            S04Wire.Ref(so, "player", fps.transform);
            S04Wire.Ref(so, "doorLine", doorLine);
            S04Wire.Ref(so, "dingSound", ding);
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            JamSetupUtil.Log($"Murat asansör çıkışı hazır ({hide.Length} görsel). Sahne kaydedilmedi, Ctrl+S. " +
                             "Test: EditorStartBeat = A1_Elevator → SMS → koridorda Murat konuşur → asansöre yürür, kapı kapanır.");
        }

        private static Transform Spot(Transform parent, string name, Vector3 position)
        {
            bool existed = parent.Find(name) != null;
            Transform t = SetupRetroScreen.Child(parent, name).transform;
            if (!existed) t.SetPositionAndRotation(position, Quaternion.identity);
            return t;
        }
    }
}
