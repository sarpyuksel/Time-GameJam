using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Shell
{
    /// <summary>Diyalog/SMS görünümlerinin ortak "ilerle" tuşu yardımcıları (UI/Advance: Space, E, sol tık).</summary>
    internal static class AdvanceInput
    {
        /// <summary>Pause açıkken (timeScale 0) basışlar diyaloğu ilerletmez.</summary>
        public static bool Pressed(InputActionReference action) =>
            action != null && Time.timeScale > 0f && action.action.WasPressedThisFrame();

        /// <summary>
        /// Tuşa basılana (ya da autoAfter &gt; 0 ise o kadar saniye geçene) kadar bekler.
        /// Sonra bir kare daha bekler: aynı basış bir sonraki satırı da geçmesin.
        /// </summary>
        public static IEnumerator Wait(InputActionReference action, float autoAfter = 0f)
        {
            float waited = 0f;
            while (!Pressed(action))
            {
                waited += Time.deltaTime;
                if (autoAfter > 0f && waited >= autoAfter) break;
                yield return null;
            }
            yield return null;
        }
    }
}
