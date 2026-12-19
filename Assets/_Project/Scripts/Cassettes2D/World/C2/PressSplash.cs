using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Baskı sıçraması (B-06): havuzdaki boya damlası Image'ları merkezden saçılıp söner, halka dalgası büyür.
    /// UI içinde parçacık sistemi yerine DOTween'le (Overlay canvas parçacık çizmez).
    /// </summary>
    public sealed class PressSplash : MonoBehaviour
    {
        [SerializeField] private RectTransform origin;
        [SerializeField] private Image[] drops;
        [SerializeField] private Image wave;
        [SerializeField] private Vector2 distance = new Vector2(80f, 260f);
        [SerializeField] private Vector2 lifetime = new Vector2(0.35f, 0.7f);
        [SerializeField] private float waveScale = 3.2f;
        [SerializeField] private float waveDuration = 0.4f;

        private int next;

        private void Awake()
        {
            if (origin == null) Debug.LogError($"{name}: origin atanmamış", this);
            if (drops == null || drops.Length == 0) Debug.LogError($"{name}: damla Image'ları atanmamış", this);
            if (drops != null) foreach (Image d in drops) if (d != null) d.gameObject.SetActive(false);
            if (wave != null) wave.gameObject.SetActive(false);
        }

        /// <summary>origin'in o anki yerinde count damla + isterse halka.</summary>
        public void Burst(Color color, int count, bool withWave)
        {
            if (origin == null || drops == null || drops.Length == 0) return;
            Vector3 center = origin.position;
            for (int i = 0; i < count; i++) Drop(drops[next++ % drops.Length], center, color);
            if (withWave && wave != null) Wave(center, color);
        }

        private void Drop(Image drop, Vector3 center, Color color)
        {
            if (drop == null) return;
            RectTransform rt = drop.rectTransform;
            rt.DOKill();
            drop.DOKill();
            drop.gameObject.SetActive(true);
            rt.position = center;
            drop.color = color;
            float life = Random.Range(lifetime.x, lifetime.y);
            Vector2 dir = Random.insideUnitCircle.normalized;
            Vector3 target = center + (Vector3)(dir * Random.Range(distance.x, distance.y) * rt.lossyScale.x);
            float size = Random.Range(0.6f, 1.3f);
            rt.localScale = Vector3.one * size;
            rt.DOMove(target, life).SetEase(Ease.OutQuad).SetLink(drop.gameObject);
            rt.DOScale(size * 0.5f, life).SetLink(drop.gameObject);
            drop.DOFade(0f, life).SetEase(Ease.InQuad).SetLink(drop.gameObject)
                .OnComplete(() => drop.gameObject.SetActive(false));
        }

        private void Wave(Vector3 center, Color color)
        {
            RectTransform rt = wave.rectTransform;
            rt.DOKill();
            wave.DOKill();
            wave.gameObject.SetActive(true);
            rt.position = center;
            rt.localScale = Vector3.one * 0.3f;
            wave.color = color;
            rt.DOScale(waveScale, waveDuration).SetEase(Ease.OutCubic).SetLink(wave.gameObject);
            wave.DOFade(0f, waveDuration).SetLink(wave.gameObject).OnComplete(() => wave.gameObject.SetActive(false));
        }
    }
}
