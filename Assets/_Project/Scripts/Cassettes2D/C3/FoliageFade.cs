using DG.Tweening;
using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Ön plan bitki örtüsü oyuncu içinden geçerken alfa değerini düşürür (oyuncuyu gizlemez).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class FoliageFade : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer[] targets;
        [SerializeField] private float fadedAlpha = 0.35f;
        [SerializeField] private float fadeDuration = 0.2f;

        private float[] baseAlphas;
        private int playerLayer;
        private int overlapCount;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
            playerLayer = LayerMask.NameToLayer("Player2D");

            if (targets == null || targets.Length == 0)
            {
                Debug.LogError($"{name}: targets atanmamış", this);
                baseAlphas = new float[0];
                return;
            }

            baseAlphas = new float[targets.Length];
            for (int i = 0; i < targets.Length; i++)
                baseAlphas[i] = targets[i] != null ? targets[i].color.a : 1f;
        }

        private void OnDisable()
        {
            overlapCount = 0;
            if (targets == null) return;
            for (int i = 0; i < targets.Length; i++)
            {
                SpriteRenderer sr = targets[i];
                if (sr == null) continue;
                sr.DOKill();
                Color c = sr.color;
                c.a = i < baseAlphas.Length ? baseAlphas[i] : 1f;
                sr.color = c;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other == null || playerLayer < 0 || other.gameObject.layer != playerLayer) return;
            overlapCount++;
            if (overlapCount == 1) FadeTargets(true);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other == null || playerLayer < 0 || other.gameObject.layer != playerLayer) return;
            overlapCount = Mathf.Max(0, overlapCount - 1);
            if (overlapCount == 0) FadeTargets(false);
        }

        private void FadeTargets(bool faded)
        {
            if (targets == null) return;
            for (int i = 0; i < targets.Length; i++)
            {
                SpriteRenderer sr = targets[i];
                if (sr == null) continue;
                sr.DOKill();
                float targetAlpha = faded ? fadedAlpha : (i < baseAlphas.Length ? baseAlphas[i] : 1f);
                sr.DOFade(targetAlpha, fadeDuration).SetLink(sr.gameObject);
            }
        }
    }
}
