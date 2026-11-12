using UnityEngine;
using UnityEngine.InputSystem;

namespace ActionAdventure.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class SandboxMovementController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform view;
        [Header("Prototype feel: precise/readable")]
        [SerializeField] private float walkSpeed = 5f;
        [SerializeField] private float groundAcceleration = 24f;
        [SerializeField] private float jumpHeight = 1.4f;
        [SerializeField] private float gravity = -22f;
        [SerializeField] private float lookSensitivity = 0.08f;
        [Header("Climb experiment")]
        [SerializeField] private float climbSpeed = 3.2f;
        [SerializeField] private float wallReach = 1.05f;
        [Header("Flight experiment")]
        [SerializeField] private float flightSpeed = 6f;
        [SerializeField] private float flightAcceleration = 18f;

        private CharacterController _controller;
        private Vector3 _planarVelocity;
        private float _verticalVelocity;
        private float _pitch;
        private bool _flightEnabled;

        public bool IsGrounded => _controller != null && _controller.isGrounded;
        public bool FlightEnabled => _flightEnabled;
        public float HorizontalSpeed => new Vector3(_planarVelocity.x, 0f, _planarVelocity.z).magnitude;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (view == null && Camera.main != null) view = Camera.main.transform;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            if (Keyboard.current == null || Mouse.current == null) return;
            ReadLook();
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                bool unlock = Cursor.lockState == CursorLockMode.Locked;
                Cursor.lockState = unlock ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = unlock;
            }
            if (Keyboard.current.fKey.wasPressedThisFrame) _flightEnabled = !_flightEnabled;
            if (_flightEnabled) MoveFlight();
            else if (Keyboard.current.eKey.isPressed && TryGetClimbWall(out RaycastHit wall)) MoveClimb(wall);
            else MoveGround();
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

        private void MoveClimb(RaycastHit wall)
        {
            Vector2 input = ReadMove();
            Vector3 alongWall = Vector3.Cross(Vector3.up, wall.normal).normalized;
            Vector3 movement = alongWall * input.x + Vector3.up * input.y;
            _planarVelocity = Vector3.zero;
            _verticalVelocity = 0f;
            _controller.Move(movement * (climbSpeed * Time.deltaTime));
        }

        private bool TryGetClimbWall(out RaycastHit wall)
        {
            Vector3 origin = transform.position + Vector3.up * (_controller.height * 0.55f);
            return Physics.SphereCast(origin, 0.24f, transform.forward, out wall, wallReach,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
                Mathf.Abs(Vector3.Dot(wall.normal, Vector3.up)) < 0.25f;
        }

        private void MoveFlight()
        {
            Vector2 input = ReadMove();
            float vertical = 0f;
            if (Keyboard.current.spaceKey.isPressed) vertical += 1f;
            if (Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.cKey.isPressed) vertical -= 1f;
            Vector3 desired = (transform.right * input.x + transform.forward * input.y + Vector3.up * vertical).normalized * flightSpeed;
            _planarVelocity = Vector3.MoveTowards(_planarVelocity, desired, flightAcceleration * Time.deltaTime);
            _verticalVelocity = 0f;
            _controller.Move(_planarVelocity * Time.deltaTime);
        }
    }
}
