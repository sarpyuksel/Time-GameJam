using Jam.Editor.Setup;
using Jam.Office3D.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// "Jam > Ofis > Ofisi Aydınlat" (Bilge): ilk girişte ofis daha aydınlık olsun diye temel ışıkları yükseltir.
    /// Sadece taban değerler değişir; BeatLightPreset bunları Awake'te okuyup oranla ölçtüğü için soğuk → sıcak hikâye akışı aynı kalır.
    /// Asansör ışığı (yeşil, titrek) ve masa lambası değişmez. Tekrar çalıştırılabilir (değerler sabit, üst üste binmez).
    /// Sarp'ın "14 - Ofisi Giydir"i ortam ışığını eski koyu değere döndürür; o zaman bu menüyü yeniden çalıştır.
    /// </summary>
    internal static class OfficePackLighting
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";

        private const float RoomIntensity = 2.1f, RoomRange = 9f;
        private const float CorridorIntensity = 1.6f, CorridorRange = 7.5f;
        /// <summary>Eski: NightNavy ile SteelGray arası (~0.12, 0.16, 0.21). Gece mavisi tonu korunur, iki kat açılır.</summary>
        private static readonly Color Ambient = new Color(0.26f, 0.3f, 0.36f);
        /// <summary>Oda sisi 0.04 → 0.025: uzak duvarlar karanlığa gömülmesin.</summary>
        private const float RoomFog = 0.025f;

        private static readonly string[] RoomLights = { "GB_Light_RoomL", "GB_Light_RoomR" };
        private const string CorridorLight = "GB_Light_Corridor";
        private const string RoomFogZone = "Fog_Room";

        [MenuItem("Jam/Ofis/Ofisi Aydınlat", priority = 4)]
        private static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { JamSetupUtil.Error("Önce Play'den çık."); return; }
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }
            GameObject sceneRoot = PlayerRigBuilder.Find(scene, null, "OfficeSceneRoot");
            Transform officeRoot = sceneRoot != null ? sceneRoot.transform.Find("OfficeRoot") : null;
            Transform lights = officeRoot != null ? officeRoot.Find("Lights") : null;
            if (lights == null) { JamSetupUtil.Error("Office_3D'de OfficeRoot/Lights yok."); return; }

            int changed = 0;
            foreach (string name in RoomLights) changed += SetLight(lights, name, RoomIntensity, RoomRange);
            changed += SetLight(lights, CorridorLight, CorridorIntensity, CorridorRange);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Ambient;
            var probe = new SphericalHarmonicsL2();
            probe.AddAmbientLight(Ambient);
            RenderSettings.ambientProbe = probe;

            Transform fog = officeRoot.Find($"Lighting/FogZones/{RoomFogZone}");
            if (fog != null && fog.TryGetComponent(out FogZone zone))
            {
                var so = new SerializedObject(zone);
                so.FindProperty("density").floatValue = RoomFog;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            JamSetupUtil.Log($"Ofis aydınlatıldı: {changed} ışık, ortam ışığı ve oda sisi güncellendi, Office_3D kaydedildi.");
        }

        private static int SetLight(Transform lights, string name, float intensity, float range)
        {
            Transform t = lights.Find(name);
            if (t == null || !t.TryGetComponent(out Light light)) { JamSetupUtil.Error($"Işık yok: {name}"); return 0; }
            Undo.RecordObject(light, "Ofisi Aydınlat");
            light.intensity = intensity;
            light.range = range;
            return 1;
        }
    }
}
