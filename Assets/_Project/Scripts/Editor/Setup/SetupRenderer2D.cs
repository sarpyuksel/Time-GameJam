using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Jam.Editor.Setup
{
    /// <summary>
    /// ARCHITECTURE §10: URP asset'lerinin Renderer List'ine Cassette_Renderer2D'yi (2D Renderer) ekler.
    /// [0] mevcut 3D renderer kalır (ofis), [1] = 2D (kasetler: Camera > Renderer = 1). Tekrar çalıştırmak güvenli.
    /// Projede kullanılan tüm URP asset'lerine (varsayılan + kalite seviyeleri) uygulanır.
    /// </summary>
    internal static class SetupRenderer2D
    {
        public const string RendererPath = JamSetupPaths.Root + "/Settings/Rendering/Cassette_Renderer2D.asset";
        private const string ListProperty = "m_RendererDataList";

        [MenuItem(JamSetupUtil.MenuRoot + "11 - Cassette_Renderer2D Ekle", priority = 111)]
        public static void Run()
        {
            Renderer2DData data = EnsureRendererAsset();
            if (data == null) return;

            int changed = 0;
            foreach (UniversalRenderPipelineAsset urp in ProjectUrpAssets())
            {
                int index = IndexOf(urp, data);
                if (index < 0)
                {
                    var so = new SerializedObject(urp);
                    SerializedProperty list = so.FindProperty(ListProperty);
                    list.arraySize++;
                    list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = data;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(urp);
                    index = list.arraySize - 1;
                    changed++;
                }
                JamSetupUtil.Log($"{urp.name}: Cassette_Renderer2D index = {index}");
            }
            AssetDatabase.SaveAssets();
            JamSetupUtil.Log($"2D renderer tamam. Güncellenen URP asset: {changed}. Kaset kameraları: Camera > Rendering > Renderer = Cassette_Renderer2D.");
        }

        /// <summary>Durum raporu için: kullanılan her URP asset'inde 2D renderer var mı?</summary>
        public static bool IsInstalled()
        {
            var data = AssetDatabase.LoadAssetAtPath<Renderer2DData>(RendererPath);
            return data != null && ProjectUrpAssets().All(urp => IndexOf(urp, data) >= 0);
        }

        private static Renderer2DData EnsureRendererAsset()
        {
            var existing = AssetDatabase.LoadAssetAtPath<Renderer2DData>(RendererPath);
            if (existing != null) return existing;

            JamSetupUtil.EnsureFolder(System.IO.Path.GetDirectoryName(RendererPath)?.Replace('\\', '/'));
            if (!TryCreateWithUrpMenu())
            {
                // Yedek yol: URP'nin iç menüsü bulunamazsa boş Renderer2DData (URP varsayılanlarını OnEnable'da kurar).
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<Renderer2DData>(), RendererPath);
                JamSetupUtil.Warn("URP 2D menüsü reflection ile bulunamadı; Renderer2DData doğrudan oluşturuldu. Inspector'da Light Blend Styles'ı kontrol et.");
            }
            AssetDatabase.SaveAssets();
            var created = AssetDatabase.LoadAssetAtPath<Renderer2DData>(RendererPath);
            if (created == null) JamSetupUtil.Error($"Oluşturulamadı: {RendererPath}");
            else JamSetupUtil.Log($"Oluşturuldu: {RendererPath}");
            return created;
        }

        /// <summary>Assets > Create > Rendering > URP 2D Renderer menüsünün kullandığı iç fonksiyon (varsayılan malzemelerle kurar).</summary>
        private static bool TryCreateWithUrpMenu()
        {
            try
            {
                Type menus = AppDomain.CurrentDomain.GetAssemblies()
                    .Select(a => a.GetType("UnityEditor.Rendering.Universal.Renderer2DMenus", false))
                    .FirstOrDefault(t => t != null);
                MethodInfo create = menus?.GetMethod("CreateRendererAsset", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
                if (create == null) return false;

                object rendererType = Enum.Parse(create.GetParameters()[1].ParameterType, "_2DRenderer");
                object result = create.Invoke(null, new object[] { RendererPath, rendererType, false, "Renderer" });
                if (!(result is Renderer2DData)) return false;
                if (AssetDatabase.LoadAssetAtPath<Renderer2DData>(RendererPath) != null) return true;

                // Fonksiyon dosya adına ek getirdiyse (ör. "...Renderer.asset") bizim yola taşı.
                string actual = AssetDatabase.GetAssetPath((UnityEngine.Object)result);
                return !string.IsNullOrEmpty(actual) && string.IsNullOrEmpty(AssetDatabase.MoveAsset(actual, RendererPath));
            }
            catch (Exception e)
            {
                JamSetupUtil.Warn($"URP 2D menüsü çağrılamadı: {e.GetBaseException().Message}");
                return false;
            }
        }

        private static IEnumerable<UniversalRenderPipelineAsset> ProjectUrpAssets()
        {
            var set = new HashSet<UniversalRenderPipelineAsset>();
            if (GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset d) set.Add(d);
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                if (QualitySettings.GetRenderPipelineAssetAt(i) is UniversalRenderPipelineAsset q) set.Add(q);
            }
            return set;
        }

        private static int IndexOf(UniversalRenderPipelineAsset urp, ScriptableRendererData data)
        {
            SerializedProperty list = new SerializedObject(urp).FindProperty(ListProperty);
            for (int i = 0; i < list.arraySize; i++)
            {
                if (list.GetArrayElementAtIndex(i).objectReferenceValue == data) return i;
            }
            return -1;
        }
    }
}
