using ActionAdventure.Traversal;
using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>Jump, fall, air control and the airborne entries into dash, climb and mantle.</summary>
    public sealed class AirState : IMotorState
    {
        private float _fallSpeed;

        public MotorStateId Id { get { return MotorStateId.Air; } }

        public void Enter(MotorContext context)
        {
            context.ApplyStancePresentation(context.Tier);
            context.Policy = CameraPolicy.Free(
                context.Profile.standPitchLimit,
                context.Feedback != null ? context.Feedback.baseFov : 75f,
                context.Profile.StanceEyeHeight(context.Tier));

            context.Pose.State = MotorStateId.Air;
            context.Pose.CrouchAmount = 0f;
            context.Pose.LeanDegrees = 0f;
            context.Pose.StrideLength = 0f;
            context.Pose.LeftArmReach = 0f;
            context.Pose.RightArmReach = 0f;
            _fallSpeed = 0f;
        }

        public void Exit(MotorContext context)
        {
        }

        public void Tick(MotorContext context, MotorInput input, float dt)
        {
            // Space in the air grabs an authored face (there is no double jump): climb if she is below the top-out,
            // mantle straight over if she is already inside the grab window.
            MantlePoint point = null;
            if (input.JumpPressed &&
                MantlePoint.TryFind(context.FeetPosition, context.ForwardPlanar, MotorStateId.Air, out point))
            {
                float exitY = point.Exit.position.y;
                if (context.FeetPosition.y >= exitY - context.Profile.mantleAirGrabWindow)
                    context.Motor.BeginMantle(point);
                else
                    context.Motor.BeginClimb(point);
                return;
            }

            if (input.DashPressed && context.Motor.RequestDash(input)) return;

            // A jump pressed inside the grace still fires here, which is the site that matters: Locomotion hands over
            // to Air on the FIRST frame without ground (`TimeInState` is the age of the state, not the time off the
            // ground), so after a ledge the press has nowhere else to land. Consuming the grace in Jump() is what keeps
            // this from becoming a double jump.
            if (input.JumpPressed && context.CoyoteLeft > 0f && context.VerticalVelocity <= 0.01f)
            {
                context.Jump(context.Profile.jumpHeight, MotorAssistKind.Coyote);
            }
            else if (input.JumpPressed)
            {
                // No grab, no dash: the press is for the ground. It outlives a few frames of descent so it fires on
                // the touchdown frame instead of being dropped (hers, Q-I, at most 0.10 s).
                context.JumpIntentLeft = context.Profile.jumpBufferTime;
            }

            // Ctrl held in the air is a slide request for the ground. AirState used to ignore Ctrl entirely, and the
            // slide starts on a press EDGE, so a hold through a landing could never start one (hers, 2026-11-17).
            if (input.CtrlHeld && context.HorizontalSpeed >= context.Profile.slideMinSpeed)
                context.SlideIntentLeft = context.Profile.slideLandBuffer;
            else if (!input.CtrlHeld)
                context.SlideIntentLeft = 0f;

            _fallSpeed = Mathf.Abs(context.VerticalVelocity);

            // Air control steers, it does not brake: with no movement input the momentum a dash left her with
            // survives the fall. Decelerating toward zero here ate the whole dash (measured: 1.8 m of the burst
            // lost) and made the landing marker's ballistic prediction wrong by the same amount.
            if (input.HasMove)
            {
                Vector3 desired = context.DesiredDirection(input.Move) * context.Profile.walkSpeed;
                context.AccelerateTowards(desired, context.Profile.airAcceleration, dt);
            }

            context.MoveWithGravity(dt, 1f);

            context.Pose.State = MotorStateId.Air;
            context.Pose.EyeHeight = context.Policy.EyeHeight;
            context.Pose.LeftArmReach = Mathf.Clamp01(context.Pose.LeftArmReach + dt);
            context.Pose.RightArmReach = Mathf.Clamp01(context.Pose.RightArmReach + dt);

            if (context.Grounded && context.VerticalVelocity <= 0f)
            {
                context.Motor.RaiseEvent(MotorEventId.Landed, _fallSpeed);

                // A jump pressed just before touchdown fires on the touchdown frame, under the same tier gate as the
                // ground jump: a crouched landing does not launch her.
                if (context.JumpIntentLeft > 0f &&
                    (context.Tier == LocomotionTier.Walk || context.Tier == LocomotionTier.Sprint))
                {
                    context.Jump(context.Profile.jumpHeight, MotorAssistKind.Buffered);
                    return;   // stay in Air: the next tick's gravity integration carries her up
                }

                context.Motor.RequestState(MotorStateId.Locomotion);
            }
        }
    }
}
