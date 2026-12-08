using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace Rufa
{
    /// <summary>
    /// Lesson 10, the trials from the wrist: over the cured scene, each button puts back one of the studio's choices (the look,
    /// the live screens, a bigger render scale, no MSAA, HDR, the copies, no foveation) and the line on top shows what the
    /// headset measures, frames per second and GPU time over the last second. A world-space panel on the left wrist (VR) or in
    /// front of the camera on F1 (PC). At start the scene's look also decides the camera's post-processing: the studio turned
    /// it on for its look, and the cure turns it off with the look.
    /// </summary>
    public sealed class RenderingTrials : MonoBehaviour
    {
        readonly List<(string label, Func<bool> get, Action<bool> set)> trials = new();
        readonly List<TMP_Text> labels = new();
        UniversalRenderPipelineAsset asset;
        int msaa; float scale; bool hdr, depth, opaque;
        Canvas canvas;
        TMP_Text header;
        int frames; float elapsed; double gpu;

        void Start()
        {
            asset = UniversalRenderPipeline.asset;   // the headset's: in the editor, ScenePipeline has already made it current
            (msaa, scale, hdr, depth, opaque) = (asset.msaaSampleCount, asset.renderScale, asset.supportsHDR, asset.supportsCameraDepthTexture, asset.supportsCameraOpaqueTexture);
            var volumes = FindObjectsByType<Volume>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var live = FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(c => c.targetTexture != null).ToArray();

            trials.Add(("Look VHS", () => volumes.Any(v => v.isActiveAndEnabled), on =>
            {
                foreach (var v in volumes) { v.enabled = on; if (on) v.gameObject.SetActive(true); }
                Post(on);
            }));
            trials.Add(("TV vive", () => live.Any(c => c.isActiveAndEnabled), on =>
            {
                foreach (var c in live) { c.enabled = on; if (on) c.gameObject.SetActive(true); }
            }));
            trials.Add(("Scala 1,5", () => asset.renderScale > 1.25f, on => asset.renderScale = on ? 1.5f : scale));
            trials.Add(("MSAA spento", () => asset.msaaSampleCount == 1, on => asset.msaaSampleCount = on ? 1 : msaa));
            trials.Add(("HDR", () => asset.supportsHDR, on => asset.supportsHDR = on || hdr));
            trials.Add(("Copie", () => asset.supportsCameraDepthTexture && asset.supportsCameraOpaqueTexture, on =>
            {
                asset.supportsCameraDepthTexture = on || depth;
                asset.supportsCameraOpaqueTexture = on || opaque;
            }));
            // Back to the level of the scene's FoveationLevel; a scene without it has no foveation to switch off.
            trials.Add(("Foveazione spenta", () => Foveation.GetLevel() == 0f,
                on => Foveation.SetLevel(on || FindAnyObjectByType<FoveationLevel>() is not FoveationLevel f ? 0f : f.level)));

            Post(trials[0].get());
            EnsureEventSystem();
            BuildPanel();
            Attach();
        }

        static void Post(bool on)
        {
            if (Camera.main != null) Camera.main.GetUniversalAdditionalCameraData().renderPostProcessing = on;
        }

        void Update()
        {
            frames++;
            elapsed += Time.unscaledDeltaTime;
            gpu += GpuTime.LastFrameMs();
            if (elapsed >= 1f)
            {
                string time = gpu > 0 ? $"{gpu / frames:0.0} ms" : "n/d";
                header.text = $"{frames / elapsed:0} fps · GPU {time}\nscala {asset.renderScale:0.0#} · foveazione {Foveation.GetLevel():0.##}";
                frames = 0; elapsed = 0f; gpu = 0;
            }
            if (RigBootstrap.XrIsActive || Keyboard.current == null) return;
            if (Keyboard.current.f1Key.wasPressedThisFrame) Show(!canvas.gameObject.activeSelf);
            else if (canvas.gameObject.activeSelf && Cursor.lockState == CursorLockMode.Locked) canvas.gameObject.SetActive(false);
        }

        // In the editor the trials write into the URP asset, and an asset changed during Play stays changed: put it back.
        void OnDestroy()
        {
            if (asset != null)
                (asset.msaaSampleCount, asset.renderScale, asset.supportsHDR, asset.supportsCameraDepthTexture, asset.supportsCameraOpaqueTexture) = (msaa, scale, hdr, depth, opaque);
        }

        void Show(bool show)
        {
            canvas.gameObject.SetActive(show);
            Cursor.lockState = show ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = show;
        }

        static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(XRUIInputModule));
            eventSystem.GetComponent<XRUIInputModule>().enableMouseInput = true;
        }

        void BuildPanel()
        {
            canvas = new GameObject("Prove Canvas", typeof(Canvas), typeof(TrackedDeviceGraphicRaycaster)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.GetComponent<RectTransform>().sizeDelta = new Vector2(320f, 40f * trials.Count + 76f);
            canvas.transform.localScale = Vector3.one * 0.001f;

            var background = new GameObject("Sfondo", typeof(Image), typeof(VerticalLayoutGroup));
            background.transform.SetParent(canvas.transform, false);
            var rect = background.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
            background.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.8f);
            var layout = background.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.spacing = 4f;
            layout.childForceExpandHeight = false;

            header = Label(background.transform, 17f);
            header.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;
            header.text = "misuro...";
            for (int i = 0; i < trials.Count; i++)
            {
                int index = i;
                var button = new GameObject(trials[i].label, typeof(Image), typeof(Button), typeof(LayoutElement));
                button.transform.SetParent(background.transform, false);
                button.GetComponent<LayoutElement>().preferredHeight = 36f;
                button.GetComponent<Image>().color = new Color(0.2f, 0.2f, 0.25f, 1f);
                var label = Label(button.transform, 18f);
                label.rectTransform.anchorMin = Vector2.zero; label.rectTransform.anchorMax = Vector2.one;
                label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
                labels.Add(label);
                Refresh(index);
                button.GetComponent<Button>().onClick.AddListener(() => { trials[index].set(!trials[index].get()); Refresh(index); });
            }
        }

        static TMP_Text Label(Transform parent, float size)
        {
            var text = new GameObject("Testo", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            text.transform.SetParent(parent, false);
            text.fontSize = size;
            text.alignment = TextAlignmentOptions.Center;
            return text;
        }

        void Refresh(int index) => labels[index].text = $"{trials[index].label}: {(trials[index].get() ? "ON" : "OFF")}";

        void Attach()
        {
            if (RigBootstrap.XrIsActive)
            {
                // Asked to the rig, not found by name: the rig keeps the controllers off until it sees them tracked.
                var rig = FindFirstObjectByType<XRInputModalityManager>();
                var wrist = rig != null ? rig.leftController : null;
                if (wrist == null) { Debug.LogWarning("RenderingTrials: no left controller in the XR rig, panel left at the origin."); return; }
                canvas.transform.SetParent(wrist.transform, false);
                canvas.transform.localPosition = new Vector3(0f, 0.08f, -0.05f);
                canvas.transform.localRotation = Quaternion.Euler(60f, 0f, 0f);
                return;
            }
            canvas.gameObject.AddComponent<GraphicRaycaster>();   // the mouse clicks through this one; the VR ray uses the tracked-device one
            if (Camera.main != null)
            {
                canvas.transform.SetParent(Camera.main.transform, false);
                canvas.transform.localPosition = new Vector3(0f, 0f, 0.8f);
            }
            canvas.gameObject.SetActive(false);   // F1 shows it
        }
    }
}
