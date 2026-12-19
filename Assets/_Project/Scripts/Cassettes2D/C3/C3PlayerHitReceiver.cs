using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;
using UnityEngine.Events;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Oyuncunun K3 tehlikelerinden (muhafız oku, diken) hasar almasını yönetir.
    /// S-05b'de onHit -> PlayerRespawner.Kill bağlanacaktır.
    /// </summary>
    public sealed class C3PlayerHitReceiver : MonoBehaviour
    {
        [SerializeField] private float hitLockSeconds = 0.6f;
        [SerializeField] private AudioCueSO hitSfx;
        [SerializeField] private AudioCueEventSO playSfx;
        [SerializeField] private UnityEvent onHit;

        private float unlockTime;

#if UNITY_EDITOR
        public UnityEvent EditorOnHit => onHit ??= new UnityEvent();
#endif

        private void Awake()
        {
            if (playSfx == null) Debug.LogError($"{name}: playSfx atanmamış", this);
        }

        public void Hit()
        {
            if (Time.time < unlockTime) return;
            unlockTime = Time.time + hitLockSeconds;

            if (hitSfx != null && playSfx != null) playSfx.Raise(hitSfx);
            onHit?.Invoke();
        }
    }
}
