using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jam.Core.State
{
    /// <summary>
    /// Birden fazla sistemin (diyalog, geçiş, pause) aynı anda input kilitlemesini güvenle yönetir.
    /// Kilit, TÜM sahipler Release edince açılır. Yok edilmiş sahipler otomatik temizlenir.
    /// </summary>
    [CreateAssetMenu(menuName = "Jam/State/Input Lock", fileName = "InputLock")]
    public sealed class InputLockSO : ScriptableObject
    {
        [SerializeField] private bool logChanges;

        private readonly HashSet<UnityEngine.Object> owners = new HashSet<UnityEngine.Object>();
        [NonSerialized] private bool lastLocked;

        /// <summary>Yalnız kilit durumu DEĞİŞİNCE tetiklenir. true = kilitli.</summary>
        public event Action<bool> Changed;

        public bool IsLocked
        {
            get
            {
                Prune(); // yok edilmiş sahip kilidi açabilir; bu durumda Changed(false) tetiklenir
                return owners.Count > 0;
            }
        }

        public void Acquire(UnityEngine.Object owner)
        {
            if (owner == null)
            {
                Debug.LogError("[InputLock] Acquire: owner null", this);
                return;
            }
            Prune();
            if (owners.Add(owner))
            {
                if (logChanges) Debug.Log($"[InputLock] +{owner.name} ({owners.Count})", this);
                Notify();
            }
        }

        public void Release(UnityEngine.Object owner)
        {
            if (owner == null) return; // yok edilmişse Prune halleder
            Prune();
            if (owners.Remove(owner))
            {
                if (logChanges) Debug.Log($"[InputLock] -{owner.name} ({owners.Count})", this);
                Notify();
            }
        }

        /// <summary>Yalnız GameBootstrap çağırır.</summary>
        public void ResetRuntime()
        {
            owners.Clear();
            Notify();
        }

        private void Prune()
        {
            if (owners.RemoveWhere(o => o == null) > 0) Notify();
        }

        private void Notify()
        {
            bool now = owners.Count > 0;
            if (now == lastLocked) return;
            lastLocked = now;
            Changed?.Invoke(now);
        }
    }
}
