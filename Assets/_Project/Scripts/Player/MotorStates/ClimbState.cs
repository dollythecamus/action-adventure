using ActionAdventure.Traversal;
using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>
    /// Climb on an authored mantle volume. Everything this state needs was decided by the level: which face may be
    /// grabbed, how far off the wall she hangs, how high she may go and where the exit is. The state raycasts
    /// nothing (R3) — it slides along the authored face and hands over to the mantle at the authored top.
    /// </summary>
    public sealed class ClimbState : IMotorState
    {
        private MantlePoint _point;
        private Vector3 _normal;
        private Vector3 _volumeCenter;
        private Vector3 _lateralAxis;
        private float _planeOffset;
        private float _standoff;
        private float _grabHeight;
        private float _halfWidth;
        private float _idleTime;
        private float _armPhase;

        public MotorStateId Id { get { return MotorStateId.Climb; } }

        public void Enter(MotorContext context)
        {
            _point = context.ActivePoint;
            if (_point == null)
            {
                context.Motor.RequestState(MotorStateId.Air);
                return;
            }

            _normal = _point.EntryNormal;
            _volumeCenter = _point.VolumeCenter;
            _lateralAxis = context.RightPlanar;
            Vector3 flattened = Vector3.ProjectOnPlane(_lateralAxis, _normal);
            _lateralAxis = flattened.sqrMagnitude < 0.0001f ? Vector3.Cross(Vector3.up, _normal).normalized : flattened.normalized;

            BoxCollider volume = _point.Volume;
            if (volume != null)
            {
                Vector3 extents = volume.bounds.extents;
                _halfWidth = Mathf.Abs(_lateralAxis.x) * extents.x + Mathf.Abs(_lateralAxis.z) * extents.z;
            }
            else
            {
                _halfWidth = 1f;
            }

            // The climb holds her at the authored standoff, not at the distance she happened to grab from: a grab made
            // a metre out used to keep her a metre out for the whole ascent ("the body looks to be floating up away from
            // the wall", her 2026-11-17 pass). _planeOffset is where she is now, _standoff is where she closes to.
            _planeOffset = Vector3.Dot(context.FeetPosition - _volumeCenter, _normal);
            _standoff = Mathf.Max(0.05f, context.Profile.climbStandoff);
            if (_planeOffset < _standoff) _planeOffset = _standoff;

            _idleTime = 0f;
            _armPhase = 0f;
            _grabHeight = context.FeetPosition.y;

            context.PlanarVelocity = Vector3.zero;
            context.VerticalVelocity = 0f;
            context.SetCapsuleHeight(context.Profile.standHeight);
            context.Tier = LocomotionTier.Walk;

            context.Pose.State = MotorStateId.Climb;
            context.Pose.CrouchAmount = 0f;
            context.Pose.LeanDegrees = 0f;
            context.Pose.StrideLength = 0f;
            context.Pose.LeftArmReach = 0.8f;
            context.Pose.RightArmReach = 0.2f;

            context.Motor.RaiseEvent(MotorEventId.WallGrabbed, 0f);
        }

        public void Exit(MotorContext context)
        {
            context.Pose.LeftArmReach = 0f;
            context.Pose.RightArmReach = 0f;
        }

        public void Tick(MotorContext context, MotorInput input, float dt)
        {
            if (_point == null || !_point.isActiveAndEnabled || !_point.HasExit)
            {
                context.ActivePoint = null;
                context.Motor.RequestState(MotorStateId.Air);
                return;
            }

            // The climb latches: releasing Space keeps her on the wall (her answer to Q-A, 2026-11-17), so the way off
            // without a wall jump is Ctrl, which lets go straight down.
            if (input.CtrlPressed)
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

            Vector3 feet = context.FeetPosition;
            float exitY = _point.Exit.position.y;
            float maxY = exitY - context.Profile.mantleTopOutWindow;
            // The authored band says where a grab is legal, not how far she may climb down: the climb runs from the
            // height she actually grabbed at to the authored top-out. Releasing E is how she leaves early.
            float minY = Mathf.Min(_grabHeight, maxY - 0.05f);

            float verticalInput = input.Move.y;
            float lateralInput = input.Move.x;

            float lateralOffset = Vector3.Dot(feet - _volumeCenter, _lateralAxis);
            float limit = Mathf.Max(0.15f, _halfWidth - 0.25f);
            if ((lateralInput > 0f && lateralOffset > limit) || (lateralInput < 0f && lateralOffset < -limit))
                lateralInput = 0f;

            float targetY = Mathf.Clamp(feet.y + verticalInput * context.Profile.climbSpeed * dt, minY, maxY);
            Vector3 movement = Vector3.up * (targetY - feet.y);
            movement += _lateralAxis * (lateralInput * context.Profile.climbLateralSpeed * dt);

            // Close in toward the wall at a visible rate instead of drifting to wherever she grabbed from.
            float currentOffset = Vector3.Dot(feet - _volumeCenter, _normal);
            float closedOffset = Mathf.MoveTowards(currentOffset, _standoff,
                context.Profile.climbCloseSpeed * dt);
            movement += _normal * (closedOffset - currentOffset);

            context.Move(movement);

            _armPhase += Mathf.Abs(verticalInput) * dt * 2.4f;
            context.Pose.State = MotorStateId.Climb;
            context.Pose.EyeHeight = context.Profile.eyeStand;
            context.Pose.LeftArmReach = 0.55f + 0.45f * Mathf.Sin(_armPhase * Mathf.PI * 2f);
            context.Pose.RightArmReach = 0.55f + 0.45f * Mathf.Sin(_armPhase * Mathf.PI * 2f + Mathf.PI);
            context.Pose.LeanDegrees = 0f;
            context.Pose.CrouchAmount = 0f;
            context.Pose.StrideLength = 0f;

            Vector3 toWall = Vector3.ProjectOnPlane(_volumeCenter - feet, Vector3.up);
            float side = Vector3.Dot(toWall, context.RightPlanar);
            float roll = context.Profile.climbRollDegrees * (side >= 0f ? -1f : 1f);

            CameraPolicy policy = CameraPolicy.Free(
                context.Profile.climbPitchLimit,
                context.Feedback != null ? context.Feedback.climbFov : 78f,
                context.Profile.eyeStand);
            policy.RollDegrees = roll;
            policy.YawLimitDegrees = 0f;
            context.Policy = policy;

            // Topped out on the authored exit: the mantle is the exit, so it starts without asking (R2/R4).
            if (feet.y >= maxY - 0.02f && targetY >= maxY - 0.02f)
            {
                context.Motor.BeginMantle(_point);
                return;
            }

            if (Mathf.Abs(verticalInput) < 0.1f && Mathf.Abs(lateralInput) < 0.1f)
                _idleTime += dt;
            else
                _idleTime = 0f;

            if (_idleTime >= context.Profile.hangDelay)
            {
                context.Motor.RequestState(MotorStateId.WallHang);
            }
        }
    }
}
