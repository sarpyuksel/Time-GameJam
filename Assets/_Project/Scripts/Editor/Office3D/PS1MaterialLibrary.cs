using Jam.Editor.Setup;
using UnityEditor;
using UnityEngine;

namespace Jam.Editor.Office3D
{
    /// <summary>
    /// Jam/PS1_Lit materyallerini Settings/Rendering/PS1/Materials altında üretir. Var olan materyale dokunmaz
    /// (Faruk Inspector'dan ince ayar yapar). Dokuları PS1 ayarına çeker: Point, mipmap yok, en çok 128 px.
    /// </summary>
    internal static class PS1MaterialLibrary
    {
        public const string ShaderName = "Jam/PS1_Lit";
        public const string Folder = JamSetupPaths.Root + "/Settings/Rendering/PS1";
        public const string MaterialFolder = Folder + "/Materials";
        public const string MeshFolder = Folder + "/Meshes";
        public const string GeneratedFolder = Folder + "/Generated";

        private const string AmbientCG = "Assets/ThirdParty/AmbientCG_OfficeTextures/";
        private const string PolyHaven = "Assets/ThirdParty/PolyHaven_OfficeTextures/";
        private const int MaxTextureSize = 2048; // gerçekçi görünüm: kaynak boyutu korunur (eskiden 128, PS1)

        internal readonly struct Spec
        {
            public readonly string TexturePath;
            public readonly Color Tint;
            public readonly float Tiling;
            public readonly Color Emission;
            public readonly bool Unlit;
            public readonly string EmissionMapPath;

            public Spec(string texturePath, Color tint, float tiling = 0f, Color emission = default, bool unlit = false,
                string emissionMapPath = null)
            {
                TexturePath = texturePath;
                Tint = tint;
                Tiling = tiling;
                Emission = emission;
                Unlit = unlit;
                EmissionMapPath = emissionMapPath;
            }
        }

        public static string Carpet => AmbientCG + "T_Carpet016.png";
        public static string Plaster => AmbientCG + "T_PaintedPlaster017.png";
        public static string Ceiling => AmbientCG + "T_OfficeCeiling001.png";
        public static string Wood => AmbientCG + "T_Wood049.png";
        public static string Tiles => AmbientCG + "T_Tiles101.png";
        public static string MetalPanel => AmbientCG + "T_MetalPlates006.png";
        public static string Metal => PolyHaven + "T_MetalPlate.png";
        public static string Marble => PolyHaven + "T_Marble01.png";

        public static Shader Shader => UnityEngine.Shader.Find(ShaderName);

        public static bool IsPS1(Material material) => material != null && material.shader != null && material.shader.name == ShaderName;

        /// <summary>"M_PS1_{key}" yoksa spec'e göre üretir; varsa olduğu gibi döner.</summary>
        public static Material Ensure(string key, Spec spec)
        {
            string path = $"{MaterialFolder}/M_PS1_{key}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;

            JamSetupUtil.EnsureFolder(MaterialFolder);
            var material = new Material(Shader) { name = $"M_PS1_{key}" };
            material.SetColor("_BaseColor", spec.Tint);
            if (spec.TexturePath != null) material.SetTexture("_BaseMap", LoadTexture(spec.TexturePath));
            if (spec.Tiling > 0f)
            {
                material.SetFloat("_WorldUV", 1f);
                material.SetFloat("_WorldTiling", spec.Tiling);
            }
            material.SetColor("_EmissionColor", spec.Emission);
            if (spec.EmissionMapPath != null) material.SetTexture("_EmissionMap", LoadTexture(spec.EmissionMapPath));
            if (spec.Unlit) material.SetFloat("_Unlit", 1f);
            if (spec.Unlit) material.SetFloat("_Cull", 0f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        public static Material Flat(string key, Color tint) => Ensure(key, new Spec(null, tint));

        public static Material Glow(string key, Color color, float intensity) =>
            Ensure(key, new Spec(null, color, 0f, OfficePalette.Hdr(color, intensity), unlit: true));

        public static Texture2D LoadTexture(string path)
        {
            if (AssetImporter.GetAtPath(path) is TextureImporter importer)
            {
                bool dirty = importer.filterMode != FilterMode.Trilinear || !importer.mipmapEnabled
                             || importer.maxTextureSize != MaxTextureSize
                             || importer.textureCompression != TextureImporterCompression.Uncompressed
                             || importer.wrapMode != TextureWrapMode.Repeat;
                if (dirty)
                {
                    importer.filterMode = FilterMode.Trilinear;
                    importer.anisoLevel = 4;
                    importer.mipmapEnabled = true;
                    importer.maxTextureSize = MaxTextureSize;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.wrapMode = TextureWrapMode.Repeat;
                    importer.SaveAndReimport();
                }
            }
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture == null) JamSetupUtil.Error($"Doku bulunamadı: {path}");
            return texture;
        }
    }
}
