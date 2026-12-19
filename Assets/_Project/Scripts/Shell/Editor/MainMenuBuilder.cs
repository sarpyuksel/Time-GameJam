using Jam.Core.Events;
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
    /// VHS başlık, Başla / Ayarlar / Jenerik / Çıkış, ses paneli, jenerik. EventSystem _Boot'tan gelir.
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
            cam.backgroundColor = Navy;
            cam.orthographic = true;

            GameObject canvas = MenuKit.Canvas("MenuCanvas", 50, true);
            var rt = (RectTransform)canvas.transform;
            Image(Stretch(rt, "Background"), Navy);
            Image(Rect(rt, "Glow", new Vector2(0, 0), new Vector2(0.55f, 1), new Vector2(0, 0.5f), Vector2.zero, Vector2.zero), WithAlpha(NavyLight, 0.9f));
            Label(Rect(rt, "Clock", Vector2.one, Vector2.one, Vector2.one, new Vector2(-80, -60), new Vector2(500, 160)), 150, Amber, TextAlignmentOptions.TopRight, "01:29");
            Label(Rect(rt, "Osd", new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(120, -70), new Vector2(600, 70)), 56, PaleFluo, TextAlignmentOptions.TopLeft, "STOP");

            RectTransform title = Rect(rt, "Title", new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(120, -170), new Vector2(1100, 200));
            var titleGroup = title.gameObject.AddComponent<CanvasGroup>();
            Label(title, 190, Cream, TextAlignmentOptions.TopLeft, "ZAMAN", MenuKit.Body);

            RectTransform column = MenuKit.Column(Rect(rt, "Buttons", new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(130, 130), new Vector2(560, 420)), 6, TextAnchor.LowerLeft);
            Button start = MenuKit.TextButton(column, "Start", "Başla", 84, TextAlignmentOptions.Left);
            Button settings = MenuKit.TextButton(column, "Settings", "Ayarlar", 84, TextAlignmentOptions.Left);
            Button credits = MenuKit.TextButton(column, "Credits", "Jenerik", 84, TextAlignmentOptions.Left);
            Button quit = MenuKit.TextButton(column, "Quit", "Çıkış", 84, TextAlignmentOptions.Left);
            AudioSettingsPanel audioPanel = MenuKit.SettingsPanel(rt);
            CreditsRoll roll = Credits(rt);

            var menu = canvas.AddComponent<MainMenuController>();
            U.Set(menu, "newGameRequested", U.Evt<GameEventSO>("EVT_NewGameRequested"));
            U.Set(menu, "creditsRequested", U.Evt<GameEventSO>("EVT_CreditsRequested"));
            U.Set(menu, "startButton", start);
            U.Set(menu, "settingsButton", settings);
            U.Set(menu, "creditsButton", credits);
            U.Set(menu, "quitButton", quit);
            U.Set(menu, "settingsPanel", audioPanel);
            U.Set(menu, "creditsRoll", roll);
            U.Set(menu, "firstSelected", start);
            U.Set(menu, "cancelAction", U.ActionRef("UI/Pause"));
            U.Set(menu, "title", title);
            U.Set(menu, "titleGroup", titleGroup);

            EditorSceneManager.MarkSceneDirty(scene);
            return EditorSceneManager.SaveScene(scene);
        }

        private static CreditsRoll Credits(RectTransform parent)
        {
            RectTransform root = Stretch(parent, "Credits");
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            Image(root, WithAlpha(Navy, 0.97f)).raycastTarget = true;
            RectTransform viewport = Stretch(root, "Viewport", 160, 160, 90, 110);
            viewport.gameObject.AddComponent<RectMask2D>();
            RectTransform content = Rect(viewport, "Content", new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), Vector2.zero, new Vector2(1400, 100));
            TextMeshProUGUI body = Text(Stretch(content, "Body"), MenuKit.Body, 42, Cream, TextAlignmentOptions.Top);
            body.richText = true;
            body.lineSpacing = 12f;
            Label(Rect(root, "Hint", new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(-70, 36), new Vector2(700, 60)), 44, PaleFluo, TextAlignmentOptions.BottomRight, "ENTER / ESC: GEÇ");

            var roll = root.gameObject.AddComponent<CreditsRoll>();
            U.Set(roll, "creditsText", U.Load<TextAsset>(CreditsPath));
            U.Set(roll, "body", body);
            U.Set(roll, "content", content);
            U.Set(roll, "viewport", viewport);
            U.Set(roll, "group", group);
            U.SetArray(roll, "skipActions", U.ActionRef("UI/Advance"), U.ActionRef("UI/Pause"));
            return roll;
        }

        private static void Label(RectTransform rt, float size, Color color, TextAlignmentOptions align, string text, TMP_FontAsset font = null)
        {
            TextMeshProUGUI label = Text(rt, font != null ? font : MenuKit.Hud, size, color, align);
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.text = text;
        }
    }
}
