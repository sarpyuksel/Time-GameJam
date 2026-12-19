using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Aşama kartı (B-06): her aşamanın (Kolay/Orta/Zor) başında ad/açıklama/kural kartı. Boşluk/Enter/tık
    /// PressGame.Continue ile geçer, birkaç saniye sonra kendiliğinden kapanır.
    /// </summary>
    public sealed class PressCards : MonoBehaviour
    {
        [SerializeField] private PressGame game;
        [SerializeField] private PressTextsSO texts;
        [SerializeField] private CanvasGroup intro;
        [SerializeField] private TMP_Text introHeader;
        [SerializeField] private TMP_Text introTitle;
        [SerializeField] private TMP_Text introSubtitle;
        [SerializeField] private TMP_Text introInfo;
        [SerializeField] private float fade = 0.25f;

        private void Awake()
        {
            if (game == null || texts == null || intro == null) Debug.LogError($"{name}: game / texts / kart atanmamış", this);
            Set(intro, false, true);
        }

        private void OnEnable()
        {
            if (game != null) game.PhaseChanged += OnPhase;
        }

        private void OnDisable()
        {
            if (game != null) game.PhaseChanged -= OnPhase;
        }

        private void OnPhase(PressPhase phase)
        {
            if (phase == PressPhase.Intro) FillIntro();
            Set(intro, phase == PressPhase.Intro, false);
        }

        private void FillIntro()
        {
            PressSession s = game.Session;
            introHeader.text = string.Format(texts.RoundHeaderFormat, s.RoundIndex + 1);
            introTitle.text = s.Round.Title;
            introSubtitle.text = s.Round.Subtitle;
            introInfo.text = string.Format(texts.RoundInfoFormat, s.Round.Orders.Length, s.Round.PassCount, Mathf.RoundToInt(s.Round.OrderSeconds));
        }

        private void Set(CanvasGroup group, bool show, bool instant)
        {
            if (group == null) return;
            group.DOKill();
            group.blocksRaycasts = show;
            group.interactable = show;
            if (show) group.gameObject.SetActive(true);
            if (instant)
            {
                group.alpha = show ? 1f : 0f;
                group.gameObject.SetActive(show);
                return;
            }
            group.DOFade(show ? 1f : 0f, fade).SetLink(gameObject)
                .OnComplete(() => { if (!show) group.gameObject.SetActive(false); });
        }
    }
}
