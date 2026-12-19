using System.Collections;
using UnityEngine;

namespace Jam.Cassettes2D.C4
{
    /// <summary>
    /// Yakalanınca kısa bekleyip kaseti baştan başlatır (eski sürümdeki sahne yeniden yükleme yerine).
    /// Sahne yeniden yüklenmez: additive kaset sahnesi ve _Boot etkilenmez.
    /// </summary>
    public sealed class C4Session : MonoBehaviour
    {
        [SerializeField] private C4PlayerController player;
        [SerializeField] private C4ShadowRecorder recorder;
        [SerializeField] private C4Target target;
        [SerializeField] private Transform startPoint;
        [SerializeField] private float restartDelay = 1.25f;

        private Coroutine restartRoutine;

        private void Awake()
        {
            if (player == null) Debug.LogError($"{name}: player atanmamış", this);
            if (recorder == null) Debug.LogError($"{name}: recorder atanmamış", this);
            if (target == null) Debug.LogError($"{name}: target atanmamış", this);
            if (startPoint == null) Debug.LogError($"{name}: startPoint atanmamış", this);
        }

        private void OnEnable()
        {
            if (player != null) player.Caught += OnCaught;
        }

        private void OnDisable()
        {
            if (player != null) player.Caught -= OnCaught;
            restartRoutine = null;
        }

        private void OnCaught()
        {
            if (restartRoutine == null) restartRoutine = StartCoroutine(RestartRoutine());
        }

        private IEnumerator RestartRoutine()
        {
            yield return new WaitForSecondsRealtime(restartDelay);
            recorder.ResetAll();
            target.ResetProgress();
            player.ResetTo(startPoint.position, startPoint.eulerAngles.y);
            restartRoutine = null;
        }
    }
}
