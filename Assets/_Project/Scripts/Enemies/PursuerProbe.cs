using System.Collections;
using System.Collections.Generic;
using System.Text;
using ActionAdventure.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace ActionAdventure.Enemies
{
    /// <summary>
    /// Headless verification for the pursuer (one run, real player loop). The build is the normal arena player: this
    /// component disables itself unless the process is started with <c>-pursuerProbe</c>, so the same binary is the
    /// thing a player runs and the thing the gate measures.
    ///
    /// Path used by every check: movement and dodge input go through a synthetic Keyboard (the motor reads devices),
    /// attacks through a synthetic Mouse (PlayerCombat reads the button). Only aim is written directly — a headless
    /// process has no cursor to lock, so the rig exposes a look seam for it.
    ///
    /// Results: <c>-probeOut &lt;path&gt;</c> (JSON), exit code 0 on pass, 1 on any failed check, 2 on the watchdog.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class PursuerProbe : MonoBehaviour
    {
        [SerializeField] private PursuerBody body;
        [SerializeField] private PursuerBrain brain;
        [SerializeField] private MeleeSlashAttack attack;
        [SerializeField] private PlayerCombat player;
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private PlayerCameraRig rig;
        [SerializeField] private Camera view;

        private readonly List<CheckResult> _checks = new List<CheckResult>();
        private readonly List<string> _metrics = new List<string>();
        private readonly List<string> _surfacesVisited = new List<string>();

        /// <summary>Set by the editor menu so the gate can run inside the open editor, not only in a player build.</summary>
        public static bool RequestedOverride;

        private Keyboard _keyboard;
        private Mouse _mouse;
        private Key[] _heldKeys = new Key[0];
        private bool _active;
        private int _failures;

        private struct CheckResult
        {
            public string Name;
            public bool Passed;
            public string Detail;
        }

        private void Start()
        {
            if (!RequestedOverride && !HasArgument("-pursuerProbe"))
            {
                enabled = false;
                return;
            }

            // A headless player runs unthrottled (measured: dt ≈ 2e-5, ~50 000 fps), and at that step a
            // CharacterController's move is smaller than its own skin width: it reports zero velocity and the
            // player never moves. 60 fps is the rate every number below is read at.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;

            _active = true;
            StartCoroutine(Watchdog(170f));
            StartCoroutine(Run());
        }

        /// <summary>
        /// A queued state event is not held across a headless player's frames (measured: a 0.5 s W press moved her
        /// 0.03 m at 0.18 m/s), so held keys are re-queued and flushed here — this component is ordered ahead of the
        /// motor, so the motor reads the same state a real keyboard would still be holding.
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

            // The stance is measured before the encounter starts: a body already chasing cannot be standing still.
            brain.enabled = false;
            yield return new WaitForSeconds(1.2f);

            RecordSurface();

            yield return StanceChecks();
            yield return InputSanityCheck();

            brain.enabled = true;
            yield return GaitChecks();
            yield return TelegraphAndDodgeChecks();
            yield return HitChecks();
            yield return FleeChecks();
            yield return KillChecks();

            WriteReport();
            Debug.Log("[PursuerProbe] " + (_failures == 0 ? "PASS — 0 failed checks" : "FAIL — " + _failures + " failed checks"));
            Finish(_failures == 0 ? 0 : 1);
        }

        /// <summary>Last resort: write whatever has been measured and fail loudly rather than hang the gate.</summary>
        private IEnumerator Watchdog(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            Debug.LogError("[PursuerProbe] watchdog fired after " + seconds + " s — partial report, failing the run");
            _failures = Mathf.Max(_failures, 1);
            WriteReport();
            Finish(2);
        }

        /// <summary>Ends the run the same way in a player build and in the open editor.</summary>
        private static void Finish(int code)
        {
#if UNITY_EDITOR
            if (Application.isEditor)
            {
                RequestedOverride = false;
                UnityEditor.EditorApplication.ExitPlaymode();
                return;
            }
#endif
            Application.Quit(code);
        }

        // ------------------------------------------------------------ stance

        private IEnumerator StanceChecks()
        {
            yield return new WaitForSeconds(0.4f);

            int planted = body.PlantedCount;
            bool feet = body.FeetOnSurface(0.08f);

            Metric("stand_height_m", body.StandingHeight.ToString("0.000"));
            Metric("stand_core_height_m", body.Height.ToString("0.000"));
            Metric("surfaces", string.Join(",", _surfacesVisited.ToArray()));

            Check("stance.five_feet_planted", planted == 5, "planted=" + planted);
            Check("stance.feet_on_surface", feet, "every foot within 0.08 m of '" + SurfaceLabel() + "'");
            Check("stance.standing_height_is_one_metre", Mathf.Abs(body.StandingHeight - 0.97f) < 0.12f,
                "shell top at " + body.StandingHeight.ToString("0.00") + " m (DESIGN: 1 m standing)");
            Check("tuning.reads_the_profile_asset", body.Profile != null && attack.DamageAmount == body.Profile.damage,
                "profile '" + (body.Profile != null ? body.Profile.name : "none") + "', damage " + attack.DamageAmount.ToString("0"));
        }

        /// <summary>
        /// Proves the probe's own input seam before any gate leans on it: a synthetic W has to move her through the
        /// same motor a player's keyboard does. If this fails, nothing measured below means anything.
        /// </summary>
        private IEnumerator InputSanityCheck()
        {
            PlacePlayer(new Vector3(0f, 0.05f, -5.5f));
            yield return new WaitForSeconds(0.4f);

            Vector3 from = player.transform.position;
            PressKeys(Key.W);

            float until = Time.time + 0.5f;
            float peak = 0f;
            while (Time.time < until)
            {
                peak = Mathf.Max(peak, motor.HorizontalSpeed);
                yield return null;
            }

            ReleaseKeys();
            yield return new WaitForSeconds(0.1f);

            float moved = Vector3.Distance(from, player.transform.position);
            Metric("input_walk_m", moved.ToString("0.000"));
            Metric("input_walk_peak_speed", peak.ToString("0.000"));
            Check("input.synthetic_keyboard_drives_the_motor", moved > 0.6f,
                "player moved " + moved.ToString("0.00") + " m on a synthetic W (peak " + peak.ToString("0.00") + " m/s)");
        }

        // ------------------------------------------------------------ gait

        private IEnumerator GaitChecks()
        {
            int stepsBefore = body.StepCount;
            Vector3 start = body.CoreCenter;
            int minPlanted = 5;
            int maxSimultaneous = 0;
            float minHeight = float.MaxValue;
            float sumHeight = 0f;
            int heightSamples = 0;
            float elapsed = 0f;

            PressKeys(Key.S);

            while (elapsed < 1.6f)
            {
                elapsed += Time.deltaTime;
                minPlanted = Mathf.Min(minPlanted, body.PlantedCount);
                maxSimultaneous = Mathf.Max(maxSimultaneous, body.MaxSimultaneousSteps);
                minHeight = Mathf.Min(minHeight, body.StandingHeight);
                sumHeight += body.StandingHeight;
                heightSamples++;
                RecordSurface();
                yield return null;
            }

            ReleaseKeys();
            yield return new WaitForSeconds(0.3f);

            int stepped = body.StepCount - stepsBefore;
            float travelled = Vector3.Distance(start, body.CoreCenter);

            Metric("gait_steps", stepped.ToString());
            Metric("gait_travelled_m", travelled.ToString("0.000"));
            Metric("gait_min_planted", minPlanted.ToString());
            Metric("gait_max_simultaneous_steps", maxSimultaneous.ToString());
            Metric("gait_surface_after", SurfaceLabel());
            Metric("gait_min_height_m", minHeight.ToString("0.000"));
            Metric("gait_mean_height_m", (heightSamples > 0 ? sumHeight / heightSamples : 0f).ToString("0.000"));

            Check("gait.steps_taken", stepped >= 4, "steps=" + stepped + " in 1.6 s of chase");
            Check("gait.four_feet_stay_planted", minPlanted >= 4, "minimum planted feet=" + minPlanted + " of 5");
            Check("gait.one_leg_at_a_time", maxSimultaneous <= 1, "max simultaneous steps=" + maxSimultaneous);
            Check("gait.body_follows_its_feet", travelled > 0.8f, "core travelled " + travelled.ToString("0.00") + " m");
            Check("gait.stands_while_walking", minHeight > 0.90f,
                "lowest shell top while walking " + minHeight.ToString("0.00") + " m (stand " + body.Profile.standHeight.ToString("0.00") + " core)");
        }

        // ------------------------------------------------------------ telegraph + dodge

        private IEnumerator TelegraphAndDodgeChecks()
        {
            attack.Abort();
            int swingsBefore = attack.Swings;
            PlacePlayerInFront(1.6f);
            yield return new WaitForSeconds(0.3f);

            // Catch a wind-up from its first frames: one already in flight would report its tail as the window.
            float wait = 0f;
            while (wait < 6f && !(attack.CurrentPhase == MeleeSlashAttack.Phase.WindUp && attack.PhaseProgress < 0.2f))
            {
                wait += Time.deltaTime;
                yield return null;
            }

            bool reachedWindUp = attack.CurrentPhase == MeleeSlashAttack.Phase.WindUp;
            Check("telegraph.committed_to_a_wind_up", reachedWindUp, "state=" + brain.StateName + " phase=" + attack.CurrentPhase);

            // The dodge starts with the wind-up, not after it: the window *is* the wind-up, so she has to be moving
            // through it. D is the same input a player holds.
            float windUpStart = Time.time;
            Vector3 dodgeFrom = player.transform.position;
            float maxRaise = 0f;
            float maxHeight = 0f;
            int maxAlert = 0;

            // She starts moving with the wind-up and lets go before it ends: far enough to be outside the frozen arc
            // at the swing, close enough that the pursuer does not drop the attack as a disengage. The swing still
            // happens — that is what makes "spent on nothing" a real observation instead of an empty one.
            PressKeys(Key.D);

            while (attack.CurrentPhase == MeleeSlashAttack.Phase.WindUp && Time.time - windUpStart < 3f)
            {
                maxRaise = Mathf.Max(maxRaise, body.Raise);
                maxHeight = Mathf.Max(maxHeight, body.StandingHeight);
                maxAlert = Mathf.Max(maxAlert, body.AlertLevel);
                if (Time.time - windUpStart > 0.55f) ReleaseKeys();
                yield return null;
            }

            float windUpSeconds = Time.time - windUpStart;
            float healthBefore = player.Health;

            Metric("windup_seconds", windUpSeconds.ToString("0.000"));
            Metric("windup_max_raise", maxRaise.ToString("0.000"));
            Metric("windup_max_height_m", maxHeight.ToString("0.000"));
            Metric("windup_alert_level", maxAlert.ToString());

            Check("telegraph.wind_up_is_generous", windUpSeconds > 0.8f && windUpSeconds < 1.35f,
                "wind-up lasted " + windUpSeconds.ToString("0.00") + " s (starts generous, DESIGN §5.1)");
            Check("telegraph.body_rears", maxRaise > 0.5f, "raise peaked at " + maxRaise.ToString("0.00") + " of 1");
            Check("telegraph.core_light_commits", maxAlert >= 2, "alert level=" + maxAlert);

            float swingWindow = 0f;
            bool sawSwing = false;
            bool sawRecover = false;
            while (attack.CurrentPhase != MeleeSlashAttack.Phase.Idle && swingWindow < 4f)
            {
                if (attack.CurrentPhase == MeleeSlashAttack.Phase.Swing) sawSwing = true;
                if (attack.CurrentPhase == MeleeSlashAttack.Phase.Recover) sawRecover = true;
                swingWindow += Time.deltaTime;
                yield return null;
            }

            ReleaseKeys();
            yield return new WaitForSeconds(0.2f);

            float dodgeDistance = Vector3.Distance(dodgeFrom, player.transform.position);
            float healthAfter = player.Health;

            Metric("dodge_player_moved_m", dodgeDistance.ToString("0.000"));
            Metric("dodge_swing_window_s", swingWindow.ToString("0.000"));
            Metric("dodge_health_before", healthBefore.ToString("0.0"));
            Metric("dodge_health_after", healthAfter.ToString("0.0"));
            Metric("dodge_last_swing_hit", attack.LastSwingHit.ToString());

            Check("dodge.arc_was_swung", attack.Swings > swingsBefore && sawSwing,
                "swings " + swingsBefore + " → " + attack.Swings + ", swing phase seen=" + sawSwing);
            Check("dodge.movement_during_wind_up_evades", Mathf.Abs(healthAfter - healthBefore) < 0.01f,
                "health " + healthBefore.ToString("0") + " → " + healthAfter.ToString("0") + " while moving " +
                dodgeDistance.ToString("0.00") + " m through the wind-up");
            Check("dodge.swing_is_spent", !attack.LastSwingHit && sawRecover,
                "lastSwingHit=" + attack.LastSwingHit + ", recover seen=" + sawRecover + " (swings=" + attack.Swings + ")");
        }

        // ------------------------------------------------------------ a landed strike

        private IEnumerator HitChecks()
        {
            yield return new WaitForSeconds(1.2f);
            PlacePlayerInFront(1.6f);
            yield return new WaitForSeconds(1.5f);

            float healthBefore = player.Health;
            float wait = 0f;

            while (wait < 6f && Mathf.Abs(player.Health - healthBefore) < 0.01f)
            {
                wait += Time.deltaTime;
                yield return null;
            }

            float healthAfter = player.Health;
            float damageTaken = healthBefore - healthAfter;

            Metric("hit_damage", damageTaken.ToString("0.0"));
            Metric("strike_damage_setting", attack.DamageAmount.ToString("0.0"));
            Metric("hit_wait_seconds", wait.ToString("0.000"));

            Check("strike.standing_still_gets_hit", damageTaken > 0.01f,
                "health " + healthBefore.ToString("0") + " → " + healthAfter.ToString("0"));
            Check("strike.damage_matches_the_strategy", Mathf.Abs(damageTaken - attack.DamageAmount) < 0.01f,
                "took " + damageTaken.ToString("0") + ", strategy damage " + attack.DamageAmount.ToString("0"));
        }

        // ------------------------------------------------------------ vertical flee

        private IEnumerator FleeChecks()
        {
            int shots = 0;
            while (shots < 8 && body.IsAlive && body.HealthFraction > 0.4f)
            {
                shots++;
                AimAt(body.CoreCenter);
                yield return new WaitForSeconds(0.08f);
                yield return Click();
                yield return new WaitForSeconds(0.12f);
            }

            Metric("flee_health_fraction", body.HealthFraction.ToString("0.000"));
            Metric("flee_shots", shots.ToString());

            float wait = 0f;
            while (wait < 3f && brain.State != EnemyBrain.BrainState.Flee)
            {
                wait += Time.deltaTime;
                yield return null;
            }

            Check("flee.enters_flee_when_badly_damaged", brain.State == EnemyBrain.BrainState.Flee,
                "health " + (body.HealthFraction * 100f).ToString("0") + "% → state=" + brain.StateName);

            string beforeLabel = SurfaceLabel();

            wait = 0f;
            while (wait < 8f && (body.CurrentSurface == null || body.CurrentSurface.IsFloorLike || body.IsTransitioning))
            {
                wait += Time.deltaTime;
                RecordSurface();
                yield return null;
            }

            bool leftTheFloor = body.CurrentSurface != null && !body.CurrentSurface.IsFloorLike;
            bool overhead = body.SurfaceUp.y < -0.6f;

            Metric("flee_surface", SurfaceLabel());
            Metric("flee_surface_up_y", body.SurfaceUp.y.ToString("0.000"));
            Metric("flee_transition_seconds", wait.ToString("0.000"));
            Metric("flee_from_surface", beforeLabel);

            Check("flee.goes_where_she_cannot_follow", leftTheFloor && overhead,
                "'" + beforeLabel + "' → '" + SurfaceLabel() + "' (up.y=" + body.SurfaceUp.y.ToString("0.00") + ")");

            // Disengage: she leaves the exchange, so the body comes back down (leaving is a legitimate end, D44).
            PlacePlayer(new Vector3(6.2f, 0.05f, -6.2f));
            wait = 0f;
            while (wait < 12f && (body.CurrentSurface == null || !body.CurrentSurface.IsFloorLike || body.IsTransitioning))
            {
                wait += Time.deltaTime;
                RecordSurface();
                yield return null;
            }

            bool returnedToFloor = body.CurrentSurface != null && body.CurrentSurface.IsFloorLike;
            Metric("return_surface", SurfaceLabel());
            Metric("return_seconds", wait.ToString("0.000"));
            Check("flee.returns_when_she_disengages", returnedToFloor,
                "now on '" + SurfaceLabel() + "', state=" + brain.StateName + " after " + wait.ToString("0.0") + " s");
        }

        // ------------------------------------------------------------ death

        private IEnumerator KillChecks()
        {
            int shots = 0;
            while (shots < 10 && body.IsAlive)
            {
                shots++;
                AimAt(body.CoreCenter);
                yield return new WaitForSeconds(0.08f);
                yield return Click();
                yield return new WaitForSeconds(0.12f);
            }

            Metric("kill_shots", shots.ToString());
            Check("death.player_attack_kills_it", !body.IsAlive, "alive=" + body.IsAlive + " after " + shots + " spikes");

            yield return new WaitForSeconds(1.6f);

            float collapsed = body.StandingHeight;
            Metric("death_height_m", collapsed.ToString("0.000"));
            Check("death.collapses_on_the_surface", collapsed < 0.6f, "shell top at " + collapsed.ToString("0.00") + " m");
        }

        // ------------------------------------------------------------ helpers

        private void PlacePlayerInFront(float distance)
        {
            Vector3 forward = Vector3.ProjectOnPlane(body.CoreRotation * Vector3.forward, body.SurfaceUp);
            if (forward.sqrMagnitude < 0.01f) forward = body.CurrentSurface != null ? body.CurrentSurface.TangentA : Vector3.forward;
            forward = forward.normalized;

            Vector3 onSurface = body.CoreCenter - body.SurfaceUp * body.Height;
            PlacePlayer(onSurface + forward * distance + body.SurfaceUp * 0.05f);

            // Face the body: the strafe that dodges has to be perpendicular to the line she is watched along.
            AimAt(body.CoreCenter + body.SurfaceUp * 0.2f);
        }

        private void PlacePlayer(Vector3 position)
        {
            CharacterController controller = motor.Controller;
            bool wasEnabled = controller != null && controller.enabled;
            if (controller != null) controller.enabled = false;
            player.transform.position = position;
            if (controller != null) controller.enabled = wasEnabled;
            motor.ResetMotion();
        }

        private void AimAt(Vector3 worldPoint)
        {
            if (view == null || motor == null || rig == null) return;
            Vector3 eye = view.transform.position;
            Vector3 direction = (worldPoint - eye).normalized;
            float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            float pitch = -Mathf.Asin(Mathf.Clamp(direction.y, -1f, 1f)) * Mathf.Rad2Deg;
            rig.SetLookAngles(yaw, pitch, motor.Policy);
        }

        private IEnumerator Click()
        {
            // The press has to land on a frame PlayerCombat's own Update sees: a forced input update from a
            // coroutine eats the "pressed this frame" edge, so the press is queued and left for the next frame.
            InputSystem.QueueStateEvent(_mouse, new MouseState().WithButton(MouseButton.Left));
            yield return null;
            InputSystem.QueueStateEvent(_mouse, new MouseState().WithButton(MouseButton.Left));
            yield return null;
            InputSystem.QueueStateEvent(_mouse, new MouseState());
            yield return null;
            yield return new WaitForSeconds(0.05f);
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

        private void RecordSurface()
        {
            if (body == null || body.CurrentSurface == null) return;
            string label = body.CurrentSurface.Label;
            if (!_surfacesVisited.Contains(label)) _surfacesVisited.Add(label);
        }

        private string SurfaceLabel()
        {
            return body != null && body.CurrentSurface != null ? body.CurrentSurface.Label : "none";
        }

        private void Check(string name, bool passed, string detail)
        {
            CheckResult check = new CheckResult { Name = name, Passed = passed, Detail = detail };
            _checks.Add(check);
            if (!passed) _failures++;
            Debug.Log("[PursuerProbe] " + (passed ? "PASS " : "FAIL ") + name + " — " + detail);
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
                path = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "..", "Logs", "pursuer-probe.json"));
#else
                path = Application.persistentDataPath + "/pursuer-probe.json";
#endif
            }

            try
            {
                System.IO.File.WriteAllText(path, json.ToString());
                Debug.Log("[PursuerProbe] report written to " + path);
            }
            catch (System.Exception exception)
            {
                Debug.LogError("[PursuerProbe] could not write " + path + ": " + exception.Message);
                Debug.Log(json.ToString());
            }
        }

        private static string Escape(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Replace("\\", "\\\\").Replace("\"", "'").Replace("\n", " ");
        }

        private static bool HasArgument(string name)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
                if (args[i] == name) return true;
            return false;
        }

        private static string ArgumentValue(string name)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == name) return args[i + 1];
            return null;
        }
    }
}
