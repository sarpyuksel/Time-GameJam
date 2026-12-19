using UnityEditor;
using UnityEngine;

namespace Jam.Cassettes2D.C3.Editor
{
    /// <summary>
    /// Antik kökte silahlı/silahsız FossilGuardian + GuardianBolt havuzu,
    /// Yıkık kökte aynı noktada zararsız Bones platformu kurar.
    /// </summary>
    internal static class K3GuardianBuilder
    {
        private static readonly Color BodyColor = new Color(0.76f, 0.72f, 0.62f, 1f);
        private static readonly Color ArmorColor = new Color(0.42f, 0.36f, 0.25f, 1f);
        private static readonly Color EyeIdleColor = new Color(0.25f, 0.22f, 0.18f, 1f);
        private static readonly Color BoltColor = new Color(1f, 0.42f, 0.22f, 1f);
        private static readonly Color BonesColor = new Color(0.84f, 0.82f, 0.74f, 1f);

        public static void BuildGuardianPair(K3GrayboxBuilder b, K3GrayboxBuilder.RoomNodes r,
            string name, Vector3 ancientPos, Vector3 bonesPos, int facing, bool armed,
            float fireInterval, Transform player)
        {
            BuildAncientGuardian(b, r.Ancient, name, ancientPos, facing, armed, fireInterval, player);
            BuildRuinedBones(b, r.Ruined, $"{name}_Bones", bonesPos);
        }

        private static void BuildAncientGuardian(K3GrayboxBuilder b, Transform ancientRoot,
            string name, Vector3 pos, int facing, bool armed, float fireInterval, Transform player)
        {
            Transform tf = K3GrayboxBuilder.Child(ancientRoot, name, pos, b.AncientLayer);
            b.VisualChild(tf, "Body", new Vector2(1.4f, 2.6f), BodyColor, "Props", 2);
            Transform armor = b.VisualChild(tf, "Armor", new Vector2(1.6f, 1.1f), ArmorColor, "Props", 3);
            armor.localPosition = new Vector3(0f, 0.1f, 0f);

            float dir = facing >= 0 ? 1f : -1f;
            Transform eyesTf = b.VisualChild(tf, "Eyes", new Vector2(0.45f, 0.22f), EyeIdleColor, "Props", 4);
            eyesTf.localPosition = new Vector3(dir * 0.32f, 0.85f, 0f);
            Transform muzzle = K3GrayboxBuilder.Child(tf, "Muzzle", new Vector3(dir * 0.9f, 0.15f, 0f));

            var bolts = new GuardianBolt[armed ? 5 : 0];
            if (armed)
            {
                Transform poolRoot = K3GrayboxBuilder.Child(tf, "Pool", Vector3.zero);
                int blockerMask = (1 << b.GroundLayer) | (1 << b.AncientLayer) | (1 << b.RuinedLayer);
                for (int i = 0; i < bolts.Length; i++)
                    bolts[i] = BuildBolt(b, poolRoot, $"Bolt_{i}", blockerMask);
            }

            var guard = K3GrayboxBuilder.Ensure<FossilGuardian>(tf.gameObject);
            var so = new SerializedObject(guard);
            so.FindProperty("facing").intValue = facing;
            so.FindProperty("sightRange").floatValue = 12f;
            so.FindProperty("sightMask").intValue = (1 << b.GroundLayer) | (1 << b.AncientLayer) | (1 << b.PlayerLayer);
            so.FindProperty("muzzle").objectReferenceValue = muzzle;
            so.FindProperty("fireInterval").floatValue = fireInterval;
            so.FindProperty("telegraphSeconds").floatValue = 0.5f;
            so.FindProperty("eyes").objectReferenceValue = eyesTf.GetComponent<SpriteRenderer>();
            so.FindProperty("playSfx").objectReferenceValue = b.PlaySfx;
            so.FindProperty("player").objectReferenceValue = player;
            so.FindProperty("armed").boolValue = armed;

            SerializedProperty poolProp = so.FindProperty("pool");
            poolProp.arraySize = bolts.Length;
            for (int i = 0; i < bolts.Length; i++)
                poolProp.GetArrayElementAtIndex(i).objectReferenceValue = bolts[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GuardianBolt BuildBolt(K3GrayboxBuilder b, Transform poolRoot, string name, int blockerMask)
        {
            Transform tf = K3GrayboxBuilder.Child(poolRoot, name, Vector3.zero, 0);
            var rb = K3GrayboxBuilder.Ensure<Rigidbody2D>(tf.gameObject);
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.useFullKinematicContacts = true;
            var col = K3GrayboxBuilder.Ensure<CircleCollider2D>(tf.gameObject);
            col.isTrigger = true; col.radius = 0.25f;
            b.VisualChild(tf, "Visual", new Vector2(0.55f, 0.28f), BoltColor, "FX", 2, true);

            var bolt = K3GrayboxBuilder.Ensure<GuardianBolt>(tf.gameObject);
            var so = new SerializedObject(bolt);
            so.FindProperty("speed").floatValue = 9f;
            so.FindProperty("lifetime").floatValue = 3f;
            so.FindProperty("blockerMask").intValue = blockerMask;
            so.ApplyModifiedPropertiesWithoutUndo();

            tf.gameObject.SetActive(false);
            return bolt;
        }

        private static void BuildRuinedBones(K3GrayboxBuilder b, Transform ruinedRoot, string name, Vector3 pos)
        {
            Transform tf = K3GrayboxBuilder.Child(ruinedRoot, name, pos, b.RuinedLayer);
            var col = K3GrayboxBuilder.Ensure<BoxCollider2D>(tf.gameObject);
            col.size = new Vector2(2.4f, 0.9f); col.isTrigger = false;
            b.VisualChild(tf, "BonesVisual", new Vector2(2.4f, 0.9f), BonesColor, "Ground", 1);
            Transform skull = b.VisualChild(tf, "Skull", new Vector2(0.55f, 0.55f), BonesColor, "Props", 2, true);
            skull.localPosition = new Vector3(-0.5f, 0.45f, 0f);
        }
    }
}
