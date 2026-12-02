using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Rufa.Editor
{
    /// <summary>
    /// What the lesson 9 tutorial checks in the alley: textures compressed on the headset, with mipmaps, normal maps and data
    /// maps imported as what they are, each object with as many pixels per metre as the brief asks, see-through textures that
    /// keep their coverage, the scene within its memory on the headset, and the utility box's UVs remade to fill the square.
    /// Nothing is cured by deleting, moving or swapping a texture for a smaller file.
    /// </summary>
    public static class TextureChecks
    {
        /// <summary>The folder the lesson's textures live in: a swapped texture comes from somewhere else.</summary>
        public static string SampleFolder = "Lezione 09 - Texture";

        static readonly string[] DataSlots = { "_MetallicGlossMap", "_SpecGlossMap", "_OcclusionMap" };

        /// <summary>Every texture slot of every material under the root, with the material and the property it sits in.</summary>
        public static IEnumerable<(Material material, string property, Texture texture)> Slots(GameObject root) =>
            root.GetComponentsInChildren<Renderer>(true).SelectMany(r => r.sharedMaterials).Where(m => m != null).Distinct()
                .SelectMany(m => m.GetTexturePropertyNames().Select(p => (m, p, m.GetTexture(p)))).Where(s => s.Item3 != null);

        static TextureImporter ImporterOf(Texture texture) => AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(texture)) as TextureImporter;

        static List<TextureImporter> Importers(GameObject root) => Slots(root).Select(s => ImporterOf(s.texture)).Where(i => i != null).Distinct().ToList();

        public static bool Compressed(string root) => GameObject.Find(root) is GameObject go && Importers(go) is var all && all.Count > 0
            && all.All(i => TextureTools.IsCompressed(TextureTools.DeviceFormat(i, "Android")));

        public static bool Mipmapped(string root) => GameObject.Find(root) is GameObject go && Importers(go) is var all && all.Count > 0 && all.All(i => i.mipmapEnabled);

        /// <summary>
        /// Every map is imported as what its slot reads: a Normal Map as type Normal map; a metal, smoothness or occlusion map as
        /// data (type Default, sRGB off); a colour as a colour (type Default, sRGB on).
        /// </summary>
        public static bool NormalMapsRight(string root) => GameObject.Find(root) is GameObject go && Slots(go).All(s =>
            ImporterOf(s.texture) is not TextureImporter i || s.property switch
            {
                "_BumpMap" => i.textureType == TextureImporterType.NormalMap,
                "_BaseMap" or "_MainTex" => i.textureType == TextureImporterType.Default && i.sRGBTexture,
                _ => !DataSlots.Contains(s.property) || i.textureType == TextureImporterType.Default && !i.sRGBTexture,
            });

        /// <summary>
        /// Pixels of each part's Base Map per metre of its surface on the headset: the UV area, scaled by the tiling and the
        /// imported size, over the area in the world.
        /// </summary>
        public static IEnumerable<float> Densities(Renderer renderer)
        {
            if (!renderer.TryGetComponent(out MeshFilter filter) || filter.sharedMesh is not Mesh mesh) yield break;
            var world = mesh.vertices.Select(v => renderer.transform.TransformPoint(v)).ToArray();
            var uv = mesh.uv;
            if (uv.Length != world.Length) yield break;
            for (int part = 0; part < mesh.subMeshCount && part < renderer.sharedMaterials.Length; part++)
            {
                var material = renderer.sharedMaterials[part];
                if (material == null || !material.HasProperty("_BaseMap") || material.GetTexture("_BaseMap") is not Texture texture
                    || ImporterOf(texture) is not TextureImporter importer) continue;
                var scale = Vector2.Scale(material.GetTextureScale("_BaseMap"), TextureTools.DeviceSize(importer, "Android"));
                double pixels = 0, metres = 0;
                var t = mesh.GetTriangles(part);
                for (int i = 0; i < t.Length; i += 3)
                {
                    metres += Vector3.Cross(world[t[i + 1]] - world[t[i]], world[t[i + 2]] - world[t[i]]).magnitude / 2;
                    Vector2 a = Vector2.Scale(uv[t[i]], scale), b = Vector2.Scale(uv[t[i + 1]], scale), c = Vector2.Scale(uv[t[i + 2]], scale);
                    pixels += Mathf.Abs((b.x - a.x) * (c.y - a.y) - (c.x - a.x) * (b.y - a.y)) / 2;
                }
                if (metres > 0) yield return (float)System.Math.Sqrt(pixels / metres);
            }
        }

        public static bool DensityWithin(string root, float min, float max) => GameObject.Find(root) is GameObject go
            && go.GetComponentsInChildren<Renderer>(true).SelectMany(Densities).ToList() is var all && all.Count > 0 && all.All(d => d >= min && d <= max);

        /// <summary>The textures of see-through materials (Alpha Clipping) keep their coverage in the mipmaps, so a fence does not fade away in the distance.</summary>
        public static bool Coverage(string root) => GameObject.Find(root) is GameObject go
            && Slots(go).Where(s => s.property == "_BaseMap" && s.material.IsKeywordEnabled("_ALPHATEST_ON")).ToList() is var cut && cut.Count > 0
            && cut.All(s => ImporterOf(s.texture) is TextureImporter i && i.mipMapsPreserveCoverage);

        /// <summary>
        /// The textures of the open scene take at most the given MB on the headset (the same count as the RUFA tool); every root
        /// given is there and untouched, every part under them still has its colour, and every texture of their materials is
        /// still one of the lesson's, not a smaller file put in its place. Glass is clear on purpose and has no colour map.
        /// </summary>
        public static bool TexturesAtMost(float megabytes, params string[] roots)
        {
            var found = roots.Select(GameObject.Find).ToList();
            if (found.Count == 0 || found.Any(go => go == null || !GeometryChecks.Untouched(go))) return false;
            bool Lesson(Texture t) => t != null && AssetDatabase.GetAssetPath(t).Contains("/" + SampleFolder + "/");
            var parts = found.SelectMany(go => go.GetComponentsInChildren<Renderer>(true)).SelectMany(r => r.sharedMaterials).ToList();
            return parts.All(m => m != null && (m.name.EndsWith("_glass") || m.HasProperty("_BaseMap") && Lesson(m.GetTexture("_BaseMap"))))
                && found.SelectMany(Slots).All(s => Lesson(s.texture))
                && TextureTools.SceneQuestMegabytes() <= megabytes;
        }

        /// <summary>
        /// The model's first UV map stays in the 0-1 square, no triangle overlaps another, and the islands cover at least the given
        /// percentage of the square; the Base Map of the utility box in the scene is at most 1024 on the headset.
        /// </summary>
        public static bool FullUvs(string modelPath, float percent)
        {
            var meshes = AssetDatabase.LoadAllAssetsAtPath(modelPath).OfType<Mesh>().ToArray();
            if (meshes.Length == 0) return false;
            foreach (var mesh in meshes)
            {
                var (covered, twice) = LightingChecks.Cells(mesh, 0);
                if (covered <= 0 || twice > 0.005f * covered || covered < percent / 100f * LightingChecks.Grid * LightingChecks.Grid) return false;
            }
            return GameObject.Find("Laboratorio") is GameObject lab && lab.GetComponentsInChildren<Renderer>(true) is var boxes && boxes.Length > 0
                && boxes.SelectMany(r => r.sharedMaterials).All(m => m != null && m.GetTexture("_BaseMap") is Texture t && ImporterOf(t) is TextureImporter i
                    && TextureTools.DeviceSize(i, "Android") is var size && Mathf.Max(size.x, size.y) <= 1024);
        }

        public const string MeasuresTemplate =
@"# Le misure della lezione 9

Al posto di ogni segnaposto tra « » scrivi il tuo numero o il tuo testo. Le foto stanno in questa cartella.

## Il vicolo
Il conto a mano della texture del topo: «da scrivere»
L'ingresso, la memoria delle texture sul visore prima: «da scrivere»
L'ingresso, la memoria delle texture sul visore dopo: «da scrivere»
Le saracinesche, la memoria prima e dopo: «da scrivere»
Il cancello, la memoria prima e dopo: «da scrivere»
La scala antincendio, la memoria prima e dopo: «da scrivere»
Il curatore, da vicino ha riconosciuto la foto curata? E da lontano? In ogni tratto: «da scrivere»

## Il laboratorio
La centralina, quanto spazio usavano le UV prima e quanto dopo: «da scrivere»
La centralina, la memoria della texture prima e dopo: «da scrivere»

## Il tuo progetto
La memoria delle texture sul visore prima: «da scrivere»
Cosa hai cambiato: «da scrivere»
La memoria delle texture sul visore dopo: «da scrivere»
Le texture che hai tenuto a 2048 o più, e perché: «da scrivere»
";
    }
}
