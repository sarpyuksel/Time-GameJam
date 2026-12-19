using System;
using Jam.Core.Events;
using UnityEngine;
using UnityEngine.UI;

namespace Jam.Shell
{
    /// <summary>
    /// Müzik / Efekt ses ayarı (B-07). Slider 0..1: PlayerPrefs'e kaydedilir ve EVT_Music/SfxVolumeChanged ile anında
    /// AudioManager'a gider (mikser varsa dB = log10(v) * 20 orada uygulanır). Açılışta (Start) kayıtlı değer yayınlanır.
    /// Ana menüde ve Pause menüsünde aynı panel kullanılır; Esc'i paneli açan menü yönetir (Close).
    /// </summary>
    public sealed class AudioSettingsPanel : MonoBehaviour
    {
        [SerializeField] private Slider music;
        [SerializeField] private Slider sfx;
        [SerializeField] private Button backButton;
        [SerializeField] private FloatEventSO musicVolumeChanged;
        [SerializeField] private FloatEventSO sfxVolumeChanged;

        public event Action Closed;
        public bool IsOpen => gameObject.activeSelf;

        private void Awake()
        {
            if (music == null || sfx == null) Debug.LogError($"{name}: slider atanmamış", this);
            if (musicVolumeChanged == null || sfxVolumeChanged == null) Debug.LogError($"{name}: ses kanalı atanmamış", this);
            if (music != null) music.onValueChanged.AddListener(OnMusic);
            if (sfx != null) sfx.onValueChanged.AddListener(OnSfx);
            if (backButton != null) backButton.onClick.AddListener(Close);
        }

        private void Start()
        {
            Sync();
            if (musicVolumeChanged != null) musicVolumeChanged.Raise(AudioVolume.Music);
            if (sfxVolumeChanged != null) sfxVolumeChanged.Raise(AudioVolume.Sfx);
        }

        public void Open()
        {
            gameObject.SetActive(true);
            Sync();
            if (music != null) music.Select();
        }

        public void Close()
        {
            if (!IsOpen) return;
            gameObject.SetActive(false);
            Closed?.Invoke();
        }

        private void Sync()
        {
            if (music != null) music.SetValueWithoutNotify(AudioVolume.Music);
            if (sfx != null) sfx.SetValueWithoutNotify(AudioVolume.Sfx);
        }

        private void OnMusic(float v)
        {
            AudioVolume.Music = v;
            if (musicVolumeChanged != null) musicVolumeChanged.Raise(v);
        }

        private void OnSfx(float v)
        {
            AudioVolume.Sfx = v;
            if (sfxVolumeChanged != null) sfxVolumeChanged.Raise(v);
        }
    }
}
