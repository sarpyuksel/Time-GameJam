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
    /// Mikser ve exposed parametreleri varsa onları kullanır; yoksa aynı etkiyi doğrudan AudioSource'lara uygular.
    /// </summary>
    public sealed class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioMixerGroup musicGroup;
        [SerializeField] private AudioMixerGroup sfxGroup;
        [SerializeField] private AudioCueEventSO playSfx;
        [SerializeField] private AudioCueEventSO playMusic;
        [SerializeField] private FloatEventSO timeWarp;
        [SerializeField] private StringEventSO dialogueRequested;
        [SerializeField] private StringEventSO dialogueFinished;
        [SerializeField] private int sfxVoices = 8;
        [SerializeField] private float musicCrossfade = 1f;
        [SerializeField] private float warpTweenDuration = 0.35f;
        [SerializeField] private float duckDb = -8f;
        [Tooltip("Mikserde exposed parametre adları. Yoksa etki doğrudan AudioSource'lara uygulanır.")]
        [SerializeField] private string musicPitchParam = "MusicPitch", sfxPitchParam = "SfxPitch", musicVolumeParam = "MusicVolume";

        private readonly AudioSource[] music = new AudioSource[2];
        private readonly float[] musicBase = new float[2], musicFade = new float[2];
        private AudioSource[] sfx;
        private int activeMusic, nextSfx, dialogueCount;
        private AudioCueSO currentMusic;
        private float pitch = 1f, duck; // duck: dB, 0 = kısık değil
        private Sequence crossfade;
        private Tween warpTween, duckTween;

        private void Awake()
        {
            for (int i = 0; i < 2; i++) music[i] = CreateSource($"Music_{i}", musicGroup, true);
            sfx = new AudioSource[Mathf.Max(1, sfxVoices)];
            for (int i = 0; i < sfx.Length; i++) sfx[i] = CreateSource($"Sfx_{i}", sfxGroup, false);
        }

        private void OnEnable()
        {
            if (playSfx != null) playSfx.Raised += OnPlaySfx;
            if (playMusic != null) playMusic.Raised += OnPlayMusic;
            if (timeWarp != null) timeWarp.Raised += OnTimeWarp;
            if (dialogueRequested != null) dialogueRequested.Raised += OnDialogueStarted;
            if (dialogueFinished != null) dialogueFinished.Raised += OnDialogueFinished;
        }

        private void OnDisable()
        {
            if (playSfx != null) playSfx.Raised -= OnPlaySfx;
            if (playMusic != null) playMusic.Raised -= OnPlayMusic;
            if (timeWarp != null) timeWarp.Raised -= OnTimeWarp;
            if (dialogueRequested != null) dialogueRequested.Raised -= OnDialogueStarted;
            if (dialogueFinished != null) dialogueFinished.Raised -= OnDialogueFinished;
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
            source.PlayOneShot(clip, cue.Volume);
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
            bool mixerDucks = UsesMixer(musicVolumeParam) && mixer.SetFloat(musicVolumeParam, duck);
            float duckGain = mixerDucks ? 1f : Mathf.Pow(10f, duck / 20f);
            for (int i = 0; i < 2; i++) music[i].volume = musicBase[i] * musicFade[i] * duckGain;
        }

        private bool UsesMixer(string param) => mixer != null && !string.IsNullOrEmpty(param) && mixer.GetFloat(param, out _);

        private AudioSource CreateSource(string sourceName, AudioMixerGroup group, bool loop)
        {
            var source = new GameObject(sourceName).AddComponent<AudioSource>();
            source.transform.SetParent(transform, false);
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            source.outputAudioMixerGroup = group;
            return source;
        }
    }
}
