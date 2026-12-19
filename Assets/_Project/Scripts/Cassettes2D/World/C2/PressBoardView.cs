using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Bant üstündeki kağıt (B-06): soldan gelir, baskıda katman belirir + boya sıçrar (pres kafası PressRamView), yanlışta kırmızı parlar ve sarsılır,
    /// teslimde sağa gider. Sıradaki katmanın silik ipucunu (PressHints.GhostVisible) nabız gibi gösterir.
    /// </summary>
    public sealed class PressBoardView : MonoBehaviour
    {
        [SerializeField] private PressGame game;
        [SerializeField] private PressHints hints;
        [SerializeField] private PressSplash splash;
        [SerializeField] private RectTransform board;
        [SerializeField] private Image[] layers;
        [SerializeField] private Image ghost;
        [SerializeField] private Image reject;
        [SerializeField] private Image rejectMark;
        [SerializeField] private Image flash;
        [SerializeField] private float travel = 1400f;
        [SerializeField] private float slideIn = 0.45f;
        [SerializeField] private float slideOut = 0.9f;
        [SerializeField] private float ghostAlpha = 0.3f;

        private void Awake()
        {
            if (game == null || hints == null || board == null) Debug.LogError($"{name}: game / hints / board atanmamış", this);
            HideFx();
            if (board != null) board.anchoredPosition = new Vector2(-travel, board.anchoredPosition.y);
        }

        private void OnEnable()
        {
            if (game == null) return;
            game.PhaseChanged += OnPhase;
            game.Stamped += OnStamped;
            game.Rejected += OnRejected;
            game.Noticed += OnNotice;
        }

        private void OnDisable()
        {
            if (game == null) return;
            game.PhaseChanged -= OnPhase;
            game.Stamped -= OnStamped;
            game.Rejected -= OnRejected;
            game.Noticed -= OnNotice;
        }

        private void Update()
        {
            if (ghost == null || hints == null || game.Session == null) return;
            bool show = hints.GhostVisible;
            ghost.gameObject.SetActive(show);
            if (!show) return;
            PressSession s = game.Session;
            PressPaint.Layer(ghost, s.Catalog, s.Next, s.Committed.Count);
            Color c = ghost.color;
            c.a = ghostAlpha + Mathf.Sin(Time.time * 5f) * 0.08f;
            ghost.color = c;
        }

        private void OnPhase(PressPhase phase)
        {
            board.DOKill();
            if (phase == PressPhase.Inbound)
            {
                PressPaint.Stack(layers, game.Session.Catalog, game.Session.Committed, 0);
                HideFx();
                board.anchoredPosition = new Vector2(-travel, board.anchoredPosition.y);
                board.DOAnchorPosX(0f, slideIn).SetEase(Ease.OutCubic).SetLink(gameObject);
            }
            else if (phase == PressPhase.Outbound)
            {
                board.DOAnchorPosX(travel, slideOut).SetEase(Ease.InCubic).SetLink(gameObject);
                PressOrder order = game.Session.Order;
                for (int i = 0; i < order.Layers.Length; i++) splash.Burst(game.Session.Catalog.InkColor(order.Layers[i].Ink), 5, false);
            }
        }

        private void OnStamped(int index)
        {
            PressSession s = game.Session;
            Image slot = layers[index];
            PressPaint.Layer(slot, s.Catalog, s.Committed[index], index);
            slot.rectTransform.DOPunchScale(Vector3.one * 0.2f, 0.26f, 1, 0f).SetLink(slot.gameObject);
            board.DOPunchScale(new Vector3(0.02f, -0.035f, 0f), 0.26f, 1, 0f).SetLink(gameObject);
            Color color = s.Catalog.InkColor(s.Committed[index].Ink);
            if (splash != null) splash.Burst(color, 16, true);
        }

        private void OnRejected(PressLayer attempted)
        {
            PressSession s = game.Session;
            board.DOShakeAnchorPos(0.35f, new Vector2(18f, 0f), 30, 0f).SetLink(gameObject);
            Pulse(flash, 0.38f, 0.45f, 1f);
            Pulse(rejectMark, 0.9f, 0.5f, 1.2f);
            reject.sprite = s.Catalog.StencilSprite(attempted.Stencil);
            reject.color = s.Catalog.InkColor(attempted.Ink);
            Pulse(reject, 0.7f, 0.5f, 1.22f);
            if (splash != null) splash.Burst(new Color(0.77f, 0.22f, 0.22f), 10, false);
        }

        private void OnNotice(PressNotice notice)
        {
            if (notice != PressNotice.Cleared) return;
            PressPaint.Stack(layers, game.Session.Catalog, game.Session.Committed, 0);
            if (splash != null) splash.Burst(new Color(0.97f, 0.94f, 0.89f), 14, false);
        }

        private static void Pulse(Image image, float alpha, float duration, float endScale)
        {
            if (image == null) return;
            image.DOKill();
            image.rectTransform.DOKill();
            image.gameObject.SetActive(true);
            image.rectTransform.localScale = Vector3.one;
            Color c = image.color;
            c.a = alpha;
            image.color = c;
            image.rectTransform.DOScale(endScale, duration).SetLink(image.gameObject);
            image.DOFade(0f, duration).SetLink(image.gameObject).OnComplete(() => image.gameObject.SetActive(false));
        }

        private void HideFx()
        {
            if (reject != null) reject.gameObject.SetActive(false);
            if (rejectMark != null) rejectMark.gameObject.SetActive(false);
            if (flash != null) flash.gameObject.SetActive(false);
        }
    }
}
