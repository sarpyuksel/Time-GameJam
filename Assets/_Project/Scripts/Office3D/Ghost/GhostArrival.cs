using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Office3D.Ghost
{
    /// <summary>
    /// Hayaletin gelişi: beat canlı olarak arrivalBeat'e geçince (kayıttan yüklemede değil) figür oyuncunun
    /// distance metre önünde, ona bakarak belirir; conversationId (hayaletin emri) bitince kaybolur.
    /// </summary>
    public sealed class GhostArrival : MonoBehaviour
    {
        [SerializeField] private StoryBeatEventSO beatChanged;
        [SerializeField] private StringEventSO dialogueFinished;
        [SerializeField] private StoryBeat arrivalBeat = StoryBeat.A2_C1_Ready;
        [SerializeField] private string conversationId;
        [SerializeField] private GameObject figure;
        [SerializeField] private Transform playerCamera;
        [SerializeField] private float distance = 2.6f;

        private void Awake()
        {
            if (beatChanged == null) Debug.LogError($"{name}: beatChanged atanmamış", this);
            if (dialogueFinished == null) Debug.LogError($"{name}: dialogueFinished atanmamış", this);
            if (figure == null) Debug.LogError($"{name}: figure atanmamış", this);
            if (playerCamera == null) Debug.LogError($"{name}: playerCamera atanmamış", this);
            if (figure != null) figure.SetActive(false);
        }

        private void OnEnable()
        {
            if (beatChanged != null) beatChanged.Raised += OnBeatChanged;
            if (dialogueFinished != null) dialogueFinished.Raised += OnDialogueFinished;
        }

        private void OnDisable()
        {
            if (beatChanged != null) beatChanged.Raised -= OnBeatChanged;
            if (dialogueFinished != null) dialogueFinished.Raised -= OnDialogueFinished;
            if (figure != null) figure.SetActive(false);
        }

        private void OnBeatChanged(StoryBeat beat)
        {
            if (beat != arrivalBeat || figure == null || playerCamera == null) return;
            Vector3 forward = playerCamera.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
            forward.Normalize();
            Vector3 feet = playerCamera.position + forward * distance;
            feet.y = figure.transform.position.y;
            figure.transform.SetPositionAndRotation(feet, Quaternion.LookRotation(-forward));
            figure.SetActive(true);
        }

        private void OnDialogueFinished(string id)
        {
            if (id == conversationId && figure != null) figure.SetActive(false);
        }
    }
}
