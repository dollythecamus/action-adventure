using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>
    /// FOV and shake in one asset. Everything the player is told through the camera lives here so it can be
    /// tuned without opening movement code (her request: "slightly higher FOV for that legibility").
    /// </summary>
    [CreateAssetMenu(menuName = "Action Adventure/Feedback Profile", fileName = "FeedbackProfile")]
    public sealed class FeedbackProfile : ScriptableObject
    {
        [Header("Field of view")]
        public float baseFov = 75f;
        public float sprintFov = 82f;
        public float dashFov = 82f;
        public float climbFov = 78f;
        public float proneFov = 72f;
        public float fovBlendTime = 0.2f;

        [Header("Walk bob — her request, 2026-11-17")]
        [Tooltip("Vertical metres of head bob at walk speed; scales with speed, suppressed in low stances and in the air.")]
        public float bobAmplitude = 0.035f;
        [Tooltip("Speed the bob is normalised against (m/s).")]
        public float bobReferenceSpeed = 4.16f;

        [Header("Shake")]
        public float shakeFrequency = 26f;
        public float shakeDecay = 6f;
        public float landingShakePerSpeed = 0.006f;
        public float landingShakeMax = 0.18f;
        public float landingShakeMinSpeed = 4f;
        public float dashShake = 0.05f;
        public float mantleShake = 0.07f;
        public float wallGrabShake = 0.03f;
        public float slideShake = 0.02f;

        [Header("FOV kicks")]
        public float landingKick = 3f;
        public float dashKick = 5f;
    }
}
