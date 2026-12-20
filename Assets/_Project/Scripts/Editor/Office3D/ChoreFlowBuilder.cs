using System.Collections.Generic;
using System.Linq;
using Jam.Core.State;
using Jam.Editor.Setup;
using Jam.Office3D.Director;
using Jam.Office3D.Ghost;
using Jam.Office3D.Interactables;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using L = Jam.Editor.Office3D.PS1MaterialLibrary;
using P = Jam.Editor.Office3D.OfficePalette;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Jam > Setup > 26: Perde 1 görev akışı. Görevler sıralı (evrak mühürle → sebilden su al → yazıcıyı çalıştır),
    /// ekranın üstünde görev yazısı ve sıradakinin üstünde süzülen işaret; ilk iki görevden sonra duvardan tıkırtı.
    /// Üçü bitince oda kilitlenir (25) ve hayalet oyuncunun önünde belirip kasetleri aramasını emreder; sonraki kasetler
    /// için hayalet fısıltıyla ipucu verir. Kasetler "[E] n. kaseti al" ile alınıp oynanır. 25'ten sonra çalıştır.
    /// </summary>
    internal static class ChoreFlowBuilder
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";
        private const string GroupName = "ChoreFlow";
        private const string KnockClipFormat = "Assets/ThirdParty/Kenney_ImpactSounds/Audio/impactWood_medium_00{0}.ogg";
        private const string GhostOrder = "a1_cassette1_appears";

        private static readonly (string box, string conversation, string prompt, string objective, Vector3? position, Vector3 size, float markerUp)[] Chores =
        {
            ("GB_Papers", "a1_chore_stamp", "[E] Evrakları mühürle", "GÖREV  ·  Masandaki evrakları mühürle", null, Vector3.zero, 0.35f),
            ("GB_Vending", "a1_chore_water", "[E] Su al", "GÖREV  ·  Sebilden bir bardak su al", new Vector3(-7.4f, 0.6f, 7.9f), new Vector3(0.55f, 1.2f, 0.55f), 0.85f),
            ("GB_Phone", "a1_chore_printer", "[E] Yazıcıyı çalıştır", "GÖREV  ·  Raporlar için yazıcıyı çalıştır", new Vector3(3f, 0.6f, 9.2f), new Vector3(0.8f, 1.2f, 0.7f), 0.85f),
        };

        private static readonly (StoryBeat beat, string text)[] BeatObjectives =
        {
            (StoryBeat.A2_C1_Ready, "Hayaletin sakladığı 1. kaseti bul"),
            (StoryBeat.A2_C2_Ready, "Hayaletin sakladığı 2. kaseti bul"),
            (StoryBeat.A2_C3_Ready, "Hayaletin sakladığı 3. kaseti bul"),
        };

        private static readonly (StoryBeat beat, string conversation)[] Hints =
        {
            (StoryBeat.A2_C2_Ready, "a2_c2_hint"),
            (StoryBeat.A2_C3_Ready, "a2_c3_hint"),
        };

        private static readonly Vector3[] KnockSpots = { new Vector3(-8f, 1.4f, 9.6f), new Vector3(8f, 1.4f, 9.6f), new Vector3(7.95f, 1.5f, 3f), new Vector3(0f, 1.6f, -2.1f) };
        private static readonly Color PanelColor = new Color(0.145f, 0.035f, 0.06f, 0.82f);
        private static readonly Color TextColor = new Color(0.89f, 0.79f, 0.64f);

        [MenuItem(JamSetupUtil.MenuRoot + "26 - Gorev Sirasi + Hayalet Emri", priority = 126)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Act1Assets a = Act1Assets.Load();
            if (a == null) return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject sceneRoot = PlayerRigBuilder.Find(scene, null, "OfficeSceneRoot");
            Transform officeRoot = sceneRoot != null ? sceneRoot.transform.Find("OfficeRoot") : null;
            Transform graybox = officeRoot != null ? officeRoot.Find("Graybox") : null;
            CharacterController player = sceneRoot != null ? sceneRoot.GetComponentsInChildren<CharacterController>(true).FirstOrDefault() : null;
            Transform pivot = player != null ? player.transform.Find("CameraPivot") : null;
            Transform ghostVisual = sceneRoot != null ? sceneRoot.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "GhostVisual") : null;
            if (graybox == null || pivot == null || ghostVisual == null)
            {
                JamSetupUtil.Error("Office_3D'de Graybox, Player/CameraPivot ya da GhostVisual yok. Önce 13, 16, 23 ve 25.");
                return;
            }

            Transform old = officeRoot.Find(GroupName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            Transform group = OfficeDressingBuilder.Group(officeRoot, GroupName);

            ChoreInteractable[] chores = OrderChores(graybox);
            if (chores == null) return;
            Canvas canvas = BuildGuide(group, chores, a);
            BuildKnocks(group, chores, a);
            BuildArrival(group, ghostVisual, pivot, a);
            BuildHints(group, a);
            PromptCassettes(graybox);
            HideEarlyApparition(sceneRoot.transform);
            foreach (Transform box in sceneRoot.GetComponentsInChildren<Transform>(true).Where(t => t.name == "CarriedBox").ToArray())
                Object.DestroyImmediate(box.gameObject); // hayalet kasetleri getirmez: elinde kutu olmasın
            SuspendWithOffice(sceneRoot, canvas);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            JamSetupUtil.Log("Görev akışı kuruldu: mühür → su → yazıcı (yazı + işaret + tıkırtı), hayaletin gelişi ve kaset ipuçları.");
        }

        private static ChoreInteractable[] OrderChores(Transform graybox)
        {
            var result = new ChoreInteractable[Chores.Length];
            for (int i = 0; i < Chores.Length; i++)
            {
                Transform box = graybox.Find(Chores[i].box);
                if (box == null || !box.TryGetComponent(out ChoreInteractable chore))
                {
                    JamSetupUtil.Error($"Graybox/{Chores[i].box} görevi yok. Önce 13.");
                    return null;
                }
                if (Chores[i].position.HasValue)
                {
                    box.position = Chores[i].position.Value;
                    box.localScale = Chores[i].size;
                    if (box.TryGetComponent(out Renderer r)) r.enabled = false; // görünen sebil / yazıcı paket modelidir
                }
                var so = new SerializedObject(chore);
                S04Wire.Str(so, "prompt", Chores[i].prompt);
                S04Wire.Str(so, "conversationId", Chores[i].conversation);
                S04Wire.Ref(so, "requires", i > 0 ? result[i - 1] : null);
                if (Chores[i].position.HasValue) so.FindProperty("fadeRenderers").arraySize = 0;
                so.ApplyModifiedPropertiesWithoutUndo();
                result[i] = chore;
            }
            return result;
        }

        private static Canvas BuildGuide(Transform group, ChoreInteractable[] chores, Act1Assets a)
        {
            var canvasGo = new GameObject("ObjectiveCanvas", typeof(RectTransform));
            canvasGo.transform.SetParent(group, false);
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            var panel = new GameObject("Panel", typeof(RectTransform));
            panel.transform.SetParent(canvasGo.transform, false);
            var prt = (RectTransform)panel.transform;
            prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(0.5f, 1f);
            prt.anchoredPosition = new Vector2(0f, -36f);
            prt.sizeDelta = new Vector2(820f, 64f);
            panel.AddComponent<Image>().color = PanelColor;

            var labelGo = new GameObject("Label", typeof(RectTransform));
            labelGo.transform.SetParent(panel.transform, false);
            var lrt = (RectTransform)labelGo.transform;
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = lrt.offsetMax = Vector2.zero;
            TextMeshProUGUI label = labelGo.AddComponent<TextMeshProUGUI>();
            label.fontSize = 30f;
            label.color = TextColor;
            label.alignment = TextAlignmentOptions.Center;
            panel.SetActive(false);

            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.name = "Marker";
            Object.DestroyImmediate(marker.GetComponent<Collider>());
            marker.transform.SetParent(group, false);
            marker.transform.localScale = Vector3.one * 0.09f;
            marker.transform.rotation = Quaternion.Euler(45f, 0f, 45f);
            marker.GetComponent<MeshRenderer>().sharedMaterial = L.Glow("GuideMarker", P.Amber, 2.5f);
            marker.SetActive(false);

            var guide = group.gameObject.AddComponent<ObjectiveGuide>();
            var so = new SerializedObject(guide);
            S04Wire.Ref(so, "timeline", a.Timeline);
            S04Wire.Ref(so, "beatChanged", a.BeatChanged);
            SerializedProperty steps = so.FindProperty("chores");
            steps.arraySize = chores.Length;
            for (int i = 0; i < chores.Length; i++)
            {
                SerializedProperty e = steps.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("chore").objectReferenceValue = chores[i];
                e.FindPropertyRelative("objective").stringValue = Chores[i].objective;
                e.FindPropertyRelative("markerOffset").vector3Value = Vector3.up * Chores[i].markerUp;
            }
            SerializedProperty beats = so.FindProperty("beats");
            beats.arraySize = BeatObjectives.Length;
            for (int i = 0; i < BeatObjectives.Length; i++)
            {
                SerializedProperty e = beats.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("beat").intValue = (int)BeatObjectives[i].beat;
                e.FindPropertyRelative("objective").stringValue = BeatObjectives[i].text;
            }
            S04Wire.Ref(so, "panel", panel);
            S04Wire.Ref(so, "label", label);
            S04Wire.Ref(so, "marker", marker.transform);
            so.ApplyModifiedPropertiesWithoutUndo();
            return canvas;
        }

        private static void BuildKnocks(Transform group, ChoreInteractable[] chores, Act1Assets a)
        {
            var go = new GameObject("Knocking");
            go.transform.SetParent(group, false);
            var source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.minDistance = 3f;
            source.maxDistance = 30f;
            var spots = new List<Object>();
            for (int i = 0; i < KnockSpots.Length; i++)
            {
                var spot = new GameObject($"KnockSpot_{i}").transform;
                spot.SetParent(go.transform, false);
                spot.position = KnockSpots[i];
                spots.Add(spot);
            }
            var clips = new List<Object>();
            for (int i = 0; i < 5; i++)
            {
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(string.Format(KnockClipFormat, i));
                if (clip != null) clips.Add(clip);
            }
            if (clips.Count == 0) JamSetupUtil.Warn("Tıkırtı sesi (impactWood_medium) bulunamadı.");

            var knocking = go.AddComponent<KnockingSound>();
            var so = new SerializedObject(knocking);
            S04Wire.Refs(so, "triggers", new List<Object> { chores[0], chores[1] });
            S04Wire.Ref(so, "source", source);
            S04Wire.Refs(so, "clips", clips);
            S04Wire.Refs(so, "spots", spots);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void BuildArrival(Transform group, Transform ghostVisual, Transform pivot, Act1Assets a)
        {
            GameObject figure = Object.Instantiate(ghostVisual.gameObject, group);
            figure.name = "ArrivalGhost";
            figure.transform.position = Vector3.zero;
            figure.SetActive(false);

            var arrival = group.gameObject.AddComponent<GhostArrival>();
            var so = new SerializedObject(arrival);
            S04Wire.Ref(so, "beatChanged", a.BeatChanged);
            S04Wire.Ref(so, "dialogueFinished", a.DialogueFinished);
            S04Wire.Enum(so, "arrivalBeat", (int)StoryBeat.A2_C1_Ready);
            S04Wire.Str(so, "conversationId", GhostOrder);
            S04Wire.Ref(so, "figure", figure);
            S04Wire.Ref(so, "playerCamera", pivot);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void BuildHints(Transform group, Act1Assets a)
        {
            var hints = group.gameObject.AddComponent<BeatConversation>();
            var so = new SerializedObject(hints);
            S04Wire.Ref(so, "beatChanged", a.BeatChanged);
            S04Wire.Ref(so, "dialogueRequested", a.DialogueRequested);
            SerializedProperty list = so.FindProperty("entries");
            list.arraySize = Hints.Length;
            for (int i = 0; i < Hints.Length; i++)
            {
                SerializedProperty e = list.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("beat").intValue = (int)Hints[i].beat;
                e.FindPropertyRelative("conversationId").stringValue = Hints[i].conversation;
                e.FindPropertyRelative("delay").floatValue = 1.2f;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void PromptCassettes(Transform graybox)
        {
            for (int n = 1; n <= 3; n++)
            {
                Transform cassette = graybox.Find($"GB_Cassette{n}");
                if (cassette == null || !cassette.TryGetComponent(out CassetteInteractable interactable)) continue;
                var so = new SerializedObject(interactable);
                S04Wire.Str(so, "prompt", $"[E] {n}. kaseti al");
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        /// <summary>Hayalet görevlerden önce görünmesin: koridor ucundaki siluet kapatılır (show = hide = A1_Elevator).</summary>
        private static void HideEarlyApparition(Transform sceneRoot)
        {
            Transform window = sceneRoot.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "ApparitionWindow");
            if (window == null || !window.TryGetComponent(out BeatVisibility vis)) return;
            var so = new SerializedObject(vis);
            so.FindProperty("hideFrom").intValue = (int)StoryBeat.A1_Elevator;
            SerializedProperty targets = so.FindProperty("targets");
            for (int i = 0; i < targets.arraySize; i++)
                if (targets.GetArrayElementAtIndex(i).objectReferenceValue is GameObject go) go.SetActive(false);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Kasete girilince görev yazısı da gizlensin: canvas OfficeSceneRoot'un askıya alma listesine eklenir.</summary>
        private static void SuspendWithOffice(GameObject sceneRoot, Canvas canvas)
        {
            if (!sceneRoot.TryGetComponent(out OfficeSceneRoot root)) return;
            var so = new SerializedObject(root);
            SerializedProperty list = so.FindProperty("disableWhileSuspended");
            for (int i = list.arraySize - 1; i >= 0; i--)
                if (list.GetArrayElementAtIndex(i).objectReferenceValue == null) list.DeleteArrayElementAtIndex(i);
            list.arraySize++;
            list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = canvas;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
