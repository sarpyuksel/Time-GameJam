using System;
using Jam.Core.Events;
using Jam.Core.State;
using Jam.Office3D.Interactables;
using TMPro;
using UnityEngine;

namespace Jam.Office3D.Director
{
    /// <summary>
    /// Ekranın üstünde "ne yapmalıyım" yazısı ve sıradaki görevin üstünde süzülen işaret.
    /// A1_Chores'ta sıradaki bitmemiş görevi gösterir (yazı + işaret); diğer beat'lerde beats listesindeki yazıyı (işaretsiz).
    /// Metinler Inspector'dan gelir.
    /// </summary>
    public sealed class ObjectiveGuide : MonoBehaviour
    {
        [Serializable]
        private struct ChoreStep
        {
            public ChoreInteractable chore;
            public string objective;
            public Vector3 markerOffset;
        }

        [Serializable]
        private struct BeatStep
        {
            public StoryBeat beat;
            public string objective;
        }

        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private StoryBeatEventSO beatChanged;
        [SerializeField] private ChoreStep[] chores;
        [SerializeField] private BeatStep[] beats;
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Transform marker;
        [SerializeField] private float bobHeight = 0.06f;
        [SerializeField] private float bobSpeed = 2.5f;
        [SerializeField] private float spinSpeed = 90f;

        private Vector3 markerBase;

        private void Awake()
        {
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (beatChanged == null) Debug.LogError($"{name}: beatChanged atanmamış", this);
            if (panel == null || label == null) Debug.LogError($"{name}: panel / label atanmamış", this);
            chores ??= new ChoreStep[0];
            beats ??= new BeatStep[0];
        }

        private void OnEnable()
        {
            if (beatChanged != null) beatChanged.Raised += OnBeatChanged;
            foreach (ChoreStep step in chores) if (step.chore != null) step.chore.Completed.AddListener(OnChoreCompleted);
            Refresh();
        }

        private void OnDisable()
        {
            if (beatChanged != null) beatChanged.Raised -= OnBeatChanged;
            foreach (ChoreStep step in chores) if (step.chore != null) step.chore.Completed.RemoveListener(OnChoreCompleted);
        }

        private void OnBeatChanged(StoryBeat beat) => Refresh();
        private void OnChoreCompleted(ChoreInteractable chore) => Refresh();

        private void Refresh()
        {
            StoryBeat beat = timeline != null ? timeline.CurrentBeat : StoryBeat.None;
            string text = null;
            Transform target = null;
            Vector3 offset = Vector3.zero;

            if (beat == StoryBeat.A1_Chores)
            {
                foreach (ChoreStep step in chores)
                {
                    if (step.chore == null || step.chore.IsDone) continue;
                    text = step.objective;
                    target = step.chore.transform;
                    offset = step.markerOffset;
                    break;
                }
            }
            else
            {
                foreach (BeatStep step in beats) if (step.beat == beat) text = step.objective;
            }

            if (panel != null) panel.SetActive(!string.IsNullOrEmpty(text));
            if (label != null) label.text = text ?? string.Empty;
            if (marker == null) return;
            marker.gameObject.SetActive(target != null);
            if (target != null) markerBase = target.position + offset;
        }

        private void Update()
        {
            if (marker == null || !marker.gameObject.activeSelf) return;
            marker.position = markerBase + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
            marker.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        }
    }
}
