using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Checkpoint (B-04). Oyuncu değince PlayerRespawner'a kendini bildirir, görseli aktif olur, onActivated çalışır
    /// (K2'de terebentin doldurma buraya bağlanır). Trigger collider bu objede olmalı.
    /// </summary>
    public sealed class Checkpoint : MonoBehaviour
    {
        [SerializeField] private Transform spawnPoint;
        [Tooltip("Opsiyonel görsel (K1 forma askısı).")]
        [SerializeField] private SpriteRenderer visual;
        [Tooltip("Opsiyonel: aktifken gösterilecek sprite. Boşsa yalnız renk değişir.")]
        [SerializeField] private Sprite activeSprite;
        [SerializeField] private Color inactiveTint = new Color(0.55f, 0.55f, 0.55f, 1f);
        [SerializeField] private UnityEvent onActivated;

        private Sprite inactiveSprite;

        public Vector2 SpawnPosition => spawnPoint != null ? (Vector2)spawnPoint.position : (Vector2)transform.position;

        private void Awake()
        {
            if (spawnPoint == null) Debug.LogError($"{name}: spawnPoint atanmamış", this);
            if (visual != null)
            {
                inactiveSprite = visual.sprite;
                visual.color = inactiveTint;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!PlayerRespawner.TryFrom(other, out PlayerRespawner respawner)) return;
            if (respawner.CurrentCheckpoint == this) return;
            respawner.SetCheckpoint(this);
        }

        /// <summary>PlayerRespawner çağırır: aktif olunca true, başka checkpoint aktif olunca false.</summary>
        public void SetActiveVisual(bool active)
        {
            if (visual != null)
            {
                visual.color = active ? Color.white : inactiveTint;
                if (activeSprite != null) visual.sprite = active ? activeSprite : inactiveSprite;
                if (active)
                {
                    visual.transform.DOKill(true);
                    visual.transform.DOPunchScale(Vector3.one * 0.25f, 0.25f, 6, 0.5f).SetLink(gameObject);
                }
            }
            if (active) onActivated?.Invoke();
        }
    }
}
