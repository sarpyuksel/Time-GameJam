using System.Linq;
using Jam.Office3D.Rendering;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Referans görsellerin renk havası: lacivert tonlar yerine nötr gri halı, kırık beyaz duvar, beyaz tavan, fırçalanmış çelik
    /// asansör; asansörde sıcak kubbe ışığı, odada nötr ortam ışığı; Excel ekranı tüplü monitörün camına hizalanır.
    /// </summary>
    internal static class Act1PackLook
    {
        private static readonly (string key, Color tint)[] Tints =
        {
            ("Carpet", new Color(0.56f, 0.56f, 0.57f)),
            ("Wall", new Color(0.86f, 0.85f, 0.8f)),
            ("Ceiling", new Color(0.93f, 0.93f, 0.9f)),
            ("Metal", new Color(0.7f, 0.71f, 0.72f)),
            ("ElevatorPanel", new Color(0.8f, 0.8f, 0.78f)),
            ("Partition", new Color(0.55f, 0.57f, 0.6f)),
        };
        private static readonly Color RoomAmbient = new Color(0.25f, 0.26f, 0.28f);
        private static readonly Color ElevatorAmbient = new Color(0.15f, 0.13f, 0.11f);
        private static readonly Color ElevatorLight = new Color(1f, 0.82f, 0.6f);
        private const float ElevatorIntensity = 1.7f;
        private static readonly Color Fog = new Color(0.07f, 0.075f, 0.08f);

        public static void Retint()
        {
            Grade();
            Smooth();
            foreach (var (key, tint) in Tints)
            {
                Material m = OfficeMaterials.Get(key);
                m.SetColor("_BaseColor", tint);
                EditorUtility.SetDirty(m);
            }
        }

        // Oyun ekranı 480×270 yerine 1920×1080 çizilir (iri piksel görünümü kalkar). RetroScreen Inspector'dan geri alınabilir.
        private static void Sharpen(Transform sceneRoot)
        {
            var scene = sceneRoot.gameObject.scene;
            foreach (GameObject root in scene.GetRootGameObjects())
            foreach (RetroScreen screen in root.GetComponentsInChildren<RetroScreen>(true))
            {
                var so = new SerializedObject(screen);
                so.FindProperty("preset").enumValueIndex = (int)RetroResolution.Custom;
                so.FindProperty("resolution").vector2IntValue = new Vector2Int(1920, 1080);
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        // PS1 titreme/renk basamağı/desen kapatılır: tüm Jam/PS1_Lit malzemeleri yumuşak, gerçekçi çizilir.
        private static void Smooth()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets/_Project" }))
            {
                var m = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
                if (m == null || m.shader == null || m.shader.name != "Jam/PS1_Lit") continue;
                m.SetFloat("_SnapStrength", 0f);
                m.SetFloat("_DitherStrength", 0f);
                m.SetFloat("_ColorLevels", 256f);
                EditorUtility.SetDirty(m);
            }
        }

        // Temel profil: mavi kaldırma/kazanç ve mavi filtre yerine hafif soğuk nötr (referanslardaki floresan beyazı).
        private static void Grade()
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(OfficeVolumeProfiles.BasePath);
            if (profile == null) return;
            if (profile.TryGet(out ColorAdjustments color))
            {
                color.colorFilter.Override(new Color(0.96f, 0.99f, 1f));
                color.saturation.Override(-12f);
                color.postExposure.Override(0f);
            }
            if (profile.TryGet(out LiftGammaGain lgg))
            {
                lgg.lift.Override(new Vector4(0.99f, 1f, 1.01f, 0f));
                lgg.gain.Override(new Vector4(1f, 1.01f, 1.02f, 0.05f));
            }
            if (profile.TryGet(out FilmGrain grain)) grain.intensity.Override(0.08f);
            EditorUtility.SetDirty(profile);
        }

        public static void Scene(Transform sceneRoot, Transform officeRoot)
        {
            Sharpen(sceneRoot);
            Light elevator = officeRoot.Find("Lights/GB_Light_Elevator")?.GetComponent<Light>();
            if (elevator != null)
            {
                elevator.color = ElevatorLight;
                elevator.intensity = ElevatorIntensity;
            }
            Transform zones = officeRoot.Find("Lighting/FogZones");
            Zone(zones?.Find("Fog_Elevator"), ElevatorAmbient);
            Zone(zones?.Find("Fog_Room"), RoomAmbient);
            RenderSettings.fogColor = Fog;
            RenderSettings.ambientLight = RoomAmbient;
            var sh = new SphericalHarmonicsL2();
            sh.AddAmbientLight(RoomAmbient);
            RenderSettings.ambientProbe = sh;
            AlignExcel(sceneRoot, officeRoot);
        }

        private static void Zone(Transform t, Color ambient)
        {
            AmbientZone zone = t != null ? t.GetComponent<AmbientZone>() : null;
            if (zone == null) return;
            var so = new SerializedObject(zone);
            so.FindProperty("ambient").colorValue = ambient;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // Excel ekranı oyuncu monitörünün camına oturur (tüplü monitörün ön yüzü -Z'de, camı kasanın üst %60'ında).
        private static void AlignExcel(Transform sceneRoot, Transform officeRoot)
        {
            Transform crt = officeRoot.Find($"ENV_Office/Props/Monitor/{Act1PackDressing.PackVisual}");
            Transform excel = sceneRoot.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "GB_ExcelScreen");
            if (crt == null || excel == null)
            {
                Debug.LogWarning("[Jam] Oyuncu monitörü ya da GB_ExcelScreen bulunamadı; Excel ekranı hizalanmadı.");
                return;
            }
            Bounds b = crt.GetComponentInChildren<Renderer>().bounds;
            excel.position = new Vector3(b.center.x, b.min.y + b.size.y * 0.56f, b.min.z - 0.004f);
            excel.rotation = Quaternion.identity;
            excel.localScale = new Vector3(b.size.x * 0.66f, b.size.y * 0.58f, 0.01f);
        }
    }
}
