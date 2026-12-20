using Jam.Core.Events;
using UnityEditor;
using UnityEngine;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>Kaset 1 asset'leri: Player2DConfig, PM_Ball fizik materyali ve PF_Ball prefab'ı. Tekrar çalıştırmak güvenli.</summary>
    internal static class SetupK1Assets
    {
        public const string BallPath = K1SetupUtil.PrefabFolder + "/PF_Ball.prefab";
        private const string MaterialPath = K1SetupUtil.PrefabFolder + "/PM_Ball.physicsMaterial2D";
        private const string ConfigPath = K1SetupUtil.Root + "/ScriptableObjects/Config/Player2DConfig.asset";
        private static readonly Color BallColor = new Color(0.95f, 0.5f, 0.15f);

        public static Player2DConfigSO EnsureConfig()
        {
            string[] guids = AssetDatabase.FindAssets("t:Player2DConfigSO");
            Player2DConfigSO config = guids.Length > 0
                ? AssetDatabase.LoadAssetAtPath<Player2DConfigSO>(AssetDatabase.GUIDToAssetPath(guids[0]))
                : null;
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<Player2DConfigSO>();
                AssetDatabase.CreateAsset(config, ConfigPath);
                K1SetupUtil.Log($"Oluşturuldu: {ConfigPath}");
            }
            if (config.GroundMask.value == 0)
                K1SetupUtil.SetInt(config, K1SetupUtil.Backing(nameof(Player2DConfigSO.GroundMask)), 1 << K1SetupUtil.Layer("Ground2D"));
            return config;
        }

        public static Ball EnsureBall()
        {
            K1SetupUtil.EnsureFolder(K1SetupUtil.PrefabFolder);
            PhysicsMaterial2D material = EnsureMaterial();

            bool exists = AssetDatabase.LoadAssetAtPath<GameObject>(BallPath) != null;
            GameObject root = exists ? PrefabUtility.LoadPrefabContents(BallPath) : new GameObject("PF_Ball");
            try
            {
                Configure(root, material);
                PrefabUtility.SaveAsPrefabAsset(root, BallPath);
            }
            finally
            {
                if (exists) PrefabUtility.UnloadPrefabContents(root);
                else Object.DestroyImmediate(root);
            }
            return AssetDatabase.LoadAssetAtPath<GameObject>(BallPath).GetComponent<Ball>();
        }

        private static void Configure(GameObject root, PhysicsMaterial2D material)
        {
            root.layer = K1SetupUtil.Layer("Freezable2D");
            root.transform.localScale = Vector3.one * 0.75f; // 12 px top

            var sr = K1SetupUtil.GetOrAdd<SpriteRenderer>(root);
            Sprite art = K1CharacterArt.BallArt(); // basketbol resmi varsa o, yoksa turuncu daire
            sr.sprite = art != null ? art : K1SetupUtil.PlaceholderSprite("PH_Circle", true);
            sr.color = art != null ? Color.white : BallColor;
            sr.sortingLayerName = "Props";

            var body = K1SetupUtil.GetOrAdd<Rigidbody2D>(root);
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.gravityScale = 2.5f; // oyuncu ~5x düşer; 1x'te top dümdüz uçuyordu, yay görünmüyordu

            var col = K1SetupUtil.GetOrAdd<CircleCollider2D>(root);
            col.radius = 0.5f;
            col.sharedMaterial = material;

            var freezable = K1SetupUtil.GetOrAdd<Freezable>(root);
            K1SetupUtil.Set(freezable, "timeFreezeToggled", K1SetupUtil.Evt<BoolEventSO>("EVT_TimeFreezeToggled"));
            K1SetupUtil.Set(freezable, "visual", sr);
            K1SetupUtil.SetInt(freezable, "frozenLayer", K1SetupUtil.Layer("Ground2D"));
            K1SetupUtil.SetArray(freezable, "frozenOnlyColliders", EnsureFrozenStep(root));
            K1SetupUtil.Set(freezable, "freezeFx", K1FxBuilder.EnsureFreezeFx(root.transform));
            K1FxBuilder.EnsureTrail(root);
            K1SetupUtil.GetOrAdd<Ball>(root);
        }

        /// <summary>
        /// Donukken açılan düz basamak: üstü topun tepesiyle aynı hizada, StepWidth genişliğinde.
        /// Yuvarlak topun üstünde kaymadan durulur ve tam üstünde olmasan da zıplayabilirsin.
        /// </summary>
        private static BoxCollider2D EnsureFrozenStep(GameObject root)
        {
            const float StepWidth = 1.25f;   // dünya birimi = 20 px (top 12 px)
            const float StepHeight = 0.25f;  // ince üst plaka (4 px)
            float scale = root.transform.localScale.x; // kök 0.75 ölçekli; collider yerel ölçüde verilir

            Transform step = root.transform.Find("FrozenStep");
            if (step == null)
            {
                step = new GameObject("FrozenStep").transform;
                step.SetParent(root.transform, false);
            }
            step.gameObject.layer = K1SetupUtil.Layer("Ground2D");
            step.localPosition = Vector3.zero;

            var box = K1SetupUtil.GetOrAdd<BoxCollider2D>(step.gameObject);
            box.size = new Vector2(StepWidth, StepHeight) / scale;
            box.offset = new Vector2(0f, (0.5f * scale - StepHeight * 0.5f) / scale); // üst kenar = top tepesi
            box.enabled = false; // Freezable donunca açar
            return box;
        }

        private static PhysicsMaterial2D EnsureMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(MaterialPath);
            if (material != null) return material;
            material = new PhysicsMaterial2D("PM_Ball") { bounciness = 0.7f, friction = 0.4f };
            AssetDatabase.CreateAsset(material, MaterialPath);
            K1SetupUtil.Log($"Oluşturuldu: {MaterialPath}");
            return material;
        }
    }
}
