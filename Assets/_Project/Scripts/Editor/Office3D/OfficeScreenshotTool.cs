using System.IO;
using Jam.Core.State;
using Jam.Editor.Setup;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Play sırasında Office_3D'den sabit karelerde Game view görüntüsü alır → docs/screens/office_*.png
    /// (ART_DIRECTION §8). Oyuncuyu ışınlar, beat'i zorlar (DebugForceBeat), HUD'u gizler; Play bitince her şey geri döner.
    /// </summary>
    internal static class OfficeScreenshotTool
    {
        private const string Folder = "docs/screens";
        private const double SettleSeconds = 3.2; // BeatLightPreset tween'i 2.5 sn

        private readonly struct Shot
        {
            public readonly string File;
            public readonly StoryBeat Beat;
            public readonly Vector3 Position;
            public readonly float Yaw;
            public readonly float Pitch;

            public Shot(string file, StoryBeat beat, Vector3 position, float yaw, float pitch)
            {
                File = file;
                Beat = beat;
                Position = position;
                Yaw = yaw;
                Pitch = pitch;
            }
        }

        private static readonly Shot[] Shots =
        {
            new Shot("office_1_elevator.png", StoryBeat.A1_Coworker, new Vector3(0f, 0.05f, -7.8f), 180f, 2f),
            new Shot("office_2_corridor.png", StoryBeat.A1_Coworker, new Vector3(0f, 0.05f, -9.6f), 0f, 2f),
            new Shot("office_2b_corridor_ghost.png", StoryBeat.A1_Coworker, new Vector3(0f, 0.05f, -11f), 0f, 3f),
            new Shot("office_3_desk_cold.png", StoryBeat.A1_Chores, new Vector3(-0.6f, 0.05f, 0.9f), 20f, 18f),
            new Shot("office_4_desk_warm.png", StoryBeat.A2_C3_Return, new Vector3(-0.6f, 0.05f, 0.9f), 20f, 18f),
            new Shot("office_5_window_city.png", StoryBeat.A1_Chores, new Vector3(-6.4f, 0.05f, 3.1f), -90f, 8f),
            new Shot("office_6_room_wide.png", StoryBeat.A1_Chores, new Vector3(7f, 0.05f, -1.5f), -45f, 10f),
            new Shot("office_7_room_back.png", StoryBeat.A1_Chores, new Vector3(-7f, 0.05f, 9.2f), 135f, 10f),
            new Shot("office_8_cassette1_sill.png", StoryBeat.A2_C1_Ready, new Vector3(-6.9f, 0.05f, 2.35f), -90f, 30f),
            new Shot("office_9_cassette2_table.png", StoryBeat.A2_C2_Ready, new Vector3(4.6f, 0.05f, 7.1f), 45f, 38f),
            new Shot("office_10_cassette3_box.png", StoryBeat.A2_C3_Ready, new Vector3(-6.6f, 0.05f, -0.6f), -135f, 42f),
            new Shot("office_11_elevator_inside.png", StoryBeat.A1_Elevator, new Vector3(0f, 0.05f, -11.7f), 0f, -6f),
            new Shot("office_12_pillar_clock.png", StoryBeat.A1_Chores, new Vector3(1.6f, 0.05f, 2.4f), -12f, -3f),
            new Shot("office_13_vending.png", StoryBeat.A1_Chores, new Vector3(-5.2f, 0.05f, 8.7f), -90f, 5f),
            new Shot("office_14_door_ghost.png", StoryBeat.A3_Confrontation, new Vector3(5f, 0.05f, 2.2f), 70f, 3f),
            new Shot("office_15_desk_clutter.png", StoryBeat.A1_Chores, new Vector3(-3.3f, 0.05f, 3.0f), 10f, 28f),
            new Shot("office_16_back_wall.png", StoryBeat.A1_Chores, new Vector3(1.2f, 0.05f, 8.5f), 50f, 8f),
        };

        private static int index;
        private static double nextTime;
        private static bool captured;

        [MenuItem("Jam/Debug/Ofis Ekran Görüntüleri (Play)")]
        public static void Run()
        {
            if (!EditorApplication.isPlaying)
            {
                JamSetupUtil.Warn("Önce Office_3D'de Play'e bas, SMS bitince bu menüyü çalıştır.");
                return;
            }
            Directory.CreateDirectory(Folder);
            index = 0;
            captured = false;
            SetHud(false);
            Prepare(Shots[0]);
            EditorApplication.update += Tick;
        }

        private static void Tick()
        {
            if (!EditorApplication.isPlaying)
            {
                EditorApplication.update -= Tick;
                return;
            }
            if (EditorApplication.timeSinceStartup < nextTime) return;
            if (!captured)
            {
                ScreenCapture.CaptureScreenshot($"{Folder}/{Shots[index].File}");
                JamSetupUtil.Log($"Ekran görüntüsü: {Folder}/{Shots[index].File}");
                captured = true;
                nextTime = EditorApplication.timeSinceStartup + 0.5;
                return;
            }
            index++;
            if (index >= Shots.Length)
            {
                EditorApplication.update -= Tick;
                SetHud(true);
                return;
            }
            captured = false;
            Prepare(Shots[index]);
        }

        private static void Prepare(Shot shot)
        {
            var timeline = AssetDatabase.LoadAssetAtPath<TimelineStateSO>(JamSetupPaths.TimelineState);
            if (timeline != null && timeline.CurrentBeat != shot.Beat) timeline.DebugForceBeat(shot.Beat);
            Transform player = FindInOffice("OfficeSceneRoot/OfficeRoot/Player");
            if (player != null)
            {
                var controller = player.GetComponent<CharacterController>();
                if (controller != null) controller.enabled = false;
                player.SetPositionAndRotation(shot.Position, Quaternion.Euler(0f, shot.Yaw, 0f));
                if (controller != null) controller.enabled = true;
                Camera cam = player.GetComponentInChildren<Camera>();
                if (cam != null) cam.transform.localRotation = Quaternion.Euler(shot.Pitch, 0f, 0f);
            }
            nextTime = EditorApplication.timeSinceStartup + SettleSeconds;
        }

        private static void SetHud(bool visible)
        {
            Transform hud = FindInOffice("OfficeSceneRoot/DebugHud");
            if (hud != null) hud.gameObject.SetActive(visible);
        }

        private static Transform FindInOffice(string path)
        {
            Scene scene = SceneManager.GetSceneByName("Office_3D");
            if (!scene.IsValid()) return null;
            string[] parts = path.Split(new[] { '/' }, 2);
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.name != parts[0]) continue;
                return parts.Length == 1 ? root.transform : root.transform.Find(parts[1]);
            }
            return null;
        }
    }
}
