using UnityEngine;
using UnityEngine.Audio;

namespace Jam.Core.Data
{
    [CreateAssetMenu(menuName = "Jam/Audio/Audio Cue", fileName = "CUE_")]
    public sealed class AudioCueSO : ScriptableObject
    {
        [field: SerializeField] public AudioClip[] Clips { get; private set; }
        [field: SerializeField, Range(0f, 1f)] public float Volume { get; private set; } = 1f;
        [field: SerializeField] public Vector2 PitchRange { get; private set; } = Vector2.one; // (1,1) = sabit
        [field: SerializeField] public bool Loop { get; private set; }
        [field: SerializeField] public AudioMixerGroup Output { get; private set; }

        /// <summary>Rastgele klip seçer. Klip yoksa null.</summary>
        public AudioClip PickClip()
        {
            if (Clips == null || Clips.Length == 0) return null;
            return Clips[Random.Range(0, Clips.Length)];
        }

        /// <summary>PitchRange içinden rastgele pitch seçer.</summary>
        public float PickPitch()
        {
            return Random.Range(PitchRange.x, PitchRange.y);
        }
    }
}
