using DG.Tweening;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Çağ değişiminde kamera arka plan rengini ve parallax katman tonlarını
    /// Antik (altın/yeşil) <-> Yıkık (soluk/ağarmış) arasında yumuşak geçirir.
    /// </summary>
    public sealed class EraAmbience : MonoBehaviour
    {
        [SerializeField] private BoolEventSO eraChanged;
        [SerializeField] private EraVariant eraSource;
        [SerializeField] private Camera targetCamera;
        [SerializeField] private Color ancientBgColor = new Color(0.87f, 0.71f, 0.42f, 1f);
        [SerializeField] private Color ruinedBgColor = new Color(0.47f, 0.49f, 0.48f, 1f);
        [SerializeField] private SpriteRenderer[] layerSprites;
        [SerializeField] private Color[] ancientLayerColors;
        [SerializeField] private Color[] ruinedLayerColors;
        [SerializeField] private float transitionSeconds = 0.35f;

        private Tween bgTween;

        private void Awake()
        {
            if (eraChanged == null) Debug.LogError($"{name}: eraChanged atanmamış", this);
            if (eraSource == null) Debug.LogError($"{name}: eraSource atanmamış", this);
            if (targetCamera == null) Debug.LogError($"{name}: targetCamera atanmamış", this);
        }

        private void OnEnable()
        {
            bool initialAncient = eraSource == null || eraSource.IsAncient;
            ApplyImmediate(initialAncient);
            if (eraChanged != null) eraChanged.Raised += OnEraChanged;
        }

        private void OnDisable()
        {
            if (eraChanged != null) eraChanged.Raised -= OnEraChanged;
            KillTweens();
        }

        private void OnEraChanged(bool ancient)
        {
            KillTweens();
            Color targetBg = ancient ? ancientBgColor : ruinedBgColor;
            if (targetCamera != null)
            {
                bgTween = DOVirtual
                    .Color(targetCamera.backgroundColor, targetBg, transitionSeconds, c => targetCamera.backgroundColor = c)
                    .SetLink(gameObject);
            }

            if (layerSprites == null) return;
            for (int i = 0; i < layerSprites.Length; i++)
            {
                SpriteRenderer sr = layerSprites[i];
                if (sr == null) continue;
                sr.DOColor(ResolveLayerColor(i, ancient), transitionSeconds).SetLink(sr.gameObject);
            }
        }

        private void ApplyImmediate(bool ancient)
        {
            KillTweens();
            if (targetCamera != null)
                targetCamera.backgroundColor = ancient ? ancientBgColor : ruinedBgColor;

            if (layerSprites == null) return;
            for (int i = 0; i < layerSprites.Length; i++)
            {
                if (layerSprites[i] != null)
                    layerSprites[i].color = ResolveLayerColor(i, ancient);
            }
        }

        private Color ResolveLayerColor(int index, bool ancient)
        {
            Color[] palette = ancient ? ancientLayerColors : ruinedLayerColors;
            if (palette != null && index >= 0 && index < palette.Length) return palette[index];
            return ancient ? ancientBgColor : ruinedBgColor;
        }

        private void KillTweens()
        {
            if (bgTween != null) { bgTween.Kill(); bgTween = null; }
            if (layerSprites == null) return;
            for (int i = 0; i < layerSprites.Length; i++)
                if (layerSprites[i] != null) layerSprites[i].DOKill();
        }
    }
}
