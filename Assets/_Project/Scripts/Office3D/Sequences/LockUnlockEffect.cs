using System.Collections;
using Jam.Core.State;
using Jam.Office3D.Director;
using UnityEngine;

namespace Jam.Office3D.Sequences
{
    /// <summary>Kasetten dönüş sekansının son adımı (S-07): kilit panelinde bir lamba daha yeşile döner (kaset = anahtar).</summary>
    public sealed class LockUnlockEffect : SequenceEffect
    {
        [SerializeField] private LockPanel lockPanel;
        [SerializeField] private TimelineStateSO timeline;

        private void Awake()
        {
            if (lockPanel == null) Debug.LogError($"{name}: lockPanel atanmamış", this);
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
        }

        public override IEnumerator Run()
        {
            if (lockPanel == null || timeline == null) yield break;
            lockPanel.Unlock(StoryBeats.CompletedCassettes(timeline.CurrentBeat));
            yield return new WaitForSeconds(lockPanel.UnlockSeconds);
        }
    }
}
