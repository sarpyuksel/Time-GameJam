using Jam.Core.Data;
using Jam.Core.Events;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static Jam.Shell.Setup.UiKit;
using U = Jam.Shell.Setup.ShellSetupUtil;

namespace Jam.Shell.Setup
{
    /// <summary>
    /// B-03 arayüz prefab'ları: PF_VhsTransition (Sort Order 200: kar, tracking bandı, köşe yazısı + zaman bükülmesi glitch'i)
    /// ve PF_OsdUI (Sort Order 100: oda adı gibi köşe yazıları). Fontlar yalnız ASCII + Türkçe (▶ ◀ fontlarda yok).
    /// </summary>
    internal static class VhsUiBuilder
    {
        public const string VhsPath = U.UiPrefabs + "/PF_VhsTransition.prefab";
        public const string OsdPath = U.UiPrefabs + "/PF_OsdUI.prefab";

        public static bool Build()
        {
            TMP_FontAsset hud = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(U.Fonts + "/FNT_VT323 SDF.asset");
            if (hud == null) { U.Error("FNT_VT323 yok: önce Diyalog UI Prefab'ını Kur çalışmalı."); return false; }
            MenuKit.SavePrefab(BuildVhs(hud), VhsPath);
            MenuKit.SavePrefab(BuildOsd(hud), OsdPath);
            return true;
        }

        private static GameObject BuildVhs(TMP_FontAsset font)
        {
            GameObject root = MenuKit.Canvas("PF_VhsTransition", 200, true); // geçişte tıklamaları yutsun (blocksRaycasts ile)
            var group = root.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            var rt = (RectTransform)root.transform;

            RawImage noise = Stretch(rt, "Noise").gameObject.AddComponent<RawImage>();
            noise.color = new Color(1f, 1f, 1f, 0.9f);
            noise.raycastTarget = true;
            Image(Stretch(rt, "Tint"), WithAlpha(Navy, 0.45f));

            RectTransform bar = Rect(rt, "TrackingBar", new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(0, 110));
            Image(bar, WithAlpha(PaleFluo, 0.28f));
            Image(Rect(bar, "Line", new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 30), new Vector2(0, 6)), WithAlpha(Color.white, 0.6f));

            RectTransform labelRt = Rect(rt, "OsdLabel", new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(70, -50), new Vector2(700, 100));
            TextMeshProUGUI label = Text(labelRt, font, 84, Color.white, TextAlignmentOptions.TopLeft);
            label.textWrappingMode = TextWrappingModes.NoWrap;

            var vhs = root.AddComponent<VhsTransition>();
            U.Set(vhs, "group", group);
            U.Set(vhs, "noise", noise);
            U.Set(vhs, "trackingBar", bar);
            U.Set(vhs, "osdLabel", label);
            U.SetString(vhs, "insertLabel", "PLAY  >");
            U.SetString(vhs, "rewindLabel", "<< REW");
            U.Set(vhs, "playSfx", U.Evt<AudioCueEventSO>("EVT_PlaySfx"));

            var glitch = root.AddComponent<VhsGlitchOnTimeWarp>();
            U.Set(glitch, "timeWarp", U.Evt<FloatEventSO>("EVT_TimeWarp"));
            U.Set(glitch, "vhs", vhs);
            return root;
        }

        private static GameObject BuildOsd(TMP_FontAsset font)
        {
            GameObject root = MenuKit.Canvas("PF_OsdUI", 100, false);
            RectTransform box = Rect(root.transform, "Osd", new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(70, -50), new Vector2(900, 80));
            var group = box.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            TextMeshProUGUI label = Text(box, font, 64, Cream, TextAlignmentOptions.TopLeft);
            label.textWrappingMode = TextWrappingModes.NoWrap;

            var view = box.gameObject.AddComponent<OsdView>();
            U.Set(view, "osdTextRequested", U.Evt<StringEventSO>("EVT_OsdTextRequested"));
            U.Set(view, "label", label);
            U.Set(view, "group", group);
            return root;
        }
    }
}
