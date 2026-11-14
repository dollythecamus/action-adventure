using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>
    /// Sole owner of camera authority: yaw, pitch, per-state clamps, the mantle script, roll, shake offset and
    /// FOV. States publish a <see cref="CameraPolicy"/>; this class is the only thing that writes a rotation.
    /// </summary>
    public sealed class PlayerCameraRig : MonoBehaviour
    {
        [Header("Rig")]
        [Tooltip("Player root. Yaw is written here so movement basis and view direction always agree.")]
        [SerializeField] private Transform body;
        [Tooltip("Pivot holding the camera. Pitch, roll and eye height are written here.")]
        [SerializeField] private Transform pivot;
        [SerializeField] private Camera view;

        [Header("Configuration")]
        [SerializeField] private MovementProfile profile;
        [SerializeField] private FeedbackProfile feedback;

        private float _yaw;
        private float _pitch;
        private float _roll;
        private float _fov;
        private float _fovKick;
        private float _shakeAmplitude;
        private float _shakePhase;

        private bool _scriptPlaying;
        private float _scriptElapsed;
        private float _scriptDuration;
        private float _scriptFromYaw;
        private float _scriptToYaw;
        private float _scriptFromPitch;
        private float _scriptToPitch;
        private Vector2 _scriptDrift;

        public float Yaw { get { return _yaw; } }
        public float Pitch { get { return _pitch; } }
        public float Roll { get { return _roll; } }
        public float FieldOfView { get { return _fov; } }
        public bool ScriptPlaying { get { return _scriptPlaying; } }

        private void Awake()
        {
            if (body == null) body = transform;
            if (pivot == null)
            {
                if (view != null) pivot = view.transform;
                else pivot = transform;
            }

            _yaw = body.eulerAngles.y;
            float startingFov = feedback != null ? feedback.baseFov : 75f;
            if (view != null && view.fieldOfView > 0f) _fov = view.fieldOfView;
            else _fov = startingFov;

            ApplyTransforms(CameraPolicy.Free(82f, _fov, pivot.localPosition.y));
        }

        /// <summary>Builder wiring entry point (AddComponent never fills references).</summary>
        public void Configure(Transform bodyRoot, Transform cameraPivot, Camera camera, MovementProfile movementProfile, FeedbackProfile feedbackProfile)
        {
            body = bodyRoot;
            pivot = cameraPivot;
            view = camera;
            profile = movementProfile;
            feedback = feedbackProfile;
        }

        public void ApplyLook(Vector2 lookDelta, CameraPolicy policy, float dt)
        {
            if (dt <= 0f) return;
            float sensitivity = profile != null ? profile.lookSensitivity : 0.08f;
            bool locked = Cursor.lockState == CursorLockMode.Locked;

            if (_scriptPlaying)
            {
                TickMantleScript(lookDelta, sensitivity, dt);
            }
            else
            {
                if (locked)
                {
                    _yaw += lookDelta.x * sensitivity;
                    float pitch = _pitch - lookDelta.y * sensitivity;
                    _pitch = Mathf.Clamp(pitch, policy.PitchMin, policy.PitchMax);
                }

                if (policy.YawLimitDegrees > 0f && body != null)
                {
                    float anchor = Mathf.Atan2(policy.YawAnchor.x, policy.YawAnchor.z) * Mathf.Rad2Deg;
                    float offset = Mathf.DeltaAngle(anchor, _yaw);
                    _yaw = anchor + Mathf.Clamp(offset, -policy.YawLimitDegrees, policy.YawLimitDegrees);
                }
            }

            float rollTarget = _scriptPlaying ? 0f : policy.RollDegrees;
            _roll = Mathf.Lerp(_roll, rollTarget, 1f - Mathf.Exp(-dt * 6f));

            float blend = feedback != null ? Mathf.Max(0.02f, feedback.fovBlendTime) : 0.2f;
            float targetFov = policy.Fov + _fovKick;
            _fov = Mathf.Lerp(_fov, targetFov, 1f - Mathf.Exp(-dt / blend));
            _fovKick = Mathf.Lerp(_fovKick, 0f, 1f - Mathf.Exp(-dt * 4f));

            TickShake(dt);
            ApplyTransforms(policy);
        }

        private void ApplyTransforms(CameraPolicy policy)
        {
            if (body != null) body.rotation = Quaternion.Euler(0f, _yaw, 0f);
            if (pivot == null) return;

            float height = policy.EyeHeight;
            float jitterY = Mathf.Sin(_shakePhase) * _shakeAmplitude;
            float jitterX = Mathf.Cos(_shakePhase * 1.7f) * _shakeAmplitude * 0.6f;
            pivot.localPosition = new Vector3(jitterX, height + jitterY, 0f);
            pivot.localRotation = Quaternion.Euler(_pitch + jitterY * 18f, jitterX * 18f, _roll);

            if (view != null) view.fieldOfView = _fov;
        }

        private void TickShake(float dt)
        {
            if (_shakeAmplitude <= 0.0001f)
            {
                _shakeAmplitude = 0f;
                return;
            }

            float frequency = feedback != null ? feedback.shakeFrequency : 26f;
            float decay = feedback != null ? feedback.shakeDecay : 6f;
            _shakePhase += dt * frequency;
            _shakeAmplitude = Mathf.Max(0f, _shakeAmplitude - decay * _shakeAmplitude * dt - 0.002f);
        }

        public void Shake(float amplitude)
        {
            if (amplitude <= 0f) return;
            _shakeAmplitude = Mathf.Max(_shakeAmplitude, amplitude);
        }

        public void AddFovKick(float degrees)
        {
            _fovKick += degrees;
        }

        /// <summary>
        /// The mantle camera: a short script that turns her to face the authored exit and pitches ~8° down at the
        /// landing, with a clamped (±drift) budget of look authority left to her. Her words: "slight drift clamped
        /// while the short script plays".
        /// </summary>
        public void PlayMantleScript(Vector3 exitPosition, float duration)
        {
            _scriptPlaying = true;
            _scriptElapsed = 0f;
            _scriptDuration = Mathf.Max(0.1f, duration);
            _scriptFromYaw = _yaw;
            _scriptFromPitch = _pitch;
            _scriptDrift = Vector2.zero;

            Vector3 origin = body != null ? body.position : transform.position;
            Vector3 direction = exitPosition - origin;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f)
            {
                float fallback = body != null ? body.eulerAngles.y : _yaw;
                _scriptToYaw = fallback;
            }
            else
            {
                _scriptToYaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            }

            _scriptToPitch = profile != null ? profile.mantleEndPitch : 8f;
        }

        public void EndMantleScript()
        {
            _scriptPlaying = false;
        }

        private void TickMantleScript(Vector2 lookDelta, float sensitivity, float dt)
        {
            _scriptElapsed += dt;
            float t = Mathf.Clamp01(_scriptElapsed / _scriptDuration);
            float eased = Mathf.SmoothStep(0f, 1f, t);
            float drift = profile != null ? profile.mantleDriftDegrees : 8f;

            if (Cursor.lockState == CursorLockMode.Locked)
            {
                _scriptDrift.x = Mathf.Clamp(_scriptDrift.x + lookDelta.x * sensitivity, -drift, drift);
                _scriptDrift.y = Mathf.Clamp(_scriptDrift.y - lookDelta.y * sensitivity, -drift, drift);
            }

            _yaw = Mathf.LerpAngle(_scriptFromYaw, _scriptToYaw, eased) + _scriptDrift.x;
            _pitch = Mathf.Clamp(Mathf.Lerp(_scriptFromPitch, _scriptToPitch, eased) + _scriptDrift.y, -85f, 85f);

            if (t >= 1f) EndMantleScript();
        }
    }
}
