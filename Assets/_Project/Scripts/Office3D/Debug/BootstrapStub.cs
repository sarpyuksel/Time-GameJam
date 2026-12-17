using Jam.Core.State;
using UnityEngine;

namespace Jam.Office3D.Diagnostics
{
    /// <summary>
    /// GEÇİCİ: GameBootstrap (_Boot, Bilge) gelene kadar Office doğrudan açılınca hikâyeyi başlatır:
    /// beat hâlâ None ise TimelineStateSO.EditorStartBeat'e ayarlar ve InputLock'u sıfırlar.
    /// GameBootstrap sahneye gelince bu bileşeni KAPAT (enabled = false).
    /// </summary>
    public sealed class BootstrapStub : MonoBehaviour
    {
        [SerializeField] private TimelineStateSO timeline;
        [SerializeField] private InputLockSO inputLock;

        private void Awake()
        {
            if (timeline == null) Debug.LogError($"{name}: timeline atanmamış", this);
            if (inputLock == null) Debug.LogError($"{name}: inputLock atanmamış", this);
        }

        private void Start()
        {
            if (timeline == null || timeline.CurrentBeat != StoryBeat.None) return;
            if (inputLock != null) inputLock.ResetRuntime();
            timeline.ResetRuntime(timeline.EditorStartBeat);
            Debug.Log($"[BootstrapStub] GameBootstrap yok; beat = {timeline.EditorStartBeat}", this);
        }
    }
}
