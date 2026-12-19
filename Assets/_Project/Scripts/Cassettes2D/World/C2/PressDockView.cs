using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Alttaki tezgâh (B-06): mürekkep damlaları ve kalıp butonları (turda açık olanlar görünür), Temizle ve Teslim Et.
    /// Butonların OnClick'i buradaki Click* metotlarına bağlıdır; tıklayınca seçim bırakılır ki Boşluk/Enter butonu tekrar tetiklemesin.
    /// </summary>
    public sealed class PressDockView : MonoBehaviour
    {
        [SerializeField] private PressGame game;
        [SerializeField] private PressTextsSO texts;
        [SerializeField] private GameObject[] inkButtons;
        [SerializeField] private Image[] inkSwatches;
        [SerializeField] private GameObject[] inkRings;
        [SerializeField] private GameObject[] stencilButtons;
        [SerializeField] private Image[] stencilBgs;
        [SerializeField] private Image[] stencilIcons;
        [SerializeField] private Image deliverBg;
        [SerializeField] private TMP_Text inkHeader;
        [SerializeField] private TMP_Text stencilHeader;
        [SerializeField] private Color stencilOn = new Color(1f, 0.98f, 0.95f);
        [SerializeField] private Color stencilOff = new Color(0.906f, 0.827f, 0.722f);
        [SerializeField] private Color previewInk = new Color(0.137f, 0.149f, 0.18f);
        [SerializeField] private Color deliverReady = new Color(0.941f, 0.796f, 0.416f);
        [SerializeField] private Color deliverPartial = new Color(0.235f, 0.667f, 0.447f);
        [SerializeField] private Color deliverIdle = new Color(0.427f, 0.478f, 0.447f);

        private void Awake()
        {
            if (game == null || texts == null) Debug.LogError($"{name}: game / texts atanmamış", this);
        }

        private void OnEnable()
        {
            if (game != null) game.Changed += Refresh;
        }

        private void OnDisable()
        {
            if (game != null) game.Changed -= Refresh;
        }

        public void ClickInk(int index) { game.SelectInk(index); Release(); }
        public void ClickStencil(int index) { game.SelectStencil(index); Release(); }
        public void ClickClear() { game.Clear(); Release(); }
        public void ClickDeliver() { game.Deliver(); Release(); }

        /// <summary>Kağıda tık: oyunda bas, aralarda devam.</summary>
        public void ClickBoard()
        {
            if (game.Phase == PressPhase.Play) game.Stamp();
            else game.Continue();
            Release();
        }

        private void Refresh()
        {
            PressSession s = game.Session;
            if (s == null) return;
            PressCatalogSO c = s.Catalog;
            for (int i = 0; i < inkButtons.Length; i++)
            {
                inkButtons[i].SetActive(i < s.Round.InkCount);
                inkSwatches[i].color = c.InkColor(i);
                inkRings[i].SetActive(i == s.SelectedInk);
            }
            for (int i = 0; i < stencilButtons.Length; i++)
            {
                bool on = i == s.SelectedStencil;
                stencilButtons[i].SetActive(i < s.Round.StencilCount);
                stencilBgs[i].color = on ? stencilOn : stencilOff;
                stencilIcons[i].sprite = c.StencilSprite(i);
                stencilIcons[i].color = on && s.SelectedInk >= 0 ? c.InkColor(s.SelectedInk) : previewInk;
            }
            inkHeader.text = Header(texts.InksHeader, s.SelectedInk >= 0 ? c.Inks[s.SelectedInk].DisplayName : null);
            stencilHeader.text = Header(texts.StencilsHeader, s.SelectedStencil >= 0 ? c.Stencils[s.SelectedStencil].DisplayName : null);
            bool playing = game.Phase == PressPhase.Play;
            deliverBg.color = playing && s.IsSheetFull ? deliverReady : playing && s.Committed.Count > 0 ? deliverPartial : deliverIdle;
        }

        private string Header(string head, string selected) =>
            string.IsNullOrEmpty(selected) ? head : string.Format(texts.HeaderSelectedFormat, head, selected);

        private static void Release()
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        }
    }
}
