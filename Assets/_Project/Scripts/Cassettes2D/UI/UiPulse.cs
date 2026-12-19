using DG.Tweening;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>Görünür olduğu sürece hafifçe büyüyüp küçülür ("İLERLE" düğmesi dikkat çeksin).</summary>
    public sealed class UiPulse : MonoBehaviour
    {
        [SerializeField] private float scale = 1.08f;
        [SerializeField] private float duration = 0.45f;

        private Tween pulse;

        private void OnEnable()
        {
            transform.localScale = Vector3.one;
            pulse = transform.DOScale(scale, duration).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true).SetLink(gameObject);
        }

        private void OnDisable()
        {
            pulse?.Kill();
            transform.localScale = Vector3.one;
        }
    }
}
