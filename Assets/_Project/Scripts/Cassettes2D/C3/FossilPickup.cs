using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Kazı duvarı kırılınca ortaya çıkan gizli fosil.
    /// Oyuncu dokununca anında sayılır, yukarı yükselir ve köşe çubuğuna uçar.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class FossilPickup : MonoBehaviour
    {
        [SerializeField] private int fossilIndex;
        [SerializeField] private FossilTracker tracker;
        [SerializeField] private FossilBarHud hud;
        [SerializeField] private Transform liftTarget;
        [SerializeField] private float riseHeight = 2f;
        [SerializeField] private float riseSeconds = 0.7f;
        [SerializeField] private float popDuration = 0.25f;
        [SerializeField] private float risePulseScale = 1.25f;
        [SerializeField] private AudioCueSO revealSfx;
        [SerializeField] private AudioCueSO collectSfx;
        [SerializeField] private AudioCueEventSO playSfx;
        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private Collider2D triggerCollider;

        private int playerLayer;
        private Vector3 restScale = Vector3.one;
        private Sequence riseSeq;
        private Tween popTween;

        public int FossilIndex => fossilIndex;
        public bool IsCollected { get; private set; }
        public bool IsRevealed { get; private set; }

        private void Awake()
        {
            if (triggerCollider == null) triggerCollider = GetComponent<Collider2D>();
            if (triggerCollider != null) triggerCollider.isTrigger = true;
            if (tracker == null) Debug.LogError($"{name}: tracker atanmamış", this);
            if (hud == null) Debug.LogError($"{name}: hud atanmamış", this);
            if (playSfx == null) Debug.LogError($"{name}: playSfx atanmamış", this);
            if (sprite == null) Debug.LogError($"{name}: sprite atanmamış", this);

            playerLayer = LayerMask.NameToLayer("Player2D");
            Transform target = ActiveLiftTarget;
            if (target != null) restScale = target.localScale;

            ApplyHiddenState();
        }

        private void OnDisable()
        {
            popTween?.Kill();
            popTween = null;
            riseSeq?.Kill();
            riseSeq = null;
        }

        public void Reveal()
        {
            if (IsCollected || IsRevealed) return;
            IsRevealed = true;

            if (sprite != null) sprite.enabled = true;
            if (triggerCollider != null) triggerCollider.enabled = true;
            if (revealSfx != null && playSfx != null) playSfx.Raise(revealSfx);

            Transform target = ActiveLiftTarget;
            if (target == null) return;
            popTween?.Kill();
            target.localScale = Vector3.zero;
            popTween = target.DOScale(restScale, popDuration).SetEase(Ease.OutBack).SetLink(target.gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsRevealed || IsCollected) return;
            if (other == null || playerLayer < 0 || other.gameObject.layer != playerLayer) return;

            IsCollected = true;
            if (triggerCollider != null) triggerCollider.enabled = false;

            if (hud != null) hud.ReserveFly(fossilIndex);
            if (tracker != null) tracker.Collect(fossilIndex);
            if (collectSfx != null && playSfx != null) playSfx.Raise(collectSfx);

            Transform target = ActiveLiftTarget;
            if (target == null)
            {
                gameObject.SetActive(false);
                return;
            }

            popTween?.Kill();
            riseSeq?.Kill();
            riseSeq = DOTween.Sequence().SetLink(gameObject);
            riseSeq.Append(target.DOMoveY(target.position.y + riseHeight, riseSeconds).SetEase(Ease.OutCubic));
            riseSeq.Join(target.DOScale(restScale * risePulseScale, riseSeconds * 0.5f).SetLoops(2, LoopType.Yoyo));
            riseSeq.OnComplete(FinishRiseAndFly);
        }

        private void FinishRiseAndFly()
        {
            if (hud != null && sprite != null) hud.Fly(fossilIndex, sprite);
            else if (sprite != null) sprite.enabled = false;
            gameObject.SetActive(false);
        }

        private void ApplyHiddenState()
        {
            IsRevealed = false;
            if (sprite != null) sprite.enabled = false;
            if (triggerCollider != null) triggerCollider.enabled = false;
        }

        private Transform ActiveLiftTarget => liftTarget != null ? liftTarget : (sprite != null ? sprite.transform : transform);
    }
}
