using ActionAdventure.Traversal;
using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>
    /// Hanging on an authored wall with no vertical input. Yaw is limited around the wall-facing direction so the
    /// camera cannot lose the wall while she decides; Space wall-jumps, releasing E drops.
    /// </summary>
    public sealed class WallHangState : IMotorState
    {
        private MantlePoint _point;
        private Vector3 _holdPosition;
        private float _hangTime;

        public MotorStateId Id { get { return MotorStateId.WallHang; } }

        public void Enter(MotorContext context)
        {
            _point = context.ActivePoint;
            _holdPosition = context.FeetPosition;
            _hangTime = 0f;

            context.PlanarVelocity = Vector3.zero;
            context.VerticalVelocity = 0f;

            context.Pose.State = MotorStateId.WallHang;
            context.Pose.CrouchAmount = 0f;
            context.Pose.LeanDegrees = 0f;
            context.Pose.StrideLength = 0f;
            context.Pose.LeftArmReach = 1f;
            context.Pose.RightArmReach = 1f;
            context.Pose.EyeHeight = context.Profile.eyeStand;

            if (_point != null)
            {
                Vector3 anchor = -_point.EntryNormal;
                CameraPolicy policy = CameraPolicy.Free(
                    context.Profile.hangPitchLimit,
                    context.Feedback != null ? context.Feedback.climbFov : 78f,
                    context.Profile.eyeStand);
                policy.YawLimitDegrees = context.Profile.hangYawLimit;
                policy.YawAnchor = anchor;
                policy.RollDegrees = context.Profile.climbRollDegrees * 0.6f;
                context.Policy = policy;
            }
        }

        public void Exit(MotorContext context)
        {
        }

        public void Tick(MotorContext context, MotorInput input, float dt)
        {
            _hangTime += dt;

            if (_point == null || !_point.isActiveAndEnabled || !_point.HasExit || input.CtrlPressed)
            {
                context.ActivePoint = null;
                context.VerticalVelocity = -0.5f;
                context.Motor.RequestState(MotorStateId.Air);
                return;
            }

            if (input.JumpPressed)
            {
                context.Motor.RequestState(MotorStateId.WallJump);
                return;
            }

            if (input.Move.y > 0.15f)
            {
                context.Motor.RequestState(MotorStateId.Climb);
                return;
            }

            // hold still on the wall — no gravity while hanging
            Vector3 correction = _holdPosition - context.FeetPosition;
            correction.y = Mathf.Min(correction.y, 0.35f);
            context.Move(correction);

            context.Pose.State = MotorStateId.WallHang;
            context.Pose.LeftArmReach = 1f;
            context.Pose.RightArmReach = 1f;
            context.Pose.EyeHeight = context.Profile.eyeStand;
            context.Pose.StrideLength = 0f;
        }

        public float HangTime { get { return _hangTime; } }
    }
}
