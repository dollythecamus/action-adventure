using ActionAdventure.Traversal;
using UnityEngine;

namespace ActionAdventure.LevelKit
{
    /// <summary>Adapts a locally authored face to the existing motor's world-normal mantle API.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider))]
    public sealed class LevelKitClimb : MonoBehaviour
    {
        [SerializeField] private Transform approach;
        [SerializeField] private Transform exit;
        [SerializeField, Min(.05f)] private float reach = .85f;
        [SerializeField] private float heightBandLow = -.2f;
        [SerializeField] private float heightBandHigh = 1.2f;
        [SerializeField, Min(.1f)] private float duration = .5f;
        [SerializeField, HideInInspector] private bool painted;
        [SerializeField, HideInInspector] private MeshFilter paintedSurface;

        private MantlePoint point;
        public Transform Approach => approach;
        public Transform Exit => exit;
        public BoxCollider Volume => GetComponent<BoxCollider>();
        public Vector3 Outward => -transform.forward;
        public float Reach => reach;
        public float BandLow => heightBandLow;
        public float BandHigh => heightBandHigh;
        public bool IsPainted => painted;
        public MeshFilter PaintedSurface => paintedSurface;

        // A Play-mode adapter only. Edit mode stores the trigger and normal as ordinary prefab data.
        private void OnEnable()
        {
            if (exit == null || !Volume.isTrigger || (painted && paintedSurface == null)) return;
            if (point == null) point = gameObject.AddComponent<MantlePoint>();
            point.Configure(exit, Outward, reach, heightBandLow, heightBandHigh, duration,
                MantleStyle.ClimbOver, MantleSource.Any);
            point.enabled = true;
        }

        private void OnDisable()
        {
            if (point != null) point.enabled = false;
        }
    }
}
