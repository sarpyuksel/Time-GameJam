using Jam.Core.Events;
using UnityEngine;

namespace Jam.Shell
{
    /// <summary>EVT_TimeWarp 1'den farklı bir değere DEĞİŞİNCE kısa VHS bozulması oynatır (zaman yeteneği hissi). B-03.</summary>
    public sealed class VhsGlitchOnTimeWarp : MonoBehaviour
    {
        [SerializeField] private FloatEventSO timeWarp;
        [SerializeField] private VhsTransition vhs;
        [SerializeField] private float glitchDuration = 0.15f;

        private float last = 1f;

        private void Awake()
        {
            if (timeWarp == null) Debug.LogError($"{name}: timeWarp atanmamış", this);
            if (vhs == null) Debug.LogError($"{name}: vhs atanmamış", this);
        }

        private void OnEnable()
        {
            if (timeWarp != null) timeWarp.Raised += OnTimeWarp;
        }

        private void OnDisable()
        {
            if (timeWarp != null) timeWarp.Raised -= OnTimeWarp;
        }

        private void OnTimeWarp(float value)
        {
            bool changed = !Mathf.Approximately(value, last);
            last = value;
            if (changed && !Mathf.Approximately(value, 1f) && vhs != null) vhs.PlayGlitch(glitchDuration);
        }
    }
}
