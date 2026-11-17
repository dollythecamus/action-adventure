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

            BodyPose pose = motor.Pose;
            if (pose.State == MotorStateId.Slide || pose.State == MotorStateId.Climb || pose.State == MotorStateId.Mantle)
                text += "\neye     " + motor.Policy.EyeHeight.ToString("0.00") + " m";

            label.text = text;
        }
    }
}
