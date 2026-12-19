using System;
using System.Collections.Generic;
using Jam.Cassettes2D.C4;
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEditor;
using UnityEditor.SceneManagement;
using Jam.Core.State;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// Jam > Setup > 22 - Kaset 4 Bahçesini Giydir. Var olan Cassette_4 sahnesini gerçekçi bahçeye çevirir:
    /// gökyüzü + güneş + sis, tepeli arazi ve sallanan çim, tahta çit, meşe ormanı (Big Oak Tree, URP malzemeye
    /// çevrilerek), çalılar, insan gövdeli hedef / gölgeler, göz kamerası yumuşatma ve çim adım sesi.
    /// Tekrar çalıştırılabilir: önce kendi ürettiklerini siler. Oyun mantığına (kayıt, hedef, oturum) dokunmaz.
    /// </summary>
    internal static class C4GardenDresser
    {
        private const string ScenePath = "Assets/_Project/Scenes/Cassette_4.unity";
        private const string ShadowPrefabPath = "Assets/_Project/Prefabs/Cassettes2D/C4/PF_C4Shadow.prefab";
        private const string OakPrefabPath = "Assets/ALP_Assets/Big Oak Tree FREE/Prefabs/OakBigTree01_pr.prefab";
        private const string WoodTexturePath = "Assets/ThirdParty/AmbientCG_OfficeTextures/T_Wood049.png";
        private const string FootstepFolder = "Assets/ThirdParty/Kenney_ImpactSounds/Audio";
        private const string FootstepCuePath = "Assets/_Project/ScriptableObjects/Audio/CUE_C4_Footstep.asset";
        private const string PlaySfxPath = "Assets/_Project/ScriptableObjects/Events/EVT_PlaySfx.asset";
        private const string ControlsPath = "Assets/_Project/Settings/Input/Controls_3D.inputactions";
        private const string InputLockPath = "Assets/_Project/ScriptableObjects/State/InputLock.asset";
        private const string CompletedPath = "Assets/_Project/ScriptableObjects/Events/EVT_CassetteCompleted.asset";
        private const float TerrainSize = 240f;
        private const float TerrainHeight = 30f;
        private const float FenceHalf = 8.1f;

        private static readonly string[] Owned = { "Terrain", "FenceBoards", "Trees", "Bushes" };
        private static string Gen => C4GardenTextures.Gen;

        [MenuItem("Jam/Setup/22 - Kaset 4 Bahcesini Giydir", priority = 222)]
        public static void Run()
        {
            if (AssetDatabase.LoadMainAssetAtPath(ScenePath) == null)
            {
                Debug.LogError("[Jam Setup] Cassette_4.unity yok. Önce 20 numaralı menüyü çalıştır.");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Transform root = FindRoot(scene, "C4_Root");
            if (root == null) { Debug.LogError("[Jam Setup] Cassette_4'te C4_Root yok."); return; }

            Random.InitState(20261219);
            C4GardenTextures.EnsureFolder(Gen);
            foreach (string name in Owned)
            {
                Transform old = root.Find(name);
                if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
            }
            Transform ground = root.Find("GardenGround");
            if (ground != null) UnityEngine.Object.DestroyImmediate(ground.gameObject);

            WireCore(root);
            if (root.GetComponentInChildren<CassetteEndScreen>(true) == null) SetupKaset4.AttachEndScreen(scene);
            SetupSky(root);
            Terrain terrain = C4GardenTerrain.Build(root, TerrainSize, TerrainHeight);
            BuildFence(root);
            C4GardenTrees.Plant(root, terrain, OakPrefabPath);
            SetupPlayer(root);
            SetupCharacters(root);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[Jam Setup] Kaset 4 bahçesi giydirildi.");
        }

        /// <summary>
        /// Oyuncu, hedef ve HUD'un ortak varlıklara (hareket/bakış tuşu, girdi kilidi, kaset bitti olayı) bağlantıları
        /// ve HUD yazısı. Sahne başka projede üretildiği için bunlar boş gelmişti.
        /// </summary>
        private static void WireCore(Transform root)
        {
            InputActionReference move = LoadAction("Move"), look = LoadAction("Look");
            var inputLock = AssetDatabase.LoadAssetAtPath<InputLockSO>(InputLockPath);
            var completed = AssetDatabase.LoadAssetAtPath<CassetteEventSO>(CompletedPath);
            if (move == null || look == null || inputLock == null || completed == null)
                Debug.LogError("[Jam Setup] Eksik: Controls_3D Move/Look, InputLock ya da EVT_CassetteCompleted.");

            C4PlayerController player = root.GetComponentInChildren<C4PlayerController>(true);
            if (player != null)
                Wire(player, o =>
                {
                    o.FindProperty("moveAction").objectReferenceValue = move;
                    o.FindProperty("lookAction").objectReferenceValue = look;
                    o.FindProperty("inputLock").objectReferenceValue = inputLock;
                });
            C4Target target = root.GetComponentInChildren<C4Target>(true);
            if (target != null)
                Wire(target, o =>
                {
                    o.FindProperty("inputLock").objectReferenceValue = inputLock;
                    o.FindProperty("cassetteCompleted").objectReferenceValue = completed;
                    o.FindProperty("requiredHugs").intValue = 10;
                });
            C4Hud hud = root.GetComponentInChildren<C4Hud>(true);
            if (hud != null)
                Wire(hud, o =>
                {
                    o.FindProperty("format").stringValue = "Sarılma {0}/{1}     Eski Ben {2}/{3}     Yeni gölge: {4} sn";
                    o.FindProperty("caughtText").stringValue = "Eski hâline yakalandın!";
                });
        }

        private static InputActionReference LoadAction(string actionName)
        {
            foreach (UnityEngine.Object o in AssetDatabase.LoadAllAssetsAtPath(ControlsPath))
                if (o is InputActionReference r && r.action != null
                    && r.action.name == actionName && r.action.actionMap.name == "Player3D") return r;
            return null;
        }

        private static Transform FindRoot(Scene scene, string name)
        {
            foreach (GameObject go in scene.GetRootGameObjects())
                if (go.name == name) return go.transform;
            return null;
        }

        private static void SetupSky(Transform root)
        {
            Material sky = C4GardenTextures.LoadOrCreate(Gen + "/C4_Sky.mat", "Skybox/Procedural");
            sky.SetFloat("_SunDisk", 2f);
            sky.SetFloat("_SunSize", 0.035f);
            sky.SetFloat("_SunSizeConvergence", 6f);
            sky.SetFloat("_AtmosphereThickness", 0.9f);
            sky.SetColor("_SkyTint", new Color(0.5f, 0.55f, 0.6f));
            sky.SetColor("_GroundColor", new Color(0.42f, 0.45f, 0.42f));
            sky.SetFloat("_Exposure", 1.2f);
            RenderSettings.skybox = sky;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.52f, 0.62f, 0.78f);
            RenderSettings.ambientEquatorColor = new Color(0.46f, 0.5f, 0.46f);
            RenderSettings.ambientGroundColor = new Color(0.24f, 0.22f, 0.18f);
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.011f;
            RenderSettings.fogColor = new Color(0.7f, 0.78f, 0.84f);

            Transform lightT = root.Find("Directional Light");
            if (lightT == null || !lightT.TryGetComponent(out Light light)) return;
            lightT.rotation = Quaternion.Euler(36f, -40f, 0f);
            light.color = new Color(1f, 0.94f, 0.84f);
            light.intensity = 1.3f;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.88f;
            RenderSettings.sun = light;
        }

        private static void BuildFence(Transform root)
        {
            Texture2D woodTex = AssetDatabase.LoadAssetAtPath<Texture2D>(WoodTexturePath);
            Material wood = C4GardenTextures.Lit("C4_FenceWood", woodTex, new Color(0.86f, 0.8f, 0.7f), 0.12f);

            // Eski düz duvarlar: çarpışma kalır, görüntü gider.
            foreach (string wall in new[] { "FenceNorth", "FenceSouth", "FenceEast", "FenceWest" })
            {
                Transform w = root.Find(wall);
                if (w != null && w.TryGetComponent(out MeshRenderer mr)) mr.enabled = false;
            }

            Mesh cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            var parts = new List<CombineInstance>();
            for (int side = 0; side < 4; side++)
            {
                Quaternion rot = Quaternion.Euler(0f, side * 90f, 0f);
                for (float x = -FenceHalf; x <= FenceHalf + 0.01f; x += 2.025f)
                    parts.Add(Part(cube, rot, new Vector3(x, 0.6f, FenceHalf), new Vector3(0.11f, 1.2f, 0.11f)));
                parts.Add(Part(cube, rot, new Vector3(0f, 0.32f, FenceHalf + 0.07f), new Vector3(FenceHalf * 2f, 0.09f, 0.04f)));
                parts.Add(Part(cube, rot, new Vector3(0f, 0.86f, FenceHalf + 0.07f), new Vector3(FenceHalf * 2f, 0.09f, 0.04f)));
                for (float x = -FenceHalf + 0.1f; x < FenceHalf - 0.05f; x += 0.17f)
                {
                    float h = 1.02f + Random.Range(-0.02f, 0.02f);
                    parts.Add(Part(cube, rot, new Vector3(x, h * 0.5f, FenceHalf + 0.1f), new Vector3(0.1f, h, 0.02f)));
                }
            }

            var mesh = new Mesh { name = "C4_FenceBoards", indexFormat = IndexFormat.UInt32 };
            mesh.CombineMeshes(parts.ToArray(), true, true);
            mesh.RecalculateBounds();
            string meshPath = Gen + "/C4_FenceBoards.asset";
            AssetDatabase.DeleteAsset(meshPath);
            AssetDatabase.CreateAsset(mesh, meshPath);

            var go = new GameObject("FenceBoards");
            go.transform.SetParent(root, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = wood;
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
        }

        private static CombineInstance Part(Mesh mesh, Quaternion around, Vector3 pos, Vector3 scale) =>
            new CombineInstance { mesh = mesh, transform = Matrix4x4.TRS(around * pos, around, scale) };

        /// <summary>Göz kamerası: gökyüzü, uzak görüş, kenar yumuşatma, yumuşatılmış göz + baş sallanması, adım sesi.</summary>
        private static void SetupPlayer(Transform root)
        {
            Transform playerT = root.Find("Player");
            if (playerT == null || !playerT.TryGetComponent(out C4PlayerController player)) return;

            Camera cam = playerT.GetComponentInChildren<Camera>(true);
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.Skybox;
                cam.farClipPlane = 300f;
                cam.GetUniversalAdditionalCameraData().antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            }

            Transform pivot = playerT.Find("CameraPivot");
            if (pivot != null)
            {
                if (!pivot.TryGetComponent(out C4CameraFeel feel)) feel = pivot.gameObject.AddComponent<C4CameraFeel>();
                Wire(feel, o => o.FindProperty("player").objectReferenceValue = player);
            }

            if (!playerT.TryGetComponent(out C4Footsteps steps)) steps = playerT.gameObject.AddComponent<C4Footsteps>();
            AudioCueSO cue = FootstepCue();
            var playSfx = AssetDatabase.LoadAssetAtPath<AudioCueEventSO>(PlaySfxPath);
            Wire(steps, o =>
            {
                o.FindProperty("player").objectReferenceValue = player;
                o.FindProperty("footstep").objectReferenceValue = cue;
                o.FindProperty("playSfx").objectReferenceValue = playSfx;
            });
        }

        private static AudioCueSO FootstepCue()
        {
            var cue = AssetDatabase.LoadAssetAtPath<AudioCueSO>(FootstepCuePath);
            if (cue == null)
            {
                C4GardenTextures.EnsureFolder("Assets/_Project/ScriptableObjects/Audio");
                cue = ScriptableObject.CreateInstance<AudioCueSO>();
                AssetDatabase.CreateAsset(cue, FootstepCuePath);
            }
            string[] guids = AssetDatabase.FindAssets("footstep_grass t:AudioClip", new[] { FootstepFolder });
            Wire(cue, o =>
            {
                SerializedProperty clips = o.FindProperty("<Clips>k__BackingField");
                clips.arraySize = guids.Length;
                for (int i = 0; i < guids.Length; i++)
                    clips.GetArrayElementAtIndex(i).objectReferenceValue =
                        AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(guids[i]));
                o.FindProperty("<Volume>k__BackingField").floatValue = 0.45f;
                o.FindProperty("<PitchRange>k__BackingField").vector2Value = new Vector2(0.92f, 1.08f);
            });
            return cue;
        }

        private static void SetupCharacters(Transform root)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(C4CharacterDresser.ModelPath);
            if (model == null) { Debug.LogError("[Jam Setup] İnsan modeli yok: " + C4CharacterDresser.ModelPath); return; }
            C4CharacterDresser.BeginBatch();

            Transform player = root.Find("Player");
            if (player != null) C4CharacterDresser.Dress(player, model, null, shadowsOnly: true, bob: false, tag: "Player");

            Transform target = root.Find("TargetGirl");
            if (target != null)
                C4CharacterDresser.Dress(target, model, new Color(0.85f, 0.22f, 0.25f), shadowsOnly: false, bob: true, tag: "Target");

            C4CharacterDresser.BeginBatch();
            GameObject shadow = PrefabUtility.LoadPrefabContents(ShadowPrefabPath);
            C4CharacterDresser.Dress(shadow.transform, model, new Color(0.55f, 0.62f, 0.72f), shadowsOnly: false, bob: true, tag: "Shadow");
            PrefabUtility.SaveAsPrefabAsset(shadow, ShadowPrefabPath);
            PrefabUtility.UnloadPrefabContents(shadow);

            // Prefab yeniden kaydedilince sahnedeki bağlantı boş kalabiliyor: kaydediciye yeniden bağla.
            var replay = AssetDatabase.LoadAssetAtPath<C4ShadowReplay>(ShadowPrefabPath);
            Transform rec = root.Find("ShadowRecorder");
            if (rec != null && rec.TryGetComponent(out C4ShadowRecorder recorder))
                Wire(recorder, o => o.FindProperty("shadowPrefab").objectReferenceValue = replay);
        }

        private static void Wire(UnityEngine.Object target, Action<SerializedObject> fill)
        {
            var so = new SerializedObject(target);
            fill(so);
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
