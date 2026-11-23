using System;
using UnityEngine;

namespace ActionAdventure.TowerAuthoring
{
    public enum TowerAlertState
    {
        Calm = 0,
        Search = 1,
        Pursuit = 2
    }

    /// <summary>
    /// The tower's alert look as data: calm values, the search early warning, and the full red takeover.
    /// Calm is captured from the authored scene per fixture, so "restore exact calm" is not a second
    /// set of numbers that can drift.
    /// </summary>
    [CreateAssetMenu(menuName = "Action Adventure/Tower/Alert Profile", fileName = "TowerAlertProfile")]
    public sealed class TowerAlertProfile : ScriptableObject
    {
        public string profileId = "tower-alert";

        [Header("Colour")]
        public Color alertColor = new Color(1f, 0.10f, 0.05f, 1f);

        [Header("Calm emission (multiplied into each fixture's authored emission)")]
        [Min(0f)] public float calmStrip = 0.30f;
        [Min(0f)] public float calmStreak = 0.08f;
        [Min(0f)] public float calmLampLens = 0.45f;
        [Min(0f)] public float calmService = 0.18f;

        [Header("Alert emission at pulse peak")]
        [Min(0f)] public float alertStrip = 3.4f;
        [Min(0f)] public float alertStreak = 6.0f;
        [Min(0f)] public float alertLampLens = 3.0f;
        [Min(0f)] public float alertService = 1.4f;

        [Header("Light budget")]
        [Tooltip("Intensity of a contributing realtime light at full alert, relative to its calm intensity.")]
        [Min(0f)] public float alertLightScale = 1.9f;

        [Header("States and timing")]
        [Tooltip("Search raises only the wall-base strip: the early warning.")]
        [Min(0f)] public float searchStrip = 1.4f;
        [Min(0.05f)] public float searchSeconds = 0.9f;
        [Min(0.05f)] public float transitionSeconds = 0.7f;

        [Header("Pulse after takeover")]
        [Min(0.05f)] public float blinkHz = 1.45f;
        [Tooltip("Depth of the pulse trough. 1 would switch the lights fully off; the tower stays visibly red.")]
        [Range(0f, 0.9f)] public float pulseDepth = 0.5f;
        [Tooltip("Alternate the phase of neighbouring streaks and lights so the structure ripples rather than flashing together.")]
        public bool alternatePhase = true;

        public float CalmEmission(TowerFixtureCategory category)
        {
            switch (category)
            {
                case TowerFixtureCategory.WallBaseStrip: return calmStrip;
                case TowerFixtureCategory.Streak: return calmStreak;
                case TowerFixtureCategory.WorkLamp:
                case TowerFixtureCategory.EmissiveLens: return calmLampLens;
                default: return calmService;
            }
        }

        public float AlertEmission(TowerFixtureCategory category)
        {
            switch (category)
            {
                case TowerFixtureCategory.WallBaseStrip: return alertStrip;
                case TowerFixtureCategory.Streak: return alertStreak;
                case TowerFixtureCategory.WorkLamp:
                case TowerFixtureCategory.EmissiveLens: return alertLampLens;
                default: return alertService;
            }
        }

        public float AlertLight(TowerFixtureCategory category)
        {
            switch (category)
            {
                case TowerFixtureCategory.WorkLamp: return alertLightScale;
                case TowerFixtureCategory.EmissiveLens: return alertLightScale * 0.8f;
                default: return alertLightScale * 0.6f;
            }
        }
    }
}
