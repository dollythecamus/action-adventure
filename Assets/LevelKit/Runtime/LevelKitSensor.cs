using ActionAdventure.Enemies;
using UnityEngine;

namespace ActionAdventure.LevelKit
{
    [DefaultExecutionOrder(-30), DisallowMultipleComponent]
    public sealed class LevelKitSensor : MonoBehaviour, IEnemySightSource
    {
        [SerializeField] private LevelKitSecurityProfile profile;
        [SerializeField] private Transform eye;
        [SerializeField] private CharacterController subject;
        [SerializeField] private LayerMask occluders = Physics.DefaultRaycastLayers;
        [SerializeField] private LevelKitStatusIndicator indicator;

        private float exposure;
        private bool visible;
        private bool confirmed;
        public bool IsArmed { get; private set; } = true;
        public bool HasLineOfSight => IsArmed && isActiveAndEnabled && visible;
        public bool IsDetecting => HasLineOfSight && confirmed;

        public bool Sees(Transform target) => IsDetecting && subject && subject.transform == target;

        private void Awake() => IsArmed = true;

        public void DisableDetection()
        {
            IsArmed = false;
            ClearSight();
        }

        private void OnDisable() => ClearSight();

        private void Update()
        {
            visible = IsArmed && profile && eye && subject && subject.enabled && subject.gameObject.activeInHierarchy
                && InSight(AimPoint, out _);
            exposure = visible ? exposure + Time.deltaTime : 0f;
            confirmed = visible && exposure >= profile.ConfirmSeconds;
            ShowState();
        }

        private Vector3 AimPoint => subject.transform.TransformPoint(subject.center);

        private bool InSight(Vector3 aimPoint, out Vector3 end)
        {
            end = aimPoint;
            Vector3 offset = aimPoint - eye.position;
            if (offset.sqrMagnitude > profile.SensorRange * profile.SensorRange ||
                Vector3.Angle(eye.forward, offset) > profile.SensorCone * 0.5f) return false;
            if (!Physics.Linecast(eye.position, aimPoint, out var hit, occluders, QueryTriggerInteraction.Ignore)
                || hit.collider == subject) return true;
            end = hit.point;
            return false;
        }

        private void ClearSight()
        {
            visible = confirmed = false;
            exposure = 0f;
            ShowState();
        }

        private void ShowState()
        {
            if (!indicator) return;
            if (!IsArmed || !isActiveAndEnabled) indicator.Show("SENSOR OFF", LevelKitStatusIndicator.Off, 0f);
            else if (IsDetecting) indicator.Show("DETECTED", LevelKitStatusIndicator.Alert);
            else if (HasLineOfSight) indicator.Show("CHECKING", LevelKitStatusIndicator.Warning);
            else indicator.Show("SENSOR ARMED", LevelKitStatusIndicator.Ready);
        }

        private void OnDrawGizmosSelected()
        {
            if (!eye || !profile) return;
            Gizmos.color = IsArmed && enabled ? new Color(1f, 0.62f, 0.25f) : Color.gray;
            Vector3 origin = eye.position;
            float angle = profile.SensorCone * 0.5f * Mathf.Deg2Rad;
            float radius = profile.SensorRange * Mathf.Sin(angle);
            Vector3 far = origin + eye.forward * (profile.SensorRange * Mathf.Cos(angle));
            Vector3 previous = far + eye.right * radius;
            const int segments = 32;
            for (int i = 1; i <= segments; ++i)
            {
                float turn = i * Mathf.PI * 2f / segments;
                Vector3 point = far + radius * (eye.right * Mathf.Cos(turn) + eye.up * Mathf.Sin(turn));
                Gizmos.DrawLine(previous, point);
                if (i % 8 == 0) Gizmos.DrawLine(origin, point);
                previous = point;
            }
            Gizmos.DrawRay(origin, eye.forward * profile.SensorRange);
            if (!subject) return;
            bool clear = InSight(AimPoint, out var end);
            Gizmos.color = clear ? Color.green : Color.red;
            Gizmos.DrawLine(origin, end);
            if (end != AimPoint) Gizmos.DrawSphere(end, 0.06f);
        }
    }
}
