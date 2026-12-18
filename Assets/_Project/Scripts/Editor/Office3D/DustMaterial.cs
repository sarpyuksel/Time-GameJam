using Jam.Editor.Setup;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Jam.Editor.Office3D
{
    /// <summary>Toz partikülleri için URP Particles/Unlit, additive, dokusuz (480×270'te kare piksel = PS1 tozu).</summary>
    internal static class DustMaterial
    {
        private const string Path = PS1MaterialLibrary.MaterialFolder + "/M_Dust.mat";
        private const string ShaderName = "Universal Render Pipeline/Particles/Unlit";

        public static Material Get()
        {
            var existing = AssetDatabase.LoadAssetAtPath<Material>(Path);
            if (existing != null) return existing;

            Shader shader = Shader.Find(ShaderName);
            if (shader == null)
            {
                JamSetupUtil.Error($"Shader yok: {ShaderName}");
                return null;
            }
            JamSetupUtil.EnsureFolder(PS1MaterialLibrary.MaterialFolder);
            var material = new Material(shader) { name = "M_Dust" };
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 2f); // Additive
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.One);
            material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            material.SetFloat("_DstBlendAlpha", (float)BlendMode.One);
            material.SetFloat("_ZWrite", 0f);
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Transparent;
            AssetDatabase.CreateAsset(material, Path);
            return material;
        }
    }
}
