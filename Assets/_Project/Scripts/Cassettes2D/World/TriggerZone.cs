using UnityEngine;
using UnityEngine.Events;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Oyuncu bu trigger'a ilk girdiğinde onEntered çağrılır (oda reset'ine kadar bir kez).
    /// Örn. finalde pota katına çıkınca şut saatini başlatır.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class TriggerZone : MonoBehaviour, IRoomResettable
    {
        [SerializeField] private UnityEvent onEntered;

        private bool fired;

        private void Awake()
        {
            if (!TryGetComponent(out Collider2D col) || !col.isTrigger) Debug.LogError($"{name}: trigger Collider2D yok", this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (fired || !PlayerRespawner.TryFrom(other, out PlayerRespawner respawner) || respawner.IsDying) return;
            fired = true;
            onEntered?.Invoke();
        }

        public void ResetRoom() => fired = false;
    }
}
