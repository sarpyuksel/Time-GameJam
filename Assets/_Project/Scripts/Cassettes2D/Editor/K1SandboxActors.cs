using System.Reflection;
using Jam.Core.Events;
using Jam.Core.State;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>Kaset 1 test sahnesinin kamera, oyuncu, rakip ve Oda 3 objelerini kurar (yalnız Editor).</summary>
    internal sealed class K1SandboxActors
    {
        private const float OrthoSize = 270f / 2f / 16f; // 480×270, PPU 16
        private readonly Transform root;
        private readonly Player2DConfigSO config;
        private readonly Ball ballPrefab;
        private readonly InputLockSO inputLock;
        private readonly AudioCueEventSO playSfx;
        private readonly Transform checkpoints;
        private readonly Transform enemies;
        private readonly K1Fx fx;
        private int enemyCount;

        public K1SandboxActors(Transform root, Player2DConfigSO config, Ball ballPrefab, K1Fx fx)
        {
            this.fx = fx;
            this.root = root;
            this.config = config;
            this.ballPrefab = ballPrefab;
            inputLock = K1SetupUtil.Load<InputLockSO>(K1SetupUtil.Root + "/ScriptableObjects/State/InputLock.asset");
            playSfx = K1SetupUtil.Evt<AudioCueEventSO>("EVT_PlaySfx");
            checkpoints = SetupSandboxBilge.Child(root, "Checkpoints");
            enemies = SetupSandboxBilge.Child(root, "Enemies");
        }

        public Camera BuildMainCamera()
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(0f, 8f, -10f);
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = OrthoSize;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.98f, 0.62f, 0.35f); // gün batımı turuncusu
            go.AddComponent<AudioListener>();
            go.AddComponent<CinemachineBrain>();

            var ppc = go.AddComponent<PixelPerfectCamera>();
            ppc.assetsPPU = 16;
            ppc.refResolutionX = 480;
            ppc.refResolutionY = 270;

            int index = Renderer2DIndex();
            if (index >= 0) cam.GetUniversalAdditionalCameraData().SetRenderer(index);
            else K1SetupUtil.Error("Cassette_Renderer2D URP listesinde yok: Jam > Setup > 11 çalıştır.");
            return cam;
        }

        public PlayerRespawner BuildPlayer(Vector2 position, Camera cam)
        {
            var go = new GameObject("Player");
            go.transform.SetParent(root, false);
            go.transform.position = position;
            go.layer = K1SetupUtil.Layer("Player2D");

            Transform visual = SetupSandboxBilge.Child(go.transform, "Visual"); // Feedback bunun ölçeğini oynatır
            SpriteRenderer body = Sprite(visual, "Body", new Vector2(0.9f, 1.5f), new Color(0.2f, 0.75f, 0.8f), "Player");
            Transform throwOrigin = SetupSandboxBilge.Child(go.transform, "ThrowOrigin");
            throwOrigin.localPosition = new Vector3(0f, 0.5f, 0f);

            go.AddComponent<Rigidbody2D>();
            go.AddComponent<CapsuleCollider2D>().size = new Vector2(0.9f, 1.5f);

            var controller = go.AddComponent<Player2DController>();
            K1SetupUtil.Set(controller, "config", config);
            K1SetupUtil.Set(controller, "moveAction", SetupControls2D.Ref("Player2D/Move"));
            K1SetupUtil.Set(controller, "jumpAction", SetupControls2D.Ref("Player2D/Jump"));
            K1SetupUtil.Set(controller, "inputLock", inputLock);

            var feedback = go.AddComponent<Player2DFeedback>();
            K1SetupUtil.Set(feedback, "controller", controller);
            K1SetupUtil.Set(feedback, "visual", visual);
            K1SetupUtil.Set(feedback, "spriteRenderer", body);
            K1SetupUtil.Set(feedback, "dust", fx.Dust);
            K1CharacterArt.Dress(go); // çizim animasyonları (durma / yürüme / zıplama)

            var impulse = go.AddComponent<CinemachineImpulseSource>();

            var thrower = go.AddComponent<BallThrower>();
            K1SetupUtil.Set(thrower, "ballPrefab", ballPrefab);
            K1SetupUtil.Set(thrower, "throwOrigin", throwOrigin);
            K1SetupUtil.Set(thrower, "throwAction", SetupControls2D.Ref("Player2D/Throw"));
            K1SetupUtil.Set(thrower, "player", controller);
            K1SetupUtil.Set(thrower, "inputLock", inputLock);
            K1SetupUtil.SetInt(thrower, "pickupMask", 1 << K1SetupUtil.Layer("Freezable2D"));
            K1SetupUtil.SetInt(thrower, "maxBalls", 3); // aynı anda 3 top dondurulabilir
            K1SetupUtil.Set(thrower, "playSfx", playSfx);
            var aim = go.AddComponent<ThrowAim>();
            K1SetupUtil.Set(aim, "aimAction", SetupControls2D.Ref("Player2D/Aim"));
            K1SetupUtil.Set(aim, "aimCamera", cam);
            K1SetupUtil.Set(aim, "throwOrigin", throwOrigin);
            K1SetupUtil.Set(aim, "arcPreview", BuildArcPreview(go.transform));
            K1SetupUtil.SetFloat(aim, "minThrowSpeed", 6f);
            K1SetupUtil.SetFloat(aim, "maxThrowSpeed", 22f);
            K1SetupUtil.SetFloat(aim, "maxAimDistance", 10f);
            K1SetupUtil.SetFloat(thrower, "keyboardSpeed", 15f);
            K1SetupUtil.Set(thrower, "aim", aim);

            var freeze = go.AddComponent<TimeFreezeAbility>();
            K1SetupUtil.Set(freeze, "action", SetupControls2D.Ref("Player2D/Freeze"));
            K1SetupUtil.Set(freeze, "inputLock", inputLock);
            K1SetupUtil.Set(freeze, "timeWarp", K1SetupUtil.Evt<FloatEventSO>("EVT_TimeWarp"));
            K1SetupUtil.Set(freeze, "impulse", impulse);
            K1SetupUtil.Set(freeze, "playSfx", playSfx);
            K1SetupUtil.SetString(freeze, "displayName", "DONDUR");
            K1SetupUtil.Set(freeze, "thrower", thrower);
            K1SetupUtil.Set(freeze, "timeFreezeToggled", K1SetupUtil.Evt<BoolEventSO>("EVT_TimeFreezeToggled"));

            var respawner = go.AddComponent<PlayerRespawner>();
            K1SetupUtil.Set(respawner, "player", controller);
            K1SetupUtil.Set(respawner, "inputLock", inputLock);
            K1SetupUtil.Set(respawner, "osdTextRequested", K1SetupUtil.Evt<StringEventSO>("EVT_OsdTextRequested"));
            K1SetupUtil.SetString(respawner, "rewLabel", "◀◀ REW");
            K1SetupUtil.Set(respawner, "timeWarp", K1SetupUtil.Evt<FloatEventSO>("EVT_TimeWarp"));
            K1SetupUtil.Set(respawner, "playSfx", playSfx);
            K1SetupUtil.SetArray(respawner, "playerResettables", thrower);
            return respawner;
        }

        private static ThrowArcPreview BuildArcPreview(Transform player)
        {
            var go = new GameObject("ThrowArc");
            go.transform.SetParent(player, false);
            var arc = go.AddComponent<ThrowArcPreview>();
            K1SetupUtil.Set(arc, "dotSprite", K1SetupUtil.PlaceholderSprite("PH_Circle", true));
            K1SetupUtil.SetInt(arc, "hitMask", (1 << K1SetupUtil.Layer("Ground2D")) | 1); // zemin + rakipler (Default)
            return arc;
        }

        /// <summary>floorTop: checkpoint'in durduğu zeminin üst yüzeyi (y).</summary>
        public Checkpoint Checkpoint(string cpName, float x, float floorTop = 1f)
        {
            var go = new GameObject(cpName);
            go.transform.SetParent(checkpoints, false);
            go.transform.position = new Vector3(x + 0.5f, floorTop + 1f, 0f);
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1f, 2f);
            SpriteRenderer visual = Sprite(go.transform, "Visual", new Vector2(0.3f, 2f), new Color(1f, 0.9f, 0.4f), "Props");
            Transform spawn = SetupSandboxBilge.Child(go.transform, "SpawnPoint");
            spawn.position = new Vector3(x + 0.5f, floorTop + 0.8f, 0f);

            var cp = go.AddComponent<Checkpoint>();
            K1SetupUtil.Set(cp, "spawnPoint", spawn);
            K1SetupUtil.Set(cp, "visual", visual);
            return cp;
        }

        /// <param name="facing">Oyuncunun geldiği yön: -1 = sola bakar (oyuncu soldan), +1 = sağa.</param>
        public Stunnable BuildDefender(Vector2 position, int facing = -1)
        {
            GameObject go = Enemy("Defender", position, new Color(0.85f, 0.2f, 0.2f), out Stunnable stun, out Transform visual);
            var defender = go.AddComponent<Defender>();
            K1SetupUtil.SetInt(defender, "facing", facing);
            K1SetupUtil.Set(defender, "stun", stun);
            K1SetupUtil.Set(defender, "visual", visual);
            K1SetupUtil.Set(defender, "playSfx", playSfx);
            return stun;
        }

        /// <param name="chaseSpeed">Kovalama hızı (oyuncu 7). Zorluk: 6 normal, 7.5 hızlı, 8.5 çok hızlı.</param>
        public Stunnable BuildRunner(Vector2 position, float pointAX, float pointBX, float chaseSpeed = 6f, float sightRange = 8f)
        {
            GameObject go = Enemy("Runner", position, new Color(0.6f, 0.15f, 0.55f), out Stunnable stun, out Transform visual);
            Transform a = SetupSandboxBilge.Child(go.transform.parent, go.name + "_PointA");
            Transform b = SetupSandboxBilge.Child(go.transform.parent, go.name + "_PointB");
            a.position = new Vector3(pointAX, position.y, 0f);
            b.position = new Vector3(pointBX, position.y, 0f);

            var runner = go.AddComponent<Runner>();
            K1SetupUtil.Set(runner, "pointA", a);
            K1SetupUtil.Set(runner, "pointB", b);
            K1SetupUtil.SetFloat(runner, "chaseSpeed", chaseSpeed);
            K1SetupUtil.SetFloat(runner, "patrolSpeed", chaseSpeed * 0.42f);
            K1SetupUtil.SetFloat(runner, "sightRange", sightRange);
            K1SetupUtil.SetInt(runner, "sightMask", (1 << K1SetupUtil.Layer("Ground2D")) | (1 << K1SetupUtil.Layer("Player2D")));
            K1SetupUtil.SetInt(runner, "groundMask", 1 << K1SetupUtil.Layer("Ground2D"));
            K1SetupUtil.Set(runner, "bodyCollider", go.GetComponent<Collider2D>());
            K1SetupUtil.Set(runner, "stun", stun);
            K1SetupUtil.Set(runner, "visual", visual);
            K1SetupUtil.Set(runner, "playSfx", playSfx);
            return stun;
        }

        public ShotClock BuildFinalProps(PlayerRespawner player, float backboardX, float floorTop, int shooterDir, Vector2 goal,
            Rect clockZone, out TriggerZone zone) =>
            K1Room3Builder.Build(root, player, inputLock, playSfx, backboardX, floorTop, shooterDir, goal, clockZone, fx.Score, out zone);

        private GameObject Enemy(string enemyName, Vector2 position, Color color, out Stunnable stun, out Transform visual)
        {
            var go = new GameObject($"{enemyName}_{++enemyCount:00}");
            go.transform.SetParent(enemies, false);
            go.transform.position = position;
            go.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.9f, 1.5f);

            visual = SetupSandboxBilge.Child(go.transform, "Visual");
            Sprite(visual, "Body", new Vector2(0.9f, 1.5f), color, "Player");
            GameObject stars = Sprite(go.transform, "StunStars", new Vector2(0.5f, 0.5f), Color.yellow, "FX").gameObject;
            stars.transform.localPosition = new Vector3(0f, 1.1f, 0f);

            stun = go.AddComponent<Stunnable>();
            K1SetupUtil.Set(stun, "bodyCollider", col);
            K1SetupUtil.Set(stun, "visual", visual);
            K1SetupUtil.Set(stun, "stunIndicator", stars);
            K1SetupUtil.SetInt(stun, "blockRecoverMask", 1 << K1SetupUtil.Layer("Player2D"));
            var contact = go.AddComponent<EnemyContactKill>();
            K1SetupUtil.Set(contact, "stun", stun);
            K1SetupUtil.Set(contact, "stompFx", fx.Stomp);
            K1SetupUtil.Set(contact, "visual", visual);
            return go;
        }

        public static SpriteRenderer Sprite(Transform parent, string spriteName, Vector2 size, Color color, string sortingLayer)
        {
            var go = new GameObject(spriteName);
            go.transform.SetParent(parent, false);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = K1SetupUtil.PlaceholderSprite("PH_Square", false);
            sr.color = color;
            sr.sortingLayerName = sortingLayer;
            return sr;
        }

        public static CinemachineCamera BuildRoomCamera(Transform room, Transform follow, PolygonCollider2D bounds)
        {
            var go = new GameObject("CM_" + room.name);
            go.transform.SetParent(room, false);
            go.transform.position = new Vector3(follow.position.x, follow.position.y, -10f);
            var cam = go.AddComponent<CinemachineCamera>();
            cam.Follow = follow;
            LensSettings lens = cam.Lens;
            lens.OrthographicSize = OrthoSize;
            cam.Lens = lens;
            go.AddComponent<CinemachinePositionComposer>();
            go.AddComponent<CinemachineConfiner2D>().BoundingShape2D = bounds;
            go.AddComponent<CinemachineImpulseListener>();
            return cam;
        }

        /// <summary>Private [SerializeField] UnityEvent alanına kalıcı (Inspector'da görünen) dinleyici ekler.</summary>
        public static void AddListener(Object target, string field, UnityAction action)
        {
            FieldInfo info = target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic);
            if (info == null || info.FieldType != typeof(UnityEvent)) { K1SetupUtil.Error($"{target.GetType().Name}.{field} UnityEvent değil"); return; }
            // Yeni eklenen bileşende alan henüz serileştirilmediği için null olabilir: önce oluştur.
            if (!(info.GetValue(target) is UnityEvent evt)) { evt = new UnityEvent(); info.SetValue(target, evt); }
            UnityEventTools.AddVoidPersistentListener(evt, action);
            EditorUtility.SetDirty(target);
        }

        private static int Renderer2DIndex()
        {
            if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)) return -1;
            SerializedProperty list = new SerializedObject(urp).FindProperty("m_RendererDataList");
            for (int i = 0; list != null && i < list.arraySize; i++)
                if (list.GetArrayElementAtIndex(i).objectReferenceValue is Renderer2DData) return i;
            return -1;
        }
    }
}
