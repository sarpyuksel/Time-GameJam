using Jam.Core.Events;
using Jam.Core.State;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;

namespace Jam.Cassettes2D.C3.Editor
{
    /// <summary>
    /// K3 bulmaca objelerini (PushableBlock, PressurePlate, SecretGate) ve TestPlayer'ı kurar.
    /// </summary>
    internal static class K3PuzzleBuilder
    {
        private static readonly Color BlockColor = new(0.65f, 0.54f, 0.36f, 1f);
        private static readonly Color PlateColor = new(0.85f, 0.47f, 0.26f, 1f);
        private static readonly Color GateColor = new(0.43f, 0.34f, 0.23f, 1f);
        private static readonly Color PlayerColor = new(0.91f, 0.85f, 0.71f, 1f);
        private static readonly Color PickaxeColor = new(0.75f, 0.78f, 0.82f, 1f);

        public static void BuildRoom2Puzzle(K3GrayboxBuilder b, Transform shared)
        {
            BuildPushableBlock(b, shared, "PushableBlock", new Vector3(35f, 11.05f, 0f));
            SecretGate upperGate = BuildSecretGate(b, shared, "SecretGate_Upper", new Vector3(68f, 11.75f, 0f), 3.5f);
            SecretGate lowerGate = BuildSecretGate(b, shared, "SecretGate_Lower", new Vector3(68f, 1.75f, 0f), 3.5f);
            BuildPressurePlate(b, shared, "PressurePlate_Upper", new Vector3(57f, 10.05f, 0f), upperGate);
            BuildPressurePlate(b, shared, "PressurePlate_Lower", new Vector3(57f, 0.05f, 0f), lowerGate);
        }

        public static void BuildPushableBlock(K3GrayboxBuilder b, Transform parent, string name, Vector3 localPos)
        {
            Transform tf = K3GrayboxBuilder.Child(parent, name, localPos, b.GroundLayer);
            ConfigureBody(K3GrayboxBuilder.Ensure<Rigidbody2D>(tf.gameObject), 6f, 1f);
            var col = K3GrayboxBuilder.Ensure<BoxCollider2D>(tf.gameObject);
            col.size = new Vector2(2f, 2f); col.offset = Vector2.zero;
            b.VisualChild(tf, "Visual", new Vector2(2f, 2f), BlockColor, "Ground", 1).gameObject.layer = b.GroundLayer;

            var so = new SerializedObject(K3GrayboxBuilder.Ensure<PushableBlock>(tf.gameObject));
            so.FindProperty("mass").floatValue = 6f;
            so.FindProperty("playSfx").objectReferenceValue = b.PlaySfx;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void BuildTestPlayer(GameObject go, K3GrayboxBuilder b, EraVariant[] variants,
            FloatEventSO timeWarp, InputLockSO inputLock, Transform camTransform)
        {
            go.layer = b.PlayerLayer;
            go.transform.position = new Vector3(3f, 0.8f, 0f);
            go.transform.localScale = Vector3.one;
            K3GrayboxBuilder.ClearChildren(go.transform);

            ConfigureBody(K3GrayboxBuilder.Ensure<Rigidbody2D>(go), 1f, 3f);
            var col = K3GrayboxBuilder.Ensure<BoxCollider2D>(go);
            col.size = new Vector2(0.82f, 1.42f); col.offset = new Vector2(0f, -0.04f);

            Transform facingRoot = K3GrayboxBuilder.Child(go.transform, "FacingRoot", Vector3.zero, b.PlayerLayer);
            b.VisualChild(facingRoot, "Visual", new Vector2(1f, 1.5f), PlayerColor, "Player", 2).gameObject.layer = b.PlayerLayer;
            Transform pickVis = K3GrayboxBuilder.Child(facingRoot, "PickaxePivot", new Vector3(0.45f, 0.1f, 0f), b.PlayerLayer);
            b.VisualChild(pickVis, "Blade", new Vector2(0.75f, 0.22f), PickaxeColor, "Player", 3).localPosition = new Vector3(0.32f, 0f, 0f);

            var ability = K3GrayboxBuilder.Ensure<EraShiftAbility>(go);
            var abilitySo = new SerializedObject(ability);
            abilitySo.FindProperty("inputLock").objectReferenceValue = inputLock;
            abilitySo.FindProperty("eraChanged").objectReferenceValue = b.EraChanged;
            abilitySo.FindProperty("timeWarp").objectReferenceValue = timeWarp;
            abilitySo.FindProperty("playSfx").objectReferenceValue = b.PlaySfx;
            abilitySo.FindProperty("playerCollider").objectReferenceValue = col;
            abilitySo.FindProperty("ancientMask").intValue = 1 << b.AncientLayer;
            abilitySo.FindProperty("ruinedMask").intValue = 1 << b.RuinedLayer;
            SerializedProperty list = abilitySo.FindProperty("variants");
            list.arraySize = variants.Length;
            for (int i = 0; i < variants.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = variants[i];
            abilitySo.ApplyModifiedPropertiesWithoutUndo();

            var pickaxe = K3GrayboxBuilder.Ensure<PickaxeTool>(go);
            var pickSo = new SerializedObject(pickaxe);
            pickSo.FindProperty("inputLock").objectReferenceValue = inputLock;
            pickSo.FindProperty("facingSource").objectReferenceValue = facingRoot;
            pickSo.FindProperty("visual").objectReferenceValue = pickVis;
            pickSo.FindProperty("diggableMask").intValue = (1 << b.GroundLayer) | (1 << b.AncientLayer) | (1 << b.RuinedLayer);
            pickSo.FindProperty("playSfx").objectReferenceValue = b.PlaySfx;
            pickSo.ApplyModifiedPropertiesWithoutUndo();

            var mover = K3GrayboxBuilder.Ensure<C3DebugMover>(go);
            var moverSo = new SerializedObject(mover);
            moverSo.FindProperty("inputLock").objectReferenceValue = inputLock;
            moverSo.FindProperty("eraShift").objectReferenceValue = ability;
            moverSo.FindProperty("pickaxe").objectReferenceValue = pickaxe;
            moverSo.FindProperty("facingVisual").objectReferenceValue = facingRoot;
            moverSo.FindProperty("debugCamera").objectReferenceValue = camTransform;
            moverSo.ApplyModifiedPropertiesWithoutUndo();

            var hit = K3GrayboxBuilder.Ensure<C3PlayerHitReceiver>(go);
            var hitSo = new SerializedObject(hit);
            hitSo.FindProperty("playSfx").objectReferenceValue = b.PlaySfx;
            hitSo.ApplyModifiedPropertiesWithoutUndo();
            ReplaceListener(hit.EditorOnHit, mover.Respawn, hit);
        }

        private static SecretGate BuildSecretGate(K3GrayboxBuilder b, Transform parent, string name, Vector3 localPos, float height)
        {
            Transform tf = K3GrayboxBuilder.Child(parent, name, localPos, b.GroundLayer);
            var col = K3GrayboxBuilder.Ensure<BoxCollider2D>(tf.gameObject);
            col.size = new Vector2(1f, height); col.offset = Vector2.zero; col.isTrigger = false;
            Transform vis = b.VisualChild(tf, "Visual", new Vector2(1f, height), GateColor, "Ground", 1);
            vis.gameObject.layer = b.GroundLayer;

            var gate = K3GrayboxBuilder.Ensure<SecretGate>(tf.gameObject);
            var so = new SerializedObject(gate);
            so.FindProperty("blocker").objectReferenceValue = col;
            so.FindProperty("visual").objectReferenceValue = vis;
            so.FindProperty("openOffsetY").floatValue = height;
            so.FindProperty("openSeconds").floatValue = 0.8f;
            so.FindProperty("playSfx").objectReferenceValue = b.PlaySfx;
            so.FindProperty("startOpen").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();
            return gate;
        }

        private static void BuildPressurePlate(K3GrayboxBuilder b, Transform parent, string name, Vector3 localPos, SecretGate gate)
        {
            Transform tf = K3GrayboxBuilder.Child(parent, name, localPos, 0);
            var col = K3GrayboxBuilder.Ensure<BoxCollider2D>(tf.gameObject);
            col.isTrigger = true; col.size = new Vector2(2f, 0.6f); col.offset = new Vector2(0f, 0.25f);
            Transform vis = b.VisualChild(tf, "Visual", new Vector2(2f, 0.3f), PlateColor, "Ground", 1);
            vis.localPosition = new Vector3(0f, 0.1f, 0f);
            var plate = K3GrayboxBuilder.Ensure<PressurePlate>(tf.gameObject);
            var so = new SerializedObject(plate);
            so.FindProperty("blockOnly").boolValue = true; so.FindProperty("latch").boolValue = true;
            so.FindProperty("visual").objectReferenceValue = vis; so.FindProperty("pressDepth").floatValue = 0.12f;
            so.FindProperty("playSfx").objectReferenceValue = b.PlaySfx;
            so.ApplyModifiedPropertiesWithoutUndo();
            ReplaceListener(plate.EditorOnPressed, gate.Open, plate);
        }

        private static void ReplaceListener(UnityEvent evt, UnityAction action, Object target)
        {
            for (int i = evt.GetPersistentEventCount() - 1; i >= 0; i--) UnityEventTools.RemovePersistentListener(evt, i);
            UnityEventTools.AddPersistentListener(evt, action);
            EditorUtility.SetDirty(target);
        }

        private static void ConfigureBody(Rigidbody2D rb, float mass, float gravityScale)
        {
            rb.bodyType = RigidbodyType2D.Dynamic; rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate; rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.sleepMode = RigidbodySleepMode2D.NeverSleep; rb.mass = mass; rb.gravityScale = gravityScale;
        }
    }
}
