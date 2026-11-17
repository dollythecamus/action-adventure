using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>
    /// The vocabulary the motor, the camera rig, the feedback layer and (later) the body rig share.
    /// Every state publishes a <see cref="BodyPose"/> and a <see cref="CameraPolicy"/> each tick; nothing
    /// else writes the camera or the pose, which is the seam the body rig plugs into later.
    /// </summary>
    public enum MotorStateId
    {
        Locomotion,
        Air,
        Dash,
        Climb,
        Mantle,
        WallHang,
        WallJump,
        Slide
    }

    /// <summary>Stances inside <see cref="MotorStateId.Locomotion"/>. Declared here so pose and FOV data can name them.</summary>
    public enum LocomotionTier
    {
        Walk,
        Sprint,
        Crouch,
        Prone
    }

    /// <summary>
    /// Which forgiveness produced a jump. The readout names it and a probe asserts on the counters, so "was that jump the
    /// grace" is a fact rather than a feeling (hers, 2026-11-17: "then i'll know in which jumps it was affecting").
    /// </summary>
    public enum MotorAssistKind
    {
        None,
        Coyote,
        Buffered
    }

    /// <summary>Events the motor raises. Subscribers: <c>PlayerCameraRig</c> (arcs, clamps) and <c>MotorFeedback</c> (shake, FOV kick).</summary>
    public enum MotorEventId
    {
        Landed,
        Dashed,
        Mantled,
        WallGrabbed,
        Slid,
        StateChanged
    }

    /// <summary>
    /// The block the body rig will read. Published every tick by whichever state is active, so a rig can be
    /// attached later without touching movement code. Nothing renders it in this pass.
    /// </summary>
    public struct BodyPose
    {
        public MotorStateId State;
        public LocomotionTier Tier;

        /// <summary>0 = standing, 1 = fully crouched or prone.</summary>
        public float CrouchAmount;

        /// <summary>Lean into the run direction in degrees (sprint 8°).</summary>
        public float LeanDegrees;

        /// <summary>Cycle phase in turns; the rig advances it by stride length, never by wall clock.</summary>
        public float BobPhase;

        /// <summary>Metres of stride per cycle step; 0 when standing still.</summary>
        public float StrideLength;

        /// <summary>Horizontal speed this tick, in m/s. The camera rig scales the walk bob by it.</summary>
        public float Speed;

        /// <summary>0–1 arm extension, used by climb/hang alternation and the mantle pull.</summary>
        public float LeftArmReach;
        public float RightArmReach;

        /// <summary>Eye height above the player's feet; the camera and the pose can never disagree.</summary>
        public float EyeHeight;

        public static BodyPose Default
        {
            get
            {
                return new BodyPose
                {
                    State = MotorStateId.Locomotion,
                    Tier = LocomotionTier.Walk,
                    CrouchAmount = 0f,
                    LeanDegrees = 0f,
                    BobPhase = 0f,
                    StrideLength = 0f,
                    Speed = 0f,
                    LeftArmReach = 0f,
                    RightArmReach = 0f,
                    EyeHeight = 1.62f
                };
            }
        }
    }

    /// <summary>
    /// What the camera may do while a state is active. The state decides, <c>PlayerCameraRig</c> applies —
    /// this is the whole of the "per-state camera constraints" requirement.
    /// </summary>
    public struct CameraPolicy
    {
        public float PitchMin;
        public float PitchMax;
        public float Fov;
        public float EyeHeight;

        /// <summary>Roll in degrees (climb leans 4–6° toward the wall).</summary>
        public float RollDegrees;

        /// <summary>0 = free yaw, otherwise the yaw may move this far around <see cref="YawAnchor"/>.</summary>
        public float YawLimitDegrees;

        /// <summary>World-space direction the yaw clamp is measured from (the wall-facing direction while hanging).</summary>
        public Vector3 YawAnchor;

        public static CameraPolicy Free(float pitchLimit, float fov, float eyeHeight)
        {
            return new CameraPolicy
            {
                PitchMin = -pitchLimit,
                PitchMax = pitchLimit,
                Fov = fov,
                EyeHeight = eyeHeight,
                RollDegrees = 0f,
                YawLimitDegrees = 0f,
                YawAnchor = Vector3.forward
            };
        }
    }
}
