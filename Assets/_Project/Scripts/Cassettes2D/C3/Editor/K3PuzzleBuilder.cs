using Jam.Core.Events;
using Jam.Core.State;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;

namespace Jam.Cassettes2D.C3.Editor
{
    /// <summary>K3 Oda 2 bulmaca objelerini (blok, plaka, geçit), oda portallarını ve TestPlayer'ı kurar (idempotent).</summary>
    internal static class K3PuzzleBuilder
    {
        private static readonly Color BlockColor = new Color(0.65f, 0.54f, 0.36f, 1f);
        private static readonly Color PlateColor = new Color(0.85f, 0.47f, 0.26f, 1f);
        private static readonly Color GateColor = new Color(0.43f, 0.34f, 0.23f, 1f);
        private static readonly Color PlayerColor = new Color(0.91f, 0.85f, 0.71f, 1f);
        private static readonly Color PortalColor = new Color(0.32f, 0.78f, 0.85f, 0.75f);

        public static void BuildRoom2Puzzle(K3GrayboxBuilder builder, Transform shared, int groundLayer, AudioCueEventSO playSfx)
        {
            BuildPushableBlock(builder, shared, new Vector3(18f, 9.05f, 0f), groundLayer, playSfx);
            SecretGate gate = BuildSecretGate(builder, shared, new Vector3(50f, 9.5f, 0f), groundLayer, playSfx);
            BuildPressurePlate(builder, shared, new Vector3(36f, 8.05f, 0f), gate, playSfx);
        }

        public static void ConfigurePortal(K3GrayboxBuilder builder, Transform portalTf, Transform destination,
            Vector2 triggerSize, bool showVisual, AudioCueEventSO playSfx)
        {
            portalTf.localScale = Vector3.one;
            portalTf.gameObject.layer = 0;
            var col = K3GrayboxBuilder.Ensure<BoxCollider2D>(portalTf.gameObject);
            col.isTrigger = true; col.size = triggerSize; col.offset = Vector2.zero;
            if (showVisual) builder.VisualChild(portalTf, "PortalVisual", triggerSize, PortalColor, "Ground", 1);

            var so = new SerializedObject(K3GrayboxBuilder.Ensure<C3RoomPortal>(portalTf.gameObject));
            so.FindProperty("destination").objectReferenceValue = destination;
            so.FindProperty("playSfx").objectReferenceValue = playSfx;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void BuildTestPlayer(GameObject go, K3GrayboxBuilder builder,
            int playerLayer, int ancientLayer, int ruinedLayer, EraVariant[] variants,
            BoolEventSO eraChanged, FloatEventSO timeWarp, AudioCueEventSO playSfx,
            InputLockSO inputLock, Transform camTransform)
        {
            go.layer = playerLayer;
            go.transform.position = new Vector3(2f, 0.8f, 0f);
            go.transform.localScale = Vector3.one;

            ConfigureBody(K3GrayboxBuilder.Ensure<Rigidbody2D>(go), 1f, 3f);
            var col = K3GrayboxBuilder.Ensure<BoxCollider2D>(go);
            col.size = new Vector2(1f, 1.5f); col.offset = Vector2.zero;
            builder.VisualChild(go.transform, "Visual", new Vector2(1f, 1.5f), PlayerColor, "Player", 2).gameObject.layer = playerLayer;

            var ability = K3GrayboxBuilder.Ensure<EraShiftAbility>(go);
            var abilitySo = new SerializedObject(ability);
            abilitySo.FindProperty("inputLock").objectReferenceValue = inputLock;
            abilitySo.FindProperty("eraChanged").objectReferenceValue = eraChanged;
            abilitySo.FindProperty("timeWarp").objectReferenceValue = timeWarp;
            abilitySo.FindProperty("playSfx").objectReferenceValue = playSfx;
            abilitySo.FindProperty("playerCollider").objectReferenceValue = col;
            abilitySo.FindProperty("ancientMask").intValue = 1 << ancientLayer;
            abilitySo.FindProperty("ruinedMask").intValue = 1 << ruinedLayer;
            SerializedProperty list = abilitySo.FindProperty("variants");
            list.arraySize = variants.Length;
            for (int i = 0; i < variants.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = variants[i];
            abilitySo.ApplyModifiedPropertiesWithoutUndo();

            var moverSo = new SerializedObject(K3GrayboxBuilder.Ensure<C3DebugMover>(go));
            moverSo.FindProperty("inputLock").objectReferenceValue = inputLock;
            moverSo.FindProperty("eraShift").objectReferenceValue = ability;
            moverSo.FindProperty("debugCamera").objectReferenceValue = camTransform;
            moverSo.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void BuildPushableBlock(K3GrayboxBuilder builder, Transform parent,
            Vector3 localPos, int groundLayer, AudioCueEventSO playSfx)
        {
            Transform tf = K3GrayboxBuilder.Child(parent, "PushableBlock", localPos, groundLayer);
            tf.localScale = Vector3.one;
            ConfigureBody(K3GrayboxBuilder.Ensure<Rigidbody2D>(tf.gameObject), 6f, 1f);
            var col = K3GrayboxBuilder.Ensure<BoxCollider2D>(tf.gameObject);
            col.size = new Vector2(2f, 2f); col.offset = Vector2.zero;
            builder.VisualChild(tf, "Visual", new Vector2(2f, 2f), BlockColor, "Ground", 1).gameObject.layer = groundLayer;

            var so = new SerializedObject(K3GrayboxBuilder.Ensure<PushableBlock>(tf.gameObject));
            so.FindProperty("mass").floatValue = 6f;
            so.FindProperty("playSfx").objectReferenceValue = playSfx;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static SecretGate BuildSecretGate(K3GrayboxBuilder builder, Transform parent,
            Vector3 localPos, int groundLayer, AudioCueEventSO playSfx)
        {
            Transform tf = K3GrayboxBuilder.Child(parent, "SecretGate", localPos, groundLayer);
            tf.localScale = Vector3.one;
            var col = K3GrayboxBuilder.Ensure<BoxCollider2D>(tf.gameObject);
            col.size = new Vector2(1f, 3f); col.offset = Vector2.zero; col.isTrigger = false;
            Transform vis = builder.VisualChild(tf, "Visual", new Vector2(1f, 3f), GateColor, "Ground", 1);
            vis.gameObject.layer = groundLayer;

            var gate = K3GrayboxBuilder.Ensure<SecretGate>(tf.gameObject);
            var so = new SerializedObject(gate);
            so.FindProperty("blocker").objectReferenceValue = col;
            so.FindProperty("visual").objectReferenceValue = vis;
            so.FindProperty("openOffsetY").floatValue = 3f;
            so.FindProperty("openSeconds").floatValue = 0.8f;
            so.FindProperty("playSfx").objectReferenceValue = playSfx;
            so.FindProperty("startOpen").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();
            return gate;
        }

        private static void BuildPressurePlate(K3GrayboxBuilder builder, Transform parent,
            Vector3 localPos, SecretGate gate, AudioCueEventSO playSfx)
        {
            Transform tf = K3GrayboxBuilder.Child(parent, "PressurePlate", localPos, 0);
            tf.localScale = Vector3.one;
            var col = K3GrayboxBuilder.Ensure<BoxCollider2D>(tf.gameObject);
            col.isTrigger = true; col.size = new Vector2(2f, 0.6f); col.offset = new Vector2(0f, 0.25f);
            Transform vis = builder.VisualChild(tf, "Visual", new Vector2(2f, 0.3f), PlateColor, "Ground", 1);
            vis.localPosition = new Vector3(0f, 0.1f, 0f);

            var plate = K3GrayboxBuilder.Ensure<PressurePlate>(tf.gameObject);
            var so = new SerializedObject(plate);
            so.FindProperty("blockOnly").boolValue = true;
            so.FindProperty("latch").boolValue = true;
            so.FindProperty("visual").objectReferenceValue = vis;
            so.FindProperty("pressDepth").floatValue = 0.12f;
            so.FindProperty("playSfx").objectReferenceValue = playSfx;
            so.ApplyModifiedPropertiesWithoutUndo();

            UnityEvent onPressed = plate.EditorOnPressed;
            for (int i = onPressed.GetPersistentEventCount() - 1; i >= 0; i--)
                UnityEventTools.RemovePersistentListener(onPressed, i);
            UnityEventTools.AddPersistentListener(onPressed, gate.Open);
            EditorUtility.SetDirty(plate);
        }

        private static void ConfigureBody(Rigidbody2D rb, float mass, float gravityScale)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
            rb.mass = mass; rb.gravityScale = gravityScale;
        }
    }
}
