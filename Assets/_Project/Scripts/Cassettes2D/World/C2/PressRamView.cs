using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Jam.Cassettes2D
{
    /// <summary>Pres kafası (B-06): seçili kalıp+mürekkebi ucunda taşır; yalnız baskı anında (doğru ya da yanlış) görünür, iner ve kalkar.</summary>
    public sealed class PressRamView : MonoBehaviour
    {
        [SerializeField] private PressGame game;
        [SerializeField] private RectTransform ram;
        [SerializeField] private Image stamp;
        [SerializeField] private float raisedY = 180f;
        [SerializeField] private float dropDuration = 0.08f;
        [SerializeField] private float liftDuration = 0.2f;

        private void Awake()
        {
            if (game == null || ram == null || stamp == null) Debug.LogError($"{name}: game / ram / stamp atanmamış", this);
            if (ram == null) return;
            ram.anchoredPosition = new Vector2(ram.anchoredPosition.x, raisedY);
            ram.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            if (game == null) return;
            game.Changed += Refresh;
            game.Stamped += OnStamped;
            game.Rejected += OnRejected;
        }

        private void OnDisable()
        {
            if (game == null) return;
            game.Changed -= Refresh;
            game.Stamped -= OnStamped;
            game.Rejected -= OnRejected;
        }

        private void OnStamped(int _) => Drop();
        private void OnRejected(PressLayer _) => Drop();

        private void Refresh()
        {
            if (stamp == null || game.Session == null) return;
            PressSession s = game.Session;
            bool loaded = s.SelectedInk >= 0 && s.SelectedStencil >= 0;
            stamp.gameObject.SetActive(loaded);
            if (!loaded) return;
            stamp.sprite = s.Catalog.StencilSprite(s.SelectedStencil);
            stamp.color = s.Catalog.InkColor(s.SelectedInk);
        }

        private void Drop()
        {
            if (ram == null) return;
            ram.DOKill();
            ram.gameObject.SetActive(true);
            ram.anchoredPosition = new Vector2(ram.anchoredPosition.x, raisedY);
            DOTween.Sequence().SetLink(ram.gameObject)
                .Append(ram.DOAnchorPosY(0f, dropDuration).SetEase(Ease.InQuad))
                .Append(ram.DOAnchorPosY(raisedY, liftDuration).SetEase(Ease.OutCubic))
                .OnComplete(() => ram.gameObject.SetActive(false));
        }
    }
}
