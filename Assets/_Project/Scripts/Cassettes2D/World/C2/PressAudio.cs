using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>Baskı oyununun sesleri (B-06): baskı, yanlış baskı, teslim, temiz teslim. Ses asset'i boşsa sessiz geçer.</summary>
    public sealed class PressAudio : MonoBehaviour
    {
        [SerializeField] private PressGame game;
        [SerializeField] private AudioCueEventSO playSfx;
        [SerializeField] private AudioCueSO stampSfx;
        [SerializeField] private AudioCueSO wrongSfx;
        [SerializeField] private AudioCueSO deliverSfx;
        [SerializeField] private AudioCueSO cleanSfx;

        private void Awake()
        {
            if (game == null) Debug.LogError($"{name}: PressGame atanmamış", this);
            if (playSfx == null) Debug.LogError($"{name}: EVT_PlaySfx atanmamış", this);
        }

        private void OnEnable()
        {
            if (game == null) return;
            game.Stamped += OnStamped;
            game.Rejected += OnRejected;
            game.Delivered += OnDelivered;
        }

        private void OnDisable()
        {
            if (game == null) return;
            game.Stamped -= OnStamped;
            game.Rejected -= OnRejected;
            game.Delivered -= OnDelivered;
        }

        private void OnStamped(int _) => Play(stampSfx);
        private void OnRejected(PressLayer _) => Play(wrongSfx);
        private void OnDelivered(PressResult result) => Play(result.Clean ? cleanSfx : deliverSfx);

        private void Play(AudioCueSO cue)
        {
            if (cue != null && playSfx != null) playSfx.Raise(cue);
        }
    }
}
