using System.Collections.Generic;
using System.Linq;
using Jam.Core.State;
using Jam.Office3D.Director;
using Jam.Office3D.Interactables;
using Jam.Office3D.Sequences;
using UnityEditor;
using UnityEngine;
using L = Jam.Editor.Office3D.PS1MaterialLibrary;

namespace Jam.Editor.Office3D
{
    /// <summary>SetupS07Lockdown'ın kurduğu objeler (OfficeRoot/Act1/Lockdown). Konum/boyut yalnız ilk oluşturmada yazılır.</summary>
    internal static class S07Builder
    {
        private const string DoorPrompt = "[E] Kapıyı dene";
        private const string ReadyConversation = "a1_ready_to_leave";
        private const string LockdownConversation = "a1_lockdown";
        private const string LockedConversation = "a1_door_locked";
        private const int LampCount = 3;
        private static readonly Vector3 LampSize = new Vector3(0.03f, 0.06f, 0.06f);
        private static readonly Vector3 PlateSize = new Vector3(0.02f, 0.12f, 0.3f);
        private static readonly Vector3 PanelOffset = new Vector3(-0.03f, 0.35f, 0.75f); // kapı merkezine göre (iç yüz, kapının sağı)
        private const float LampSpacing = 0.09f;

        public static void Build(Transform officeRoot, Transform graybox, Transform act1, Transform sequences, Transform cameraPivot, Act1Assets a)
        {
            Transform root = SetupRetroScreen.Child(act1, "Lockdown").transform;
            Transform door = graybox.Find("GB_OfficeDoor");

            AudioSource rattle = S04Props.Audio(root, "Aud_DoorRattle", door.position, false);
            AudioSource slam = S04Props.Audio(root, "Aud_ElevatorSlam", graybox.Find("GB_ElevatorDoor_L").position, false);
            AudioSource clunk = S04Props.Audio(root, "Aud_LockClunk", door.position + PanelOffset, false);

            LockPanel panel = BuildPanel(root, door, clunk, a);
            ExitDoorInteractable exit = BuildDoor(door, rattle, a);

            var lockdown = PlayerRigBuilder.GetOrAdd<LockdownEffect>(SetupRetroScreen.Child(root, "Effect_Lockdown"));
            var so = S04Wire.Edit(lockdown);
            S04Wire.Ref(so, "elevatorDoors", act1.Find("ElevatorDoors").GetComponent<ElevatorDoors>());
            S04Wire.Ref(so, "lockPanel", panel);
            S04Wire.Ref(so, "slamSound", slam);
            S04Wire.Ref(so, "shakeTarget", cameraPivot);
            Transform lightsRoot = officeRoot.Find("Lights");
            S04Wire.Refs(so, "lights", lightsRoot == null ? new Object[0] : lightsRoot.GetComponentsInChildren<Light>(true).Cast<Object>().ToArray());
            so.ApplyModifiedPropertiesWithoutUndo();

            var seq = PlayerRigBuilder.GetOrAdd<ReturnSequence>(SetupRetroScreen.Child(root, "LockdownSeq"));
            so = S04Wire.Edit(seq);
            S04Wire.Enum(so, "returnBeat", (int)StoryBeat.A1_Chores); // yalnız Act1Exit oynatır; OfficeDirector listesinde değildir
            S04Wire.Enum(so, "nextBeat", (int)StoryBeat.A2_C1_Ready);
            S04Wire.Str(so, "conversationId", LockdownConversation);
            S04Wire.Ref(so, "dialogueRequested", a.DialogueRequested);
            S04Wire.Ref(so, "dialogueFinished", a.DialogueFinished);
            S04Wire.Ref(so, "inputLock", a.InputLock);
            S04Wire.Prop(so, "startDelay").floatValue = 0.2f;
            S04Wire.Refs(so, "beforeDialogue", new Object[] { lockdown });
            S04Wire.Refs(so, "afterDialogue", new Object[0]);
            so.ApplyModifiedPropertiesWithoutUndo();

            var act1Exit = PlayerRigBuilder.GetOrAdd<Act1Exit>(root.gameObject);
            so = S04Wire.Edit(act1Exit);
            S04Wire.Ref(so, "dialogueRequested", a.DialogueRequested);
            S04Wire.Ref(so, "dialogueFinished", a.DialogueFinished);
            S04Wire.Ref(so, "exitDoor", exit);
            S04Wire.Ref(so, "lockdownSequence", seq);
            S04Wire.Str(so, "readyConversationId", ReadyConversation);
            so.ApplyModifiedPropertiesWithoutUndo();

            var director = act1.Find("OfficeDirector").GetComponent<OfficeDirector>();
            so = S04Wire.Edit(director);
            S04Wire.Ref(so, "act1Exit", act1Exit);
            so.ApplyModifiedPropertiesWithoutUndo();

            AppendUnlockSteps(root, sequences, panel, a);
        }

        private static ExitDoorInteractable BuildDoor(Transform door, AudioSource rattle, Act1Assets a)
        {
            var exit = PlayerRigBuilder.GetOrAdd<ExitDoorInteractable>(door.gameObject);
            var so = S04Wire.Edit(exit);
            if (string.IsNullOrEmpty(S04Wire.Prop(so, "prompt").stringValue)) S04Wire.Str(so, "prompt", DoorPrompt);
            S04Wire.Ref(so, "timeline", a.Timeline);
            S04Wire.Ref(so, "dialogueRequested", a.DialogueRequested);
            S04Wire.Str(so, "lockedConversationId", LockedConversation);
            S04Wire.Ref(so, "rattleSound", rattle);
            so.ApplyModifiedPropertiesWithoutUndo();
            return exit;
        }

        private static LockPanel BuildPanel(Transform root, Transform door, AudioSource clunk, Act1Assets a)
        {
            Transform panelRoot = SetupRetroScreen.Child(root, "LockPanel").transform;
            bool fresh = panelRoot.Find("Plate") == null;
            if (fresh) panelRoot.position = door.position + PanelOffset;
            Block(panelRoot, "Plate", Vector3.zero, PlateSize, L.Flat("S07_LockPlate", new Color(0.15f, 0.15f, 0.17f)));
            var lamps = new List<Object>();
            for (int i = 0; i < LampCount; i++)
            {
                Vector3 local = new Vector3(-0.015f, 0f, (i - (LampCount - 1) * 0.5f) * LampSpacing);
                lamps.Add(Block(panelRoot, $"Lamp_{i + 1}", local, LampSize, L.Glow("S07_LockLamp", Color.white, 1f)).GetComponent<Renderer>());
            }

            var panel = PlayerRigBuilder.GetOrAdd<LockPanel>(panelRoot.gameObject);
            var so = S04Wire.Edit(panel);
            S04Wire.Ref(so, "timeline", a.Timeline);
            S04Wire.Ref(so, "beatChanged", a.BeatChanged);
            S04Wire.Refs(so, "lamps", lamps);
            S04Wire.Ref(so, "clunkSound", clunk);
            so.ApplyModifiedPropertiesWithoutUndo();
            return panel;
        }

        /// <summary>Her ReturnSeq_Cn'in afterDialogue listesinin sonuna (yoksa) ortak LockUnlockEffect ekler.</summary>
        private static void AppendUnlockSteps(Transform root, Transform sequences, LockPanel panel, Act1Assets a)
        {
            var unlock = PlayerRigBuilder.GetOrAdd<LockUnlockEffect>(SetupRetroScreen.Child(root, "Effect_LockUnlock"));
            var so = S04Wire.Edit(unlock);
            S04Wire.Ref(so, "lockPanel", panel);
            S04Wire.Ref(so, "timeline", a.Timeline);
            so.ApplyModifiedPropertiesWithoutUndo();

            foreach (ReturnSequence seq in sequences.GetComponentsInChildren<ReturnSequence>(true))
            {
                var sso = S04Wire.Edit(seq);
                SerializedProperty after = S04Wire.Prop(sso, "afterDialogue");
                bool has = false;
                for (int i = 0; i < after.arraySize; i++) has |= after.GetArrayElementAtIndex(i).objectReferenceValue == unlock;
                if (has) continue;
                after.arraySize++;
                after.GetArrayElementAtIndex(after.arraySize - 1).objectReferenceValue = unlock;
                sso.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static GameObject Block(Transform parent, string name, Vector3 local, Vector3 scale, Material material)
        {
            Transform existing = parent.Find(name);
            if (existing != null) return existing.gameObject;
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = local;
            go.transform.localScale = scale;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }
    }
}
