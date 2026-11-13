using UnityEngine;
using UnityEngine.InputSystem;

namespace ActionAdventure.Player
{
    /// <summary>
    /// Disposable movement gym for the climb / dash comparison.
    /// Climb now tops out onto the ledge (mantle) and the old free-fly toggle is replaced by a
    /// bounded directional dash, per Chloe's 2026-11-13 playtest. Values stay provisional.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class SandboxMovementController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform view;

        [Header("Ground movement")]
        [SerializeField] private float walkSpeed = 5f;
        [SerializeField] private float groundAcceleration = 24f;
        [SerializeField] private float jumpHeight = 1.4f;
        [SerializeField] private float gravity = -22f;
        [SerializeField] private float lookSensitivity = 0.08f;

        [Header("Climb")]
        [SerializeField] private float climbSpeed = 3.2f;
        [SerializeField] private float wallReach = 1.05f;
        [SerializeField] private float mantleDuration = 0.3f;
        [SerializeField] private float mantleMaxRise = 1.55f;

        [Header("Dash (replaces free-fly)")]
        [SerializeField] private float dashSpeed = 20f;
        [SerializeField] private float dashDuration = 0.18f;
        [SerializeField] private float dashCooldown = 0.45f;
        [SerializeField] private int airDashCharges = 1;
        [SerializeField] private float dashExitRetain = 0.32f;

        private CharacterController _controller;
        private Vector3 _planarVelocity;
        private float _verticalVelocity;
        private float _pitch;

        private bool _isClimbing;
        private bool _isMantling;
        private bool _isDashing;

        private Vector3 _dashDirection;
        private float _dashTimeLeft;
        private float _dashCooldownLeft;
        private int _airDashesLeft;

        private Vector3 _mantleFrom;
        private Vector3 _mantleTo;
        private float _mantleElapsed;

        /// <summary>Probe surface: how many dashes the player has started this session.</summary>
        public int DashesStarted { get; private set; }
        public bool IsDashing => _isDashing;
        public bool IsClimbing => _isClimbing;
        public bool IsMantling => _isMantling;
        public bool IsGrounded => _controller != null && _controller.isGrounded;
        public float HorizontalSpeed => new Vector3(_planarVelocity.x, 0f, _planarVelocity.z).magnitude;
        public CharacterController Controller => _controller;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (view == null && Camera.main != null) view = Camera.main.transform;
            _airDashesLeft = airDashCharges;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            if (Keyboard.current == null || Mouse.current == null) return;

            ReadLook();
            HandleCursor();
            if (_dashCooldownLeft > 0f) _dashCooldownLeft -= Time.deltaTime;

            if (_isMantling)
            {
                UpdateMantle();
                return;
            }

            if (!_isDashing && TryStartDash())
            {
                UpdateDash();
                return;
            }

            if (_isDashing)
            {
                UpdateDash();
                return;
            }

            if (_controller.isGrounded)
            {
                if (_airDashesLeft != airDashCharges) _airDashesLeft = airDashCharges;
                _isClimbing = false;
            }

            bool wantsClimb = Keyboard.current.eKey.isPressed;
            if (wantsClimb && TryGetClimbWall(out RaycastHit wall))
            {
                MoveClimb(wall);
            }
            else if (wantsClimb && TryGetLedgeTarget(out Vector3 ledge))
            {
                BeginMantle(ledge);
                UpdateMantle();
            }
            else
            {
                _isClimbing = false;
                MoveGround();
            }
        }

        private void HandleCursor()
        {
            if (!Keyboard.current.escapeKey.wasPressedThisFrame) return;
            bool unlock = Cursor.lockState == CursorLockMode.Locked;
            Cursor.lockState = unlock ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = unlock;
        }

        private void ReadLook()
        {
            if (Cursor.lockState != CursorLockMode.Locked) return;
            Vector2 delta = Mouse.current.delta.ReadValue() * lookSensitivity;
            transform.Rotate(Vector3.up, delta.x, Space.World);
            _pitch = Mathf.Clamp(_pitch - delta.y, -82f, 82f);
            if (view != null) view.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        private Vector2 ReadMove()
        {
            Vector2 move = Vector2.zero;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) move.y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) move.y -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) move.x += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) move.x -= 1f;
            return Vector2.ClampMagnitude(move, 1f);
        }

        // ---------- ground ----------

        private void MoveGround()
        {
            Vector2 input = ReadMove();
            Vector3 desired = (transform.right * input.x + transform.forward * input.y) * walkSpeed;
            Vector3 current = new Vector3(_planarVelocity.x, 0f, _planarVelocity.z);
            current = Vector3.MoveTowards(current, desired, groundAcceleration * Time.deltaTime);
            _planarVelocity.x = current.x;
            _planarVelocity.z = current.z;

            if (_controller.isGrounded)
            {
                if (_verticalVelocity < 0f) _verticalVelocity = -1f;
                if (Keyboard.current.spaceKey.wasPressedThisFrame)
                    _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            _verticalVelocity += gravity * Time.deltaTime;
            _controller.Move((_planarVelocity + Vector3.up * _verticalVelocity) * Time.deltaTime);
        }

        // ---------- climb + mantle ----------

        private void MoveClimb(RaycastHit wall)
        {
            Vector2 input = ReadMove();
            Vector3 alongWall = Vector3.Cross(Vector3.up, wall.normal).normalized;
            Vector3 movement = alongWall * input.x + Vector3.up * input.y;

            _planarVelocity = Vector3.zero;
            _verticalVelocity = 0f;
            _isClimbing = true;
            _controller.Move(movement * (climbSpeed * Time.deltaTime));

            if (input.y > 0.1f && TryGetLedgeTarget(out Vector3 ledge))
                BeginMantle(ledge);
        }

        private bool TryGetClimbWall(out RaycastHit wall)
        {
            Vector3 origin = transform.position + Vector3.up * (_controller.height * 0.55f);
            return Physics.SphereCast(origin, 0.24f, transform.forward, out wall, wallReach,
                       Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
                   Mathf.Abs(Vector3.Dot(wall.normal, Vector3.up)) < 0.25f;
        }

        /// <summary>
        /// Finds a walkable surface just ahead and slightly above the player that a mantle can reach.
        /// Runs while the wall is still in front, so a low lip on top of the climb does not block it.
        /// </summary>
        private bool TryGetLedgeTarget(out Vector3 target)
        {
            target = Vector3.zero;

            Vector3 forward = transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f) return false;
            forward.Normalize();

            Vector3 probe = transform.position
                            + forward * (_controller.radius + 0.45f)
                            + Vector3.up * (_controller.height + 0.2f);

            if (!Physics.Raycast(probe, Vector3.down, out RaycastHit hit, _controller.height + 1.6f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                return false;

            if (Vector3.Dot(hit.normal, Vector3.up) < 0.6f) return false;

            float rise = hit.point.y - transform.position.y;
            if (rise < 0.15f || rise > mantleMaxRise) return false;

            // The standing space on the ledge must be free for this capsule.
            float half = _controller.height * 0.5f;
            Vector3 standCenter = new Vector3(probe.x, hit.point.y + half + 0.06f, probe.z);
            if (Physics.CheckCapsule(standCenter + Vector3.up * (half - _controller.radius),
                    standCenter - Vector3.up * (half - _controller.radius),
                    _controller.radius * 0.95f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                return false;

            target = new Vector3(probe.x, hit.point.y + 0.02f, probe.z);
            return true;
        }

        private void BeginMantle(Vector3 target)
        {
            if (_isMantling) return;
            _isMantling = true;
            _isClimbing = false;
            _isDashing = false;
            _mantleFrom = transform.position;
            _mantleTo = target;
            _mantleElapsed = 0f;
            _planarVelocity = Vector3.zero;
            _verticalVelocity = 0f;
        }

        private void UpdateMantle()
        {
            _mantleElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_mantleElapsed / Mathf.Max(0.05f, mantleDuration));

            // Rise first, travel second: a straight lerp cuts the lip and collides with it.
            float riseT = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.62f));
            float moveT = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.42f) / 0.58f));

            Vector3 desired = new Vector3(
                Mathf.Lerp(_mantleFrom.x, _mantleTo.x, moveT),
                Mathf.Lerp(_mantleFrom.y, _mantleTo.y, riseT),
                Mathf.Lerp(_mantleFrom.z, _mantleTo.z, moveT));

            _controller.Move(desired - transform.position);

            if (t >= 1f)
            {
                _isMantling = false;
                _verticalVelocity = -1f;
            }
        }

        // ---------- dash ----------

        private bool TryStartDash()
        {
            if (!Keyboard.current.fKey.wasPressedThisFrame) return false;
            return StartDash(ComputeDashDirection());
        }

        /// <summary>
        /// Starts a bounded dash along <paramref name="direction"/>. Public so the intent can be
        /// driven without a device (probes), and so any future ability can request one.
        /// </summary>
        public bool StartDash(Vector3 direction)
        {
            if (_dashCooldownLeft > 0f) return false;
            if (_isDashing) return false;

            bool grounded = _controller.isGrounded;
            if (!grounded && _airDashesLeft <= 0) return false;

            if (direction.sqrMagnitude < 0.0001f)
            {
                Transform fallback = view != null ? view : transform;
                direction = fallback.forward;
            }

            _dashDirection = direction.normalized;
            _isDashing = true;
            _isClimbing = false;
            _dashTimeLeft = dashDuration;
            _dashCooldownLeft = dashCooldown;
            _planarVelocity = Vector3.zero;
            _verticalVelocity = 0f;
            if (!grounded) _airDashesLeft--;
            DashesStarted++;
            return true;
        }

        private Vector3 ComputeDashDirection()
        {
            Vector2 input = ReadMove();
            Transform reference = view != null ? view : transform;

            Vector3 direction;
            if (input.sqrMagnitude > 0.01f)
                direction = reference.right * input.x + reference.forward * input.y;
            else
                direction = reference.forward;

            // Looking up and dashing propels the player upward; Space biases it further.
            if (Keyboard.current.spaceKey.isPressed) direction += Vector3.up * 0.6f;
            if (direction.sqrMagnitude < 0.0001f) direction = reference.forward;
            return direction.normalized;
        }

        private void UpdateDash()
        {
            if (!_isDashing) return;

            _controller.Move(_dashDirection * (dashSpeed * Time.deltaTime));
            _dashTimeLeft -= Time.deltaTime;

            if (_dashTimeLeft > 0f) return;

            _isDashing = false;
            _planarVelocity = new Vector3(_dashDirection.x, 0f, _dashDirection.z) * (dashSpeed * dashExitRetain);
            _verticalVelocity = _dashDirection.y * dashSpeed * dashExitRetain;
        }

        /// <summary>Used by respawn: clears stored momentum so the player does not fly off on respawn.</summary>
        public void ResetMotion()
        {
            _planarVelocity = Vector3.zero;
            _verticalVelocity = 0f;
            _isDashing = false;
            _isMantling = false;
            _isClimbing = false;
            _dashTimeLeft = 0f;
            _airDashesLeft = airDashCharges;
        }
    }
}
