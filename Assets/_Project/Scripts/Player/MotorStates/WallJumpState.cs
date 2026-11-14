using ActionAdventure.Traversal;
using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>Push-off from an authored wall: away along the authored normal, up, then back to falling.</summary>
    public sealed class WallJumpState : IMotorState
    {
        private float _lockLeft;

        public MotorStateId Id { get { return MotorStateId.WallJump; } }

        public void Enter(MotorContext context)
        {
            MantlePoint point = context.ActivePoint;
            Vector3 normal = point != null ? point.EntryNormal : -context.ForwardPlanar;
            if (normal.sqrMagnitude < 0.0001f) normal = -context.ForwardPlanar;

            context.PlanarVelocity = normal * context.Profile.wallJumpOut;
            context.VerticalVelocity = context.Profile.wallJumpUp;
            _lockLeft = Mathf.Max(0.05f, context.Profile.wallJumpLock);
            context.ActivePoint = null;

            context.Pose.State = MotorStateId.WallJump;
            context.Pose.CrouchAmount = 0f;
            context.Pose.LeanDegrees = 0f;
            context.Pose.StrideLength = 0f;
            context.Pose.LeftArmReach = 1f;
            context.Pose.RightArmReach = 0.2f;
            context.Pose.EyeHeight = context.Profile.StanceEyeHeight(context.Tier);

            context.Policy = CameraPolicy.Free(
                context.Profile.standPitchLimit,
                context.Feedback != null ? context.Feedback.dashFov : 82f,
                context.Pose.EyeHeight);
        }

        public void Exit(MotorContext context)
        {
        }

        public void Tick(MotorContext context, MotorInput input, float dt)
        {
            context.MoveWithGravity(dt, 1f);
            _lockLeft -= dt;

            context.Pose.State = MotorStateId.WallJump;
            context.Pose.EyeHeight = context.Policy.EyeHeight;
            context.Pose.LeftArmReach = Mathf.Clamp01(context.Pose.LeftArmReach - dt * 5f);
            context.Pose.RightArmReach = Mathf.Clamp01(context.Pose.RightArmReach - dt * 5f);

            if (_lockLeft <= 0f) context.Motor.RequestState(MotorStateId.Air);
        }
    }
}
