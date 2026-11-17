using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>
    /// Crouch slide — her new movement mode (2026-11-17, D27.8): "hold cntrl while sprinting or above a certain velocity
    /// treshold, or going at an angle downhill, sliding downhill, keeping momentum forward until friction with the floor
    /// lowers the velocity. jump or walk or dash or stop holding cntrl to stop sliding."
    ///
    /// It is the only state that needs the ground's *normal*: the downhill pull is the gravity component projected on the
    /// slope, so the slope itself does the accelerating and no angle threshold has to be scripted per surface.
    /// </summary>
    public sealed class SlideState : IMotorState
    {
        private float _time;
        private bool _hadMove;
        private Vector3 _groundNormal = Vector3.up;

        public MotorStateId Id { get { return MotorStateId.Slide; } }

        /// <summary>Ctrl held while fast enough, or while standing on something steep enough to slide down.</summary>
        public static bool EntryAllowed(MotorContext context)
        {
            if (!context.Grounded) return false;
            if (context.HorizontalSpeed >= context.Profile.slideMinSpeed) return true;

            Vector3 normal;
            float slope;
            if (!context.ProbeGround(out normal, out slope)) return false;
            return slope >= context.Profile.slideMinSlopeDegrees;
        }

        public void Enter(MotorContext context)
        {
            _time = 0f;
            _hadMove = true;
            _groundNormal = Vector3.up;

            context.SetCapsuleHeight(context.Profile.slideHeight);
            context.Tier = LocomotionTier.Crouch;
            context.ApplyStancePresentation(LocomotionTier.Crouch);

            // Its own eye height, lower than crouch — the same treatment crouch and prone get (her 2026-11-17 note).
            CameraPolicy policy = context.Policy;
            policy.EyeHeight = context.Profile.slideEyeHeight;
            context.Policy = policy;

            Vector3 planar = new Vector3(context.PlanarVelocity.x, 0f, context.PlanarVelocity.z);
            float cap = context.Profile.slideSpeedCap;
            if (planar.magnitude > cap) planar = planar.normalized * cap;
            context.PlanarVelocity = planar;

            context.Pose.State = MotorStateId.Slide;
            context.Pose.Tier = LocomotionTier.Crouch;
            context.Pose.CrouchAmount = 1f;
            context.Pose.LeanDegrees = 0f;
            context.Pose.StrideLength = 0f;
            context.Pose.Speed = planar.magnitude;
            context.Pose.EyeHeight = context.Policy.EyeHeight;

            context.Motor.RaiseEvent(MotorEventId.Slid, planar.magnitude);
        }

        public void Exit(MotorContext context)
        {
        }

        public void Tick(MotorContext context, MotorInput input, float dt)
        {
            _time += dt;

            // Keep the last known surface when a single probe misses: one missed ray used to flatten the whole slide and
            // silently cancel the downhill pull (her note: gravity did not look like it was accelerating her).
            Vector3 normal;
            float slope;
            if (context.ProbeGround(out normal, out slope)) _groundNormal = normal;

            // The slope does the accelerating: gravity projected on the surface, then floor friction against it.
            Vector3 along = Vector3.ProjectOnPlane(Vector3.up * context.Profile.gravity, _groundNormal) *
                            context.Profile.slideGravityScale;
            Vector3 planar = new Vector3(context.PlanarVelocity.x, 0f, context.PlanarVelocity.z);
            planar += along * dt;

            // She may aim a slide, not pivot it.
            if (Mathf.Abs(input.Move.x) > 0.1f && planar.sqrMagnitude > 0.0001f)
                planar = Quaternion.Euler(0f, input.Move.x * context.Profile.slideSteerDegrees * dt, 0f) * planar;

            float speed = planar.magnitude;
            speed -= (context.Profile.slideFlatFriction + context.Profile.slideVelocityFriction * speed) * dt;
            speed = Mathf.Clamp(speed, 0f, context.Profile.slideSpeedCap);
            context.PlanarVelocity = planar.sqrMagnitude > 0.0001f
                ? planar.normalized * speed
                : Vector3.zero;

            // Follow the surface instead of walking off it: her horizontal velocity is projected onto the ground
            // plane, so the slide hugs a slope rather than leaving it. (Measured: with a plain horizontal move plus
            // gravity she lifted off a 32° ramp within two ticks, the ground probe then failed, and the slide decayed
            // as if it were on flat floor.)
            Vector3 alongSurface = Vector3.ProjectOnPlane(planar, _groundNormal);
            // A firm stick while grounded so she neither lifts off the slope nor chatters on and off the probe.
            context.VerticalVelocity = context.Grounded ? -2f : context.VerticalVelocity - Mathf.Abs(context.Profile.gravity) * dt;
            context.Move((alongSurface + Vector3.up * context.VerticalVelocity) * dt);

            context.Pose.State = MotorStateId.Slide;
            context.Pose.Tier = LocomotionTier.Crouch;
            context.Pose.CrouchAmount = 1f;
            context.Pose.LeanDegrees = input.HasMove ? 12f : 4f;
            context.Pose.StrideLength = 0f;
            context.Pose.Speed = speed;
            context.Pose.EyeHeight = context.Policy.EyeHeight;
            context.Pose.LeftArmReach = Mathf.Clamp01(context.Pose.LeftArmReach - dt * 3f);
            context.Pose.RightArmReach = Mathf.Clamp01(context.Pose.RightArmReach - dt * 3f);

            // ---- exits, in the order she listed them: jump, walk, dash, or letting go of Ctrl ----
            if (input.JumpPressed && context.Grounded)
            {
                float gravity = Mathf.Abs(context.Profile.gravity);
                context.VerticalVelocity = Mathf.Sqrt(2f * gravity * context.Profile.jumpHeight);
                LeaveTo(context, MotorStateId.Air);
                return;
            }

            if (input.DashPressed && context.Motor.RequestDash(input)) return;

            bool walkAgain = input.HasMove && !_hadMove;
            _hadMove = input.HasMove;

            if (_time < context.Profile.slideMinDuration) return;

            bool tooSlow = speed <= Mathf.Max(0.5f, context.Profile.sprintExitSpeed * 0.25f);
            if (!input.CtrlHeld || walkAgain || tooSlow) LeaveTo(context, MotorStateId.Locomotion);
        }

        private static void LeaveTo(MotorContext context, MotorStateId next)
        {
            float stand = context.Profile.standHeight;
            bool canStand = context.HasHeadroom(stand);

            if (next == MotorStateId.Locomotion)
            {
                bool keepMomentum = context.HorizontalSpeed > context.Profile.walkSpeed * 1.05f;
                context.Tier = !canStand
                    ? LocomotionTier.Crouch
                    : keepMomentum ? LocomotionTier.Sprint : LocomotionTier.Walk;
                context.SetStanceCapsule(context.Tier);
                context.ApplyStancePresentation(context.Tier);
            }

            context.Motor.RequestState(next);
        }
    }
}
