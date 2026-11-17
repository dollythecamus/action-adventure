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
            _to = ProjectedExit(context, _point);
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

        /// <summary>
        /// The authored exit is a **line**, not a point (her 2026-11-17 decision, D27.7): the level authors the ledge
        /// height and the inset from the lip, and the lateral column comes from where she is on the wall when the mantle
        /// begins — "in the same relative position (horizontally at the wall) as when the player started climbing and got
        /// to the mantle threshold". A projected column with no floor under it falls back to the authored point rather
        /// than dropping her off the level.
        /// </summary>
        private static Vector3 ProjectedExit(MotorContext context, MantlePoint point)
        {
            Vector3 authored = point.Exit.position;
            Vector3 lateral = Vector3.Cross(Vector3.up, point.EntryNormal);
            if (lateral.sqrMagnitude < 0.0001f) lateral = context.RightPlanar;
            lateral = lateral.normalized;

            Vector3 volumeCentre = point.VolumeCenter;
            float authoredColumn = Vector3.Dot(authored - volumeCentre, lateral);
            float herColumn = Vector3.Dot(context.FeetPosition - volumeCentre, lateral);

            float halfWidth = 1f;
            BoxCollider volume = point.Volume;
            if (volume != null)
            {
                Vector3 extents = volume.bounds.extents;
                halfWidth = Mathf.Abs(lateral.x) * extents.x + Mathf.Abs(lateral.z) * extents.z;
            }

            float limit = Mathf.Max(0.1f, halfWidth - 0.3f);
            float offset = Mathf.Clamp(herColumn - authoredColumn, -limit, limit);
            Vector3 projected = authored + lateral * offset;

            RaycastHit hit;
            Vector3 origin = projected + Vector3.up * 1f;
            if (Physics.Raycast(origin, Vector3.down, out hit, 2f, context.SolidMask, QueryTriggerInteraction.Ignore) &&
                context.Body != null && hit.transform != context.Body && !hit.transform.IsChildOf(context.Body))
            {
                return hit.point + Vector3.up * 0.02f;
            }

            return authored;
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
