using Jam.Core.Data;
using UnityEngine;

namespace Jam.Core.State
{
    /// <summary>Beat yardımcıları. CassetteId 1..3 için çalışır.</summary>
    public static class StoryBeats
    {
        public static StoryBeat Ready(CassetteId id)
        {
            if (id == CassetteId.None)
            {
                Debug.LogError("[StoryBeats] CassetteId.None için beat yok");
                return StoryBeat.None;
            }
            return (StoryBeat)(30 + 10 * (int)id);
        }

        public static StoryBeat Playing(CassetteId id)
        {
            var ready = Ready(id);
            return ready == StoryBeat.None ? StoryBeat.None : ready + 1;
        }

        public static StoryBeat Return(CassetteId id)
        {
            var ready = Ready(id);
            return ready == StoryBeat.None ? StoryBeat.None : ready + 2;
        }

        /// <summary>Beat'e göre hayaletin davranış evresi (ARCHITECTURE §5.3 tablosu).</summary>
        public static GhostStage GhostStageOf(StoryBeat b)
        {
            if (b == StoryBeat.A3_Ending) return GhostStage.Hidden;
            if (b == StoryBeat.A3_Confrontation) return GhostStage.Waiting;
            if (b >= StoryBeat.A2_C2_Return) return GhostStage.Support;
            if (b >= StoryBeat.A2_C1_Return) return GhostStage.Silent;
            if (b >= StoryBeat.A1_Chores) return GhostStage.Fear;
            return GhostStage.Hidden;
        }

        /// <summary>Ödülü masaya gelmiş kaset sayısı (0..3).</summary>
        public static int CompletedCassettes(StoryBeat b)
        {
            if (b >= Return(CassetteId.Archaeology)) return 3;
            if (b >= Return(CassetteId.Painting)) return 2;
            if (b >= Return(CassetteId.Basketball)) return 1;
            return 0;
        }
    }
}
