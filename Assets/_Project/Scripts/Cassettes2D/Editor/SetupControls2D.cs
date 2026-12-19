using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// ARCHITECTURE §9'daki Controls_2D_UI'yi Input System API'siyle üretir (Player2D + UI haritaları).
    /// Dosya varsa EKSİK action'ları ekler; Kaset 1 tuşlarını (Jump/Throw/Freeze) istenen hale getirir.
    /// Action ID'lerine dokunmaz (InputActionReference'lar kırılmaz).
    /// Kaset 1 tuşları: W/↑ zıpla (Space zıplamaz), Space/sol tık basılı tut → nişan, bırak → at, Q dondur/çöz.
    /// </summary>
    internal static class SetupControls2D
    {
        public const string AssetPath = K1SetupUtil.Root + "/Settings/Input/Controls_2D_UI.inputactions";

        [MenuItem(K1SetupUtil.Menu + "Sadece Tuşları Üret (Controls_2D_UI)", priority = 20)]
        public static void Run()
        {
            InputActionAsset asset = File.Exists(AssetPath)
                ? InputActionAsset.FromJson(File.ReadAllText(AssetPath))
                : ScriptableObject.CreateInstance<InputActionAsset>();
            asset.name = "Controls_2D_UI";

            int added = 0;
            InputActionMap player = asset.FindActionMap("Player2D") ?? asset.AddActionMap("Player2D");

            InputAction move = Add(player, "Move", InputActionType.Value, "Vector2", ref added);
            if (move != null)
            {
                move.AddCompositeBinding("2DVector").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
                move.AddCompositeBinding("2DVector").With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
            }
            Buttons(player, "Jump", ref added, JumpKeys);
            Buttons(player, "Throw", ref added, ThrowKeys);
            Buttons(player, "Freeze", ref added, FreezeKeys);
            Buttons(player, "Rewind", ref added, "<Keyboard>/r");
            Buttons(player, "EraShift", ref added, "<Keyboard>/q");
            Add(player, "Aim", InputActionType.Value, "Vector2", ref added)?.AddBinding("<Pointer>/position");

            InputActionMap ui = asset.FindActionMap("UI") ?? asset.AddActionMap("UI");
            Buttons(ui, "Pause", ref added, "<Keyboard>/escape");
            Buttons(ui, "Advance", ref added, "<Keyboard>/space", "<Keyboard>/e", "<Mouse>/leftButton");

            int changed = 0;
            if (Rebind(player, "Jump", JumpKeys)) changed++;
            if (Rebind(player, "Throw", ThrowKeys)) changed++;
            if (Rebind(player, "Freeze", FreezeKeys)) changed++;

            if (added > 0 || changed > 0)
            {
                K1SetupUtil.EnsureFolder(Path.GetDirectoryName(AssetPath)?.Replace('\\', '/'));
                File.WriteAllText(AssetPath, asset.ToJson());
                AssetDatabase.ImportAsset(AssetPath);
                K1SetupUtil.Log($"Controls_2D_UI: {added} action eklendi, {changed} action'ın tuşu güncellendi. (Input Actions penceresi açıksa kapatıp yeniden aç.)");
            }
            else K1SetupUtil.Log("Controls_2D_UI güncel; dokunulmadı.");
            Object.DestroyImmediate(asset);
        }

        /// <summary>"Player2D/Jump" gibi bir action'ın InputActionReference alt asset'i.</summary>
        public static InputActionReference Ref(string mapSlashAction)
        {
            InputActionReference found = AssetDatabase.LoadAllAssetsAtPath(AssetPath)
                .OfType<InputActionReference>()
                .FirstOrDefault(r => r.action != null && $"{r.action.actionMap.name}/{r.action.name}" == mapSlashAction);
            if (found == null) K1SetupUtil.Error($"InputActionReference bulunamadı: {mapSlashAction}");
            return found;
        }

        private static readonly string[] JumpKeys = { "<Keyboard>/w", "<Keyboard>/upArrow" };
        private static readonly string[] ThrowKeys = { "<Keyboard>/space", "<Mouse>/leftButton" };
        private static readonly string[] FreezeKeys = { "<Keyboard>/q" };

        /// <summary>Basit (composite olmayan) bağlamaları tam olarak paths yapar. Değiştiyse true.</summary>
        private static bool Rebind(InputActionMap map, string actionName, string[] paths)
        {
            InputAction action = map.FindAction(actionName);
            if (action == null) return false;
            string[] current = action.bindings.Where(b => !b.isComposite && !b.isPartOfComposite).Select(b => b.path).ToArray();
            if (current.SequenceEqual(paths)) return false;
            while (action.bindings.Count > 0) action.ChangeBinding(0).Erase();
            foreach (string path in paths) action.AddBinding(path);
            return true;
        }

        private static InputAction Add(InputActionMap map, string actionName, InputActionType type, string layout, ref int added)
        {
            if (map.FindAction(actionName) != null) return null;
            added++;
            return map.AddAction(actionName, type, expectedControlLayout: layout);
        }

        private static void Buttons(InputActionMap map, string actionName, ref int added, params string[] paths)
        {
            InputAction action = Add(map, actionName, InputActionType.Button, null, ref added);
            if (action == null) return;
            foreach (string path in paths) action.AddBinding(path);
        }
    }
}
