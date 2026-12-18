using System.IO;
using System.Linq;
using Jam.Editor.Setup;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// ARCHITECTURE §9'daki Controls_3D input asset'ini Input System API'siyle üretir
    /// (Player3D: Move/Look/Interact + Debug: ToggleHud/NextBeat/AdvanceDialogue).
    /// Dosya varsa yalnız eksik action'ları ekler; mevcut action ID'leri (ve InputActionReference'lar) korunur.
    /// </summary>
    internal static class SetupControls3D
    {
        public const string AssetPath = "Assets/_Project/Settings/Input/Controls_3D.inputactions";

        [MenuItem(JamSetupUtil.MenuRoot + "6 - Controls_3D Üret (S-01)", priority = 106)]
        public static void Run()
        {
            if (File.Exists(AssetPath))
            {
                AddMissingActions();
                return;
            }

            var asset = ScriptableObject.CreateInstance<InputActionAsset>();
            asset.name = "Controls_3D";

            InputActionMap player = asset.AddActionMap("Player3D");
            player.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2")
                .AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            player.AddAction("Look", InputActionType.Value, "<Mouse>/delta", expectedControlLayout: "Vector2");
            player.AddAction("Interact", InputActionType.Button, "<Keyboard>/e");

            InputActionMap debug = asset.AddActionMap("Debug");
            debug.AddAction("ToggleHud", InputActionType.Button, "<Keyboard>/f1");
            debug.AddAction("NextBeat", InputActionType.Button, "<Keyboard>/pageUp");
            AddAdvanceDialogue(debug);

            JamSetupUtil.EnsureFolder(Path.GetDirectoryName(AssetPath)?.Replace('\\', '/'));
            File.WriteAllText(AssetPath, asset.ToJson());
            Object.DestroyImmediate(asset);
            AssetDatabase.ImportAsset(AssetPath);
            JamSetupUtil.Log($"Oluşturuldu: {AssetPath}");
        }

        /// <summary>S-03: DialogueStub için Space/E ile ilerleme (B-02 gelince Bilge'nin UI haritası devralır).</summary>
        private static void AddAdvanceDialogue(InputActionMap debug)
        {
            debug.AddAction("AdvanceDialogue", InputActionType.Button, "<Keyboard>/space")
                .AddBinding("<Keyboard>/e");
        }

        private static void AddMissingActions()
        {
            InputActionAsset asset = InputActionAsset.FromJson(File.ReadAllText(AssetPath));
            InputActionMap debug = asset.FindActionMap("Debug");
            if (debug == null || debug.FindAction("AdvanceDialogue") != null)
            {
                Object.DestroyImmediate(asset);
                JamSetupUtil.Log($"{AssetPath} güncel; dokunulmadı.");
                return;
            }
            AddAdvanceDialogue(debug);
            File.WriteAllText(AssetPath, asset.ToJson());
            Object.DestroyImmediate(asset);
            AssetDatabase.ImportAsset(AssetPath);
            JamSetupUtil.Log($"{AssetPath}: Debug/AdvanceDialogue eklendi (Space, E).");
        }

        /// <summary>"Player3D/Move" gibi bir action'ın InputActionReference alt asset'i.</summary>
        public static InputActionReference FindReference(string mapSlashAction)
        {
            InputActionReference found = AssetDatabase.LoadAllAssetsAtPath(AssetPath)
                .OfType<InputActionReference>()
                .FirstOrDefault(r => r.action != null && $"{r.action.actionMap.name}/{r.action.name}" == mapSlashAction);
            if (found == null) JamSetupUtil.Error($"InputActionReference bulunamadı: {mapSlashAction}");
            return found;
        }
    }
}
