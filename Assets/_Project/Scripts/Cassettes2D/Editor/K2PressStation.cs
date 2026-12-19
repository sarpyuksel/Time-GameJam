using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Jam.Cassettes2D.Setup.K2Ui;
using U = Jam.Cassettes2D.Setup.K1SetupUtil;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>Kaset 2 baskı tezgâhının üst yarısı (yalnız Editor): arka plan, bant, kağıt + pres kafası, sipariş bileti.</summary>
    internal static class K2PressStation
    {
        private static readonly Color Ink = Hex("#2a211c");
        private static readonly Color Muted = Hex("#6d5848");

        public static void Background(Transform canvas)
        {
            Img(Bleed(Stretch(canvas, "Background")), null, Hex("#241814"));
            Img(Box(canvas, "Wash", -Wide, -Wide, 1280 + 2 * Wide, 214 + Wide), null, Hex("#2f201b"));
            Img(Box(canvas, "Floor", -Wide, 214, 1280 + 2 * Wide, 506 + Wide), null, Hex("#7b5340"));
            Img(Box(canvas, "FloorEdge", -Wide, 214, 1280 + 2 * Wide, 12), null, Hex("#5a3b2c"));
            Img(Box(canvas, "FloorLine", -Wide, 226, 1280 + 2 * Wide, 3), null, Hex("#8d6248"));
            Img(Box(canvas, "Glow", 640 - 390, 404 - 390, 780, 780), K2PressArt.Glow, Hex("#ffd6a0", 0.16f));
            Img(Box(canvas, "Stain_1", 64, 452, 52, 36), K2PressArt.Circle, Hex("#d7383b", 0.07f));
            Img(Box(canvas, "Stain_2", 1130, 469, 60, 42), K2PressArt.Circle, Hex("#2f6fe0", 0.07f));
            Img(Box(canvas, "Stain_3", 162, 677, 36, 26), K2PressArt.Circle, Hex("#2f9d62", 0.06f));
        }

        public static void Belt(Transform canvas, PressGame game, Transform owner)
        {
            const float width = 1280 + 2 * Wide;
            RectTransform belt = Box(canvas, "Belt", -Wide, 370, width, 68);
            Img(belt, null, Hex("#23282c"));
            Img(Box(belt, "Top", 0, 0, width, 7), null, Hex("#121518"));
            Img(Box(belt, "Bottom", 0, 61, width, 7), null, Hex("#121518"));
            var arrows = Box(belt, "Arrows", 0, 10, width, 48).gameObject.AddComponent<RawImage>();
            arrows.texture = K2PressArt.BeltTile;
            arrows.color = Hex("#8e969c");
            arrows.uvRect = new Rect(0f, 0f, width / 34f, 1f);
            arrows.raycastTarget = false;
            var view = owner.gameObject.AddComponent<PressBelt>();
            U.Set(view, "game", game);
            U.Set(view, "belt", arrows);
        }

        /// <summary>Bant üstündeki kağıt, ipucu/ret/parlama katmanları ve pres kafası. Kağıda tık = bas. Döner: katman kökü (sıçrama merkezi).</summary>
        public static RectTransform Board(Transform canvas, PressGame game, PressHints hints, PressSplash splash, PressDockView dock, Transform owner)
        {
            RectTransform board = At(canvas, "Board", 0, 0, 272, 272);
            board.anchorMin = board.anchorMax = new Vector2(0.5f, 1f);
            board.anchoredPosition = new Vector2(0f, -404f * S);
            Image[] layers = Paper(board, 272, K2PressContent.MaxLayers, out RectTransform paper);
            Button(board.Find("Frame").GetComponent<Image>(), dock.ClickBoard);

            Image ghost = Img(At(paper, "Ghost", 0, 0, 216, 216), null, Color.white);
            ghost.preserveAspect = true;
            Image reject = Img(At(paper, "Reject", 0, 0, 134, 134), null, Color.white);
            reject.preserveAspect = true;
            Image mark = Img(At(paper, "RejectMark", 0, 0, 64, 64), K2PressArt.Stencil(6), Hex("#c43838"));
            mark.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            Image flash = Panel(At(board, "Flash", 0, 0, 240, 240), Hex("#c42828", 0.38f), 4);

            RectTransform ram = At(board, "Ram", 0, 0, 52, 52);
            Panel(At(ram, "Handle", 0, -52, 18, 52), Hex("#8d5a3a"), 6);
            Img(At(ram, "Head", 0, 0, 52, 52), K2PressArt.Circle, Hex("#2a2428"));
            Image stamp = Img(At(ram, "Stamp", 0, 0, 30, 30), null, Color.white);
            stamp.preserveAspect = true;

            var view = owner.gameObject.AddComponent<PressBoardView>();
            U.Set(view, "game", game);
            U.Set(view, "hints", hints);
            U.Set(view, "splash", splash);
            U.Set(view, "board", board);
            U.SetArray(view, "layers", layers);
            U.Set(view, "ghost", ghost);
            U.Set(view, "reject", reject);
            U.Set(view, "rejectMark", mark);
            U.Set(view, "flash", flash);
            U.SetFloat(view, "travel", 1450f);

            var ramView = owner.gameObject.AddComponent<PressRamView>();
            U.Set(ramView, "game", game);
            U.Set(ramView, "ram", ram);
            U.Set(ramView, "stamp", stamp);
            U.SetFloat(ramView, "raisedY", 180f);
            return paper;
        }

        public static void Ticket(Transform canvas, PressGame game, PressHints hints, PressTextsSO texts, Transform owner)
        {
            Panel(Box(canvas, "TicketShade", 22, 59, 1244, 142), Hex("#140a06", 0.25f), 14);
            RectTransform ticket = Box(canvas, "Ticket", 18, 52, 1244, 142);
            Panel(ticket, Hex("#f4ecdf"), 14);
            Panel(Box(ticket, "Strip", 0, 0, 24, 142), Hex("#c43838"), 14);
            Img(Box(ticket, "StripFill", 12, 0, 12, 142), null, Hex("#c43838"));
            TMP_Text strip = Label(ticket, "StripLabel", 12 - 71, 71 - 12, 142, 24, "SİPARİŞ", 12, Hex("#fff6ee"), TextAlignmentOptions.Center, true);
            strip.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 90f);

            Image[] thumb = Paper(Box(ticket, "Thumb", 40, 15, 112, 112), 112, K2PressContent.MaxLayers, out _);
            RectTransform row = Box(ticket, "Cards", 168, 15, 836, 112);
            var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 8 * S;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = layout.childControlHeight = false;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;

            const int count = K2PressContent.MaxLayers;
            var cards = new RectTransform[count];
            var bgs = new Image[count];
            var shapes = new Image[count];
            var colors = new TMP_Text[count];
            var stencils = new TMP_Text[count];
            var oks = new GameObject[count];
            for (int i = 0; i < count; i++)
            {
                cards[i] = Box(row, $"Card_{i + 1}", 0, 0, 160, 112);
                bgs[i] = Panel(cards[i], Color.white, 10);
                Label(cards[i], "No", 10, 8, 40, 20, (i + 1).ToString("00"), 12, Hex("#46301e", 0.55f), TextAlignmentOptions.Left, true);
                oks[i] = Label(cards[i], "Ok", 90, 8, 60, 20, "TAMAM", 12, Hex("#1f7a4a"), TextAlignmentOptions.Right, true).gameObject;
                shapes[i] = Img(Box(cards[i], "Shape", 10, 43, 40, 40), null, Color.white);
                shapes[i].preserveAspect = true;
                colors[i] = Label(cards[i], "Color", 56, 41, 100, 22, "", 14, Ink, TextAlignmentOptions.Left, true);
                stencils[i] = Label(cards[i], "Stencil", 56, 64, 100, 20, "", 12, Muted, TextAlignmentOptions.Left);
            }

            RectTransform cover = Box(ticket, "Cover", 30, 8, 984, 126);
            Panel(cover, Hex("#e9dccb"), 10);
            Label(cover, "Mark", 0, 6, 984, 70, "?", 56, Hex("#c43838"), TextAlignmentOptions.Center, true);
            Label(cover, "Hint", 0, 80, 984, 28, "BİLET KAPALI — EZBERİNDEN BAS", 16, Muted, TextAlignmentOptions.Center, true);

            RectTransform box = Box(ticket, "ScoreBox", 1016, 15, 214, 112);
            Panel(box, Ink, 10);
            TMP_Text title = Label(box, "Title", 0, 8, 214, 24, "", 13, Hex("#e2b43a"), TextAlignmentOptions.Center, true);
            TMP_Text big = Label(box, "Big", 0, 34, 214, 38, "0", 30, Hex("#fffaf3"), TextAlignmentOptions.Center, true);
            TMP_Text line1 = Label(box, "Line1", 0, 72, 214, 18, "", 11, Hex("#f4ecdf", 0.75f));
            TMP_Text line2 = Label(box, "Line2", 0, 90, 214, 18, "", 11, Hex("#ffb4ae"));

            RectTransform timeBack = Box(ticket, "TimeBack", 168, 130, 836, 7);
            Panel(timeBack, Hex("#2a211c", 0.15f), 3);
            Image fill = Img(Box(timeBack, "Fill", 0, 0, 836, 7), U.PlaceholderSprite("PH_Square", false), Hex("#e2b43a"));
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;

            var view = owner.gameObject.AddComponent<PressTicketView>();
            U.Set(view, "game", game);
            U.Set(view, "hints", hints);
            U.Set(view, "texts", texts);
            U.SetArray(view, "thumbLayers", thumb);
            U.SetArray(view, "cards", cards);
            U.SetArray(view, "cardBgs", bgs);
            U.SetArray(view, "cardShapes", shapes);
            U.SetArray(view, "cardColors", colors);
            U.SetArray(view, "cardStencils", stencils);
            U.SetArray(view, "cardOks", oks);
            U.Set(view, "cover", cover.gameObject);
            U.Set(view, "title", title);
            U.Set(view, "big", big);
            U.Set(view, "line1", line1);
            U.Set(view, "line2", line2);
            U.Set(view, "timeFill", fill);
        }
    }
}
