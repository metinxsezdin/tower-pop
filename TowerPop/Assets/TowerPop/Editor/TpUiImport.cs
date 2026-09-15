// Resources/Hud el çizimi PNG'leri → Sprite (9-slice sınırları, HUD boyutuna göre pixelsPerUnit).
//   unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpUiImport.Setup -logFile Logs/ui-import.log
// pixelsPerUnit = 100 × doku yüksekliği / Hud'daki gösterim yüksekliği: kenar çizgisi ve köşeler
// germede tasarlandığı kalınlıkta kalır. Sınırlar (sol, alt, sağ, üst) piksel.
using System.Globalization;
using UnityEditor;
using UnityEngine;

namespace TowerPop.EditorTools
{
    public static class TpUiImport
    {
        static readonly string Dir = "Assets/TowerPop/Resources/" + UiArt.Folder + "/";

        struct Spec
        {
            public string Name;
            public float Ppu;
            public Vector4 Border;
            public int MaxSize;

            public Spec(string name, float ppu, Vector4 border, int maxSize)
            {
                Name = name; Ppu = ppu; Border = border; MaxSize = maxSize;
            }
        }

        static readonly Spec[] Specs =
        {
            new Spec(UiArt.Pill, 225f, new Vector4(150f, 150f, 150f, 150f), 1024),       // 306 px → 136
            new Spec(UiArt.LevelChip, 291f, new Vector4(70f, 70f, 70f, 70f), 512),       // 256 px → 88
            new Spec(UiArt.BarFrame, 254f, new Vector4(85f, 80f, 85f, 80f), 1024),       // 173 px → 68
            new Spec(UiArt.BarFill, 420f, new Vector4(84f, 80f, 84f, 80f), 1024),        // 168 px → 40
            new Spec(UiArt.Banner, 166f, new Vector4(70f, 70f, 70f, 70f), 1024),         // 266 px → 160
            new Spec(UiArt.ButtonGreen, 154f, new Vector4(70f, 95f, 70f, 60f), 1024),    // 278 px → 180
            new Spec(UiArt.ButtonOrange, 154f, new Vector4(70f, 98f, 70f, 60f), 1024),   // 281 px → 180
            new Spec(UiArt.EndCard, 75f, new Vector4(110f, 110f, 110f, 110f), 1024),     // 738 px → 980
            new Spec(UiArt.Hand, 100f, Vector4.zero, 512),
            new Spec(UiArt.Arrow, 100f, Vector4.zero, 512),
            new Spec(UiArt.Logo, 100f, Vector4.zero, 1024),
            new Spec(UiArt.Exclaim, 100f, Vector4.zero, 512),
        };

        [MenuItem("Tower Pop/UI sprite'larını içe aktar")]
        public static void Setup()
        {
            AssetDatabase.Refresh();
            foreach (var spec in Specs)
            {
                string path = Dir + spec.Name + ".png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null)
                {
                    Debug.LogWarning("[TowerPop] UI dokusu yok: " + path);
                    continue;
                }
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.sRGBTexture = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Bilinear;
                importer.maxTextureSize = spec.MaxSize;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;

                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect; // 9-slice için sıkı mesh olmamalı
                settings.spriteAlignment = (int)SpriteAlignment.Center;
                importer.SetTextureSettings(settings);

                importer.spritePixelsPerUnit = spec.Ppu;
                importer.spriteBorder = spec.Border;
                importer.SaveAndReimport();

                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "[TowerPop] UI sprite {0}: {1}x{2} ppu {3} border {4}",
                    spec.Name, sprite != null ? sprite.rect.width : 0f, sprite != null ? sprite.rect.height : 0f, spec.Ppu, spec.Border));
            }
            AssetDatabase.SaveAssets();
        }
    }
}
