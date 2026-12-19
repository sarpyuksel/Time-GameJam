using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;
using UnityEngine.Audio;

namespace Jam.Shell
{
    /// <summary>
    /// Konumsuz ses yöneticisi (B-03). EVT_PlayMusic: iki kaynakla crossfade (null = müziği kıs; aynı cue çalıyorsa dokunma).
    /// EVT_PlaySfx: round-robin kaynak havuzu. EVT_TimeWarp: müzik/SFX pitch'i yumuşakça kayar. Diyalogda müzik kısılır (sayaçlı).
    /// EVT_Music/SfxVolumeChanged (B-07 ayar paneli): kullanıcı ses düzeyi; açılışta PlayerPrefs'ten okunur.
    /// Mikser ve exposed parametreleri varsa onları kullanır; yoksa aynı etkiyi doğrudan AudioSource'lara uygular.
    /// </summary>
    public sealed class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioMixerGroup musicGroup, sfxGroup;
        [SerializeField] private AudioCueEventSO playSfx, playMusic;
        [SerializeField] private FloatEventSO timeWarp, musicVolume, sfxVolume;
        [SerializeField] private StringEventSO dialogueRequested, dialogueFinished;
        [SerializeField] private int sfxVoices = 8;
        [SerializeField] private float musicCrossfade = 1f, warpTweenDuration = 0.35f, duckDb = -8f;
        [Tooltip("Mikserde exposed parametre adları. Yoksa etki doğrudan AudioSource'lara uygulanır.")] [SerializeField] private string musicPitchParam = "MusicPitch", sfxPitchParam = "SfxPitch", musicVolumeParam = "MusicVolume", sfxVolumeParam = "SfxVolume";

        private readonly AudioSource[] music = new AudioSource[2];
        private readonly float[] musicBase = new float[2], musicFade = new float[2];
        private AudioSource[] sfx;
        private int activeMusic, nextSfx, dialogueCount;
        private AudioCueSO currentMusic;
        private float pitch = 1f, duck, musicUser = 1f, sfxUser = 1f; // duck: dB, 0 = kısık değil
        private Sequence crossfade;
        private Tween warpTween, duckTween;

        private void Awake()
        {
            for (int i = 0; i < 2; i++) music[i] = AudioVolume.CreateSource(transform, $"Music_{i}", musicGroup, true);
            sfx = new AudioSource[Mathf.Max(1, sfxVoices)];
            for (int i = 0; i < sfx.Length; i++) sfx[i] = AudioVolume.CreateSource(transform, $"Sfx_{i}", sfxGroup, false);
            musicUser = AudioVolume.Music;
            sfxUser = AudioVolume.Sfx;
        }

        private void Start() { RefreshMusic(); OnSfxVolume(sfxUser); } // mikser parametreleri Awake'te kurulamaz

        private void OnEnable()
        {
            if (playSfx != null) playSfx.Raised += OnPlaySfx;
            if (playMusic != null) playMusic.Raised += OnPlayMusic;
            if (timeWarp != null) timeWarp.Raised += OnTimeWarp;
            if (dialogueRequested != null) dialogueRequested.Raised += OnDialogueStarted;
            if (dialogueFinished != null) dialogueFinished.Raised += OnDialogueFinished;
            if (musicVolume != null) musicVolume.Raised += OnMusicVolume;
            if (sfxVolume != null) sfxVolume.Raised += OnSfxVolume;
        }

        private void OnDisable()
        {
            if (playSfx != null) playSfx.Raised -= OnPlaySfx;
            if (playMusic != null) playMusic.Raised -= OnPlayMusic;
            if (timeWarp != null) timeWarp.Raised -= OnTimeWarp;
            if (dialogueRequested != null) dialogueRequested.Raised -= OnDialogueStarted;
            if (dialogueFinished != null) dialogueFinished.Raised -= OnDialogueFinished;
            if (musicVolume != null) musicVolume.Raised -= OnMusicVolume;
            if (sfxVolume != null) sfxVolume.Raised -= OnSfxVolume;
            crossfade?.Kill();
            warpTween?.Kill();
            duckTween?.Kill();
        }

        private void OnPlaySfx(AudioCueSO cue)
        {
            AudioClip clip = cue != null ? cue.PickClip() : null;
            if (clip == null) return;
            AudioSource source = sfx[nextSfx];
            nextSfx = (nextSfx + 1) % sfx.Length;
            source.outputAudioMixerGroup = cue.Output != null ? cue.Output : sfxGroup;
            source.pitch = cue.PickPitch() * (UsesMixer(sfxPitchParam) ? 1f : pitch);
            source.PlayOneShot(clip, cue.Volume * (UsesMixer(sfxVolumeParam) ? 1f : sfxUser));
        }

        private void OnPlayMusic(AudioCueSO cue)
        {
            if (cue == currentMusic) return;
            currentMusic = cue;
            AudioClip clip = cue != null ? cue.PickClip() : null;
            int to = clip != null ? 1 - activeMusic : -1; // -1: yalnız kıs

            crossfade?.Kill();
            crossfade = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
            if (to >= 0)
            {
                AudioSource source = music[to];
                source.clip = clip;
                source.loop = true; // müzik her zaman döngü
                source.outputAudioMixerGroup = cue.Output != null ? cue.Output : musicGroup;
                musicBase[to] = cue.Volume;
                musicFade[to] = 0f;
                source.Play();
                activeMusic = to;
            }
            for (int i = 0; i < 2; i++) crossfade.Join(FadeMusic(i, i == to ? 1f : 0f));
            crossfade.OnComplete(() => { for (int i = 0; i < 2; i++) if (musicFade[i] <= 0f) music[i].Stop(); });
        }

        private Tween FadeMusic(int index, float target) =>
            DOTween.To(() => musicFade[index], v => { musicFade[index] = v; RefreshMusic(); }, target, musicCrossfade);

        private void OnTimeWarp(float target)
        {
            warpTween?.Kill();
            warpTween = DOTween.To(() => pitch, v => { pitch = v; ApplyPitch(); }, target, warpTweenDuration).SetUpdate(true).SetLink(gameObject);
        }

        private void OnMusicVolume(float v) { musicUser = Mathf.Clamp01(v); RefreshMusic(); }

        private void OnSfxVolume(float v)
        {
            sfxUser = Mathf.Clamp01(v);
            if (UsesMixer(sfxVolumeParam)) mixer.SetFloat(sfxVolumeParam, AudioVolume.ToDb(sfxUser));
        }

        private void OnDialogueStarted(string id) { dialogueCount++; Duck(); }

        private void OnDialogueFinished(string id) { dialogueCount = Mathf.Max(0, dialogueCount - 1); Duck(); }

        private void Duck()
        {
            float target = dialogueCount > 0 ? duckDb : 0f;
            duckTween?.Kill();
            duckTween = DOTween.To(() => duck, v => { duck = v; RefreshMusic(); }, target, 0.3f).SetUpdate(true).SetLink(gameObject);
        }

        private void ApplyPitch()
        {
            if (!UsesMixer(musicPitchParam) || !mixer.SetFloat(musicPitchParam, pitch))
                foreach (AudioSource source in music) source.pitch = pitch;
            if (UsesMixer(sfxPitchParam)) mixer.SetFloat(sfxPitchParam, pitch);
        }

        private void RefreshMusic()
        {
            bool viaMixer = UsesMixer(musicVolumeParam) && mixer.SetFloat(musicVolumeParam, AudioVolume.ToDb(musicUser) + duck);
            float gain = viaMixer ? 1f : musicUser * Mathf.Pow(10f, duck / 20f);
            for (int i = 0; i < 2; i++) music[i].volume = musicBase[i] * musicFade[i] * gain;
        }

        private bool UsesMixer(string param) => mixer != null && !string.IsNullOrEmpty(param) && mixer.GetFloat(param, out _);
    }
}
