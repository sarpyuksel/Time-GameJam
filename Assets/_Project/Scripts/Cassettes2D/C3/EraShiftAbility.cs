using System;
using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Jam.Cassettes2D.C3
{
    /// <summary>K3 çağ değiştirme yeteneği ([Q]). Hedef çağ katısıyla çakışmada geçişi reddeder (S-05a).</summary>
    public sealed class EraShiftAbility : MonoBehaviour
    {
        [SerializeField] private InputActionReference action;
        [SerializeField] private InputLockSO inputLock;
        [SerializeField] private BoolEventSO eraChanged;
        [SerializeField] private FloatEventSO timeWarp;
        [SerializeField] private AudioCueEventSO playSfx;
        [SerializeField] private AudioCueSO shiftSfx;
        [SerializeField] private AudioCueSO rejectSfx;
        [SerializeField] private Collider2D playerCollider;
        [SerializeField] private EraVariant[] variants;
        [SerializeField] private SpriteRenderer flash;
        [SerializeField] private ParticleSystem dust;
        [SerializeField] private string displayName = "Çağ Değiştir";
        [SerializeField] private UnityEvent onRejected;
        [SerializeField] private float warpPitch = 0.8f;
        [SerializeField] private float warpResetDelay = 0.15f;
        [SerializeField] private float flashSeconds = 0.25f;
        [SerializeField] private float flashStartAlpha = 0.8f;
        [SerializeField] private float rejectPunchStrength = 0.15f;
        [SerializeField] private float rejectPunchDuration = 0.2f;
        [SerializeField] private LayerMask ancientMask;
        [SerializeField] private LayerMask ruinedMask;

        private readonly Collider2D[] overlapResults = new Collider2D[4];
        private Tween warpResetTween;
        private Tween flashTween;
        private Tween rejectTween;

        public string DisplayName => displayName;
        public bool IsAncient { get; private set; } = true;
        public bool HasActionBinding => action != null && action.action != null;
        public event Action<bool> Shifted;

        private void Awake()
        {
            if (action == null) Debug.LogWarning($"{name}: action atanmamış (testte C3DebugMover Q kullanabilir)", this);
            if (inputLock == null) Debug.LogError($"{name}: inputLock atanmamış", this);
            if (eraChanged == null) Debug.LogError($"{name}: eraChanged atanmamış", this);
            if (timeWarp == null) Debug.LogError($"{name}: timeWarp atanmamış", this);
            if (playSfx == null) Debug.LogError($"{name}: playSfx atanmamış", this);
            if (playerCollider == null) Debug.LogError($"{name}: playerCollider atanmamış", this);
            if (variants == null || variants.Length == 0) Debug.LogError($"{name}: variants atanmamış", this);
        }

        private void OnEnable()
        {
            SyncInitialEra();
            if (eraChanged != null) eraChanged.Raised += OnEraChanged;
            if (HasActionBinding) { action.action.Enable(); action.action.performed += OnActionPerformed; }
        }

        private void OnDisable()
        {
            if (eraChanged != null) eraChanged.Raised -= OnEraChanged;
            if (HasActionBinding) action.action.performed -= OnActionPerformed;
            if (warpResetTween != null && warpResetTween.IsActive()) { warpResetTween.Kill(); timeWarp?.Raise(1f); }
            flashTween?.Kill();
            rejectTween?.Kill();
        }

        public void TryShift()
        {
            if ((inputLock != null && inputLock.IsLocked) || playerCollider == null || eraChanged == null) return;
            bool target = !IsAncient;
            if (IsTargetBlocked(target)) { Reject(); return; }

            IsAncient = target;
            eraChanged.Raise(target);
            PlayShiftFeedback();
            Shifted?.Invoke(target);
        }

        private void OnActionPerformed(InputAction.CallbackContext _) => TryShift();
        private void OnEraChanged(bool ancient) => IsAncient = ancient;

        private void SyncInitialEra()
        {
            if (variants == null) return;
            for (int i = 0; i < variants.Length; i++)
                if (variants[i] != null) { IsAncient = variants[i].IsAncient; return; }
        }

        private bool IsTargetBlocked(bool target)
        {
            try
            {
                if (variants != null)
                    for (int i = 0; i < variants.Length; i++) variants[i]?.Preview(target);

                Physics2D.SyncTransforms();
                var filter = new ContactFilter2D
                {
                    useLayerMask = true,
                    layerMask = target ? ancientMask : ruinedMask,
                    useTriggers = false
                };
                return playerCollider.Overlap(filter, overlapResults) > 0;
            }
            finally
            {
                if (variants != null)
                    for (int i = 0; i < variants.Length; i++) variants[i]?.RevertPreview();
            }
        }

        private void Reject()
        {
            if (rejectSfx != null && playSfx != null) playSfx.Raise(rejectSfx);
            onRejected?.Invoke();
            rejectTween?.Kill();
            rejectTween = transform.DOPunchPosition(Vector3.right * rejectPunchStrength, rejectPunchDuration)
                .SetLink(gameObject);
        }

        private void PlayShiftFeedback()
        {
            if (shiftSfx != null && playSfx != null) playSfx.Raise(shiftSfx);
            if (timeWarp != null)
            {
                timeWarp.Raise(warpPitch);
                warpResetTween?.Kill();
                warpResetTween = DOVirtual.DelayedCall(warpResetDelay, () => timeWarp.Raise(1f)).SetLink(gameObject);
            }
            if (flash != null)
            {
                flashTween?.Kill();
                Color c = flash.color; c.a = flashStartAlpha; flash.color = c;
                flashTween = flash.DOFade(0f, flashSeconds).SetLink(flash.gameObject);
            }
            if (dust != null) dust.Play();
        }
    }
}
