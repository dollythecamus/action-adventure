using ActionAdventure.Traversal;
using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>
    /// A committed mantle: two beats over the authored duration (rise 0–60 %, travel 42–100 %), ending exactly on the
    /// authored exit with momentum kept. Nothing is re-evaluated mid-move and nothing can interrupt it but death —
    /// that is what removes the "stuck between two colliders" state by construction (R4).
    /// </summary>
    public sealed class MantleState : IMotorState
    {
        private MantlePoint _point;
        private Vector3 _from;
        private Vector3 _to;
        private Vector3 _travelDirection;
        private float _duration;
        private float _elapsed;

        public MotorStateId Id { get { return MotorStateId.Mantle; } }

        public void Enter(MotorContext context)
        {
            _point = context.ActivePoint;
            if (_point == null || !_point.HasExit)
            {
                context.Motor.RequestState(MotorStateId.Air);
                return;
            }

            _from = context.FeetPosition;
            _to = _point.Exit.position;
            _duration = Mathf.Max(0.1f, _point.Duration);
            _elapsed = 0f;

            Vector3 travel = _to - _from;
            travel.y = 0f;
            _travelDirection = travel.sqrMagnitude > 0.0001f ? travel.normalized : context.ForwardPlanar;

            context.PlanarVelocity = Vector3.zero;
            context.VerticalVelocity = 0f;
            context.SetCapsuleHeight(context.Profile.standHeight);
            context.Tier = LocomotionTier.Walk;

            context.Pose.State = MotorStateId.Mantle;
            context.Pose.CrouchAmount = 0f;
            context.Pose.LeanDegrees = 0f;
            context.Pose.StrideLength = 0f;
            context.Pose.EyeHeight = context.Profile.eyeStand;

            if (context.Rig != null) context.Rig.PlayMantleScript(_to, _duration);

            CameraPolicy policy = CameraPolicy.Free(
                context.Profile.mantleDriftDegrees,
                context.Feedback != null ? context.Feedback.climbFov : 78f,
                context.Profile.eyeStand);
            context.Policy = policy;
        }

        public void Exit(MotorContext context)
        {
            if (context.Rig != null) context.Rig.EndMantleScript();
            context.Pose.LeftArmReach = 0f;
            context.Pose.RightArmReach = 0f;
        }

        public void Tick(MotorContext context, MotorInput input, float dt)
        {
            _elapsed += dt;
            float t = Mathf.Clamp01(_elapsed / _duration);

            float riseT = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.6f));
            float travelT = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.42f) / 0.58f));

            Vector3 desired = new Vector3(
                Mathf.Lerp(_from.x, _to.x, travelT),
                Mathf.Lerp(_from.y, _to.y, riseT),
                Mathf.Lerp(_from.z, _to.z, travelT));

            context.Move(desired - context.FeetPosition);

            // the pull beat then the settle: arms lead the rise, then relax
            float pull = Mathf.Clamp01(riseT);
            context.Pose.State = MotorStateId.Mantle;
            context.Pose.CrouchAmount = 1f - pull;
            context.Pose.LeanDegrees = 0f;
            context.Pose.LeftArmReach = pull;
            context.Pose.RightArmReach = Mathf.Clamp01(travelT + (1f - pull));
            context.Pose.EyeHeight = context.Profile.eyeStand;

            if (t < 1f) return;

            context.Move(_to - context.FeetPosition);
            context.PlanarVelocity = _travelDirection * context.Profile.mantleExitSpeed;
            context.VerticalVelocity = -1f;
            context.ActivePoint = null;
            context.Pose.CrouchAmount = 0f;
            context.Pose.LeftArmReach = 0f;
            context.Pose.RightArmReach = 0f;

            if (context.Rig != null) context.Rig.EndMantleScript();
            context.Motor.RaiseEvent(MotorEventId.Mantled, 1f);
            context.Motor.RequestState(MotorStateId.Locomotion);
        }
    }
}
