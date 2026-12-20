using DG.Tweening;
using Jam.Core.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Jam.Shell
{
    /// <summary>
    /// Ana menü (B-07, MainMenu sahnesi): Başla → EVT_NewGameRequested (bir kez, butonlar kilitlenir), Kayıt → kayıt paneli,
    /// Ayarlar → ses paneli, Jenerik → CreditsRoll (buton yoksa yalnız final sonrası), Çıkış → Application.Quit. EVT_CreditsRequested (final sonrası) gelince jenerik kendiliğinden akar.
    /// Klavyeyle gezilir (EventSystem _Boot'ta); jenerik/panel kapanınca seçim geri gelir. Başlık VHS gibi titrer.
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private GameEventSO newGameRequested;
        [SerializeField] private GameEventSO creditsRequested;
        [SerializeField] private Button startButton;
        [SerializeField] private Button saveButton;
        [SerializeField] private GameObject savePanel;
        [SerializeField] private Button saveBackButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private AudioSettingsPanel settingsPanel;
        [SerializeField] private CreditsRoll creditsRoll;
        [SerializeField] private Selectable firstSelected;
        [SerializeField] private InputActionReference cancelAction;
        [SerializeField] private RectTransform title;
        [SerializeField] private CanvasGroup titleGroup;

        private Sequence flicker;
        private bool started;

        private void Awake()
        {
            if (newGameRequested == null) Debug.LogError($"{name}: newGameRequested atanmamış", this);
            if (creditsRoll == null) Debug.LogError($"{name}: creditsRoll atanmamış", this);
            if (startButton != null) startButton.onClick.AddListener(StartGame);
            if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
            if (saveButton != null) saveButton.onClick.AddListener(OpenSave);
            if (saveBackButton != null) saveBackButton.onClick.AddListener(CloseSave);
            if (savePanel != null) savePanel.SetActive(false);
            if (creditsButton != null) creditsButton.onClick.AddListener(PlayCredits);
            if (quitButton != null) quitButton.onClick.AddListener(Quit);
        }

        private void OnEnable()
        {
            if (creditsRequested != null) creditsRequested.Raised += PlayCredits;
            if (creditsRoll != null) creditsRoll.Finished += SelectFirst;
            if (settingsPanel != null) settingsPanel.Closed += OnSettingsClosed;
            if (cancelAction != null) cancelAction.action.Enable();
            StartFlicker();
        }

        private void OnDisable()
        {
            if (creditsRequested != null) creditsRequested.Raised -= PlayCredits;
            if (creditsRoll != null) creditsRoll.Finished -= SelectFirst;
            if (settingsPanel != null) settingsPanel.Closed -= OnSettingsClosed;
            flicker?.Kill();
        }

        private void Start() => SelectFirst();

        private void Update()
        {
            bool saveOpen = savePanel != null && savePanel.activeSelf;
            bool panelOpen = (settingsPanel != null && settingsPanel.IsOpen) || saveOpen;
            if (cancelAction != null && cancelAction.action.WasPressedThisFrame() && panelOpen)
            {
                if (saveOpen) CloseSave();
                else settingsPanel.Close();
            }
            // Seçim boşsa (_Boot'un EventSystem'i menüden sonra geldi ya da boşluğa tıklandı) klavye için ilk butonu seç
            bool idle = !panelOpen && !started && (creditsRoll == null || !creditsRoll.IsPlaying);
            if (idle && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null) SelectFirst();
        }

        private void StartGame()
        {
            if (started || newGameRequested == null) return;
            started = true;
            foreach (Button button in new[] { startButton, saveButton, settingsButton, creditsButton, quitButton })
                if (button != null) button.interactable = false;
            newGameRequested.Raise();
        }

        private void OpenSettings()
        {
            if (settingsPanel != null && !started) settingsPanel.Open();
        }

        private void OpenSave()
        {
            if (savePanel == null || started) return;
            savePanel.SetActive(true);
            if (saveBackButton != null) saveBackButton.Select();
        }

        private void CloseSave()
        {
            if (savePanel != null) savePanel.SetActive(false);
            if (saveButton != null) saveButton.Select();
        }

        private void OnSettingsClosed()
        {
            if (settingsButton != null) settingsButton.Select();
        }

        private void PlayCredits()
        {
            if (creditsRoll == null || started) return;
            if (settingsPanel != null) settingsPanel.Close();
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null); // jenerikte Enter menüye gitmesin
            creditsRoll.Play();
        }

        private void SelectFirst()
        {
            if (firstSelected != null && firstSelected.IsInteractable()) firstSelected.Select();
        }

        private static void Quit()
        {
            Debug.Log("[MainMenu] Çıkış (Editor'da oyun kapanmaz)");
            Application.Quit();
        }

        private void StartFlicker()
        {
            flicker?.Kill();
            if (title == null || titleGroup == null) return;
            Vector2 home = title.anchoredPosition;
            flicker = DOTween.Sequence().SetUpdate(true).SetLink(gameObject).SetLoops(-1)
                .AppendInterval(1.6f)
                .Append(titleGroup.DOFade(0.55f, 0.05f))
                .Join(title.DOAnchorPosX(home.x + 7f, 0.05f))
                .Append(titleGroup.DOFade(1f, 0.05f))
                .Join(title.DOAnchorPosX(home.x - 4f, 0.05f))
                .Append(title.DOAnchorPosX(home.x, 0.04f))
                .AppendInterval(0.9f)
                .Append(titleGroup.DOFade(0.8f, 0.06f))
                .Append(titleGroup.DOFade(1f, 0.08f));
        }
    }
}
