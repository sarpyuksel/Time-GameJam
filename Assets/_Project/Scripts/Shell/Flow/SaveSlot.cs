using Jam.Core.State;
using UnityEngine;

namespace Jam.Shell
{
    /// <summary>
    /// Tek kayıt yuvası: oyuncunun ulaştığı son hikâye noktası (StoryBeat) PlayerPrefs'te tutulur. Ofis her beat'ten
    /// doğru kurulabildiği için (OfficeDirector.ApplyBeat idempotent) beat yeterli. Kasetin içi kaydedilmez: kaset
    /// oynanırken çıkılırsa kayıt o kasetin "hazır" noktasıdır, devam edince kaset masada bekler.
    /// </summary>
    public static class SaveSlot
    {
        private const string BeatKey = "Jam.Save.Beat";

        public static bool HasSave => Load() != StoryBeat.None;

        public static StoryBeat Load()
        {
            var beat = (StoryBeat)PlayerPrefs.GetInt(BeatKey, (int)StoryBeat.None);
            return System.Enum.IsDefined(typeof(StoryBeat), beat) ? beat : StoryBeat.None;
        }

        public static void Save(StoryBeat beat)
        {
            StoryBeat savable = Savable(beat);
            if (savable == StoryBeat.None || savable == Load()) return;
            PlayerPrefs.SetInt(BeatKey, (int)savable);
            PlayerPrefs.Save();
        }

        public static void Clear()
        {
            PlayerPrefs.DeleteKey(BeatKey);
            PlayerPrefs.Save();
        }

        /// <summary>Kayda yazılacak beat: kaset oynanıyorsa (x1) o kasetin hazır noktası (x0); final ve öncesi yok.</summary>
        public static StoryBeat Savable(StoryBeat beat)
        {
            if (beat < StoryBeat.A1_Elevator || beat >= StoryBeat.A3_Ending) return StoryBeat.None;
            if ((int)beat % 10 == 1) return beat - 1;
            return beat;
        }
    }
}
