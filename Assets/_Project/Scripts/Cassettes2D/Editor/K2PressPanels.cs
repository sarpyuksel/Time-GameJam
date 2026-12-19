using Jam.Core.Data;
using Jam.Core.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Jam.Cassettes2D.Setup.K2Ui;
using U = Jam.Cassettes2D.Setup.K1SetupUtil;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>Kaset 2 baskı tezgâhının alt yarısı ve kartları (yalnız Editor): tezgâh, üst bilgi + uyarı şeridi, sıçrama, tur kartları, final.</summary>
    internal static class K2PressPanels
    {
        private static readonly Color Ink = Hex("#2a211c");
        private static readonly Color Muted = Hex("#6d5848");
        private static readonly Color Cream = Hex("#f6edd8");
        private const string InkKeys = "1234567";
        private const string StencilKeys = "QWERTYUI";

        public static void Dock(Transform canvas, PressDockView view, PressGame game, PressTextsSO texts)
        {
            Panel(Box(canvas, "DockShade", 14, 577, 1252, 136), Hex("#000000", 0.2f), 18);
            RectTransform dock = Box(canvas, "Dock", 14, 572, 1252, 136);
            Panel(dock, Hex("#3a2922"), 18);
            TMP_Text inkHeader = Label(dock, "InkHeader", 134, 8, 376, 20, "", 11, Hex("#f6edd8", 0.72f), TextAlignmentOptions.Left, true);
            TMP_Text stencilHeader = Label(dock, "StencilHeader", 522, 8, 520, 20, "", 11, Hex("#f6edd8", 0.72f), TextAlignmentOptions.Left, true);

            RectTransform inkRow = Row(dock, "Inks", 134, 40, 376, 56, 6);
            int inkCount = InkKeys.Length;
            var inkButtons = new GameObject[inkCount];
            var swatches = new Image[inkCount];
            var rings = new GameObject[inkCount];
            for (int i = 0; i < inkCount; i++)
            {
                RectTransform cell = Box(inkRow, $"Ink_{i + 1}", 0, 0, 42, 42);
                Image border = Img(cell, K2PressArt.Circle, Hex("#140c08", 0.45f));
                Button(border, view.ClickInk, i);
                rings[i] = Img(At(cell, "Ring", 0, 0, 48, 48), K2PressArt.Circle, Hex("#fffaf3")).gameObject;
                swatches[i] = Img(At(cell, "Swatch", 0, 0, 38, 38), K2PressArt.Circle, Color.white);
                Img(At(cell, "Shine", -6, -7, 12, 8), K2PressArt.Circle, Hex("#ffffff", 0.28f));
                Key(cell, -17, -17, InkKeys[i].ToString());
                inkButtons[i] = cell.gameObject;
            }

            RectTransform stencilRow = Row(dock, "Stencils", 522, 36, 520, 80, 8);
            var stencilButtons = new GameObject[8];
            var bgs = new Image[8];
            var icons = new Image[8];
            for (int i = 0; i < 8; i++)
            {
                RectTransform cell = Box(stencilRow, $"Stencil_{i + 1}", 0, 0, 58, 74);
                bgs[i] = Panel(cell, Color.white, 10, true);
                Button(bgs[i], view.ClickStencil, i);
                icons[i] = Img(At(cell, "Icon", 0, 2, 36, 36), null, Color.white);
                icons[i].preserveAspect = true;
                Key(cell, -19, -27, StencilKeys[i].ToString());
                stencilButtons[i] = cell.gameObject;
            }

            RectTransform clear = Box(dock, "Clear", 14, 40, 108, 82);
            Button(Panel(clear, Hex("#6a727a"), 10), view.ClickClear);
            Panel(Box(clear, "Lid", 18, 8, 72, 8), Hex("#5e666e"), 3);
            Label(clear, "Label", 0, 30, 108, 24, "TEMİZLE", 13, Hex("#f4f7f8"), TextAlignmentOptions.Center, true);
            Label(clear, "Key", 0, 54, 108, 18, "GERİ SİL", 10, Hex("#f4f7f8", 0.7f), TextAlignmentOptions.Center, true);

            RectTransform deliver = Box(dock, "Deliver", 1054, 36, 184, 86);
            Image deliverBg = Panel(deliver, Hex("#6d7a72"), 12);
            Button(deliverBg, view.ClickDeliver);
            Label(deliver, "Label", 0, 16, 184, 34, "TESLİM ET", 22, Hex("#fffaf3"), TextAlignmentOptions.Center, true);
            Label(deliver, "Key", 0, 52, 184, 18, "ENTER", 11, Hex("#fffaf3", 0.75f), TextAlignmentOptions.Center, true);

            U.Set(view, "game", game);
            U.Set(view, "texts", texts);
            U.SetArray(view, "inkButtons", inkButtons);
            U.SetArray(view, "inkSwatches", swatches);
            U.SetArray(view, "inkRings", rings);
            U.SetArray(view, "stencilButtons", stencilButtons);
            U.SetArray(view, "stencilBgs", bgs);
            U.SetArray(view, "stencilIcons", icons);
            U.Set(view, "deliverBg", deliverBg);
            U.Set(view, "inkHeader", inkHeader);
            U.Set(view, "stencilHeader", stencilHeader);
        }

        public static void Hud(Transform canvas, PressGame game, PressTextsSO texts, Transform owner)
        {
            Label(canvas, "Title", 22, 14, 190, 28, "SANAT ATÖLYESİ", 20, Cream, TextAlignmentOptions.Left, true);

            RectTransform banner = Box(canvas, "Banner", 640 - 200, 206, 400, 46);
            Image bannerBg = Panel(banner, Hex("#f4ecdf"), 12);
            TMP_Text kicker = Label(banner, "Kicker", 0, 4, 400, 16, "", 10, Ink, TextAlignmentOptions.Center, true);
            TMP_Text message = Label(banner, "Message", 0, 19, 400, 24, "", 16, Ink, TextAlignmentOptions.Center, true);

            var view = owner.gameObject.AddComponent<PressHud>();
            U.Set(view, "game", game);
            U.Set(view, "texts", texts);
            U.Set(view, "banner", banner.gameObject);
            U.Set(view, "bannerBg", bannerBg);
            U.Set(view, "kicker", kicker);
            U.Set(view, "message", message);
        }

        /// <summary>Üst görev bandı: 5 küçük kağıt (biten resim boyalı), aralarında dolan ilerleme çizgisi, sağda "RESİM 2/5".</summary>
        public static void TaskBar(Transform canvas, PressGame game, PressTextsSO texts, Transform owner)
        {
            const int count = 5;
            const float first = 250f, step = 190f, size = 32f, cy = 24f;
            RectTransform track = Box(canvas, "TaskTrack", first, cy - 3, step * (count - 1), 6);
            Panel(track, Hex("#f6edd8", 0.16f), 3);
            Image fill = Img(Box(track, "Fill", 0, 0, step * (count - 1), 6), U.PlaceholderSprite("PH_Square", false), Hex("#e2b43a"));
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillAmount = 0f;

            var slots = new CanvasGroup[count];
            var frames = new Image[count];
            var layers = new Image[count * K2PressContent.MaxLayers];
            var labels = new TMP_Text[count];
            for (int i = 0; i < count; i++)
            {
                float cx = first + i * step;
                RectTransform slot = Box(canvas, $"Task_{i + 1}", cx - size * 0.5f, cy - size * 0.5f, size, size);
                slots[i] = slot.gameObject.AddComponent<CanvasGroup>();
                Image[] paper = Paper(slot, size, K2PressContent.MaxLayers, out _);
                for (int l = 0; l < paper.Length; l++) layers[i * K2PressContent.MaxLayers + l] = paper[l];
                frames[i] = slot.Find("Frame").GetComponent<Image>();
                labels[i] = Label(canvas, $"TaskLabel_{i + 1}", cx + size * 0.5f + 6, cy - 9, 110, 18, "", 11, Hex("#f6edd8", 0.7f),
                    TextAlignmentOptions.Left, true);
            }
            TMP_Text counter = Label(canvas, "TaskCounter", 1150, 14, 108, 24, "", 14, Cream, TextAlignmentOptions.Right, true);

            var view = owner.gameObject.AddComponent<PressTaskBar>();
            U.Set(view, "game", game);
            U.Set(view, "texts", texts);
            U.SetArray(view, "slots", slots);
            U.SetArray(view, "slotFrames", frames);
            U.SetArray(view, "slotLayers", layers);
            U.SetArray(view, "slotLabels", labels);
            U.Set(view, "fill", fill);
            U.Set(view, "counter", counter);
            U.SetInt(view, "layersPerSlot", K2PressContent.MaxLayers);
        }

        public static PressSplash Splash(Transform canvas, Transform owner)
        {
            RectTransform fx = Stretch(canvas, "Fx");
            var drops = new Image[40];
            for (int i = 0; i < drops.Length; i++) drops[i] = Img(At(fx, $"Drop_{i + 1:00}", 0, 0, 9, 9), K2PressArt.Circle, Color.white);
            Image wave = Img(At(fx, "Wave", 0, 0, 40, 40), K2PressArt.WaveRing, Color.white);
            var splash = owner.gameObject.AddComponent<PressSplash>();
            U.SetArray(splash, "drops", drops);
            U.Set(splash, "wave", wave);
            return splash;
        }

        public static void Cards(Transform canvas, PressGame game, PressTextsSO texts, Transform owner)
        {
            CanvasGroup intro = Overlay(canvas, "IntroCard", 0.55f, game);
            RectTransform ip = Box(intro.transform, "Panel", 380, 235, 520, 250);
            Panel(ip, Hex("#f4ecdf"), 16);
            Img(Box(ip, "Strip", 0, 0, 12, 250), null, Hex("#c43838"));
            TMP_Text header = Label(ip, "Header", 0, 28, 520, 24, "", 14, Hex("#c43838"), TextAlignmentOptions.Center, true);
            TMP_Text title = Label(ip, "Title", 0, 62, 520, 58, "", 46, Ink, TextAlignmentOptions.Center, true);
            TMP_Text subtitle = Label(ip, "Subtitle", 0, 126, 520, 26, "", 18, Muted);
            TMP_Text info = Label(ip, "Info", 0, 158, 520, 22, "", 14, Muted);
            Label(ip, "Hint", 0, 204, 520, 22, "1-7 mürekkep · Q-I kalıp · Boşluk bas · Enter teslim  —  Boşluk: başla", 13, Hex("#c43838"), TextAlignmentOptions.Center, true);


            var view = owner.gameObject.AddComponent<PressCards>();
            U.Set(view, "game", game);
            U.Set(view, "texts", texts);
            U.Set(view, "intro", intro);
            U.Set(view, "introHeader", header);
            U.Set(view, "introTitle", title);
            U.Set(view, "introSubtitle", subtitle);
            U.Set(view, "introInfo", info);
        }

        public static PressFinale Finale(Transform canvas, PressGame game)
        {
            RectTransform root = Stretch(canvas, "Finale");
            CanvasGroup card = Overlay(root, "FinaleCard", 0.7f, null);
            RectTransform panel = Box(card.transform, "Panel", 340, 96, 600, 528);
            Panel(panel, Hex("#f4ecdf"), 16);
            Label(panel, "Header", 0, 24, 600, 24, "KASET 2 TAMAMLANDI", 14, Hex("#c43838"), TextAlignmentOptions.Center, true);
            Label(panel, "Title", 0, 52, 600, 44, "Suluboya Çiçek Portresi", 32, Ink, TextAlignmentOptions.Center, true);
            RectTransform painting = Box(panel, "Painting", 170, 116, 260, 260);
            Image[] layers = Paper(painting, 260, K2PressContent.MaxLayers, out _);
            Label(panel, "Line", 0, 392, 600, 26, "Beş resim tamamlandı. Ofise dönülüyor...", 18, Muted);
            RectTransform button = Box(panel, "Button", 190, 440, 220, 48);
            Button(Panel(button, Hex("#e2b43a"), 10), game.Continue);
            Label(button, "Label", 0, 0, 220, 48, "DEVAM", 16, Ink, TextAlignmentOptions.Center, true);

            var finale = root.gameObject.AddComponent<PressFinale>();
            U.Set(finale, "game", game);
            U.Set(finale, "cassette", U.Load<CassetteDefinitionSO>(U.Root + "/ScriptableObjects/Cassettes/CAS_2_Painting.asset"));
            U.Set(finale, "cassetteCompleted", U.Evt<CassetteEventSO>("EVT_CassetteCompleted"));
            U.Set(finale, "group", card);
            U.Set(finale, "painting", painting);
            U.SetArray(finale, "paintingLayers", layers);
            return finale;
        }

        /// <summary>Tam ekran karartma (Stage dışına taşar) + CanvasGroup. game verilirse boşluğa tık = devam.</summary>
        private static CanvasGroup Overlay(Transform parent, string name, float dim, PressGame game)
        {
            RectTransform rt = Stretch(parent, name);
            Image bg = Img(Bleed(Stretch(rt, "Dim")), null, Hex("#0c0806", dim), true);
            if (game != null) Button(bg, game.Continue).transition = Selectable.Transition.None;
            var group = rt.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            return group;
        }

        private static RectTransform Row(Transform parent, string name, float x, float y, float w, float h, float spacing)
        {
            RectTransform row = Box(parent, name, x, y, w, h);
            var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = spacing * S;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = layout.childControlHeight = false;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;
            return row;
        }

        private static void Key(Transform cell, float cx, float cy, string label)
        {
            RectTransform badge = At(cell, "Key", cx, cy, 18, 18);
            Img(badge, K2PressArt.Circle, Hex("#1c1410"));
            Label(badge, "Label", 0, 0, 18, 18, label, 10, Cream, TextAlignmentOptions.Center, true);
        }
    }
}
