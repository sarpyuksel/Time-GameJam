using System.Linq;
using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using Jam.Editor.Setup;
using Jam.Office3D.Diagnostics;
using Jam.Office3D.Director;
using Jam.Office3D.Interactables;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// S-03: Perde 1'i Office_3D graybox'ına bağlar (elle kurulum yok). Önce 9 ve 10 çalışmış olmalı. Tekrar çalıştırmak güvenli.
    /// Asansör kapıları + OfficeDirector, 3 görev, kasetçalar, iş arkadaşı yer tutucusu + DialogueTrigger, duvar saati,
    /// geçici stub'lar (BootstrapStub, DialogueStub, CassetteEnterStub) ve placeholder JSON'un DialogueDatabase'e eklenmesi.
    /// Etkileşim etiketleri yalnız BOŞSA yazılır; sonra Inspector'dan değiştirilebilir.
    /// </summary>
    internal static class SetupAct1
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";
        private const string PlaceholderJson = JamSetupPaths.Root + "/Data/Dialogue/_placeholder_act1.json";

        private static readonly (string box, string conversation, string prompt)[] Chores =
        {
            ("GB_Vending", "a1_chore_water", "[E] Su al"),       // Jam > Setup > 26 sebilin önüne taşır
            ("GB_Papers", "a1_chore_stamp", "[E] Evrakları mühürle"),
            ("GB_Phone", "a1_chore_printer", "[E] Yazıcıyı çalıştır"), // Jam > Setup > 26 yazıcının önüne taşır
        };
        private const string CassettePrompt = "[E] Kaseti tak";

        [MenuItem(JamSetupUtil.MenuRoot + "13 - Perde 1 Kur (S-03)", priority = 113)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            SetupControls3D.Run();

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject sceneRoot = PlayerRigBuilder.Find(scene, null, "OfficeSceneRoot");
            Transform officeRoot = sceneRoot != null ? sceneRoot.transform.Find("OfficeRoot") : null;
            Transform graybox = officeRoot != null ? officeRoot.Find("Graybox") : null;
            Transform markers = officeRoot != null ? officeRoot.Find("Markers") : null;
            if (graybox == null || markers == null || sceneRoot.transform.Find("DebugHud") == null)
            {
                JamSetupUtil.Error("Office_3D hazır değil. Önce 'Jam > Setup > 9' ve '10'u çalıştır.");
                return;
            }

            var a = Act1Assets.Load();
            if (a == null) return;
            EnsurePlaceholderInDatabase(a.Database);

            Transform act1 = SetupRetroScreen.Child(officeRoot, "Act1").transform;
            ElevatorDoors doors = Act1SceneBuilder.EnsureDoors(act1, graybox);
            ChoreInteractable[] chores = Chores
                .Select(c => Act1SceneBuilder.EnsureChore(graybox, c.box, c.conversation, c.prompt, a))
                .ToArray();
            Act1SceneBuilder.EnsureCassettePlayer(graybox, markers, CassettePrompt, a);
            Act1SceneBuilder.EnsureCoworker(act1, markers, a);
            Act1SceneBuilder.EnsureWallClock(act1, graybox, a);
            Act1SceneBuilder.EnsureDirector(act1, doors, chores, a);
            Act1SceneBuilder.EnsureStubs(sceneRoot.transform, a);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            JamSetupUtil.Log("Perde 1 hazır. Play: SMS → kapı → koridorda iş arkadaşı → 3 görev (serbest sıra) → kasetçalar [E].");
        }

        private static void EnsurePlaceholderInDatabase(DialogueDatabaseSO database)
        {
            var json = AssetDatabase.LoadAssetAtPath<TextAsset>(PlaceholderJson);
            if (json == null)
            {
                JamSetupUtil.Warn($"Bulunamadı: {PlaceholderJson} (Faruk'un JSON'ları varsa sorun değil).");
                return;
            }
            var so = new SerializedObject(database);
            SerializedProperty files = so.FindProperty("<Files>k__BackingField");
            for (int i = 0; i < files.arraySize; i++)
            {
                if (files.GetArrayElementAtIndex(i).objectReferenceValue == json) return;
            }
            files.arraySize++;
            files.GetArrayElementAtIndex(files.arraySize - 1).objectReferenceValue = json;
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            JamSetupUtil.Log("DialogueDatabase'e _placeholder_act1.json eklendi (PLACEHOLDER).");
        }
    }

    /// <summary>S-03 menüsünün kullandığı asset'ler (tek yerden yüklenir).</summary>
    internal sealed class Act1Assets
    {
        public TimelineStateSO Timeline { get; private set; }
        public InputLockSO InputLock { get; private set; }
        public StoryBeatEventSO BeatChanged { get; private set; }
        public StringEventSO DialogueRequested { get; private set; }
        public StringEventSO DialogueFinished { get; private set; }
        public CassetteEventSO CassetteEnterRequested { get; private set; }
        public DialogueDatabaseSO Database { get; private set; }
        public CassetteDefinitionSO[] Cassettes { get; private set; }

        public static Act1Assets Load()
        {
            var a = new Act1Assets
            {
                Timeline = AssetDatabase.LoadAssetAtPath<TimelineStateSO>(JamSetupPaths.TimelineState),
                InputLock = AssetDatabase.LoadAssetAtPath<InputLockSO>(JamSetupPaths.InputLock),
                BeatChanged = Event<StoryBeatEventSO>("EVT_BeatChanged"),
                DialogueRequested = Event<StringEventSO>("EVT_DialogueRequested"),
                DialogueFinished = Event<StringEventSO>("EVT_DialogueFinished"),
                CassetteEnterRequested = Event<CassetteEventSO>("EVT_CassetteEnterRequested"),
                Database = AssetDatabase.LoadAssetAtPath<DialogueDatabaseSO>(JamSetupPaths.DialogueDatabase),
                Cassettes = AssetDatabase.FindAssets("t:CassetteDefinitionSO", new[] { JamSetupPaths.Cassettes })
                    .Select(g => AssetDatabase.LoadAssetAtPath<CassetteDefinitionSO>(AssetDatabase.GUIDToAssetPath(g)))
                    .Where(c => c != null).OrderBy(c => c.Id).ToArray(),
            };
            bool ok = a.Timeline != null && a.InputLock != null && a.BeatChanged != null && a.DialogueRequested != null
                      && a.DialogueFinished != null && a.CassetteEnterRequested != null && a.Database != null && a.Cassettes.Length > 0;
            if (!ok) JamSetupUtil.Error("State/Event/Cassette asset'leri eksik. Önce 'Jam > Setup > Hepsini Çalıştır'.");
            return ok ? a : null;
        }

        private static T Event<T>(string assetName) where T : Object
        {
            return AssetDatabase.LoadAssetAtPath<T>($"{JamSetupPaths.Events}/{assetName}.asset");
        }
    }
}
