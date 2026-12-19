using Jam.Core.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Jam.Shell.Setup.UiKit;
using U = Jam.Shell.Setup.ShellSetupUtil;

namespace Jam.Shell.Setup
{
    /// <summary>
    /// PF_PauseMenu (B-07): Sort Order 300, karartma + ortada panel (Devam / Ayarlar / Çıkış) + ses ayar paneli.
    /// Mikser yok: snapshot alanları boş kalır, PauseMenu duraklatınca dinleyici sesini kısar.
    /// </summary>
    internal static class PauseUiBuilder
    {
        public const string PrefabPath = U.UiPrefabs + "/PF_PauseMenu.prefab";
        private const string TimelinePath = U.Root + "/ScriptableObjects/State/TimelineState.asset";

        public static bool Build()
        {
            if (MenuKit.Hud == null) { U.Error("FNT_VT323 yok: önce Diyalog UI Prefab'ını Kur çalışmalı."); return false; }
            MenuKit.EnsureEnterOnAdvance();

            GameObject root = MenuKit.Canvas("PF_PauseMenu", 300, true);
            var rt = (RectTransform)root.transform;
            var group = root.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = group.blocksRaycasts = false;
            Image(Stretch(rt, "Dim"), WithAlpha(Navy, 0.82f)).raycastTarget = true;

            RectTransform panel = Rect(rt, "Panel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(720, 560));
            Image(panel, NavyLight);
            Frame(panel, Steel, 4);
            TextMeshProUGUI title = Text(Rect(panel, "Title", new Vector2(0, 1), Vector2.one, new Vector2(0.5f, 1), new Vector2(0, -36), new Vector2(0, 90)),
                                         MenuKit.Hud, 92, Amber, TextAlignmentOptions.Center);
            title.text = "|| DURAKLATILDI";
            RectTransform column = MenuKit.Column(Stretch(panel, "Buttons", 80, 80, 170, 50), 14, TextAnchor.UpperCenter);
            Button resume = MenuKit.TextButton(column, "Resume", "Devam", 72, TextAlignmentOptions.Center);
            Button settings = MenuKit.TextButton(column, "Settings", "Ayarlar", 72, TextAlignmentOptions.Center);
            Button quit = MenuKit.TextButton(column, "Quit", "Oyundan Çık", 72, TextAlignmentOptions.Center);
            AudioSettingsPanel audioPanel = MenuKit.SettingsPanel(rt);

            var pause = root.AddComponent<PauseMenu>();
            U.Set(pause, "pauseAction", U.ActionRef("UI/Pause"));
            U.Set(pause, "inputLock", U.Load<InputLockSO>(U.InputLockPath));
            U.Set(pause, "timeline", U.Load<TimelineStateSO>(TimelinePath));
            U.Set(pause, "group", group);
            U.Set(pause, "resumeButton", resume);
            U.Set(pause, "settingsButton", settings);
            U.Set(pause, "quitButton", quit);
            U.Set(pause, "settingsPanel", audioPanel);
            MenuKit.SavePrefab(root, PrefabPath);
            return true;
        }
    }
}
