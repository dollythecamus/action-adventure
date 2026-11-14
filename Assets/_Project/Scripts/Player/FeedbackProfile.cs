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

        [Header("Shake")]
        public float shakeFrequency = 26f;
        public float shakeDecay = 6f;
        public float landingShakePerSpeed = 0.006f;
        public float landingShakeMax = 0.18f;
        public float landingShakeMinSpeed = 4f;
        public float dashShake = 0.05f;
        public float mantleShake = 0.07f;
        public float wallGrabShake = 0.03f;

        [Header("FOV kicks")]
        public float landingKick = 3f;
        public float dashKick = 5f;
    }
}
