using Jam.Core.State;
using Jam.Editor.Setup;
using Jam.Office3D.Director;
using Jam.Office3D.Ghost;
using Jam.Office3D.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Jam > Setup > 19: koridoru korku sahnesine çevirir. Her armatürün altında kısa menzilli ayrı lamba (aralar kapkara),
    /// her biri farklı ritimde titrer; asansör/koridorda koyu, odada aydınlık ortam ışığı (AmbientZone); koridorun ucunda
    /// A1_Elevator–A1_Coworker boyunca duran, yaklaşınca kaybolan yarı saydam siluet (CorridorApparition). 18'den sonra çalıştır.
    /// </summary>
    internal static class CorridorHorrorBuilder
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";
        private const string BeatChangedPath = JamSetupPaths.Events + "/EVT_BeatChanged.asset";
        internal const string SuitModel = "Assets/ThirdParty/Sketchfab_ManInSuit/source/suit_character.fbx";
        private const string GhostMaterialPath = JamSetupPaths.Root + "/Settings/Rendering/PS1/Materials/M_CorridorApparition.mat";

        private static readonly float[] LampZ = { -8.5f, -6f, -3.5f };
        private const float LampY = 2.7f;
        private const float LampRange = 2.8f;
        private const float LampIntensity = 1.2f;
        private const float CorridorFog = 0.09f;
        private static readonly Color DarkAmbient = new Color(0.05f, 0.06f, 0.08f);

        // (sabit kalma süresi, söndürme sayısı, söndürme süresi, sönükken tüp parlaklığı): üçü de farklı bozuk.
        private static readonly (Vector2 steady, Vector2Int blinks, Vector2 blink, float off)[] Flickers =
        {
            (new Vector2(4f, 10f), new Vector2Int(1, 3), new Vector2(0.04f, 0.1f), 0.1f),
            (new Vector2(1.5f, 5f), new Vector2Int(2, 5), new Vector2(0.05f, 0.25f), 0.04f),
            (new Vector2(0.3f, 2.2f), new Vector2Int(3, 9), new Vector2(0.03f, 0.18f), 0.02f),
        };

        private static readonly Vector3 ApparitionPosition = new Vector3(0.85f, 0f, -2.7f);
        private const float BodyHeight = 1.55f; // modelin kafası yok: gövde omza kadar, baş ayrıca eklenir
        private static readonly Color GhostTint = new Color(0.62f, 0.76f, 0.92f, 0.2f);

        [MenuItem(JamSetupUtil.MenuRoot + "19 - Koridor Korkusu (Isik + Siluet)", priority = 119)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject sceneRoot = PlayerRigBuilder.Find(scene, null, "OfficeSceneRoot");
            Transform officeRoot = sceneRoot != null ? sceneRoot.transform.Find("OfficeRoot") : null;
            Transform lights = officeRoot != null ? officeRoot.Find("Lights") : null;
            Transform lighting = officeRoot != null ? officeRoot.Find("Lighting") : null;
            Transform env = officeRoot != null ? officeRoot.Find("ENV_Office") : null;
            if (lights == null || lighting == null || env == null)
            {
                JamSetupUtil.Error("Office_3D'de OfficeRoot/Lights, Lighting veya ENV_Office yok. Önce 14 ve 18.");
                return;
            }

            Light[] lamps = CorridorLamps(lights);
            for (int i = 0; i < lamps.Length; i++) Flicker(lighting, i, lamps[i], env.Find($"Fixtures/Fixture_Corridor{i + 1}"));
            OfficeExpandLighting.WirePreset(officeRoot, lights);
            Zones(lighting.Find("FogZones"));
            Apparition(officeRoot);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            JamSetupUtil.Log("Koridor korkusu kuruldu: 3 titrek lamba, karanlık aralar, koridor ucunda siluet.");
        }

        private static Light[] CorridorLamps(Transform lights)
        {
            Transform template = lights.Find("GB_Light_Corridor");
            var lamps = new Light[LampZ.Length];
            for (int i = 0; i < LampZ.Length; i++)
            {
                string name = i == 1 ? "GB_Light_Corridor" : $"GB_Light_Corridor{i + 1}";
                Transform t = lights.Find(name);
                if (t == null)
                {
                    t = Object.Instantiate(template.gameObject, lights).transform;
                    t.name = name;
                }
                t.position = new Vector3(0f, LampY, LampZ[i]);
                Light light = t.GetComponent<Light>();
                light.range = LampRange;
                light.intensity = LampIntensity;
                lamps[i] = light;
            }
            return lamps;
        }

        private static void Flicker(Transform lighting, int index, Light lamp, Transform fixture)
        {
            string name = index == 2 ? "Flicker_Corridor" : $"Flicker_Corridor{index + 1}";
            GameObject go = SetupRetroScreen.Child(lighting, name);
            var flicker = PlayerRigBuilder.GetOrAdd<FluorescentFlicker>(go);
            var so = new SerializedObject(flicker);
            so.FindProperty("targetLight").objectReferenceValue = lamp;
            SerializedProperty tubes = so.FindProperty("tubes");
            tubes.arraySize = 0;
            foreach (string tube in new[] { "TubeA", "TubeB" })
            {
                Transform t = fixture != null ? fixture.Find(tube) : null;
                if (t == null || !t.TryGetComponent(out Renderer r)) continue;
                tubes.arraySize++;
                tubes.GetArrayElementAtIndex(tubes.arraySize - 1).objectReferenceValue = r;
            }
            var f = Flickers[index];
            so.FindProperty("steadySeconds").vector2Value = f.steady;
            so.FindProperty("blinksPerBurst").vector2IntValue = f.blinks;
            so.FindProperty("blinkSeconds").vector2Value = f.blink;
            so.FindProperty("offEmission").floatValue = f.off;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Zones(Transform zones)
        {
            if (zones == null) return;
            Ambient(zones.Find("Fog_Elevator"), DarkAmbient);
            Ambient(zones.Find("Fog_Corridor"), DarkAmbient);
            Ambient(zones.Find("Fog_Room"), OfficeExpandLayout.Ambient);
            Transform corridor = zones.Find("Fog_Corridor");
            if (corridor != null && corridor.TryGetComponent(out FogZone fog))
            {
                var so = new SerializedObject(fog);
                so.FindProperty("density").floatValue = CorridorFog;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void Ambient(Transform zone, Color color)
        {
            if (zone == null) return;
            var so = new SerializedObject(PlayerRigBuilder.GetOrAdd<AmbientZone>(zone.gameObject));
            so.FindProperty("ambient").colorValue = color;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Apparition(Transform officeRoot)
        {
            Transform player = officeRoot.Find("Player");
            var suit = AssetDatabase.LoadAssetAtPath<GameObject>(SuitModel);
            if (player == null || suit == null)
            {
                JamSetupUtil.Error($"Player ya da {SuitModel} yok; siluet atlandı.");
                return;
            }
            Transform horror = SetupRetroScreen.Child(officeRoot, "CorridorHorror").transform;
            Transform old = horror.Find("Apparition");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var holder = new GameObject("Apparition");
            holder.transform.SetParent(horror, false);
            holder.transform.SetPositionAndRotation(ApparitionPosition, Quaternion.Euler(0f, 180f, 0f));
            Renderer[] renderers = SuitFigure(holder.transform, suit, TransparentMaterial(GhostMaterialPath, GhostTint));

            var so = new SerializedObject(holder.AddComponent<CorridorApparition>());
            so.FindProperty("viewer").objectReferenceValue = player;
            so.FindProperty("tint").colorValue = GhostTint;
            SerializedProperty list = so.FindProperty("renderers");
            list.arraySize = renderers.Length;
            for (int i = 0; i < renderers.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = renderers[i];
            so.ApplyModifiedPropertiesWithoutUndo();

            Window(horror, holder);
        }

        // A1_Elevator'dan (asansör kapısı açılınca görülür) A1_Chores'a kadar sahnede.
        private static void Window(Transform horror, GameObject target)
        {
            var vis = PlayerRigBuilder.GetOrAdd<BeatVisibility>(SetupRetroScreen.Child(horror, "ApparitionWindow"));
            var so = new SerializedObject(vis);
            so.FindProperty("timeline").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TimelineStateSO>(JamSetupPaths.TimelineState);
            so.FindProperty("beatChanged").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Jam.Core.Events.StoryBeatEventSO>(BeatChangedPath);
            so.FindProperty("showFrom").intValue = (int)StoryBeat.A1_Elevator;
            so.FindProperty("hideFrom").intValue = (int)StoryBeat.A1_Elevator; // kapalı: hayalet ilk kez görevler bitince gelir (Jam > Setup > 26)
            SerializedProperty targets = so.FindProperty("targets");
            targets.arraySize = 1;
            targets.GetArrayElementAtIndex(0).objectReferenceValue = target;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Takım elbiseli insan figürü (kafasız model + boyun + baş), tüm parçalar tek malzemeyle; ayak ucu tutucuda.</summary>
        internal static Renderer[] SuitFigure(Transform holder, GameObject suit, Material material)
        {
            Vector3 feet = holder.position;
            Transform visual = OfficeDressingBuilder.Group(holder, OfficeDressingBuilder.VisualName);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(suit, visual);
            model.transform.SetPositionAndRotation(feet, holder.rotation);
            Bounds b = OfficeDressingBuilder.WorldBounds(model);
            model.transform.localScale = Vector3.one * (b.size.y > 0.01f ? BodyHeight / b.size.y : 1f);
            b = OfficeDressingBuilder.WorldBounds(model);
            model.transform.position += feet - new Vector3(b.center.x, b.min.y, b.center.z);
            Vector3 neck = feet + Vector3.up * (BodyHeight + 0.02f);
            Part(model.transform, PrimitiveType.Cylinder, "Neck", neck + Vector3.up * 0.02f, new Vector3(0.1f, 0.05f, 0.1f));
            Part(model.transform, PrimitiveType.Sphere, "Head", neck + Vector3.up * 0.14f, new Vector3(0.18f, 0.23f, 0.2f));
            Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
            foreach (Renderer r in renderers)
            {
                var mats = new Material[r.sharedMaterials.Length];
                for (int i = 0; i < mats.Length; i++) mats[i] = material;
                r.sharedMaterials = mats;
                r.shadowCastingMode = ShadowCastingMode.Off;
            }
            return renderers;
        }

        private static void Part(Transform parent, PrimitiveType type, string name, Vector3 worldPos, Vector3 worldSize)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.position = worldPos;
            go.transform.localScale = worldSize;
            go.transform.SetParent(parent, true);
        }

        /// <summary>URP Unlit, saydam (alfa karışımlı) malzeme; varsa rengi güncellenir.</summary>
        internal static Material TransparentMaterial(string path, Color color)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null)
            {
                m.SetColor("_BaseColor", color);
                EditorUtility.SetDirty(m);
                return m;
            }
            m = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = System.IO.Path.GetFileNameWithoutExtension(path) };
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.SetColor("_BaseColor", color);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }
    }
}
