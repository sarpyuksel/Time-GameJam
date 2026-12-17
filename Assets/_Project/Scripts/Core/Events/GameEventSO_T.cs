using System;
using UnityEngine;

namespace Jam.Core.Events
{
    /// <summary>
    /// Tek parametreli kanal tabanı. Unity generic ScriptableObject'i serileştiremediği için
    /// her T için ayrı bir somut alt sınıf (kendi dosyasında) açılır.
    /// </summary>
    public abstract class GameEventSO<T> : ScriptableObject
    {
        [SerializeField] private bool logRaises;

        public event Action<T> Raised;

        public void Raise(T value)
        {
            if (logRaises) Debug.Log($"[EVT] {name} ({value})", this);
            Raised?.Invoke(value);
        }
    }
}
