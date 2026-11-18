using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using ActionAdventure.Traversal;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace ActionAdventure.Player
{
    /// <summary>
    /// Headless/play-mode verification for the movement layer, modelled on <c>PursuerProbe</c>: the same scene a
    /// player runs, the same motor and the same synthetic keyboard. Each check drives the input path (Space, Shift,
    /// W) rather than calling state methods, so what is measured is what a player does.
    ///
    /// Run it from the editor menu <b>Action Adventure → Run Movement Probe (Play Mode)</b>, or start a player build
    /// with <c>-movementProbe -probeOut &lt;path&gt;</c>. Results: JSON at the probeOut path (Logs/movement-probe.json
    /// by default); exit code 0 all pass, 1 any failure, 2 watchdog.
    ///
    /// The three reports it was written for (2026-11-18): a no-input dash sliding across the ground, a re-grab and a
    /// 180° camera spin when jumping on the ledge a mantle lands on, and a walk bob whose frequency ignored every
    /// setting.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class MovementProbe : MonoBehaviour
    {
        /// <summary>Set by the editor runner (through SessionState) for one play session.</summary>
        public const string SessionKey = "ActionAdventure.MovementProbeRequested";

        private struct CheckResult
        {
            public string Name;
            public bool Passed;
            public string Detail;
        }

        private readonly List<CheckResult> _checks = new List<CheckResult>();
        private readonly List<string> _metrics = new List<string>();

        private PlayerMotor _motor;
        private PlayerCameraRig _rig;
        private Camera _view;

        private Keyboard _keyboard;
        private Mouse _mouse;
        private Key[] _heldKeys = new Key[0];
        private bool _active;
        private bool _requested;
        private int _failures;

        private void Start()
        {
            if (!_requested && !HasArgument("-movementProbe"))
            {
                enabled = false;
                return;
            }

            _motor = FindFirst<PlayerMotor>();
            if (_motor == null)
            {
                Debug.LogError("[MovementProbe] no PlayerMotor in the scene — nothing to measure.");
                Finish(2);
                return;
            }

            _rig = _motor.GetComponent<PlayerCameraRig>();
            _view = Camera.main;
            if (_rig == null || _view == null)
            {
                Debug.LogError("[MovementProbe] the player has no rig or main camera — the probe cannot aim.");
                Finish(2);
                return;
            }

            // A headless player runs unthrottled and a CharacterController's move then falls below its own skin
            // width, so every number is read at 60 fps, the rate a player actually plays at.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;

            _active = true;
            StartCoroutine(Watchdog(150f));
            StartCoroutine(Run());
        }

        /// <summary>
        /// Held keys are not held across a player's frames (measured in the pursuer gate), so they are re-queued and
        /// flushed from a component ordered ahead of the motor — the motor then reads the same state a real keyboard
        /// would still be holding.
        /// </summary>
        private void Update()
        {
            if (!_active || _keyboard == null || _heldKeys.Length == 0) return;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(_heldKeys));
            InputSystem.Update();
        }

        private IEnumerator Run()
        {
            _keyboard = InputSystem.AddDevice<Keyboard>();
            _mouse = InputSystem.AddDevice<Mouse>();
            _keyboard.MakeCurrent();
            _mouse.MakeCurrent();

            yield return new WaitForSeconds(0.2f);

            yield return DashWithoutInput();
            yield return JumpOnTheMantleLanding();
            yield return ClimbStillStartsAtTheFace();
            yield return MantleYawGuard();
            yield return BobFrequency();

            WriteReport();
            Debug.Log("[MovementProbe] " + (_failures == 0 ? "PASS — 0 failed checks" : "FAIL — " + _failures + " failed checks"));
            Finish(_failures == 0 ? 0 : 1);
        }

        private IEnumerator Watchdog(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            Debug.LogError("[MovementProbe] watchdog fired after " + seconds + " s — partial report, failing the run");
            _failures = Mathf.Max(_failures, 1);
            WriteReport();
            Finish(2);
        }

        private static void Finish(int code)
        {
#if UNITY_EDITOR
            if (Application.isEditor)
            {
                UnityEditor.SessionState.SetBool(SessionKey, false);
                UnityEditor.EditorApplication.ExitPlaymode();
                return;
            }
#endif
            Application.Quit(code);
        }

        // ------------------------------------------------------------ 1. no-input dash

        /// <summary>
        /// Her 2026-11-18 report: a dash with no direction held kept sliding "for a long distance … like there's
        /// very little friction", where on the ground no input should mean standing still. A dash left 8.32 m/s of
        /// sprint behind and ground drag (3.5 m/s²) spent 1.2 s and ~7.5 m on it; the fix brakes a no-input sprint at
        /// the ground's own acceleration. The burst itself is not what is measured.
        /// </summary>
        private IEnumerator DashWithoutInput()
        {
            PlacePlayer(new Vector3(-18f, 0.05f, 29f), 90f);
            yield return new WaitForSeconds(0.4f);

            Vector3 from = _motor.transform.position;

            // Shift, with no WASD held: the dash goes along the camera's flattened forward (here +x).
            yield return TapKey(Key.LeftShift);

            float waited = 0f;
            while (!_motor.IsDashing && waited < 0.5f)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            Check("dash.started_on_shift_with_no_direction", _motor.IsDashing,
                "state=" + _motor.StateName + " after " + waited.ToString("0.000") + " s");
            if (!_motor.IsDashing)
            {
                yield return new WaitForSeconds(0.3f);
                yield break;
            }

            while (_motor.IsDashing) yield return null;

            Vector3 burstEnd = _motor.transform.position;
            float burstDistance = Vector3.Distance(from, burstEnd);
            bool wasSprint = _motor.Tier == LocomotionTier.Sprint;

            float slideTime = 0f;
            while (_motor.HorizontalSpeed > 0.05f && slideTime < 3f)
            {
                slideTime += Time.deltaTime;
                yield return null;
            }

            float slideDistance = Vector3.Distance(burstEnd, _motor.transform.position);
            float stopSpeed = _motor.HorizontalSpeed;

            Metric("dash_burst_m", burstDistance.ToString("0.000"));
            Metric("dash_no_input_slide_m", slideDistance.ToString("0.000"));
            Metric("dash_no_input_stop_s", slideTime.ToString("0.000"));
            Metric("dash_stop_speed", stopSpeed.ToString("0.000"));
            Metric("dash_tier_after_burst", wasSprint ? "Sprint" : _motor.Tier.ToString());

            Check("dash.left_the_burst_as_a_sprint", wasSprint, "tier after the burst=" + (wasSprint ? "Sprint" : _motor.Tier.ToString()));
            Check("dash.no_input_stops_on_the_ground", slideDistance < 2.0f,
                "coasted " + slideDistance.ToString("0.00") + " m after the burst ended (allowed < 2.00 m)");
            Check("dash.no_input_stop_is_quick", slideTime < 0.6f,
                "took " + slideTime.ToString("0.00") + " s to stop (allowed < 0.60 s)");
            Check("dash.no_input_falls_back_to_walk", _motor.Tier == LocomotionTier.Walk,
                "tier=" + _motor.Tier);
        }

        // ------------------------------------------------------------ 2. jump on the mantle landing

        /// <summary>
        /// Her 2026-11-18 report: standing on the ledge a mantle lands on, a Space press re-entered the climb and
        /// the mantle, and the mantle camera script spun the view 180° back toward the wall — while she was not
        /// looking at the wall at all. She is placed one step past the authored exit, facing away from the face
        /// (the direction the mantle leaves her), exactly that situation.
        /// </summary>
        private IEnumerator JumpOnTheMantleLanding()
        {
            MantlePoint point = FindClimbWallPoint();
            Check("climb.authored_point_found", point != null, point != null ? "point on '" + point.transform.parent.name + "'" : "no MantlePoint under a 'Climb Wall'");

            if (point == null)
            {
                yield break;
            }

            Vector3 exit = point.Exit.position;

            // Past the exit, still inside the authored grab band and reach: the pre-fix grab condition was met here.
            PlacePlayer(exit + Vector3.forward * 0.8f + Vector3.up * 0.06f, 0f);
            yield return new WaitForSeconds(0.4f);

            float yawBefore = _rig.Yaw;
            bool climbSeen = false, mantleSeen = false, airSeen = false;
            Action<MotorStateId, MotorStateId> record = delegate (MotorStateId fromState, MotorStateId toState)
            {
                if (toState == MotorStateId.Climb) climbSeen = true;
                if (toState == MotorStateId.Mantle) mantleSeen = true;
                if (toState == MotorStateId.Air) airSeen = true;
            };
            _motor.StateChanged += record;

            yield return TapKey(Key.Space);
            yield return new WaitForSeconds(0.7f);
            _motor.StateChanged -= record;

            float yawTurn = Mathf.Abs(Mathf.DeltaAngle(yawBefore, _rig.Yaw));

            Metric("mantle_exit_stand", (exit + Vector3.forward * 0.8f).ToString("0.00"));
            Metric("mantle_exit_yaw_before", yawBefore.ToString("0.0"));
            Metric("mantle_exit_yaw_after", _rig.Yaw.ToString("0.0"));
            Metric("mantle_exit_states", (climbSeen ? "Climb " : "") + (mantleSeen ? "Mantle " : "") + (airSeen ? "Air" : "none"));

            Check("climb.no_regrab_on_the_mantle_landing", !climbSeen && !mantleSeen,
                "Climb seen=" + climbSeen + ", Mantle seen=" + mantleSeen);
            Check("climb.space_jumps_instead", airSeen, "Air seen=" + airSeen + " (state now " + _motor.StateName + ")");
            Check("camera.no_mantle_spin_at_the_exit", yawTurn < 30f,
                "view turned " + yawTurn.ToString("0.0") + "° (allowed < 30°)");
        }

        /// <summary>
        /// The fix must not close the climb itself: from the authored approach step, facing the face, Space must
        /// still start a climb.
        /// </summary>
        private IEnumerator ClimbStillStartsAtTheFace()
        {
            PlacePlayer(new Vector3(-7f, 2.43f, 6.1f), 0f);
            yield return new WaitForSeconds(0.4f);

            bool climbSeen = false;
            Action<MotorStateId, MotorStateId> record = delegate (MotorStateId fromState, MotorStateId toState)
            {
                if (toState == MotorStateId.Climb) climbSeen = true;
            };
            _motor.StateChanged += record;
            yield return TapKey(Key.Space);
            yield return new WaitForSeconds(0.15f);
            _motor.StateChanged -= record;

            Check("climb.still_starts_at_the_authored_face", climbSeen,
                "Space from the approach step → " + (climbSeen ? "Climb" : "state=" + _motor.StateName));

            yield return new WaitForSeconds(0.1f);
            _motor.ResetMotion();
        }

        /// <summary>
        /// The yaw guard on the mantle script on its own path: she climbs facing the wall, deliberately looks back over
        /// her shoulder (climb yaw is free), and tops out. The script's job is to face the exit — but a committed half
        /// second may not turn her 180°, so the guard keeps the view she chose. Without it this reports a 180° turn.
        /// </summary>
        private IEnumerator MantleYawGuard()
        {
            PlacePlayer(new Vector3(-7f, 2.43f, 6.1f), 0f);
            yield return new WaitForSeconds(0.4f);

            yield return TapKey(Key.Space);

            float wait = 0f;
            while (!_motor.IsClimbing && wait < 0.5f)
            {
                wait += Time.deltaTime;
                yield return null;
            }

            bool climbing = _motor.IsClimbing;
            if (!climbing)
            {
                Check("camera.mantle_never_turns_past_90_degrees", false, "the climb never started (state=" + _motor.StateName + ")");
                yield break;
            }

            // Look back over her shoulder while still holding the wall.
            _rig.SetLookAngles(180f, 0f, _motor.Policy);
            yield return null;

            bool sawMantle = false;
            Action<MotorStateId, MotorStateId> record = delegate (MotorStateId fromState, MotorStateId toState)
            {
                if (toState == MotorStateId.Mantle) sawMantle = true;
            };
            _motor.StateChanged += record;

            PressKeys(Key.W);   // W is also the climb's vertical axis
            float climbTime = 0f;
            while (!sawMantle && climbTime < 3f)
            {
                climbTime += Time.deltaTime;
                yield return null;
            }
            ReleaseKeys();

            yield return new WaitForSeconds(0.6f);
            _motor.StateChanged -= record;

            float yawAfter = _rig.Yaw;
            float turned = Mathf.Abs(Mathf.DeltaAngle(180f, yawAfter));

            Metric("mantle_guard_climb_seconds", climbTime.ToString("0.000"));
            Metric("mantle_guard_yaw_after", yawAfter.ToString("0.0"));

            Check("camera.mantle_never_turns_past_90_degrees", sawMantle && turned < 30f,
                "mantled=" + sawMantle + ", view went 180° → " + yawAfter.ToString("0.0") + "° (allowed < 30° of turn)");

            _motor.ResetMotion();
        }

        // ------------------------------------------------------------ 3. walk-bob frequency

        /// <summary>
        /// Her 2026-11-18 report: no setting changed the bob's frequency, and the bob was too fast. The phase used
        /// to advance at <c>speed × 1.6</c> turns/s — 6.65 Hz at walk — and no frequency field existed. Measured on
        /// the camera itself (pivot height, which carries the bob) and on the published pose phase, at the shipped
        /// value and then at a second value written at runtime, so the knob is proven to drive it.
        /// </summary>
        private IEnumerator BobFrequency()
        {
            FeedbackProfile feedback = _motor.Feedback;
            FieldInfo field = typeof(FeedbackProfile).GetField("bobFrequency");
            Check("bob.frequency_setting_exists", field != null,
                field != null ? "FeedbackProfile.bobFrequency = " + field.GetValue(feedback) : "no bobFrequency field on FeedbackProfile — no setting can change the rate");

            PlacePlayer(new Vector3(-18f, 0.05f, 29f), 90f);
            yield return new WaitForSeconds(0.3f);

            float first = 0f, firstCamera = 0f;
            yield return MeasureBob(1.7f, "", value => first = value, value => firstCamera = value);

            Metric("bob_frequency_shipped_hz", first.ToString("0.000"));
            Metric("bob_camera_frequency_shipped_hz", firstCamera.ToString("0.000"));
            Check("bob.frequency_is_the_shipped_setting", field != null && Mathf.Abs(firstCamera - (float)field.GetValue(feedback)) < 0.30f,
                "camera oscillates at " + firstCamera.ToString("0.00") + " Hz (setting " + (field != null ? field.GetValue(feedback).ToString() : "none") + ")");
            Check("bob.frequency_is_not_the_old_speed_rate", firstCamera < 4f,
                "measured " + firstCamera.ToString("0.00") + " Hz; the old phase ran at speed × 1.6 ≈ 6.65 Hz");

            if (field != null)
            {
                object original = field.GetValue(feedback);
                field.SetValue(feedback, 3.2f);
                yield return new WaitForSeconds(0.5f);

                float second = 0f, secondCamera = 0f;
                yield return MeasureBob(1.7f, "_second", value => second = value, value => secondCamera = value);

                field.SetValue(feedback, original);

                Metric("bob_frequency_doubled_setting_hz", "3.200");
                Metric("bob_frequency_doubled_hz", second.ToString("0.000"));
                Metric("bob_camera_frequency_doubled_hz", secondCamera.ToString("0.000"));
                Check("bob.frequency_follows_a_second_setting", secondCamera > firstCamera * 1.5f && secondCamera < firstCamera * 2.5f,
                    "camera " + firstCamera.ToString("0.00") + " Hz → " + secondCamera.ToString("0.00") + " Hz when the setting went 1.6 → 3.2");
            }

            ReleaseKeys();
            yield return new WaitForSeconds(0.2f);
        }

        /// <summary>Walks forward on the flat for <paramref name="seconds"/> and reports the bob rate in Hz twice:
        /// from the camera's own vertical oscillation, and from the pose phase the body rig will read.</summary>
        private IEnumerator MeasureBob(float seconds, string suffix, Action<float> phaseHz, Action<float> cameraHz)
        {
            PressKeys(Key.W);
            yield return new WaitForSeconds(0.8f);   // let eye height and smoothing settle

            List<float> heights = new List<float>();
            float elapsed = 0f;
            float phaseTurns = 0f;
            float previousPhase = _motor.Pose.BobPhase;

            while (elapsed < seconds)
            {
                heights.Add(_view.transform.position.y - _motor.transform.position.y);

                float phase = _motor.Pose.BobPhase;
                float step = phase - previousPhase;
                if (step < -0.5f) step += 1f;        // the phase wrapped past 1
                else if (step > 0.5f) step -= 1f;
                phaseTurns += step;
                previousPhase = phase;

                elapsed += Time.deltaTime;
                yield return null;
            }

            // The constant eye height is not part of the oscillation, so the sign test is against the window mean.
            float sum = 0f, min = float.MaxValue, max = float.MinValue;
            for (int i = 0; i < heights.Count; i++)
            {
                sum += heights[i];
                min = Mathf.Min(min, heights[i]);
                max = Mathf.Max(max, heights[i]);
            }
            float mean = heights.Count > 0 ? sum / heights.Count : 0f;

            int crossings = 0;
            for (int i = 1; i < heights.Count; i++)
                if ((heights[i] > mean) != (heights[i - 1] > mean)) crossings++;

            Metric("bob_camera_amplitude_m" + suffix, (max - min).ToString("0.000"));
            Metric("bob_camera_samples" + suffix, heights.Count.ToString());

            phaseHz(phaseTurns / seconds);
            cameraHz(crossings / (2f * seconds));
        }

        // ------------------------------------------------------------ helpers

        private void PlacePlayer(Vector3 feet, float yawDegrees)
        {
            CharacterController controller = _motor.Controller;
            bool wasEnabled = controller != null && controller.enabled;
            if (controller != null) controller.enabled = false;

            _motor.transform.position = feet;
            if (controller != null) controller.enabled = wasEnabled;

            _motor.ResetMotion();
            Physics.SyncTransforms();

            _rig.SetLookAngles(yawDegrees, 0f, _motor.Policy);
        }

        private static MantlePoint FindClimbWallPoint()
        {
            IList<MantlePoint> points = MantlePoint.All;
            for (int i = 0; i < points.Count; i++)
            {
                MantlePoint point = points[i];
                if (point == null || point.transform.parent == null) continue;
                if (point.transform.parent.name == "Climb Wall") return point;
            }
            return null;
        }

        /// <summary>Queues a one-frame key press and leaves it for the next frame's input update, the way a real
        /// device press lands (a forced InputSystem.Update from a coroutine eats the "pressed this frame" edge).</summary>
        private IEnumerator TapKey(Key key)
        {
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(key));
            yield return null;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            yield return null;
        }

        private void PressKeys(params Key[] keys)
        {
            _heldKeys = keys;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys));
        }

        private void ReleaseKeys()
        {
            _heldKeys = new Key[0];
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
        }

        private static T FindFirst<T>() where T : UnityEngine.Object
        {
            return FindFirstObjectByType<T>(FindObjectsInactive.Exclude);
        }

        private void Check(string name, bool passed, string detail)
        {
            CheckResult check = new CheckResult { Name = name, Passed = passed, Detail = detail };
            _checks.Add(check);
            if (!passed) _failures++;
            Debug.Log("[MovementProbe] " + (passed ? "PASS " : "FAIL ") + name + " — " + detail);
        }

        private void Metric(string name, string value)
        {
            _metrics.Add("    \"" + name + "\": \"" + Escape(value) + "\"");
        }

        private void WriteReport()
        {
            StringBuilder json = new StringBuilder();
            json.Append("{\n");
            json.Append("  \"failed\": ").Append(_failures).Append(",\n");
            json.Append("  \"passed\": ").Append(_checks.Count - _failures).Append(",\n");
            json.Append("  \"metrics\": {\n");
            json.Append(string.Join(",\n", _metrics.ToArray()));
            json.Append("\n  },\n");
            json.Append("  \"checks\": [\n");
            for (int i = 0; i < _checks.Count; i++)
            {
                CheckResult check = _checks[i];
                json.Append("    {\"name\": \"").Append(Escape(check.Name))
                    .Append("\", \"passed\": ").Append(check.Passed ? "true" : "false")
                    .Append(", \"detail\": \"").Append(Escape(check.Detail)).Append("\"}");
                if (i < _checks.Count - 1) json.Append(",");
                json.Append("\n");
            }
            json.Append("  ]\n}\n");

            string path = ArgumentValue("-probeOut");
            if (string.IsNullOrEmpty(path))
            {
#if UNITY_EDITOR
                path = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "..", "Logs", "movement-probe.json"));
#else
                path = Application.persistentDataPath + "/movement-probe.json";
#endif
            }

            try
            {
                System.IO.File.WriteAllText(path, json.ToString());
                Debug.Log("[MovementProbe] report written to " + path);
            }
            catch (Exception exception)
            {
                Debug.LogError("[MovementProbe] could not write " + path + ": " + exception.Message);
                Debug.Log(json.ToString());
            }
        }

        private static string Escape(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Replace("\\", "\\\\").Replace("\"", "'").Replace("\n", " ");
        }

#if UNITY_EDITOR
        /// <summary>Runtime half of the menu runner: adds the probe without touching the open scene on disk.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void BootInEditor()
        {
            if (!UnityEditor.SessionState.GetBool(SessionKey, false)) return;
            UnityEditor.SessionState.SetBool(SessionKey, false);

            GameObject host = new GameObject("Movement Probe");
            host.AddComponent<MovementProbe>()._requested = true;
        }
#endif

        private static bool HasArgument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
                if (args[i] == name) return true;
            return false;
        }

        private static string ArgumentValue(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == name) return args[i + 1];
            return null;
        }
    }
}
