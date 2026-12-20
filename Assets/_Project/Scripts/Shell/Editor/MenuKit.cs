using System.IO;
using System.Linq;
using Jam.Core.Events;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static Jam.Shell.Setup.UiKit;
using U = Jam.Shell.Setup.ShellSetupUtil;

namespace Jam.Shell.Setup
{
    /// <summary>
    /// Menü arayüzü yapı taşları (B-07): kanvas, klavyeyle seçilebilen yazı butonu, slider, ses ayar paneli,
    /// eksik ses kanalı asset'leri ve UI/Advance'e Enter bağlaması. Ana menü ve Pause aynı görünümü kullanır.
    /// </summary>
    internal static class MenuKit
    {
        public const string MusicVolumeEvent = "EVT_MusicVolumeChanged";
        public const string SfxVolumeEvent = "EVT_SfxVolumeChanged";

        public static TMP_FontAsset Hud => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(U.Fonts + "/FNT_VT323 SDF.asset");
        public static TMP_FontAsset Body => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(U.Fonts + "/FNT_PixelifySans SDF.asset");

        public static GameObject Canvas(string name, int sortOrder, bool raycaster)
        {
            var root = new GameObject(name, typeof(RectTransform)) { layer = LayerMask.NameToLayer("UI") };
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortOrder;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            if (raycaster) root.AddComponent<GraphicRaycaster>();
            return root;
        }

        public static void SavePrefab(GameObject root, string path)
        {
            try { PrefabUtility.SaveAsPrefabAsset(root, path); }
            finally { Object.DestroyImmediate(root); }
        }

        /// <summary>Dikey dizilmiş satırlar için kap (klavye gezintisi Automatic: yukarı/aşağı).</summary>
        public static RectTransform Column(RectTransform rt, float spacing, TextAnchor align)
        {
            var layout = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.childAlignment = align;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            return rt;
        }

        /// <summary>Zeminsiz yazı butonu: seçiliyken/üstündeyken kehribar parıltı, normalde soluk parşömen.</summary>
        public static Button TextButton(RectTransform parent, string name, string label, float size, TextAlignmentOptions align)
        {
            RectTransform rt = Rect(parent, name, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            rt.gameObject.AddComponent<LayoutElement>().preferredHeight = size * 1.1f;
            Image hit = Image(rt, Color.clear);
            hit.raycastTarget = true;
            TextMeshProUGUI text = Text(Stretch(rt, "Label"), Hud, size, Color.white, align);
            text.text = label;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = text;
            button.colors = Tint(WithAlpha(Parchment, 0.75f));
            return button;
        }

        public static Slider Slider(RectTransform parent, string name)
        {
            RectTransform rt = Rect(parent, name, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            rt.gameObject.AddComponent<LayoutElement>().preferredHeight = 44f;
            Image(Stretch(rt, "Background", 0, 0, 16, 16), Wine);
            RectTransform fill = Rect(Stretch(rt, "Fill Area", 6, 6, 16, 16), "Fill", Vector2.zero, new Vector2(0, 1), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(12, 0));
            Image(fill, Lamp);
            RectTransform handle = Rect(Stretch(rt, "Handle Slide Area", 12, 12), "Handle", Vector2.zero, new Vector2(0, 1), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(24, 0));
            Image knob = Image(handle, Parchment);
            knob.raycastTarget = true;
            var slider = rt.gameObject.AddComponent<Slider>();
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = knob;
            slider.colors = Tint(Parchment);
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            return slider;
        }

        /// <summary>Ses ayar paneli (kapalı başlar): başlık, Müzik ve Efekt slider'ları, Geri.</summary>
        public static AudioSettingsPanel SettingsPanel(Transform parent)
        {
            RectTransform panel = Rect(parent, "AudioSettings", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(820, 470));
            Image(panel, Maroon).raycastTarget = true;
            Frame(panel, Rust, 4);
            TextMeshProUGUI title = Text(Rect(panel, "Title", new Vector2(0, 1), Vector2.one, new Vector2(0.5f, 1), new Vector2(0, -28), new Vector2(0, 80)), Hud, 76, Glow, TextAlignmentOptions.Center);
            title.text = "SES";
            RectTransform rows = Column(Stretch(panel, "Rows", 70, 70, 130, 40), 18, TextAnchor.UpperCenter);
            Slider music = Row(rows, "Müzik");
            Slider sfx = Row(rows, "Efekt");
            Button back = TextButton(rows, "Back", "Geri", 60, TextAlignmentOptions.Center);

            var settings = panel.gameObject.AddComponent<AudioSettingsPanel>();
            U.Set(settings, "music", music);
            U.Set(settings, "sfx", sfx);
            U.Set(settings, "backButton", back);
            U.Set(settings, "musicVolumeChanged", EnsureFloatEvent(MusicVolumeEvent));
            U.Set(settings, "sfxVolumeChanged", EnsureFloatEvent(SfxVolumeEvent));
            panel.gameObject.SetActive(false);
            return settings;
        }

        private static Slider Row(RectTransform parent, string label)
        {
            RectTransform row = Rect(parent, label, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 72f;
            TextMeshProUGUI text = Text(Rect(row, "Label", Vector2.zero, new Vector2(0.32f, 1), new Vector2(0, 0.5f), Vector2.zero, Vector2.zero), Hud, 60, Parchment, TextAlignmentOptions.Left);
            text.text = label;
            RectTransform holder = Rect(row, "SliderHolder", new Vector2(0.34f, 0), Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            return Slider(holder, "Slider");
        }

        private static ColorBlock Tint(Color normal)
        {
            ColorBlock colors = ColorBlock.defaultColorBlock;
            colors.normalColor = normal;
            colors.highlightedColor = Glow;
            colors.selectedColor = Glow;
            colors.pressedColor = Lamp;
            colors.disabledColor = WithAlpha(Rust, 0.8f);
            colors.fadeDuration = 0.06f;
            return colors;
        }

        /// <summary>Katalogda olmayan ses düzeyi kanalı: mevcut FloatEventSO tipinden asset (CLAUDE.md §6, Sarp'a bildir).</summary>
        public static FloatEventSO EnsureFloatEvent(string assetName)
        {
            string path = $"{U.Events}/{assetName}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<FloatEventSO>(path);
            if (existing != null) return existing;
            var created = ScriptableObject.CreateInstance<FloatEventSO>();
            AssetDatabase.CreateAsset(created, path);
            U.Log($"Yeni kanal: {path} (ARCHITECTURE §5.2 kataloğuna satır eklenmeli)");
            return created;
        }

        /// <summary>Katalogda olmayan parametresiz kanal (ör. EVT_ContinueRequested): mevcut GameEventSO tipinden asset.</summary>
        public static GameEventSO EnsureGameEvent(string assetName)
        {
            string path = $"{U.Events}/{assetName}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<GameEventSO>(path);
            if (existing != null) return existing;
            var created = ScriptableObject.CreateInstance<GameEventSO>();
            AssetDatabase.CreateAsset(created, path);
            U.Log($"Yeni kanal: {path} (ARCHITECTURE §5.2 kataloğuna satır eklenmeli)");
            return created;
        }

        /// <summary>UI/Advance'e Enter ekler (jenerik "Enter/Esc atlar"). Action ID'leri korunur.</summary>
        public static void EnsureEnterOnAdvance()
        {
            if (!File.Exists(U.ControlsPath)) { U.Error($"Yok: {U.ControlsPath}"); return; }
            InputActionAsset asset = InputActionAsset.FromJson(File.ReadAllText(U.ControlsPath));
            try
            {
                InputAction advance = asset.FindAction("UI/Advance");
                if (advance == null) { U.Error("UI/Advance action'ı yok (Jam > Kaset 1 > Sadece Tuşları Üret)"); return; }
                string[] wanted = { "<Keyboard>/enter", "<Keyboard>/numpadEnter" };
                string[] missing = wanted.Where(p => advance.bindings.All(b => b.path != p)).ToArray();
                if (missing.Length == 0) return;
                foreach (string path in missing) advance.AddBinding(path);
                File.WriteAllText(U.ControlsPath, asset.ToJson());
                AssetDatabase.ImportAsset(U.ControlsPath);
                U.Log("UI/Advance'e Enter eklendi.");
            }
            finally { Object.DestroyImmediate(asset); }
        }
    }
}
