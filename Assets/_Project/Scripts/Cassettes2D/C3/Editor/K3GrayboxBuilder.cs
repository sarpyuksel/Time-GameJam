using System.Collections.Generic;
using Jam.Core.Events;
using UnityEditor;
using UnityEngine;

namespace Jam.Cassettes2D.C3.Editor
{
    /// <summary>K3 Oda 1-3 graybox katılarını, kök hiyerarşisini ve EraVariant bağlantılarını kurar (idempotent).</summary>
    internal sealed class K3GrayboxBuilder
    {
        private static readonly Color SharedColor = new Color(0.29f, 0.31f, 0.33f, 1f);
        private static readonly Color AncientColor = new Color(0.788f, 0.635f, 0.294f, 1f); // #C9A24B
        private static readonly Color RuinedColor = new Color(0.486f, 0.522f, 0.467f, 1f);  // #7C8577
        private static readonly Color AltarColor = new Color(0.95f, 0.79f, 0.30f, 1f);

        private readonly Sprite sprite;
        private readonly Vector2 spriteSize;
        private readonly int groundLayer, ancientLayer, ruinedLayer;
        private readonly BoolEventSO eraChanged;
        private readonly AudioCueEventSO playSfx;

        public K3GrayboxBuilder(Sprite sprite, int groundLayer, int ancientLayer, int ruinedLayer,
            BoolEventSO eraChanged, AudioCueEventSO playSfx)
        {
            this.sprite = sprite;
            Vector2 b = sprite != null ? (Vector2)sprite.bounds.size : Vector2.one;
            spriteSize = new Vector2(b.x > 0.0001f ? b.x : 1f, b.y > 0.0001f ? b.y : 1f);
            this.groundLayer = groundLayer; this.ancientLayer = ancientLayer; this.ruinedLayer = ruinedLayer;
            this.eraChanged = eraChanged; this.playSfx = playSfx;
        }

        public (EraVariant variant, Transform checkpoint, Transform exit) BuildRoom1(Transform root)
        {
            Transform room = Child(root, "Room_1", Vector3.zero);
            var (shared, ancient, ruined, markers, variant) = CreateRoomSkeleton(room, 1);
            BuildLayerSolids(shared, groundLayer, SharedColor, K3RoomLayouts.Room1Shared);
            BuildLayerSolids(ancient, ancientLayer, AncientColor, K3RoomLayouts.Room1Ancient);
            BuildLayerSolids(ruined, ruinedLayer, RuinedColor, K3RoomLayouts.Room1Ruined);

            Transform cp = Child(markers, "Checkpoint_R1", new Vector3(2f, 0.8f, 0f));
            Transform exit = Child(markers, "Exit_R1", new Vector3(58.5f, 1.25f, 0f));
            return (variant, cp, exit);
        }

        public (EraVariant variant, Transform checkpoint, Transform exit) BuildRoom2(Transform root)
        {
            Transform room = Child(root, "Room_2", new Vector3(70f, 0f, 0f));
            var (shared, ancient, ruined, markers, variant) = CreateRoomSkeleton(room, 2);
            BuildLayerSolids(shared, groundLayer, SharedColor, K3RoomLayouts.Room2Shared,
                "PushableBlock", "SecretGate", "PressurePlate");
            BuildLayerSolids(ancient, ancientLayer, AncientColor, K3RoomLayouts.Room2Ancient);
            BuildLayerSolids(ruined, ruinedLayer, RuinedColor, K3RoomLayouts.Room2Ruined);

            K3PuzzleBuilder.BuildRoom2Puzzle(this, shared, groundLayer, playSfx);
            Transform cp = Child(markers, "Checkpoint_R2", new Vector3(2f, 8.8f, 0f));
            Transform exit = Child(markers, "Exit_R2", new Vector3(58.5f, 9.25f, 0f));
            return (variant, cp, exit);
        }

        public (EraVariant variant, Transform checkpoint, Transform exit, Transform pitRecovery) BuildRoom3(Transform root)
        {
            Transform room = Child(root, "Room_3", new Vector3(140f, 0f, 0f));
            var (shared, ancient, ruined, markers, variant) = CreateRoomSkeleton(room, 3);
            BuildLayerSolids(shared, groundLayer, SharedColor, K3RoomLayouts.Room3Shared);
            BuildLayerSolids(ancient, ancientLayer, AncientColor, K3RoomLayouts.Room3Ancient);
            BuildLayerSolids(ruined, ruinedLayer, RuinedColor, K3RoomLayouts.Room3Ruined);

            Transform statues = Child(room, "StatueSlots", Vector3.zero);
            Child(statues, "StatueSlot_1", new Vector3(18f, 0f, 0f));
            Child(statues, "StatueSlot_2", new Vector3(59f, 0f, 0f));
            Transform crumbling = Child(room, "CrumblingSlots", Vector3.zero);
            Child(crumbling, "CrumblingSlot_1", new Vector3(28f, 0f, 0f));
            Child(crumbling, "CrumblingSlot_2", new Vector3(69f, 0f, 0f));
            VisualChild(Child(room, "Altar", new Vector3(84f, 1f, 0f)), "Marker", new Vector2(2f, 2f), AltarColor, "Ground", 1);

            Transform cp = Child(markers, "Checkpoint_R3", new Vector3(2f, 0.8f, 0f));
            Transform exit = Child(markers, "Exit_R3", new Vector3(88.5f, 1.25f, 0f));
            Transform pit = Child(markers, "PitRecovery_R3", new Vector3(45f, -4.5f, 0f));
            return (variant, cp, exit, pit);
        }

        private (Transform, Transform, Transform, Transform, EraVariant) CreateRoomSkeleton(Transform room, int index)
        {
            Transform shared = Child(room, "Shared", Vector3.zero, groundLayer);
            Transform ancient = Child(room, "Ancient", Vector3.zero, ancientLayer);
            Transform ruined = Child(room, "Ruined", Vector3.zero, ruinedLayer);
            Transform markers = Child(room, "Markers", Vector3.zero);
            var variant = Ensure<EraVariant>(Child(room, $"EraVariant_R{index}", Vector3.zero).gameObject);

            var so = new SerializedObject(variant);
            so.FindProperty("ancientRoot").objectReferenceValue = ancient.gameObject;
            so.FindProperty("ruinedRoot").objectReferenceValue = ruined.gameObject;
            so.FindProperty("eraChanged").objectReferenceValue = eraChanged;
            so.FindProperty("startAncient").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();

            ancient.gameObject.SetActive(true);
            ruined.gameObject.SetActive(false);
            return (shared, ancient, ruined, markers, variant);
        }

        private void BuildLayerSolids(Transform parent, int layer, Color color,
            (string n, float cx, float cy, float w, float h)[] items, params string[] extraKeep)
        {
            var keep = new HashSet<string>(extraKeep);
            foreach (var (n, cx, cy, w, h) in items)
            {
                keep.Add(n);
                Transform tf = Child(parent, n, new Vector3(cx, cy, 0f), layer);
                tf.localScale = new Vector3(w / spriteSize.x, h / spriteSize.y, 1f);
                var sr = Ensure<SpriteRenderer>(tf.gameObject);
                sr.sprite = sprite; sr.drawMode = SpriteDrawMode.Simple; sr.color = color;
                sr.sortingLayerName = "Ground"; sr.sortingOrder = 0;
                var col = Ensure<BoxCollider2D>(tf.gameObject);
                col.size = spriteSize; col.offset = Vector2.zero; col.isTrigger = false;
            }
            for (int i = parent.childCount - 1; i >= 0; i--)
                if (!keep.Contains(parent.GetChild(i).name)) Object.DestroyImmediate(parent.GetChild(i).gameObject);
        }

        public Transform VisualChild(Transform parent, string name, Vector2 size, Color color, string sortingLayer, int order)
        {
            Transform tf = Child(parent, name, Vector3.zero);
            tf.localScale = new Vector3(size.x / spriteSize.x, size.y / spriteSize.y, 1f);
            var sr = Ensure<SpriteRenderer>(tf.gameObject);
            sr.sprite = sprite; sr.drawMode = SpriteDrawMode.Simple; sr.color = color;
            sr.sortingLayerName = sortingLayer; sr.sortingOrder = order;
            return tf;
        }

        public static Transform Child(Transform parent, string name, Vector3 localPos, int layer = -1)
        {
            Transform tf = parent.Find(name);
            if (tf == null) { tf = new GameObject(name).transform; tf.SetParent(parent, false); }
            tf.localPosition = localPos; tf.localRotation = Quaternion.identity;
            if (layer >= 0) tf.gameObject.layer = layer;
            return tf;
        }

        public static T Ensure<T>(GameObject go) where T : Component =>
            go.TryGetComponent(out T existing) ? existing : go.AddComponent<T>();
    }
}
