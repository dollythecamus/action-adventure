using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>
    /// The bounded directional dash: a fixed-duration burst that is **horizontal only, along the movement input**
    /// (her decision, 2026-11-17 D27.3). It adds no lift and cannot go straight up, so where she ends is a function of
    /// the ground she crosses — which is why the landing marker was scrapped (D27.4). Gravity keeps acting on whatever
    /// vertical velocity she carried in; the burst never cancels a fall.
    ///
    /// What it leaves behind is a **sprint**: the retained speed becomes the momentum tier on landing (D27.2).
    /// </summary>
    public sealed class DashState : IMotorState
    {
        private Vector3 _direction;
        private float _timeLeft;

        public MotorStateId Id { get { return MotorStateId.Dash; } }

        public void Enter(MotorContext context)
        {
            _direction = context.PendingDashDirection;
            _direction.y = 0f;
            if (_direction.sqrMagnitude < 0.0001f) _direction = context.CameraPlanarForward;
            if (_direction.sqrMagnitude < 0.0001f) _direction = context.ForwardPlanar;
            _direction = _direction.sqrMagnitude > 0.0001f ? _direction.normalized : Vector3.forward;

            context.PendingDashDirection = Vector3.zero;

            _timeLeft = Mathf.Max(0.02f, context.Profile.dashDuration);

            // The burst speed goes in the shared field, not in a private vector (her 2026-11-17: "dash should show the
            // speed because movement like slide depends on speed"). Every consumer of HorizontalSpeed — the readout,
            // the slide's entry test, the pose the body rig will read — now sees the dash while it is happening.
            context.PlanarVelocity = _direction * context.Profile.dashSpeed;

            // A dash out of a low stance stands her up, unless the standing volume is blocked.
            if ((context.Tier == LocomotionTier.Crouch || context.Tier == LocomotionTier.Prone) &&
                context.HasHeadroom(context.Profile.standHeight))
            {
                context.SetStanceCapsule(LocomotionTier.Walk);
                context.ApplyStancePresentation(LocomotionTier.Walk);
            }

            context.Policy = CameraPolicy.Free(
                context.Profile.standPitchLimit,
                context.Feedback != null ? context.Feedback.dashFov : 82f,
                context.Profile.StanceEyeHeight(context.Tier));

            context.Pose.State = MotorStateId.Dash;
            context.Pose.CrouchAmount = 0f;
            context.Pose.LeanDegrees = 0f;
            context.Pose.StrideLength = 0f;
            context.Pose.Speed = 0f;
            context.Pose.LeftArmReach = 1f;
            context.Pose.RightArmReach = 1f;
            context.Pose.EyeHeight = context.Policy.EyeHeight;

            context.Motor.RaiseEvent(MotorEventId.Dashed, 1f);
        }

        public void Exit(MotorContext context)
        {
            context.Pose.LeftArmReach = 0f;
            context.Pose.RightArmReach = 0f;
        }

        public void Tick(MotorContext context, MotorInput input, float dt)
        {
            // Horizontal burst from the shared planar velocity + whatever vertical velocity she already had; gravity is
            // applied, never suspended, and nothing else can brake the burst because air control lives in AirState.
            Vector3 delta = context.PlanarVelocity * dt + Vector3.up * (context.VerticalVelocity * dt);
            context.VerticalVelocity += context.Profile.gravity * dt;
            context.Move(delta);
            _timeLeft -= dt;

            context.Policy = CameraPolicy.Free(
                context.Profile.standPitchLimit,
                context.Feedback != null ? context.Feedback.dashFov : 82f,
                context.Profile.StanceEyeHeight(context.Tier));

            context.Pose.State = MotorStateId.Dash;
            context.Pose.Speed = context.HorizontalSpeed;
            context.Pose.EyeHeight = context.Policy.EyeHeight;

            if (_timeLeft > 0f) return;

            float keep = context.Profile.dashSpeed * context.Profile.dashExitRetain;
            context.PlanarVelocity = _direction * keep;

            if (context.Grounded)
            {
                context.Tier = LocomotionTier.Sprint;
                context.Motor.RequestState(MotorStateId.Locomotion);
            }
            else
            {
                context.Motor.RequestState(MotorStateId.Air);
            }
        }
    }
}
