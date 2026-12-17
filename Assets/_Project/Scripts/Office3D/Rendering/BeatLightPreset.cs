using System;
using DG.Tweening;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;
using UnityEngine.Rendering;

namespace Jam.Office3D.Rendering
{
    /// <summary>
    /// Beat'e göre ofis ışıklarının rengini/şiddetini ve sıcak Volume'un ağırlığını DOTween ile geçirir (soğuk → sıcak).
    /// Her basamak "bu beat'ten itibaren" geçerlidir; o anki beat'e uyan en son basamak seçilir.
    /// OnEnable'da mevcut beat anında uygulanır, sonraki değişimler tween'lenir.
    /// </summary>
    public sealed class BeatLightPreset : MonoBehaviour
    {
        [Serializable]
        private struct Step
        {
            public StoryBeat fromBeat;
            public Color color;
            public float intensityScale;
            [Range(0f, 1f)] public float warmWeight;
        }

        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private StoryBeatEventSO beatChanged;
        [SerializeField] private Light[] lights;
        [SerializeField] private Volume warmVolume;
        [SerializeField] private float tweenDuration = 2.5f;
        [SerializeField] private Step[] steps;

        private float[] baseIntensities;
        private Sequence running;

        private void Awake()
        {
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (beatChanged == null) Debug.LogError($"{name}: beatChanged atanmamış", this);
            if (lights == null || lights.Length == 0) Debug.LogError($"{name}: lights boş", this);
            if (steps == null || steps.Length == 0) Debug.LogError($"{name}: steps boş", this);

            lights ??= Array.Empty<Light>();
            baseIntensities = new float[lights.Length];
            for (int i = 0; i < lights.Length; i++) baseIntensities[i] = lights[i] != null ? lights[i].intensity : 0f;
        }

        private void OnEnable()
        {
            if (beatChanged != null) beatChanged.Raised += OnBeatChanged;
            if (timeline != null) Apply(timeline.CurrentBeat, 0f);
        }

        private void OnDisable()
        {
            if (beatChanged != null) beatChanged.Raised -= OnBeatChanged;
            running?.Kill();
            running = null;
        }

        private void OnBeatChanged(StoryBeat beat) => Apply(beat, tweenDuration);

        private void Apply(StoryBeat beat, float duration)
        {
            if (!TryPick(beat, out Step step)) return;

            running?.Kill();
            running = DOTween.Sequence().SetLink(gameObject);
            for (int i = 0; i < lights.Length; i++)
            {
                Light light = lights[i];
                if (light == null) continue;
                running.Join(light.DOColor(step.color, duration));
                running.Join(light.DOIntensity(baseIntensities[i] * step.intensityScale, duration));
            }
            if (warmVolume != null)
            {
                running.Join(DOTween.To(() => warmVolume.weight, w => warmVolume.weight = w, step.warmWeight, duration));
            }
        }

        private bool TryPick(StoryBeat beat, out Step picked)
        {
            picked = default;
            bool found = false;
            if (steps == null) return false;
            foreach (Step step in steps)
            {
                if (step.fromBeat > beat) continue;
                if (found && step.fromBeat < picked.fromBeat) continue;
                picked = step;
                found = true;
            }
            return found;
        }
    }
}
