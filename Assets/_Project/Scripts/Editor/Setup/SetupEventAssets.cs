using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using UnityEditor;
using UnityEngine;

namespace Jam.Editor.Setup
{
    /// <summary>ARCHITECTURE §5.2 kanal kataloğunu, TimelineState, InputLock ve DialogueDatabase asset'lerini oluşturur.
    /// TimelineState.beatChanged boşsa EVT_BeatChanged'e bağlar.</summary>
    internal static class SetupEventAssets
    {
        [MenuItem(JamSetupUtil.MenuRoot + "3 - Event ve State Asset'leri", priority = 103)]
        public static void Run()
        {
            int created = 0;

            Void("EVT_NewGameRequested", ref created);
            Void("EVT_GameFinished", ref created);
            Void("EVT_CreditsRequested", ref created);

            var beatChanged = Make<StoryBeatEventSO>("EVT_BeatChanged", ref created);

            Make<StringEventSO>("EVT_DialogueRequested", ref created);
            Make<StringEventSO>("EVT_DialogueFinished", ref created);
            Make<StringEventSO>("EVT_InteractPromptChanged", ref created);
            Make<StringEventSO>("EVT_OsdTextRequested", ref created);       // v1.2: VHS OSD köşe yazısı

            Make<CassetteEventSO>("EVT_CassetteEnterRequested", ref created);
            Make<CassetteEventSO>("EVT_CassetteCompleted", ref created);

            Make<BoolEventSO>("EVT_OfficeActiveChanged", ref created);
            Make<BoolEventSO>("EVT_TimeFreezeToggled", ref created);
            Make<BoolEventSO>("EVT_RewindToggled", ref created);
            Make<BoolEventSO>("EVT_EraChanged", ref created);

            Make<FloatEventSO>("EVT_TimeWarp", ref created);
            Make<FloatEventSO>("EVT_RewindEnergyChanged", ref created);    // v1.2: K2 terebentin 0..1

            Make<AudioCueEventSO>("EVT_PlaySfx", ref created);
            Make<AudioCueEventSO>("EVT_PlayMusic", ref created);

            var timeline = JamSetupUtil.EnsureAsset<TimelineStateSO>(JamSetupPaths.TimelineState, ref created);
            JamSetupUtil.EnsureAsset<InputLockSO>(JamSetupPaths.InputLock, ref created);
            JamSetupUtil.EnsureAsset<DialogueDatabaseSO>(JamSetupPaths.DialogueDatabase, ref created);

            WireTimeline(timeline, beatChanged);

            AssetDatabase.SaveAssets();
            JamSetupUtil.Log($"Event/State asset'leri tamam. Yeni: {created}.");
        }

        private static void Void(string assetName, ref int created)
        {
            JamSetupUtil.EnsureAsset<GameEventSO>($"{JamSetupPaths.Events}/{assetName}.asset", ref created);
        }

        private static T Make<T>(string assetName, ref int created) where T : ScriptableObject
        {
            return JamSetupUtil.EnsureAsset<T>($"{JamSetupPaths.Events}/{assetName}.asset", ref created);
        }

        private static void WireTimeline(TimelineStateSO timeline, StoryBeatEventSO beatChanged)
        {
            if (timeline == null || beatChanged == null) return;

            var so = new SerializedObject(timeline);
            SerializedProperty field = so.FindProperty("beatChanged");
            if (field == null)
            {
                JamSetupUtil.Error("TimelineStateSO.beatChanged alanı bulunamadı (Core değişmiş olabilir).");
                return;
            }
            if (field.objectReferenceValue == beatChanged) return;
            if (field.objectReferenceValue != null)
            {
                JamSetupUtil.Warn($"TimelineState.beatChanged başka bir asset'e bağlı ({field.objectReferenceValue.name}); dokunulmadı.");
                return;
            }

            field.objectReferenceValue = beatChanged;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(timeline);
            JamSetupUtil.Log("TimelineState.beatChanged ← EVT_BeatChanged bağlandı.");
        }
    }
}
