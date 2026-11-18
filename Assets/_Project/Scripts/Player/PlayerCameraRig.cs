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

        /// <summary>Blended eye height — the policy's value is a target, never a snap.</summary>
        private float _eyeHeight;

        /// <summary>Walk bob offset this frame, in metres (vertical and lateral).</summary>
        private float _bobY;
        private float _bobX;

        /// <summary>Low-passed mouse delta — her request for a smoothed camera look (2026-11-17).</summary>
        private Vector2 _smoothedLook;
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
            _eyeHeight = pivot != null ? pivot.localPosition.y : 1.62f;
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

        public void ApplyLook(Vector2 lookDelta, CameraPolicy policy, BodyPose pose, float dt)
        {
            if (dt <= 0f) return;
            float sensitivity = profile != null ? profile.lookSensitivity : 0.08f;
            bool locked = Cursor.lockState == CursorLockMode.Locked;

            Vector2 delta = SmoothLook(lookDelta, dt);

            if (_scriptPlaying)
            {
                TickMantleScript(delta, sensitivity, dt);
            }
            else
            {
                if (locked)
                {
                    _yaw += delta.x * sensitivity;
                    float pitch = _pitch - delta.y * sensitivity;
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

            // Eye height blends toward the policy rather than snapping: crouch, prone, air-to-ground and the
            // climb-to-stand handover all use this one path (her note: the sudden height change felt bad).
            float stanceBlend = profile != null ? Mathf.Max(0.02f, profile.stanceBlendTime) : 0.18f;
            _eyeHeight = Mathf.Lerp(_eyeHeight, policy.EyeHeight, 1f - Mathf.Exp(-dt / stanceBlend));

            TickBob(pose, dt);
            TickShake(dt);
            ApplyTransforms(policy);
        }

        /// <summary>
        /// A low-pass on the mouse delta. A time constant rather than a hard filter, so a fast flick still lands — it just
        /// arrives over ~50 ms instead of one frame (her request: "smoothing of the camera look generally").
        /// </summary>
        private Vector2 SmoothLook(Vector2 lookDelta, float dt)
        {
            float smoothing = profile != null ? profile.lookSmoothing : 0f;
            if (smoothing <= 0.0001f)
            {
                _smoothedLook = lookDelta;
                return lookDelta;
            }

            float k = 1f - Mathf.Exp(-dt / smoothing);
            _smoothedLook.x = Mathf.Lerp(_smoothedLook.x, lookDelta.x, k);
            _smoothedLook.y = Mathf.Lerp(_smoothedLook.y, lookDelta.y, k);
            return _smoothedLook;
        }

        /// <summary>
        /// A subtle head bob while walking, driven by the pose's own stride phase so it can never disagree with the legs.
        /// Three things her 2026-11-17 pass asked for: the depth is **sub-linear** in speed (a sprint is only a little
        /// deeper than a walk, never a linear scaling), the offset is **smoothed** so it eases in and out, and there is a
        /// **lateral** component on the same cycle. Suppressed in crouch, prone, air, climb, mantle, slide and while the
        /// mantle script runs.
        /// </summary>
        private void TickBob(BodyPose pose, float dt)
        {
            bool walking = !_scriptPlaying
                           && pose.State == MotorStateId.Locomotion
                           && (pose.Tier == LocomotionTier.Walk || pose.Tier == LocomotionTier.Sprint);

            float targetY = 0f;
            float targetX = 0f;

            if (walking && feedback != null && pose.Speed > 0.2f)
            {
                float reference = Mathf.Max(0.5f, feedback.bobReferenceSpeed);
                float exponent = Mathf.Clamp(feedback.bobSpeedExponent, 0.05f, 1f);
                float scale = Mathf.Pow(Mathf.Clamp01(pose.Speed / reference), exponent);
                float amplitude = feedback.bobAmplitude * scale;

                float phase = pose.BobPhase * Mathf.PI * 2f;
                targetY = Mathf.Sin(phase) * amplitude;
                targetX = Mathf.Cos(phase) * amplitude * feedback.bobLateral;
            }

            float smoothing = feedback != null ? Mathf.Max(0.01f, feedback.bobSmoothing) : 0.09f;
            float k = 1f - Mathf.Exp(-dt / smoothing);
            _bobY = Mathf.Lerp(_bobY, targetY, k);
            _bobX = Mathf.Lerp(_bobX, targetX, k);
        }

        /// <summary>
        /// Probe/scripting seam: writes the look angles without a device. Devices keep going through
        /// <see cref="ApplyLook"/>; this exists so a headless probe can aim the camera at a body.
        /// </summary>
        public void SetLookAngles(float yawDegrees, float pitchDegrees, CameraPolicy policy)
        {
            _yaw = yawDegrees;
            _pitch = Mathf.Clamp(pitchDegrees, policy.PitchMin, policy.PitchMax);
            ApplyTransforms(policy);
        }

        private void ApplyTransforms(CameraPolicy policy)
        {
            if (body != null) body.rotation = Quaternion.Euler(0f, _yaw, 0f);
            if (pivot == null) return;

            float height = _eyeHeight;
            float jitterY = Mathf.Sin(_shakePhase) * _shakeAmplitude;
            float jitterX = Mathf.Cos(_shakePhase * 1.7f) * _shakeAmplitude * 0.6f;
            pivot.localPosition = new Vector3(jitterX + _bobX, height + jitterY + _bobY, 0f);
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

            // A committed half-second mantle cannot turn her more than a quarter turn without becoming the
            // disorientation the script exists to prevent: if the exit lies more behind her than beside her — she
            // looked over her shoulder on the wall, or a grab from past the lip — keep the yaw she is already holding.
            if (Mathf.Abs(Mathf.DeltaAngle(_yaw, _scriptToYaw)) > 90f) _scriptToYaw = _yaw;

            // The script's job is to turn her toward where she lands. Climbing means she is already looking at the wall,
            // so the yaw target is normally where she is — and the only motion left was a large pitch swing around the
            // camera's tilt axis, which she reported twice ("rotates the camera at the axis that tilts the camera"). So
            // pitch only moves toward the end pitch by at most mantlePitchBudget degrees, never all the way to it.
            float budget = profile != null ? Mathf.Abs(profile.mantlePitchBudget) : 10f;
            float endPitch = profile != null ? profile.mantleEndPitch : 8f;
            _scriptToPitch = Mathf.Clamp(endPitch, _pitch - budget, _pitch + budget);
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
