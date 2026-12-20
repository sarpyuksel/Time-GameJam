using System.Collections.Generic;
using Jam.Editor.Setup;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using D = Jam.Editor.Office3D.OfficeDressingLayout;
using X = Jam.Editor.Office3D.OfficeExpandLayout;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Jam > Setup > 18: ofis odasını yerinde büyütür (ENV_Office prefab'ı + Office_3D sahnesi), ışığı artırır, kasetleri
    /// odaya saklar. Yeniden üretmez: Sarp'ın Visual altına koyduğu modeller ve tüm bağlantılar yerinde kalır, yalnız kayar.
    /// İki kez çalışsa da bir şey iki kez kaymaz (OfficeExpandLayout.Shift). 9/13/14 yeniden çalışırsa bunu tekrar çalıştır.
    /// </summary>
    internal static class OfficeExpandBuilder
    {
        private const string ScenePath = JamSetupPaths.Scenes + "/Office_3D.unity";
        private const string PrefabPath = JamSetupPaths.Root + "/Prefabs/Environment/ENV_Office.prefab";
        private const string ExpansionName = "Expansion";

        // Kendi kuralıyla elle ayarlanan ya da kaydırılmaması gereken dallar.
        private static readonly HashSet<string> Skip = new HashSet<string>
        {
            "Shell", "Cubicles", ExpansionName, Act1ReferenceBuilder.GroupName, "PackRoom", "PackCorridor", "Dust", "ENV_City", "Player", "Lights", "Lighting", "Main Camera", "RetroCanvas", "ScreenClearCamera",
        };

        [MenuItem(JamSetupUtil.MenuRoot + "18 - Ofisi Buyut + Kasetleri Sakla", priority = 118)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!ExpandPrefab()) return;

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            GameObject sceneRoot = PlayerRigBuilder.Find(scene, null, "OfficeSceneRoot");
            Transform officeRoot = sceneRoot != null ? sceneRoot.transform.Find("OfficeRoot") : null;
            if (officeRoot == null)
            {
                JamSetupUtil.Error("Office_3D'de OfficeSceneRoot/OfficeRoot yok.");
                return;
            }
            ShiftTree(sceneRoot.transform); // sahnedeki işaretler, hayalet noktaları, etkileşim kutuları, prefab üstü elle oynanmış konumlar
            OfficeExpandLighting.Apply(officeRoot);
            HiddenCassettes.Place(officeRoot);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            JamSetupUtil.Log("Ofis büyüdü (x[-8,8] z[-2,10]), ışık arttı, kasetler odaya saklandı. Şehri yeniden hizalamak için 17'yi çalıştır.");
        }

        private static bool ExpandPrefab()
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) == null)
            {
                JamSetupUtil.Error($"{PrefabPath} yok. Önce 14 - Ofisi Giydir.");
                return false;
            }
            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                Transform shell = root.transform.Find("Shell");
                foreach (D.Piece wall in X.Walls) Resize(shell, wall.Name, wall.Center, wall.Size, true);
                foreach (Transform child in Children(root.transform)) ShiftTree(child);
                ResizeWindow(root.transform.Find("Window"));
                ResizeDust(root.transform.Find("Dust/Dust_Room"));

                Transform old = root.transform.Find(ExpansionName);
                if (old != null) Object.DestroyImmediate(old.gameObject);
                OfficeExpandFurniture.Build(OfficeDressingBuilder.Group(root.transform, ExpansionName));

                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                return true;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        /// <summary>Orijindeki grupların içine iner; konumlu her objeyi (alt objeleriyle birlikte) Shift kuralıyla bir kez taşır.</summary>
        private static void ShiftTree(Transform t)
        {
            if (Skip.Contains(t.name) || t is RectTransform || t.TryGetComponent(out Camera _)) return;
            bool atOrigin = t.position.sqrMagnitude < 0.000001f;
            if (atOrigin)
            {
                foreach (Transform child in Children(t)) ShiftTree(child);
                return;
            }
            Vector3 moved = X.Shift(t.position);
            if (moved != t.position) t.position = moved;
        }

        private static List<Transform> Children(Transform t)
        {
            var list = new List<Transform>(t.childCount);
            foreach (Transform child in t) list.Add(child);
            return list;
        }

        private static void Resize(Transform parent, string name, Vector3 center, Vector3 size, bool baseboard)
        {
            Transform t = parent != null ? parent.Find(name) : null;
            if (t == null)
            {
                JamSetupUtil.Warn($"ENV_Office içinde {name} yok, atlandı.");
                return;
            }
            t.position = center;
            if (t.TryGetComponent(out MeshFilter filter)) filter.sharedMesh = SubdividedBoxMesh.Get(size);
            if (t.TryGetComponent(out BoxCollider box)) box.size = size;
            if (!baseboard) return;
            Transform board = parent.Find(name + "_Baseboard");
            if (board == null) return;
            const float pad = 0.03f;
            var boardSize = new Vector3(size.x < 0.2f ? size.x + pad : size.x, 0.1f, size.z < 0.2f ? size.z + pad : size.z);
            board.position = new Vector3(center.x, 0.05f, center.z);
            if (board.TryGetComponent(out MeshFilter boardFilter)) boardFilter.sharedMesh = SubdividedBoxMesh.Get(boardSize);
        }

        private static void ResizeWindow(Transform window)
        {
            if (window == null) return;
            foreach (D.Piece piece in X.Window) Resize(window, piece.Name, piece.Center, piece.Size, false);
            Transform glass = window.Find("GlassCollider");
            if (glass != null)
            {
                glass.position = X.GlassCenter;
                if (glass.TryGetComponent(out BoxCollider box)) box.size = X.GlassSize;
            }
            var mullion = new Vector3(0.12f, 1.6f, 0.06f);
            for (int i = 0; i < 2; i++) Resize(window, $"Mullion{i + 1}", new Vector3(-8.05f, 1.7f, X.MullionZ[i]), mullion, false);
        }

        private static void ResizeDust(Transform dust)
        {
            if (dust == null || !dust.TryGetComponent(out ParticleSystem ps)) return;
            dust.position = X.DustCenter;
            var main = ps.main;
            main.maxParticles = X.DustMax;
            var emission = ps.emission;
            emission.rateOverTime = X.DustMax / 14f;
            var shape = ps.shape;
            shape.scale = X.DustSize;
        }
    }
}
