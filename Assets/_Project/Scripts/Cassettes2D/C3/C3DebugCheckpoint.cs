// GEÇİCİ TEST BİLEŞENİ: B-04 Checkpoint gelince silinecek.
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Geçici test kayıt noktası. Oyuncu temas edince C3DebugMover'ın respawn noktasını günceller.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class C3DebugCheckpoint : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer indicator;
        [SerializeField] private Color activeColor = new Color(0.35f, 0.92f, 0.52f, 1f);
        [SerializeField] private AudioCueSO activateSfx;
        [SerializeField] private AudioCueEventSO playSfx;

        private int playerLayer;
        private bool activated;

        private void Awake()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
            playerLayer = LayerMask.NameToLayer("Player2D");
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other == null || playerLayer < 0 || other.gameObject.layer != playerLayer) return;

            C3DebugMover mover;
            if (!other.TryGetComponent(out mover))
            {
                if (other.attachedRigidbody == null || !other.attachedRigidbody.TryGetComponent(out mover))
                    return;
            }

            mover.SetRespawn(transform.position);
            if (activated) return;

            activated = true;
            if (indicator != null) indicator.color = activeColor;
            if (activateSfx != null && playSfx != null) playSfx.Raise(activateSfx);
        }
    }
}
