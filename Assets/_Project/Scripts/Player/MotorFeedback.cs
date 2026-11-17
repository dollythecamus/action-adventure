using UnityEngine;

namespace ActionAdventure.Player
{
    /// <summary>
    /// Everything the player is told through the camera: shake on landing (scaled by fall speed), dash, mantle and
    /// wall grab, plus short FOV kicks. It subscribes to motor events and changes nothing about movement — this is
    /// the layer the body-rig animation will join.
    /// </summary>
    public sealed class MotorFeedback : MonoBehaviour
    {
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private PlayerCameraRig rig;
        [SerializeField] private FeedbackProfile profile;
        [SerializeField] private bool logEvents;

        private void Awake()
        {
            if (motor == null) motor = GetComponent<PlayerMotor>();
            if (rig == null) rig = GetComponent<PlayerCameraRig>();
            if (profile == null) profile = ScriptableObject.CreateInstance<FeedbackProfile>();
        }

        private void OnEnable()
        {
            if (motor == null) motor = GetComponent<PlayerMotor>();
            if (motor != null) motor.MotorEvent += OnMotorEvent;
        }

        private void OnDisable()
        {
            if (motor != null) motor.MotorEvent -= OnMotorEvent;
        }

        private void OnMotorEvent(MotorEventId id, float magnitude)
        {
            if (rig == null) return;

            switch (id)
            {
                case MotorEventId.Landed:
                    if (magnitude < profile.landingShakeMinSpeed) return;
                    rig.Shake(Mathf.Min(profile.landingShakeMax, magnitude * profile.landingShakePerSpeed));
                    rig.AddFovKick(profile.landingKick * Mathf.Clamp01(magnitude / 20f));
                    break;

                case MotorEventId.Dashed:
                    rig.Shake(profile.dashShake);
                    rig.AddFovKick(profile.dashKick);
                    break;

                case MotorEventId.Mantled:
                    rig.Shake(profile.mantleShake);
                    break;

                case MotorEventId.WallGrabbed:
                    rig.Shake(profile.wallGrabShake);
                    break;

                case MotorEventId.Slid:
                    rig.Shake(profile.slideShake);
                    break;
            }

            if (logEvents) Debug.Log("[MotorFeedback] " + id + " " + magnitude.ToString("0.00"));
        }
    }
}
