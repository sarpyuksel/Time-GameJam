using System.Collections;
using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Shell
{
    /// <summary>
    /// Sahne akışı (B-03): menü → ofis, ofis ↔ kaset (ARCHITECTURE §7.1/§7.2), final → menü. AdvanceTo çağırabilen 2. yönetmen.
    /// Aynı anda tek geçiş: meşgulken gelen istek uyarıyla yok sayılır. Geçiş boyunca input kilitli.
    /// </summary>
    public sealed class SceneFlowController : MonoBehaviour
    {
        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private GameBootstrap bootstrap;
        [SerializeField] private VhsTransition vhs;
        [SerializeField] private GameEventSO newGameRequested;
        [SerializeField] private GameEventSO gameFinished;
        [SerializeField] private GameEventSO creditsRequested;
        [SerializeField] private CassetteEventSO cassetteEnterRequested;
        [SerializeField] private CassetteEventSO cassetteCompleted;
        [SerializeField] private BoolEventSO officeActiveChanged;
        [SerializeField] private FloatEventSO timeWarp;
        [SerializeField] private AudioCueEventSO playMusic;
        [SerializeField] private AudioCueSO officeMusic;
        [SerializeField] private AudioCueSO menuMusic;
        [SerializeField] private float insertWarpPitch = 0.6f;

        private CassetteDefinitionSO currentCassette;
        private FlowSteps steps;
        private bool busy;

        private void Awake()
        {
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (inputLock == null) Debug.LogError($"{name}: inputLock atanmamış", this);
            if (vhs == null) Debug.LogWarning($"{name}: vhs atanmamış — geçişler efektsiz olur", this);
            steps = new FlowSteps(timeline, vhs, officeActiveChanged, timeWarp, playMusic);
        }

        private void OnEnable()
        {
            if (newGameRequested != null) newGameRequested.Raised += OnNewGame;
            if (gameFinished != null) gameFinished.Raised += OnGameFinished;
            if (cassetteEnterRequested != null) cassetteEnterRequested.Raised += OnCassetteEnter;
            if (cassetteCompleted != null) cassetteCompleted.Raised += OnCassetteCompleted;
        }

        private void OnDisable()
        {
            if (newGameRequested != null) newGameRequested.Raised -= OnNewGame;
            if (gameFinished != null) gameFinished.Raised -= OnGameFinished;
            if (cassetteEnterRequested != null) cassetteEnterRequested.Raised -= OnCassetteEnter;
            if (cassetteCompleted != null) cassetteCompleted.Raised -= OnCassetteCompleted;
            Unlock();
        }

        public void AdoptCassette(CassetteDefinitionSO cassette) => currentCassette = cassette;

        public void AdoptOffice() => currentCassette = null;

        public void LoadMainMenu() => Run(MainMenuRoutine(), "ana menü");

        private void OnNewGame() => Run(NewGameRoutine(), "yeni oyun");
        private void OnGameFinished() => Run(FinalRoutine(), "final");
        private void OnCassetteEnter(CassetteDefinitionSO cassette) => Run(EnterRoutine(cassette), "kasete giriş");
        private void OnCassetteCompleted(CassetteDefinitionSO cassette) => Run(ReturnRoutine(cassette != null ? cassette : currentCassette), "kasetten dönüş");

        private void Run(IEnumerator routine, string what)
        {
            if (busy) { Debug.LogWarning($"[SceneFlow] Geçiş sürerken '{what}' isteği yok sayıldı", this); return; }
            if (!isActiveAndEnabled) return;
            StartCoroutine(Guarded(routine));
        }

        private IEnumerator Guarded(IEnumerator routine)
        {
            busy = true;
            Lock();
            yield return routine;
            Unlock();
        }

        private void Unlock()
        {
            if (busy && inputLock != null) inputLock.Release(this);
            busy = false;
        }

        private void Lock() { if (inputLock != null) inputLock.Acquire(this); }

        // --- Akışlar (adımlar FlowSteps'te) ---
        private IEnumerator NewGameRoutine()
        {
            yield return steps.Insert();
            yield return SceneOps.Unload(SceneNames.MainMenu);
            bootstrap.ResetStory();
            Lock(); // ResetStory kilidi sıfırladı; geçiş bitene kadar yeniden kilitle
            yield return steps.OpenOffice();
            timeline.AdvanceTo(StoryBeat.A1_Elevator);
            yield return steps.Reveal(officeMusic);
        }

        private IEnumerator EnterRoutine(CassetteDefinitionSO cassette)
        {
            if (cassette == null) { Debug.LogError("[SceneFlow] Kasete giriş: kaset null", this); yield break; }
            currentCassette = cassette;
            yield return steps.EnterCassette(cassette, insertWarpPitch);
        }

        private IEnumerator ReturnRoutine(CassetteDefinitionSO cassette)
        {
            if (cassette == null) { Debug.LogError("[SceneFlow] Kasetten dönüş: hangi kaset bilinmiyor", this); yield break; }
            currentCassette = null;
            yield return steps.ReturnFromCassette(cassette, officeMusic);
        }

        private IEnumerator FinalRoutine()
        {
            yield return steps.Insert();
            yield return SceneOps.Unload(SceneNames.Office);
            yield return MainMenuRoutine();
            if (creditsRequested != null) creditsRequested.Raise();
        }

        private IEnumerator MainMenuRoutine()
        {
            yield return SceneOps.Load(SceneNames.MainMenu);
            SceneOps.SetActive(SceneNames.MainMenu);
            bootstrap.ResetStory();
            Lock();
            yield return steps.Reveal(menuMusic);
        }
    }
}
