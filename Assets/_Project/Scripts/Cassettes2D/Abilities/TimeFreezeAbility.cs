using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kaset 1 yeteneği [F] (B-04).
    /// Son atılan top donmamışsa onu dondurur. Değilse (son top donmuş ya da top yok) tüm donmuş topları çözer.
    /// Böylece iki top da basamak yapılabilir: F-F-F ritmi.
    /// </summary>
    public sealed class TimeFreezeAbility : TimeAbilityBase
    {
        [SerializeField] private BallThrower thrower;
        [SerializeField] private BoolEventSO timeFreezeToggled;
        [SerializeField] private float warpPitch = 0.85f;
        [SerializeField] private float unfreezeWarpPitch = 1.1f;
        [Tooltip("Pitch kaymasının sürdüğü süre (sn), sonra normale döner.")]
        [SerializeField] private float warpDuration = 0.25f;
        [SerializeField] private AudioCueSO freezeSfx;
        [SerializeField] private AudioCueSO unfreezeSfx;

        private Tween warpResetTween;

        protected override void Awake()
        {
            base.Awake();
            if (thrower == null) Debug.LogError($"{name}: BallThrower atanmamış", this);
            if (timeFreezeToggled == null) Debug.LogError($"{name}: EVT_TimeFreezeToggled atanmamış", this);
        }

        protected override void OnDisable()
        {
            warpResetTween?.Kill();
            base.OnDisable();
        }

        protected override void OnPressed()
        {
            if (thrower == null || timeFreezeToggled == null) return;

            Ball last = thrower.LastThrown;
            if (last != null && !last.Freezable.IsFrozen)
            {
                last.Freezable.Freeze();
                timeFreezeToggled.Raise(true);
                PlayFeedback(warpPitch, freezeSfx);
                IsActive = true;
            }
            else if (AnyFrozen())
            {
                timeFreezeToggled.Raise(false); // Freezable'lar dinler ve kaldıkları hızla devam eder
                PlayFeedback(unfreezeWarpPitch, unfreezeSfx);
                IsActive = false;
            }
            else
            {
                return; // ne dondurulacak ne çözülecek top var
            }

            warpResetTween?.Kill();
            warpResetTween = DOVirtual.DelayedCall(warpDuration, ResetWarp).SetLink(gameObject);
        }

        private bool AnyFrozen()
        {
            var balls = thrower.Balls;
            for (int i = 0; i < balls.Count; i++)
                if (balls[i] != null && balls[i].Freezable.IsFrozen) return true;
            return false;
        }
    }
}
