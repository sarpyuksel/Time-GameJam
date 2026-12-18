using System.Linq;
using UnityEditor;
using UnityEngine;
using D = Jam.Editor.Office3D.OfficeDressingLayout;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// ENV_Office hiyerarşisini sıfırdan kurar: Shell (parçalı mesh + collider), Window (+ şehir), Cubicles, Props
    /// (Kenney), Details (OfficeDressingDetails). Kök orijinde; konumlar dünya uzayında.
    /// </summary>
    internal static class OfficeDressingBuilder
    {
        public const string RootName = "ENV_Office";
        public const string KenneyFolder = "Assets/ThirdParty/Kenney_FurnitureKit/Models";

        public static GameObject Build(Transform officeRoot)
        {
            var root = new GameObject(RootName);
            root.transform.SetParent(officeRoot, false);
            root.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

            BuildShell(Group(root.transform, "Shell"));
            BuildWindow(Group(root.transform, "Window"));
            BuildCubicles(Group(root.transform, "Cubicles"));
            Transform props = Group(root.transform, "Props");
            foreach (D.Model model in D.Models) PlaceModel(props, model);
            OfficeDressingDetails.Build(root.transform, props);
            return root;
        }

        public static Transform Group(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        public static GameObject Box(Transform parent, string name, Vector3 center, Vector3 size, string material, bool collider)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = center;
            go.AddComponent<MeshFilter>().sharedMesh = SubdividedBoxMesh.Get(size);
            go.AddComponent<MeshRenderer>().sharedMaterial = OfficeMaterials.Get(material);
            if (collider) go.AddComponent<BoxCollider>().size = size;
            return go;
        }

        private static void BuildShell(Transform shell)
        {
            foreach (OfficeGrayboxLayout.Box box in OfficeGrayboxLayout.Shell)
            {
                if (D.ReplacedShell.Contains(box.Name)) continue;
                string name = box.Name.Replace("GB_", "");
                Box(shell, name, box.Center, box.Size, D.MaterialFor(box.Name), true);
                AddBaseboard(shell, name, box.Center, box.Size);
            }
            foreach (D.Piece piece in D.ShellOverrides)
            {
                Box(shell, piece.Name, piece.Center, piece.Size, piece.Material, true);
                AddBaseboard(shell, piece.Name, piece.Center, piece.Size);
            }
        }

        // Oda ve koridor duvarlarının dibine koyu süpürgelik (zemine oturan duvarlar).
        private static void AddBaseboard(Transform shell, string name, Vector3 center, Vector3 size)
        {
            bool isWall = name.StartsWith("Wall_Room") || name.StartsWith("Wall_Corr");
            if (!isWall || center.y - size.y * 0.5f > 0.01f) return;
            const float pad = 0.03f;
            var boardSize = new Vector3(size.x < 0.2f ? size.x + pad : size.x, 0.1f, size.z < 0.2f ? size.z + pad : size.z);
            Box(shell, name + "_Baseboard", new Vector3(center.x, 0.05f, center.z), boardSize, "Housing", false);
        }

        private static void BuildWindow(Transform window)
        {
            foreach (D.Piece piece in D.Window) Box(window, piece.Name, piece.Center, piece.Size, piece.Material, false);
            var glass = new GameObject("GlassCollider");
            glass.transform.SetParent(window, false);
            glass.transform.position = D.WindowGlassCenter;
            glass.AddComponent<BoxCollider>().size = D.WindowGlassSize;

            var city = new GameObject("CitySilhouette");
            city.transform.SetParent(window, false);
            city.transform.SetPositionAndRotation(D.CityCenter, Quaternion.Euler(0f, -90f, 0f));
            city.transform.localScale = D.CityScale;
            city.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
            city.AddComponent<MeshRenderer>().sharedMaterial = OfficeMaterials.Get("City");
        }

        private static void BuildCubicles(Transform cubicles)
        {
            const float height = 1.3f;
            for (int i = 0; i < D.Desks.Length; i++)
            {
                Vector2 d = D.Desks[i];
                Transform c = Group(cubicles, $"Cubicle{i + 1}");
                Box(c, "Back", new Vector3(d.x, height * 0.5f, d.y + 0.5f), new Vector3(1.8f, height, 0.05f), "Partition", true);
                Box(c, "BackTrim", new Vector3(d.x, height + 0.015f, d.y + 0.5f), new Vector3(1.8f, 0.03f, 0.07f), "Metal", false);
                foreach (float side in new[] { -0.92f, 0.92f })
                {
                    string s = side < 0f ? "L" : "R";
                    Box(c, "Side" + s, new Vector3(d.x + side, height * 0.5f, d.y), new Vector3(0.05f, height, 1.1f), "Partition", true);
                    Box(c, "SideTrim" + s, new Vector3(d.x + side, height + 0.015f, d.y), new Vector3(0.07f, 0.03f, 1.1f), "Metal", false);
                }
            }
        }

        public const string VisualName = "Visual";

        /// <summary>
        /// Tutucu (ad, Bottom konumu, collider) + "Visual" alt objesi (model, yaw, ölçek). Model değişince yalnız Visual'ın
        /// altı değişir; tutucuya bağlı referanslar (lamba, chore solması, collider) etkilenmez.
        /// </summary>
        public static GameObject PlaceModel(Transform parent, D.Model model)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>($"{KenneyFolder}/{model.Asset}.fbx");
            if (asset == null)
            {
                Setup.JamSetupUtil.Error($"Kenney modeli yok: {model.Asset}.fbx");
                return null;
            }
            var holder = new GameObject(model.Name);
            holder.transform.SetParent(parent, false);
            holder.transform.SetPositionAndRotation(model.Bottom, Quaternion.identity);
            Transform visual = Group(holder.transform, VisualName);

            var go = (GameObject)PrefabUtility.InstantiatePrefab(asset, visual);
            go.transform.SetPositionAndRotation(model.Bottom, Quaternion.Euler(0f, model.Yaw, 0f));
            go.transform.localScale = Vector3.one;
            Bounds b = WorldBounds(go);
            float scale = Mathf.Min(SafeRatio(model.Fit.x, b.size.x), SafeRatio(model.Fit.y, b.size.y), SafeRatio(model.Fit.z, b.size.z));
            go.transform.localScale = Vector3.one * scale;
            b = WorldBounds(go);
            go.transform.position += model.Bottom - new Vector3(b.center.x, b.min.y, b.center.z);
            if (model.Collider)
            {
                b = WorldBounds(go);
                var box = holder.AddComponent<BoxCollider>();
                box.center = b.center - holder.transform.position;
                box.size = b.size;
            }
            return holder;
        }

        /// <summary>Dokulu basit modeller için tutucu + Visual; parçalar Visual'ın altına, dünya konumuyla eklenir.</summary>
        public static Transform Holder(Transform parent, string name, out Transform visual)
        {
            Transform holder = Group(parent, name);
            visual = Group(holder, VisualName);
            return holder;
        }

        private static float SafeRatio(float fit, float size) => size > 0.0001f ? fit / size : float.MaxValue;

        public static Bounds WorldBounds(GameObject go)
        {
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
            Bounds b = renderers[0].bounds;
            foreach (Renderer r in renderers) b.Encapsulate(r.bounds);
            return b;
        }
    }
}
