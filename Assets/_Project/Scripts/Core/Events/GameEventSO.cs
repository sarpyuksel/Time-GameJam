using System;
using UnityEngine;

namespace Jam.Core.Events
{
    /// <summary>
    /// Parametresiz event kanalı. Yayıncı Raise() çağırır, dinleyiciler Raised'a abone olur.
    /// Dinleyiciler OnEnable'da abone olmalı, OnDisable'da abonelikten çıkmalı.
    /// </summary>
    [CreateAssetMenu(menuName = "Jam/Events/Void Event", fileName = "EVT_")]
    public sealed class GameEventSO : ScriptableObject
    {
        [SerializeField] private bool logRaises;

        public event Action Raised;

        public void Raise()
        {
            if (logRaises) Debug.Log($"[EVT] {name}", this);
            Raised?.Invoke();
        }
    }
}
