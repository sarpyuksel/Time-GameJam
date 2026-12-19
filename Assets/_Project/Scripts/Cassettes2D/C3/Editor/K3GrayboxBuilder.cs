using Jam.Core.Events;
using UnityEditor;
using UnityEngine;

namespace Jam.Cassettes2D.C3.Editor
{
    /// <summary>
    /// K3 oda iskeleti ortak yardımcıları (kök hiyerarşisi, katı bloklar, checkpoint, portal, sprite yardımcıları).
    /// </summary>
    internal sealed class K3GrayboxBuilder
    {
        public static readonly Color SharedColor = new(0.29f, 0.31f, 0.33f, 1f);
        public static readonly Color TempleSharedColor = new(0.18f, 0.16f, 0.20f, 1f);
        public static readonly Color AncientColor = new(0.788f, 0.635f, 0.294f, 1f);
        public static readonly Color RuinedColor = new(0.486f, 0.522f, 0.467f, 1f);
        public static readonly Color PortalColor = new(0.32f, 0.78f, 0.85f, 0.70f);
        public static readonly Color CheckpointColor = new(0.85f, 0.72f, 0.28f, 0.85f);

        public readonly Sprite SquareSprite, CircleSprite;
        public readonly Vector2 SquareSize, CircleSize;
        public readonly int GroundLayer, AncientLayer, RuinedLayer, PlayerLayer;
        public readonly BoolEventSO EraChanged;
        public readonly AudioCueEventSO PlaySfx;

        public K3GrayboxBuilder(Sprite square, Sprite circle, int groundLayer, int ancientLayer,
            int ruinedLayer, int playerLayer, BoolEventSO eraChanged, AudioCueEventSO playSfx)
        {
            SquareSprite = square;
            CircleSprite = circle != null ? circle : square;
            SquareSize = Measure(SquareSprite);
            CircleSize = Measure(CircleSprite);
            GroundLayer = groundLayer; AncientLayer = ancientLayer; RuinedLayer = ruinedLayer; PlayerLayer = playerLayer;
            EraChanged = eraChanged; PlaySfx = playSfx;
        }

        public struct RoomNodes { public Transform Room, Shared, Ancient, Ruined, Markers; public EraVariant Variant; }

        public RoomNodes CreateRoom(Transform root, int index, Vector3 origin,
            (string n, float cx, float cy, float w, float h)[] sharedSolids,
            (string n, float cx, float cy, float w, float h)[] ancientSolids,
            (string n, float cx, float cy, float w, float h)[] ruinedSolids, bool templePalette = false)
        {
            Transform room = Child(root, $"Room_{index}", origin);
            Transform shared = Child(room, "Shared", Vector3.zero, GroundLayer);
            Transform ancient = Child(room, "Ancient", Vector3.zero, AncientLayer);
            Transform ruined = Child(room, "Ruined", Vector3.zero, RuinedLayer);
            Transform markers = Child(room, "Markers", Vector3.zero);
            var variant = Ensure<EraVariant>(Child(room, $"EraVariant_R{index}", Vector3.zero).gameObject);

            var so = new SerializedObject(variant);
            so.FindProperty("ancientRoot").objectReferenceValue = ancient.gameObject;
            so.FindProperty("ruinedRoot").objectReferenceValue = ruined.gameObject;
            so.FindProperty("eraChanged").objectReferenceValue = EraChanged;
            so.FindProperty("startAncient").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();

            BuildSolids(shared, GroundLayer, templePalette ? TempleSharedColor : SharedColor, sharedSolids);
            BuildSolids(ancient, AncientLayer, AncientColor, ancientSolids);
            BuildSolids(ruined, RuinedLayer, RuinedColor, ruinedSolids);
            ancient.gameObject.SetActive(true); ruined.gameObject.SetActive(false);
            return new RoomNodes { Room = room, Shared = shared, Ancient = ancient, Ruined = ruined, Markers = markers, Variant = variant };
        }

        public void BuildSolids(Transform parent, int layer, Color color,
            (string n, float cx, float cy, float w, float h)[] items)
        {
            foreach (var (n, cx, cy, w, h) in items)
            {
                Transform tf = Child(parent, n, new Vector3(cx, cy, 0f), layer);
                tf.localScale = new Vector3(w / SquareSize.x, h / SquareSize.y, 1f);
                var sr = Ensure<SpriteRenderer>(tf.gameObject);
                sr.sprite = SquareSprite; sr.drawMode = SpriteDrawMode.Simple; sr.color = color;
                sr.sortingLayerName = "Ground"; sr.sortingOrder = 0;
                var col = Ensure<BoxCollider2D>(tf.gameObject);
                col.size = SquareSize; col.offset = Vector2.zero; col.isTrigger = false;
            }
        }

        public Transform BuildCheckpoint(Transform markers, string name, Vector3 localPos, bool showMarker)
        {
            Transform tf = Child(markers, name, localPos, 0);
            var col = Ensure<BoxCollider2D>(tf.gameObject);
            col.isTrigger = true; col.size = new Vector2(1.5f, 2.5f); col.offset = new Vector2(0f, 0.5f);
            SpriteRenderer ind = null;
            if (showMarker)
            {
                Transform vis = VisualChild(tf, "Flag", new Vector2(0.45f, 1.4f), CheckpointColor, "Props", 2);
                vis.localPosition = new Vector3(0f, 0.2f, 0f);
                ind = vis.GetComponent<SpriteRenderer>();
            }
            var so = new SerializedObject(Ensure<C3DebugCheckpoint>(tf.gameObject));
            so.FindProperty("indicator").objectReferenceValue = ind;
            so.FindProperty("playSfx").objectReferenceValue = PlaySfx;
            so.ApplyModifiedPropertiesWithoutUndo();
            return tf;
        }

        public Transform BuildPortal(Transform markers, string name, Vector3 localPos, Transform destination, Vector2 size, bool showVisual)
        {
            Transform tf = Child(markers, name, localPos, 0);
            var col = Ensure<BoxCollider2D>(tf.gameObject);
            col.isTrigger = true; col.size = size; col.offset = Vector2.zero;
            if (showVisual) VisualChild(tf, "PortalVisual", size, PortalColor, "Props", 1);
            var so = new SerializedObject(Ensure<C3RoomPortal>(tf.gameObject));
            so.FindProperty("destination").objectReferenceValue = destination;
            so.FindProperty("playSfx").objectReferenceValue = PlaySfx;
            so.ApplyModifiedPropertiesWithoutUndo();
            return tf;
        }

        public Transform VisualChild(Transform parent, string name, Vector2 size, Color color, string sortingLayer, int order, bool circle = false)
        {
            Transform tf = Child(parent, name, Vector3.zero);
            Vector2 unit = circle ? CircleSize : SquareSize;
            tf.localScale = new Vector3(size.x / unit.x, size.y / unit.y, 1f);
            var sr = Ensure<SpriteRenderer>(tf.gameObject);
            sr.sprite = circle ? CircleSprite : SquareSprite;
            sr.drawMode = SpriteDrawMode.Simple; sr.color = color;
            sr.sortingLayerName = sortingLayer; sr.sortingOrder = order;
            return tf;
        }

        public static Transform Child(Transform parent, string name, Vector3 localPos, int layer = -1)
        {
            Transform tf = parent.Find(name);
            if (tf == null) { tf = new GameObject(name).transform; tf.SetParent(parent, false); }
            tf.localPosition = localPos; tf.localRotation = Quaternion.identity; tf.localScale = Vector3.one;
            if (layer >= 0) tf.gameObject.layer = layer;
            return tf;
        }

        public static void ClearChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--) Object.DestroyImmediate(parent.GetChild(i).gameObject);
        }

        public static T Ensure<T>(GameObject go) where T : Component =>
            go.TryGetComponent(out T existing) ? existing : go.AddComponent<T>();

        private static Vector2 Measure(Sprite s)
        {
            Vector2 b = s != null ? (Vector2)s.bounds.size : Vector2.one;
            return new Vector2(b.x > 0.0001f ? b.x : 1f, b.y > 0.0001f ? b.y : 1f);
        }
    }
}
