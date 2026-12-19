using System.Collections;
using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kaset başında "Nasıl oynanır" kartı. Açıkken InputLock tutulur (oyuncu hareket edemez) ve holdUntilClosed'daki
    /// bileşenler kapalı kalır (ör. K2'nin süre sayacı PressGame; Start'ı kapanınca çalışır). Advance (Space/E/Enter/tık)
    /// sayfa geçer, son sayfada kart kapanır. Global zaman değişmez; pause'ta (timeScale 0) tuş yok sayılır.
    /// </summary>
    public sealed class CassetteTutorial : MonoBehaviour
    {
        [SerializeField] private CassetteTutorialSO content;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform panel;
        [SerializeField] private TMP_Text headerLabel;
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text pageLabel;
        [SerializeField] private TMP_Text hintLabel;
        [SerializeField] private RectTransform rowsRoot;
        [SerializeField] private TutorialRowView rowTemplate;
        [Tooltip("Controls_2D_UI → UI/Advance.")]
        [SerializeField] private InputActionReference advanceAction;
        [SerializeField] private InputLockSO inputLock;
        [Tooltip("Kart kapanana kadar kapalı tutulur (oyunun saati/akışı).")]
        [SerializeField] private Behaviour[] holdUntilClosed;
        [Tooltip("Sahne açılınca kart bu kadar sn sonra belirir (VHS geçişi bitsin).")]
        [SerializeField] private float showDelay = 0.6f;
        [Tooltip("Açılış/sayfa değişiminden sonra bu süre tuş yok sayılır.")]
        [SerializeField] private float inputDelay = 0.35f;
        [SerializeField] private float fadeDuration = 0.3f;
        [SerializeField] private AudioCueSO pageSfx;
        [SerializeField] private AudioCueEventSO playSfx;

        private int page;
        private bool open;
        private float readyAt;

        private void Awake()
        {
            if (content == null || content.PageCount == 0) Debug.LogError($"{name}: content (CassetteTutorialSO) atanmamış ya da boş", this);
            if (group == null || rowsRoot == null || rowTemplate == null || titleLabel == null) Debug.LogError($"{name}: UI referansları eksik", this);
            if (advanceAction == null) Debug.LogError($"{name}: advanceAction (UI/Advance) atanmamış", this);
            if (inputLock == null) Debug.LogError($"{name}: inputLock atanmamış", this);
            SetHeld(false);
            if (rowTemplate != null) rowTemplate.gameObject.SetActive(false);
            if (group == null) return;
            group.alpha = 0f;
            group.blocksRaycasts = false;
        }

        private IEnumerator Start()
        {
            if (content == null || content.PageCount == 0 || group == null) { SetHeld(true); yield break; }
            if (inputLock != null) inputLock.Acquire(this);
            yield return new WaitForSecondsRealtime(showDelay);
            // _Boot sonradan yüklenirse (kaset doğrudan açıldıysa) kilidi sıfırlar: kart açılırken yeniden al.
            if (inputLock != null) inputLock.Acquire(this);
            open = true;
            ShowPage(0);
            group.blocksRaycasts = true;
            group.DOFade(1f, fadeDuration).SetUpdate(true).SetLink(gameObject);
            if (panel != null) panel.DOScale(1f, fadeDuration).From(0.9f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
            if (advanceAction != null)
            {
                advanceAction.action.Enable();
                advanceAction.action.performed += OnAdvance;
            }
        }

        private void OnDisable()
        {
            if (advanceAction != null) advanceAction.action.performed -= OnAdvance;
            if (inputLock != null) inputLock.Release(this);
        }

        private void OnAdvance(InputAction.CallbackContext _)
        {
            if (!open || Time.timeScale <= 0f || Time.unscaledTime < readyAt) return;
            if (page + 1 < content.PageCount)
            {
                ShowPage(page + 1);
                Play(pageSfx);
                return;
            }
            Close();
        }

        private void ShowPage(int index)
        {
            page = index;
            readyAt = Time.unscaledTime + inputDelay;
            CassetteTutorialSO.Page p = content.GetPage(index);
            if (headerLabel != null) headerLabel.text = content.Header;
            titleLabel.text = p.title;
            if (pageLabel != null) pageLabel.text = string.Format(content.PageFormat, index + 1, content.PageCount);
            if (hintLabel != null) hintLabel.text = index + 1 < content.PageCount ? content.NextHint : content.StartHint;

            for (int i = rowsRoot.childCount - 1; i >= 0; i--)
            {
                Transform child = rowsRoot.GetChild(i);
                if (child != rowTemplate.transform) Destroy(child.gameObject);
            }
            if (p.rows == null) return;
            foreach (CassetteTutorialSO.Row row in p.rows)
            {
                TutorialRowView view = Instantiate(rowTemplate, rowsRoot);
                view.gameObject.SetActive(true);
                view.Fill(row);
            }
        }

        private void Close()
        {
            open = false;
            Play(pageSfx);
            if (advanceAction != null) advanceAction.action.performed -= OnAdvance;
            group.blocksRaycasts = false;
            group.DOFade(0f, fadeDuration).SetUpdate(true).SetLink(gameObject).OnComplete(() =>
            {
                if (inputLock != null) inputLock.Release(this);
                SetHeld(true);
                gameObject.SetActive(false);
            });
        }

        private void SetHeld(bool running)
        {
            if (holdUntilClosed == null) return;
            foreach (Behaviour b in holdUntilClosed) if (b != null) b.enabled = running;
        }

        private void Play(AudioCueSO cue) { if (cue != null && playSfx != null) playSfx.Raise(cue); }
    }
}
