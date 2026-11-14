using ActionAdventure.Traversal;
using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>
    /// Ground movement and the four stances: walk, sprint (Shift), crouch (C toggle), prone (Ctrl held).
    /// Capsule height and eye height are set from the same stance value, so the collider and the camera never
    /// disagree; standing up is refused while the standing volume is blocked.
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
            HandleStance(context, input);

            // Authored climb gate: no mantle point in reach means no climb at all (R1).
            MantlePoint point;
            if (input.ClimbHeld && MantlePoint.TryFind(context.FeetPosition, context.ForwardPlanar, MotorStateId.Locomotion, out point))
            {
                context.Motor.BeginClimb(point);
                return;
            }

            if (input.DashPressed && context.Motor.RequestDash(input)) return;

            bool wantsJump = input.JumpPressed && context.Grounded &&
                             (context.Tier == LocomotionTier.Walk || context.Tier == LocomotionTier.Sprint);
            if (wantsJump)
            {
                float gravity = Mathf.Abs(context.Profile.gravity);
                context.VerticalVelocity = Mathf.Sqrt(2f * gravity * context.Profile.jumpHeight);
            }

            float speed = context.Profile.StanceSpeed(context.Tier);
            Vector3 desired = context.DesiredDirection(input.Move) * speed;
            context.AccelerateTowards(desired, context.Profile.groundAcceleration, dt);
            context.MoveWithGravity(dt, 1f);

            context.Pose.State = MotorStateId.Locomotion;
            context.Pose.CrouchAmount = context.Tier == LocomotionTier.Crouch ? 1f
                : context.Tier == LocomotionTier.Prone ? 1f
                : 0f;
            context.Pose.LeanDegrees = context.Tier == LocomotionTier.Sprint ? 8f : 0f;
            context.Pose.StrideLength = context.HorizontalSpeed * dt;
            context.Pose.BobPhase = Mathf.Repeat(context.Pose.BobPhase + context.HorizontalSpeed * dt * 1.6f, 1f);
            context.Pose.EyeHeight = context.Policy.EyeHeight;
            context.Pose.LeftArmReach = Mathf.Clamp01(context.Pose.LeftArmReach - dt * 4f);
            context.Pose.RightArmReach = Mathf.Clamp01(context.Pose.RightArmReach - dt * 4f);

            if (wantsJump || (!context.Grounded && context.TimeInState > 0.05f))
                context.Motor.RequestState(MotorStateId.Air);
        }

        private static void HandleStance(MotorContext context, MotorInput input)
        {
            LocomotionTier tier = context.Tier;

            if (input.ProneHeld && tier != LocomotionTier.Prone)
            {
                ApplyStance(context, LocomotionTier.Prone);
                return;
            }

            if (!input.ProneHeld && tier == LocomotionTier.Prone)
            {
                bool canStand = context.HasHeadroom(context.Profile.standHeight);
                ApplyStance(context, canStand ? LocomotionTier.Walk : LocomotionTier.Crouch);
                return;
            }

            if (input.CrouchToggled)
            {
                if (tier == LocomotionTier.Crouch)
                    ApplyStance(context, context.HasHeadroom(context.Profile.standHeight) ? LocomotionTier.Walk : LocomotionTier.Crouch);
                else if (tier != LocomotionTier.Prone)
                    ApplyStance(context, LocomotionTier.Crouch);
                return;
            }

            if (tier == LocomotionTier.Sprint && (!input.SprintHeld || !input.HasMove))
                ApplyStance(context, LocomotionTier.Walk);
            else if (tier == LocomotionTier.Walk && input.SprintHeld && input.HasMove)
                ApplyStance(context, LocomotionTier.Sprint);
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
