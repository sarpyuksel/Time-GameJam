using System;
using System.Collections;
using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Oyuncu prefab'ında (B-04). Aktif odayı ve checkpoint'i tutar; Kill() ile kısa "◀◀ REW" sonrası
    /// oda reset + son checkpoint'e ışınlama yapar. Toplam süre &lt; 1 sn.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerRespawner : MonoBehaviour
    {
        [SerializeField] private Player2DController player;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private StringEventSO osdTextRequested;
        [Tooltip("Ölümde köşede görünen yazı (ör. \"◀◀ REW\").")]
        [SerializeField] private string rewLabel;
        [SerializeField] private FloatEventSO timeWarp;
        [SerializeField] private float rewWarpPitch = 0.5f;
        [SerializeField] private float respawnDelay = 0.35f;
        [SerializeField] private AudioCueSO deathSfx;
        [SerializeField] private AudioCueEventSO playSfx;
        [Tooltip("Her ölümde odadan bağımsız sıfırlanan oyuncu bileşenleri (ör. BallThrower).")]
        [SerializeField] private MonoBehaviour[] playerResettables;

        private Rigidbody2D body;
        private Coroutine killRoutine;
        private Vector2 startPosition;

        public Room ActiveRoom { get; private set; }
        public Checkpoint CurrentCheckpoint { get; private set; }
        public bool IsDying => killRoutine != null;

        /// <summary>Aynı modül içi bildirim: ışınlama bitti, kontrol geri verildi.</summary>
        public event Action Respawned;

        /// <summary>Bir collider'ın sahibi oyuncu mu? (Rigidbody'si PlayerRespawner taşıyor mu)</summary>
        public static bool TryFrom(Collider2D other, out PlayerRespawner respawner)
        {
            respawner = null;
            Rigidbody2D rb = other != null ? other.attachedRigidbody : null;
            return rb != null && rb.TryGetComponent(out respawner);
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            startPosition = body.position;

            if (player == null) Debug.LogError($"{name}: Player2DController atanmamış", this);
            if (inputLock == null) Debug.LogError($"{name}: InputLockSO atanmamış", this);
            if (osdTextRequested == null) Debug.LogError($"{name}: EVT_OsdTextRequested atanmamış", this);
            if (timeWarp == null) Debug.LogError($"{name}: EVT_TimeWarp atanmamış", this);
            if (playSfx == null) Debug.LogError($"{name}: EVT_PlaySfx atanmamış", this);

            if (playerResettables != null)
            {
                for (int i = 0; i < playerResettables.Length; i++)
                    if (playerResettables[i] != null && !(playerResettables[i] is IRoomResettable))
                        Debug.LogError($"{name}: {playerResettables[i].name} IRoomResettable değil", this);
            }
        }

        private void OnDisable()
        {
            if (killRoutine == null) return;
            StopCoroutine(killRoutine);
            killRoutine = null;
            body.simulated = true;
            if (timeWarp != null) timeWarp.Raise(1f);
            if (inputLock != null) inputLock.Release(this);
        }

        public void SetActiveRoom(Room room)
        {
            if (room == null || room == ActiveRoom) return;

            bool firstVisit = !room.WasVisited;
            if (ActiveRoom != null) ActiveRoom.Deactivate();
            ActiveRoom = room;
            room.Activate();

            // Yalnız ilk girişte: ölünce önceki odaya değil bu odanın başına dönülsün.
            if (firstVisit && room.EntryCheckpoint != null) SetCheckpoint(room.EntryCheckpoint);
        }

        public void SetCheckpoint(Checkpoint checkpoint)
        {
            if (checkpoint == null || checkpoint == CurrentCheckpoint) return;
            if (CurrentCheckpoint != null) CurrentCheckpoint.SetActiveVisual(false);
            CurrentCheckpoint = checkpoint;
            checkpoint.SetActiveVisual(true);
        }

        /// <summary>Tehlike / düşman / süre bitti. Zaten ölüyorsa yok sayılır.</summary>
        public void Kill()
        {
            if (killRoutine != null || !isActiveAndEnabled) return;
            killRoutine = StartCoroutine(KillRoutine());
        }

        private IEnumerator KillRoutine()
        {
            if (inputLock != null) inputLock.Acquire(this);
            if (osdTextRequested != null && !string.IsNullOrEmpty(rewLabel)) osdTextRequested.Raise(rewLabel);
            if (timeWarp != null) timeWarp.Raise(rewWarpPitch);
            if (deathSfx != null && playSfx != null) playSfx.Raise(deathSfx);

            body.linearVelocity = Vector2.zero;
            body.simulated = false; // beklerken düşmeye / ikinci kez ölmeye devam etmesin

            yield return new WaitForSeconds(respawnDelay);

            if (ActiveRoom != null) ActiveRoom.ResetRoom();
            if (playerResettables != null)
                for (int i = 0; i < playerResettables.Length; i++)
                    if (playerResettables[i] is IRoomResettable r) r.ResetRoom();

            body.simulated = true;
            Vector2 target = CurrentCheckpoint != null ? CurrentCheckpoint.SpawnPosition : startPosition;
            if (CurrentCheckpoint == null) Debug.LogError($"{name}: checkpoint yok, başlangıç noktasına dönülüyor", this);
            if (player != null) player.Teleport(target);
            else body.position = target;

            if (timeWarp != null) timeWarp.Raise(1f);
            if (inputLock != null) inputLock.Release(this);
            killRoutine = null;
            Respawned?.Invoke();
        }
    }
}
