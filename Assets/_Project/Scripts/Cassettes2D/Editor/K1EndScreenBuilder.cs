using Jam.Cassettes2D.Diagnostics;
using Jam.Core.Events;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// Kaset sonu ekranını (Overlay canvas, Sort Order 120) ve GEÇİCİ ofise dönüş stub'ını kurar (yalnız Editor).
    /// Görünüm: VHS tarama çizgileri + gün batımı şeritleri + köşe OSD'si; panelde dönen makaralı kaset çizimi,
    /// ödül, hayalet portresi ve konuşma alanı, nabız atan İLERLE düğmesi. Hayaletin sözleri _placeholder_c1.json'dan.
    /// </summary>
    internal static class K1EndScreenBuilder
    {
        private const string DialoguePath = K1SetupUtil.Root + "/Data/Dialogue/_placeholder_c1.json";
        private const string ConversationId = "c1_ghost_end";
        private static readonly Color Orange = new Color(1f, 0.55f, 0.2f);
        private static readonly Color Pink = new Color(1f, 0.45f, 0.65f);
        private static readonly Color Yellow = new Color(1f, 0.85f, 0.3f);
        private static readonly Color Purple = new Color(0.45f, 0.2f, 0.6f);
        private static readonly Color Ink = new Color(0.11f, 0.07f, 0.16f);
        private static readonly Color Cream = new Color(0.97f, 0.91f, 0.78f);
        private static readonly Color GhostBlue = new Color(0.7f, 0.85f, 1f);

        public static void Build(Transform root, CassetteGoal goal)
        {
            var canvasGo = new GameObject("UI_CassetteEnd");
            canvasGo.transform.SetParent(root, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 120; // HUD 50 < bu < VHS 200
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            var group = canvasGo.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            Transform c = canvasGo.transform;

            // --- Arka plan: karartma, gün batımı şeritleri, köşe OSD'si ---
            Stretch(Box(c, "Dim", Vector2.zero, Vector2.zero, new Color(0.07f, 0.03f, 0.12f, 0.88f)).rectTransform);
            Color[] bands = { Yellow, Orange, Pink, Purple };
            for (int i = 0; i < bands.Length; i++) Band(c, "SunsetBand" + i, 40f + i * 22f, 12f, bands[i]);
            Corner(Text(c, "OSD_Play", Vector2.zero, new Vector2(400f, 70f), 46, Color.white, TextAlignmentOptions.Left, "► PLAY"),
                new Vector2(0f, 1f), new Vector2(60f, -40f));
            Corner(Text(c, "OSD_Clock", Vector2.zero, new Vector2(400f, 70f), 46, Color.white, TextAlignmentOptions.Right, "SP  01:29"),
                new Vector2(1f, 1f), new Vector2(-60f, -40f));

            // --- Panel ---
            Image panel = Box(c, "Panel", new Vector2(0f, 20f), new Vector2(1360f, 760f), Ink);
            Effect<Shadow>(panel, new Color(1f, 0.35f, 0.55f, 0.55f), 16f);
            Effect<Outline>(panel, Orange, 4f);
            Transform p = panel.transform;

            Image header = Box(p, "Header", new Vector2(0f, 335f), new Vector2(1360f, 90f), Orange);
            TMP_Text title = Text(header.transform, "Title", Vector2.zero, new Vector2(1300f, 90f), 60, Ink, TextAlignmentOptions.Center, "KASET TAMAMLANDI");
            title.fontStyle = FontStyles.Bold;
            title.characterSpacing = 12f;

            TMP_Text subtitle = BuildCassette(p, new Vector2(-370f, 110f));

            Text(p, "RewardCaption", new Vector2(260f, 190f), new Vector2(640f, 40f), 28, new Color(1f, 1f, 1f, 0.55f), TextAlignmentOptions.Left, "KASETTEN KAZANILAN");
            TMP_Text reward = Text(p, "Reward", new Vector2(260f, 135f), new Vector2(640f, 70f), 48, Pink, TextAlignmentOptions.Left, "");
            reward.fontStyle = FontStyles.Bold;
            Box(p, "RewardUnderline", new Vector2(130f, 92f), new Vector2(380f, 6f), Pink);

            Box(p, "Divider", new Vector2(0f, -40f), new Vector2(1260f, 3f), new Color(Orange.r, Orange.g, Orange.b, 0.45f));

            // --- Hayalet konuşması ---
            BuildGhostPortrait(p, new Vector2(-540f, -170f));
            TMP_Text speaker = Text(p, "Speaker", new Vector2(-130f, -85f), new Vector2(620f, 50f), 36, GhostBlue, TextAlignmentOptions.Left, "");
            speaker.fontStyle = FontStyles.Bold;
            TMP_Text line = Text(p, "Line", new Vector2(40f, -195f), new Vector2(960f, 160f), 38, Color.white, TextAlignmentOptions.TopLeft, "");
            line.textWrappingMode = TextWrappingModes.Normal;

            Image buttonBg = Box(p, "ContinueButton", new Vector2(490f, -320f), new Vector2(300f, 76f), Orange);
            Effect<Shadow>(buttonBg, new Color(0f, 0f, 0f, 0.5f), 6f);
            buttonBg.raycastTarget = true; // fareyle tıklanabilsin
            var button = buttonBg.gameObject.AddComponent<Button>();
            buttonBg.gameObject.AddComponent<UiPulse>();
            TMP_Text buttonLabel = Text(buttonBg.transform, "Label", Vector2.zero, new Vector2(300f, 76f), 38, Ink, TextAlignmentOptions.Center, "İLERLE  ►");
            buttonLabel.fontStyle = FontStyles.Bold;
            Text(buttonBg.transform, "Hint", new Vector2(0f, -58f), new Vector2(300f, 30f), 22, new Color(1f, 1f, 1f, 0.5f), TextAlignmentOptions.Center, "Space / E / Tık");

            var screen = canvasGo.AddComponent<CassetteEndScreen>();
            K1SetupUtil.Set(screen, "group", group);
            K1SetupUtil.Set(screen, "panel", panel.rectTransform);
            K1SetupUtil.Set(screen, "subtitleLabel", subtitle);
            K1SetupUtil.Set(screen, "rewardLabel", reward);
            K1SetupUtil.SetString(screen, "rewardFormat", "{0}");
            K1SetupUtil.Set(screen, "speakerLabel", speaker);
            K1SetupUtil.Set(screen, "lineLabel", line);
            K1SetupUtil.Set(screen, "continuePrompt", buttonBg.gameObject);
            K1SetupUtil.Set(screen, "continueButton", button);
            K1SetupUtil.Set(screen, "advanceAction", SetupControls2D.Ref("UI/Advance"));
            K1SetupUtil.Set(screen, "dialogueFile", K1SetupUtil.Load<TextAsset>(DialoguePath));
            K1SetupUtil.SetString(screen, "conversationId", ConversationId);
            K1SetupUtil.Set(screen, "playSfx", K1SetupUtil.Evt<AudioCueEventSO>("EVT_PlaySfx"));
            K1SetupUtil.Set(goal, "endScreen", screen);

            var stubGo = new GameObject("CassetteReturnStub (GEÇİCİ - B-03 gelince kapat)");
            stubGo.transform.SetParent(root, false);
            var stub = stubGo.AddComponent<CassetteReturnStub>();
            K1SetupUtil.Set(stub, "cassetteCompleted", K1SetupUtil.Evt<CassetteEventSO>("EVT_CassetteCompleted"));
            K1SetupUtil.Set(stub, "timeline", K1SetupUtil.Load<Jam.Core.State.TimelineStateSO>(K1SetupUtil.Root + "/ScriptableObjects/State/TimelineState.asset"));
            K1SetupUtil.Set(stub, "officeActiveChanged", K1SetupUtil.Evt<BoolEventSO>("EVT_OfficeActiveChanged"));
        }

        /// <summary>Kaset çizimi: gövde, etiket (kaset adı burada yazar), renk şeritleri, pencere ve dönen iki makara.</summary>
        private static TMP_Text BuildCassette(Transform parent, Vector2 pos)
        {
            Image body = Box(parent, "Cassette", pos, new Vector2(460f, 290f), new Color(0.22f, 0.17f, 0.27f));
            Effect<Outline>(body, new Color(0f, 0f, 0f, 0.6f), 4f);
            Transform b = body.transform;
            Box(b, "Label", new Vector2(0f, 62f), new Vector2(410f, 130f), Cream);
            Box(b, "Stripe_Orange", new Vector2(0f, 22f), new Vector2(410f, 12f), Orange);
            Box(b, "Stripe_Pink", new Vector2(0f, 8f), new Vector2(410f, 12f), Pink);
            TMP_Text name = Text(b, "TitleOnLabel", new Vector2(0f, 82f), new Vector2(390f, 70f), 40, Ink, TextAlignmentOptions.Center, "");
            name.fontStyle = FontStyles.Bold;
            name.enableAutoSizing = true;
            name.fontSizeMin = 20f;
            name.fontSizeMax = 40f;

            Box(b, "Window", new Vector2(0f, -60f), new Vector2(250f, 80f), new Color(0.07f, 0.04f, 0.1f));
            Reel(b, new Vector2(-80f, -60f));
            Reel(b, new Vector2(80f, -60f));
            Box(b, "Bottom", new Vector2(0f, -128f), new Vector2(300f, 34f), new Color(0.3f, 0.24f, 0.36f));
            return name;
        }

        private static void Reel(Transform parent, Vector2 pos)
        {
            Image reel = Box(parent, "Reel", pos, new Vector2(70f, 70f), Cream);
            reel.sprite = K1SetupUtil.PlaceholderSprite("PH_Circle", true);
            reel.gameObject.AddComponent<UiSpin>();
            for (int i = 0; i < 3; i++) // dişler: dönüş görünsün
            {
                Image tooth = Box(reel.transform, "Tooth" + i, Vector2.zero, new Vector2(10f, 62f), Ink);
                tooth.rectTransform.localRotation = Quaternion.Euler(0f, 0f, i * 60f);
            }
            Image hub = Box(reel.transform, "Hub", Vector2.zero, new Vector2(28f, 28f), Cream);
            hub.sprite = reel.sprite;
        }

        private static void BuildGhostPortrait(Transform parent, Vector2 pos)
        {
            Image frame = Box(parent, "GhostPortrait", pos, new Vector2(150f, 150f), new Color(0.16f, 0.12f, 0.24f));
            Effect<Outline>(frame, GhostBlue, 3f);
            Image ghost = Box(frame.transform, "Ghost", new Vector2(0f, -8f), new Vector2(96f, 116f), GhostBlue);
            ghost.color = new Color(GhostBlue.r, GhostBlue.g, GhostBlue.b, 0.85f);
            Box(ghost.transform, "EyeL", new Vector2(-20f, 18f), new Vector2(16f, 24f), Ink);
            Box(ghost.transform, "EyeR", new Vector2(20f, 18f), new Vector2(16f, 24f), Ink);
        }

        private static void Band(Transform parent, string bandName, float y, float height, Color color)
        {
            RectTransform rt = Box(parent, bandName, Vector2.zero, Vector2.zero, color).rectTransform;
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.offsetMin = new Vector2(0f, y);
            rt.offsetMax = new Vector2(0f, y + height);
        }

        private static void Corner(TMP_Text text, Vector2 anchor, Vector2 offset)
        {
            RectTransform rt = text.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
            rt.anchoredPosition = offset;
        }

        private static void Effect<T>(Graphic target, Color color, float distance) where T : Shadow
        {
            var fx = target.gameObject.AddComponent<T>();
            fx.effectColor = color;
            fx.effectDistance = new Vector2(distance, -distance);
        }

        private static Image Box(Transform parent, string boxName, Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject(boxName, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        private static TMP_Text Text(Transform parent, string textName, Vector2 pos, Vector2 size, float fontSize, Color color,
            TextAlignmentOptions alignment, string content)
        {
            var go = new GameObject(textName, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.raycastTarget = false;
            EditorUtility.SetDirty(tmp);
            return tmp;
        }
    }
}
