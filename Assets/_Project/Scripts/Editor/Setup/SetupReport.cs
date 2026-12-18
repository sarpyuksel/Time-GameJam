using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEngine;

namespace Jam.Editor.Setup
{
    /// <summary>Projenin kurulum durumunu tek bir Console mesajında raporlar. Hiçbir şeyi değiştirmez.</summary>
    internal static class SetupReport
    {
        private static readonly string[] RequiredPackages =
        {
            "com.unity.inputsystem", "com.unity.cinemachine", "com.unity.render-pipelines.universal",
            "com.unity.2d.tilemap", "com.unity.2d.sprite", "com.unity.ugui"
        };

        [MenuItem(JamSetupUtil.MenuRoot + "0 - Durum Raporu", priority = 100)]
        public static void Run()
        {
            var sb = new StringBuilder("[Jam/Setup] DURUM RAPORU (ilk satırlar özettir, tamamı için mesaja tıkla)\n");
            int problems = 0;

            sb.AppendLine($"Unity: {Application.unityVersion}");
            problems += ReportInputHandling(sb);
            problems += ReportPackages(sb);
            problems += ReportLayers(sb);
            problems += Check(sb, AssetDatabase.IsValidFolder("Assets/TextMesh Pro"),
                "TMP Essential Resources", "Window > TextMeshPro > Import TMP Essential Resources");
            problems += Check(sb, EditorSettings.serializationMode == SerializationMode.ForceText,
                "Asset Serialization = Force Text", "Edit > Project Settings > Editor > Asset Serialization");
            problems += Check(sb, !EditorSettings.enterPlayModeOptionsEnabled,
                "Domain Reload açık (Enter Play Mode Options kapalı)", "Edit > Project Settings > Editor > Enter Play Mode Settings");
            problems += Check(sb, AssetDatabase.LoadMainAssetAtPath(JamSetupPaths.TimelineState) != null,
                "TimelineState asset'i", "Jam > Setup > 3");
            problems += Check(sb, AssetDatabase.LoadMainAssetAtPath($"{JamSetupPaths.Cassettes}/CAS_1_Basketball.asset") != null,
                "CAS_1..3 asset'leri", "Jam > Setup > 4");
            problems += Check(sb, EditorBuildSettings.scenes.Length > 0 && EditorBuildSettings.scenes[0].path.EndsWith("/_Boot.unity"),
                "Build sırası (_Boot = 0)", "Jam > Setup > 5");
            problems += Check(sb, SetupRenderer2D.IsInstalled(),
                "URP Renderer List'te Cassette_Renderer2D", "Jam > Setup > 11");

            sb.Insert(0, problems == 0 ? "✔ SORUN YOK. " : $"✖ {problems} SORUN. ");
            if (problems == 0) Debug.Log(sb.ToString());
            else Debug.LogWarning(sb.ToString());
        }

        private static int ReportInputHandling(StringBuilder sb)
        {
            Object playerSettings = Unsupported.GetSerializedAssetInterfaceSingleton("PlayerSettings");
            SerializedProperty prop = playerSettings != null
                ? new SerializedObject(playerSettings).FindProperty("activeInputHandler")
                : null;
            if (prop == null)
            {
                sb.AppendLine("? Active Input Handling okunamadı. Elle bak: Edit > Project Settings > Player > Other Settings");
                return 0;
            }
            // 0 = Eski, 1 = Yeni (Input System Package), 2 = İkisi birden
            return Check(sb, prop.intValue == 1, $"Active Input Handling = Input System Package (değer {prop.intValue})",
                "Edit > Project Settings > Player > Other Settings > Active Input Handling > Input System Package (New)");
        }

        private static int ReportPackages(StringBuilder sb)
        {
            var installed = new HashSet<string>();
            foreach (var p in UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages()) installed.Add(p.name);

            int missing = 0;
            foreach (string id in RequiredPackages)
            {
                missing += Check(sb, installed.Contains(id), $"Paket {id}",
                    $"Window > Package Manager > + > Install package by name... > {id}");
            }
            return missing;
        }

        private static int ReportLayers(StringBuilder sb)
        {
            int missing = 0;
            for (int i = 0; i < JamSetupPaths.Layers.Length; i++)
            {
                int index = JamSetupPaths.FirstLayerIndex + i;
                missing += LayerMask.LayerToName(index) == JamSetupPaths.Layers[i] ? 0 : 1;
            }
            var sorting = new HashSet<string>();
            foreach (SortingLayer s in SortingLayer.layers) sorting.Add(s.name);
            foreach (string name in JamSetupPaths.SortingLayers) missing += sorting.Contains(name) ? 0 : 1;

            return Check(sb, missing == 0, "Layer 6-12 ve 8 sorting layer", "Jam > Setup > 2");
        }

        private static int Check(StringBuilder sb, bool ok, string what, string fix)
        {
            sb.AppendLine(ok ? $"✔ {what}" : $"✖ {what}  →  Çözüm: {fix}");
            return ok ? 0 : 1;
        }
    }
}
