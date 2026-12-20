using Jam.Core.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Jam.Shell
{
    /// <summary>
    /// Ana menü (B-07, MainMenu sahnesi, çekmece tasarımı): Oyna → EVT_NewGameRequested, Kayıt → kayıt paneli (Devam Et →
    /// EVT_ContinueRequested), Ayarlar → ses paneli, Çıkış → Application.Quit. Başlatma bir kez olur, butonlar kilitlenir.
    /// EVT_CreditsRequested (final sonrası) gelince jenerik akar. Klavyeyle gezilir (EventSystem _Boot'ta).
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private GameEventSO newGameRequested;
        [SerializeField] private GameEventSO continueRequested;
        [SerializeField] private GameEventSO creditsRequested;
        [SerializeField] private Button startButton;
        [SerializeField] private Button saveButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private SaveMenuPanel savePanel;
        [SerializeField] private AudioSettingsPanel settingsPanel;
        [SerializeField] private CreditsRoll creditsRoll;
        [SerializeField] private Selectable firstSelected;
        [SerializeField] private InputActionReference cancelAction;

        private bool started;

        private void Awake()
        {
            if (newGameRequested == null) Debug.LogError($"{name}: newGameRequested atanmamış", this);
            if (savePanel != null && continueRequested == null) Debug.LogError($"{name}: continueRequested atanmamış", this);
            if (creditsRoll == null) Debug.LogError($"{name}: creditsRoll atanmamış", this);
            if (startButton != null) startButton.onClick.AddListener(() => Begin(newGameRequested));
            if (saveButton != null) saveButton.onClick.AddListener(OpenSave);
            if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
            if (creditsButton != null) creditsButton.onClick.AddListener(PlayCredits);
            if (quitButton != null) quitButton.onClick.AddListener(Quit);
            if (savePanel != null) savePanel.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            if (creditsRequested != null) creditsRequested.Raised += PlayCredits;
            if (creditsRoll != null) creditsRoll.Finished += SelectFirst;
            if (settingsPanel != null) settingsPanel.Closed += OnSettingsClosed;
            if (savePanel != null)
            {
                savePanel.Closed += OnSaveClosed;
                savePanel.ContinueChosen += OnContinueChosen;
            }
            if (cancelAction != null) cancelAction.action.Enable();
        }

        private void OnDisable()
        {
            if (creditsRequested != null) creditsRequested.Raised -= PlayCredits;
            if (creditsRoll != null) creditsRoll.Finished -= SelectFirst;
            if (settingsPanel != null) settingsPanel.Closed -= OnSettingsClosed;
            if (savePanel == null) return;
            savePanel.Closed -= OnSaveClosed;
            savePanel.ContinueChosen -= OnContinueChosen;
        }

        private void Start() => SelectFirst();

        private void Update()
        {
            bool saveOpen = savePanel != null && savePanel.IsOpen;
            bool settingsOpen = settingsPanel != null && settingsPanel.IsOpen;
            if (cancelAction != null && cancelAction.action.WasPressedThisFrame() && !started)
            {
                if (saveOpen) savePanel.Close();
                else if (settingsOpen) settingsPanel.Close();
            }
            // Seçim boşsa (_Boot'un EventSystem'i menüden sonra geldi ya da boşluğa tıklandı) klavye için ilk butonu seç
            bool idle = !saveOpen && !settingsOpen && !started && (creditsRoll == null || !creditsRoll.IsPlaying);
            if (idle && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null) SelectFirst();
        }

        private void Begin(GameEventSO request)
        {
            if (started || request == null) return;
            started = true;
            foreach (Button button in new[] { startButton, saveButton, settingsButton, creditsButton, quitButton })
                if (button != null) button.interactable = false;
            if (savePanel != null) savePanel.Lock();
            request.Raise();
        }

        private void OnContinueChosen() => Begin(continueRequested);

        private void OpenSave()
        {
            if (savePanel != null && !started) savePanel.Open();
        }

        private void OnSaveClosed()
        {
            if (saveButton != null && !started) saveButton.Select();
        }

        private void OpenSettings()
        {
            if (settingsPanel != null && !started) settingsPanel.Open();
        }

        private void OnSettingsClosed()
        {
            if (settingsButton != null) settingsButton.Select();
        }

        private void PlayCredits()
        {
            if (creditsRoll == null || started) return;
            if (settingsPanel != null) settingsPanel.Close();
            if (savePanel != null) savePanel.Close();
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
    }
}
