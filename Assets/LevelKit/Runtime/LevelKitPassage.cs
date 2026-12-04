using UnityEngine;

namespace ActionAdventure.LevelKit
{
    [DisallowMultipleComponent]
    public sealed class LevelKitPassage : MonoBehaviour
    {
        public enum PassageKind { Door, VentGate }

        [SerializeField] private PassageKind kind;
        [SerializeField] private BoxCollider leaf;
        [SerializeField] private Transform openPose;
        [SerializeField] private bool startsOpen;
        [SerializeField] private LevelKitStatusIndicator indicator;

        private Vector3 closedLocalPosition;
        public PassageKind Kind => kind;
        public bool IsOpen { get; private set; }
        public bool IsWired => leaf != null && openPose != null && !openPose.IsChildOf(leaf.transform);

        private void Awake()
        {
            if (!IsWired) return;
            closedLocalPosition = leaf.transform.localPosition;
            ApplyPose(startsOpen);
        }

        public bool CanSetOpen(bool open)
        {
            if (!IsWired || !isActiveAndEnabled) return false;
            if (open || !IsOpen) return true;

            var panel = leaf.transform;
            Vector3 center = panel.parent.TransformPoint(closedLocalPosition) + panel.TransformVector(leaf.center);
            Vector3 size = Vector3.Scale(leaf.size, panel.lossyScale);
            size = new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z));
            foreach (var hit in Physics.OverlapBox(center, size * 0.5f, panel.rotation, ~0, QueryTriggerInteraction.Ignore))
                if (hit is CharacterController) return false;
            return true;
        }

        public void SetOpen(bool open)
        {
            if (!CanSetOpen(open) || IsOpen == open) return;
            ApplyPose(open);
        }

        private void ApplyPose(bool open)
        {
            IsOpen = open;
            if (open) leaf.transform.position = openPose.position;
            else leaf.transform.localPosition = closedLocalPosition;
            if (indicator) indicator.Show(open ? "OPEN" : "LOCKED", open ? LevelKitStatusIndicator.Ready : LevelKitStatusIndicator.Warning);
            // Collision travels with the visible leaf, including when parked beside/above the opening.
            Physics.SyncTransforms();
        }
    }
}
