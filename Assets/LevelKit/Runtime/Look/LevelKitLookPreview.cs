using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
#endif

namespace ActionAdventure.LevelKit
{
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class LevelKitLookPreview : MonoBehaviour
    {
        public enum Mood { Calm, Search, Pursuit }

        [SerializeField, Tooltip("Hold pursuit lights at a steady level instead of pulsing.")]
        private bool reducedFlash = false;
        [SerializeField, Range(0.1f, 2f), Tooltip("Pursuit pulses per second.")]
        private float pulseFrequency = 0.9f;
        [SerializeField, Range(0f, 0.8f), Tooltip("How far pursuit fixtures dip below their peak intensity.")]
        private float pulseDepth = 0.65f;

        private static readonly Color AlertRed = new Color(1f, 0.025f, 0.01f);
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        private const double ScanInterval = 0.25;

        private readonly List<LevelKitLookFixture> fixtures = new List<LevelKitLookFixture>();
        private readonly List<Material> materials = new List<Material>();
        private readonly Dictionary<Light, LightTarget> lightTargets = new Dictionary<Light, LightTarget>();
        private readonly Dictionary<(Renderer, int), EmissionTarget> emissionTargets = new Dictionary<(Renderer, int), EmissionTarget>();
        private readonly List<Light> staleLights = new List<Light>();
        private readonly List<(Renderer, int)> staleEmission = new List<(Renderer, int)>();
        private int scan;
        private double nextScan;
        private double pursuitStart;
        private Mood currentMood;

        public Mood CurrentMood => currentMood;

        public void SetMood(Mood mood)
        {
            bool startPursuit = currentMood != mood && mood == Mood.Pursuit;
            currentMood = mood;
#if UNITY_EDITOR
            if (!Application.IsPlaying(gameObject))
            {
                if (!CanPreviewInEdit()) return;
                startPursuit |= !IsEditPreviewActive;
                IsEditPreviewActive = true;
            }
#endif
            double now = Clock();
            if (startPursuit) pursuitStart = now;
            if (isActiveAndEnabled) Apply(now, rescan: true);
        }

        private void OnEnable()
        {
            nextScan = double.NegativeInfinity;
#if UNITY_EDITOR
            EditorApplication.update += OnEditorUpdate;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            EditorSceneManager.sceneSaving += OnSceneSaving;
            AssemblyReloadEvents.beforeAssemblyReload += StopEditPreview;
            EditorApplication.quitting += StopEditPreview;
#endif
        }

        private void OnDisable()
        {
#if UNITY_EDITOR
            EditorApplication.update -= OnEditorUpdate;
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorSceneManager.sceneSaving -= OnSceneSaving;
            AssemblyReloadEvents.beforeAssemblyReload -= StopEditPreview;
            EditorApplication.quitting -= StopEditPreview;
            IsEditPreviewActive = false;
#endif
            ReleaseTargets();
        }

        private void Update()
        {
#if UNITY_EDITOR
            if (!Application.IsPlaying(gameObject)) return;
#endif
            Apply(Clock());
        }

        private double Clock()
        {
#if UNITY_EDITOR
            if (!Application.IsPlaying(gameObject)) return EditorApplication.timeSinceStartup;
#endif
            return Time.unscaledTimeAsDouble;
        }

        private void Apply(double now, bool rescan = false)
        {
            if (rescan || now >= nextScan)
            {
                ScanTargets();
                nextScan = now + ScanInterval;
            }

            double cycles = (now - pursuitStart) * Mathf.Clamp(pulseFrequency, 0.1f, 2f);
            float depth = Mathf.Clamp(pulseDepth, 0f, 0.8f);
            foreach (var target in lightTargets.Values)
            {
                if (!target.Light) continue;
                GetLook(target, cycles, depth, out bool useAuthored, out bool on, out float strength);
                Color color = useAuthored || !on ? target.Color : AlertRed;
                bool enabled = useAuthored ? target.Enabled : on;
                float intensity = enabled ? target.Intensity * strength : 0f;
                if (target.Light.color != color) target.Light.color = color;
                if (target.Light.intensity != intensity) target.Light.intensity = intensity;
                if (target.Light.enabled != enabled) target.Light.enabled = enabled;
            }

            foreach (var target in emissionTargets.Values)
            {
                if (!target.Renderer) continue;
                GetLook(target, cycles, depth, out bool useAuthored, out bool on, out float strength);
                if (useAuthored)
                {
                    RestoreEmission(target);
                    continue;
                }

                float minimumPeak = target.Role switch
                {
                    LevelKitLookFixture.Role.BaseStrip => currentMood == Mood.Search ? 1.5f : 2.35f,
                    LevelKitLookFixture.Role.Streaks => 2.75f,
                    _ => 2.35f
                };
                Color color = on ? AlertRed * (Mathf.Max(minimumPeak, target.Peak) * strength) : Color.black;
                if (target.Applied && target.LastColor == color) continue;
                target.Block.SetColor(EmissionColor, color);
                target.Renderer.SetPropertyBlock(target.Block, target.Slot);
                target.Applied = true;
                target.LastColor = color;
            }
        }

        private void GetLook(Target target, double cycles, float depth, out bool useAuthored, out bool on, out float strength)
        {
            useAuthored = target.Role == LevelKitLookFixture.Role.WorkLight && currentMood != Mood.Pursuit;
            on = useAuthored || currentMood == Mood.Pursuit ||
                (target.Role == LevelKitLookFixture.Role.BaseStrip && currentMood == Mood.Search);
            strength = 1f;
            if (currentMood != Mood.Pursuit || target.Role is not (LevelKitLookFixture.Role.PulseLight or LevelKitLookFixture.Role.WorkLight)) return;

            // Quarter-cycle offsets stagger pools without sharp on/off flashes.
            float wave = reducedFlash ? 0.5f : (float)(0.5 + 0.5 * Math.Cos((cycles + (target.Phase % 4) * 0.25) * (2 * Math.PI)));
            strength = Mathf.Lerp(1f - depth, 1f, wave);
        }

        private void ScanTargets()
        {
            ++scan;
            GetComponentsInChildren(false, fixtures);
            foreach (var fixture in fixtures)
            {
                if (!fixture.isActiveAndEnabled || fixture.GetComponentInParent<LevelKitLookPreview>(true) != this) continue;
                if (fixture.Lights != null)
                {
                    foreach (var light in fixture.Lights)
                    {
                        if (!Owns(light)) continue;
                        if (!lightTargets.TryGetValue(light, out var target))
                            lightTargets.Add(light, target = new LightTarget(light));
                        Mark(target, fixture);
                    }
                }
                if (fixture.Emissives == null) continue;
                foreach (var renderer in fixture.Emissives)
                {
                    if (!Owns(renderer)) continue;
                    renderer.GetSharedMaterials(materials);
                    for (int slot = 0; slot < materials.Count; ++slot)
                    {
                        var material = materials[slot];
                        if (!material || !material.HasProperty(EmissionColor)) continue;
                        var key = (renderer, slot);
                        if (emissionTargets.TryGetValue(key, out var target) && target.Material != material)
                        {
                            RestoreEmission(target);
                            target = null;
                        }
                        if (target == null) emissionTargets[key] = target = new EmissionTarget(renderer, slot, material);
                        Mark(target, fixture);
                    }
                }
            }

            foreach (var pair in lightTargets)
            {
                if (pair.Value.Scan == scan) continue;
                RestoreLight(pair.Value);
                staleLights.Add(pair.Key);
            }
            foreach (var light in staleLights) lightTargets.Remove(light);
            staleLights.Clear();

            foreach (var pair in emissionTargets)
            {
                if (pair.Value.Scan == scan) continue;
                RestoreEmission(pair.Value, checkSlot: true);
                staleEmission.Add(pair.Key);
            }
            foreach (var key in staleEmission) emissionTargets.Remove(key);
            staleEmission.Clear();
        }

        private bool Owns(Component target) => target && target.transform.IsChildOf(transform) &&
            target.GetComponentInParent<LevelKitLookPreview>(true) == this;

        private void Mark(Target target, LevelKitLookFixture fixture)
        {
            if (target.Scan == scan) return; // First fixture owns the target if accidentally assigned twice.
            target.Scan = scan;
            target.Role = fixture.LookRole;
            target.Phase = fixture.Phase;
        }

        private void ReleaseTargets()
        {
            foreach (var target in lightTargets.Values) RestoreLight(target);
            foreach (var target in emissionTargets.Values) RestoreEmission(target, checkSlot: true);
            lightTargets.Clear();
            emissionTargets.Clear();
            nextScan = double.NegativeInfinity;
        }

        private static void RestoreLight(LightTarget target)
        {
            if (!target.Light) return;
            if (target.Light.color != target.Color) target.Light.color = target.Color;
            if (target.Light.intensity != target.Intensity) target.Light.intensity = target.Intensity;
            if (target.Light.enabled != target.Enabled) target.Light.enabled = target.Enabled;
        }

        private void RestoreEmission(EmissionTarget target, bool checkSlot = false)
        {
            if (!target.Applied || !target.Renderer) return;
            target.Applied = false;
            if (checkSlot)
            {
                target.Renderer.GetSharedMaterials(materials);
                if (target.Slot >= materials.Count) return;
            }
            target.Renderer.SetPropertyBlock(target.Original.isEmpty ? null : target.Original, target.Slot);
        }

        private abstract class Target
        {
            public int Scan;
            public LevelKitLookFixture.Role Role;
            public int Phase;
        }

        private sealed class LightTarget : Target
        {
            public readonly Light Light;
            public readonly Color Color;
            public readonly float Intensity;
            public readonly bool Enabled;

            public LightTarget(Light light)
            {
                Light = light;
                Color = light.color;
                Intensity = light.intensity;
                Enabled = light.enabled;
            }
        }

        private sealed class EmissionTarget : Target
        {
            public readonly Renderer Renderer;
            public readonly int Slot;
            public readonly Material Material;
            public readonly MaterialPropertyBlock Original = new MaterialPropertyBlock();
            public readonly MaterialPropertyBlock Block = new MaterialPropertyBlock();
            public readonly float Peak;
            public bool Applied;
            public Color LastColor;

            public EmissionTarget(Renderer renderer, int slot, Material material)
            {
                Renderer = renderer;
                Slot = slot;
                Material = material;
                renderer.GetPropertyBlock(Original, slot);
                // An indexed block overrides the whole renderer block; carry its other properties forward.
                if (Original.isEmpty) renderer.GetPropertyBlock(Block);
                else renderer.GetPropertyBlock(Block, slot);
                Color authored = Block.HasColor(EmissionColor) ? Block.GetColor(EmissionColor) : material.GetColor(EmissionColor);
                Peak = Mathf.Max(1f, authored.maxColorComponent);
            }
        }

#if UNITY_EDITOR
        public bool IsEditPreviewActive { get; private set; }

        public void StopEditPreview()
        {
            if (!IsEditPreviewActive) return;
            IsEditPreviewActive = false;
            ReleaseTargets();
            SceneView.RepaintAll();
        }

        private bool CanPreviewInEdit() => isActiveAndEnabled && !EditorApplication.isPlayingOrWillChangePlaymode &&
            gameObject.scene.IsValid() && !EditorUtility.IsPersistent(gameObject) && PrefabStageUtility.GetPrefabStage(gameObject) == null;

        private void OnEditorUpdate()
        {
            if (!IsEditPreviewActive || Application.IsPlaying(gameObject)) return;
            if (!CanPreviewInEdit())
            {
                StopEditPreview();
                return;
            }
            Apply(Clock());
            SceneView.RepaintAll();
        }

        private void OnSceneSaving(Scene scene, string path)
        {
            // Light properties (unlike property blocks) are serializable. Restore them before
            // the scene is written. The next editor tick rebinds and resumes the same preview.
            if (IsEditPreviewActive && gameObject.scene == scene) ReleaseTargets();
        }

        private void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingEditMode && state != PlayModeStateChange.ExitingPlayMode) return;
            StopEditPreview();
            ReleaseTargets();
            currentMood = Mood.Calm;
        }
#endif
    }
}
