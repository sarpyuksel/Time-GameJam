using System.Collections.Generic;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Office3D.Director
{
    /// <summary>
    /// Kasete girilince ofisi askıya alır (EVT_OfficeActiveChanged = false): listedeki bileşenleri (FPS, etkileşim,
    /// kamera, AudioListener, RetroScreen canvas'ı) kapatır ve OfficeRoot altındaki TÜM AudioSource'ları susturur.
    /// true gelince hepsini eski haline döndürür. Kaynaklar her askıya almada yeniden taranır (ARCHITECTURE §6.1).
    /// </summary>
    public sealed class OfficeSceneRoot : MonoBehaviour
    {
        [SerializeField] private BoolEventSO officeActiveChanged;
        [SerializeField] private Transform audioRoot;
        [SerializeField] private Behaviour[] disableWhileSuspended;

        private readonly Dictionary<AudioSource, bool> savedMute = new Dictionary<AudioSource, bool>();
        private readonly Dictionary<Behaviour, bool> savedEnabled = new Dictionary<Behaviour, bool>();
        private bool suspended;

        private void Awake()
        {
            if (officeActiveChanged == null) Debug.LogError($"{name}: officeActiveChanged atanmamış", this);
            if (audioRoot == null) Debug.LogError($"{name}: audioRoot (OfficeRoot) atanmamış", this);
            if (disableWhileSuspended == null || disableWhileSuspended.Length == 0)
                Debug.LogError($"{name}: disableWhileSuspended boş", this);
        }

        private void OnEnable()
        {
            if (officeActiveChanged != null) officeActiveChanged.Raised += OnOfficeActiveChanged;
        }

        private void OnDisable()
        {
            if (officeActiveChanged != null) officeActiveChanged.Raised -= OnOfficeActiveChanged;
            if (suspended) Resume();
        }

        private void OnOfficeActiveChanged(bool active)
        {
            if (active && suspended) Resume();
            else if (!active && !suspended) Suspend();
        }

        private void Suspend()
        {
            suspended = true;
            savedEnabled.Clear();
            foreach (Behaviour behaviour in disableWhileSuspended)
            {
                if (behaviour == null) continue;
                savedEnabled[behaviour] = behaviour.enabled;
                behaviour.enabled = false;
            }

            savedMute.Clear();
            if (audioRoot == null) return;
            foreach (AudioSource source in audioRoot.GetComponentsInChildren<AudioSource>(true))
            {
                savedMute[source] = source.mute;
                source.mute = true;
            }
        }

        private void Resume()
        {
            suspended = false;
            foreach (KeyValuePair<Behaviour, bool> pair in savedEnabled)
            {
                if (pair.Key != null) pair.Key.enabled = pair.Value;
            }
            foreach (KeyValuePair<AudioSource, bool> pair in savedMute)
            {
                if (pair.Key != null) pair.Key.mute = pair.Value;
            }
            savedEnabled.Clear();
            savedMute.Clear();
        }
    }
}
