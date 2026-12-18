// GEÇİCİ GEÇİŞ BİLEŞENİ: S-05b'de B-04 Room/Checkpoint sistemine bağlanacak.
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Oyuncuyu (Player2D) hedef noktaya ışınlar (oda çıkışı veya çukur kurtarma).
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class C3RoomPortal : MonoBehaviour
    {
        [SerializeField] private Transform destination;
        [SerializeField] private AudioCueSO portalSfx;
        [SerializeField] private AudioCueEventSO playSfx;
        [SerializeField] private float cooldownSeconds = 0.25f;

        private int playerLayer;
        private float nextUseTime;

        private void Awake()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
            playerLayer = LayerMask.NameToLayer("Player2D");
            if (destination == null) Debug.LogError($"{name}: destination atanmamış", this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (destination == null || Time.time < nextUseTime) return;
            if (other == null || playerLayer < 0 || other.gameObject.layer != playerLayer) return;

            nextUseTime = Time.time + cooldownSeconds;
            Vector3 targetPos = destination.position;
            Rigidbody2D rb = other.attachedRigidbody;
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
                rb.position = targetPos;
                rb.transform.position = targetPos;
            }
            else
            {
                other.transform.position = targetPos;
            }

            if (portalSfx != null && playSfx != null) playSfx.Raise(portalSfx);
        }
    }
}
