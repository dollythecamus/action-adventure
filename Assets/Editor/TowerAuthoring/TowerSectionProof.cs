using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using ActionAdventure.TowerAuthoring;

namespace ActionAdventure.EditorTools.TowerAuthoring
{
    /// <summary>
    /// Renders the alert transition from one fixed pose: calm, rising, pursuit peak, pursuit trough,
    /// and a 12-frame clip. The same controller evaluator drives the game, so the stills cannot agree
    /// with the code and disagree with play.
    /// </summary>
    internal static class TowerSectionProof
    {
        const int Width = 1280;
        const int Height = 720;
        const string Dir = "Assets/Screenshots/tower-authoring/";

        [MenuItem("Action Adventure/Tower Authoring/Render Alert Proof")]
        static void RenderActive()
        {
            try
            {
                var section = TowerRecipeIO.SectionForScene(SceneManager.GetActiveScene().path);
                Debug.Log(Render(section));
            }
            catch (Exception ex) { Debug.LogError("[TowerProof] " + ex); }
        }

        internal static string Render(TowerSectionTarget section)
        {
            if (section == null) throw new InvalidOperationException("No section selected.");
            var scene = SceneManager.GetActiveScene();
            if (scene.path != section.scene) throw new InvalidOperationException("Open the section scene first.");
            if (scene.isDirty) throw new InvalidOperationException("Save the section scene before rendering proof.");
            if (Application.isPlaying) throw new InvalidOperationException("Exit Play Mode before rendering proof.");
            var controller = TowerAlertService.Find(scene);
            if (controller == null || controller.profile == null) throw new InvalidOperationException("The section has no alert controller.");
            if (!AssetDatabase.IsValidFolder("Assets/Screenshots")) AssetDatabase.CreateFolder("Assets", "Screenshots");
            if (!AssetDatabase.IsValidFolder(Dir.TrimEnd('/'))) AssetDatabase.CreateFolder("Assets/Screenshots", "tower-authoring");

            var generated = controller.transform;
            var bounds = Bounds(generated);
            var hidden = new List<(GameObject node, bool active)>();
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                var other = SceneManager.GetSceneAt(i);
                if (other == scene || !other.isLoaded) continue;
                foreach (var root in other.GetRootGameObjects())
                {
                    hidden.Add((root, root.activeSelf));
                    root.SetActive(false);
                }
            }
            var cameraObject = new GameObject("Tower Proof Camera");
            var volumeObject = new GameObject("Tower Proof Volume");
            RenderTexture target = null;
            try
            {
                var camera = cameraObject.AddComponent<Camera>();
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.01f, .012f, .016f, 1f);
                camera.fieldOfView = 75f;
                camera.nearClipPlane = .05f;
                camera.farClipPlane = 120f;
                camera.allowHDR = true;
                var pose = Pose(controller.transform);
                cameraObject.transform.position = pose.position;
                cameraObject.transform.rotation = pose.rotation;
                var data = camera.GetUniversalAdditionalCameraData();
                if (data != null) data.renderPostProcessing = true;

                var previousAmbient = RenderSettings.ambientMode;
                var previousAmbientLight = RenderSettings.ambientLight;
                RenderSettings.ambientMode = AmbientMode.Flat;
                RenderSettings.ambientLight = new Color(.055f, .06f, .075f);
                var profile = ProofProfile();
                if (profile != null)
                {
                    var volume = volumeObject.AddComponent<Volume>();
                    volume.isGlobal = true;
                    volume.priority = 10f;
                    volume.sharedProfile = profile;
                }

                target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
                camera.targetTexture = target;
                var previous = RenderTexture.active;
                var outputs = new List<string>();
                try
                {
                    outputs.Add(Capture(camera, target, controller, section.id + "_calm", TowerAlertState.Calm, 0f));
                    outputs.Add(Capture(camera, target, controller, section.id + "_rising", TowerAlertState.Search,
                        controller.profile.searchSeconds));
                    var peak = controller.profile.transitionSeconds + (controller.profile.blinkHz <= 0f ? 1f : .25f / controller.profile.blinkHz);
                    var trough = controller.profile.transitionSeconds + (controller.profile.blinkHz <= 0f ? 1f : .75f / controller.profile.blinkHz);
                    outputs.Add(Capture(camera, target, controller, section.id + "_pursuit_peak", TowerAlertState.Pursuit, peak));
                    outputs.Add(Capture(camera, target, controller, section.id + "_pursuit_trough", TowerAlertState.Pursuit, trough));
                    for (int i = 0; i < 12; i++)
                    {
                        var t = i / 11f * 2.4f;
                        outputs.Add(Capture(camera, target, controller, section.id + "_transition_" + i.ToString("00"), TowerAlertState.Pursuit, t));
                    }
                }
                finally
                {
                    RenderTexture.active = previous;
                    controller.ApplyPreview(TowerAlertState.Calm, 0f);
                    RenderSettings.ambientMode = previousAmbient;
                    RenderSettings.ambientLight = previousAmbientLight;
                    camera.targetTexture = null;
                }
                AssetDatabase.Refresh();
                var report = new TowerReport { command = "proof", section = section.id };
                report.outputs.AddRange(outputs);
                report.fixtureCounts = controller.GetComponentsInChildren<TowerFixtureBinding>(true)
                    .GroupBy(f => f.category).ToDictionary(g => g.Key.ToString(), g => g.Count());
                report.lightCount = controller.GetComponentsInChildren<Light>(true).Length;
                report.emissiveCount = controller.GetComponentsInChildren<Renderer>(true).Count(TowerAlertService.IsEmissive);
                var json = TowerRecipeIO.OutputDir + section.id + "-proof.json";
                TowerRecipeIO.Output(json, ".json", TowerRecipeIO.Format(report));
                return TowerRecipeIO.Format(report);
            }
            finally
            {
                if (target != null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
                UnityEngine.Object.DestroyImmediate(cameraObject);
                UnityEngine.Object.DestroyImmediate(volumeObject);
                for (int i = 0; i < hidden.Count; i++) if (hidden[i].node != null) hidden[i].node.SetActive(hidden[i].active);
            }
        }

        static string Capture(Camera camera, RenderTexture target, TowerAlertController controller, string name,
            TowerAlertState state, float seconds)
        {
            controller.ApplyPreview(state, seconds);
            camera.Render();
            var previous = RenderTexture.active;
            RenderTexture.active = target;
            var texture = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            texture.Apply();
            RenderTexture.active = previous;
            var path = Dir + name + ".png";
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            return path;
        }

        static Bounds Bounds(Transform root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) return new Bounds(Vector3.zero, Vector3.one * 4f);
            var bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }

        static (Vector3 position, Quaternion rotation) Pose(Transform generated)
        {
            var markers = generated.GetComponentsInChildren<TowerSectionMarker>(true);
            for (int i = 0; i < markers.Length; i++)
                if (markers[i].kind == TowerSectionMarkerKind.ProofCamera)
                    return (markers[i].transform.position, markers[i].transform.rotation);
            var placement = generated.GetComponentInChildren<TowerPlacement>();
            if (placement != null)
                return (placement.transform.position + placement.transform.rotation * new Vector3(0f, 1.6f, .9f), placement.transform.rotation);
            var bounds = Bounds(generated);
            return (new Vector3(bounds.center.x, bounds.min.y + 1.6f, bounds.min.z + 1.2f), Quaternion.identity);
        }

        static VolumeProfile ProofProfile()
        {
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var color = profile.Add<ColorAdjustments>(true);
            color.postExposure.Override(.55f);
            color.contrast.Override(12f);
            color.saturation.Override(-6f);
            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1.1f);
            bloom.intensity.Override(.7f);
            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.Neutral);
            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(.32f);
            return profile;
        }
    }
}
