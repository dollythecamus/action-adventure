using UnityEngine;

namespace ActionAdventure.Systems
{
    /// <summary>
    /// A barrier that lifts out of the way when its console is hacked. Movement is a plain
    /// transform slide with the collider switched off at the end, so the player can walk through.
    /// </summary>
    public sealed class SecurityDoor : MonoBehaviour
    {
        [SerializeField] private float openHeight = 3.2f;
        [SerializeField] private float openDuration = 0.9f;
        [SerializeField] private Collider blocker;

        private Vector3 _closedPosition;
        private float _elapsed = -1f;

        public bool IsOpen { get; private set; }
        public float OpenFraction => !IsOpen ? 0f : (_elapsed < 0f ? 1f : Mathf.Clamp01(_elapsed / Mathf.Max(0.05f, openDuration)));

        private void Awake()
        {
            _closedPosition = transform.position;
            if (blocker == null) blocker = GetComponent<Collider>();
        }

        public void Open()
        {
            if (IsOpen) return;
            IsOpen = true;
            _elapsed = 0f;
            if (blocker != null) blocker.enabled = false;
        }

        private void Update()
        {
            if (!IsOpen || _elapsed < 0f) return;

            _elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_elapsed / Mathf.Max(0.05f, openDuration));
            transform.position = _closedPosition + Vector3.up * (openHeight * Mathf.SmoothStep(0f, 1f, t));

            if (t >= 1f) _elapsed = -1f;
        }
    }
}
