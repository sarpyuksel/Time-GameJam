using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kasete özel zaman yeteneğinin tabanı (B-04). Oyuncu prefab'ına kasete göre TEK bir yetenek eklenir.
    /// Tuşa basılınca OnPressed (kilitliyken çağrılmaz), bırakılınca OnReleased çağrılır.
    /// IsActive'i alt sınıf yönetir (K1: donmuş top var mı, K2: geri sarılıyor mu).
    /// </summary>
    public abstract class TimeAbilityBase : MonoBehaviour
    {
        [SerializeField] private InputActionReference action;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private FloatEventSO timeWarp;
        [Tooltip("Opsiyonel: yetenek kullanılınca küçük ekran sarsıntısı.")]
        [SerializeField] private CinemachineImpulseSource impulse;
        [SerializeField] private AudioCueEventSO playSfx;
        [Tooltip("HUD'da görünen ad (ör. \"DONDUR\").")]
        [SerializeField] private string displayName;

        public string DisplayName => displayName;
        public bool IsActive { get; protected set; }

        protected bool IsLocked => inputLock != null && inputLock.IsLocked;

        protected abstract void OnPressed();
        protected virtual void OnReleased() { }

        protected virtual void Awake()
        {
            if (action == null) Debug.LogError($"{name}: InputActionReference atanmamış", this);
            if (inputLock == null) Debug.LogError($"{name}: InputLockSO atanmamış", this);
            if (timeWarp == null) Debug.LogError($"{name}: EVT_TimeWarp atanmamış", this);
            if (playSfx == null) Debug.LogError($"{name}: EVT_PlaySfx atanmamış", this);
        }

        protected virtual void OnEnable()
        {
            if (action == null) return;
            action.action.performed += HandlePerformed;
            action.action.canceled += HandleCanceled;
            action.action.Enable();
        }

        protected virtual void OnDisable()
        {
            if (action != null)
            {
                action.action.performed -= HandlePerformed;
                action.action.canceled -= HandleCanceled;
            }
            if (IsActive) ResetWarp();
        }

        /// <summary>EVT_TimeWarp(pitch) + ekran sarsıntısı + ses.</summary>
        protected void PlayFeedback(float warpPitch, AudioCueSO sfx)
        {
            if (timeWarp != null) timeWarp.Raise(warpPitch);
            if (impulse != null) impulse.GenerateImpulse();
            if (sfx != null && playSfx != null) playSfx.Raise(sfx);
        }

        /// <summary>Pitch'i normale döndürür.</summary>
        protected void ResetWarp()
        {
            if (timeWarp != null) timeWarp.Raise(1f);
        }

        private void HandlePerformed(InputAction.CallbackContext context)
        {
            if (IsLocked) return;
            OnPressed();
        }

        // Bırakma kilitliyken de iletilir: basılı tutulan yetenek (K2) kilit sırasında takılı kalmasın.
        private void HandleCanceled(InputAction.CallbackContext context) => OnReleased();
    }
}
