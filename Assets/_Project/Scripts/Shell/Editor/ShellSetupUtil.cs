using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace Jam.Shell.Setup
{
    /// <summary>Shell kurulum menülerinin ortak yardımcıları (yalnız Editor).</summary>
    internal static class ShellSetupUtil
    {
        public const string Menu = "Jam/Shell/";
        public const string Root = "Assets/_Project";
        public const string Events = Root + "/ScriptableObjects/Events";
        public const string UiPrefabs = Root + "/Prefabs/UI";
        public const string Fonts = UiPrefabs + "/Fonts";
        public const string InputLockPath = Root + "/ScriptableObjects/State/InputLock.asset";
        public const string DatabasePath = Root + "/ScriptableObjects/Data/DialogueDatabase.asset";
        public const string ControlsPath = Root + "/Settings/Input/Controls_2D_UI.inputactions";

        public static void Log(string m) => Debug.Log("[Jam/Shell] " + m);
        public static void Error(string m) => Debug.LogError("[Jam/Shell] " + m);

        public static T Load<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null) Error($"Bulunamadı: {path}. Önce Jam > Setup > Hepsini Çalıştır.");
            return asset;
        }

        public static T Evt<T>(string assetName) where T : Object => Load<T>($"{Events}/{assetName}.asset");

        /// <summary>"UI/Advance" gibi bir action'ın InputActionReference alt asset'i.</summary>
        public static InputActionReference ActionRef(string mapSlashAction)
        {
            InputActionReference found = AssetDatabase.LoadAllAssetsAtPath(ControlsPath)
                .OfType<InputActionReference>()
                .FirstOrDefault(r => r.action != null && $"{r.action.actionMap.name}/{r.action.name}" == mapSlashAction);
            if (found == null) Error($"InputActionReference bulunamadı: {mapSlashAction} ({ControlsPath})");
            return found;
        }

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        // --- SerializedObject ile private [SerializeField] alanlarını doldurma ---
        public static void Set(Object t, string field, Object value) => Edit(t, field, p => p.objectReferenceValue = value);
        public static void SetFloat(Object t, string field, float v) => Edit(t, field, p => p.floatValue = v);
        public static void SetString(Object t, string field, string v) => Edit(t, field, p => p.stringValue = v);

        public static void SetArray(Object t, string field, params Object[] values) => Edit(t, field, p =>
        {
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        });

        private static void Edit(Object target, string field, Action<SerializedProperty> apply)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(field);
            if (p == null) { Error($"{target.GetType().Name}.{field} alanı bulunamadı"); return; }
            apply(p);
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
