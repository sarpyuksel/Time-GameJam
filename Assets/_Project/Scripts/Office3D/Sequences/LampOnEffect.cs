using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace Jam.Office3D.Sequences
{
    /// <summary>Masa lambası kendiliğinden yanar (hayalet desteği). Lambanın Inspector'daki şiddeti "yanık" değerdir.</summary>
    public sealed class LampOnEffect : BeatGatedEffect
    {
        [SerializeField] private Light lamp;
        [SerializeField] private AudioSource clickSound;
        [SerializeField] private float fadeSeconds = 1.5f;

        private float onIntensity;
        private Tween fade;

        protected override void Awake()
        {
            base.Awake();
            if (lamp == null) { Debug.LogError($"{name}: lamp atanmamış", this); return; }
            if (clickSound == null) Debug.LogError($"{name}: clickSound atanmamış", this);
            onIntensity = lamp.intensity;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            fade?.Kill();
        }

        public override IEnumerator Run()
        {
            if (lamp == null) yield break;
            fade?.Kill();
            lamp.intensity = 0f;
            lamp.enabled = true;
            if (clickSound != null) clickSound.Play();
            fade = DOTween.To(() => lamp.intensity, v => lamp.intensity = v, onIntensity, fadeSeconds).SetLink(lamp.gameObject);
            yield return fade.WaitForCompletion();
        }

        protected override void SetFinal(bool on)
        {
            if (lamp == null) return;
            fade?.Kill();
            lamp.intensity = onIntensity;
            lamp.enabled = on;
        }
    }
}
