using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Office_Asset_Pack FBX'indeki her parçanın adını, dünya boyutunu ve dönüşünü Temp/office_pack_probe.txt'e yazar
    /// (yerleşim verisini doğru ölçülerle yazmak için; oyunda kullanılmaz).
    /// </summary>
    internal static class OfficePackProbe
    {
        [MenuItem("Jam/Ofis/Paket Ölçülerini Yaz")]
        private static void Run()
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(OfficePackDressing.FbxPath);
            if (asset == null) { Debug.LogError($"Bulunamadı: {OfficePackDressing.FbxPath}"); return; }
            var go = (GameObject)Object.Instantiate(asset);
            go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var sb = new StringBuilder();
            foreach (MeshRenderer r in go.GetComponentsInChildren<MeshRenderer>(true))
            {
                Bounds b = r.bounds;
                Transform t = r.transform;
                sb.AppendLine($"{t.name}\tsize={b.size.x:F3},{b.size.y:F3},{b.size.z:F3}\tcenter={b.center.x:F2},{b.center.y:F2},{b.center.z:F2}" +
                              $"\trot={t.eulerAngles.x:F0},{t.eulerAngles.y:F0},{t.eulerAngles.z:F0}\tscale={t.lossyScale.x:F3}\tmats={r.sharedMaterials.Length}");
            }
            Object.DestroyImmediate(go);
            Directory.CreateDirectory("Temp");
            File.WriteAllText("Temp/office_pack_probe.txt", sb.ToString());
            Debug.Log("[Jam/Ofis] Temp/office_pack_probe.txt yazıldı.");
        }
    }
}
