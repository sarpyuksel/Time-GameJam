using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Jam.Shell
{
    /// <summary>
    /// Tam ekran VHS geçişi (B-03, Canvas Sort Order 200): karlı gürültü + ekranda kayan tracking bandı + köşede OSD yazısı.
    /// Tüm API'ler Tween döndürür; çağıran WaitForCompletion ile bekler. Pause'tan etkilenmez (SetUpdate true).
    /// </summary>
    public sealed class VhsTransition : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RawImage noise;
        [SerializeField] private RectTransform trackingBar;
        [SerializeField] private TMP_Text osdLabel;
        [Tooltip("Kaset takılırken köşe yazısı (ör. \"PLAY >\").")]
        [SerializeField] private string insertLabel = "";
        [Tooltip("Geri sararken köşe yazısı (ör. \"<< REW\").")]
        [SerializeField] private string rewindLabel = "";
        [SerializeField] private AudioCueSO insertSfx;
        [SerializeField] private AudioCueSO rewindSfx;
        [SerializeField] private AudioCueSO revealSfx;
        [SerializeField] private AudioCueEventSO playSfx;
        [SerializeField] private float insertDuration = 0.6f;
        [SerializeField] private float revealDuration = 0.4f;
        [Range(0f, 1f)] [SerializeField] private float glitchAlpha = 0.35f;

        private Texture2D noiseTexture;
        private Sequence current;
        private bool covered;

        public bool IsCovered => covered;

        private void Awake()
        {
            if (group == null) Debug.LogError($"{name}: group atanmamış", this);
            if (noise == null) Debug.LogError($"{name}: noise atanmamış", this);

            noiseTexture = new Texture2D(160, 90, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat,
                name = "VhsNoise"
            };
            var pixels = new Color32[160 * 90];
            for (int i = 0; i < pixels.Length; i++)
            {
                byte v = (byte)Random.Range(40, 230);
                pixels[i] = new Color32(v, v, v, 255);
            }
            noiseTexture.SetPixels32(pixels);
            noiseTexture.Apply();
            if (noise != null) noise.texture = noiseTexture;

            group.alpha = 0f;
            group.blocksRaycasts = false;
            if (osdLabel != null) osdLabel.text = string.Empty;
        }

        private void OnDestroy()
        {
            current?.Kill();
            if (noiseTexture != null) Destroy(noiseTexture);
        }

        private void Update()
        {
            if (noise != null && group.alpha > 0.001f) noise.uvRect = new Rect(Random.value, Random.value, 1f, 1f);
        }

        /// <summary>Kaset takılır: ekran karlanır, bant aşağı kayar.</summary>
        public Tween PlayInsert() => Cover(insertLabel, insertSfx, -1f);

        /// <summary>Geri sarma: ekran karlanır, bant yukarı kayar.</summary>
        public Tween PlayRewind() => Cover(rewindLabel, rewindSfx, 1f);

        /// <summary>Ekran açılır.</summary>
        public Tween PlayReveal()
        {
            Restart();
            Sfx(revealSfx);
            current.Append(group.DOFade(0f, revealDuration)).OnComplete(() =>
            {
                covered = false;
                group.blocksRaycasts = false;
                if (osdLabel != null) osdLabel.text = string.Empty;
            });
            return current;
        }

        /// <summary>Kısa bozulma (zaman yeteneği hissi). Ekran zaten kapalıysa (geçiş sürüyor) bir şey yapmaz.</summary>
        public Tween PlayGlitch(float duration)
        {
            if (covered) return null;
            Restart();
            current.Append(group.DOFade(glitchAlpha, duration * 0.4f)).Append(group.DOFade(0f, duration * 0.6f));
            return current;
        }

        private Tween Cover(string label, AudioCueSO sfx, float direction)
        {
            Restart();
            covered = true;
            group.blocksRaycasts = true;
            if (osdLabel != null) osdLabel.text = label;
            Sfx(sfx);

            current.Join(group.DOFade(1f, insertDuration * 0.5f));
            if (trackingBar != null)
            {
                float half = ((RectTransform)transform).rect.height * 0.5f + trackingBar.rect.height;
                trackingBar.anchoredPosition = new Vector2(0f, -direction * half);
                current.Join(trackingBar.DOAnchorPosY(direction * half, insertDuration).SetEase(Ease.Linear));
            }
            return current;
        }

        private void Restart()
        {
            current?.Kill();
            current = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        }

        private void Sfx(AudioCueSO cue)
        {
            if (cue != null && playSfx != null) playSfx.Raise(cue);
        }
    }
}
