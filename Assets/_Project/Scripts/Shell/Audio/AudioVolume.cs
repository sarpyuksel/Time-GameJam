using UnityEngine;
using UnityEngine.Audio;

namespace Jam.Shell
{
    /// <summary>
    /// Ses ayarlarının ortak yardımcıları (B-07): PlayerPrefs anahtarları, 0..1 → dB dönüşümü ve AudioManager'ın kaynak üretimi.
    /// Ayar paneli değeri kaydeder + EVT_Music/SfxVolumeChanged yayınlar; AudioManager açılışta buradan okur.
    /// </summary>
    internal static class AudioVolume
    {
        private const string MusicKey = "jam.volume.music", SfxKey = "jam.volume.sfx";

        public static float Music { get => PlayerPrefs.GetFloat(MusicKey, 1f); set => Save(MusicKey, value); }
        public static float Sfx { get => PlayerPrefs.GetFloat(SfxKey, 1f); set => Save(SfxKey, value); }

        public static float ToDb(float linear) => Mathf.Log10(Mathf.Max(linear, 0.0001f)) * 20f;

        public static AudioSource CreateSource(Transform parent, string name, AudioMixerGroup group, bool loop)
        {
            var source = new GameObject(name).AddComponent<AudioSource>();
            source.transform.SetParent(parent, false);
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            source.outputAudioMixerGroup = group;
            return source;
        }

        private static void Save(string key, float value)
        {
            PlayerPrefs.SetFloat(key, Mathf.Clamp01(value));
            PlayerPrefs.Save();
        }
    }
}
