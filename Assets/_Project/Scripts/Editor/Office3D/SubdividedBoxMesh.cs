using System.Collections.Generic;
using System.Globalization;
using Jam.Editor.Setup;
using UnityEditor;
using UnityEngine;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Yüzleri ~cell metrelik karelere bölünmüş kutu mesh'i. PS1_Lit ışığı vertex başına hesapladığı için büyük
    /// zemin/duvarlarda vertex sıklığı gerekir (aksi hâlde odanın ortasındaki ışık zemine hiç düşmez).
    /// Ölçü başına bir mesh asset'i (Settings/Rendering/PS1/Meshes) tekrar kullanılır.
    /// </summary>
    internal static class SubdividedBoxMesh
    {
        private const float Cell = 0.75f;

        public static Mesh Get(Vector3 size)
        {
            string key = string.Format(CultureInfo.InvariantCulture, "SM_Box_{0:0.00}x{1:0.00}x{2:0.00}", size.x, size.y, size.z)
                .Replace('.', 'p');
            string path = $"{PS1MaterialLibrary.MeshFolder}/{key}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) return existing;

            JamSetupUtil.EnsureFolder(PS1MaterialLibrary.MeshFolder);
            Mesh mesh = Build(size);
            mesh.name = key;
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        private static Mesh Build(Vector3 size)
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            Vector3 h = size * 0.5f;

            // Her yüz: normal, u ekseni, v ekseni; u × v = normal (Unity ön yüz sarımı için)
            AddFace(Vector3.up, Vector3.right, Vector3.back, h, size.x, size.z);
            AddFace(Vector3.down, Vector3.right, Vector3.forward, h, size.x, size.z);
            AddFace(Vector3.forward, Vector3.right, Vector3.up, h, size.x, size.y);
            AddFace(Vector3.back, Vector3.left, Vector3.up, h, size.x, size.y);
            AddFace(Vector3.right, Vector3.back, Vector3.up, h, size.z, size.y);
            AddFace(Vector3.left, Vector3.forward, Vector3.up, h, size.z, size.y);

            var mesh = new Mesh();
            if (vertices.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;

            void AddFace(Vector3 normal, Vector3 uAxis, Vector3 vAxis, Vector3 half, float uLength, float vLength)
            {
                int uSteps = Mathf.Max(1, Mathf.CeilToInt(uLength / Cell));
                int vSteps = Mathf.Max(1, Mathf.CeilToInt(vLength / Cell));
                Vector3 center = Vector3.Scale(normal, half);
                int start = vertices.Count;
                for (int v = 0; v <= vSteps; v++)
                {
                    for (int u = 0; u <= uSteps; u++)
                    {
                        float fu = (float)u / uSteps - 0.5f;
                        float fv = (float)v / vSteps - 0.5f;
                        vertices.Add(center + uAxis * (fu * uLength) + vAxis * (fv * vLength));
                        normals.Add(normal);
                        uvs.Add(new Vector2(fu + 0.5f, fv + 0.5f));
                    }
                }
                int row = uSteps + 1;
                for (int v = 0; v < vSteps; v++)
                {
                    for (int u = 0; u < uSteps; u++)
                    {
                        int i = start + v * row + u;
                        triangles.Add(i);
                        triangles.Add(i + 1);
                        triangles.Add(i + row);
                        triangles.Add(i + 1);
                        triangles.Add(i + row + 1);
                        triangles.Add(i + row);
                    }
                }
            }
        }
    }
}
