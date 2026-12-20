using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Shell
{
    /// <summary>
    /// Otomatik kayıt (_Boot): her beat değişiminde SaveSlot'a yazar; finale (A3_Ending) gelince kaydı siler, böylece
    /// oyun bitince ana menüdeki Kayıt çekmecesi boş görünür. Yeni oyun ilk beat'te eski kaydın üstüne yazar.
    /// </summary>
    public sealed class SaveRecorder : MonoBehaviour
    {
        [SerializeField] private StoryBeatEventSO beatChanged;

        private void Awake()
        {
            if (beatChanged == null) Debug.LogError($"{name}: beatChanged (EVT_BeatChanged) atanmamış", this);
        }

        private void OnEnable() { if (beatChanged != null) beatChanged.Raised += OnBeat; }

        private void OnDisable() { if (beatChanged != null) beatChanged.Raised -= OnBeat; }

        private static void OnBeat(StoryBeat beat)
        {
            if (beat == StoryBeat.A3_Ending) SaveSlot.Clear();
            else SaveSlot.Save(beat);
        }
    }
}
