using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Dondurulabilir dünya objesi (B-04). Freeze: hızlar saklanır, Kinematic + hız 0 + layer Ground2D (basamak olur), mavi parıltı.
    /// Unfreeze: Dynamic, eski layer, saklanan hızlar geri (kaldığı yerden devam).
    /// EVT_TimeFreezeToggled(false) gelince donmuşsa çözülür. Dondurmayı TimeFreezeAbility doğrudan Freeze() ile yapar.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class Freezable : MonoBehaviour
    {
        [SerializeField] private BoolEventSO timeFreezeToggled;
        [SerializeField] private SpriteRenderer visual;
        [SerializeField] private Color frozenTint = new Color(0.65f, 0.85f, 1f, 1f);
        [SerializeField] private Color frozenGlow = Color.white;
        [SerializeField] private float glowPeriod = 0.35f;
        [Tooltip("Donunca geçilecek layer (Ground2D = 7).")]
        [SerializeField] private int frozenLayer = 7;
        [Tooltip("Yalnız donukken açık olan collider'lar (K1: topun üstünde düz, geniş basamak). Layer'ları Ground2D olmalı.")]
        [SerializeField] private Collider2D[] frozenOnlyColliders;
        [Tooltip("Opsiyonel: donukken döngüde çalan saat tik sesi. AudioSource bu objede olmalı.")]
        [SerializeField] private AudioSource tickSource;
        [SerializeField] private AudioCueSO tickSfx;
        [Tooltip("Opsiyonel: donunca/çözülünce patlayan efekt (buz kıvılcımı + halka).")]
        [SerializeField] private FxBurst freezeFx;

        private Rigidbody2D body;
        private int originalLayer;
        private Color originalColor = Color.white;
        private Vector2 savedVelocity;
        private float savedAngularVelocity;
        private Tween glowTween;

        public bool IsFrozen { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            originalLayer = gameObject.layer;
            if (visual != null) originalColor = visual.color;
            if (timeFreezeToggled == null) Debug.LogError($"{name}: EVT_TimeFreezeToggled atanmamış", this);
            if (visual == null) Debug.LogError($"{name}: visual SpriteRenderer atanmamış", this);
            SetFrozenOnlyColliders(false);
        }

        private void OnEnable()
        {
            if (timeFreezeToggled != null) timeFreezeToggled.Raised += OnFreezeToggled;
        }

        private void OnDisable()
        {
            if (timeFreezeToggled != null) timeFreezeToggled.Raised -= OnFreezeToggled;
            glowTween?.Kill();
        }

        public void Freeze()
        {
            if (IsFrozen) return;

            savedVelocity = body.linearVelocity;
            savedAngularVelocity = body.angularVelocity;

            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            body.bodyType = RigidbodyType2D.Kinematic;
            gameObject.layer = frozenLayer;
            SetFrozenOnlyColliders(true);
            IsFrozen = true;

            if (visual != null)
            {
                glowTween?.Kill();
                visual.color = frozenTint;
                glowTween = visual.DOColor(frozenGlow, glowPeriod).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
            }
            PlayTick(true);
            if (freezeFx != null) freezeFx.Play(transform.position);
        }

        public void Unfreeze()
        {
            if (!IsFrozen) return;

            body.bodyType = RigidbodyType2D.Dynamic;
            gameObject.layer = originalLayer;
            SetFrozenOnlyColliders(false);
            body.linearVelocity = savedVelocity;
            body.angularVelocity = savedAngularVelocity;
            IsFrozen = false;

            glowTween?.Kill();
            if (visual != null) visual.color = originalColor;
            PlayTick(false);
            if (freezeFx != null) freezeFx.Play(transform.position);
        }

        private void SetFrozenOnlyColliders(bool on)
        {
            if (frozenOnlyColliders == null) return;
            for (int i = 0; i < frozenOnlyColliders.Length; i++)
                if (frozenOnlyColliders[i] != null) frozenOnlyColliders[i].enabled = on;
        }

        private void OnFreezeToggled(bool frozen)
        {
            if (!frozen) Unfreeze();
        }

        private void PlayTick(bool play)
        {
            if (tickSource == null) return;
            if (!play) { tickSource.Stop(); return; }
            if (tickSfx == null) return;

            AudioClip clip = tickSfx.PickClip();
            if (clip == null) return;
            tickSource.clip = clip;
            tickSource.loop = true;
            tickSource.volume = tickSfx.Volume;
            tickSource.pitch = tickSfx.PickPitch();
            tickSource.outputAudioMixerGroup = tickSfx.Output;
            tickSource.Play();
        }
    }
}
