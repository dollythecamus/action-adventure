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
                context.Motor.RequestState(MotorStateId.Locomotion);
            }
        }
    }
}
