using UnityEngine;
using UnityEngine.UI;

namespace ActionAdventure.Player
{
    /// <summary>
    /// A corner readout of what the motor is doing right now — her request (2026-11-17): "i need to know which movement
    /// state i'm currently in, as a debug display, written on some corner of the screen which movement is active now".
    ///
    /// It **reads**; it never drives. The canvas, panel and text are authored in the scene by
    /// `MovementSandboxBuilder` (the project's rule: UI is authored, code fills it), so nothing here builds a hierarchy.
    /// Debug only — it lives in the sandbox scene and prefab-able if a later build wants it.
    /// </summary>
    public sealed class MotorDebugHud : MonoBehaviour
    {
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private Text label;
        [SerializeField] private bool showDetails = true;

        private void Awake()
        {
            if (motor == null) motor = FindAnyObjectByType<PlayerMotor>();
        }

        private void LateUpdate()
        {
            if (label == null) return;

            if (motor == null || motor.Context == null)
            {
                label.text = "motor: not running";
                return;
            }

            string text = "STATE   " + motor.StateName;
            if (!showDetails) { label.text = text; return; }

            text += "\ntier    " + motor.Tier;
            text += "\nspeed   " + motor.HorizontalSpeed.ToString("0.0") + " m/s";
            text += "\nground  " + (motor.IsGrounded ? "yes" : "air");
            text += "\nassist  " + Assist(motor.Context);

            BodyPose pose = motor.Pose;
            if (pose.State == MotorStateId.Slide || pose.State == MotorStateId.Climb || pose.State == MotorStateId.Mantle)
                text += "\neye     " + motor.Policy.EyeHeight.ToString("0.00") + " m";

            label.text = text;
        }

        /// <summary>
        /// Which jump the grace produced, and how long ago — her request (2026-11-17): "some data like 'last time since a
        /// coyote time was triggered' - then i'll know in which jumps it was affecting". The counters live in the context,
        /// so a probe asserts on them and reads this line second.
        /// </summary>
        private static string Assist(MotorContext context)
        {
            if (context.LastAssist == MotorAssistKind.None) return "none";

            bool coyote = context.LastAssist == MotorAssistKind.Coyote;
            float ago = Mathf.Max(0f, Time.time - context.LastAssistAt);
            int count = coyote ? context.CoyoteJumps : context.BufferedJumps;
            return (coyote ? "coyote " : "buffered ") + ago.ToString("0.0") + " s ago (" + count + ")";
        }
    }
}
