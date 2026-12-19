using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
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
    /// B-02 arayüzünü kurar: TMP font asset'leri, SMS balon prefab'ları ve PF_DialogueUI
    /// (Canvas Overlay, Sort Order 100, 1920×1080 Match 0.5) = DialogueService + diyalog bandı + SMS telefonu + etkileşim yazısı.
    /// Yeniden çalıştırmak güvenli: prefab'lar üzerine yazılır (GUID aynı kalır).
    /// </summary>
    internal static class DialogueUiBuilder
    {
        public const string PrefabPath = U.UiPrefabs + "/PF_DialogueUI.prefab";
        private const string BubbleInPath = U.UiPrefabs + "/PF_SmsBubble_In.prefab";
        private const string BubbleOutPath = U.UiPrefabs + "/PF_SmsBubble_Out.prefab";
        private const string BodyTtf = "Assets/ThirdParty/GoogleFonts_PixelifySans/PixelifySans-Variable.ttf";
        private const string HudTtf = "Assets/ThirdParty/GoogleFonts_VT323/VT323-Regular.ttf";

        [MenuItem(U.Menu + "Diyalog UI Prefab'ını Kur (B-02)", priority = 1)]
        private static void Menu()
        {
            if (Build()) U.Log($"Hazır: {PrefabPath}. Test için: Jam > Shell > Test_UI Sahnesini Kur.");
        }

        /// <summary>Prefab'ı kurar/günceller; başarılıysa true.</summary>
        public static bool Build()
        {
            U.EnsureFolder(U.UiPrefabs);
            TMP_FontAsset body = EnsureFont(BodyTtf, U.Fonts + "/FNT_PixelifySans SDF.asset");
            TMP_FontAsset hud = EnsureFont(HudTtf, U.Fonts + "/FNT_VT323 SDF.asset");
            InputActionReference advance = U.ActionRef("UI/Advance");
            if (body == null || hud == null || advance == null) return false;

            GameObject bubbleIn = SaveBubble(BubbleInPath, false, body);
            GameObject bubbleOut = SaveBubble(BubbleOutPath, true, body);

            var root = new GameObject("PF_DialogueUI", typeof(RectTransform));
            try
            {
                root.layer = LayerMask.NameToLayer("UI");
                var canvas = root.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 100;
                var scaler = root.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                scaler.matchWidthOrHeight = 0.5f;

                BuildPrompt(root.transform, hud);
                DialogueView dialogue = BuildDialogue(root.transform, body, advance);
                SmsView sms = BuildSms(root.transform, body, hud, bubbleIn, bubbleOut, advance);

                var service = root.AddComponent<DialogueService>();
                U.Set(service, "database", U.Load<DialogueDatabaseSO>(U.DatabasePath));
                U.Set(service, "dialogueRequested", U.Evt<StringEventSO>("EVT_DialogueRequested"));
                U.Set(service, "dialogueFinished", U.Evt<StringEventSO>("EVT_DialogueFinished"));
                U.Set(service, "inputLock", U.Load<InputLockSO>(U.InputLockPath));
                U.Set(service, "beatChanged", U.Evt<StoryBeatEventSO>("EVT_BeatChanged"));
                U.Set(service, "playSfx", U.Evt<AudioCueEventSO>("EVT_PlaySfx"));
                U.SetArray(service, "views", dialogue, sms);

                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                return true;
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        // --- Etkileşim yazısı: ekran ortasının biraz altında, metne göre büyüyen koyu hap ---
        private static void BuildPrompt(Transform parent, TMP_FontAsset font)
        {
            RectTransform pill = Rect(parent, "PromptRoot", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                                      new Vector2(0, -130), new Vector2(200, 60));
            Image(pill, WithAlpha(Navy, 0.75f), true);
            var layout = pill.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(24, 24, 6, 6);
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;
            var fitter = pill.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var group = pill.gameObject.AddComponent<CanvasGroup>();

            TextMeshProUGUI label = Text(Rect(pill, "Label", Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero),
                                         font, 46, Cream, TextAlignmentOptions.Center);
            label.textWrappingMode = TextWrappingModes.NoWrap;

            var view = pill.gameObject.AddComponent<InteractPromptView>();
            U.Set(view, "promptChanged", U.Evt<StringEventSO>("EVT_InteractPromptChanged"));
            U.Set(view, "label", label);
            U.Set(view, "group", group);
        }

        // --- Diyalog bandı: alt bant, %80 opak lacivert, ince kehribar çerçeve ---
        private static DialogueView BuildDialogue(Transform parent, TMP_FontAsset font, InputActionReference advance)
        {
            RectTransform root = Stretch(parent, "DialogueRoot");
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;

            RectTransform band = Rect(root, "Band", Vector2.zero, new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, 48), new Vector2(-360, 240));
            Image(band, WithAlpha(Navy, 0.8f));
            Frame(band, Amber, 3f);

            RectTransform nameRt = Rect(band, "SpeakerName", new Vector2(0, 1), Vector2.one, new Vector2(0, 1), new Vector2(40, -22), new Vector2(-80, 52));
            TextMeshProUGUI speaker = Text(nameRt, font, 40, Amber, TextAlignmentOptions.TopLeft);
            TextMeshProUGUI body = Text(Stretch(band, "Body", 40, 90, 80, 26), font, 36, PaleFluo, TextAlignmentOptions.TopLeft);
            body.lineSpacing = 10f;

            RectTransform icon = Rect(band, "ContinueIcon", new Vector2(1, 0), new Vector2(1, 0), new Vector2(0.5f, 0.5f), new Vector2(-46, 38), new Vector2(18, 18));
            icon.localRotation = Quaternion.Euler(0, 0, 45);
            Image(icon, Amber);

            var view = root.gameObject.AddComponent<DialogueView>();
            U.Set(view, "group", group);
            U.Set(view, "speakerName", speaker);
            U.Set(view, "body", body);
            U.Set(view, "continueIcon", icon.gameObject);
            U.Set(view, "advanceAction", advance);
            U.Set(view, "playSfx", U.Evt<AudioCueEventSO>("EVT_PlaySfx"));
            return view;
        }

        // --- SMS: sağda, 2000'ler telefonu (çelik gövde, koyu ekran, kehribar/krem balonlar) ---
        private static SmsView BuildSms(Transform parent, TMP_FontAsset font, TMP_FontAsset hud, GameObject bubbleIn, GameObject bubbleOut,
                                        InputActionReference advance)
        {
            RectTransform root = Stretch(parent, "SmsRoot");
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;

            RectTransform phone = Rect(root, "Phone", new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(560, 70), new Vector2(540, 900));
            Image(phone, Steel, true);
            Image(Rect(phone, "Earpiece", new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f), new Vector2(0, -28), new Vector2(90, 10)), Navy, true);
            Image(Rect(phone, "HomeButton", new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0.5f), new Vector2(0, 46), new Vector2(70, 30)), NavyLight, true);

            RectTransform screen = Stretch(phone, "Screen", 22, 22, 54, 92);
            Image(screen, Navy);

            RectTransform header = Rect(screen, "Header", new Vector2(0, 1), Vector2.one, new Vector2(0.5f, 1), Vector2.zero, new Vector2(0, 84));
            Image(header, NavyLight);
            Image(Rect(header, "Line", Vector2.zero, new Vector2(1, 0), new Vector2(0.5f, 0), Vector2.zero, new Vector2(0, 2)), Amber);
            TextMeshProUGUI contact = Text(Stretch(header, "Contact", 22, 120, 0, 0), font, 36, Cream, TextAlignmentOptions.MidlineLeft);
            TextMeshProUGUI clock = Text(Stretch(header, "Clock", 0, 22, 0, 0), hud, 40, PaleFluo, TextAlignmentOptions.MidlineRight);

            RectTransform list = Stretch(screen, "Bubbles", 0, 0, 84, 0);
            list.gameObject.AddComponent<RectMask2D>();
            var layout = list.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(18, 18, 22, 22);
            layout.spacing = 14;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            GameObject typing = BubbleHierarchy(list, "Typing", false, font, WithAlpha(Cream, 0.85f));
            typing.GetComponentInChildren<TMP_Text>().text = "...";
            var typingGroup = typing.AddComponent<CanvasGroup>();
            typing.SetActive(false);

            var view = root.gameObject.AddComponent<SmsView>();
            U.Set(view, "group", group);
            U.Set(view, "phonePanel", phone);
            U.Set(view, "contactName", contact);
            U.Set(view, "clockText", clock);
            U.Set(view, "bubbleContainer", list);
            U.Set(view, "incomingBubblePrefab", bubbleIn);
            U.Set(view, "outgoingBubblePrefab", bubbleOut);
            U.Set(view, "typingIndicator", typingGroup);
            U.Set(view, "advanceAction", advance);
            U.Set(view, "playSfx", U.Evt<AudioCueEventSO>("EVT_PlaySfx"));
            return view;
        }

        private static GameObject SaveBubble(string path, bool outgoing, TMP_FontAsset font)
        {
            var temp = new GameObject("Temp", typeof(RectTransform));
            try
            {
                GameObject bubble = BubbleHierarchy(temp.transform, System.IO.Path.GetFileNameWithoutExtension(path), outgoing, font,
                                                    outgoing ? Amber : Cream);
                return PrefabUtility.SaveAsPrefabAsset(bubble, path);
            }
            finally
            {
                Object.DestroyImmediate(temp);
            }
        }

        /// <summary>Satır (sağa/sola yaslı) → balon gövdesi (pivot köşede) → metin (LayoutElement ile en fazla genişlik).</summary>
        private static GameObject BubbleHierarchy(Transform parent, string name, bool outgoing, TMP_FontAsset font, Color color)
        {
            RectTransform row = Rect(parent, name, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var rowLayout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            rowLayout.childAlignment = outgoing ? TextAnchor.UpperRight : TextAnchor.UpperLeft;
            rowLayout.childControlWidth = rowLayout.childControlHeight = true;
            rowLayout.childForceExpandWidth = rowLayout.childForceExpandHeight = false;

            RectTransform shape = Rect(row, "Bubble", Vector2.zero, Vector2.zero, new Vector2(outgoing ? 1 : 0, 1), Vector2.zero, Vector2.zero);
            Image(shape, color, true);
            var shapeLayout = shape.gameObject.AddComponent<HorizontalLayoutGroup>();
            shapeLayout.padding = new RectOffset(18, 18, 12, 12);
            shapeLayout.childControlWidth = shapeLayout.childControlHeight = true;
            shapeLayout.childForceExpandWidth = shapeLayout.childForceExpandHeight = false;

            RectTransform textRt = Rect(shape, "Text", Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            Text(textRt, font, 30, Navy, TextAlignmentOptions.TopLeft);
            textRt.gameObject.AddComponent<LayoutElement>().preferredWidth = 380;
            return row.gameObject;
        }
    }
}
