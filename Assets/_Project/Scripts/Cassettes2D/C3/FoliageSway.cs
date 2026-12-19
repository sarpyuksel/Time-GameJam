using DG.Tweening;
using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Dekor sallanması (ot, çalı, sarmaşık, meşale alevi). Update kullanmaz;
    /// DOTween döngüsü OnDisable'da kapatılır.
    /// </summary>
    public sealed class FoliageSway : MonoBehaviour
    {
        [SerializeField] private float swayAngle = 5f;
        [SerializeField] private float duration = 2.2f;
        [SerializeField] private float randomPhaseMax = 1.5f;
        [SerializeField] private float scalePulse;

        private float baseZ;
        private Vector3 baseScale;
        private Tween swayTween;
        private Tween scaleTween;

        private void Awake()
        {
            baseZ = transform.localEulerAngles.z;
            baseScale = transform.localScale;
        }

        private void OnEnable()
        {
            KillTweens();
            float halfPhase = randomPhaseMax > 0f ? Random.Range(0f, randomPhaseMax) : 0f;

            if (Mathf.Abs(swayAngle) > 0.001f && duration > 0.01f)
            {
                transform.localRotation = Quaternion.Euler(0f, 0f, baseZ - swayAngle);
                swayTween = transform
                    .DOLocalRotate(new Vector3(0f, 0f, baseZ + swayAngle), duration)
                    .SetEase(Ease.InOutSine)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetLink(gameObject);
                if (halfPhase > 0f) swayTween.Goto(halfPhase, true);
            }

            if (scalePulse > 0.001f && duration > 0.01f)
            {
                scaleTween = transform
                    .DOScale(baseScale * (1f + scalePulse), duration * 0.5f)
                    .SetEase(Ease.InOutSine)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetLink(gameObject);
                if (halfPhase > 0f) scaleTween.Goto(halfPhase, true);
            }
        }

        private void OnDisable()
        {
            KillTweens();
            transform.localRotation = Quaternion.Euler(0f, 0f, baseZ);
            transform.localScale = baseScale;
        }

        private void KillTweens()
        {
            if (swayTween != null) { swayTween.Kill(); swayTween = null; }
            if (scaleTween != null) { scaleTween.Kill(); scaleTween = null; }
        }
    }
}
