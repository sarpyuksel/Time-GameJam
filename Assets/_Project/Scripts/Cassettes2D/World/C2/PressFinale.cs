using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;
using UnityEngine.UI;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kaset 2 sonu (B-06): son turun son siparişi (suluboya çiçek portresi) büyük kartta belirir; Devam → EVT_CassetteCompleted(CAS_2)
    /// bir kez. confirmDelay dolmadan basılan tuş yutulur (son teslimin Enter'ı kartı atlamasın).
    /// </summary>
    public sealed class PressFinale : MonoBehaviour
    {
        [SerializeField] private PressGame game;
        [SerializeField] private CassetteDefinitionSO cassette;
        [SerializeField] private CassetteEventSO cassetteCompleted;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform painting;
        [SerializeField] private Image[] paintingLayers;
        [SerializeField] private float fadeDuration = 0.5f;
        [SerializeField] private float confirmDelay = 1f;

        private float shownAt = -1f;
        private bool completed;

        private void Awake()
        {
            if (game == null) Debug.LogError($"{name}: PressGame atanmamış", this);
            if (cassette == null) Debug.LogError($"{name}: CassetteDefinitionSO atanmamış", this);
            if (cassetteCompleted == null) Debug.LogError($"{name}: EVT_CassetteCompleted atanmamış", this);
            if (group == null) Debug.LogError($"{name}: CanvasGroup atanmamış", this);
            else Hide();
        }

        private void OnEnable()
        {
            if (game != null) game.PhaseChanged += OnPhase;
        }

        private void OnDisable()
        {
            if (game != null) game.PhaseChanged -= OnPhase;
        }

        /// <summary>PressGame.Continue (Boşluk/Enter) veya Devam butonu çağırır.</summary>
        public void Confirm()
        {
            if (completed || shownAt < 0f || Time.time - shownAt < confirmDelay) return;
            completed = true;
            if (cassetteCompleted != null) cassetteCompleted.Raise(cassette);
        }

        private void OnPhase(PressPhase phase)
        {
            if (phase != PressPhase.Finale || group == null) return;
            PressSession s = game.Session;
            PressPaint.Stack(paintingLayers, s.Catalog, s.Order.Layers, s.Order.Layers.Length);
            shownAt = Time.time;
            group.gameObject.SetActive(true);
            group.blocksRaycasts = true;
            group.DOFade(1f, fadeDuration).SetLink(gameObject);
            if (painting != null) painting.DOScale(1f, fadeDuration * 1.6f).From(0.6f).SetEase(Ease.OutBack).SetLink(gameObject);
        }

        private void Hide()
        {
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.gameObject.SetActive(false);
        }
    }
}
