using System.Linq;
using Jam.Office3D.Interactables;
using UnityEditor;
using UnityEngine;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Play modunda test kısayolları (yalnız Editor): oyuncuyu yürütmeden sıradaki görevi yapar ya da sıradaki
    /// kaseti alır. Etkileşim, oyuncunun [E] ile yaptığıyla aynı yoldan (Interact) geçer.
    /// </summary>
    internal static class OfficeDebugActions
    {
        [MenuItem("Jam/Debug/Siradaki Gorevi Yap (Play)")]
        private static void DoNextChore() => InteractFirst<ChoreInteractable>("görev");

        [MenuItem("Jam/Debug/Siradaki Kaseti Al (Play)")]
        private static void TakeCassette() => InteractFirst<CassetteInteractable>("kaset");

        [MenuItem("Jam/Debug/Siradaki Gorevi Yap (Play)", true)]
        [MenuItem("Jam/Debug/Siradaki Kaseti Al (Play)", true)]
        private static bool PlayingOnly() => Application.isPlaying;

        private static void InteractFirst<T>(string label) where T : InteractableBase
        {
            T target = Resources.FindObjectsOfTypeAll<T>()
                .Where(t => t.gameObject.scene.IsValid() && t.isActiveAndEnabled && t.CanInteract(null))
                .OrderBy(t => t.name)
                .FirstOrDefault();
            if (target == null)
            {
                Debug.Log($"[Jam/Debug] Şu an yapılabilecek {label} yok.");
                return;
            }
            Debug.Log($"[Jam/Debug] {target.name}: {target.Prompt}");
            target.Interact(null);
        }
    }
}
