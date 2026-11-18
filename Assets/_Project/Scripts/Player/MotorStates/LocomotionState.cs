using ActionAdventure.Traversal;
using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>
    /// Ground movement and the four stances. **Walk** is the input tier; **Sprint** is a momentum tier — entered by a
    /// dash and bled off by ground drag, because there is no sprint key (her decision, 2026-11-17 D27.2); **Crouch** is a
    /// Ctrl tap and **Prone** a Ctrl hold past the threshold (D27.1). Standing up is refused while the standing volume is
    /// blocked, and every stance change blends rather than snaps (D27.6).
    /// </summary>
    public sealed class LocomotionState : IMotorState
    {
        public MotorStateId Id { get { return MotorStateId.Locomotion; } }

        public void Enter(MotorContext context)
        {
            LocomotionTier tier = context.Tier;
            if (tier != LocomotionTier.Crouch && tier != LocomotionTier.Prone)
            {
                if (!context.HasHeadroom(context.Profile.standHeight)) tier = LocomotionTier.Crouch;
            }

            ApplyStance(context, tier);
            context.Pose.State = MotorStateId.Locomotion;
        }

        public void Exit(MotorContext context)
        {
        }

        public void Tick(MotorContext context, MotorInput input, float dt)
        {
            // Leaving prone is how any other movement mode starts ("cntrl or space or shift entering some other mode of
            // movement gets up from prone"). The press is consumed here so it cannot also crouch her again below.
            bool ctrlConsumed = false;
            if (context.Tier == LocomotionTier.Prone &&
                (input.CtrlPressed || input.JumpPressed || input.DashPressed))
            {
                ApplyStance(context, context.HasHeadroom(context.Profile.standHeight)
                    ? LocomotionTier.Walk
                    : LocomotionTier.Crouch);
                ctrlConsumed = input.CtrlPressed;
            }

            // Climb entry: Space at an authored face (IN2). No point in reach means no climb at all (R1).
            MantlePoint point;
            if (input.JumpPressed &&
                MantlePoint.TryFind(context.FeetPosition, context.ForwardPlanar, MotorStateId.Locomotion, out point))
            {
                context.Motor.BeginClimb(point);
                return;
            }

            if (input.DashPressed && context.Motor.RequestDash(input)) return;

            // Ctrl while fast or on a slope is a slide, not a crouch (her answer to Q-B). A request made in the air
            // lives a few frames past the handover, so holding Ctrl through a landing slides (hers, Q-G, PLAN 12.3).
            // The latch only decides whether the request is still alive — EntryAllowed still demands real ground.
            bool slideRequested = input.CtrlPressed || context.SlideIntentLeft > 0f;
            if (slideRequested && !ctrlConsumed && SlideState.EntryAllowed(context))
            {
                context.SlideIntentLeft = 0f;
                context.Motor.RequestState(MotorStateId.Slide);
                return;
            }

            HandleStance(context, input, ctrlConsumed);
            if (context.Current != MotorStateId.Locomotion) return;

            // The jump reads the grace rather than the ground flag: CharacterController.isGrounded drops for a frame on
            // a slope, a step or a seam, and a press on that frame used to be swallowed (hers, 2026-11-17).
            bool wantsJump = input.JumpPressed && context.CanCoyoteJump &&
                             (context.Tier == LocomotionTier.Walk || context.Tier == LocomotionTier.Sprint);
            if (wantsJump)
            {
                MotorAssistKind assist = context.Grounded ? MotorAssistKind.None : MotorAssistKind.Coyote;
                context.Jump(context.Profile.jumpHeight, assist);
            }

            if (context.Tier == LocomotionTier.Sprint) MoveWithMomentum(context, input, dt);
            else
            {
                float speed = context.Profile.StanceSpeed(context.Tier);
                Vector3 desired = context.DesiredDirection(input.Move) * speed;
                context.AccelerateTowards(desired, context.Profile.groundAcceleration, dt);
            }

            context.MoveWithGravity(dt, 1f);

            bool low = context.Tier == LocomotionTier.Crouch || context.Tier == LocomotionTier.Prone;
            context.Pose.State = MotorStateId.Locomotion;
            context.Pose.CrouchAmount = low ? 1f : 0f;
            context.Pose.LeanDegrees = context.Tier == LocomotionTier.Sprint ? 8f : 0f;
            context.Pose.StrideLength = context.HorizontalSpeed * dt;
            context.Pose.Speed = context.HorizontalSpeed;

            // The bob's rate is a setting, not a stride derivation. Speed × 1.6 turns per metre ran at 6.6 Hz at walk
            // and ignored every value she tuned (her 2026-11-18 report); speed still scales the depth in the rig, and
            // the phase only advances while she is actually moving.
            if (context.HorizontalSpeed > 0.2f)
            {
                float bobRate = context.Feedback != null ? Mathf.Max(0.05f, context.Feedback.bobFrequency) : 1.6f;
                context.Pose.BobPhase = Mathf.Repeat(context.Pose.BobPhase + bobRate * dt, 1f);
            }
            context.Pose.EyeHeight = context.Policy.EyeHeight;
            context.Pose.LeftArmReach = Mathf.Clamp01(context.Pose.LeftArmReach - dt * 4f);
            context.Pose.RightArmReach = Mathf.Clamp01(context.Pose.RightArmReach - dt * 4f);

            if (wantsJump || (!context.Grounded && context.TimeInState > 0.05f))
                context.Motor.RequestState(MotorStateId.Air);
        }

        /// <summary>
        /// Sprint is not driven by input — it is what is left of a dash. Input may steer it, nothing accelerates it, and
        /// ground drag bleeds it off while she keeps driving it. Letting go is different: on the ground, no input means
        /// standing still, so the tier brakes at the same acceleration the walk uses instead of coasting on drag
        /// (her report, 2026-11-18: a no-input dash slid "a long distance … like there's very little friction").
        /// </summary>
        private static void MoveWithMomentum(MotorContext context, MotorInput input, float dt)
        {
            Vector3 planar = new Vector3(context.PlanarVelocity.x, 0f, context.PlanarVelocity.z);
            float speed = planar.magnitude;

            if (input.HasMove && speed > 0.01f)
            {
                Vector3 desired = context.DesiredDirection(input.Move) * speed;
                planar = Vector3.RotateTowards(planar, desired,
                    context.Profile.groundSteerDegrees * Mathf.Deg2Rad * dt, 0f);
                speed = planar.magnitude;
            }

            float deceleration = input.HasMove
                ? context.Profile.groundDrag
                : context.Profile.groundAcceleration;
            speed = Mathf.Max(0f, speed - deceleration * dt);
            context.PlanarVelocity = planar.sqrMagnitude > 0.0001f
                ? planar.normalized * speed
                : Vector3.zero;

            if (speed <= context.Profile.sprintExitSpeed) ApplyStance(context, LocomotionTier.Walk);
        }

        private static void HandleStance(MotorContext context, MotorInput input, bool ctrlConsumed)
        {
            LocomotionTier tier = context.Tier;

            // Hold Ctrl while crouched and slow -> prone (0.22 s, hers as an option text).
            if (tier == LocomotionTier.Crouch && input.CtrlHeld &&
                input.CtrlHoldTime >= context.Profile.proneHoldTime)
            {
                ApplyStance(context, LocomotionTier.Prone);
                return;
            }

            if (!input.CtrlPressed || ctrlConsumed) return;

            if (tier == LocomotionTier.Crouch || tier == LocomotionTier.Prone)
            {
                ApplyStance(context, context.HasHeadroom(context.Profile.standHeight)
                    ? LocomotionTier.Walk
                    : LocomotionTier.Crouch);
            }
            else
            {
                ApplyStance(context, LocomotionTier.Crouch);
            }
        }

        private static void ApplyStance(MotorContext context, LocomotionTier tier)
        {
            context.SetStanceCapsule(tier);
            context.ApplyStancePresentation(tier);
            context.Pose.Tier = tier;
            context.Pose.CrouchAmount = tier == LocomotionTier.Walk || tier == LocomotionTier.Sprint ? 0f : 1f;
            context.Pose.LeanDegrees = tier == LocomotionTier.Sprint ? 8f : 0f;
        }
    }
}
