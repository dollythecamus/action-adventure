using ActionAdventure.Player;
using UnityEngine;

namespace ActionAdventure.Traversal
{
    /// <summary>
    /// The dash landing marker: a world-space ring on the first surface under the burst's ballistic end point.
    /// It exists because looking up to dash left her unsure where she would land; it is readability, not a HUD.
    /// The prediction mirrors the dash exactly — a straight burst, then the retained velocity under gravity.
    /// </summary>
    public sealed class DashLandingMarker : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private Transform visual;

        [Header("Prediction")]
        [SerializeField] private LayerMask surfaceMask = ~0;
        [SerializeField] private float maxDistance = 45f;
        [SerializeField] private float stepTime = 0.04f;
        [SerializeField] private float groundOffset = 0.03f;

        public bool HasLanding { get; private set; }
        public Vector3 LandingPoint { get; private set; }

        private void Awake()
        {
            if (visual == null) visual = transform;
            if (motor == null) motor = FindAnyObjectByType<PlayerMotor>();
        }

        private void LateUpdate()
        {
            HasLanding = false;

            if (motor == null || motor.Context == null)
            {
                SetVisible(false);
                return;
            }

            bool worthShowing = !motor.IsGrounded
                                && motor.CanDash
                                && !motor.IsClimbing
                                && !motor.IsMantling
                                && !motor.IsHanging
                                && motor.StateId != MotorStateId.Dash;

            if (!worthShowing)
            {
                SetVisible(false);
                return;
            }

            Vector3 point;
            if (!PredictDashLanding(motor, out point))
            {
                SetVisible(false);
                return;
            }

            LandingPoint = point;
            HasLanding = true;
            SetVisible(true);
            transform.position = point + Vector3.up * groundOffset;
            transform.rotation = Quaternion.identity;
        }

        private void SetVisible(bool visible)
        {
            if (visual != null && visual.gameObject.activeSelf != visible) visual.gameObject.SetActive(visible);
        }

        /// <summary>Where a dash started right now would put her down. Public so a probe can compare it with the real landing.</summary>
        public bool PredictDashLanding(PlayerMotor player, out Vector3 point)
        {
            point = Vector3.zero;

            MovementProfile profile = player.Context.Profile;
            Vector3 position = player.transform.position + Vector3.up * 0.1f;
            Vector3 direction = player.PreviewDashDirection;
            float dashTime = Mathf.Max(0.02f, profile.dashDuration);

            float travelled = 0f;
            float elapsed = 0f;

            while (travelled < maxDistance)
            {
                Vector3 velocity;
                if (elapsed < dashTime)
                    velocity = direction * profile.dashSpeed;
                else
                    velocity = new Vector3(direction.x, direction.y, direction.z) * (profile.dashSpeed * profile.dashExitRetain)
                               + Vector3.up * (profile.gravity * (elapsed - dashTime));

                Vector3 step = velocity * stepTime;
                float distance = step.magnitude;
                if (distance < 0.0001f) break;

                RaycastHit hit;
                if (Physics.Raycast(position, step / distance, out hit, distance + 0.05f, surfaceMask, QueryTriggerInteraction.Ignore)
                    && !hit.collider.transform.IsChildOf(player.transform))
                {
                    point = hit.point;
                    return true;
                }

                position += step;
                travelled += distance;
                elapsed += stepTime;
            }

            return false;
        }
    }
}
