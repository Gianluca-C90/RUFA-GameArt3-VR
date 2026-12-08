using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Rendering;

namespace Rufa
{
    /// <summary>
    /// Gives a scene its own quality level (and so its own URP asset) while it plays, so one project can hold a scene
    /// with deliberately wrong URP settings next to scenes that keep the project's. Switching the level, instead of
    /// replacing the asset of the current level, leaves the project settings untouched: in the editor, Play mode
    /// changes to QualitySettings would otherwise be saved. The one exception is in the editor's Play, for a level
    /// the platform leaves out: see SwapInEditor.
    /// </summary>
    [DefaultExecutionOrder(-1000)] // before anything that reads UniversalRenderPipeline.asset in Awake
    public sealed class ScenePipeline : MonoBehaviour
    {
        public string qualityLevel = "Demo";
        int previous = -1;
        RenderPipelineAsset replaced;
        bool swapped;

        void Awake()
        {
            int level = System.Array.IndexOf(QualitySettings.names, qualityLevel);
            if (level < 0 && SwapInEditor()) return;
            if (level < 0) { Debug.LogError($"ScenePipeline: quality level '{qualityLevel}' not found (Project Settings > Quality)."); return; }
            previous = QualitySettings.GetQualityLevel();
            QualitySettings.SetQualityLevel(level, true);
        }

        void OnDestroy()
        {
            if (swapped) QualitySettings.renderPipeline = replaced;
            if (previous >= 0) QualitySettings.SetQualityLevel(previous, true);
        }

        // In Play the editor keeps only the levels of the platform it is set to: with the editor set for the PC, the
        // headset's level is not there, not even in the editor's copy of the settings. The file on disk has them all:
        // the level's asset, found there, takes the place of the current level's until Play ends; OnDestroy puts the old one back.
        bool SwapInEditor()
        {
#if UNITY_EDITOR
            foreach (var entry in System.IO.File.ReadAllText("ProjectSettings/QualitySettings.asset").Split("  - serializedVersion:"))
            {
                if (!Regex.IsMatch(entry, $@"^\s*name: {Regex.Escape(qualityLevel)}\s*$", RegexOptions.Multiline)) continue;
                string guid = Regex.Match(entry, @"customRenderPipeline: \{fileID: \d+, guid: (\w+)").Groups[1].Value;
                replaced = QualitySettings.renderPipeline;
                QualitySettings.renderPipeline = UnityEditor.AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(UnityEditor.AssetDatabase.GUIDToAssetPath(guid));
                return swapped = true;
            }
#endif
            return false;
        }
    }
}
