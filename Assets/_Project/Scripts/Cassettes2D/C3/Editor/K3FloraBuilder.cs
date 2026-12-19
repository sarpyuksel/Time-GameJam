using UnityEditor;
using UnityEngine;

namespace Jam.Cassettes2D.C3.Editor
{
    /// <summary>
    /// Safari bitki örtüsü ve tapınak içi dekor parçalarını üretir
    /// (Tree_*, Bush_*, Rock_*, Thorn_*, Grass_*, BranchPlatform, meşale).
    /// </summary>
    internal static class K3FloraBuilder
    {
        private static readonly Color TrunkAncient = new(0.45f, 0.30f, 0.16f, 1f);
        private static readonly Color TrunkRuined = new(0.46f, 0.44f, 0.40f, 1f);
        private static readonly Color CanopyAncient = new(0.32f, 0.56f, 0.24f, 1f);
        private static readonly Color BushAncient = new(0.28f, 0.52f, 0.22f, 1f);
        private static readonly Color BushRuined = new(0.55f, 0.52f, 0.42f, 1f);
        private static readonly Color GrassAncient = new(0.68f, 0.72f, 0.26f, 1f);
        private static readonly Color GrassRuined = new(0.62f, 0.58f, 0.46f, 1f);
        private static readonly Color ThornColor = new(0.36f, 0.16f, 0.34f, 1f);
        private static readonly Color RockColor = new(0.48f, 0.43f, 0.36f, 1f);
        private static readonly Color TorchFlameColor = new(1f, 0.62f, 0.18f, 1f);
        private static readonly Color TempleWallBg = new(0.11f, 0.09f, 0.13f, 1f);

        public static void BuildAcaciaTree(K3GrayboxBuilder b, K3GrayboxBuilder.RoomNodes r,
            string id, float x, float baseY, float height, float canopyWidth, bool withBranch)
        {
            Transform aRoot = K3GrayboxBuilder.Child(r.Ancient, $"Tree_Acacia_{id}", new Vector3(x, baseY, 0f));
            b.VisualChild(aRoot, "Trunk", new Vector2(0.7f, height), TrunkAncient, "Props", -2)
                .localPosition = new Vector3(0f, height * 0.5f, 0f);
            b.VisualChild(aRoot, "Canopy", new Vector2(canopyWidth, 1.4f), CanopyAncient, "Props", -1, true)
                .localPosition = new Vector3(0f, height, 0f);
            if (withBranch)
                BuildBranch(b, aRoot, "Branch", new Vector3(0f, height - 0.1f, 0f), canopyWidth * 0.85f);

            Transform rRoot = K3GrayboxBuilder.Child(r.Ruined, $"Tree_Dead_{id}", new Vector3(x, baseY, 0f));
            b.VisualChild(rRoot, "DeadTrunk", new Vector2(0.65f, height * 0.85f), TrunkRuined, "Props", -2)
                .localPosition = new Vector3(0f, height * 0.425f, 0f);
        }

        public static void BuildBranch(K3GrayboxBuilder b, Transform parent, string name, Vector3 localPos, float width)
        {
            Transform tf = K3GrayboxBuilder.Child(parent, name, localPos, b.GroundLayer);
            var col = K3GrayboxBuilder.Ensure<BoxCollider2D>(tf.gameObject);
            col.size = new Vector2(width, 0.35f); col.usedByEffector = true;
            var eff = K3GrayboxBuilder.Ensure<PlatformEffector2D>(tf.gameObject);
            eff.useOneWay = true; eff.surfaceArc = 160f; eff.useColliderMask = false;
            K3GrayboxBuilder.Ensure<BranchPlatform>(tf.gameObject);
            b.VisualChild(tf, "BranchVisual", new Vector2(width, 0.32f), TrunkAncient, "Ground", 1);
        }

        public static void BuildBaobab(K3GrayboxBuilder b, K3GrayboxBuilder.RoomNodes r, string id, float x, float baseY)
        {
            Transform a = K3GrayboxBuilder.Child(r.Ancient, $"Tree_Baobab_{id}", new Vector3(x, baseY, 0f));
            b.VisualChild(a, "Trunk", new Vector2(3.6f, 6.5f), TrunkAncient * 0.85f, "Background", 2)
                .localPosition = new Vector3(0f, 3.25f, 0f);
            b.VisualChild(a, "Crown", new Vector2(5.5f, 2.2f), CanopyAncient * 0.85f, "Background", 3, true)
                .localPosition = new Vector3(0f, 6.8f, 0f);

            Transform d = K3GrayboxBuilder.Child(r.Ruined, $"Tree_BaobabDry_{id}", new Vector3(x, baseY, 0f));
            b.VisualChild(d, "Trunk", new Vector2(3.4f, 6.2f), TrunkRuined * 0.85f, "Background", 2)
                .localPosition = new Vector3(0f, 3.1f, 0f);
        }

        public static void BuildBushPair(K3GrayboxBuilder b, K3GrayboxBuilder.RoomNodes r,
            string id, float x, float baseY, bool foregroundFade)
        {
            BuildBush(b, r.Ancient, $"Bush_{id}", x, baseY, BushAncient, foregroundFade);
            BuildBush(b, r.Ruined, $"Bush_Dry_{id}", x, baseY, BushRuined, foregroundFade);
        }

        public static void BuildGrassPair(K3GrayboxBuilder b, K3GrayboxBuilder.RoomNodes r, string id, float x, float baseY)
        {
            BuildGrass(b, r.Ancient, $"Grass_{id}", x, baseY, GrassAncient);
            BuildGrass(b, r.Ruined, $"Grass_Dry_{id}", x, baseY, GrassRuined);
        }

        public static void BuildRock(K3GrayboxBuilder b, Transform parent, string id, float x, float baseY, Vector2 size, bool solid)
        {
            int layer = solid ? b.GroundLayer : 0;
            Transform tf = K3GrayboxBuilder.Child(parent, $"Rock_{id}", new Vector3(x, baseY + size.y * 0.5f, 0f), layer);
            b.VisualChild(tf, "Visual", size, RockColor, solid ? "Ground" : "Props", 1, true);
            if (!solid) return;
            var col = K3GrayboxBuilder.Ensure<BoxCollider2D>(tf.gameObject);
            col.size = new Vector2(size.x * 0.85f, size.y * 0.85f); col.isTrigger = false;
        }

        public static void BuildThornPair(K3GrayboxBuilder b, K3GrayboxBuilder.RoomNodes r,
            string id, float cx, float cy, float w, float h)
        {
            Transform a = K3GrayboxBuilder.Child(r.Ancient, $"Thorn_{id}", new Vector3(cx, cy, 0f), 0);
            var col = K3GrayboxBuilder.Ensure<BoxCollider2D>(a.gameObject);
            col.isTrigger = true; col.size = new Vector2(w, h);
            K3GrayboxBuilder.Ensure<ThornHazard>(a.gameObject);
            b.VisualChild(a, "ThornBody", new Vector2(w, h), ThornColor, "Props", 3, true);

            Transform d = K3GrayboxBuilder.Child(r.Ruined, $"DryBush_{id}", new Vector3(cx, cy - 0.1f, 0f), 0);
            b.VisualChild(d, "DryVisual", new Vector2(w, h * 0.7f), BushRuined, "Props", 1, true);
        }

        public static void BuildTempleBackdropAndTorches(K3GrayboxBuilder b, Transform shared, float[] torchXs, float torchY)
        {
            Transform bg = b.VisualChild(shared, "TempleBackdrop", new Vector2(114f, 34f), TempleWallBg, "Background", 5);
            bg.localPosition = new Vector3(55f, 12f, 0f);
            for (int i = 0; i < torchXs.Length; i++)
            {
                Transform t = K3GrayboxBuilder.Child(shared, $"Torch_{i + 1}", new Vector3(torchXs[i], torchY, 0f));
                b.VisualChild(t, "Stick", new Vector2(0.25f, 1.1f), TrunkAncient, "Props", 1);
                Transform flame = b.VisualChild(t, "Flame", new Vector2(0.55f, 0.75f), TorchFlameColor, "Props", 2, true);
                flame.localPosition = new Vector3(0f, 0.75f, 0f);
                var sway = K3GrayboxBuilder.Ensure<FoliageSway>(flame.gameObject);
                var so = new SerializedObject(sway);
                so.FindProperty("swayAngle").floatValue = 6f;
                so.FindProperty("duration").floatValue = 0.45f;
                so.FindProperty("scalePulse").floatValue = 0.18f;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void BuildBush(K3GrayboxBuilder b, Transform parent, string name, float x, float baseY, Color c, bool fade)
        {
            Transform tf = K3GrayboxBuilder.Child(parent, name, new Vector3(x, baseY + 0.55f, 0f));
            string sort = fade ? "Foreground" : "Props";
            Transform vis = b.VisualChild(tf, "Visual", new Vector2(1.8f, 1.1f), c, sort, fade ? 2 : -1, true);
            K3GrayboxBuilder.Ensure<FoliageSway>(vis.gameObject);
            if (!fade) return;
            var col = K3GrayboxBuilder.Ensure<BoxCollider2D>(tf.gameObject);
            col.isTrigger = true; col.size = new Vector2(1.8f, 1.1f);
            var ff = K3GrayboxBuilder.Ensure<FoliageFade>(tf.gameObject);
            var so = new SerializedObject(ff);
            SerializedProperty arr = so.FindProperty("targets");
            arr.arraySize = 1; arr.GetArrayElementAtIndex(0).objectReferenceValue = vis.GetComponent<SpriteRenderer>();
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void BuildGrass(K3GrayboxBuilder b, Transform parent, string name, float x, float baseY, Color c)
        {
            Transform tf = K3GrayboxBuilder.Child(parent, name, new Vector3(x, baseY + 0.45f, 0f));
            b.VisualChild(tf, "Blade", new Vector2(0.6f, 0.9f), c, "Props", 0);
            K3GrayboxBuilder.Ensure<FoliageSway>(tf.gameObject);
        }
    }
}
