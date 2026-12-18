using Jam.Core.Events;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Bir kaset odası (B-04). Oyuncu odanın trigger'ına girince PlayerRespawner'a "aktif oda benim" der.
    /// Room'lar birbirini bilmez: eski odanın Deactivate()'ini PlayerRespawner çağırır.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class Room : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera roomCamera;
        [SerializeField] private Checkpoint entryCheckpoint;
        [Tooltip("İlk girişte VHS köşe yazısı olarak görünür (ör. \"PLAY ▶ ISINMA\").")]
        [SerializeField] private string roomTitle;
        [SerializeField] private StringEventSO osdTextRequested;
        [Tooltip("IRoomResettable uygulayan bileşenler (düşmanlar, şut saati...).")]
        [SerializeField] private MonoBehaviour[] resettables;
        [SerializeField] private int activePriority = 20;
        [SerializeField] private int inactivePriority = 0;
        [Tooltip("Oyuncu odaya her girdiğinde (K1 Oda 3: ShotClock.StartClock).")]
        [SerializeField] private UnityEvent onEntered;

        private bool visited;

        public Checkpoint EntryCheckpoint => entryCheckpoint;
        public bool IsActive { get; private set; }

        private void Awake()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;

            if (roomCamera == null) Debug.LogError($"{name}: roomCamera atanmamış", this);
            if (entryCheckpoint == null) Debug.LogError($"{name}: entryCheckpoint atanmamış", this);
            if (osdTextRequested == null) Debug.LogError($"{name}: EVT_OsdTextRequested atanmamış", this);

            if (resettables != null)
            {
                for (int i = 0; i < resettables.Length; i++)
                    if (resettables[i] != null && !(resettables[i] is IRoomResettable))
                        Debug.LogError($"{name}: {resettables[i].name} ({resettables[i].GetType().Name}) IRoomResettable değil", this);
            }

            if (roomCamera != null) roomCamera.Priority = inactivePriority;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!PlayerRespawner.TryFrom(other, out PlayerRespawner respawner)) return;
            if (respawner.ActiveRoom != this) respawner.SetActiveRoom(this);
        }

        /// <summary>PlayerRespawner çağırır.</summary>
        public void Activate()
        {
            if (IsActive) return;
            IsActive = true;
            if (roomCamera != null) roomCamera.Priority = activePriority;

            if (!visited)
            {
                visited = true;
                if (osdTextRequested != null && !string.IsNullOrEmpty(roomTitle)) osdTextRequested.Raise(roomTitle);
            }
            onEntered?.Invoke();
        }

        /// <summary>PlayerRespawner, aktif oda değişirken eski odaya çağırır.</summary>
        public void Deactivate()
        {
            if (!IsActive) return;
            IsActive = false;
            if (roomCamera != null) roomCamera.Priority = inactivePriority;
        }

        /// <summary>İlk ziyaret mi? (PlayerRespawner checkpoint'i yalnız ilk girişte odanın girişine taşır.)</summary>
        public bool WasVisited => visited;

        public void ResetRoom()
        {
            if (resettables == null) return;
            for (int i = 0; i < resettables.Length; i++)
                if (resettables[i] is IRoomResettable r) r.ResetRoom();
        }
    }
}
