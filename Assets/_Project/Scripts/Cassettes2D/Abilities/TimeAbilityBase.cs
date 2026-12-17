using Jam.Core.State;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kasete özel zaman yeteneğinin tabanı (B-04). Oyuncu prefab'ına kasete göre TEK bir yetenek eklenir.
    /// Girdi basılınca OnPressed, bırakılınca OnReleased çağrılır. IsActive = tuş basılı mı.
    /// </summary>
    public abstract class TimeAbilityBase : MonoBehaviour
    {
        [SerializeField] private InputActionReference action;
        [SerializeField] private InputLockSO inputLock;

        public abstract string DisplayName { get; }
        public bool IsActive { get; private set; }

        protected abstract void OnPressed();
        protected virtual void OnReleased() { }

        private void Awake()
        {
            if (action == null) { Debug.LogError($"{name}: InputActionReference atanmamış", this); enabled = false; return; }
            if (inputLock == null) { Debug.LogError($"{name}: InputLockSO atanmamış", this); enabled = false; return; }
        }

        private void OnEnable()
        {
            action.action.performed += HandlePerformed;
            action.action.canceled += HandleCanceled;
            action.action.Enable();
        }

        private void OnDisable()
        {
            if (action == null) return;
            action.action.performed -= HandlePerformed;
            action.action.canceled -= HandleCanceled;
        }

        private void HandlePerformed(InputAction.CallbackContext context)
        {
            if (inputLock.IsLocked) return;
            IsActive = true;
            OnPressed();
        }

        private void HandleCanceled(InputAction.CallbackContext context)
        {
            if (!IsActive) return;
            IsActive = false;
            OnReleased();
        }
    }
}
