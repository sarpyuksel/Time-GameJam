using System.Linq;
using Jam.Editor.Setup;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using P = Jam.Editor.Office3D.OfficePack;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Jam > Setup > 24: Perde 1 referanslarına göre ofisi CC0 ofis paketiyle (Oxygen) giydirir. Masa/sandalye/monitör/telefon/evrak
    /// tutucularının görseli paket modeliyle değişir (tutucu, collider ve bağlantılar yerinde kalır); masalara telefon, evrak, klasör,
    /// kalemlik, hesap makinesi, kasa; odaya su sebili, yazıcı, arşiv kutuları, beyaz tahta, takvim, klima, kamera, havalandırma,
    /// priz/anahtar; koridora kapılar, süpürgelik, kamera. Renkler lacivertten nötr griye çekilir, asansör sıcak ışık alır.
    /// 18, 19 ve 23'ten sonra çalıştır; tekrar çalıştırmak güvenli.
    /// </summary>
    internal static class Act1PackDressing
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";
        private const string PrefabPath = JamSetupPaths.Root + "/Prefabs/Environment/ENV_Office.prefab";
        internal const string PackVisual = "PackVisual";
        private const string Clutter = "PackClutter";
        private static readonly string[] Legacy = { "CRT", "Pedestal", PackVisual, Clutter };

        [MenuItem(JamSetupUtil.MenuRoot + "24 - Ofisi Paketle Giydir (Referans)", priority = 124)]
        public static void Run()
        {
            if (!P.Available)
            {
                JamSetupUtil.Error($"{P.Folder} yok.");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            P.ResetCache();
            Act1PackLook.Retint();
            if (!DressPrefab()) return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject sceneRoot = PlayerRigBuilder.Find(scene, null, "OfficeSceneRoot");
            Transform officeRoot = sceneRoot != null ? sceneRoot.transform.Find("OfficeRoot") : null;
            if (officeRoot == null)
            {
                JamSetupUtil.Error("Office_3D'de OfficeSceneRoot/OfficeRoot yok.");
                return;
            }
            Act1PackLook.Scene(sceneRoot.transform, officeRoot);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            JamSetupUtil.Log("Ofis paketle giydirildi: tüplü monitörler, masa telefonları, sandalyeler, evraklar, sebil, yazıcı, tahta, kamera, koridor kapıları.");
        }

        private static bool DressPrefab()
        {
            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                Transform props = root.transform.Find("Props");
                Transform expansion = root.transform.Find("Expansion/Props");
                int index = 0;
                foreach (Transform holder in Holders(props).Concat(Holders(expansion)))
                {
                    string n = holder.name;
                    if (n.StartsWith("Desk") && !n.StartsWith("DeskLamp"))
                    {
                        Bounds top = Swap(holder, "SM_Table_Type_1_001", true, 0f);
                        DeskClutter(holder, top, n, index++);
                    }
                    else if (n.StartsWith("Chair")) Swap(holder, "SM_Office_Chair_001", false, 0f);
                    else if (n.StartsWith("Monitor")) Swap(holder, "SM_CRT_Monitor_001", false, 0.1f, true);
                    else if (n == "Phone") Swap(holder, "SM_Landline_Phone", false, 0f);
                    else if (n == "Papers") Swap(holder, "SM_Paper_Pack_001", false, 0f);
                }
                Act1PackRoom.Build(OfficeDressingBuilder.Group(root.transform, "PackRoom"));
                Act1PackRoom.Corridor(OfficeDressingBuilder.Group(root.transform, "PackCorridor"));
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                return true;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static Transform[] Holders(Transform parent) =>
            parent == null ? new Transform[0] : parent.Cast<Transform>().Where(t => t.Find(OfficeDressingBuilder.VisualName) != null).ToArray();

        /// <summary>Eski görseli gizler, aynı yere (sınırlarının alt-ortası) paket modelini koyar. Dönüş: eski görselin sınırları.</summary>
        private static Bounds Swap(Transform holder, string mesh, bool fit, float forward, bool flip = false)
        {
            foreach (string legacy in Legacy)
            {
                Transform old = holder.Find(legacy);
                if (old != null) Object.DestroyImmediate(old.gameObject);
            }
            GameObject visual = holder.Find(OfficeDressingBuilder.VisualName).gameObject;
            visual.SetActive(true);
            Bounds b = OfficeDressingBuilder.WorldBounds(visual);
            visual.SetActive(false);

            Vector3 face = holder.rotation * Vector3.back; // eski (Kenney) modellerin önü tutucunun -Z'si
            Vector3 feet = new Vector3(b.center.x, b.min.y, b.center.z) + face * forward;
            bool side = Mathf.Abs(Mathf.Sin(holder.eulerAngles.y * Mathf.Deg2Rad)) > 0.7f;
            Vector3? size = fit ? new Vector3(side ? b.size.z : b.size.x, b.size.y, side ? b.size.x : b.size.z) : (Vector3?)null;
            GameObject go = P.Place(holder, mesh, feet, flip ? -face : face, 1f, size); // tüplü monitörün camı paketin +X yüzünde
            if (go != null) go.name = PackVisual;
            return b;
        }

        // Masa üstü dağınıklığı: üç farklı düzen sırayla; oyuncunun masasına yalnız mühür + ıstampa (görev evrakları zaten orada).
        private static void DeskClutter(Transform desk, Bounds b, string name, int index)
        {
            var g = new GameObject(Clutter).transform;
            g.SetParent(desk, false);
            Vector3 right = desk.rotation * Vector3.right, back = desk.rotation * Vector3.forward, user = -back;
            float y = b.max.y;
            Vector3 At(float x, float z) => new Vector3(b.center.x, y, b.center.z) + right * x + back * z;
            Vector3 Floor(float x, float z) => new Vector3(b.center.x, b.min.y, b.center.z) + right * x + back * z;

            if (name == "Desk")
            {
                P.Place(g, "SM_Stamp_001", At(-0.15f, -0.28f), user);
                P.Place(g, "SM_Ink_Pad_001", At(-0.02f, -0.3f), user);
                return;
            }
            bool phone = name != "Desk2"; // Desk2'de çalan telefon zaten var
            switch (index % 3)
            {
                case 0:
                    if (phone) P.Place(g, "SM_Landline_Phone", At(-0.6f, 0.08f), user + right * 0.3f);
                    P.Place(g, "SM_Paper_Pack_001", At(0.5f, -0.12f), user + right * 0.2f);
                    P.Place(g, "SM_Pen_Holder_001", At(-0.38f, 0.3f), user);
                    P.Place(g, "SM_Tent_Calendar_001", At(0.45f, 0.28f), user);
                    break;
                case 1:
                    P.Place(g, "SM_Paper_Pack_001", At(-0.55f, -0.05f), user - right * 0.15f);
                    P.Place(g, "SM_Binder_001", At(0.66f, 0.25f), -right);
                    P.Place(g, "SM_Calculator_001", At(0.35f, -0.2f), user);
                    P.Place(g, "SM_Stapler_001", At(-0.32f, 0.28f), user);
                    break;
                default:
                    if (phone) P.Place(g, "SM_Landline_Phone", At(0.58f, 0.08f), user - right * 0.3f);
                    P.Place(g, "SM_Notebook_Openned_001", At(-0.4f, -0.15f), user);
                    P.Place(g, "SM_Pen_Holder_001", At(0.36f, 0.3f), user);
                    P.Place(g, "SM_Binder_001", At(-0.66f, 0.25f), right);
                    break;
            }
            P.Place(g, "SM_Computer_Case_001", Floor(0.55f, 0.05f), user);
        }
    }
}
