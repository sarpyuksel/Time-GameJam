using System;
using System.IO;
using Jam.Cassettes2D.C4;
using Jam.Core.Data;
using Jam.Core.Events;
using Jam.Core.State;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Jam.Cassettes2D.Setup
{
    /// <summary>
    /// Jam > Setup > 20 - Kaset 4 Sahnesini Kur. GardenEscape bahçesini Cassette_4.unity olarak üretir.
    /// Yalnız YENİ dosya yazar; sahne, prefab ya da CAS_4 varsa dokunmaz. Build Settings'e EKLEMEZ (Core onayından sonra).
    /// </summary>
    internal static class SetupKaset4
    {
        private const string Root = "Assets/_Project";
        private const string ScenePath = Root + "/Scenes/Cassette_4.unity";
        private const string AssetDir = Root + "/Prefabs/Cassettes2D/C4";
        private const string ShadowPrefabPath = AssetDir + "/PF_C4Shadow.prefab";
        private const string CasPath = Root + "/ScriptableObjects/Cassettes/CAS_4_Ghost.asset";
        private const string ControlsPath = Root + "/Settings/Input/Controls_3D.inputactions";
        private const string CompletedPath = Root + "/ScriptableObjects/Events/EVT_CassetteCompleted.asset";
        private const string DialoguePath = Root + "/Data/Dialogue/_placeholder_c4.json";
        private const string ConversationId = "c4_ghost_end";
        private const string InputLockPath = Root + "/ScriptableObjects/State/InputLock.asset";

        [MenuItem("Jam/Setup/20 - Kaset 4 Sahnesini Kur", priority = 220)]
        public static void Run()
        {
            if (AssetDatabase.LoadMainAssetAtPath(ScenePath) != null)
            {
                Debug.LogWarning("[Jam Setup] Cassette_4.unity zaten var; dokunulmadı.");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var move = LoadAction("Move");
            var look = LoadAction("Look");
            var completed = AssetDatabase.LoadAssetAtPath<CassetteEventSO>(CompletedPath);
            var inputLock = AssetDatabase.LoadAssetAtPath<InputLockSO>(InputLockPath);
            if (move == null || look == null || completed == null || inputLock == null)
            {
                Debug.LogError("[Jam Setup] Eksik: Controls_3D Move/Look, EVT_CassetteCompleted ya da InputLock. Önce 1-8 numaralı kurulumları çalıştır.");
                return;
            }

            EnsureFolder(AssetDir);
            Material ground = Mat("C4_Ground", new Color(0.36f, 0.62f, 0.34f));
            Material fence = Mat("C4_Fence", new Color(0.45f, 0.32f, 0.18f));
            Material target = Mat("C4_Target", new Color(0.95f, 0.35f, 0.62f));
            Material shadowMat = Mat("C4_Shadow", new Color(0.55f, 0.82f, 0.95f));
            Material playerMat = Mat("C4_Player", new Color(0.20f, 0.45f, 0.95f));

            C4ShadowReplay shadowPrefab = BuildShadowPrefab(shadowMat);
            CassetteDefinitionSO cassette = EnsureCassetteAsset();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.62f, 0.68f, 0.62f);

            GameObject root = new GameObject("C4_Root");

            GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
            plane.name = "GardenGround";
            plane.transform.SetParent(root.transform);
            plane.transform.localScale = new Vector3(1.6f, 1f, 1.6f);
            plane.GetComponent<Renderer>().sharedMaterial = ground;

            Fence(root, "FenceNorth", new Vector3(0f, 0.5f, 8.1f), new Vector3(16.4f, 1f, 0.2f), fence);
            Fence(root, "FenceSouth", new Vector3(0f, 0.5f, -8.1f), new Vector3(16.4f, 1f, 0.2f), fence);
            Fence(root, "FenceEast", new Vector3(8.1f, 0.5f, 0f), new Vector3(0.2f, 1f, 16.4f), fence);
            Fence(root, "FenceWest", new Vector3(-8.1f, 0.5f, 0f), new Vector3(0.2f, 1f, 16.4f), fence);

            var lightGo = new GameObject("Directional Light");
            lightGo.transform.SetParent(root.transform);
            lightGo.transform.rotation = Quaternion.Euler(52f, -30f, 0f);
            Light light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            light.shadows = LightShadows.Soft;

            GameObject playerGo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerGo.name = "Player";
            playerGo.transform.SetParent(root.transform);
            playerGo.transform.position = new Vector3(0f, 1f, 0f);
            UnityEngine.Object.DestroyImmediate(playerGo.GetComponent<CapsuleCollider>());
            CharacterController cc = playerGo.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.radius = 0.5f;
            cc.center = Vector3.zero;
            cc.skinWidth = 0.08f;
            playerGo.GetComponent<Renderer>().sharedMaterial = playerMat;
            C4PlayerController player = playerGo.AddComponent<C4PlayerController>();

            var pivot = new GameObject("CameraPivot");
            pivot.transform.SetParent(playerGo.transform, false);
            pivot.transform.localPosition = new Vector3(0f, 0.7f, 0f);
            var camGo = new GameObject("C4 Camera");
            camGo.transform.SetParent(pivot.transform, false);
            Camera cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            cam.fieldOfView = 70f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 80f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.53f, 0.74f, 0.82f);

            GameObject startGo = new GameObject("StartPoint");
            startGo.transform.SetParent(root.transform);
            startGo.transform.position = new Vector3(0f, 1f, 0f);

            GameObject targetGo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            targetGo.name = "TargetGirl";
            targetGo.transform.SetParent(root.transform);
            targetGo.transform.position = new Vector3(5f, 1f, 4f);
            targetGo.GetComponent<CapsuleCollider>().isTrigger = true;
            Rigidbody tb = targetGo.AddComponent<Rigidbody>();
            tb.isKinematic = true;
            tb.useGravity = false;
            targetGo.GetComponent<Renderer>().sharedMaterial = target;
            C4Target targetCmp = targetGo.AddComponent<C4Target>();

            GameObject recGo = new GameObject("ShadowRecorder");
            recGo.transform.SetParent(root.transform);
            C4ShadowRecorder recorder = recGo.AddComponent<C4ShadowRecorder>();

            GameObject sessGo = new GameObject("Session");
            sessGo.transform.SetParent(root.transform);
            C4Session session = sessGo.AddComponent<C4Session>();

            var canvasGo = new GameObject("HudCanvas");
            canvasGo.transform.SetParent(root.transform);
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            var labelGo = new GameObject("HudLabel", typeof(RectTransform));
            labelGo.transform.SetParent(canvasGo.transform, false);
            RectTransform rt = labelGo.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(40f, -30f);
            rt.sizeDelta = new Vector2(900f, 60f);
            TextMeshProUGUI label = labelGo.AddComponent<TextMeshProUGUI>();
            label.fontSize = 36f;
            label.color = Color.white;
            C4Hud hud = canvasGo.AddComponent<C4Hud>();

            Wire(player, o =>
            {
                Set(o, "moveAction", move); Set(o, "lookAction", look);
                Set(o, "inputLock", inputLock); Set(o, "cameraPivot", pivot.transform);
            });
            Wire(recorder, o => { Set(o, "player", player); Set(o, "shadowPrefab", shadowPrefab); });
            Wire(targetCmp, o =>
            {
                Set(o, "player", player); Set(o, "cassette", cassette);
                Set(o, "cassetteCompleted", completed); Set(o, "inputLock", inputLock);
            });
            Wire(session, o =>
            {
                Set(o, "player", player); Set(o, "recorder", recorder);
                Set(o, "target", targetCmp); Set(o, "startPoint", startGo.transform);
            });
            Wire(hud, o =>
            {
                Set(o, "target", targetCmp); Set(o, "recorder", recorder);
                Set(o, "player", player); Set(o, "label", label);
            });

            AttachEndScreen(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Jam Setup] Cassette_4.unity hazır. Build Settings'e eklemek için Core talebi onaylanmalı (docs/CORE_TALEBI_K4.md).");
        }


        [MenuItem("Jam/Setup/21 - Kaset 4 Bitis Ekrani Ekle", priority = 221)]
        public static void AddEndScreenToExistingScene()
        {
            if (AssetDatabase.LoadMainAssetAtPath(ScenePath) == null)
            {
                Debug.LogError("[Jam Setup] Cassette_4.unity yok. Önce 20 numaralı menüyü çalıştır.");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            if (!AttachEndScreen(scene)) return;
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[Jam Setup] Bitiş ekranı eklendi: 10 sarılma → hayalet figürü + metin + İLERLE.");
        }

        /// <summary>Kaset sonu ekranını (hayalet portresi + JSON metni + İLERLE) kurar ve C4Target'a bağlar. Hedef sayısı 10.</summary>
        internal static bool AttachEndScreen(Scene scene)
        {
            C4Target target = null;
            GameObject rootGo = null;
            foreach (GameObject go in scene.GetRootGameObjects())
            {
                target = go.GetComponentInChildren<C4Target>(true);
                if (target != null) { rootGo = go; break; }
            }
            if (target == null)
            {
                Debug.LogError("[Jam Setup] Sahnede C4Target bulunamadı.");
                return false;
            }
            if (rootGo.GetComponentInChildren<CassetteEndScreen>(true) != null)
            {
                Debug.LogWarning("[Jam Setup] Bitiş ekranı zaten var; dokunulmadı.");
                return false;
            }

            AssetDatabase.ImportAsset(DialoguePath);
            var dialogue = AssetDatabase.LoadAssetAtPath<TextAsset>(DialoguePath);

            // K1'in hazır bitiş ekranı builder'ı CassetteGoal ister: geçici bir tane verip bağlantıdan sonra siliyoruz.
            var temp = new GameObject("TempGoal");
            temp.transform.SetParent(rootGo.transform);
            temp.AddComponent<BoxCollider2D>();
            CassetteGoal goal = temp.AddComponent<CassetteGoal>();
            K1EndScreenBuilder.Build(rootGo.transform, goal);
            UnityEngine.Object.DestroyImmediate(temp);

            CassetteEndScreen screen = rootGo.GetComponentInChildren<CassetteEndScreen>(true);
            Wire(screen, o =>
            {
                Set(o, "dialogueFile", dialogue);
                o.FindProperty("conversationId").stringValue = ConversationId;
            });
            Wire(target, o =>
            {
                Set(o, "endScreen", screen);
                o.FindProperty("requiredHugs").intValue = 10;
            });
            return true;
        }

        private static C4ShadowReplay BuildShadowPrefab(Material mat)
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(ShadowPrefabPath);
            if (existing != null) return existing.GetComponent<C4ShadowReplay>();

            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = "PF_C4Shadow";
            go.GetComponent<CapsuleCollider>().isTrigger = true;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            Rigidbody rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            go.AddComponent<C4ShadowReplay>();
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(go, ShadowPrefabPath);
            UnityEngine.Object.DestroyImmediate(go);
            return saved.GetComponent<C4ShadowReplay>();
        }

        private static CassetteDefinitionSO EnsureCassetteAsset()
        {
            var existing = AssetDatabase.LoadAssetAtPath<CassetteDefinitionSO>(CasPath);
            if (existing != null) return existing;

            var so = ScriptableObject.CreateInstance<CassetteDefinitionSO>();
            AssetDatabase.CreateAsset(so, CasPath);
            var ser = new SerializedObject(so);
            ser.FindProperty("<Id>k__BackingField").intValue = 4; // CassetteId.Ghost: Core onayına kadar enum'da adı yok
            ser.FindProperty("<SceneName>k__BackingField").stringValue = "Cassette_4";
            ser.FindProperty("<Title>k__BackingField").stringValue = "Eski Ben";
            ser.FindProperty("<CollectibleName>k__BackingField").stringValue = "";
            ser.ApplyModifiedPropertiesWithoutUndo();
            return so;
        }

        private static InputActionReference LoadAction(string actionName)
        {
            foreach (UnityEngine.Object o in AssetDatabase.LoadAllAssetsAtPath(ControlsPath))
            {
                if (o is InputActionReference r && r.action != null
                    && r.action.name == actionName && r.action.actionMap.name == "Player3D") return r;
            }
            return null;
        }

        private static void Wire(UnityEngine.Object target, Action<SerializedObject> fill)
        {
            var so = new SerializedObject(target);
            fill(so);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Set(SerializedObject so, string field, UnityEngine.Object value)
        {
            SerializedProperty p = so.FindProperty(field);
            if (p == null) throw new MissingFieldException(so.targetObject.GetType().Name + "." + field);
            p.objectReferenceValue = value;
        }

        private static void Fence(GameObject root, string name, Vector3 pos, Vector3 scale, Material m)
        {
            GameObject f = GameObject.CreatePrimitive(PrimitiveType.Cube);
            f.name = name;
            f.transform.SetParent(root.transform);
            f.transform.position = pos;
            f.transform.localScale = scale;
            f.GetComponent<Renderer>().sharedMaterial = m;
        }

        private static Material Mat(string name, Color color)
        {
            string path = AssetDir + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;

            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh) { name = name };
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Color")) m.SetColor("_Color", color);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
