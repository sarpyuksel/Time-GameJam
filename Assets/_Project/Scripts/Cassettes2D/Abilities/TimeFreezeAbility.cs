using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>
    /// Kaset 1 yeteneği (B-04): her basışta dondurma durumunu değiştirir ve EVT_TimeFreezeToggled yayınlar.
    /// Dinleyen Freezable bileşenleri kendi topunu dondurur veya çözer.
    /// </summary>
    public sealed class TimeFreezeAbility : TimeAbilityBase
    {
        [SerializeField] private BoolEventSO freezeToggled;

        private bool frozen;

        public override string DisplayName => "Dondur";

        protected override void OnPressed()
        {
            if (freezeToggled == null)
            {
                Debug.LogError($"{name}: EVT_TimeFreezeToggled atanmamış", this);
                return;
            }

            frozen = !frozen;
            freezeToggled.Raise(frozen);
        }
    }
}
