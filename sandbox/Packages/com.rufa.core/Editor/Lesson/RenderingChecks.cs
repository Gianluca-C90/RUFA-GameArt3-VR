using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;

namespace Rufa.Editor
{
    /// <summary>
    /// What the lesson 10 tutorial checks in the living room: the URP asset of the headset, the look switched off, the live
    /// screens turned into still images, the OpenXR settings of the project for the headset, and the occlusion baked into a
    /// material in Blender.
    /// </summary>
    public static class RenderingChecks
    {
        /// <summary>The quality level the headset draws with (Project Settings ▸ Quality, the default for Android).</summary>
        public const string HeadsetQuality = "Mobile";

        public static UniversalRenderPipelineAsset HeadsetAsset() =>
            QualitySettings.GetRenderPipelineAssetAt(Array.IndexOf(QualitySettings.names, HeadsetQuality)) as UniversalRenderPipelineAsset;

        /// <summary>MSAA 4x, render scale 1, no HDR, no Depth Texture and no Opaque Texture: what Meta asks of a Quest app.</summary>
        public static bool HeadsetAssetRight() => HeadsetAsset() is UniversalRenderPipelineAsset a && a.msaaSampleCount == 4
            && Mathf.Approximately(a.renderScale, 1f) && !a.supportsHDR && !a.supportsCameraDepthTexture && !a.supportsCameraOpaqueTexture;

        // A root of the open scene, found even when the student has switched it off.
        static GameObject Root(string name) => SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(g => g.name == name);

        /// <summary>The root is still there (the PC version may want its look back), and no Volume under it is drawing an effect.</summary>
        public static bool PostOff(string root) => Root(root) is GameObject go && !go.GetComponentsInChildren<Volume>(true)
            .Any(v => v.isActiveAndEnabled && v.weight > 0f && v.sharedProfile != null && v.sharedProfile.components.Any(c => c.active));

        /// <summary>
        /// No camera under the root draws, no material under it shows a RenderTexture, and every screen ("Schermo ...") shows an
        /// image: the still taken from its camera, not a black screen.
        /// </summary>
        public static bool ScreensStill(string root)
        {
            if (Root(root) is not GameObject go) return false;
            // a screen is a material called "Schermo ...", wherever it sits: the glass of a TV or a quad on a mirror
            var materials = go.GetComponentsInChildren<Renderer>(true).SelectMany(r => r.sharedMaterials).Where(m => m != null).Distinct().ToArray();
            var screens = materials.Where(m => m.name.StartsWith("Schermo")).ToArray();
            return screens.Length > 0 && !go.GetComponentsInChildren<Camera>(true).Any(c => c.isActiveAndEnabled)
                && !materials.Any(m => m.GetTexturePropertyNames().Any(p => m.GetTexture(p) is RenderTexture))
                && screens.All(m => m.mainTexture is Texture2D);
        }

        static OpenXRSettings Headset => OpenXRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.Android);

        public static bool SinglePass() => Headset is OpenXRSettings s && s.renderMode == OpenXRSettings.RenderMode.SinglePassInstanced;

        public static bool FoveatedOn() => Headset is OpenXRSettings s && s.GetFeature<FoveatedRenderingFeature>() is FoveatedRenderingFeature f && f.enabled
            && s.foveatedRenderingApi == OpenXRSettings.BackendFovationApi.SRPFoveation;

        public static bool QuestOptions() => Headset is OpenXRSettings s && s.symmetricProjection && s.optimizeBufferDiscards
            && s.multiviewRenderRegionsOptimizationMode != OpenXRSettings.MultiviewRenderRegionsOptimizationMode.None;

        public static bool DynamicResolution() => Headset is OpenXRSettings s && s.GetFeature<AutomaticDynamicResolutionFeature>() is AutomaticDynamicResolutionFeature f && f.enabled;

        /// <summary>
        /// The student's copy of the material has an image in its Occlusion Map with both light and shade in it: a bake, not
        /// an empty or plain white slot. Read from the file, which keeps the pixels the import may have compressed away.
        /// </summary>
        public static bool OcclusionBaked(string material)
        {
            var found = AssetDatabase.FindAssets($"{material} t:Material", new[] { "Assets" }).Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => Path.GetFileNameWithoutExtension(p) == material).Select(AssetDatabase.LoadAssetAtPath<Material>).FirstOrDefault();
            if (found == null || !found.HasProperty("_OcclusionMap") || found.GetTexture("_OcclusionMap") is not Texture2D map) return false;
            string file = AssetDatabase.GetAssetPath(map);
            if (!File.Exists(file)) return false;   // one of Unity's own textures, white or grey, is no bake
            var image = new Texture2D(2, 2);
            try
            {
                if (!image.LoadImage(File.ReadAllBytes(file))) return false;
                var pixels = image.GetPixels32();
                return pixels.Count(p => p.g > 128) > pixels.Length / 10 && pixels.Count(p => p.g < 200) > pixels.Length / 100;
            }
            finally { UnityEngine.Object.DestroyImmediate(image); }
        }

        public const string MeasuresTemplate =
@"# Le misure della lezione 10

Al posto di ogni segnaposto tra « » scrivi il tuo numero o il tuo testo. Le foto stanno in questa cartella.

## Il salotto
I pixel di un occhio a render scale 1,0 e a 1,5, il conto a mano: «da scrivere»
Le passate nel Render Graph Viewer prima e dopo la cura: «da scrivere»
Il curatore, il dopo tiene l'aspetto del cliente? «da scrivere»

## Il visore
Il tempo della GPU con tutto curato: «da scrivere»
Look VHS acceso: «da scrivere»
TV vive accese: «da scrivere»
Scala 1,5: «da scrivere»
MSAA spento: «da scrivere»
HDR acceso: «da scrivere»
Copie accese: «da scrivere»
Foveazione spenta: «da scrivere»

## Il laboratorio
Il mobile, cosa cambia con l'ombra cotta: «da scrivere»

## Il tuo progetto
Cosa hai cambiato nella tua scena: «da scrivere»
";
    }
}
