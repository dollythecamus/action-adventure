using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>
    /// Every number the motor uses, in one asset, so a tuning pass is one file instead of a search.
    ///
    /// This asset is the tuning surface. The Inspector groups it by system — body, speeds, sprint, stances, jump and
    /// grace, dash, slide, climb, hang, mantle, wall jump, look — and every field's tooltip says what the number does
    /// and in which unit. Why a value is what it is lives in <c>docs/DECISIONS.md</c>; how the states consume these
    /// numbers is the movement schema in <c>docs/DESIGN.md</c> §3.7.
    /// </summary>
    [CreateAssetMenu(menuName = "Action Adventure/Movement Profile", fileName = "MovementProfile")]
    public sealed class MovementProfile : ScriptableObject
    {
        [Header("Body")]
        [Tooltip("Capsule radius in metres. Height and eye height follow the stance; the radius never changes.")]
        public float bodyRadius = 0.32f;
        [Tooltip("Capsule height in metres, standing.")]
        public float standHeight = 1.8f;
        [Tooltip("Capsule height in metres, crouched.")]
        public float crouchHeight = 1.2f;
        [Tooltip("Capsule height in metres, prone.")]
        public float proneHeight = 0.7f;

        [Tooltip("Eye height above the feet in metres, standing.")]
        public float eyeStand = 1.62f;
        [Tooltip("Eye height above the feet in metres, crouched.")]
        public float eyeCrouch = 1.15f;
        [Tooltip("Eye height above the feet in metres, prone.")]
        public float eyeProne = 0.55f;

        [Header("Speeds — tiers of the same locomotion")]
        [Tooltip("Top speed in m/s while walking. Ground movement accelerates toward this.")]
        public float walkSpeed = 4.16f;
        [Tooltip("Speed in m/s declared for the sprint tier. Nothing accelerates toward it — a sprint is the speed a dash left her with — so editing this does not change how fast a sprint goes.")]
        public float sprintSpeed = 7.8f;
        [Tooltip("Top speed in m/s, crouched.")]
        public float crouchSpeed = 2.34f;
        [Tooltip("Top speed in m/s, prone.")]
        public float proneSpeed = 1.17f;
        [Tooltip("Acceleration in m/s² on the ground. Not a speed: this is the feel of starting and stopping.")]
        public float groundAcceleration = 24f;
        [Tooltip("Acceleration in m/s² in the air, used only while movement input is held. Air control steers; it does not brake.")]
        public float airAcceleration = 8f;

        [Header("Sprint — a momentum tier, not a key")]
        [Tooltip("How fast a post-dash sprint bleeds off, in m/s². Input steers a sprint; nothing accelerates it.")]
        public float groundDrag = 3.5f;
        [Tooltip("Under this speed in m/s the momentum tier falls back to walk.")]
        public float sprintExitSpeed = 4.0f;
        [Tooltip("How fast input may swing a sprint's direction, in degrees per second.")]
        public float groundSteerDegrees = 220f;

        [Header("Stances")]
        [Tooltip("Seconds the control key must be held before crouch becomes prone.")]
        public float proneHoldTime = 0.22f;
        [Tooltip("Seconds a capsule grows and the eye rises over. Shrinking is instant; a growing capsule is refused while standing room is blocked.")]
        public float stanceBlendTime = 0.18f;

        [Header("Jump and gravity")]
        [Tooltip("Apex height of a jump in metres. The launch speed is derived from this and gravity.")]
        public float jumpHeight = 1.4f;
        [Tooltip("Gravity in m/s², negative. It also provides the slide's downhill pull.")]
        public float gravity = -22f;

        [Header("Transition grace — the frame at the edge of a transition")]
        [Tooltip("Seconds after leaving the ground during which a jump still fires.")]
        public float coyoteTime = 0.10f;
        [Tooltip("Seconds the control key held in the air stays a slide request before touchdown.")]
        public float slideLandBuffer = 0.10f;
        [Tooltip("Seconds a jump pressed before landing fires on the touchdown frame.")]
        public float jumpBufferTime = 0.10f;

        [Header("Dash — bounded and horizontal")]
        [Tooltip("Burst speed in m/s for the whole of dashDuration.")]
        public float dashSpeed = 26f;
        [Tooltip("Seconds the burst lasts.")]
        public float dashDuration = 0.18f;
        [Tooltip("Seconds before another dash may start.")]
        public float dashCooldown = 0.45f;
        [Tooltip("Dashes allowed while airborne. Refreshed only by real ground, never by the jump grace.")]
        public int airDashCharges = 1;
        [Tooltip("Share of the burst speed kept when the dash ends. Above sprintExitSpeed the retained speed becomes a sprint.")]
        public float dashExitRetain = 0.32f;

        [Header("Slide — crouched momentum")]
        [Tooltip("Speed in m/s at or above which a held control key starts a slide instead of a crouch.")]
        public float slideMinSpeed = 4.5f;
        [Tooltip("Ground slope in degrees at or above which a slide starts even below slideMinSpeed.")]
        public float slideMinSlopeDegrees = 8f;
        [Tooltip("Speed cap in m/s while sliding.")]
        public float slideSpeedCap = 9f;
        [Tooltip("Share of the gravity component along the slope that accelerates her downhill. 1 = physical; above 1 pulls harder.")]
        public float slideGravityScale = 1f;
        [Tooltip("Constant friction in m/s², on flat ground.")]
        public float slideFlatFriction = 6f;
        [Tooltip("Friction proportional to speed, per second. With slideFlatFriction this is how a slide runs out.")]
        public float slideVelocityFriction = 0.25f;
        [Tooltip("How fast sideways input may rotate a slide, in degrees per second. A slide is aimed, never pivoted.")]
        public float slideSteerDegrees = 90f;
        [Tooltip("Capsule height in metres while sliding.")]
        public float slideHeight = 1.0f;
        [Tooltip("Eye height in metres while sliding. Its own value, lower than crouch.")]
        public float slideEyeHeight = 0.85f;
        [Tooltip("A slide shorter than this cannot be interrupted, so a tap of the key does not flicker.")]
        public float slideMinDuration = 0.15f;
        [Tooltip("Speed in m/s at which a slide ends on its own. Deliberately below slideMinSpeed: starting one takes more speed than keeping one.")]
        public float slideStopSpeed = 2.0f;

        [Header("Climb")]
        [Tooltip("Ascent speed in m/s along an authored face.")]
        public float climbSpeed = 5.46f;
        [Tooltip("Sideways speed in m/s along the face.")]
        public float climbLateralSpeed = 4.16f;
        [Tooltip("Metres from the wall face the body is held at while climbing, wherever she grabbed from.")]
        public float climbStandoff = 0.38f;
        [Tooltip("How fast she closes in toward climbStandoff, in m/s.")]
        public float climbCloseSpeed = 2.5f;
        [Tooltip("Pitch limit in degrees while climbing.")]
        public float climbPitchLimit = 35f;
        [Tooltip("Camera roll in degrees into the wall while climbing.")]
        public float climbRollDegrees = 5f;

        [Header("Wall hang")]
        [Tooltip("Seconds with no vertical input before a climb becomes a hang.")]
        public float hangDelay = 0.25f;
        [Tooltip("Pitch limit in degrees while hanging.")]
        public float hangPitchLimit = 35f;
        [Tooltip("Yaw allowed around the wall-facing direction while hanging, in degrees.")]
        public float hangYawLimit = 20f;

        [Header("Mantle — a committed top-out")]
        [Tooltip("Duration in seconds when the authored point does not set one.")]
        public float mantleDefaultDuration = 0.5f;
        [Tooltip("How far below the authored exit, in metres, the climb tops out before the mantle takes over.")]
        public float mantleTopOutWindow = 0.25f;
        [Tooltip("Horizontal speed in m/s kept when the mantle ends.")]
        public float mantleExitSpeed = 2.21f;
        [Tooltip("Degrees of look authority left to the player while the mantle camera script plays.")]
        public float mantleDriftDegrees = 8f;
        [Tooltip("Pitch in degrees the mantle camera script aims for at the landing.")]
        public float mantleEndPitch = 8f;
        [Tooltip("Degrees the mantle script may change pitch by. 0 removes mantle pitch entirely; the script always aligns yaw.")]
        public float mantlePitchBudget = 10f;
        [Tooltip("Height band in metres, relative to the exit, within which an airborne press mantles straight over instead of climbing.")]
        public float mantleAirGrabWindow = 0.35f;

        [Header("Wall jump")]
        [Tooltip("Speed in m/s away from the wall.")]
        public float wallJumpOut = 5.2f;
        [Tooltip("Upward speed in m/s.")]
        public float wallJumpUp = 6.5f;
        [Tooltip("Seconds the wall jump owns the movement before it hands over to air control.")]
        public float wallJumpLock = 0.15f;

        [Header("Look")]
        [Tooltip("Mouse degrees per input unit.")]
        public float lookSensitivity = 0.08f;
        [Tooltip("Seconds of low-pass on the mouse delta. 0 = unsmoothed. Small values only: this is applied to the delta.")]
        public float lookSmoothing = 0.05f;
        [Tooltip("Pitch limit in degrees while standing, walking, sprinting, in the air or dashing.")]
        public float standPitchLimit = 82f;
        [Tooltip("Pitch limit in degrees while prone.")]
        public float pronePitchLimit = 45f;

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
