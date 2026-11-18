using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>
    /// Everything the player is told through the camera, in one asset: field of view per state, the walk bob, and the
    /// shake and FOV kicks raised by motor events. Tuned without opening movement code.
    ///
    /// The Inspector groups it by system, and every field's tooltip says what the number does and in which unit.
    /// </summary>
    [CreateAssetMenu(menuName = "Action Adventure/Feedback Profile", fileName = "FeedbackProfile")]
    public sealed class FeedbackProfile : ScriptableObject
    {
        [Header("Field of view")]
        [Tooltip("FOV in degrees at rest, and while walking or in the air.")]
        public float baseFov = 75f;
        [Tooltip("FOV in degrees while sprinting.")]
        public float sprintFov = 82f;
        [Tooltip("FOV in degrees during a dash.")]
        public float dashFov = 82f;
        [Tooltip("FOV in degrees while climbing, hanging or mantling.")]
        public float climbFov = 78f;
        [Tooltip("FOV in degrees while prone.")]
        public float proneFov = 72f;
        [Tooltip("Seconds the field of view takes to blend toward the state's target. The eye height blends on the movement profile's stanceBlendTime, not this.")]
        public float fovBlendTime = 0.2f;

        [Header("Walk bob")]
        [Tooltip("Bob cycles per second while walking or sprinting. The speed only changes the bob's depth; this is its rate. 1.6 = one full up-and-down every 0.63 s.")]
        public float bobFrequency = 1.6f;
        [Tooltip("Vertical metres of head bob at bobReferenceSpeed. Scales with speed and only applies walking or sprinting on the ground.")]
        public float bobAmplitude = 0.035f;
        [Tooltip("Speed in m/s the bob is normalised against: at this speed the bob reaches bobAmplitude.")]
        public float bobReferenceSpeed = 4.16f;
        [Tooltip("Exponent on the speed ratio. Below 1 makes a sprint only a little deeper than a walk (0.35 ≈ 1.25×).")]
        public float bobSpeedExponent = 0.35f;
        [Tooltip("Sideways share of the vertical bob, on the same cycle.")]
        public float bobLateral = 0.6f;
        [Tooltip("Seconds of smoothing on the bob offset, so it eases in and out instead of tracking speed instantly.")]
        public float bobSmoothing = 0.09f;

        [Header("Shake")]
        [Tooltip("Oscillator frequency in Hz.")]
        public float shakeFrequency = 26f;
        [Tooltip("Per-second decay of a shake's amplitude.")]
        public float shakeDecay = 6f;
        [Tooltip("Shake amplitude in metres per m/s of landing speed.")]
        public float landingShakePerSpeed = 0.006f;
        [Tooltip("Ceiling on landing shake amplitude, in metres.")]
        public float landingShakeMax = 0.18f;
        [Tooltip("Landing speed in m/s below which a touchdown does not shake.")]
        public float landingShakeMinSpeed = 4f;
        [Tooltip("Shake amplitude in metres when a dash starts.")]
        public float dashShake = 0.05f;
        [Tooltip("Shake amplitude in metres when a mantle ends.")]
        public float mantleShake = 0.07f;
        [Tooltip("Shake amplitude in metres when a climbable face is grabbed.")]
        public float wallGrabShake = 0.03f;
        [Tooltip("Shake amplitude in metres when a slide starts.")]
        public float slideShake = 0.02f;

        [Header("FOV kicks")]
        [Tooltip("FOV degrees added on a landing, before it decays.")]
        public float landingKick = 3f;
        [Tooltip("FOV degrees added when a dash starts, before it decays.")]
        public float dashKick = 5f;
    }
}
