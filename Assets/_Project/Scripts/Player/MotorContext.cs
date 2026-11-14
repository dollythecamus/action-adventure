using ActionAdventure.Traversal;
using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>
    /// The one object every state mutates. It owns the shared substrate (velocities, timers, capsule,
    /// current state) and nothing about any particular verb — states own those.
    /// </summary>
    public sealed class MotorContext
    {
        public PlayerMotor Motor;
        public CharacterController Controller;
        public Transform Body;
        public PlayerCameraRig Rig;
        public MovementProfile Profile;
        public FeedbackProfile Feedback;
        public LayerMask SolidMask = ~0;

        public MotorStateId Current = MotorStateId.Locomotion;
        public MotorStateId Previous = MotorStateId.Locomotion;
        public float TimeInState;
        public float DeltaTime;

        public Vector3 PlanarVelocity;
        public float VerticalVelocity;
        public float DashCooldownLeft;
        public int AirDashesLeft;
        public bool Grounded;

        /// <summary>Set by whoever starts a dash; <c>DashState</c> consumes and clears it.</summary>
        public Vector3 PendingDashDirection;

        /// <summary>The authored mantle point the active climb/mantle belongs to.</summary>
        public MantlePoint ActivePoint;

        public LocomotionTier Tier = LocomotionTier.Walk;
        public BodyPose Pose = BodyPose.Default;
        public CameraPolicy Policy;

        public Vector3 FeetPosition
        {
            get { return Body != null ? Body.position : Vector3.zero; }
        }

        public Vector3 ForwardPlanar
        {
            get { return Flatten(Body.forward); }
        }

        public Vector3 RightPlanar
        {
            get { return Flatten(Body.right); }
        }

        public float HorizontalSpeed
        {
            get { return new Vector3(PlanarVelocity.x, 0f, PlanarVelocity.z).magnitude; }
        }

        public static Vector3 Flatten(Vector3 vector)
        {
            vector.y = 0f;
            return vector.sqrMagnitude < 0.0001f ? Vector3.zero : vector.normalized;
        }

        public void Move(Vector3 delta)
        {
            if (Controller != null && Controller.enabled) Controller.Move(delta);
        }

        /// <summary>Camera-relative direction for a move snapshot, flattened to the ground plane.</summary>
        public Vector3 DesiredDirection(Vector2 move)
        {
            if (move.sqrMagnitude < 0.0001f) return Vector3.zero;
            Vector3 direction = RightPlanar * move.x + ForwardPlanar * move.y;
            return direction.sqrMagnitude < 0.0001f ? Vector3.zero : direction.normalized;
        }

        /// <summary>Aims the planar velocity at <paramref name="target"/> with <paramref name="acceleration"/>.</summary>
        public void AccelerateTowards(Vector3 target, float acceleration, float dt)
        {
            Vector3 current = new Vector3(PlanarVelocity.x, 0f, PlanarVelocity.z);
            Vector3 next = Vector3.MoveTowards(current, target, acceleration * dt);
            PlanarVelocity.x = next.x;
            PlanarVelocity.z = next.z;
        }

        /// <summary>Integrates gravity and moves the controller. Locomotion and Air both use this.</summary>
        public void MoveWithGravity(float dt, float gravityScale)
        {
            if (Grounded && VerticalVelocity <= 0f) VerticalVelocity = -1f;
            VerticalVelocity += Profile.gravity * gravityScale * dt;
            Move((PlanarVelocity + Vector3.up * VerticalVelocity) * dt);
        }

        /// <summary>State-owned capsule: height and centre move together so eye and collider cannot disagree.</summary>
        public void SetStanceCapsule(LocomotionTier tier)
        {
            SetCapsuleHeight(Profile.StanceHeight(tier));
            Tier = tier;
        }

        public void SetCapsuleHeight(float height)
        {
            float radius = Profile != null ? Profile.bodyRadius : 0.32f;
            float resolved = Mathf.Max(height, radius * 2f + 0.02f);
            Controller.height = resolved;
            Controller.center = new Vector3(0f, resolved * 0.5f, 0f);
        }

        /// <summary>
        /// Can the body occupy a capsule of this height here? Used before standing up: without it she stands
        /// inside geometry the first time a low gap is designed.
        /// </summary>
        public bool HasHeadroom(float height)
        {
            if (Controller == null) return true;

            float radius = Mathf.Max(0.05f, (Profile != null ? Profile.bodyRadius : 0.32f) * 0.95f);
            float resolved = Mathf.Max(height, radius * 2f + 0.02f);
            Vector3 bottom = FeetPosition + Vector3.up * (radius + 0.02f);
            Vector3 top = FeetPosition + Vector3.up * (resolved - radius - 0.02f);

            Collider[] hits = new Collider[8];
            int count = Physics.OverlapCapsuleNonAlloc(bottom, top, radius, hits, SolidMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider hit = hits[i];
                if (hit == null) continue;
                if (hit.transform == Body || hit.transform.IsChildOf(Body)) continue;
                return false;
            }

            return true;
        }

        /// <summary>Writes the stance's eye height and FOV into the pose and the policy.</summary>
        public void ApplyStancePresentation(LocomotionTier tier)
        {
            float fov = Feedback != null ? Feedback.baseFov : 75f;
            float eye = Profile.StanceEyeHeight(tier);
            float pitchLimit = tier == LocomotionTier.Prone
                ? Profile.pronePitchLimit
                : Profile.standPitchLimit;

            if (Feedback != null)
            {
                if (tier == LocomotionTier.Prone) fov = Feedback.proneFov;
                else if (tier == LocomotionTier.Sprint) fov = Feedback.sprintFov;
            }

            Policy = CameraPolicy.Free(pitchLimit, fov, eye);
            Pose.Tier = tier;
            Pose.EyeHeight = eye;
        }
    }
}
