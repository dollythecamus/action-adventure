using System;
using System.Collections.Generic;
using UnityEngine;

namespace ActionAdventure.TowerAuthoring
{
    /// <summary>
    /// One clock over a loaded section. Calm → Search → Pursuit → Calm is a state change in the
    /// fixtures, never a screen filter, and a section that loads mid-pursuit samples the state before
    /// its first render.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public sealed class TowerAlertController : MonoBehaviour
    {
        public TowerAlertProfile profile;
        public TowerAlertState state = TowerAlertState.Calm;
        public bool reducedFlash;
        [Tooltip("Seconds since the current state was entered; exposed so a test source can wait out a transition.")]
        public float sinceState;

        sealed class Slot
        {
            public TowerFixtureBinding binding;
            public Light[] lights;
            public Color[] lightColors;
            public float[] lightIntensities;
            public Renderer[] renderers;
            public int[] emissionSlots;
            public Color[] calmEmission;
            public MaterialPropertyBlock block;
            public float phase;
        }

        readonly List<Slot> _slots = new List<Slot>();
        bool _captured;

        public int FixtureCount { get { return _slots.Count; } }

        void Awake()
        {
            Capture();
            Apply(0f);
        }

        void OnEnable()
        {
            // A section loaded during active pursuit must not show one calm frame first.
            if (_captured) Apply(sinceState);
        }

        void Update()
        {
            sinceState += Time.deltaTime;
            Apply(sinceState);
        }

        public void SetState(TowerAlertState next)
        {
            if (next == state) return;
            state = next;
            sinceState = 0f;
            Apply(0f);
        }

        public void Capture()
        {
            _slots.Clear();
            var fixtures = GetComponentsInChildren<TowerFixtureBinding>(true);
            for (int i = 0; i < fixtures.Length; i++)
            {
                var binding = fixtures[i];
                if (binding == null) continue;
                var slot = new Slot
                {
                    binding = binding,
                    lights = binding.lights ?? new Light[0],
                    lightColors = new Color[binding.lights == null ? 0 : binding.lights.Length],
                    lightIntensities = new float[binding.lights == null ? 0 : binding.lights.Length],
                    renderers = binding.renderers ?? new Renderer[0],
                    emissionSlots = binding.emissionSlots ?? new int[0],
                    calmEmission = new Color[binding.renderers == null ? 0 : binding.renderers.Length],
                    block = new MaterialPropertyBlock(),
                    phase = binding.streakIndex < 0 || !PhaseAlternates() ? 0f : (binding.streakIndex % 2 == 0 ? 0f : Mathf.PI)
                };
                for (int l = 0; l < slot.lights.Length; l++)
                {
                    if (slot.lights[l] == null) continue;
                    slot.lightColors[l] = slot.lights[l].color;
                    slot.lightIntensities[l] = slot.lights[l].intensity;
                }
                for (int r = 0; r < slot.renderers.Length; r++)
                {
                    var slotIndex = EmissionSlot(slot, r);
                    if (slot.renderers[r] == null || slotIndex < 0) continue;
                    var material = slot.renderers[r].sharedMaterial;
                    if (material != null && material.HasProperty("_EmissionColor"))
                        slot.calmEmission[r] = material.GetColor("_EmissionColor");
                }
                _slots.Add(slot);
            }
            _captured = true;
        }

        bool PhaseAlternates() { return profile == null || profile.alternatePhase; }

        static int EmissionSlot(Slot slot, int renderer)
        {
            if (slot.emissionSlots.Length == 0) return 0;
            return renderer < slot.emissionSlots.Length ? slot.emissionSlots[renderer] : -1;
        }

        /// <summary>Edit-mode preview used by the palette; captures calm lazily and applies one frame.</summary>
        public void ApplyPreview(TowerAlertState next, float seconds)
        {
            if (!_captured) Capture();
            state = next;
            sinceState = seconds;
            Apply(seconds);
        }

        void Apply(float seconds)
        {
            if (profile == null) return;
            float ease = 1f;
            if (state == TowerAlertState.Search && profile.searchSeconds > 0f)
                ease = Mathf.Clamp01(seconds / profile.searchSeconds);
            if (state == TowerAlertState.Pursuit && profile.transitionSeconds > 0f)
                ease = Mathf.Clamp01(seconds / profile.transitionSeconds);

            float pulse = 1f;
            if (state == TowerAlertState.Pursuit)
            {
                var depth = reducedFlash ? 0f : profile.pulseDepth;
                pulse = 1f - depth * 0.5f;
            }

            for (int i = 0; i < _slots.Count; i++)
            {
                var slot = _slots[i];
                var category = slot.binding.category;
                var calm = profile.CalmEmission(category) * slot.binding.calmScale;
                var alert = profile.AlertEmission(category) * slot.binding.alertScale;

                float emission;
                float lightScale;
                Color emissionColor;
                if (state == TowerAlertState.Calm)
                {
                    emission = calm;
                    lightScale = 1f;
                    emissionColor = Color.white;
                }
                else if (state == TowerAlertState.Search)
                {
                    var strip = category == TowerFixtureCategory.WallBaseStrip;
                    emission = Mathf.Lerp(calm, strip ? profile.searchStrip * slot.binding.alertScale : calm * 0.55f, ease);
                    lightScale = Mathf.Lerp(1f, 0.7f, ease);
                    emissionColor = strip ? Color.Lerp(Color.white, profile.alertColor, ease) : Color.white;
                }
                else
                {
                    var localPulse = pulse;
                    if (!reducedFlash && profile.pulseDepth > 0f && category != TowerFixtureCategory.WallBaseStrip)
                    {
                        // The floor line stays solid for pursuit; streaks and lights ripple on their own phase.
                        var wave = 0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * profile.blinkHz * seconds + slot.phase);
                        localPulse = 1f - (reducedFlash ? 0f : profile.pulseDepth) * wave;
                    }
                    emission = Mathf.Lerp(calm, alert * localPulse, ease);
                    lightScale = Mathf.Lerp(1f, profile.AlertLight(category) * localPulse, ease);
                    emissionColor = profile.alertColor;
                }

                for (int r = 0; r < slot.renderers.Length; r++)
                {
                    var renderer = slot.renderers[r];
                    var slotIndex = EmissionSlot(slot, r);
                    if (renderer == null || slotIndex < 0) continue;
                    var calmColor = slot.calmEmission[r];
                    var color = emissionColor == Color.white
                        ? calmColor * emission
                        : new Color(profile.alertColor.r, profile.alertColor.g, profile.alertColor.b, 1f) * emission;
                    renderer.GetPropertyBlock(slot.block);
                    slot.block.SetColor("_EmissionColor", color);
                    renderer.SetPropertyBlock(slot.block);
                }

                for (int l = 0; l < slot.lights.Length; l++)
                {
                    var light = slot.lights[l];
                    if (light == null) continue;
                    light.color = state == TowerAlertState.Pursuit
                        ? Color.Lerp(slot.lightColors[l], profile.alertColor, ease)
                        : slot.lightColors[l];
                    light.intensity = slot.lightIntensities[l] * lightScale;
                }
            }
        }
    }
}
