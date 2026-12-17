using Jam.Core.Data;
using UnityEngine;

namespace Jam.Core.Events
{
    /// <summary>Raise(null) müzik kanalında "müziği kıs" anlamına gelir.</summary>
    [CreateAssetMenu(menuName = "Jam/Events/Audio Cue Event", fileName = "EVT_")]
    public sealed class AudioCueEventSO : GameEventSO<AudioCueSO> { }
}
