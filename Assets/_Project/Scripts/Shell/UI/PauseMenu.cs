using Jam.Core.State;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Jam.Shell
{
    /// <summary>
    /// Esc menüsü (B-07, _Boot, Sort Order 300). Time.timeScale'i değiştiren TEK yer (CLAUDE.md §1.9).
    /// Açılır: beat None değil (ana menü) ve A3_Ending değil (final videosu). Aç: timeScale 0, InputLock, paused snapshot
    /// (mikser yoksa dinleyici sesi kısılır), imleç serbest. Kapat: tersi. Esc ayar paneli açıkken önce paneli kapatır.
    /// </summary>
    public sealed class PauseMenu : MonoBehaviour
    {
        [SerializeField] private InputActionReference pauseAction;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private AudioSettingsPanel settingsPanel;
        [SerializeField] private AudioMixerSnapshot normal;
        [SerializeField] private AudioMixerSnapshot paused;
        [SerializeField, Range(0f, 1f)] private float pausedVolumeWithoutMixer = 0.5f;

        private bool isOpen;
        private float listenerVolume = 1f;
        private CursorLockMode cursorLock;
        private bool cursorVisible;

        public bool IsOpen => isOpen;

        private void Awake()
        {
            if (pauseAction == null) Debug.LogError($"{name}: pauseAction atanmamış (UI/Pause)", this);
            if (timeline == null || inputLock == null || group == null) Debug.LogError($"{name}: timeline/inputLock/group eksik", this);
            if (resumeButton != null) resumeButton.onClick.AddListener(Close);
            if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
            if (quitButton != null) quitButton.onClick.AddListener(Quit);
            Show(false);
        }

        private void OnEnable()
        {
            if (pauseAction != null) pauseAction.action.Enable();
            if (settingsPanel != null) settingsPanel.Closed += OnSettingsClosed;
        }

        private void OnDisable()
        {
            if (settingsPanel != null) settingsPanel.Closed -= OnSettingsClosed;
            Close(); // timeScale asla 0'da kalmasın
        }

        private void Update()
        {
            if (isOpen && resumeButton != null && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null
                && (settingsPanel == null || !settingsPanel.IsOpen)) resumeButton.Select();
            if (pauseAction == null || !pauseAction.action.WasPressedThisFrame()) return;
            if (!isOpen) { if (CanOpen()) Open(); }
            else if (settingsPanel != null && settingsPanel.IsOpen) settingsPanel.Close();
            else Close();
        }

        private bool CanOpen() => timeline != null && timeline.CurrentBeat != StoryBeat.None && timeline.CurrentBeat != StoryBeat.A3_Ending;

        public void Open()
        {
            if (isOpen) return;
            isOpen = true;
            cursorLock = Cursor.lockState;
            cursorVisible = Cursor.visible;
            Time.timeScale = 0f;
            if (inputLock != null) inputLock.Acquire(this);
            if (paused != null) paused.TransitionTo(0f);
            else { listenerVolume = AudioListener.volume; AudioListener.volume = listenerVolume * pausedVolumeWithoutMixer; }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Show(true);
            if (resumeButton != null) resumeButton.Select();
        }

        public void Close()
        {
            if (!isOpen) return;
            isOpen = false;
            if (settingsPanel != null) settingsPanel.Close();
            Show(false);
            Time.timeScale = 1f;
            if (paused == null) AudioListener.volume = listenerVolume;
            else if (normal != null) normal.TransitionTo(0f);
            Cursor.lockState = cursorLock;
            Cursor.visible = cursorVisible;
            if (inputLock != null) inputLock.Release(this); // FPS kontrolcüsü kilit açılınca imleci kendisi kilitler
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        }

        private void OpenSettings()
        {
            if (isOpen && settingsPanel != null) settingsPanel.Open();
        }

        private void OnSettingsClosed()
        {
            if (isOpen && settingsButton != null) settingsButton.Select();
        }

        private static void Quit()
        {
            Debug.Log("[Pause] Oyundan çıkış (Editor'da oyun kapanmaz)");
            Application.Quit();
        }

        private void Show(bool visible)
        {
            if (group == null) return;
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
        }
    }
}
