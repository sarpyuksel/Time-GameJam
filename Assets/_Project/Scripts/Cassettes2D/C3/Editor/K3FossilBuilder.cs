using UnityEditor;
using UnityEngine;

namespace Jam.Cassettes2D.C3.Editor
{
    /// <summary>
    /// K3 kazılabilir duvarları, gizli fosil nesnelerini ve parçacık efektlerini kurar.
    /// </summary>
    internal static class K3FossilBuilder
    {
        public static readonly Vector2[] FossilShapes = { new(0.85f, 0.85f), new(0.55f, 0.95f), new(0.95f, 0.60f), new(0.85f, 0.55f) };
        public static readonly bool[] FossilCircles = { true, false, true, false };
        public static readonly Color[] FossilColors =
        {
            new(0.95f, 0.80f, 0.30f, 1f), new(0.94f, 0.90f, 0.78f, 1f),
            new(0.55f, 0.85f, 0.45f, 1f), new(0.90f, 0.50f, 0.38f, 1f)
        };

        private static readonly Color DigWallColor = new(0.56f, 0.42f, 0.27f, 1f);
        private static readonly Color GlintColor = new(0.98f, 0.76f, 0.22f, 1f);

        public static void BuildDigWalls(K3GrayboxBuilder b, K3GrayboxBuilder.RoomNodes r,
            FossilTracker tracker, FossilBarHud hud,
            (float cx, float cy, float w, float h, bool ruinedOnly, int secretIdx)[] specs)
        {
            for (int i = 0; i < specs.Length; i++)
            {
                var s = specs[i];
                Transform wallParent = s.ruinedOnly ? r.Ruined : r.Shared;
                int wallLayer = s.ruinedOnly ? b.RuinedLayer : b.GroundLayer;
                Transform tf = K3GrayboxBuilder.Child(wallParent, $"DigWall_{i + 1}", new Vector3(s.cx, s.cy, 0f), wallLayer);
                var col = K3GrayboxBuilder.Ensure<BoxCollider2D>(tf.gameObject);
                col.size = new Vector2(s.w, s.h); col.offset = Vector2.zero; col.isTrigger = false;

                Transform vis = b.VisualChild(tf, "Visual", new Vector2(s.w, s.h), DigWallColor, "Ground", 1);
                vis.gameObject.layer = wallLayer;
                ParticleSystem debris = CreateBurst(tf, "Debris", DigWallColor, 0.16f, 10);
                ParticleSystem glint = s.secretIdx >= 0 ? CreateBurst(tf, "Glint", GlintColor, 0.10f, 5) : null;
                FossilPickup pickup = s.secretIdx >= 0
                    ? BuildPickup(b, r.Shared, new Vector3(s.cx, s.cy, 0f), s.secretIdx, tracker, hud)
                    : null;

                var wall = K3GrayboxBuilder.Ensure<DiggableWall>(tf.gameObject);
                var so = new SerializedObject(wall);
                so.FindProperty("eraChanged").objectReferenceValue = b.EraChanged;
                so.FindProperty("eraSource").objectReferenceValue = r.Variant;
                so.FindProperty("startAncient").boolValue = !s.ruinedOnly;
                so.FindProperty("hitsAncient").intValue = 3;
                so.FindProperty("hitsRuined").intValue = 1;
                so.FindProperty("body").objectReferenceValue = col;
                so.FindProperty("visual").objectReferenceValue = vis;
                so.FindProperty("visualRenderer").objectReferenceValue = vis.GetComponent<SpriteRenderer>();
                so.FindProperty("hiddenFossil").objectReferenceValue = pickup;
                so.FindProperty("playSfx").objectReferenceValue = b.PlaySfx;
                so.FindProperty("debris").objectReferenceValue = debris;
                so.FindProperty("fossilGlint").objectReferenceValue = glint;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static FossilPickup BuildPickup(K3GrayboxBuilder b, Transform parent, Vector3 pos,
            int idx, FossilTracker tracker, FossilBarHud hud)
        {
            Transform tf = K3GrayboxBuilder.Child(parent, $"Fossil_{idx}", pos, 0);
            var col = K3GrayboxBuilder.Ensure<BoxCollider2D>(tf.gameObject);
            col.isTrigger = true; col.size = new Vector2(1.2f, 1.2f);
            Transform vis = b.VisualChild(tf, "Sprite", FossilShapes[idx], FossilColors[idx], "Props", 4, FossilCircles[idx]);

            var pickup = K3GrayboxBuilder.Ensure<FossilPickup>(tf.gameObject);
            var so = new SerializedObject(pickup);
            so.FindProperty("fossilIndex").intValue = idx;
            so.FindProperty("tracker").objectReferenceValue = tracker;
            so.FindProperty("hud").objectReferenceValue = hud;
            so.FindProperty("liftTarget").objectReferenceValue = vis;
            so.FindProperty("playSfx").objectReferenceValue = b.PlaySfx;
            so.FindProperty("sprite").objectReferenceValue = vis.GetComponent<SpriteRenderer>();
            so.FindProperty("triggerCollider").objectReferenceValue = col;
            so.ApplyModifiedPropertiesWithoutUndo();
            return pickup;
        }

        private static ParticleSystem CreateBurst(Transform parent, string name, Color color, float size, int count)
        {
            Transform tf = K3GrayboxBuilder.Child(parent, name, Vector3.zero);
            var ps = K3GrayboxBuilder.Ensure<ParticleSystem>(tf.gameObject);
            var main = ps.main;
            main.playOnAwake = false; main.loop = false; main.duration = 0.4f;
            main.startLifetime = 0.35f; main.startSpeed = 2.5f; main.startSize = size; main.startColor = color;
            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Circle; shape.radius = 0.35f;
            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            if (renderer != null) { renderer.sortingLayerName = "FX"; renderer.sortingOrder = 2; }
            return ps;
        }
    }
}
