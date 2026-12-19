using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Sanat atölyesinin uyarı şeridi (B-06): kısa uyarılar (yanlış renk, süre doldu...), uyarı yokken
    /// "yüklü: renk kalıp" ya da "bir mürekkep ve kalıp seç". Puan yok; ilerlemeyi üstteki görev bandı (PressTaskBar) gösterir.
    /// </summary>
    public sealed class PressHud : MonoBehaviour
    {
        [SerializeField] private PressGame game;
        [SerializeField] private PressTextsSO texts;
        [SerializeField] private GameObject banner;
        [SerializeField] private Image bannerBg;
        [SerializeField] private TMP_Text kicker;
        [SerializeField] private TMP_Text message;
        [SerializeField] private float noticeSeconds = 1.4f;
        [SerializeField] private Color badBg = new Color(0.553f, 0.114f, 0.141f);
        [SerializeField] private Color goodBg = new Color(0.114f, 0.42f, 0.271f);
        [SerializeField] private Color infoBg = new Color(0.957f, 0.925f, 0.875f);
        [SerializeField] private Color lightText = new Color(1f, 0.91f, 0.894f);
        [SerializeField] private Color darkText = new Color(0.165f, 0.129f, 0.11f);

        private float noticeLeft;
        private bool sticky;

        private void Awake()
        {
            if (game == null || texts == null || banner == null) Debug.LogError($"{name}: game / texts / banner atanmamış", this);
        }

        private void OnEnable()
        {
            if (game == null) return;
            game.Changed += Refresh;
            game.Noticed += OnNotice;
            game.Delivered += OnDelivered;
        }

        private void OnDisable()
        {
            if (game == null) return;
            game.Changed -= Refresh;
            game.Noticed -= OnNotice;
            game.Delivered -= OnDelivered;
        }

        private void Update()
        {
            if (sticky || noticeLeft <= 0f) return;
            noticeLeft -= Time.deltaTime;
            if (noticeLeft <= 0f) Refresh();
        }

        private void OnNotice(PressNotice notice)
        {
            PressSession s = game.Session;
            bool hasNext = s.HasNext;
            string need = hasNext ? string.Format(texts.NeedFormat, s.Catalog.Inks[s.Next.Ink].DisplayName, s.Catalog.Stencils[s.Next.Stencil].DisplayName) : string.Empty;
            switch (notice)
            {
                case PressNotice.PickBoth: Show(texts.SetupKicker, texts.SetupText, infoBg, darkText); break;
                case PressNotice.PickInk: Show(texts.PickInkKicker, texts.PickInkText, infoBg, darkText); break;
                case PressNotice.PickStencil: Show(texts.PickStencilKicker, texts.PickStencilText, infoBg, darkText); break;
                case PressNotice.SheetFull: Show(texts.SheetFullKicker, texts.DeliverText, goodBg, lightText); break;
                case PressNotice.Ready: Show(texts.ReadyKicker, texts.DeliverText, goodBg, lightText); sticky = true; break;
                case PressNotice.WrongColor: Show(texts.WrongColorKicker, need, badBg, lightText); break;
                case PressNotice.WrongStencil: Show(texts.WrongStencilKicker, need, badBg, lightText); break;
                case PressNotice.WrongLayer: Show(texts.WrongLayerKicker, need, badBg, lightText); break;
                case PressNotice.Cleared: Show(texts.ClearedKicker, texts.ClearedText, infoBg, darkText); break;
                case PressNotice.Empty: Show(texts.EmptyKicker, texts.EmptyText, infoBg, darkText); break;
                case PressNotice.FirstLayer: Show(texts.FirstLayerKicker, Pair(s.Next.Ink, s.Next.Stencil), infoBg, darkText); break;
                case PressNotice.TimeUp: Show(texts.TimeUpKicker, texts.TimeUpText, badBg, lightText); break;
                case PressNotice.Memory: Show(texts.MemoryKicker, texts.MemoryText, infoBg, darkText); break;
            }
        }

        private void OnDelivered(PressResult result)
        {
            sticky = false;
            if (!result.Late) { noticeLeft = 0f; banner.SetActive(false); } // kağıt giderken "teslim et" kalmasın
        }

        private void Refresh()
        {
            PressSession s = game.Session;
            if (s == null) return;
            bool playing = game.Phase == PressPhase.Play || game.Phase == PressPhase.Inbound;
            if (game.Phase != PressPhase.Play) sticky = false;
            if (sticky || noticeLeft > 0f) return;
            if (!playing) { banner.SetActive(false); return; }
            if (s.SelectedInk >= 0 && s.SelectedStencil >= 0) Show(texts.LoadedKicker, Pair(s.SelectedInk, s.SelectedStencil), infoBg, darkText, 0f);
            else Show(texts.SetupKicker, texts.SetupText, infoBg, darkText, 0f);
        }

        private string Pair(int ink, int stencil) =>
            string.Format(texts.PairFormat, game.Session.Catalog.Inks[ink].DisplayName, game.Session.Catalog.Stencils[stencil].DisplayName);

        private void Show(string head, string body, Color bg, Color fg) => Show(head, body, bg, fg, noticeSeconds);

        private void Show(string head, string body, Color bg, Color fg, float seconds)
        {
            noticeLeft = seconds;
            sticky = false;
            banner.SetActive(true);
            bannerBg.color = bg;
            kicker.text = head;
            kicker.color = fg;
            message.text = body;
            message.color = fg;
        }
    }
}
