using System.Collections.Generic;
using System.Linq;
using Jam.Core.State;
using Jam.Editor.Setup;
using Jam.Office3D.Director;
using Jam.Office3D.Ghost;
using Jam.Office3D.Player;
using Jam.Office3D.Sequences;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Jam.Editor.Office3D
{
    /// <summary>S-04 sahne parçaları: etkiler, ReturnSequence'ler, hayalet, Director bağlantısı. Hepsi idempotent.</summary>
    internal static class S04Builder
    {
        private const string StepClipFormat = "Assets/ThirdParty/Kenney_ImpactSounds/Audio/footstep_carpet_00{0}.ogg";
        private const int StepClipCount = 5;
        private const string ExcludedLight = "GB_Light_Elevator";
        private static readonly Vector3 HandLocal = new Vector3(0.22f, -0.22f, 0.55f);
        private static readonly Vector3 SupportSpotPos = new Vector3(3.9f, 0f, 5.2f);
        private static readonly Vector3 DeskLookTarget = new Vector3(0f, 0f, 2.5f);
        private static readonly Vector3[] SpawnPositions = { new Vector3(0f, 0f, -9.3f), new Vector3(-0.6f, 0f, -8f), new Vector3(0.6f, 0f, -7f) };

        public sealed class Effects
        {
            public TrashThrowEffect Trash; public ScreenCutEffect Cut; public PhoneBuzzEffect Phone; public LampOnEffect Lamp;
            public RewardPopEffect PopC1, PopC2, PopC3;
        }

        public static Effects BuildEffects(Transform act2, Transform graybox, Transform playerPivot, Act1Assets a)
        {
            Transform props = SetupRetroScreen.Child(act2, "Props").transform;
            Transform audio = SetupRetroScreen.Child(act2, "Audio").transform;
            Transform fx = SetupRetroScreen.Child(act2, "Effects").transform;
            Transform hand = SetupRetroScreen.Child(playerPivot, "HandPoint").transform;
            if (hand.localPosition == Vector3.zero) hand.localPosition = HandLocal;

            AudioSource thud = S04Props.Audio(audio, "Aud_Thud", graybox.Find("GB_Trash").position, false);
            AudioSource cut = S04Props.Audio(audio, "Aud_ScreenCut", graybox.Find("GB_Monitor").position, false);
            AudioSource buzz = S04Props.Audio(audio, "Aud_Buzz", graybox.Find("GB_Phone").position, true);
            AudioSource click = S04Props.Audio(audio, "Aud_LampClick", graybox.Find("GB_DeskLamp").position, false);
            AudioSource pop = S04Props.Audio(audio, "Aud_RewardPop", graybox.Find("GB_Desk").position, false);

            var e = new Effects();
            var so = S04Wire.Edit(e.Trash = PlayerRigBuilder.GetOrAdd<TrashThrowEffect>(SetupRetroScreen.Child(fx, "Effect_TrashThrow")));
            S04Wire.Ref(so, "bill", S04Props.Bill(props).transform);
            S04Wire.Ref(so, "handPoint", hand);
            S04Wire.Ref(so, "trash", graybox.Find("GB_Trash"));
            S04Wire.Ref(so, "thudSound", thud);
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject excel = S04Props.ExcelScreen(props);
            so = S04Wire.Edit(e.Cut = PlayerRigBuilder.GetOrAdd<ScreenCutEffect>(SetupRetroScreen.Child(fx, "Effect_ScreenCut")));
            S04Wire.Refs(so, "show", new Object[] { excel });
            S04Wire.Refs(so, "hide", new Object[0]);
            S04Wire.Ref(so, "cutSound", cut);
            so.ApplyModifiedPropertiesWithoutUndo();

            so = S04Wire.Edit(e.Phone = PlayerRigBuilder.GetOrAdd<PhoneBuzzEffect>(SetupRetroScreen.Child(fx, "Effect_PhoneBuzz")));
            S04Wire.Ref(so, "phone", graybox.Find("GB_Phone"));
            S04Wire.Ref(so, "buzzSound", buzz);
            so.ApplyModifiedPropertiesWithoutUndo();

            so = S04Wire.Edit(e.Lamp = PlayerRigBuilder.GetOrAdd<LampOnEffect>(SetupRetroScreen.Child(fx, "Effect_LampOn")));
            Gate(so, a, StoryBeat.A2_C2_Return);
            S04Wire.Ref(so, "lamp", S04Props.DeskLampLight(props));
            S04Wire.Ref(so, "clickSound", click);
            so.ApplyModifiedPropertiesWithoutUndo();

            e.PopC1 = Pop(fx, "Effect_Pop_C1", S04Props.RewardC1(props), pop, StoryBeat.A2_C1_Return, a);
            e.PopC2 = Pop(fx, "Effect_Pop_C2", S04Props.RewardC2(props), pop, StoryBeat.A2_C2_Return, a);
            e.PopC3 = Pop(fx, "Effect_Pop_C3", S04Props.RewardC3(props), pop, StoryBeat.A2_C3_Return, a);

            // Gri Excel ekranı sekanstan sonra kalıcıdır (Ready(3)+). Sekansın kendisi ScreenCutEffect ile açar.
            var vis = S04Wire.Edit(PlayerRigBuilder.GetOrAdd<BeatVisibility>(SetupRetroScreen.Child(fx, "Vis_ExcelScreen")));
            S04Wire.Ref(vis, "timeline", a.Timeline);
            S04Wire.Ref(vis, "beatChanged", a.BeatChanged);
            S04Wire.Enum(vis, "showFrom", (int)StoryBeat.A2_C3_Ready);
            S04Wire.Enum(vis, "hideFrom", (int)StoryBeat.None);
            S04Wire.Refs(vis, "targets", new Object[] { excel });
            vis.ApplyModifiedPropertiesWithoutUndo();
            return e;
        }

        public static ReturnSequence[] BuildSequences(Transform act2, Effects e, Act1Assets a)
        {
            Transform root = SetupRetroScreen.Child(act2, "Sequences").transform;
            return new[]
            {
                Sequence(root, "ReturnSeq_C1", StoryBeat.A2_C1_Return, StoryBeat.A2_C2_Ready, "a2_c1_return", new SequenceEffect[] { e.Trash }, new SequenceEffect[] { e.PopC1 }, a),
                Sequence(root, "ReturnSeq_C2", StoryBeat.A2_C2_Return, StoryBeat.A2_C3_Ready, "a2_c2_return_sms", new SequenceEffect[] { e.Cut, e.PopC2, e.Phone }, new SequenceEffect[] { e.Lamp }, a),
                Sequence(root, "ReturnSeq_C3", StoryBeat.A2_C3_Return, StoryBeat.A3_Confrontation, "a2_c3_return", new SequenceEffect[0], new SequenceEffect[] { e.PopC3 }, a),
            };
        }

        public static void BuildGhost(Transform act2, Transform officeRoot, Transform markers, Transform playerPivot, Act1Assets a)
        {
            Transform ghost = SetupRetroScreen.Child(act2, "Ghost").transform;
            Transform spots = SetupRetroScreen.Child(ghost, "Spots").transform;
            GameObject visual = S04Props.GhostVisual(ghost);
            Transform support = Spot(spots, "Support", SupportSpotPos, Quaternion.LookRotation(DeskLookTarget - SupportSpotPos));
            Transform doorMarker = markers.Find("GhostSpot_Door");
            Transform wait = Spot(spots, "Wait", doorMarker != null ? doorMarker.position : new Vector3(4.3f, 0f, 3f), Quaternion.Euler(0f, -90f, 0f));
            var spawns = new List<Object>();
            for (int i = 0; i < SpawnPositions.Length; i++) spawns.Add(Spot(spots, $"Spawn_{i + 1}", SpawnPositions[i], Quaternion.identity));

            AudioSource steps = S04Props.Audio(SetupRetroScreen.Child(act2, "Audio").transform, "Aud_GhostSteps", new Vector3(0f, 0f, 0f), false);
            Transform lightsRoot = officeRoot.Find("Lights");
            Light[] lights = lightsRoot == null ? new Light[0] : lightsRoot.GetComponentsInChildren<Light>(true).Where(l => l.name != ExcludedLight).ToArray();

            var haunting = PlayerRigBuilder.GetOrAdd<GhostHaunting>(ghost.gameObject);
            var hso = S04Wire.Edit(haunting);
            S04Wire.Ref(hso, "visual", visual);
            S04Wire.Refs(hso, "spawnPoints", spawns);
            S04Wire.Ref(hso, "playerCamera", playerPivot);
            S04Wire.Ref(hso, "stepsSource", steps);
            S04Wire.Refs(hso, "stepClips", LoadStepClips());
            S04Wire.Refs(hso, "flickerLights", lights);
            hso.ApplyModifiedPropertiesWithoutUndo();
            haunting.enabled = false; // GhostController Fear evresinde açar
            EditorUtility.SetDirty(haunting);

            var controller = PlayerRigBuilder.GetOrAdd<GhostController>(ghost.gameObject);
            var cso = S04Wire.Edit(controller);
            S04Wire.Ref(cso, "timeline", a.Timeline);
            S04Wire.Ref(cso, "beatChanged", a.BeatChanged);
            S04Wire.Ref(cso, "visual", visual);
            S04Wire.Ref(cso, "haunting", haunting);
            S04Wire.Ref(cso, "supportSpot", support);
            S04Wire.Ref(cso, "waitSpot", wait);
            cso.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void WireDirector(Transform act1, ReturnSequence[] sequences)
        {
            OfficeDirector director = act1.Find("OfficeDirector").GetComponent<OfficeDirector>();
            var so = S04Wire.Edit(director);
            S04Wire.Refs(so, "returnSequences", sequences);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Gate(SerializedObject so, Act1Assets a, StoryBeat playBeat)
        {
            S04Wire.Ref(so, "timeline", a.Timeline);
            S04Wire.Ref(so, "beatChanged", a.BeatChanged);
            S04Wire.Enum(so, "playBeat", (int)playBeat);
        }

        private static RewardPopEffect Pop(Transform fx, string name, GameObject reward, AudioSource pop, StoryBeat playBeat, Act1Assets a)
        {
            var effect = PlayerRigBuilder.GetOrAdd<RewardPopEffect>(SetupRetroScreen.Child(fx, name));
            var so = S04Wire.Edit(effect);
            Gate(so, a, playBeat);
            S04Wire.Ref(so, "reward", reward);
            S04Wire.Ref(so, "popSound", pop);
            so.ApplyModifiedPropertiesWithoutUndo();
            return effect;
        }

        private static ReturnSequence Sequence(Transform root, string name, StoryBeat returnBeat, StoryBeat nextBeat, string conversationId,
            SequenceEffect[] before, SequenceEffect[] after, Act1Assets a)
        {
            var seq = PlayerRigBuilder.GetOrAdd<ReturnSequence>(SetupRetroScreen.Child(root, name));
            var so = S04Wire.Edit(seq);
            S04Wire.Enum(so, "returnBeat", (int)returnBeat);
            S04Wire.Enum(so, "nextBeat", (int)nextBeat);
            S04Wire.Str(so, "conversationId", conversationId);
            S04Wire.Ref(so, "dialogueRequested", a.DialogueRequested);
            S04Wire.Ref(so, "dialogueFinished", a.DialogueFinished);
            S04Wire.Ref(so, "inputLock", a.InputLock);
            S04Wire.Refs(so, "beforeDialogue", before);
            S04Wire.Refs(so, "afterDialogue", after);
            so.ApplyModifiedPropertiesWithoutUndo();
            return seq;
        }

        private static Transform Spot(Transform parent, string name, Vector3 position, Quaternion rotation)
        {
            bool existed = parent.Find(name) != null;
            Transform t = SetupRetroScreen.Child(parent, name).transform;
            if (!existed) t.SetPositionAndRotation(position, rotation);
            return t;
        }

        private static Object[] LoadStepClips()
        {
            var clips = new List<Object>();
            for (int i = 0; i < StepClipCount; i++)
            {
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(string.Format(StepClipFormat, i));
                if (clip != null) clips.Add(clip);
            }
            if (clips.Count == 0) JamSetupUtil.Warn("Adım sesi klibi bulunamadı (Kenney footstep_carpet). GhostHaunting.stepClips elle doldurulmalı.");
            return clips.ToArray();
        }
    }
}
