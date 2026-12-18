using Jam.Core.State;
using Jam.Editor.Setup;
using Jam.Office3D.Diagnostics;
using Jam.Office3D.Director;
using Jam.Office3D.Interactables;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace Jam.Editor.Office3D
{
    /// <summary>SetupAct1'in sahne parçaları. Her metot idempotent: var olanı bulur, alanlarını yeniden bağlar.</summary>
    internal static class Act1SceneBuilder
    {
        private const float CoworkerHeight = 1.8f;
        private const float CoworkerRadius = 0.3f;
        private static readonly Vector3 CoworkerTriggerCenter = new Vector3(0f, 1f, -7.6f);
        private static readonly Vector3 CoworkerTriggerSize = new Vector3(2.4f, 2f, 1.2f);
        private static readonly Vector3 ClockFaceOffset = new Vector3(0f, 0f, -0.03f);
        private static readonly Vector2 ClockFaceSize = new Vector2(0.55f, 0.22f);
        private static readonly Color ClockColor = new Color(1f, 0.3f, 0.2f);
        private const int IgnoreRaycastLayer = 2;

        public static ElevatorDoors EnsureDoors(Transform act1, Transform graybox)
        {
            // Kapıları layout'taki KAPALI konuma getir (eski graybox açık konumdaydı).
            foreach (OfficeGrayboxLayout.Box box in OfficeGrayboxLayout.Props)
            {
                if (!box.Name.StartsWith("GB_ElevatorDoor")) continue;
                Transform door = graybox.Find(box.Name);
                if (door != null) door.position = box.Center;
            }
            var doors = PlayerRigBuilder.GetOrAdd<ElevatorDoors>(SetupRetroScreen.Child(act1, "ElevatorDoors"));
            var so = new SerializedObject(doors);
            so.FindProperty("leftDoor").objectReferenceValue = graybox.Find("GB_ElevatorDoor_L");
            so.FindProperty("rightDoor").objectReferenceValue = graybox.Find("GB_ElevatorDoor_R");
            so.ApplyModifiedPropertiesWithoutUndo();
            return doors;
        }

        public static ChoreInteractable EnsureChore(Transform graybox, string boxName, string conversationId, string prompt, Act1Assets a)
        {
            Transform box = graybox.Find(boxName);
            var chore = PlayerRigBuilder.GetOrAdd<ChoreInteractable>(box.gameObject);
            var so = new SerializedObject(chore);
            SetPromptIfEmpty(so, prompt);
            so.FindProperty("timeline").objectReferenceValue = a.Timeline;
            so.FindProperty("conversationId").stringValue = conversationId;
            SerializedProperty fade = so.FindProperty("fadeRenderers");
            fade.arraySize = 1;
            fade.GetArrayElementAtIndex(0).objectReferenceValue = box.GetComponent<Renderer>();
            so.ApplyModifiedPropertiesWithoutUndo();
            return chore;
        }

        /// <summary>
        /// Kasetçalar VE masadaki kaset (GB_Cassette1) takılabilir: kaset Interactable layer'ında olduğundan
        /// bileşensiz kalırsa kasetçaların önünde ışını keser. Kaset, layout'taki Cassette1Spot'a (masa yüzeyi) oturtulur.
        /// </summary>
        public static void EnsureCassettePlayer(Transform graybox, Transform markers, string prompt, Act1Assets a)
        {
            Transform spot = markers.Find("Cassette1Spot");
            foreach (var (name, position) in OfficeGrayboxLayout.Markers)
            {
                if (name == "Cassette1Spot" && spot != null) spot.position = position;
            }
            Transform cassette = graybox.Find("GB_Cassette1");
            if (cassette != null && spot != null) cassette.position = spot.position;

            ConfigureCassette(graybox.Find("GB_CassettePlayer").gameObject, prompt, a);
            if (cassette != null) ConfigureCassette(cassette.gameObject, prompt, a);
        }

        private static void ConfigureCassette(GameObject go, string prompt, Act1Assets a)
        {
            var player = PlayerRigBuilder.GetOrAdd<CassetteInteractable>(go);
            var so = new SerializedObject(player);
            SetPromptIfEmpty(so, prompt);
            so.FindProperty("timeline").objectReferenceValue = a.Timeline;
            so.FindProperty("cassetteEnterRequested").objectReferenceValue = a.CassetteEnterRequested;
            SerializedProperty list = so.FindProperty("cassettes");
            list.arraySize = a.Cassettes.Length;
            for (int i = 0; i < a.Cassettes.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = a.Cassettes[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Koridorda kapsül yer tutucu (A1_Chores'ta kaybolur) + önündeki DialogueTrigger (a1_coworker).</summary>
        public static void EnsureCoworker(Transform act1, Transform markers, Act1Assets a)
        {
            Transform root = SetupRetroScreen.Child(act1, "Coworker").transform;
            root.position = markers.Find("CoworkerSpot").position;
            Transform body = root.Find("GB_Coworker");
            if (body == null)
            {
                body = GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
                body.name = "GB_Coworker";
                body.SetParent(root, false);
            }
            body.localPosition = new Vector3(0f, CoworkerHeight * 0.5f, 0f);
            body.localScale = new Vector3(CoworkerRadius * 2f, CoworkerHeight * 0.5f, CoworkerRadius * 2f);

            var vis = PlayerRigBuilder.GetOrAdd<BeatVisibility>(root.gameObject);
            var vso = new SerializedObject(vis);
            vso.FindProperty("timeline").objectReferenceValue = a.Timeline;
            vso.FindProperty("beatChanged").objectReferenceValue = a.BeatChanged;
            vso.FindProperty("showFrom").intValue = (int)StoryBeat.None;
            vso.FindProperty("hideFrom").intValue = (int)StoryBeat.A1_Chores;
            SerializedProperty targets = vso.FindProperty("targets");
            targets.arraySize = 1;
            targets.GetArrayElementAtIndex(0).objectReferenceValue = body.gameObject;
            vso.ApplyModifiedPropertiesWithoutUndo();

            GameObject trigger = SetupRetroScreen.Child(act1, "Trigger_Coworker");
            trigger.layer = IgnoreRaycastLayer;
            trigger.transform.position = CoworkerTriggerCenter;
            var box = PlayerRigBuilder.GetOrAdd<BoxCollider>(trigger);
            box.isTrigger = true;
            box.size = CoworkerTriggerSize;
            var dt = PlayerRigBuilder.GetOrAdd<DialogueTrigger>(trigger);
            var tso = new SerializedObject(dt);
            tso.FindProperty("timeline").objectReferenceValue = a.Timeline;
            tso.FindProperty("requiredBeat").intValue = (int)StoryBeat.A1_Coworker;
            tso.FindProperty("conversationId").stringValue = "a1_coworker";
            tso.FindProperty("dialogueRequested").objectReferenceValue = a.DialogueRequested;
            tso.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void EnsureWallClock(Transform act1, Transform graybox, Act1Assets a)
        {
            GameObject go = SetupRetroScreen.Child(act1, "WallClockText");
            go.transform.position = graybox.Find("GB_WallClock").position + ClockFaceOffset;
            go.transform.rotation = Quaternion.identity;
            var text = PlayerRigBuilder.GetOrAdd<TextMeshPro>(go);
            text.rectTransform.sizeDelta = ClockFaceSize;
            text.alignment = TextAlignmentOptions.Center;
            text.enableAutoSizing = true;
            text.fontSizeMin = 0.1f;
            text.fontSizeMax = 10f;
            text.color = ClockColor;
            var clock = PlayerRigBuilder.GetOrAdd<WallClockDisplay>(go);
            var so = new SerializedObject(clock);
            so.FindProperty("timeline").objectReferenceValue = a.Timeline;
            so.FindProperty("beatChanged").objectReferenceValue = a.BeatChanged;
            so.FindProperty("label").objectReferenceValue = text;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void EnsureDirector(Transform act1, ElevatorDoors doors, ChoreInteractable[] chores, Act1Assets a)
        {
            var director = PlayerRigBuilder.GetOrAdd<OfficeDirector>(SetupRetroScreen.Child(act1, "OfficeDirector"));
            var so = new SerializedObject(director);
            so.FindProperty("timeline").objectReferenceValue = a.Timeline;
            so.FindProperty("beatChanged").objectReferenceValue = a.BeatChanged;
            so.FindProperty("dialogueRequested").objectReferenceValue = a.DialogueRequested;
            so.FindProperty("dialogueFinished").objectReferenceValue = a.DialogueFinished;
            so.FindProperty("elevatorDoors").objectReferenceValue = doors;
            SerializedProperty list = so.FindProperty("chores");
            list.arraySize = chores.Length;
            for (int i = 0; i < chores.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = chores[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>GEÇİCİ stub'lar: GameBootstrap, B-02 DialogueService ve B-03 SceneFlow gelince bileşenleri kapatılır.</summary>
        public static void EnsureStubs(Transform sceneRoot, Act1Assets a)
        {
            GameObject go = SetupRetroScreen.Child(sceneRoot, "DevStubs");

            var boot = new SerializedObject(PlayerRigBuilder.GetOrAdd<BootstrapStub>(go));
            boot.FindProperty("timeline").objectReferenceValue = a.Timeline;
            boot.FindProperty("inputLock").objectReferenceValue = a.InputLock;
            boot.ApplyModifiedPropertiesWithoutUndo();

            var dialogue = new SerializedObject(PlayerRigBuilder.GetOrAdd<DialogueStub>(go));
            dialogue.FindProperty("database").objectReferenceValue = a.Database;
            dialogue.FindProperty("dialogueRequested").objectReferenceValue = a.DialogueRequested;
            dialogue.FindProperty("dialogueFinished").objectReferenceValue = a.DialogueFinished;
            dialogue.FindProperty("inputLock").objectReferenceValue = a.InputLock;
            dialogue.FindProperty("advanceAction").objectReferenceValue = SetupControls3D.FindReference("Debug/AdvanceDialogue");
            dialogue.ApplyModifiedPropertiesWithoutUndo();

            var cassette = new SerializedObject(PlayerRigBuilder.GetOrAdd<CassetteEnterStub>(go));
            cassette.FindProperty("cassetteEnterRequested").objectReferenceValue = a.CassetteEnterRequested;
            cassette.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetPromptIfEmpty(SerializedObject so, string prompt)
        {
            SerializedProperty p = so.FindProperty("prompt");
            if (string.IsNullOrEmpty(p.stringValue)) p.stringValue = prompt;
        }
    }
}
