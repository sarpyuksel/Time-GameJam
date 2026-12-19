using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using Unity.Cinemachine;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Tek atımlık "his" efekti: verilen noktada parçacık patlatır, istenirse genişleyip sönen bir halka ve
    /// ekran sarsıntısı ekler, ses çalar. Sahnede paylaşılır (bir Toz, bir Kafaya-basma vb.); çağıran yalnız Play(konum) der.
    /// Parçacık sistemi World uzayında ve Play On Awake kapalı olmalı.
    /// </summary>
    public sealed class FxBurst : MonoBehaviour
    {
        [SerializeField] private ParticleSystem particles;
        [SerializeField] private int count = 12;
        [Tooltip("Opsiyonel: konumda genişleyip sönen halka (daire sprite).")]
        [SerializeField] private SpriteRenderer ring;
        [SerializeField] private float ringScale = 2.5f;
        [SerializeField] private float ringDuration = 0.3f;
        [Tooltip("Opsiyonel ekran sarsıntısı (odadaki CinemachineImpulseListener duyar).")]
        [SerializeField] private CinemachineImpulseSource impulse;
        [SerializeField] private float shakeForce = 0.3f;
        [SerializeField] private AudioCueSO sfx;
        [SerializeField] private AudioCueEventSO playSfx;

        private Sequence ringTween;
        private Color ringColor = Color.white;

        private void Awake()
        {
            if (particles == null) Debug.LogError($"{name}: particles atanmamış", this);
            if (ring != null) { ringColor = ring.color; ring.enabled = false; }
        }

        private void OnDisable() => ringTween?.Kill();

        public void Play() => Play(transform.position);

        public void Play(Vector3 position)
        {
            if (particles != null)
            {
                var emit = new ParticleSystem.EmitParams { position = position, applyShapeToPosition = true };
                particles.Emit(emit, count);
            }
            if (ring != null) PulseRing(position);
            if (impulse != null && shakeForce > 0f) impulse.GenerateImpulseWithForce(shakeForce);
            if (sfx != null && playSfx != null) playSfx.Raise(sfx);
        }

        private void PulseRing(Vector3 position)
        {
            ringTween?.Kill();
            Transform t = ring.transform;
            t.position = position;
            t.localScale = Vector3.one * 0.3f;
            ring.color = ringColor;
            ring.enabled = true;
            ringTween = DOTween.Sequence()
                .Join(t.DOScale(ringScale, ringDuration).SetEase(Ease.OutCubic))
                .Join(ring.DOFade(0f, ringDuration))
                .OnComplete(() => ring.enabled = false)
                .SetLink(gameObject);
        }
    }
}
