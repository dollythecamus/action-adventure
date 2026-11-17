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

        [Header("Locomotion tiers — every speed is hers: +30 % on 2026-11-17")]
        public float walkSpeed = 4.16f;
        public float sprintSpeed = 7.8f;
        public float crouchSpeed = 2.34f;
        public float proneSpeed = 1.17f;
        public float groundAcceleration = 24f;
        public float airAcceleration = 8f;

        [Header("Sprint — momentum, not a key (hers)")]
        [Tooltip("How fast a post-dash sprint bleeds off. Input steers a sprint; it never accelerates one.")]
        public float groundDrag = 3.5f;
        [Tooltip("Under this speed the momentum tier falls back to walk.")]
        public float sprintExitSpeed = 4.0f;
        [Tooltip("How fast input may swing a sprint's direction, in degrees per second.")]
        public float groundSteerDegrees = 220f;

        [Header("Stances — tap crouches, hold goes prone (hers)")]
        [Tooltip("Seconds Ctrl must be held before crouch becomes prone.")]
        public float proneHoldTime = 0.22f;
        [Tooltip("Seconds a stance grows the capsule and the camera eye over. Shrinking is instant.")]
        public float stanceBlendTime = 0.18f;

        [Header("Jump and gravity")]
        public float jumpHeight = 1.4f;
        public float gravity = -22f;

        [Header("Transition grace (hers, 2026-11-17 — D28)")]
        [Tooltip("Seconds after leaving the ground during which a jump still fires. Her number: tight on purpose — floor flicker is forgiven, a deliberate step off a ledge can still miss.")]
        public float coyoteTime = 0.10f;
        [Tooltip("Seconds a Ctrl held in the air stays a slide request before touchdown, so a hold through a landing starts the slide. Her number: the air-to-ground handover gap only.")]
        public float slideLandBuffer = 0.10f;
        [Tooltip("Seconds a jump pressed before landing fires on the touchdown frame. Her ceiling: 0.10 s or less.")]
        public float jumpBufferTime = 0.10f;

        [Header("Look")]
        public float lookSensitivity = 0.08f;
        [Tooltip("Seconds of low-pass on mouse look. 0 = unsmoothed. Small values only: this is applied to the delta.")]
        public float lookSmoothing = 0.05f;
        public float standPitchLimit = 82f;
        public float pronePitchLimit = 45f;

        [Header("Dash — bounded, horizontal only (hers, 2026-11-17)")]
        public float dashSpeed = 26f;
        public float dashDuration = 0.18f;
        public float dashCooldown = 0.45f;
        public int airDashCharges = 1;
        public float dashExitRetain = 0.32f;

        [Header("Climb — hers: 4.2 m/s on 2026-11-13, +30 % on 2026-11-17")]
        public float climbSpeed = 5.46f;
        public float climbLateralSpeed = 4.16f;
        [Tooltip("Metres from the authored wall face her body is held at while climbing. She closes to this, wherever she grabbed.")]
        public float climbStandoff = 0.38f;
        [Tooltip("How fast she closes in toward the standoff, m/s.")]
        public float climbCloseSpeed = 2.5f;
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
        public float mantleExitSpeed = 2.21f;
        public float mantleDriftDegrees = 8f;
        public float mantleEndPitch = 8f;
        [Tooltip("Height band, relative to the exit, within which an airborne press of E mantles directly.")]
        public float mantleAirGrabWindow = 0.35f;

        [Header("Wall jump")]
        public float wallJumpOut = 5.2f;
        public float wallJumpUp = 6.5f;
        public float wallJumpLock = 0.15f;

        [Header("Crouch slide — her new mode, 2026-11-17")]
        [Tooltip("Ctrl held at or above this speed starts a slide instead of a crouch.")]
        public float slideMinSpeed = 4.5f;
        [Tooltip("Ctrl held on ground at least this steep starts a slide even below that speed.")]
        public float slideMinSlopeDegrees = 8f;
        public float slideSpeedCap = 9f;
        [Tooltip("Share of the gravity component along the slope that accelerates her downhill.")]
        public float slideGravityScale = 1f;
        public float slideFlatFriction = 6f;
        public float slideVelocityFriction = 0.25f;
        public float slideSteerDegrees = 90f;
        [Tooltip("Capsule height while sliding.")]
        public float slideHeight = 1.0f;
        [Tooltip("Eye height while sliding — its own value, lower than crouch, like crouch and prone are.")]
        public float slideEyeHeight = 0.85f;
        [Tooltip("Seconds of pitch change the mantle script may make. The script aligns her yaw; pitch it only nudges.")]
        public float mantlePitchBudget = 10f;
        [Tooltip("A slide shorter than this cannot be interrupted by input, so a tap does not flicker.")]
        public float slideMinDuration = 0.15f;
        [Tooltip("Speed at which a slide ends on its own. Deliberately lower than slideMinSpeed: it takes more speed to start one than to keep one going.")]
        public float slideStopSpeed = 2.0f;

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
