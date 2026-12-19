using DG.Tweening;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// 2D hayalet (B-04). Başlangıçta gizli. YALNIZ CassetteGoal anında, ödülün yanında belirir,
    /// başıyla onaylar ve kaybolur. Başka hiçbir zaman görünmez (STORYBOARD §3: ipucu YOK).
    /// </summary>
    public sealed class Ghost2D : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer sprite;
        [Tooltip("Yarı saydam görünür hâlin alfa değeri.")]
        [SerializeField, Range(0f, 1f)] private float visibleAlpha = 0.7f;
        [SerializeField] private float fadeInDuration = 0.6f;
        [SerializeField] private float nodDistance = 0.12f;
        [SerializeField] private float nodDuration = 0.5f;
        [SerializeField] private float holdDuration = 0.8f;
        [SerializeField] private float fadeOutDuration = 0.6f;

        private Sequence approval;

        private void Awake()
        {
            if (sprite == null) { Debug.LogError($"{name}: SpriteRenderer atanmamış", this); return; }
            SetAlpha(0f);
            sprite.enabled = false;
        }

        private void OnDisable()
        {
            approval?.Kill();
        }

        /// <summary>Fade in → baş onayı → bekle → fade out. Bitince Tween tamamlanır.</summary>
        public Tween PlayApproval()
        {
            approval?.Kill();
            if (sprite == null) return DOTween.Sequence().SetLink(gameObject);

            Transform t = sprite.transform;
            sprite.enabled = true;
            SetAlpha(0f);

            approval = DOTween.Sequence()
                .Append(sprite.DOFade(visibleAlpha, fadeInDuration))
                .Append(t.DOPunchPosition(Vector3.down * nodDistance, nodDuration, 2, 0.5f))
                .AppendInterval(holdDuration)
                .Append(sprite.DOFade(0f, fadeOutDuration))
                .OnComplete(() => sprite.enabled = false)
                .SetLink(gameObject);
            return approval;
        }

        private void SetAlpha(float a)
        {
            Color c = sprite.color;
            c.a = a;
            sprite.color = c;
        }
    }
}
