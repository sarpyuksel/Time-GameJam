using System.Linq;
using Jam.Editor.Setup;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using L = Jam.Editor.Office3D.PS1MaterialLibrary;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Jam > Setup > 23: Perde 1 referans görsellerine yaklaştırır. ENV_Office'e (Act1Ref grubu) ahşap asansör, kat göstergesi,
    /// koridor kapıları, çıkış tabelası, yangın tüpü, saatli sütun (01:29 saati sütuna taşınır), mühür, otomat kutuları,
    /// kutuda kasetler, kırmızı lambalı kapı paneli; yeni masalara tüplü monitör ve çekmece. Sahneye otomat/kapı ışıkları ve
    /// kutu taşıyan yarı saydam hayalet. 18 ve 19'dan sonra çalıştır; tekrar çalıştırmak güvenli.
    /// </summary>
    internal static class Act1ReferenceBuilder
    {
        internal const string GroupName = "Act1Ref";
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";
        private const string PrefabPath = JamSetupPaths.Root + "/Prefabs/Environment/ENV_Office.prefab";
        private const string GhostMaterialPath = JamSetupPaths.Root + "/Settings/Rendering/PS1/Materials/M_GhostFigure.mat";

        private static readonly Vector3 PillarCenter = new Vector3(0f, 1.5f, 5.9f);
        private static readonly Vector3 PillarSize = new Vector3(1.3f, 3f, 0.9f);
        private static readonly Color GhostTint = new Color(0.7f, 0.85f, 1f, 0.42f);
        private static readonly Vector3[] DecoyCassettes = { new Vector3(-0.12f, 0f, -0.07f), new Vector3(0.12f, 0.01f, 0.06f), new Vector3(-0.09f, 0.02f, 0.08f), new Vector3(0.1f, 0.015f, -0.08f) };

        [MenuItem(JamSetupUtil.MenuRoot + "23 - Perde 1 Referans Esyalari", priority = 123)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!DressPrefab(out Vector3 vendingGlow)) return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject sceneRoot = PlayerRigBuilder.Find(scene, null, "OfficeSceneRoot");
            Transform officeRoot = sceneRoot != null ? sceneRoot.transform.Find("OfficeRoot") : null;
            if (officeRoot == null)
            {
                JamSetupUtil.Error("Office_3D'de OfficeSceneRoot/OfficeRoot yok.");
                return;
            }
            Transform old = officeRoot.Find(GroupName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            Transform lights = OfficeDressingBuilder.Group(officeRoot, GroupName);
            Act1Props.PointLight(lights, "Light_Vending", vendingGlow + new Vector3(0.7f, 0f, 0f), new Color(0.75f, 0.9f, 1f), 3.2f, 1.4f);
            Act1Props.PointLight(lights, "Light_RedDoor", new Vector3(7.3f, 2.3f, 3f), new Color(1f, 0.15f, 0.1f), 3.5f, 1.3f);
            DressGhost(sceneRoot.transform);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            JamSetupUtil.Log("Perde 1 referans eşyaları kuruldu (asansör, koridor, sütun saat, otomat, kırmızı kapı, tüplü monitörler, kutulu hayalet).");
        }

        private static bool DressPrefab(out Vector3 vendingGlow)
        {
            vendingGlow = new Vector3(-7.15f, 1.2f, 8.7f);
            if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) == null)
            {
                JamSetupUtil.Error($"{PrefabPath} yok. Önce 14 ve 18.");
                return false;
            }
            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                Transform old = root.transform.Find(GroupName);
                if (old != null) Object.DestroyImmediate(old.gameObject);
                Transform g = OfficeDressingBuilder.Group(root.transform, GroupName);

                Act1Props.Elevator(OfficeDressingBuilder.Group(g, "Elevator"));
                Act1Props.FloorIndicator(g, "FloorInside", new Vector3(0f, 2.33f, -10.06f), -1f);
                Act1Props.FloorIndicator(g, "FloorOutside", new Vector3(0f, 2.33f, -9.94f), 1f);
                Act1Props.CorridorDoor(g, "CorrDoor_L1", -1f, -7.9f);
                Act1Props.CorridorDoor(g, "CorrDoor_L2", -1f, -4.6f);
                Act1Props.CorridorDoor(g, "CorrDoor_R1", 1f, -6.6f);
                Act1Props.CorridorDoor(g, "CorrDoor_R2", 1f, -3.7f);
                Act1Props.ExitSign(g, new Vector3(0f, 2.6f, -2.4f));
                Act1Props.Extinguisher(g, new Vector3(-1.1f, 0f, -5.7f), -1f);
                Act1Props.Pillar(g, PillarCenter, PillarSize);
                MoveClockToPillar(root.transform);
                Act1Props.Stamp(g, new Vector3(-0.15f, 0.75f, 2.2f));
                Act1Props.AlarmPanel(g, new Vector3(7.98f, 1.3f, 2.2f));

                Transform glow = Descendant(root.transform.Find("Props/Vending"), "Glow");
                if (glow != null) vendingGlow = glow.position;
                Act1Props.VendingCans(g, vendingGlow);
                CassettesInBox(g, root.transform.Find("Props/Box2"));
                CrtDesks(root.transform.Find("Expansion/Props"));

                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                return true;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // Saat grubu (çerçeve + plaka + segmentler) olduğu gibi sütunun odaya bakan yüzüne taşınır; bağlantılar bozulmaz.
        private static void MoveClockToPillar(Transform root)
        {
            Transform clock = root.Find("WallClock");
            Transform bezel = clock != null ? clock.Find("Bezel") : null;
            if (bezel == null)
            {
                Debug.LogWarning("[Jam] WallClock/Bezel bulunamadı; saat taşınmadı.");
                return;
            }
            float depth = bezel.GetComponent<MeshFilter>().sharedMesh.bounds.size.z;
            var target = new Vector3(PillarCenter.x, bezel.position.y, PillarCenter.z - PillarSize.z * 0.5f - depth * 0.5f);
            clock.position += target - bezel.position;
        }

        private static void CassettesInBox(Transform parent, Transform box)
        {
            if (box == null) return;
            Bounds b = OfficeDressingBuilder.WorldBounds(box.gameObject);
            Transform g = OfficeDressingBuilder.Group(parent, "BoxCassettes");
            Material shell = L.Flat("CassetteShell", new Color(0.12f, 0.12f, 0.14f));
            for (int i = 0; i < DecoyCassettes.Length; i++)
            {
                Vector3 p = new Vector3(b.center.x, b.max.y - 0.09f, b.center.z) + DecoyCassettes[i];
                GameObject c = OfficeDressingBuilder.Box(g, $"Cassette{i}", p, new Vector3(0.14f, 0.035f, 0.09f), "Housing", false);
                c.transform.rotation = Quaternion.Euler(i * 9f - 12f, i * 37f, i % 2 == 0 ? 18f : -14f);
                c.GetComponent<MeshRenderer>().sharedMaterial = shell;
            }
        }

        // Yeni masalara bej tüplü monitör + çekmece dolabı; Kenney düz ekranı gizlenir (tutucu yerinde kalır).
        private static void CrtDesks(Transform props)
        {
            if (props == null) return;
            foreach (Transform t in props.Cast<Transform>().ToArray())
            {
                if (t.name.StartsWith("Monitor"))
                {
                    Transform visual = t.Find(OfficeDressingBuilder.VisualName);
                    if (visual != null) visual.gameObject.SetActive(false);
                    Transform oldCrt = t.Find("CRT");
                    if (oldCrt != null) Object.DestroyImmediate(oldCrt.gameObject);
                    Act1Props.Crt(t);
                }
                else if (t.name.StartsWith("Desk"))
                {
                    Transform oldPed = t.Find("Pedestal");
                    if (oldPed != null) Object.DestroyImmediate(oldPed.gameObject);
                    Act1Props.Pedestal(t, "Pedestal", t.position + t.rotation * new Vector3(0.5f, 0f, 0.05f));
                }
            }
        }

        private static void DressGhost(Transform sceneRoot)
        {
            Transform visual = sceneRoot.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "GhostVisual");
            var suit = AssetDatabase.LoadAssetAtPath<GameObject>(CorridorHorrorBuilder.SuitModel);
            if (visual == null || suit == null)
            {
                Debug.LogWarning("[Jam] GhostVisual ya da takım elbise modeli yok; hayalet giydirilmedi (önce 16).");
                return;
            }
            Transform capsule = visual.Find("GB_Ghost");
            if (capsule != null) capsule.GetComponent<Renderer>().enabled = false;
            Transform old = visual.Find("Figure");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var figure = new GameObject("Figure").transform;
            figure.SetParent(visual, false);
            bool wasActive = visual.gameObject.activeSelf;
            visual.gameObject.SetActive(true); // kapalı objede renderer sınırları boş döner; ölçek için kısa süre aç
            CorridorHorrorBuilder.SuitFigure(figure, suit, CorridorHorrorBuilder.TransparentMaterial(GhostMaterialPath, GhostTint));
            visual.gameObject.SetActive(wasActive);

            Material cardboard = L.Flat("Cardboard", new Color(0.8f, 0.58f, 0.34f));
            Act1Props.Local(figure, "CarriedBox", new Vector3(0f, 1.0f, 0.3f), new Vector3(0.46f, 0.3f, 0.34f), cardboard);
            for (int i = 0; i < 3; i++)
                Act1Props.Local(figure, $"BoxCassette{i}", new Vector3(-0.12f + i * 0.12f, 1.18f, 0.3f + (i - 1) * 0.04f), new Vector3(0.1f, 0.07f, 0.02f), OfficeMaterials.Get("Housing"));
        }

        private static Transform Descendant(Transform root, string name) =>
            root == null ? null : root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name);
    }
}
