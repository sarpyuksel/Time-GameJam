using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Office3D.Sequences
{
    /// <summary>
    /// Kalıcı sonucu olan adım (lamba yanık, ödül masada). playBeat'ten SONRAKİ beat'lerde sonuç anında uygulanır,
    /// önceki beat'lerde geri alınır; playBeat'in kendisinde Run() oynar. Böylece ofis herhangi bir beat'ten açılsa
    /// doğru görünür (idempotent). Bu bileşen sonuç objesinin KENDİSİNDE durmamalı (kapalı obje dinleyemez).
    /// </summary>
    public abstract class BeatGatedEffect : SequenceEffect
    {
        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private StoryBeatEventSO beatChanged;
        [SerializeField] private StoryBeat playBeat;

        protected virtual void Awake()
        {
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (beatChanged == null) Debug.LogError($"{name}: beatChanged atanmamış", this);
            if (playBeat == StoryBeat.None) Debug.LogError($"{name}: playBeat atanmamış", this);
        }

        protected virtual void OnEnable()
        {
            if (beatChanged != null) beatChanged.Raised += Apply;
            if (timeline != null) Apply(timeline.CurrentBeat);
        }

        protected virtual void OnDisable()
        {
            if (beatChanged != null) beatChanged.Raised -= Apply;
        }

        private void Apply(StoryBeat beat)
        {
            if (beat > playBeat) SetFinal(true);
            else if (beat < playBeat) SetFinal(false);
        }

        /// <summary>Animasyonsuz kalıcı durum. Süren tween'i öldürmeli.</summary>
        protected abstract void SetFinal(bool on);
    }
}
