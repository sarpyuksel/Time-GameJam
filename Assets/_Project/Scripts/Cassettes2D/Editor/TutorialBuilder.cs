using Jam.Core.Events;
using Jam.Core.State;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using U = Jam.Cassettes2D.Setup.K1SetupUtil;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// "Jam > Tutorial > Kasetlere Tutorial Ekle": Cassette_1/2/3/4 sahnelerine kaset başı "Nasıl oynanır" kartını kurar
    /// (Overlay canvas, Sort Order 110: HUD 50 &lt; bu &lt; kaset sonu 120 &lt; VHS 200). Metinler TutorialContent'ten
    /// TUT_K{n}.asset'e yazılır. Tekrar çalıştırılabilir: eski UI_Tutorial silinip yeniden kurulur.
    /// </summary>
    internal static class TutorialBuilder
    {
        private const string Folder = U.PrefabFolder + "/Tutorial";
        private const string RootName = "UI_Tutorial";
        private static readonly Color Orange = CassetteMenuTheme.Lamp; // çekmece teması (ana menü)
        private static readonly Color Pink = CassetteMenuTheme.Glow;
        private static readonly Color Yellow = CassetteMenuTheme.Parchment;
        private static readonly Color Ink = CassetteMenuTheme.Maroon;
        private static readonly Color Cream = CassetteMenuTheme.Parchment;

        [MenuItem("Jam/Tutorial/Kasetlere Tutorial Ekle (Kaset 1-2-3-4)", priority = 1)]
        private static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { U.Error("Önce Play'den çık."); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string previous = SceneManager.GetActiveScene().path;
            U.EnsureFolder(Folder);

            Build("Cassette_1", Content("TUT_K1", TutorialContent.K1Header, TutorialContent.K1()), null);
            Build("Cassette_2", Content("TUT_K2", TutorialContent.K2Header, TutorialContent.K2()), typeof(PressGame));
            Build("Cassette_3", Content("TUT_K3", TutorialContent.K3Header, TutorialContent.K3()), null);
            // K4: kart açıkken oyuncu durur; gölge kaydı çalışırsa 6 sn sonra gölge oyuncunun üstünde doğup onu yakalar.
            Build("Cassette_4", Content("TUT_K4", TutorialContent.K4Header, TutorialContent.K4()), typeof(C4.C4ShadowRecorder));

            if (!string.IsNullOrEmpty(previous)) EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
            U.Log("Tutorial kuruldu: Cassette_1, Cassette_2, Cassette_3, Cassette_4.");
        }

        private static CassetteTutorialSO Content(string assetName, string header, CassetteTutorialSO.Page[] pages)
        {
            string path = $"{Folder}/{assetName}.asset";
            var so = AssetDatabase.LoadAssetAtPath<CassetteTutorialSO>(path);
            if (so == null)
            {
                so = ScriptableObject.CreateInstance<CassetteTutorialSO>();
                AssetDatabase.CreateAsset(so, path);
            }
            so.EditorAssign(header, pages, TutorialContent.NextHint, TutorialContent.StartHint, TutorialContent.PageFormat);
            EditorUtility.SetDirty(so);
            AssetDatabase.SaveAssets();
            return so;
        }

        private static void Build(string sceneName, CassetteTutorialSO content, System.Type hold)
        {
            string contentPath = AssetDatabase.GetAssetPath(content);
            Scene scene = EditorSceneManager.OpenScene($"{U.Root}/Scenes/{sceneName}.unity", OpenSceneMode.Single);
            // Sahne açılınca bellekteki varlık nesnesi düşebiliyor: bağlamadan önce diskten yeniden yükle.
            content = AssetDatabase.LoadAssetAtPath<CassetteTutorialSO>(contentPath);
            if (content == null) U.Error($"{sceneName}: tutorial içeriği yüklenemedi ({contentPath}).");
            foreach (GameObject go in scene.GetRootGameObjects()) if (go.name == RootName) Object.DestroyImmediate(go);

            var canvasGo = new GameObject(RootName);
            SceneManager.MoveGameObjectToScene(canvasGo, scene);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 110;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            var group = canvasGo.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            Transform c = canvasGo.transform;

            RectTransform dim = Box(c, "Dim", Vector2.zero, Vector2.zero, CassetteMenuTheme.WithAlpha(CassetteMenuTheme.Abyss, 0.9f)).rectTransform;
            dim.anchorMin = Vector2.zero;
            dim.anchorMax = Vector2.one;
            dim.offsetMin = dim.offsetMax = Vector2.zero;

            Image panel = Box(c, "Panel", Vector2.zero, new Vector2(1360f, 820f), Ink);
            Effect<Shadow>(panel, CassetteMenuTheme.WithAlpha(CassetteMenuTheme.Blood, 0.55f), 16f);
            Effect<Outline>(panel, Orange, 4f);
            Transform p = panel.transform;

            Image header = Box(p, "Header", new Vector2(0f, 365f), new Vector2(1360f, 90f), Orange);
            TMP_Text headerLabel = Text(header.transform, "HeaderLabel", Vector2.zero, new Vector2(1300f, 90f), 46, Ink, TextAlignmentOptions.Center);
            headerLabel.fontStyle = FontStyles.Bold;
            headerLabel.characterSpacing = 10f;
            TMP_Text title = Text(p, "Title", new Vector2(0f, 262f), new Vector2(1240f, 70f), 58, Pink, TextAlignmentOptions.Left);
            title.fontStyle = FontStyles.Bold;
            Box(p, "TitleUnderline", new Vector2(-470f, 220f), new Vector2(300f, 6f), Pink);

            RectTransform rows = Box(p, "Rows", new Vector2(0f, -40f), new Vector2(1240f, 500f), Color.clear).rectTransform;
            var vlg = rows.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 18f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            TutorialRowView template = RowTemplate(rows);

            TMP_Text pageLabel = Text(p, "PageLabel", new Vector2(-470f, -355f), new Vector2(300f, 50f), 32, new Color(1f, 1f, 1f, 0.5f), TextAlignmentOptions.Left);
            TMP_Text hint = Text(p, "HintLabel", new Vector2(300f, -355f), new Vector2(680f, 60f), 38, Yellow, TextAlignmentOptions.Right);
            hint.fontStyle = FontStyles.Bold;
            hint.gameObject.AddComponent<UiPulse>();

            var tutorial = canvasGo.AddComponent<CassetteTutorial>();
            U.Set(tutorial, "content", content);
            U.Set(tutorial, "group", group);
            U.Set(tutorial, "panel", panel.rectTransform);
            U.Set(tutorial, "headerLabel", headerLabel);
            U.Set(tutorial, "titleLabel", title);
            U.Set(tutorial, "pageLabel", pageLabel);
            U.Set(tutorial, "hintLabel", hint);
            U.Set(tutorial, "rowsRoot", rows);
            U.Set(tutorial, "rowTemplate", template);
            U.Set(tutorial, "advanceAction", SetupControls2D.Ref("UI/Advance"));
            U.Set(tutorial, "inputLock", U.Load<InputLockSO>(U.Root + "/ScriptableObjects/State/InputLock.asset"));
            U.Set(tutorial, "playSfx", U.Evt<AudioCueEventSO>("EVT_PlaySfx"));
            Behaviour held = null;
            if (hold != null)
                foreach (GameObject go in scene.GetRootGameObjects())
                    if ((held = go.GetComponentInChildren(hold, true) as Behaviour) != null) break;
            if (hold != null && held == null) U.Error($"{sceneName}: {hold.Name} bulunamadı, kart açıkken durdurulamayacak.");
            if (held != null) U.SetArray(tutorial, "holdUntilClosed", held);
            else U.SetArray(tutorial, "holdUntilClosed");

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        /// <summary>Satır şablonu: solda tuş çipleri (şablon çip), sağda açıklama. CassetteTutorial çoğaltır.</summary>
        private static TutorialRowView RowTemplate(Transform parent)
        {
            var row = new GameObject("RowTemplate", typeof(RectTransform));
            row.transform.SetParent(parent, false);
            var hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 28f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = hlg.childControlHeight = true;
            hlg.childForceExpandWidth = hlg.childForceExpandHeight = false;
            row.AddComponent<LayoutElement>().minHeight = 70f;

            var keys = new GameObject("Keys", typeof(RectTransform));
            keys.transform.SetParent(row.transform, false);
            var keysLayout = keys.AddComponent<HorizontalLayoutGroup>();
            keysLayout.spacing = 10f;
            keysLayout.childAlignment = TextAnchor.MiddleLeft;
            keysLayout.childControlWidth = true;
            keysLayout.childControlHeight = false;
            keysLayout.childForceExpandWidth = keysLayout.childForceExpandHeight = false;
            var keysElement = keys.AddComponent<LayoutElement>();
            keysElement.minWidth = keysElement.preferredWidth = 360f;
            keysElement.minHeight = 64f;

            Image chip = Box(keys.transform, "Key", Vector2.zero, new Vector2(72f, 64f), Cream);
            Effect<Shadow>(chip, new Color(0f, 0f, 0f, 0.55f), 5f);
            var chipLayout = chip.gameObject.AddComponent<HorizontalLayoutGroup>();
            chipLayout.padding = new RectOffset(20, 20, 4, 4);
            chipLayout.childControlWidth = chipLayout.childControlHeight = true;
            chipLayout.childForceExpandWidth = chipLayout.childForceExpandHeight = false;
            chip.gameObject.AddComponent<LayoutElement>().minWidth = 72f;
            TMP_Text keyLabel = Text(chip.transform, "Label", Vector2.zero, new Vector2(60f, 56f), 32, Ink, TextAlignmentOptions.Center);
            keyLabel.fontStyle = FontStyles.Bold;
            keyLabel.textWrappingMode = TextWrappingModes.NoWrap;

            TMP_Text text = Text(row.transform, "Text", Vector2.zero, new Vector2(800f, 64f), 36, Color.white, TextAlignmentOptions.Left);
            text.textWrappingMode = TextWrappingModes.Normal;
            text.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var view = row.AddComponent<TutorialRowView>();
            U.Set(view, "keysRoot", keys.transform);
            U.Set(view, "keyTemplate", keyLabel);
            U.Set(view, "text", text);
            return view;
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

        private static TMP_Text Text(Transform parent, string textName, Vector2 pos, Vector2 size, float fontSize, Color color, TextAlignmentOptions alignment)
        {
            var go = new GameObject(textName, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.raycastTarget = false;
            return tmp;
        }
    }
}
