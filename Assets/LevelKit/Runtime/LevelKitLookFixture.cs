using System;
using UnityEngine;

namespace ActionAdventure.LevelKit
{
    [DisallowMultipleComponent]
    public sealed class LevelKitLookFixture : MonoBehaviour
    {
        public enum Role { WorkLight, BaseStrip, Streaks, PulseLight }

        [SerializeField] private Role role;
        [SerializeField, Tooltip("Use a Level Kit Fixture Lens material, or another material that renders _EmissionColor at runtime.")]
        private Renderer[] emissives = Array.Empty<Renderer>();
        [SerializeField, Tooltip("Author the lit intensity. Leave alert-only lights disabled so they open dark in Edit mode.")]
        private Light[] lights = Array.Empty<Light>();
        [SerializeField, Tooltip("Offsets pursuit pulse timing by a quarter cycle per step. Applies to work lights and pulse lights.")]
        private int phase;

        internal Role LookRole => role;
        internal Renderer[] Emissives => emissives;
        internal Light[] Lights => lights;
        internal int Phase => phase;

        public void Configure(Role role, Renderer[] emissives, Light[] lights, int phase = 0)
        {
            this.role = role;
            this.emissives = emissives ?? Array.Empty<Renderer>();
            this.lights = lights ?? Array.Empty<Light>();
            this.phase = phase;
        }
    }
}
