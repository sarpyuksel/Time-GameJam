using Jam.Core.Events;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using L = Jam.Cassettes2D.Setup.K1LevelLayout;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// Sandbox_Bilge'ye Kaset 1 test parkurunu kurar (graybox, yer tutucu sprite'lar). Zemin: K1LevelLayout (oda haritası orada).
    /// Bu dosya odaları, düşmanları ve checkpoint'leri yerleştirir. Düşman y = zemin üstü + 0.77.
    /// Her şey tek kök objenin (K1_Test) altındadır; tekrar çalıştırınca sorup yeniden kurar.
    /// </summary>
    internal static class SetupSandboxBilge
    {
        private const string ScenePath = K1SetupUtil.Root + "/Scenes/Sandbox/Sandbox_Bilge.unity";
        private const string CassetteScenePath = K1SetupUtil.Root + "/Scenes/Cassette_1.unity";
        private const string RootName = "K1_Test";
        private const float Foot = 0.77f; // düşman merkezi = zemin üstü + bu

        [MenuItem(K1SetupUtil.Menu + "Test Sahnesini Kur (Sandbox_Bilge)", priority = 1)]
        public static void Run() => Build(ScenePath);

        /// <summary>Aynı bölümü oyunun asıl sahnesine kurar: ofisten kaset takılınca yüklenen sahne budur (B-05 §8).</summary>
        [MenuItem(K1SetupUtil.Menu + "Oyun Sahnesine Kur (Cassette_1)", priority = 2)]
        public static void RunCassetteScene() => Build(CassetteScenePath);

        private static void Build(string scenePath)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { K1SetupUtil.Error("Önce Play'den çık."); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            SetupControls2D.Run();

            // Asset'ler sahne AÇILDIKTAN SONRA yüklenir: OpenScene kullanılmayan asset'leri bellekten atar,
            // önceden tutulan referanslar boşa düşer (ilk sürümde Ball Prefab bu yüzden boş kaldı).
            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            Player2DConfigSO config = SetupK1Assets.EnsureConfig();
            Ball ball = SetupK1Assets.EnsureBall();
            if (config == null || ball == null) { K1SetupUtil.Error("Player2DConfig ya da PF_Ball yüklenemedi; kurulum durdu."); return; }
            foreach (GameObject go in scene.GetRootGameObjects())
            {
                if (go.name == RootName)
                {
                    if (!EditorUtility.DisplayDialog("Kaset 1 test sahnesi", "K1_Test zaten var. Silip yeniden kurulsun mu?", "Yeniden kur", "Vazgeç")) return;
                    Object.DestroyImmediate(go);
                }
                else if (go.GetComponentInChildren<Camera>(true) != null || go.GetComponentInChildren<AudioListener>(true) != null)
                {
                    go.SetActive(false); // tek kamera, tek AudioListener
                    K1SetupUtil.Log($"Eski '{go.name}' objesi kapatıldı (silinmedi).");
                }
            }

            var root = new GameObject(RootName);
            SceneManager.MoveGameObjectToScene(root, scene);
            K1Fx fx = K1FxBuilder.Build(root.transform);
            MonoBehaviour[] gatePuzzle = L.Build(root.transform, fx);

            var a = new K1SandboxActors(root.transform, config, ball, fx);
            Camera cam = a.BuildMainCamera();
            PlayerRespawner player = a.BuildPlayer(new Vector2(2.5f, 1.8f), cam);
            Transform t = root.transform;

            // ODA 1 KULE: tepede alçak saçak altında Savunmacı → kafasına bas.
            BuildRoom(t, "Room1_Kule", -2f, 46f, L.TopA, "PLAY ▶ KULE", a.Checkpoint("CP_Room1", 1f), player,
                a.BuildDefender(new Vector2(41f, 20f + Foot)));
            a.Checkpoint("CP_Room1_Tepe", 31.5f, 20f);

            // ODA 2 KUYU: dipte Koşucu; saçaktaki plakaya topu at → kapı açılır.
            BuildRoom(t, "Room2_Kuyu", 46f, 94f, L.TopA, "PLAY ▶ KUYU", a.Checkpoint("CP_Room2", 46f, 20f), player,
                Join(gatePuzzle, a.BuildRunner(new Vector2(86f, 1f + Foot), 77f, 90f)));

            // ODA 3 ÇATILAR: (a) top merdiveni → çatıda Koşucu, (b) çukur → zeminde hızlı Koşucu + baca önünde Savunmacı.
            BuildRoom(t, "Room3_Catilar", 94f, 144f, L.TopC, "PLAY ▶ ÇATILAR", a.Checkpoint("CP_Room3", 95f), player,
                a.BuildRunner(new Vector2(126f, 17f + Foot), 119f, 133f, 6.5f),
                a.BuildRunner(new Vector2(127f, 1f + Foot), 120f, 134f, 7f),
                a.BuildDefender(new Vector2(137.5f, 1f + Foot)));
            a.Checkpoint("CP_Room3_Cati", 117f, 17f);

            // ODA 4 TÜNEL: (a) adalar: saçaklı Savunmacı + dar adada Koşucu, (b) tünelde iki hızlı Koşucu.
            BuildRoom(t, "Room4_Tunel", 144f, 192f, L.TopC, "PLAY ▶ TÜNEL", a.Checkpoint("CP_Room4", 145f, 19f), player,
                a.BuildDefender(new Vector2(164f, 19f + Foot)),
                a.BuildRunner(new Vector2(179f, 19f + Foot), 177.6f, 180.4f),
                a.BuildRunner(new Vector2(158f, 1f + Foot), 152f, 164f, 7.5f),
                a.BuildRunner(new Vector2(172f, 1f + Foot), 166f, 178f, 7.5f));

            // FİNAL: döner merdiven, her kat daha zor. Tek katlarda (1,3) oyuncu sağdan gelir, çiftlerde (2,4) soldan.
            ShotClock clock = a.BuildFinalProps(player, 207.4f, L.FloorTop(5), +1, new Vector2(222f, L.FloorTop(5) + 0.8f),
                new Rect(234f, L.FloorTop(5), 8f, 4f), out TriggerZone clockZone);
            BuildRoom(t, "Room5_SonSaniye", 192f, 247f, L.TopF, "PLAY ▶ SON SANİYE", a.Checkpoint("CP_Final", 192.5f, 19f), player,
                clock, clockZone,
                a.BuildRunner(new Vector2(225f, L.FloorTop(0) + Foot), 212f, 240f),                       // kat 0: yavaş Koşucu
                a.BuildDefender(new Vector2(224f, L.FloorTop(1) + Foot), +1),                              // kat 1: Savunmacı
                a.BuildRunner(new Vector2(228f, L.FloorTop(2) + Foot), 213f, 243f, 7.5f, 10f),             // kat 2: hızlı Koşucu
                a.BuildDefender(new Vector2(230f, L.FloorTop(3) + Foot), +1),                              // kat 3: Savunmacı +
                a.BuildRunner(new Vector2(216f, L.FloorTop(3) + Foot), 209f, 224f, 7.5f),                  //        arkasında Koşucu
                a.BuildRunner(new Vector2(221f, L.FloorTop(4) + Foot), 216f, 226f, 8.5f),                  // kat 4: çok hızlı Koşucu +
                a.BuildDefender(new Vector2(228.8f, L.FloorTop(4) + Foot), -1),                            //        Savunmacı +
                a.BuildRunner(new Vector2(237f, L.FloorTop(4) + Foot), 231f, 244f, 8.5f));                 //        çıkışta Koşucu
            a.Checkpoint("CP_Kat2", 213f, L.FloorTop(2));
            a.Checkpoint("CP_Kat4", 213f, L.FloorTop(4));
            a.Checkpoint("CP_Kat5", 238f, L.FloorTop(5));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Selection.activeGameObject = player.gameObject;
            K1SetupUtil.Log($"{scene.name} hazır. Play: A/D yürü, W/↑ zıpla, Space ya da sol tık BASILI TUT → nişan (fare), BIRAK → at, Q dondur / çöz.");
        }

        private static Room BuildRoom(Transform root, string roomName, float minX, float maxX, float top, string title,
            Checkpoint entry, PlayerRespawner player, params MonoBehaviour[] resettables)
        {
            var go = new GameObject(roomName);
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3((minX + maxX) * 0.5f, top * 0.5f, 0f);
            var trigger = go.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(maxX - minX, top + 8f);

            var bounds = new GameObject("CameraBounds");
            bounds.transform.SetParent(go.transform, false);
            bounds.transform.position = Vector3.zero;
            var poly = bounds.AddComponent<PolygonCollider2D>();
            poly.isTrigger = true;
            poly.points = new[] { new Vector2(minX, -1f), new Vector2(maxX, -1f), new Vector2(maxX, top + 1f), new Vector2(minX, top + 1f) };

            CinemachineCamera cam = K1SandboxActors.BuildRoomCamera(go.transform, player.transform, poly);
            var room = go.AddComponent<Room>();
            K1SetupUtil.Set(room, "roomCamera", cam);
            K1SetupUtil.Set(room, "entryCheckpoint", entry);
            K1SetupUtil.SetString(room, "roomTitle", title);
            K1SetupUtil.Set(room, "osdTextRequested", K1SetupUtil.Evt<StringEventSO>("EVT_OsdTextRequested"));
            K1SetupUtil.SetArray(room, "resettables", resettables);
            entry.transform.SetParent(go.transform, true);
            return room;
        }

        private static MonoBehaviour[] Join(MonoBehaviour[] list, params MonoBehaviour[] more)
        {
            var all = new MonoBehaviour[list.Length + more.Length];
            list.CopyTo(all, 0);
            more.CopyTo(all, list.Length);
            return all;
        }

        public static GameObject Block(Transform parent, string blockName, float x, float y, float w, float h, Color color, int layer)
        {
            var go = new GameObject(blockName);
            go.transform.SetParent(parent, false);
            go.layer = layer;
            go.transform.position = new Vector3(x + w * 0.5f, y + h * 0.5f, 0f);
            go.transform.localScale = new Vector3(w, h, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = K1SetupUtil.PlaceholderSprite("PH_Square", false);
            sr.color = color;
            sr.sortingLayerName = "Ground";
            go.AddComponent<BoxCollider2D>().size = Vector2.one;
            return go;
        }

        public static Transform Child(Transform parent, string childName)
        {
            var go = new GameObject(childName);
            go.transform.SetParent(parent, false);
            return go.transform;
        }
    }
}
