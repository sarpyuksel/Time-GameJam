using Jam.Editor.Setup;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Ofis post-processing profilleri (Settings/Rendering): VP_OfficeBase (soğuk, hafif soluk, vinyet) ve
    /// VP_OfficeWarm (sıcak renk filtresi, daha güçlü bloom). Warm'un ağırlığını BeatLightPreset 0 → 1 sürer.
    /// Var olan profile dokunmaz: ince ayar Inspector'dan yapılır.
    /// </summary>
    internal static class OfficeVolumeProfiles
    {
        public const string BasePath = JamSetupPaths.Root + "/Settings/Rendering/VP_OfficeBase.asset";
        public const string WarmPath = JamSetupPaths.Root + "/Settings/Rendering/VP_OfficeWarm.asset";

        public static void Ensure()
        {
            if (AssetDatabase.LoadAssetAtPath<VolumeProfile>(BasePath) == null)
            {
                VolumeProfile profile = Create(BasePath);
                var color = Add<ColorAdjustments>(profile);
                color.saturation.Override(-25f);
                color.colorFilter.Override(new Color(0.88f, 0.94f, 1f));
                var bloom = Add<Bloom>(profile);
                bloom.intensity.Override(0.3f);
                bloom.threshold.Override(1f);
                var vignette = Add<Vignette>(profile);
                vignette.intensity.Override(0.3f);
            }
            if (AssetDatabase.LoadAssetAtPath<VolumeProfile>(WarmPath) == null)
            {
                VolumeProfile profile = Create(WarmPath);
                var color = Add<ColorAdjustments>(profile);
                color.saturation.Override(20f);
                color.colorFilter.Override(new Color(1f, 0.88f, 0.72f));
                color.postExposure.Override(0.2f);
                var bloom = Add<Bloom>(profile);
                bloom.intensity.Override(0.8f);
                bloom.threshold.Override(0.9f);
            }
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// Ofis sanat geçişi (ART_DIRECTION §3.3, Jam > Setup > 14): Bloom 0.9/0.7, soğuk Lift, Vignette 0.3, hafif Film Grain
        /// ve çok hafif Chromatic Aberration; sıcak profilde kehribar Gain. Her çalıştırmada bu değerleri yeniden yazar.
        /// </summary>
        public static void ApplyArtPass()
        {
            Ensure();
            var baseProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(BasePath);
            var bloom = Get<Bloom>(baseProfile);
            bloom.threshold.Override(0.9f);
            bloom.scatter.Override(0.7f);
            bloom.intensity.Override(0.6f);
            var lgg = Get<LiftGammaGain>(baseProfile);
            lgg.lift.Override(new Vector4(0.94f, 0.98f, 1.08f, -0.03f));
            lgg.gain.Override(new Vector4(0.96f, 1f, 1.06f, 0f));
            Get<Vignette>(baseProfile).intensity.Override(0.3f);
            var grain = Get<FilmGrain>(baseProfile);
            grain.type.Override(FilmGrainLookup.Thin1);
            grain.intensity.Override(0.25f);
            grain.response.Override(0.8f);
            Get<ChromaticAberration>(baseProfile).intensity.Override(0.06f);

            var warmProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(WarmPath);
            var warmLgg = Get<LiftGammaGain>(warmProfile);
            warmLgg.lift.Override(new Vector4(1.04f, 1f, 0.94f, 0.02f));
            warmLgg.gain.Override(new Vector4(1.14f, 1.02f, 0.84f, 0.05f));
            Get<Bloom>(warmProfile).scatter.Override(0.7f);

            EditorUtility.SetDirty(baseProfile);
            EditorUtility.SetDirty(warmProfile);
            AssetDatabase.SaveAssets();
        }

        private static T Get<T>(VolumeProfile profile) where T : VolumeComponent =>
            profile.TryGet(out T existing) ? existing : Add<T>(profile);

        private static VolumeProfile Create(string path)
        {
            JamSetupUtil.EnsureFolder(System.IO.Path.GetDirectoryName(path)?.Replace('\\', '/'));
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
            JamSetupUtil.Log($"Oluşturuldu: {path}");
            return profile;
        }

        private static T Add<T>(VolumeProfile profile) where T : VolumeComponent
        {
            T component = profile.Add<T>(true);
            component.name = typeof(T).Name;
            component.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            AssetDatabase.AddObjectToAsset(component, profile);
            EditorUtility.SetDirty(profile);
            return component;
        }
    }
}
