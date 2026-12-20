using Jam.Core.Events;
using Jam.Core.State;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Jam.Shell.Setup.UiKit;
using U = Jam.Shell.Setup.ShellSetupUtil;

namespace Jam.Shell.Setup
{
    /// <summary>
    /// B-07 kurulumu: _Boot'u (Pause dahil) yeniden kurar ve MainMenu sahnesini sıfırdan doldurur: kamera + dinleyici,
    /// çekmece tasarımı (Art/UI/MainMenu: arka plan + her çekmeceye "aralık"/"açık" katmanı) ile Oyna / Kayıt / Ayarlar / Çıkış,
    /// kayıt paneli, ses paneli, jenerik (final sonrası kendiliğinden akar). EventSystem _Boot'tan gelir.
    /// Yazılar TMP bileşenlerinde durur; sonradan sahnede elle değiştirilebilir (menü yeniden çalışırsa sıfırlanır).
    /// </summary>
    internal static class MainMenuBuilder
    {
        private const string ScenePath = U.Root + "/Scenes/MainMenu.unity";
        private const string CreditsPath = U.Root + "/Data/Credits/credits_roll.txt";

        [MenuItem(U.Menu + "Ana Menü + Pause Kur (B-07)", priority = 1)]
        private static void Menu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { U.Error("Önce Play'den çık."); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string previous = SceneManager.GetActiveScene().path;
            if (!BootSceneBuilder.Build() || !Build()) return;
            if (!string.IsNullOrEmpty(previous) && previous != ScenePath) EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
            U.Log("Ana menü hazır. Test: _Boot sahnesini aç → Play (ana menü gelir) → Başla. Oyunda Esc = Pause.");
        }

        private static bool Build()
        {
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            foreach (GameObject old in scene.GetRootGameObjects()) Object.DestroyImmediate(old);

            var cam = new GameObject("MenuCamera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Abyss;
            cam.orthographic = true;

            GameObject canvas = MenuKit.Canvas("MenuCanvas", 50, true);
            var rt = (RectTransform)canvas.transform;
            UnityEngine.UI.Image background = Image(Stretch(rt, "Background"), Color.white);
            background.sprite = Art("T_MainMenu_Background");

            RectTransform drawers = Stretch(rt, "Drawers");
            Button start = Drawer(drawers, "Play", new RectInt(70, 166, 456, 252), new RectInt(74, 158, 492, 263));
            Button save = Drawer(drawers, "Save", new RectInt(76, 397, 442, 193), new RectInt(78, 395, 482, 238));
            Button settings = Drawer(drawers, "Settings", new RectInt(78, 580, 444, 216), new RectInt(86, 578, 474, 226));
            Button quit = Drawer(drawers, "Quit", new RectInt(78, 765, 438, 237), new RectInt(84, 759, 476, 250));
            Chain(start, save, settings, quit);

            SaveMenuPanel savePanel = SavePanel(rt);
            AudioSettingsPanel audioPanel = MenuKit.SettingsPanel(rt);
            CreditsRoll roll = Credits(rt);

            var menu = canvas.AddComponent<MainMenuController>();
            U.Set(menu, "newGameRequested", U.Evt<GameEventSO>("EVT_NewGameRequested"));
            U.Set(menu, "creditsRequested", U.Evt<GameEventSO>("EVT_CreditsRequested"));
            U.Set(menu, "startButton", start);
            U.Set(menu, "saveButton", save);
            U.Set(menu, "savePanel", savePanel);
            U.Set(menu, "continueRequested", MenuKit.EnsureGameEvent(BootSceneBuilder.ContinueEvent));
            U.Set(menu, "settingsButton", settings);
            U.Set(menu, "quitButton", quit);
            U.Set(menu, "settingsPanel", audioPanel);
            U.Set(menu, "creditsRoll", roll);
            U.Set(menu, "firstSelected", start);
            U.Set(menu, "cancelAction", U.ActionRef("UI/Pause"));

            EditorSceneManager.MarkSceneDirty(scene);
            return EditorSceneManager.SaveScene(scene);
        }

        private static CreditsRoll Credits(RectTransform parent)
        {
            RectTransform root = Stretch(parent, "Credits");
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            Image(root, WithAlpha(Abyss, 0.97f)).raycastTarget = true;
            RectTransform viewport = Stretch(root, "Viewport", 160, 160, 90, 110);
            viewport.gameObject.AddComponent<RectMask2D>();
            RectTransform content = Rect(viewport, "Content", new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(1400, 100));
            TextMeshProUGUI body = Text(Stretch(content, "Body"), MenuKit.Body, 42, Parchment, TextAlignmentOptions.Top);
            body.richText = true;
            body.lineSpacing = 12f;
            Label(Rect(root, "Hint", new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(-70, 36), new Vector2(700, 60)), 44, Lamp, TextAlignmentOptions.BottomRight, "ENTER / ESC: GEÇ");

            var roll = root.gameObject.AddComponent<CreditsRoll>();
            U.Set(roll, "creditsText", U.Load<TextAsset>(CreditsPath));
            U.Set(roll, "body", body);
            U.Set(roll, "content", content);
            U.Set(roll, "viewport", viewport);
            U.Set(roll, "group", group);
            U.SetArray(roll, "skipActions", U.ActionRef("UI/Advance"), U.ActionRef("UI/Pause"));
            return roll;
        }

        // --- Çekmece teması ---
        private const string ArtFolder = U.Root + "/Art/UI/MainMenu";
        private static readonly Vector2 Design = new Vector2(1920f, 1080f);

        /// <summary>Tasarım resmindeki piksel dikdörtgeni (sol üst köşe, 1920×1080) ekrana oranlı çapalarla yerleştirir.</summary>
        private static RectTransform Pixel(Transform parent, string name, RectInt px)
        {
            RectTransform r = Rect(parent, name, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            r.anchorMin = new Vector2(px.x / Design.x, 1f - (px.y + px.height) / Design.y);
            r.anchorMax = new Vector2((px.x + px.width) / Design.x, 1f - px.y / Design.y);
            r.offsetMin = r.offsetMax = Vector2.zero;
            return r;
        }

        private static Button Drawer(RectTransform parent, string key, RectInt hoverPx, RectInt pressedPx)
        {
            RectTransform hit = Pixel(parent, key, hoverPx);
            UnityEngine.UI.Image hitImage = Image(hit, Color.clear);
            hitImage.raycastTarget = true;
            var button = hit.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = hitImage;
            UnityEngine.UI.Image hover = Overlay(parent, key + "_Hover", hoverPx, $"T_Drawer_{key}_Hover");
            UnityEngine.UI.Image pressed = Overlay(parent, key + "_Pressed", pressedPx, $"T_Drawer_{key}_Pressed");
            var drawer = hit.gameObject.AddComponent<DrawerButton>();
            U.Set(drawer, "hoverImage", hover);
            U.Set(drawer, "pressedImage", pressed);
            return button;
        }

        private static UnityEngine.UI.Image Overlay(RectTransform parent, string name, RectInt px, string texture)
        {
            UnityEngine.UI.Image image = Image(Pixel(parent, name, px), Color.white);
            image.sprite = Art(texture);
            image.enabled = false;
            return image;
        }

        // Yukarı/aşağı ok tuşları çekmeceler arasında döner.
        private static void Chain(params Button[] buttons)
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                Navigation nav = new Navigation { mode = Navigation.Mode.Explicit };
                nav.selectOnUp = buttons[(i + buttons.Length - 1) % buttons.Length];
                nav.selectOnDown = buttons[(i + 1) % buttons.Length];
                buttons[i].navigation = nav;
            }
        }

        private static SaveMenuPanel SavePanel(RectTransform parent)
        {
            RectTransform panel = Rect(parent, "SavePanel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(860, 470));
            Image(panel, Maroon).raycastTarget = true;
            Frame(panel, Rust, 4);
            Label(Rect(panel, "Title", new Vector2(0, 1), Vector2.one, new Vector2(0.5f, 1), new Vector2(0, -28), new Vector2(0, 80)), 76, Glow, TextAlignmentOptions.Center, "KAYIT");
            TextMeshProUGUI info = Text(Rect(panel, "Info", new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 40), new Vector2(-80, 130)),
                                        MenuKit.Hud, 54, Parchment, TextAlignmentOptions.Center);
            info.textWrappingMode = TextWrappingModes.Normal;
            RectTransform column = MenuKit.Column(Rect(panel, "Buttons", new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, 30), new Vector2(-80, 140)), 4, TextAnchor.LowerCenter);
            Button cont = MenuKit.TextButton(column, "Continue", "Devam Et", 60, TextAlignmentOptions.Center);
            Button back = MenuKit.TextButton(column, "Back", "Geri", 60, TextAlignmentOptions.Center);

            var save = panel.gameObject.AddComponent<SaveMenuPanel>();
            U.Set(save, "infoLabel", info);
            U.Set(save, "continueButton", cont);
            U.Set(save, "backButton", back);
            var so = new SerializedObject(save);
            so.FindProperty("emptyText").stringValue = "Henüz kayıtlı oyun yok.";
            so.FindProperty("savedFormat").stringValue = "Kaldığın yer:\n{0}";
            (StoryBeat beat, string label)[] labels =
            {
                (StoryBeat.A1_Elevator, "Asansör"), (StoryBeat.A1_Coworker, "İş arkadaşıyla konuşma"), (StoryBeat.A1_Chores, "Mesai işleri"),
                (StoryBeat.A2_C1_Ready, "Kaset 1 masada"), (StoryBeat.A2_C1_Return, "Kaset 1 bitti"),
                (StoryBeat.A2_C2_Ready, "Kaset 2 masada"), (StoryBeat.A2_C2_Return, "Kaset 2 bitti"),
                (StoryBeat.A2_C3_Ready, "Kaset 3 masada"), (StoryBeat.A2_C3_Return, "Kaset 3 bitti"),
                (StoryBeat.A3_Confrontation, "Kapıdaki hayalet"),
            };
            SerializedProperty list = so.FindProperty("labels");
            list.arraySize = labels.Length;
            for (int i = 0; i < labels.Length; i++)
            {
                SerializedProperty e = list.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("beat").intValue = (int)labels[i].beat;
                e.FindPropertyRelative("label").stringValue = labels[i].label;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            panel.gameObject.SetActive(false);
            return save;
        }

        /// <summary>Tasarım dokusunu sprite olarak alır (nokta filtre, sıkıştırmasız: piksel sanat bozulmasın).</summary>
        private static Sprite Art(string file)
        {
            string path = $"{ArtFolder}/{file}.png";
            if (AssetImporter.GetAtPath(path) is TextureImporter ti &&
                (ti.textureType != TextureImporterType.Sprite || ti.filterMode != FilterMode.Point || ti.mipmapEnabled))
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.filterMode = FilterMode.Point;
                ti.mipmapEnabled = false;
                ti.maxTextureSize = 2048;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.alphaIsTransparency = true;
                ti.SaveAndReimport();
            }
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) U.Error($"Ana menü görseli yok: {path}");
            return sprite;
        }

        private static void Label(RectTransform rt, float size, Color color, TextAlignmentOptions align, string text, TMP_FontAsset font = null)
        {
            TextMeshProUGUI label = Text(rt, font != null ? font : MenuKit.Hud, size, color, align);
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.text = text;
        }
    }
}
