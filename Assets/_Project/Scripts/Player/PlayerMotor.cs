using System;
using System.Collections.Generic;
using ActionAdventure.Traversal;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ActionAdventure.Player
{
    /// <summary>
    /// The one owner of movement: it reads one input snapshot per frame, ticks the active state, and does
    /// nothing else. Camera and feedback are subscribers, not branches (her requirement, 2026-11-13:
    /// "it needs a decent architecture behind it").
    ///
    /// Intent methods (<see cref="StartDash"/>, <see cref="ForceState"/>, <see cref="ResetMotion"/>) are public
    /// so a probe or a future ability can drive the motor without pretending to be a device.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private MovementProfile profile;
        [SerializeField] private FeedbackProfile feedback;
        [SerializeField] private PlayerCameraRig rig;
        [SerializeField] private LayerMask solidMask = ~0;

        [Header("Debug")]
        [SerializeField] private bool logStateChanges;

        /// <summary>Raised for feedback and the future body rig: (event, magnitude).</summary>
        public event Action<MotorEventId, float> MotorEvent;

        /// <summary>Raised on every transition: (from, to).</summary>
        public event Action<MotorStateId, MotorStateId> StateChanged;

        private readonly Dictionary<MotorStateId, IMotorState> _states = new Dictionary<MotorStateId, IMotorState>();
        private MotorContext _context;
        private IMotorState _state;
        private MotorInput _input;

        private bool _inTick;
        private bool _hasRequest;
        private MotorStateId _requestedState;

        public MotorContext Context { get { return _context; } }
        public MotorStateId StateId { get { return _context.Current; } }
        public string StateName { get { return _context.Current.ToString(); } }
        public LocomotionTier Tier { get { return _context.Tier; } }
        public BodyPose Pose { get { return _context.Pose; } }
        public CameraPolicy Policy { get { return _context.Policy; } }
        public MovementProfile Profile { get { return _context.Profile; } }
        public CharacterController Controller { get { return _context.Controller; } }

        public bool IsGrounded { get { return _context.Grounded; } }
        public bool IsDashing { get { return _context.Current == MotorStateId.Dash; } }
        public bool IsClimbing { get { return _context.Current == MotorStateId.Climb; } }
        public bool IsMantling { get { return _context.Current == MotorStateId.Mantle; } }
        public bool IsHanging { get { return _context.Current == MotorStateId.WallHang; } }
        public float HorizontalSpeed { get { return _context.HorizontalSpeed; } }
        public float VerticalSpeed { get { return _context.VerticalVelocity; } }

        /// <summary>Probe surface: how many dashes this motor has started.</summary>
        public int DashesStarted { get; private set; }

        /// <summary>Where a dash started on this frame would take her — used by the landing marker.</summary>
        public Vector3 PreviewDashDirection { get; private set; }

        public bool CanDash
        {
            get
            {
                if (_context.DashCooldownLeft > 0f) return false;
                if (_context.Current == MotorStateId.Dash) return false;
                if (_context.Current == MotorStateId.Mantle) return false;
                if (_context.Current == MotorStateId.Climb) return false;
                if (_context.Current == MotorStateId.WallHang) return false;
                return _context.Grounded || _context.AirDashesLeft > 0;
            }
        }

        private void Awake()
        {
            CharacterController controller = GetComponent<CharacterController>();
            if (profile == null) profile = ScriptableObject.CreateInstance<MovementProfile>();
            if (feedback == null) feedback = ScriptableObject.CreateInstance<FeedbackProfile>();

            _context = new MotorContext
            {
                Motor = this,
                Controller = controller,
                Body = transform,
                Profile = profile,
                Feedback = feedback,
                SolidMask = solidMask,
                PlanarVelocity = Vector3.zero,
                VerticalVelocity = -1f,
                AirDashesLeft = profile.airDashCharges
            };

            if (rig == null) rig = GetComponent<PlayerCameraRig>();
            _context.Rig = rig;

            BuildStates();

            _state = _states[MotorStateId.Locomotion];
            _context.Current = MotorStateId.Locomotion;
            _context.Previous = MotorStateId.Locomotion;
            _state.Enter(_context);
            PreviewDashDirection = Vector3.up;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void BuildStates()
        {
            _states.Clear();
            _states[MotorStateId.Locomotion] = new LocomotionState();
            _states[MotorStateId.Air] = new AirState();
            _states[MotorStateId.Dash] = new DashState();
            _states[MotorStateId.Climb] = new ClimbState();
            _states[MotorStateId.Mantle] = new MantleState();
            _states[MotorStateId.WallHang] = new WallHangState();
            _states[MotorStateId.WallJump] = new WallJumpState();
        }

        private void Update()
        {
            if (Keyboard.current == null || Mouse.current == null) return;

            _input = MotorInput.Read();
            if (_input.CursorTogglePressed) ToggleCursor();
            if (Cursor.lockState != CursorLockMode.Locked) _input.LookDelta = Vector2.zero;

            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            _context.DeltaTime = dt;
            _context.TimeInState += dt;
            _context.Grounded = _context.Controller.isGrounded;

            if (_context.DashCooldownLeft > 0f) _context.DashCooldownLeft -= dt;
            if (_context.Grounded && _context.Current != MotorStateId.Dash)
                _context.AirDashesLeft = _context.Profile.airDashCharges;

            PreviewDashDirection = ComputeDashDirection(_input);

            // The camera applies the policy the previous state published; the state then publishes this
            // frame's policy for the next one. One frame of lag on the clamp constant, not on the look.
            if (_context.Rig != null) _context.Rig.ApplyLook(_input.LookDelta, _context.Policy, dt);

            _inTick = true;
            _state.Tick(_context, _input, dt);
            _inTick = false;

            if (_hasRequest)
            {
                _hasRequest = false;
                ChangeState(_requestedState);
            }
        }

        private void ToggleCursor()
        {
            bool unlock = Cursor.lockState == CursorLockMode.Locked;
            Cursor.lockState = unlock ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = unlock;
        }

        /// <summary>Asks for a transition. Inside a tick it is deferred to the end of the frame; outside, it is immediate.</summary>
        public void RequestState(MotorStateId next)
        {
            if (_inTick)
            {
                _requestedState = next;
                _hasRequest = true;
                return;
            }

            ChangeState(next);
        }

        /// <summary>Immediate transition. States use <see cref="RequestState"/>; probes and abilities may use this.</summary>
        public void ChangeState(MotorStateId next)
        {
            if (_state != null && _context.Current == next) return;

            MotorStateId from = _context.Current;
            if (_state != null) _state.Exit(_context);

            IMotorState state;
            if (!_states.TryGetValue(next, out state))
            {
                Debug.LogError("[PlayerMotor] no state registered for " + next);
                return;
            }

            _state = state;
            _context.Previous = from;
            _context.Current = next;
            _context.TimeInState = 0f;
            _context.Pose.State = next;

            _state.Enter(_context);

            if (StateChanged != null) StateChanged(from, next);
            RaiseEvent(MotorEventId.StateChanged, 0f);
            if (logStateChanges) Debug.Log("[PlayerMotor] " + from + " → " + next);
        }

        public void RaiseEvent(MotorEventId id, float magnitude)
        {
            if (MotorEvent != null) MotorEvent(id, magnitude);
        }

        // ---------- dash intent ----------

        /// <summary>
        /// Starts a bounded dash along <paramref name="direction"/>. An empty direction falls back to the
        /// input-derived direction (movement input, camera-relative, Space adds lift) and then to straight up.
        /// </summary>
        public bool StartDash(Vector3 direction)
        {
            if (_context == null) return false;   // intent called before Awake (a respawn during a domain reload)
            if (!CanDash) return false;

            if (direction.sqrMagnitude < 0.0001f) direction = ComputeDashDirection(_input);
            if (direction.sqrMagnitude < 0.0001f) direction = Vector3.up;

            bool grounded = _context.Grounded;
            _context.PendingDashDirection = direction.normalized;
            _context.DashCooldownLeft = _context.Profile.dashCooldown;
            if (!grounded) _context.AirDashesLeft--;
            DashesStarted++;
            RequestState(MotorStateId.Dash);
            return true;
        }

        /// <summary>Dash request from a state: takes the current snapshot's direction.</summary>
        public bool RequestDash(MotorInput input)
        {
            return StartDash(ComputeDashDirection(input));
        }

        /// <summary>
        /// Movement input steers the dash, camera-relative and horizontal; Space adds lift; no input at all is
        /// a straight-up burst. Look pitch never steers it, which is what removed her "I don't know where I land".
        /// </summary>
        public Vector3 ComputeDashDirection(MotorInput input)
        {
            Vector3 forward = _context.ForwardPlanar;
            Vector3 right = _context.RightPlanar;

            Vector3 direction;
            if (input.HasMove)
                direction = right * input.Move.x + forward * input.Move.y;
            else
                direction = Vector3.up;

            if (input.JumpHeld) direction += Vector3.up * _context.Profile.dashLift;
            if (direction.sqrMagnitude < 0.0001f) direction = Vector3.up;
            return direction.normalized;
        }

        // ---------- mantle intent ----------

        /// <summary>Begins the committed mantle on an authored point. Called by Climb, Air or a probe.</summary>
        public bool BeginMantle(MantlePoint point)
        {
            if (point == null || _context == null) return false;
            if (_context.Current == MotorStateId.Mantle) return false;

            _context.ActivePoint = point;
            RequestState(MotorStateId.Mantle);
            return true;
        }

        /// <summary>Climb entry on an authored point (no point, no climb — R1).</summary>
        public bool BeginClimb(MantlePoint point)
        {
            if (point == null || _context == null) return false;
            if (_context.Current == MotorStateId.Climb || _context.Current == MotorStateId.Mantle) return false;

            _context.ActivePoint = point;
            RequestState(MotorStateId.Climb);
            return true;
        }

        /// <summary>Used by respawn and by probes: clears stored momentum and leaves any verb.</summary>
        public void ResetMotion()
        {
            // PlayerCombat calls this from death/respawn, which can land before this component has run Awake
            // (seen across a domain reload: NullReferenceException at this line, five times in one play session).
            if (_context == null) return;

            _context.PlanarVelocity = Vector3.zero;
            _context.VerticalVelocity = -1f;
            _context.DashCooldownLeft = 0f;
            _context.AirDashesLeft = _context.Profile.airDashCharges;
            _context.ActivePoint = null;
            _context.PendingDashDirection = Vector3.zero;
            if (_context.Rig != null) _context.Rig.EndMantleScript();

            if (_context.Current != MotorStateId.Locomotion)
            {
                _hasRequest = false;
                ChangeState(MotorStateId.Locomotion);
            }
        }

        /// <summary>Probe convenience: the state a fresh motor starts in.</summary>
        public string Describe()
        {
            return _context.Current + " tier=" + _context.Tier +
                   " grounded=" + _context.Grounded +
                   " pose(crouch=" + _context.Pose.CrouchAmount.ToString("0.00") +
                   " lean=" + _context.Pose.LeanDegrees.ToString("0.0") +
                   " arms=" + _context.Pose.LeftArmReach.ToString("0.00") + "/" + _context.Pose.RightArmReach.ToString("0.00") +
                   ") fov=" + _context.Policy.Fov.ToString("0.0") +
                   " eye=" + _context.Policy.EyeHeight.ToString("0.00");
        }
    }
}
