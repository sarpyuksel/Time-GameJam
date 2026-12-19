using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;
using UnityEngine.Events;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Çağa göre dayanıklı kazılabilir duvar (Antik: 3, Yıkık: 1 vuruş).
    /// İlerleme çağlar arası korunur. Fosil saklayan duvar görsel olarak aynıdır.
    /// </summary>
    public sealed class DiggableWall : MonoBehaviour, IDiggable
    {
        [SerializeField] private BoolEventSO eraChanged;
        [SerializeField] private EraVariant eraSource;
        [SerializeField] private bool startAncient = true;
        [SerializeField] private int hitsAncient = 3;
        [SerializeField] private int hitsRuined = 1;
        [SerializeField] private Collider2D body;
        [SerializeField] private Transform visual;
        [SerializeField] private SpriteRenderer visualRenderer;
        [SerializeField] private Sprite[] damageSprites;
        [SerializeField] private FossilPickup hiddenFossil;
        [SerializeField] private AudioCueSO hitSfx;
        [SerializeField] private AudioCueSO fossilHitSfx;
        [SerializeField] private AudioCueSO breakSfx;
        [SerializeField] private AudioCueEventSO playSfx;
        [SerializeField] private ParticleSystem debris;
        [SerializeField] private ParticleSystem fossilGlint;
        [SerializeField] private float hitPunchStrength = 0.12f;
        [SerializeField] private float hitPunchDuration = 0.14f;
        [SerializeField] private float damageDarkenMax = 0.35f;
        [SerializeField] private UnityEvent onBroken;

        private bool isAncient;
        private float progress;
        private Sprite initialSprite;
        private Color initialColor = Color.white;
        private Vector3 initialVisualPos;

        public bool IsBroken { get; private set; }

        private void Awake()
        {
            if (eraChanged == null) Debug.LogError($"{name}: eraChanged atanmamış", this);
            if (body == null) Debug.LogError($"{name}: body atanmamış", this);
            if (visual == null) Debug.LogError($"{name}: visual atanmamış", this);
            if (playSfx == null) Debug.LogError($"{name}: playSfx atanmamış", this);

            if (visualRenderer == null && visual != null) visualRenderer = visual.GetComponent<SpriteRenderer>();
            if (visualRenderer != null) { initialSprite = visualRenderer.sprite; initialColor = visualRenderer.color; }
            if (visual != null) initialVisualPos = visual.localPosition;
            isAncient = startAncient;
        }

        private void OnEnable()
        {
            if (eraSource != null) isAncient = eraSource.IsAncient;
            if (eraChanged != null) eraChanged.Raised += OnEraChanged;
        }

        private void OnDisable()
        {
            if (eraChanged != null) eraChanged.Raised -= OnEraChanged;
            if (visual != null) { visual.DOKill(); visual.localPosition = initialVisualPos; }
        }

        public bool Dig(Vector2 hitPoint, float power)
        {
            if (IsBroken || power <= 0f) return false;
            int hitsRequired = Mathf.Max(1, isAncient ? hitsAncient : hitsRuined);
            progress += power / hitsRequired;
            if (progress >= 0.999f) { BreakWall(); return true; }

            ApplyDamageFeedback(hitPoint);
            return true;
        }

        public void ResetWall()
        {
            if (hiddenFossil != null && hiddenFossil.IsCollected) return;
            progress = 0f;
            IsBroken = false;
            if (body != null) body.enabled = true;
            if (visual != null) { visual.DOKill(); visual.localPosition = initialVisualPos; visual.gameObject.SetActive(true); }
            if (visualRenderer != null) { visualRenderer.sprite = initialSprite; visualRenderer.color = initialColor; }
        }

        private void OnEraChanged(bool ancient) => isAncient = ancient;

        private void BreakWall()
        {
            IsBroken = true;
            if (body != null) body.enabled = false;
            if (visual != null) { visual.DOKill(); visual.gameObject.SetActive(false); }
            if (debris != null) debris.Play();
            if (breakSfx != null && playSfx != null) playSfx.Raise(breakSfx);
            if (hiddenFossil != null && !hiddenFossil.IsCollected) hiddenFossil.Reveal();
            onBroken?.Invoke();
        }

        private void ApplyDamageFeedback(Vector2 hitPoint)
        {
            if (visualRenderer != null)
            {
                if (damageSprites != null && damageSprites.Length > 0)
                {
                    int idx = Mathf.Clamp(Mathf.FloorToInt(progress * damageSprites.Length), 0, damageSprites.Length - 1);
                    if (damageSprites[idx] != null) visualRenderer.sprite = damageSprites[idx];
                }
                else
                {
                    float f = 1f - Mathf.Clamp01(progress) * damageDarkenMax;
                    visualRenderer.color = new Color(initialColor.r * f, initialColor.g * f, initialColor.b * f, initialColor.a);
                }
            }

            if (visual != null)
            {
                visual.DOKill();
                visual.localPosition = initialVisualPos;
                visual.DOPunchPosition(Vector3.right * hitPunchStrength, hitPunchDuration).SetLink(visual.gameObject);
            }

            bool hasFossil = hiddenFossil != null && !hiddenFossil.IsCollected;
            AudioCueSO cue = hasFossil && fossilHitSfx != null ? fossilHitSfx : hitSfx;
            if (cue != null && playSfx != null) playSfx.Raise(cue);

            if (hasFossil && fossilGlint != null)
            {
                Vector3 gp = fossilGlint.transform.position;
                fossilGlint.transform.position = new Vector3(hitPoint.x, hitPoint.y, gp.z);
                fossilGlint.Play();
            }
        }
    }
}
