using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Dondurulabilir dünya objesi (B-04). Donunca Kinematic olur, hızı sıfırlanır ve Ground2D layer'ına geçer.
    /// Çözülünce önceki gövde tipi, hız ve layer geri yüklenir.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class Freezable : MonoBehaviour
    {
        [SerializeField] private BoolEventSO freezeToggled;

        [Tooltip("Donunca atanacak layer (Ground2D = 7).")]
        [SerializeField] private int frozenLayer = 7;

        [Tooltip("Çözülünce atanacak layer (Freezable2D = 9).")]
        [SerializeField] private int unfrozenLayer = 9;

        private Rigidbody2D body;
        private bool frozen;
        private RigidbodyType2D savedBodyType;
        private Vector2 savedVelocity;
        private float savedAngularVelocity;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            if (freezeToggled == null) Debug.LogError($"{name}: EVT_TimeFreezeToggled atanmamış", this);
        }

        private void OnEnable()
        {
            if (freezeToggled != null) freezeToggled.Raised += OnFreezeToggled;
        }

        private void OnDisable()
        {
            if (freezeToggled != null) freezeToggled.Raised -= OnFreezeToggled;
        }

        private void OnFreezeToggled(bool shouldFreeze)
        {
            if (shouldFreeze == frozen) return;

            if (shouldFreeze) Freeze();
            else Unfreeze();
        }

        private void Freeze()
        {
            savedBodyType = body.bodyType;
            savedVelocity = body.linearVelocity;
            savedAngularVelocity = body.angularVelocity;

            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            body.bodyType = RigidbodyType2D.Kinematic;
            gameObject.layer = frozenLayer;
            frozen = true;
        }

        private void Unfreeze()
        {
            body.bodyType = savedBodyType;
            body.linearVelocity = savedVelocity;
            body.angularVelocity = savedAngularVelocity;
            gameObject.layer = unfrozenLayer;
            frozen = false;
        }
    }
}
