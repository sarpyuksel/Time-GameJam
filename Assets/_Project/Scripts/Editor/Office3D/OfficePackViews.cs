using System.IO;
using Jam.Editor.Setup;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// "Jam > Ofis > Ofis Görüntüleri (Temp)" (Bilge): Play'e girmeden Office_3D'yi sabit noktalardan geçici kamerayla çeker →
    /// Temp/office_views/*.png (yerleşimi kontrol etmek için; Temp git'e girmez). Sahneye kalıcı bir şey eklemez.
    /// </summary>
    internal static class OfficePackViews
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";
        private const string Folder = "Temp/office_views";
        private const int Width = 1280, Height = 720;

        private readonly struct View
        {
            public readonly string Name;
            public readonly Vector3 From;
            public readonly Vector3 To;
            public readonly float Fov;

            public View(string name, Vector3 from, Vector3 to, float fov = 70f)
            {
                Name = name;
                From = from;
                To = to;
                Fov = fov;
            }
        }

        private static readonly View[] Views =
        {
            new View("1_giris", new Vector3(0f, 1.6f, -1.6f), new Vector3(0f, 0.9f, 4f)),
            new View("2_masa", new Vector3(0f, 1.25f, 1.55f), new Vector3(0f, 0.85f, 2.8f), 60f),
            new View("3_sag_duvar", new Vector3(-3.5f, 1.6f, 3.2f), new Vector3(5f, 1.1f, 0.6f)),
            new View("4_on_duvar", new Vector3(3.8f, 1.7f, 5.3f), new Vector3(-3f, 0.8f, -1.8f)),
            new View("5_arka_duvar", new Vector3(-1f, 1.6f, -1.2f), new Vector3(1.2f, 1.2f, 6f)),
            new View("6_koridor", new Vector3(0f, 1.6f, -2.6f), new Vector3(0f, 1.4f, -10f)),
            new View("7_masa3_4", new Vector3(1.2f, 1.5f, 2.2f), new Vector3(3.2f, 0.8f, 2.5f)),
            new View("8_raf", new Vector3(-2.6f, 1.4f, 3.6f), new Vector3(-2.6f, 0.75f, 5.9f), 60f),
            new View("9_kapi", new Vector3(2.2f, 1.5f, 2.9f), new Vector3(5f, 1.1f, 3f), 65f),
            new View("10_pencere", new Vector3(-1.8f, 1.5f, 1.3f), new Vector3(-5f, 1.1f, 1.3f), 75f),
            new View("11_telefon", new Vector3(-3f, 1.3f, -0.4f), new Vector3(-3f, 0.8f, 0.6f), 60f),
        };

        [MenuItem("Jam/Ofis/Ofis Görüntüleri (Temp)", priority = 2)]
        private static void RunNight() => Run(false);

        /// <summary>Geçici güçlü ışıkla: karanlıkta görünmeyen yerleşimi kontrol etmek için (sahneye kalıcı ışık eklemez).</summary>
        [MenuItem("Jam/Ofis/Ofis Görüntüleri Aydınlık (Temp)", priority = 3)]
        private static void RunLit() => Run(true);

        private static void Run(bool lit)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { JamSetupUtil.Error("Önce Play'den çık."); return; }
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }
            Directory.CreateDirectory(Folder);
            var go = new GameObject("TempViewCamera") { hideFlags = HideFlags.HideAndDontSave };
            var cam = go.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 80f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            GameObject sun = null;
            Color ambient = RenderSettings.ambientLight;
            UnityEngine.Rendering.AmbientMode ambientMode = RenderSettings.ambientMode;
            if (lit)
            {
                sun = new GameObject("TempViewSun") { hideFlags = HideFlags.HideAndDontSave };
                var light = sun.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.3f;
                light.shadows = LightShadows.Soft;
                sun.transform.rotation = Quaternion.Euler(55f, 30f, 0f);
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
                RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.58f);
            }
            var rt = new RenderTexture(Width, Height, 24);
            var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            try
            {
                cam.targetTexture = rt;
                foreach (View v in Views)
                {
                    cam.fieldOfView = v.Fov;
                    go.transform.SetPositionAndRotation(v.From, Quaternion.LookRotation(v.To - v.From));
                    cam.Render();
                    RenderTexture.active = rt;
                    tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                    tex.Apply();
                    File.WriteAllBytes($"{Folder}/{v.Name}{(lit ? "_aydinlik" : "")}.png", tex.EncodeToPNG());
                }
            }
            finally
            {
                RenderTexture.active = null;
                cam.targetTexture = null;
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(tex);
                Object.DestroyImmediate(go);
                if (sun != null) Object.DestroyImmediate(sun);
                RenderSettings.ambientMode = ambientMode;
                RenderSettings.ambientLight = ambient;
            }
            JamSetupUtil.Log($"{Views.Length} görüntü → {Folder}");
        }
    }
}
