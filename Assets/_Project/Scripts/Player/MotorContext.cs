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

        // ---------- transition grace (PLAN 12.2/12.3, D28) ----------
        // All four clocks are ticked by PlayerMotor.Update and by nothing else: two states read the same numbers
        // (Locomotion and Air), and a per-state timer would be reset by the very handover the grace exists to cover.

        /// <summary>Seconds of jump grace left after leaving the ground.</summary>
        public float CoyoteLeft;

        /// <summary>Seconds a Ctrl request made in the air stays valid, so a hold through a landing starts a slide.</summary>
        public float SlideIntentLeft;

        /// <summary>Seconds a jump pressed in the air stays valid, so the press lands on the touchdown frame.</summary>
        public float JumpIntentLeft;

        /// <summary>Which forgiveness made the last jump, and when — the readout's "assist" line.</summary>
        public MotorAssistKind LastAssist = MotorAssistKind.None;
        public float LastAssistAt = float.NegativeInfinity;
        public int CoyoteJumps;
        public int BufferedJumps;

        /// <summary>On the ground, or still inside the grace after leaving it.</summary>
        public bool CanCoyoteJump
        {
            get { return Grounded || CoyoteLeft > 0f; }
        }

        /// <summary>
        /// The one jump in the motor. Consumes the grace so one leave-ground is worth exactly one jump (the grace can
        /// never become a double jump), and clears any buffered request it answers. <paramref name="assist"/> is what the
        /// readout names; a plain ground jump passes <see cref="MotorAssistKind.None"/>.
        /// </summary>
        public void Jump(float height, MotorAssistKind assist = MotorAssistKind.None)
        {
            VerticalVelocity = Mathf.Sqrt(2f * Mathf.Abs(Profile.gravity) * height);
            CoyoteLeft = 0f;
            JumpIntentLeft = 0f;

            if (assist == MotorAssistKind.None) return;

            LastAssist = assist;
            LastAssistAt = Time.time;
            if (assist == MotorAssistKind.Coyote) CoyoteJumps++;
            else BufferedJumps++;
        }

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

        /// <summary>
        /// The camera's forward flattened to the ground plane — the dash's no-input direction (her answer to Q-C:
        /// "toward the camera's forward, ignoring body yaw"). Taken from the rig's yaw, never its pitch.
        /// </summary>
        public Vector3 CameraPlanarForward
        {
            get
            {
                if (Rig != null)
                {
                    Vector3 forward = Quaternion.Euler(0f, Rig.Yaw, 0f) * Vector3.forward;
                    forward.y = 0f;
                    if (forward.sqrMagnitude > 0.0001f) return forward.normalized;
                }
                return ForwardPlanar;
            }
        }

        /// <summary>
        /// The surface under her feet: normal and slope. `CharacterController.isGrounded` gives no normal, and the
        /// slide is the first state that needs one.
        /// </summary>
        public bool ProbeGround(out Vector3 normal, out float slopeDegrees)
        {
            normal = Vector3.up;
            slopeDegrees = 0f;
            if (Controller == null) return false;

            // A single ray is not enough: the origin sits inside her own capsule, and whether Unity reports that
            // collider first is not something to depend on (measured: the probe returned false for every tick of a
            // slide on a 32° ramp when the ray started inside the CharacterController). Take the nearest hit that is
            // not hers.
            float reach = Controller.stepOffset + 0.7f;
            Vector3 origin = FeetPosition + Vector3.up * (Controller.stepOffset + 0.15f);

            RaycastHit[] hits = new RaycastHit[8];
            int count = Physics.RaycastNonAlloc(origin, Vector3.down, hits, reach, SolidMask, QueryTriggerInteraction.Ignore);

            float nearest = float.MaxValue;
            bool found = false;
            for (int i = 0; i < count; i++)
            {
                Collider other = hits[i].collider;
                if (other == null) continue;
                if (Body != null && (other.transform == Body || other.transform.IsChildOf(Body))) continue;
                if (hits[i].distance >= nearest) continue;

                nearest = hits[i].distance;
                normal = hits[i].normal;
                found = true;
            }

            if (!found) return false;

            slopeDegrees = Vector3.Angle(normal, Vector3.up);
            return true;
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

        private bool _heightBlending;
        private float _heightFrom;
        private float _heightTo;
        private float _heightT;

        /// <summary>
        /// State-owned capsule: height and centre move together so eye and collider cannot disagree. Shrinking is
        /// instant (nothing new is occupied); growing is blended, because a snap is what felt bad going into crouch and
        /// prone (her 2026-11-17 note, D27.6).
        /// </summary>
        public void SetStanceCapsule(LocomotionTier tier)
        {
            Tier = tier;

            float target = Profile.StanceHeight(tier);
            float current = Controller != null ? Controller.height : target;

            if (target <= current + 0.001f)
            {
                SetCapsuleHeight(target);
                _heightBlending = false;
                return;
            }

            _heightFrom = current;
            _heightTo = target;
            _heightT = 0f;
            _heightBlending = true;
        }

        /// <summary>Advances a pending stance growth. Cancels if the taller capsule would not fit.</summary>
        public void TickStanceBlend(float dt)
        {
            if (!_heightBlending || Controller == null) return;

            float duration = Mathf.Max(0.02f, Profile != null ? Profile.stanceBlendTime : 0.18f);
            _heightT = Mathf.Clamp01(_heightT + dt / duration);

            float height = Mathf.Lerp(_heightFrom, _heightTo, Mathf.SmoothStep(0f, 1f, _heightT));
            if (!HasHeadroom(height))
            {
                _heightBlending = false;
                return;
            }

            SetCapsuleHeight(height);
            if (_heightT >= 1f) _heightBlending = false;
        }

        public bool IsBlendingStance { get { return _heightBlending; } }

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
