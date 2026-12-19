using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Sipariş bileti (B-06): küçük önizleme, sıralı katman kartları (bitti/sıradaki/bekliyor), sağda resim adı + kalan saniye +
    /// zorluk kutusu ve süre çubuğu (puan yok). Ezber aşamasında bilet kapanınca üstüne kapak gelir. Teslimde kutu sonucu yazar.
    /// </summary>
    public sealed class PressTicketView : MonoBehaviour
    {
        [SerializeField] private PressGame game;
        [SerializeField] private PressHints hints;
        [SerializeField] private PressTextsSO texts;
        [SerializeField] private Image[] thumbLayers;
        [SerializeField] private RectTransform[] cards;
        [SerializeField] private Image[] cardBgs;
        [SerializeField] private Image[] cardShapes;
        [SerializeField] private TMP_Text[] cardColors;
        [SerializeField] private TMP_Text[] cardStencils;
        [SerializeField] private GameObject[] cardOks;
        [SerializeField] private GameObject cover;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text big;
        [SerializeField] private TMP_Text line1;
        [SerializeField] private TMP_Text line2;
        [SerializeField] private Image timeFill;
        [SerializeField] private Color doneColor = new Color(0.906f, 0.953f, 0.918f);
        [SerializeField] private Color currentColor = new Color(1f, 0.98f, 0.953f);
        [SerializeField] private Color todoColor = new Color(0.937f, 0.894f, 0.831f);
        [SerializeField] private Color timeOk = new Color(0.886f, 0.706f, 0.227f);
        [SerializeField] private Color timeLow = new Color(0.769f, 0.22f, 0.22f);
        [SerializeField, Range(0f, 1f)] private float lowFraction = 0.3f;

        private void Awake()
        {
            if (game == null || hints == null || texts == null) Debug.LogError($"{name}: game / hints / texts atanmamış", this);
        }

        private void OnEnable()
        {
            if (game == null) return;
            game.Changed += Refresh;
            game.Rejected += OnRejected;
            if (hints != null) hints.Changed += Refresh;
        }

        private void OnDisable()
        {
            if (game == null) return;
            game.Changed -= Refresh;
            game.Rejected -= OnRejected;
            if (hints != null) hints.Changed -= Refresh;
        }

        private void Update()
        {
            if (timeFill == null || game.Session == null) return;
            float fraction = game.Phase == PressPhase.Play ? game.TimeLeft / Mathf.Max(0.01f, game.TimeLimit) : 1f;
            timeFill.fillAmount = fraction;
            timeFill.color = fraction <= lowFraction ? timeLow : timeOk;
            if (game.Phase == PressPhase.Play && big != null)
            {
                big.text = Mathf.CeilToInt(game.TimeLeft).ToString();
                big.color = timeFill.color;
            }
        }

        private void Refresh()
        {
            PressSession s = game.Session;
            if (s == null) return;
            PressLayer[] layers = s.Order.Layers;
            PressPaint.Stack(thumbLayers, s.Catalog, layers, layers.Length);
            if (cover != null) cover.SetActive(!hints.TicketVisible);
            int done = s.Committed.Count;
            for (int i = 0; i < cards.Length; i++)
            {
                bool used = i < layers.Length;
                cards[i].gameObject.SetActive(used);
                if (!used) continue;
                PressLayer layer = layers[i];
                cardBgs[i].color = i < done ? doneColor : i == done ? currentColor : todoColor;
                cardShapes[i].sprite = s.Catalog.StencilSprite(layer.Stencil);
                cardShapes[i].color = s.Catalog.InkColor(layer.Ink);
                cardColors[i].text = s.Catalog.Inks[layer.Ink].DisplayName;
                cardStencils[i].text = s.Catalog.Stencils[layer.Stencil].DisplayName;
                cardOks[i].SetActive(i < done);
            }
            if (game.Phase == PressPhase.Outbound) ShowResult(game.LastResult);
            else ShowOrder(s);
        }

        private void ShowOrder(PressSession s)
        {
            title.text = s.Order.DisplayName;
            big.text = Mathf.CeilToInt(game.Phase == PressPhase.Play ? game.TimeLeft : game.TimeLimit).ToString();
            line1.text = s.Round.Title;
            line2.text = s.Mistakes > 0 ? string.Format(texts.MistakesFormat, s.Mistakes) : string.Empty;
        }

        private void ShowResult(PressResult r)
        {
            title.text = r.Late ? texts.LateName : r.Clean ? texts.CleanName : texts.PerfectName;
            big.text = string.Empty;
            line1.text = r.Late ? texts.TimeUpText : string.Empty;
            line2.text = string.Empty;
        }

        private void OnRejected(PressLayer _)
        {
            int current = game.Session.Committed.Count;
            if (current >= cards.Length || cards[current] == null) return;
            cards[current].DOKill(true);
            cards[current].DOShakeAnchorPos(0.35f, new Vector2(8f, 0f), 30, 0f).SetLink(cards[current].gameObject);
        }
    }
}
