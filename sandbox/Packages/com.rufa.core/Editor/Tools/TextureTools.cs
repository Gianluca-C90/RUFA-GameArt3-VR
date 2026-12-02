using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Rufa.Editor
{
    /// <summary>
    /// Texture audit and mobile import preset (ASTC 6x6, mipmaps, capped size) from the menu, and the meter of lesson 9: the
    /// memory a texture takes on the headset, counted from its import settings for Android the way the headset stores it.
    /// </summary>
    public static class TextureTools
    {
        [MenuItem("RUFA/Strumenti/Texture: audit (selezione)")]
        public static void Audit()
        {
            var table = new StringBuilder("RUFA texture audit\nname | size | android format | mipmaps | est. MB\n");
            long total = 0;
            int count = 0;
            foreach (var importer in Importers(Selection.objects))
            {
                total += QuestBytes(importer);
                count++;
                table.AppendLine(Describe(importer));
            }
            table.AppendLine($"TOTAL: {count} textures, {total / (1024f * 1024f):F1} MB estimated on device");
            Debug.Log(table.ToString());
        }

        [MenuItem("RUFA/Strumenti/Texture: memoria sul visore (scena aperta)")]
        public static void MeasureScene()
        {
            var textures = SceneTextures().OrderByDescending(t => QuestBytes(Importer(t))).ToArray();
            var table = new StringBuilder("RUFA: le texture della scena aperta sul visore\nnome | dimensione | formato | mipmap | MB\n");
            foreach (var texture in textures)
            {
                var importer = Importer(texture);
                var size = DeviceSize(importer, "Android");
                table.AppendLine($"{texture.name} | {size.x}x{size.y} | {DeviceFormat(importer, "Android")} | {(importer.mipmapEnabled ? "sì" : "no")} | {QuestBytes(importer) / (1024f * 1024f):F1}");
            }
            table.AppendLine($"TOTALE: {textures.Length} texture, {SceneQuestMegabytes():F1} MB sul visore");
            Debug.Log(table.ToString());
        }

        [MenuItem("RUFA/Strumenti/Texture: densità (selezione)")]
        public static void MeasureDensity() => Debug.Log(DensityTable(Selection.gameObjects));

        /// <summary>Every object under the given ones with the pixels per metre of its Base Map on the headset, one number per part.</summary>
        public static string DensityTable(IEnumerable<GameObject> roots)
        {
            var table = new StringBuilder("RUFA: la densità degli oggetti selezionati sul visore, in pixel per metro\noggetto | pixel per metro\n");
            foreach (var renderer in roots.SelectMany(r => r.GetComponentsInChildren<Renderer>()).Distinct())
                if (TextureChecks.Densities(renderer).ToList() is var parts && parts.Count > 0)
                    table.AppendLine($"{renderer.name} | {string.Join(" · ", parts.Select(d => d.ToString("0", CultureInfo.InvariantCulture)))}");
            return table.ToString();
        }

        [MenuItem("RUFA/Strumenti/Texture: preset mobile 2048 (selezione)")]
        public static void Preset2048() => ApplyToSelection(2048);

        [MenuItem("RUFA/Strumenti/Texture: preset mobile 1024 (selezione)")]
        public static void Preset1024() => ApplyToSelection(1024);

        static void ApplyToSelection(int maxSize)
        {
            int changed = 0, total = 0;
            foreach (var importer in Importers(Selection.objects)) { total++; if (ApplyMobilePreset(importer, maxSize)) changed++; }
            Debug.Log($"RUFA: mobile preset ({maxSize}) applied to {changed} of {total} textures (the rest were already set).");
        }

        /// <summary>Textures in the selection, or every texture under selected folders.</summary>
        public static IEnumerable<TextureImporter> Importers(Object[] selection)
        {
            foreach (var obj in selection)
            {
                var path = AssetDatabase.GetAssetPath(obj);
                if (AssetDatabase.IsValidFolder(path))
                {
                    foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { path }))
                        if (AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid)) is TextureImporter inFolder) yield return inFolder;
                }
                else if (AssetImporter.GetAtPath(path) is TextureImporter importer) yield return importer;
            }
        }

        public static bool ApplyMobilePreset(TextureImporter importer, int maxSize)
        {
            var android = importer.GetPlatformTextureSettings("Android");
            bool done = importer.mipmapEnabled && importer.textureCompression == TextureImporterCompression.Compressed && !importer.crunchedCompression
                        && importer.maxTextureSize == maxSize && android.overridden && android.format == TextureImporterFormat.ASTC_6x6 && android.maxTextureSize == maxSize;
            if (done) return false;
            importer.mipmapEnabled = true;
            importer.textureCompression = TextureImporterCompression.Compressed;
            importer.crunchedCompression = false;
            importer.maxTextureSize = maxSize;
            importer.SetPlatformTextureSettings(new TextureImporterPlatformSettings
            {
                name = "Android", overridden = true, format = TextureImporterFormat.ASTC_6x6, maxTextureSize = maxSize, compressionQuality = 50,
            });
            importer.SaveAndReimport(); // textureType (Default / Normal map) is left as it is
            return true;
        }

        public static string Describe(TextureImporter importer)
        {
            var size = DeviceSize(importer, "Android");
            return $"{System.IO.Path.GetFileName(importer.assetPath)} | {size.x}x{size.y} | {DeviceFormat(importer, "Android")} | {(importer.mipmapEnabled ? "yes" : "no")} | {QuestBytes(importer) / (1024f * 1024f):F1}";
        }

        /// <summary>
        /// The bytes the texture takes on a platform ("Android" for the headset, "Standalone" for the PC): its format there,
        /// its size after Non Power of 2 and Max Size, every mip level in whole blocks. Read/Write keeps a second copy for scripts.
        /// </summary>
        public static long DeviceBytes(TextureImporter importer, string platform)
        {
            var size = DeviceSize(importer, platform);
            var (bw, bh, bytes) = Block(DeviceFormat(importer, platform));
            int levels = importer.mipmapEnabled ? 1 + (int)Math.Log(Math.Max(size.x, size.y), 2) : 1;
            long total = 0;
            for (int i = 0; i < levels; i++)
            {
                int w = Math.Max(1, size.x >> i), h = Math.Max(1, size.y >> i);
                total += (long)((w + bw - 1) / bw) * ((h + bh - 1) / bh) * bytes;
            }
            return importer.isReadable ? total * 2 : total;
        }

        /// <summary>The bytes on the headset.</summary>
        public static long QuestBytes(TextureImporter importer) => DeviceBytes(importer, "Android");

        /// <summary>
        /// The format the platform gets: the one its tab overrides, or the one Unity picks from the settings (also when the tab is
        /// ticked but its Format left on Automatic).
        /// </summary>
        public static TextureImporterFormat DeviceFormat(TextureImporter importer, string platform)
        {
            var settings = importer.GetPlatformTextureSettings(platform);
            return settings.overridden && settings.format != TextureImporterFormat.Automatic ? settings.format : importer.GetAutomaticFormat(platform);
        }

        /// <summary>The size Unity imports: the file's, scaled down to Max Size, then brought to a power of two if Non Power of 2 asks.</summary>
        public static Vector2Int DeviceSize(TextureImporter importer, string platform)
        {
            importer.GetSourceTextureWidthAndHeight(out int w, out int h);
            var settings = importer.GetPlatformTextureSettings(platform);
            int max = settings.overridden ? settings.maxTextureSize : importer.maxTextureSize, longer = Math.Max(w, h);
            if (longer > max) (w, h) = (Math.Max(1, (int)((long)w * max / longer)), Math.Max(1, (int)((long)h * max / longer)));
            return new Vector2Int(Pot(w, importer.npotScale), Pot(h, importer.npotScale));
        }

        static int Pot(int size, TextureImporterNPOTScale scale) => scale switch
        {
            TextureImporterNPOTScale.ToNearest => Mathf.ClosestPowerOfTwo(size),
            TextureImporterNPOTScale.ToLarger => Mathf.NextPowerOfTwo(size),
            TextureImporterNPOTScale.ToSmaller => Mathf.IsPowerOfTwo(size) ? size : Mathf.NextPowerOfTwo(size) / 2,
            _ => size,
        };

        /// <summary>Compressed formats are stored in blocks of pixels; uncompressed ones pixel by pixel.</summary>
        public static bool IsCompressed(TextureImporterFormat format) => Block(format).w > 1;

        // Block width, height and bytes: ASTC packs any block into 16 bytes; DXT1/ETC 4x4 into 8; DXT5, BC7, ETC2 RGBA into 16.
        static (int w, int h, int bytes) Block(TextureImporterFormat format) => format switch
        {
            TextureImporterFormat.ASTC_4x4 => (4, 4, 16),
            TextureImporterFormat.ASTC_5x5 => (5, 5, 16),
            TextureImporterFormat.ASTC_6x6 => (6, 6, 16),
            TextureImporterFormat.ASTC_8x8 => (8, 8, 16),
            TextureImporterFormat.ASTC_10x10 => (10, 10, 16),
            TextureImporterFormat.ASTC_12x12 => (12, 12, 16),
            TextureImporterFormat.DXT1 or TextureImporterFormat.DXT1Crunched or TextureImporterFormat.BC4 or TextureImporterFormat.ETC_RGB4
                or TextureImporterFormat.ETC2_RGB4 or TextureImporterFormat.ETC2_RGB4_PUNCHTHROUGH_ALPHA or TextureImporterFormat.EAC_R => (4, 4, 8),
            TextureImporterFormat.DXT5 or TextureImporterFormat.DXT5Crunched or TextureImporterFormat.BC5 or TextureImporterFormat.BC6H
                or TextureImporterFormat.BC7 or TextureImporterFormat.ETC2_RGBA8 or TextureImporterFormat.ETC2_RGBA8Crunched or TextureImporterFormat.EAC_RG => (4, 4, 16),
            TextureImporterFormat.RGB24 => (1, 1, 3),
            TextureImporterFormat.Alpha8 or TextureImporterFormat.R8 => (1, 1, 1),
            TextureImporterFormat.RGB16 or TextureImporterFormat.R16 or TextureImporterFormat.RG16 or TextureImporterFormat.ARGB16 or TextureImporterFormat.RGBA16 => (1, 1, 2),
            TextureImporterFormat.RGBAHalf => (1, 1, 8),
            TextureImporterFormat.RGBAFloat => (1, 1, 16),
            _ => (1, 1, 4),   // RGBA32, ARGB32 and anything else uncompressed
        };

        /// <summary>Every texture the materials of the open scene's renderers use, once each: switched off or not, a scene loads them all.</summary>
        public static Texture[] SceneTextures() => Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .SelectMany(r => r.sharedMaterials).Where(m => m != null).Distinct()
            .SelectMany(m => m.GetTexturePropertyNameIDs().Select(m.GetTexture))
            .Where(t => t != null && AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(t)) is TextureImporter).Distinct().ToArray();

        /// <summary>The MB the textures of the open scene take on the headset.</summary>
        public static double SceneQuestMegabytes() => SceneTextures().Sum(t => QuestBytes(Importer(t))) / (1024.0 * 1024.0);

        static TextureImporter Importer(Texture texture) => (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(texture));
    }
}
