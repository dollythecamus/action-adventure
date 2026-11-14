using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>
    /// The bounded directional dash: a fixed-duration burst along a direction she chose with the movement input,
    /// plus Space for lift. It is not flight — it ends, keeps a fraction of its speed, and costs one air charge.
    /// </summary>
    public sealed class DashState : IMotorState
    {
        private Vector3 _direction;
        private float _timeLeft;

        public MotorStateId Id { get { return MotorStateId.Dash; } }

        public void Enter(MotorContext context)
        {
            _direction = context.PendingDashDirection.sqrMagnitude > 0.0001f
                ? context.PendingDashDirection.normalized
                : Vector3.up;
            context.PendingDashDirection = Vector3.zero;

            _timeLeft = Mathf.Max(0.02f, context.Profile.dashDuration);
            context.PlanarVelocity = Vector3.zero;
            context.VerticalVelocity = 0f;

            context.Policy = CameraPolicy.Free(
                context.Profile.standPitchLimit,
                context.Feedback != null ? context.Feedback.dashFov : 82f,
                context.Profile.StanceEyeHeight(context.Tier));

            context.Pose.State = MotorStateId.Dash;
            context.Pose.CrouchAmount = 0f;
            context.Pose.LeanDegrees = 0f;
            context.Pose.StrideLength = 0f;
            context.Pose.LeftArmReach = 1f;
            context.Pose.RightArmReach = 1f;
            context.Pose.EyeHeight = context.Policy.EyeHeight;

            context.Motor.RaiseEvent(MotorEventId.Dashed, _direction.y);
        }

        public void Exit(MotorContext context)
        {
            context.Pose.LeftArmReach = 0f;
            context.Pose.RightArmReach = 0f;
        }

        public void Tick(MotorContext context, MotorInput input, float dt)
        {
            context.Move(_direction * (context.Profile.dashSpeed * dt));
            _timeLeft -= dt;

            context.Policy = CameraPolicy.Free(
                context.Profile.standPitchLimit,
                context.Feedback != null ? context.Feedback.dashFov : 82f,
                context.Profile.StanceEyeHeight(context.Tier));

            if (_timeLeft > 0f) return;

            float keep = context.Profile.dashSpeed * context.Profile.dashExitRetain;
            context.PlanarVelocity = new Vector3(_direction.x, 0f, _direction.z) * keep;
            context.VerticalVelocity = _direction.y * keep;
            context.Motor.RequestState(MotorStateId.Air);
        }
    }
}
