using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>
    /// Every number the motor uses, in one asset, so a tuning pass is one file instead of a search.
    /// Values are defaults that prove the mechanism — Chloe's own numbers are marked where they are hers
    /// (<c>docs/DECISIONS.md</c> D25) and everything else is taste debt in the ledger.
    /// </summary>
    [CreateAssetMenu(menuName = "Action Adventure/Movement Profile", fileName = "MovementProfile")]
    public sealed class MovementProfile : ScriptableObject
    {
        [Header("Body")]
        [Tooltip("Capsule radius. Height and eye height move with the stance, the radius does not.")]
        public float bodyRadius = 0.32f;
        public float standHeight = 1.8f;
        public float crouchHeight = 1.2f;
        public float proneHeight = 0.7f;

        public float eyeStand = 1.62f;
        public float eyeCrouch = 1.15f;
        public float eyeProne = 0.55f;

        [Header("Locomotion tiers")]
        public float walkSpeed = 3.2f;
        public float sprintSpeed = 6f;
        public float crouchSpeed = 1.8f;
        public float proneSpeed = 0.9f;
        public float groundAcceleration = 24f;
        public float airAcceleration = 8f;

        [Header("Jump and gravity")]
        public float jumpHeight = 1.4f;
        public float gravity = -22f;

        [Header("Look")]
        public float lookSensitivity = 0.08f;
        public float standPitchLimit = 82f;
        public float pronePitchLimit = 45f;

        [Header("Dash — bounded, directional")]
        public float dashSpeed = 20f;
        public float dashDuration = 0.18f;
        public float dashCooldown = 0.45f;
        public int airDashCharges = 1;
        public float dashExitRetain = 0.32f;
        [Tooltip("Upward share added by holding Space during a dash: W+Space is a 45-ish degree burst.")]
        public float dashLift = 0.6f;

        [Header("Climb — hers: 4.2 m/s")]
        public float climbSpeed = 4.2f;
        public float climbLateralSpeed = 3.2f;
        public float climbPitchLimit = 35f;
        public float climbRollDegrees = 5f;
        [Tooltip("Seconds with no vertical input before a climb becomes a wall hang.")]
        public float hangDelay = 0.25f;
        public float hangPitchLimit = 35f;
        public float hangYawLimit = 20f;

        [Header("Mantle — hers: 0.5 s fast pull then settle")]
        public float mantleDefaultDuration = 0.5f;
        [Tooltip("How far below the authored exit the climb tops out before the mantle takes over.")]
        public float mantleTopOutWindow = 0.25f;
        [Tooltip("Horizontal speed kept when the mantle ends.")]
        public float mantleExitSpeed = 1.7f;
        public float mantleDriftDegrees = 8f;
        public float mantleEndPitch = 8f;
        [Tooltip("Height band, relative to the exit, within which an airborne press of E mantles directly.")]
        public float mantleAirGrabWindow = 0.35f;

        [Header("Wall jump")]
        public float wallJumpOut = 4f;
        public float wallJumpUp = 5f;
        public float wallJumpLock = 0.15f;

        public float StanceHeight(LocomotionTier tier)
        {
            if (tier == LocomotionTier.Prone) return proneHeight;
            if (tier == LocomotionTier.Crouch) return crouchHeight;
            return standHeight;
        }

        public float StanceEyeHeight(LocomotionTier tier)
        {
            if (tier == LocomotionTier.Prone) return eyeProne;
            if (tier == LocomotionTier.Crouch) return eyeCrouch;
            return eyeStand;
        }

        public float StanceSpeed(LocomotionTier tier)
        {
            if (tier == LocomotionTier.Prone) return proneSpeed;
            if (tier == LocomotionTier.Crouch) return crouchSpeed;
            if (tier == LocomotionTier.Sprint) return sprintSpeed;
            return walkSpeed;
        }
    }
}
