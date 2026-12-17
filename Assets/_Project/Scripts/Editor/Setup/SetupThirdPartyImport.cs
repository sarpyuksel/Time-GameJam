using System.Collections.Generic;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace Jam.Editor.Setup
{
    /// <summary>
    /// Onaylı ThirdParty varlıklarının içe aktarma ayarları (CLAUDE.md §8).
    /// Kenney 1-Bit: beyaz + şeffaf 16×16 tile sheet → PPU 16, Point, sıkıştırmasız, 16×16 ızgarayla dilimlenmiş.
    /// Beyaz olduğu için SpriteRenderer / Tilemap rengiyle Faruk'un paletine boyanır. Yer tutucudur.
    /// </summary>
    internal static class SetupThirdPartyImport
    {
        public const string OneBitSheet = "Assets/ThirdParty/Kenney_1BitPlatformer/kenney_1bit_tiles_white.png";
        private const int TileSize = 16;
        private const int PixelsPerUnit = 16;

        [MenuItem(JamSetupUtil.MenuRoot + "12 - ThirdParty İçe Aktarma Ayarları", priority = 112)]
        public static void Run()
        {
            if (!(AssetImporter.GetAtPath(OneBitSheet) is TextureImporter importer))
            {
                JamSetupUtil.Error($"Bulunamadı: {OneBitSheet}");
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.isReadable = false;
            importer.SaveAndReimport();

            int count = Slice(importer);
            JamSetupUtil.Log($"Kenney 1-Bit: {count} tile dilimlendi (16×16, PPU 16, Point). Renk: SpriteRenderer/Tilemap Color ile.");
        }

        private static int Slice(TextureImporter importer)
        {
            var factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();

            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(OneBitSheet);
            int columns = texture.width / TileSize;
            int rows = texture.height / TileSize;
            var rects = new List<SpriteRect>(columns * rows);
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    int index = row * columns + col;
                    rects.Add(new SpriteRect
                    {
                        name = $"kenney_1bit_{index:000}",
                        // Sheet'in sol üstünden başlayarak numaralandır (Kenney'in tile_0000 sırası).
                        rect = new Rect(col * TileSize, texture.height - (row + 1) * TileSize, TileSize, TileSize),
                        alignment = SpriteAlignment.Center,
                        pivot = new Vector2(0.5f, 0.5f),
                        spriteID = GUID.Generate(),
                    });
                }
            }
            provider.SetSpriteRects(rects.ToArray());
            provider.Apply();
            importer.SaveAndReimport();
            return rects.Count;
        }
    }
}
