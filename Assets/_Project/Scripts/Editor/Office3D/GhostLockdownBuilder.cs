using System.Collections.Generic;
using System.Linq;
using Jam.Core.State;
using Jam.Editor.Setup;
using Jam.Office3D.Director;
using Jam.Office3D.Ghost;
using Jam.Office3D.Interactables;
using Jam.Office3D.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using L = Jam.Editor.Office3D.PS1MaterialLibrary;
using P = Jam.Editor.Office3D.OfficePalette;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Jam > Setup > 25: hayalet gelince oda kilitlenir. Mesai işleri bitince (A2_C1_Ready) koridora açılan çift kapı çarparak
    /// kapanır ve oyun boyunca kapalı kalır; sağdaki kırmızı lambalı kapı baştan kilitlidir (ikisi de [E] ile zorlanır).
    /// Kaset 1 bitene kadar ışıklar söner, kırmızı acil lambalar yanar, uğultu çalar, hayalet oda köşelerinde de belirir.
    /// Hayaletin kutusundaki kasetler kalkar, saklı kasetlerin parlaması kısılır. 18, 23 ve 24'ten sonra çalıştır; tekrar güvenli.
    /// </summary>
    internal static class GhostLockdownBuilder
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";
        private const string GroupName = "Lockdown";
        private const string SlamClip = "Assets/ThirdParty/Kenney_ImpactSounds/Audio/impactWood_heavy_000.ogg";
        private const string RattleClip = "Assets/ThirdParty/Kenney_ImpactSounds/Audio/impactMetal_light_002.ogg";
        private const string DroneClip = JamSetupPaths.Root + "/Audio/Ambience/AMB_GhostDrone.wav";
        private const string LockedConversation = "a2_door_locked";
        private const string DoorPrompt = "[E] Kapıyı aç";

        private const float DoorZ = -2.05f;
        private const float DoorHalfWidth = 1.17f;
        private const float DoorHeight = 2.8f;
        private static readonly Color EmergencyRed = new Color(1f, 0.1f, 0.06f);
        private static readonly Vector3[] EmergencyLamps = { new Vector3(-7.9f, 2.6f, 1f), new Vector3(7.9f, 2.6f, 7f), new Vector3(0f, 2.75f, 9.9f), new Vector3(0f, 2.75f, -1.9f) };
        private static readonly Vector3[] RoomSpawns = { new Vector3(-7.2f, 0f, 9.2f), new Vector3(7.2f, 0f, -1.4f), new Vector3(-7.3f, 0f, -1.3f), new Vector3(3.2f, 0f, 9.4f) };
        private static readonly Vector3 RoomCenter = new Vector3(0f, 0f, 4f);

        [MenuItem(JamSetupUtil.MenuRoot + "25 - Hayalet Kilidi (Kapilar + Korku)", priority = 125)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Act1Assets a = Act1Assets.Load();
            if (a == null) return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject sceneRoot = PlayerRigBuilder.Find(scene, null, "OfficeSceneRoot");
            Transform officeRoot = sceneRoot != null ? sceneRoot.transform.Find("OfficeRoot") : null;
            CharacterController player = sceneRoot != null ? sceneRoot.GetComponentsInChildren<CharacterController>(true).FirstOrDefault() : null;
            Transform cassette1 = officeRoot != null ? officeRoot.Find("Graybox/GB_Cassette1") : null;
            if (officeRoot == null || player == null || cassette1 == null)
            {
                JamSetupUtil.Error("Office_3D'de OfficeRoot, Player ya da Graybox/GB_Cassette1 yok. Önce 13, 16 ve 18.");
                return;
            }
            int interactableLayer = cassette1.gameObject.layer;

            Transform old = officeRoot.Find(GroupName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            Transform group = OfficeDressingBuilder.Group(officeRoot, GroupName);

            BuildFrontDoors(group, player.transform, interactableLayer, a);
            LockSideDoor(officeRoot, interactableLayer, a);
            BuildAtmosphere(group, a);
            DimForLockdown(officeRoot);
            HauntRoom(sceneRoot.transform);
            StripGhostCassettes(sceneRoot.transform);
            Material glow = AssetDatabase.LoadAssetAtPath<Material>(L.MaterialFolder + "/M_PS1_HiddenCassette.mat");
            if (glow != null)
            {
                glow.SetColor("_EmissionColor", P.Hdr(P.Amber, 0.1f));
                EditorUtility.SetDirty(glow);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            JamSetupUtil.Log("Hayalet kilidi kuruldu: çift kapı (A2_C1_Ready'de çarpar), kilitli yan kapı, acil ışık + uğultu, odada hayalet noktaları.");
        }

        private static void BuildFrontDoors(Transform group, Transform player, int layer, Act1Assets a)
        {
            Transform doors = OfficeDressingBuilder.Group(group, "FrontDoors");
            doors.position = new Vector3(0f, 0f, DoorZ);
            Material slab = Act1Props.DoorMetal;
            Material metal = OfficeMaterials.Get("Metal");
            Box(doors, "Header", new Vector3(0f, 2.93f, DoorZ), new Vector3(2.5f, 0.16f, 0.12f), metal);

            var leaves = new List<Transform>();
            foreach (float side in new[] { -1f, 1f })
            {
                var hinge = new GameObject(side < 0f ? "Hinge_L" : "Hinge_R").transform;
                hinge.SetParent(doors, false);
                hinge.position = new Vector3(side * DoorHalfWidth, 0f, DoorZ);
                Vector3 slabCenter = new Vector3(-side * DoorHalfWidth * 0.5f, DoorHeight * 0.5f, 0f);
                GameObject panel = Box(hinge, "Panel", hinge.position + slabCenter, new Vector3(DoorHalfWidth - 0.01f, DoorHeight, 0.06f), slab, true);
                Box(hinge, "Handle", hinge.position + new Vector3(-side * (DoorHalfWidth - 0.12f), 1.05f, 0.05f), new Vector3(0.03f, 0.22f, 0.04f), metal);
                Box(hinge, "Kick", hinge.position + new Vector3(-side * DoorHalfWidth * 0.5f, 0.15f, 0.035f), new Vector3(DoorHalfWidth - 0.1f, 0.25f, 0.01f), metal);
                AddLockedDoor(panel, layer, a, StoryBeat.A2_C1_Ready, StoryBeat.None);
                leaves.Add(hinge);
            }

            var door = doors.gameObject.AddComponent<LockdownDoor>();
            var so = new SerializedObject(door);
            S04Wire.Ref(so, "timeline", a.Timeline);
            S04Wire.Ref(so, "beatChanged", a.BeatChanged);
            S04Wire.Enum(so, "closeFrom", (int)StoryBeat.A2_C1_Ready);
            S04Wire.Enum(so, "openFrom", (int)StoryBeat.None);
            S04Wire.Refs(so, "leaves", leaves.Cast<Object>().ToList());
            SerializedProperty yaw = so.FindProperty("openYaw");
            yaw.arraySize = 2;
            yaw.GetArrayElementAtIndex(0).floatValue = 90f;  // sol kanat koridora (−Z) açılır
            yaw.GetArrayElementAtIndex(1).floatValue = -90f;
            S04Wire.Ref(so, "player", player);
            so.FindProperty("insideDirection").vector3Value = Vector3.forward;
            S04Wire.Ref(so, "slamSource", Source(doors, "Aud_Slam", new Vector3(0f, 1.5f, DoorZ + 0.5f), SlamClip, false, 0.5f, 1f));
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void LockSideDoor(Transform officeRoot, int layer, Act1Assets a)
        {
            Transform slab = officeRoot.Find("ENV_Office/Props/OfficeDoor/Slab") ?? officeRoot.Find("Graybox/GB_OfficeDoor");
            if (slab == null)
            {
                JamSetupUtil.Warn("Kırmızı lambalı kapı (OfficeDoor/Slab) yok; yan kapı kilitlenmedi.");
                return;
            }
            if (slab.GetComponent<Collider>() == null) slab.gameObject.AddComponent<BoxCollider>();
            if (slab.TryGetComponent(out LockedDoorInteractable existing)) Object.DestroyImmediate(existing);
            AddLockedDoor(slab.gameObject, layer, a, StoryBeat.A1_Elevator, StoryBeat.A3_Confrontation);
        }

        private static void AddLockedDoor(GameObject panel, int layer, Act1Assets a, StoryBeat from, StoryBeat until)
        {
            panel.layer = layer;
            var locked = panel.AddComponent<LockedDoorInteractable>();
            var so = new SerializedObject(locked);
            S04Wire.Str(so, "prompt", DoorPrompt);
            so.FindProperty("punchStrength").floatValue = 0.015f;
            S04Wire.Ref(so, "timeline", a.Timeline);
            S04Wire.Enum(so, "lockedFrom", (int)from);
            S04Wire.Enum(so, "lockedUntil", (int)until);
            S04Wire.Ref(so, "dialogueRequested", a.DialogueRequested);
            S04Wire.Str(so, "conversationId", LockedConversation);
            S04Wire.Ref(so, "rattleSource", Source(panel.transform, "Aud_Rattle", panel.transform.position, RattleClip, false, 0.8f, 0.9f));
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void BuildAtmosphere(Transform group, Act1Assets a)
        {
            GameObject atmosphere = OfficeDressingBuilder.Group(group, "Atmosphere").gameObject;
            Material bulb = L.Glow("EmergencyRed", EmergencyRed, 3f);
            for (int i = 0; i < EmergencyLamps.Length; i++)
            {
                Light light = Act1Props.PointLight(atmosphere.transform, $"Emergency_{i}", EmergencyLamps[i] + Vector3.down * 0.15f, EmergencyRed, 6.5f, 2.2f);
                GameObject lamp = Box(atmosphere.transform, $"EmergencyLamp_{i}", EmergencyLamps[i], new Vector3(0.22f, 0.1f, 0.22f), bulb);
                if (i != 1) continue;
                var flicker = light.gameObject.AddComponent<FluorescentFlicker>();
                var fso = new SerializedObject(flicker);
                S04Wire.Ref(fso, "targetLight", light);
                S04Wire.Refs(fso, "tubes", new List<Object> { lamp.GetComponent<Renderer>() });
                fso.FindProperty("steadySeconds").vector2Value = new Vector2(0.6f, 3f);
                fso.ApplyModifiedPropertiesWithoutUndo();
            }
            AudioSource drone = Source(atmosphere.transform, "Aud_Drone", RoomCenter + Vector3.up * 1.5f, DroneClip, true, 0f, 0.55f);
            drone.playOnAwake = true;

            var vis = group.gameObject.AddComponent<BeatVisibility>();
            var so = new SerializedObject(vis);
            S04Wire.Ref(so, "timeline", a.Timeline);
            S04Wire.Ref(so, "beatChanged", a.BeatChanged);
            S04Wire.Enum(so, "showFrom", (int)StoryBeat.A2_C1_Ready);
            S04Wire.Enum(so, "hideFrom", (int)StoryBeat.A2_C1_Return);
            S04Wire.Refs(so, "targets", new List<Object> { atmosphere });
            so.ApplyModifiedPropertiesWithoutUndo();
            atmosphere.SetActive(false);
        }

        /// <summary>BeatLightPreset'e "hayalet geldi" basamağı: Kaset 1 bitene kadar ofis ışıkları neredeyse söner.</summary>
        private static void DimForLockdown(Transform officeRoot)
        {
            Transform lighting = officeRoot.Find("Lighting");
            if (lighting == null || !lighting.TryGetComponent(out BeatLightPreset preset))
            {
                JamSetupUtil.Warn("Lighting/BeatLightPreset yok; ışık kararması eklenmedi.");
                return;
            }
            var so = new SerializedObject(preset);
            SerializedProperty steps = so.FindProperty("steps");
            int index = -1;
            for (int i = 0; i < steps.arraySize; i++)
                if (steps.GetArrayElementAtIndex(i).FindPropertyRelative("fromBeat").intValue == (int)StoryBeat.A2_C1_Ready) index = i;
            if (index < 0)
            {
                index = steps.arraySize;
                steps.arraySize++;
            }
            SerializedProperty step = steps.GetArrayElementAtIndex(index);
            step.FindPropertyRelative("fromBeat").intValue = (int)StoryBeat.A2_C1_Ready;
            step.FindPropertyRelative("color").colorValue = new Color(0.55f, 0.65f, 0.9f);
            step.FindPropertyRelative("intensityScale").floatValue = 0.12f;
            step.FindPropertyRelative("warmWeight").floatValue = 0f;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Kapı kapanınca koridor görünmez; hayalet odanın köşelerinde de belirsin ve daha sık gelsin.</summary>
        private static void HauntRoom(Transform sceneRoot)
        {
            GhostHaunting haunting = sceneRoot.GetComponentsInChildren<GhostHaunting>(true).FirstOrDefault();
            Transform spots = haunting != null ? haunting.transform.Find("Spots") : null;
            if (spots == null)
            {
                JamSetupUtil.Warn("GhostHaunting / Spots yok; odaya hayalet noktası eklenmedi (önce 16).");
                return;
            }
            var so = new SerializedObject(haunting);
            SerializedProperty list = so.FindProperty("spawnPoints");
            var points = new List<Object>();
            for (int i = 0; i < list.arraySize; i++)
            {
                Object p = list.GetArrayElementAtIndex(i).objectReferenceValue;
                if (p != null && !p.name.StartsWith("Spawn_Room")) points.Add(p);
            }
            for (int i = 0; i < RoomSpawns.Length; i++)
            {
                string spotName = $"Spawn_Room{i + 1}";
                Transform spot = spots.Find(spotName) ?? new GameObject(spotName).transform;
                spot.SetParent(spots, false);
                Vector3 look = RoomCenter - RoomSpawns[i];
                look.y = 0f;
                spot.SetPositionAndRotation(RoomSpawns[i], Quaternion.LookRotation(look));
                points.Add(spot);
            }
            S04Wire.Refs(so, "spawnPoints", points);
            so.FindProperty("intervalSeconds").vector2Value = new Vector2(6f, 13f);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Hayalet kasetleri getirmez: elindeki kutu ve içindeki kasetler kaldırılır.</summary>
        private static void StripGhostCassettes(Transform sceneRoot)
        {
            foreach (Transform t in sceneRoot.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("BoxCassette") || t.name == "CarriedBox").ToArray())
            {
                if (t != null && t.parent != null && t.parent.name == "Figure") Object.DestroyImmediate(t.gameObject);
            }
        }

        private static GameObject Box(Transform parent, string name, Vector3 center, Vector3 size, Material material, bool collider = false)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.position = center;
            go.transform.localScale = size;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            return go;
        }

        private static AudioSource Source(Transform parent, string name, Vector3 position, string clipPath, bool loop, float spatial, float volume)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            var src = go.AddComponent<AudioSource>();
            src.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(clipPath);
            if (src.clip == null) JamSetupUtil.Warn($"Ses yok: {clipPath}");
            src.playOnAwake = false;
            src.loop = loop;
            src.spatialBlend = spatial;
            src.volume = volume;
            return src;
        }
    }
}
