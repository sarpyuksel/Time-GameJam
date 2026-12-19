using Jam.Core.Events;
using UnityEditor;
using UnityEngine;

namespace Jam.Cassettes2D.C3.Editor
{
    /// <summary>
    /// K3 FossilTracker, kamera köşe FossilBarHud, Oda 4 FossilGate ve Altar kurulumu.
    /// </summary>
    internal static class K3HudAndGateBuilder
    {
        private static readonly Color GateColor = new(0.32f, 0.24f, 0.18f, 1f);
        private static readonly Color BarBgColor = new(0.14f, 0.12f, 0.11f, 0.85f);
        private static readonly Color AltarBaseColor = new(0.45f, 0.36f, 0.24f, 1f);
        private static readonly Color AmberColor = new(0.98f, 0.76f, 0.22f, 1f);

        public static FossilTracker BuildTracker(Transform root, IntEventSO collected, StringEventSO osd)
        {
            Transform tf = K3GrayboxBuilder.Child(root, "FossilTracker", Vector3.zero);
            var tracker = K3GrayboxBuilder.Ensure<FossilTracker>(tf.gameObject);
            var so = new SerializedObject(tracker);
            so.FindProperty("collected").objectReferenceValue = collected;
            so.FindProperty("osdTextRequested").objectReferenceValue = osd;
            so.FindProperty("totalCount").intValue = 4;
            so.ApplyModifiedPropertiesWithoutUndo();
            return tracker;
        }

        public static FossilBarHud BuildHud(Camera cam, K3GrayboxBuilder b, IntEventSO collected, FossilTracker tracker)
        {
            Transform existing = cam.transform.Find("HudAnchor");
            if (existing != null) Object.DestroyImmediate(existing.gameObject);

            Transform anchor = K3GrayboxBuilder.Child(cam.transform, "HudAnchor", new Vector3(-13.25f, 7.25f, 10f));
            Transform frame = b.VisualChild(anchor, "BarFrame", new Vector2(5.2f, 1.35f), BarBgColor, "UIWorld", 0);
            frame.localPosition = new Vector3(1.875f, 0f, 0f);

            var slots = new SpriteRenderer[4];
            for (int i = 0; i < 4; i++)
            {
                Transform slot = b.VisualChild(anchor, $"Slot_{i}", K3FossilBuilder.FossilShapes[i],
                    Color.black, "UIWorld", 1, K3FossilBuilder.FossilCircles[i]);
                slot.localPosition = new Vector3(1.25f * i, 0f, 0f);
                slots[i] = slot.GetComponent<SpriteRenderer>();
            }

            var hud = K3GrayboxBuilder.Ensure<FossilBarHud>(anchor.gameObject);
            var so = new SerializedObject(hud);
            so.FindProperty("collected").objectReferenceValue = collected;
            so.FindProperty("tracker").objectReferenceValue = tracker;
            so.FindProperty("anchor").objectReferenceValue = anchor;
            so.FindProperty("playSfx").objectReferenceValue = b.PlaySfx;
            SerializedProperty slotsProp = so.FindProperty("slots");
            SerializedProperty colorsProp = so.FindProperty("slotFoundColors");
            slotsProp.arraySize = 4; colorsProp.arraySize = 4;
            for (int i = 0; i < 4; i++)
            {
                slotsProp.GetArrayElementAtIndex(i).objectReferenceValue = slots[i];
                colorsProp.GetArrayElementAtIndex(i).colorValue = K3FossilBuilder.FossilColors[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return hud;
        }

        public static void BuildFossilGateAndAltar(K3GrayboxBuilder b, Transform shared,
            IntEventSO collected, StringEventSO osd, FossilTracker tracker)
        {
            Transform gateTf = K3GrayboxBuilder.Child(shared, "FossilGate", new Vector3(86f, 2.5f, 0f), 0);
            var trig = K3GrayboxBuilder.Ensure<BoxCollider2D>(gateTf.gameObject);
            trig.isTrigger = true; trig.size = new Vector2(4.5f, 5f); trig.offset = new Vector2(-1f, 0f);

            Transform blockerTf = K3GrayboxBuilder.Child(gateTf, "Blocker", Vector3.zero, b.GroundLayer);
            var blockCol = K3GrayboxBuilder.Ensure<BoxCollider2D>(blockerTf.gameObject);
            blockCol.size = new Vector2(2f, 5f); blockCol.isTrigger = false;

            Transform visRoot = K3GrayboxBuilder.Child(gateTf, "Visual", Vector3.zero);
            b.VisualChild(visRoot, "DoorBody", new Vector2(2f, 5f), GateColor, "Ground", 1);

            var gateSlots = new SpriteRenderer[4];
            for (int i = 0; i < 4; i++)
            {
                Transform s = b.VisualChild(visRoot, $"GateSlot_{i}", new Vector2(0.55f, 0.55f),
                    Color.black, "Ground", 2, K3FossilBuilder.FossilCircles[i]);
                s.localPosition = new Vector3(0f, -1.5f + i * 1f, 0f);
                gateSlots[i] = s.GetComponent<SpriteRenderer>();
            }

            var gate = K3GrayboxBuilder.Ensure<FossilGate>(gateTf.gameObject);
            var so = new SerializedObject(gate);
            so.FindProperty("collected").objectReferenceValue = collected;
            so.FindProperty("tracker").objectReferenceValue = tracker;
            so.FindProperty("requiredCount").intValue = 4;
            so.FindProperty("blocker").objectReferenceValue = blockCol;
            so.FindProperty("visual").objectReferenceValue = visRoot;
            so.FindProperty("openOffsetY").floatValue = 5f;
            so.FindProperty("playSfx").objectReferenceValue = b.PlaySfx;
            so.FindProperty("osdTextRequested").objectReferenceValue = osd;
            SerializedProperty sp = so.FindProperty("slotSprites");
            sp.arraySize = 4;
            for (int i = 0; i < 4; i++) sp.GetArrayElementAtIndex(i).objectReferenceValue = gateSlots[i];
            so.ApplyModifiedPropertiesWithoutUndo();

            Transform altar = K3GrayboxBuilder.Child(shared, "Altar", new Vector3(98f, 1.5f, 0f));
            b.VisualChild(altar, "Pedestal", new Vector2(2.6f, 1.4f), AltarBaseColor, "Props", 1).localPosition = new Vector3(0f, -0.8f, 0f);
            b.VisualChild(altar, "AmberMarker", new Vector2(1.1f, 1.1f), AmberColor, "Props", 2, true).localPosition = new Vector3(0f, 0.6f, 0f);
        }
    }
}
