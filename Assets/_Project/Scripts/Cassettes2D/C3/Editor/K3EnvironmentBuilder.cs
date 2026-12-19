using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Jam.Cassettes2D.C3.Editor
{
    /// <summary>
    /// 4 odanın safari/tapınak bitki örtüsünü, 3 katman parallax'ı ve EraAmbience'ı kurar.
    /// </summary>
    internal static class K3EnvironmentBuilder
    {
        public static void DecorateRoom1(K3GrayboxBuilder b, K3GrayboxBuilder.RoomNodes r)
        {
            K3FloraBuilder.BuildBaobab(b, r, "R1_1", 12f, 0f); K3FloraBuilder.BuildBaobab(b, r, "R1_2", 90f, 0f);
            K3FloraBuilder.BuildAcaciaTree(b, r, "R1_1", 16f, 0f, 3.6f, 4.5f, true);
            K3FloraBuilder.BuildAcaciaTree(b, r, "R1_2", 61f, 0f, 2.4f, 5.6f, true);
            K3FloraBuilder.BuildAcaciaTree(b, r, "R1_3", 79.5f, 0f, 2.2f, 3.8f, true);
            K3FloraBuilder.BuildThornPair(b, r, "R1_1", 61f, 0.6f, 4f, 1.2f);
            K3FloraBuilder.BuildRock(b, r.Shared, "R1_Large1", 31f, 0f, new(2.6f, 1.4f), true);
            K3FloraBuilder.BuildRock(b, r.Shared, "R1_Med1", 49f, 0f, new(1.8f, 1f), false);
            K3FloraBuilder.BuildRock(b, r.Shared, "R1_Small1", 94f, 0f, new(1f, 0.7f), false);
            K3FloraBuilder.BuildBushPair(b, r, "R1_F1", 8f, 0f, true); K3FloraBuilder.BuildBushPair(b, r, "R1_B1", 28f, 0f, false);
            K3FloraBuilder.BuildBushPair(b, r, "R1_F2", 55f, 0f, true);
            K3FloraBuilder.BuildGrassPair(b, r, "R1_1", 5f, 0f); K3FloraBuilder.BuildGrassPair(b, r, "R1_2", 47f, 0f);
            K3FloraBuilder.BuildGrassPair(b, r, "R1_3", 103f, 0f);
        }

        public static void DecorateRoom2(K3GrayboxBuilder b, K3GrayboxBuilder.RoomNodes r)
        {
            K3FloraBuilder.BuildBaobab(b, r, "R2_1", 30f, 10f);
            K3FloraBuilder.BuildBranch(b, r.Shared, "Tree_Branch_L1", new(5f, 2.4f, 0f), 6f);
            K3FloraBuilder.BuildBranch(b, r.Shared, "Tree_Branch_L2", new(7f, 4.8f, 0f), 6f);
            K3FloraBuilder.BuildBranch(b, r.Shared, "Tree_Branch_L3", new(5f, 7.2f, 0f), 6f);
            K3FloraBuilder.BuildBranch(b, r.Shared, "Tree_Branch_L4", new(8.5f, 9.8f, 0f), 5f);
            K3FloraBuilder.BuildAcaciaTree(b, r, "R2_Climb1", 11f, 10f, 2.5f, 5.2f, true);
            K3FloraBuilder.BuildBranch(b, r.Shared, "Tree_Branch_Climb2", new(11f, 15.2f, 0f), 5.2f);
            K3FloraBuilder.BuildBranch(b, r.Shared, "Tree_Branch_Climb3", new(11f, 17.8f, 0f), 6f);
            K3FloraBuilder.BuildBranch(b, r.Shared, "Tree_Branch_R1", new(75f, 2.4f, 0f), 5.5f);
            K3FloraBuilder.BuildBranch(b, r.Shared, "Tree_Branch_R2", new(75f, 4.8f, 0f), 5.5f);
            K3FloraBuilder.BuildBranch(b, r.Shared, "Tree_Branch_R3", new(75f, 7.2f, 0f), 5.5f);
            K3FloraBuilder.BuildBranch(b, r.Shared, "Tree_Branch_Hatch", new(75f, 9.8f, 0f), 6f);
            K3FloraBuilder.BuildBranch(b, r.Shared, "Tree_Branch_Bypass1", new(63.5f, 12f, 0f), 4f);
            K3FloraBuilder.BuildBranch(b, r.Shared, "Tree_Branch_Bypass2", new(65.5f, 13.5f, 0f), 4f);
            K3FloraBuilder.BuildAcaciaTree(b, r, "R2_2", 83f, 10f, 3.6f, 4.5f, true);
            K3FloraBuilder.BuildThornPair(b, r, "R2_1", 31f, 0.6f, 3.5f, 1.2f);
            K3FloraBuilder.BuildRock(b, r.Shared, "R2_Large1", 28f, 10f, new(2.4f, 1.3f), true);
            K3FloraBuilder.BuildRock(b, r.Shared, "R2_Med1", 52f, 0f, new(1.8f, 1f), false);
            K3FloraBuilder.BuildBushPair(b, r, "R2_F1", 5f, 18f, true);
            K3FloraBuilder.BuildGrassPair(b, r, "R2_1", 36f, 0f); K3FloraBuilder.BuildGrassPair(b, r, "R2_2", 86f, 10f);
        }

        public static void DecorateRoom3(K3GrayboxBuilder b, K3GrayboxBuilder.RoomNodes r)
        {
            K3FloraBuilder.BuildBaobab(b, r, "R3_1", 50f, 0f);
            K3FloraBuilder.BuildAcaciaTree(b, r, "R3_1", 18f, 0f, 2.6f, 4.5f, true);
            K3FloraBuilder.BuildAcaciaTree(b, r, "R3_2", 42f, 0f, 2.3f, 4.2f, true);
            K3FloraBuilder.BuildAcaciaTree(b, r, "R3_3", 95f, 0f, 2.3f, 4.2f, true);
            K3FloraBuilder.BuildThornPair(b, r, "R3_1", 14f, 0.6f, 4f, 1.2f);
            K3FloraBuilder.BuildThornPair(b, r, "R3_2", 39f, 0.6f, 3.5f, 1.2f);
            K3FloraBuilder.BuildThornPair(b, r, "R3_3", 54f, 0.6f, 4f, 1.2f);
            K3FloraBuilder.BuildThornPair(b, r, "R3_4", 75f, 0.6f, 3.5f, 1.2f);
            K3FloraBuilder.BuildThornPair(b, r, "R3_5", 108f, 0.6f, 4f, 1.2f);
            Transform pit = K3GrayboxBuilder.Child(r.Shared, "Thorn_PitHazard", new(60f, -4.5f, 0f), 0);
            var pitCol = K3GrayboxBuilder.Ensure<BoxCollider2D>(pit.gameObject);
            pitCol.isTrigger = true; pitCol.size = new(118f, 1.2f);
            K3GrayboxBuilder.Ensure<ThornHazard>(pit.gameObject);

            K3FloraBuilder.BuildRock(b, r.Shared, "R3_Large1", 58f, 0f, new(2.4f, 1.8f), true);
            K3FloraBuilder.BuildRock(b, r.Ruined, "R3_BonesPile1", 87.5f, 0f, new(3.2f, 1.1f), false);
            K3FloraBuilder.BuildRock(b, r.Ruined, "R3_BonesPile2", 113f, 0f, new(3.2f, 1.1f), false);
            K3FloraBuilder.BuildBushPair(b, r, "R3_F1", 6f, 0f, true); K3FloraBuilder.BuildBushPair(b, r, "R3_F2", 104f, 0f, true);
            K3FloraBuilder.BuildGrassPair(b, r, "R3_1", 45f, 0f); K3FloraBuilder.BuildGrassPair(b, r, "R3_2", 114f, 0f);
        }

        public static void DecorateRoom4(K3GrayboxBuilder b, K3GrayboxBuilder.RoomNodes r)
        {
            K3FloraBuilder.BuildTempleBackdropAndTorches(b, r.Shared, new[] { 10f, 38f, 54f, 76f, 92f, 104f }, 3.2f);
            K3FloraBuilder.BuildThornPair(b, r, "R4_Pit", 26f, -3.4f, 18f, 1.2f);
            K3FloraBuilder.BuildRock(b, r.Shared, "R4_Pillar1", 48f, 0f, new(1.6f, 1.2f), false);
            K3FloraBuilder.BuildRock(b, r.Shared, "R4_Pillar2", 94f, 0f, new(1.4f, 1f), false);
        }

        public static void BuildParallaxAndAmbience(Transform root, K3GrayboxBuilder b, Camera cam, EraVariant eraSource)
        {
            Transform pRoot = K3GrayboxBuilder.Child(root, "Parallax", Vector3.zero);
            var sprites = new List<SpriteRenderer>();
            var ancientCols = new List<Color>();
            var ruinedCols = new List<Color>();

            Transform far = CreateParallaxLayer(pRoot, "Parallax_Far", cam.transform, 0.92f, 0.15f);
            AddBackdrop(b, far, "Sun", new(12f, 10f, 0f), new(5.5f, 5.5f), -5, true,
                new(0.98f, 0.84f, 0.36f, 1f), new(0.75f, 0.76f, 0.74f, 0.8f), sprites, ancientCols, ruinedCols);
            for (int i = -1; i < 6; i++)
                AddBackdrop(b, far, $"Mesa_{i + 1}", new(i * 22f, 1.5f, 0f), new(18f, 7.5f), -4, false,
                    new(0.72f, 0.50f, 0.28f, 1f), new(0.38f, 0.40f, 0.39f, 1f), sprites, ancientCols, ruinedCols);

            Transform mid = CreateParallaxLayer(pRoot, "Parallax_Mid", cam.transform, 0.76f, 0.10f);
            for (int i = -1; i < 12; i++)
                AddBackdrop(b, mid, $"AcaciaSil_{i + 1}", new(i * 14f, 2f, 0f), new(6f, 3.2f), -3, true,
                    new(0.42f, 0.44f, 0.24f, 0.85f), new(0.34f, 0.36f, 0.35f, 0.8f), sprites, ancientCols, ruinedCols);

            Transform near = CreateParallaxLayer(pRoot, "Parallax_Near", cam.transform, 0.58f, 0.05f);
            for (int i = -1; i < 18; i++)
                AddBackdrop(b, near, $"GrassStrip_{i + 1}", new(i * 12f, -1.5f, 0f), new(12.5f, 2.2f), -2, false,
                    new(0.50f, 0.56f, 0.22f, 0.9f), new(0.42f, 0.43f, 0.38f, 0.85f), sprites, ancientCols, ruinedCols);

            var amb = K3GrayboxBuilder.Ensure<EraAmbience>(pRoot.gameObject);
            var so = new SerializedObject(amb);
            so.FindProperty("eraChanged").objectReferenceValue = b.EraChanged;
            so.FindProperty("eraSource").objectReferenceValue = eraSource;
            so.FindProperty("targetCamera").objectReferenceValue = cam;
            FillArray(so.FindProperty("layerSprites"), sprites);
            FillColorArray(so.FindProperty("ancientLayerColors"), ancientCols);
            FillColorArray(so.FindProperty("ruinedLayerColors"), ruinedCols);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Transform CreateParallaxLayer(Transform parent, string name, Transform cam, float fx, float fy)
        {
            Transform tf = K3GrayboxBuilder.Child(parent, name, Vector3.zero);
            var so = new SerializedObject(K3GrayboxBuilder.Ensure<ParallaxLayer>(tf.gameObject));
            so.FindProperty("cameraTransform").objectReferenceValue = cam;
            so.FindProperty("factorX").floatValue = fx; so.FindProperty("factorY").floatValue = fy;
            so.ApplyModifiedPropertiesWithoutUndo();
            return tf;
        }

        private static void AddBackdrop(K3GrayboxBuilder b, Transform parent, string name, Vector3 pos, Vector2 size,
            int order, bool circle, Color aCol, Color rCol, List<SpriteRenderer> srs, List<Color> ac, List<Color> rc)
        {
            Transform tf = b.VisualChild(parent, name, size, aCol, "Background", order, circle);
            tf.localPosition = pos;
            srs.Add(tf.GetComponent<SpriteRenderer>()); ac.Add(aCol); rc.Add(rCol);
        }

        private static void FillArray(SerializedProperty prop, List<SpriteRenderer> list)
        {
            prop.arraySize = list.Count;
            for (int i = 0; i < list.Count; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = list[i];
        }

        private static void FillColorArray(SerializedProperty prop, List<Color> list)
        {
            prop.arraySize = list.Count;
            for (int i = 0; i < list.Count; i++) prop.GetArrayElementAtIndex(i).colorValue = list[i];
        }
    }
}
