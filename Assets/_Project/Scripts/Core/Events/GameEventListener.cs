using UnityEngine;
using UnityEngine.Events;

namespace Jam.Core.Events
{
    /// <summary>
    /// Kod yazmadan, Inspector'dan bir parametresiz kanala tepki bağlamak için (ör. Faruk bir objeyi açıp kapatır).
    /// </summary>
    public sealed class GameEventListener : MonoBehaviour
    {
        [SerializeField] private GameEventSO channel;
        [SerializeField] private UnityEvent response;

        private void Awake()
        {
            if (channel == null) Debug.LogError($"{name}: channel atanmamış", this);
        }

        private void OnEnable()
        {
            if (channel != null) channel.Raised += OnRaised;
        }

        private void OnDisable()
        {
            if (channel != null) channel.Raised -= OnRaised;
        }

        private void OnRaised()
        {
            response?.Invoke();
        }
    }
}
