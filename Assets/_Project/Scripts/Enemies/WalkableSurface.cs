using UnityEngine;

namespace ActionAdventure.Enemies
{
    /// <summary>
    /// One authored walkable face. The level decides where a surface is — nothing raycasts for one to walk on
    /// (DESIGN §5.1, the same discipline as climbing being gated on mantle-point data).
    ///
    /// Attach to the box the face belongs to (floor slab, wall, ceiling) and pick the local axis whose outward
    /// direction is that face. The face rectangle is the box's cross-section on the other two axes, so scaling the
    /// box is how a designer sizes the surface; no second object is needed to author it.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public sealed class WalkableSurface : MonoBehaviour
    {
        public enum Face
        {
            PosX,
            NegX,
            PosY,
            NegY,
            PosZ,
            NegZ
        }

        [Tooltip("The local axis of this box whose outward direction the pursuer walks on.")]
        [SerializeField] private Face face = Face.PosY;

        [Tooltip("Shown in the probe output and the telegraph log — 'floor', 'ceiling', 'wall east'.")]
        [SerializeField] private string label = "surface";

        private BoxCollider _box;

        public string Label { get { return label; } }

        public BoxCollider Box
        {
            get
            {
                if (_box == null) _box = GetComponent<BoxCollider>();
                return _box;
            }
        }

        /// <summary>Outward normal of the authored face, in world space.</summary>
        public Vector3 Normal { get { return (transform.rotation * LocalNormal).normalized; } }

        /// <summary>Centre of the authored face, in world space.</summary>
        public Vector3 Center { get { return transform.TransformPoint(LocalCenter); } }

        /// <summary>First in-plane tangent, world space (the body's starting forward on this surface).</summary>
        public Vector3 TangentA { get { return Tangent(0); } }

        /// <summary>Second in-plane tangent, world space.</summary>
        public Vector3 TangentB { get { return Tangent(1); } }

        /// <summary>True for a floor-like face (normal mostly up).</summary>
        public bool IsFloorLike { get { return Normal.y > 0.6f; } }

        /// <summary>True for a wall-like face (normal mostly horizontal).</summary>
        public bool IsWallLike { get { return Mathf.Abs(Normal.y) < 0.4f; } }

        /// <summary>True for a ceiling-like face (normal mostly down).</summary>
        public bool IsOverhead { get { return Normal.y < -0.6f; } }

        private int FaceAxis
        {
            get
            {
                switch (face)
                {
                    case Face.PosX:
                    case Face.NegX:
                        return 0;
                    case Face.PosY:
                    case Face.NegY:
                        return 1;
                    default:
                        return 2;
                }
            }
        }

        private Vector3 LocalNormal
        {
            get
            {
                switch (face)
                {
                    case Face.PosX: return Vector3.right;
                    case Face.NegX: return Vector3.left;
                    case Face.PosY: return Vector3.up;
                    case Face.NegY: return Vector3.down;
                    case Face.PosZ: return Vector3.forward;
                    default: return Vector3.back;
                }
            }
        }

        /// <summary>Half extents in the box's own local space (box.size × 0.5).</summary>
        private Vector3 LocalHalf { get { return Box.size * 0.5f; } }

        /// <summary>Half extents in world units after the box's non-uniform scale.</summary>
        private Vector3 WorldHalf { get { return Vector3.Scale(LocalHalf, transform.lossyScale); } }

        private Vector3 LocalCenter
        {
            get { return Box.center + LocalNormal * LocalHalf[FaceAxis]; }
        }

        private Vector3 Tangent(int index)
        {
            int axis = FaceAxis;
            Vector3 world;
            if (axis == 0) world = index == 0 ? transform.up : transform.forward;
            else if (axis == 1) world = index == 0 ? transform.right : transform.forward;
            else world = index == 0 ? transform.right : transform.up;

            Vector3 tangent = Vector3.ProjectOnPlane(world, Normal);
            if (tangent.sqrMagnitude < 1e-4f) tangent = Vector3.ProjectOnPlane(Vector3.right, Normal);
            return tangent.normalized;
        }

        /// <summary>Closest point on the authored face rectangle to <paramref name="world"/>.</summary>
        public Vector3 ClosestPoint(Vector3 world)
        {
            Vector3 local = transform.InverseTransformPoint(world);
            Vector3 center = LocalCenter;
            Vector3 half = LocalHalf;
            int axis = FaceAxis;
            for (int i = 0; i < 3; i++)
            {
                if (i == axis)
                {
                    local[i] = center[i];
                    continue;
                }
                local[i] = Mathf.Clamp(local[i], center[i] - half[i], center[i] + half[i]);
            }
            return transform.TransformPoint(local);
        }

        /// <summary>Perpendicular distance from <paramref name="world"/> to this face (0 when on it).</summary>
        public float DistanceTo(Vector3 world)
        {
            return Vector3.Distance(world, ClosestPoint(world));
        }

        /// <summary>
        /// Whether the point sits on the face within <paramref name="tolerance"/>: on the plane and inside the rectangle.
        /// </summary>
        public bool IsPointOnFace(Vector3 world, float tolerance)
        {
            Vector3 closest = ClosestPoint(world);
            if (Vector3.Distance(closest, world) > tolerance) return false;
            return Mathf.Abs(Vector3.Dot(world - Center, Normal)) <= tolerance;
        }

        /// <summary>
        /// Border samples of the face rectangle, at roughly <paramref name="spacing"/> metres. Used to decide whether
        /// two authored faces share an edge — the adjacency the body needs to travel floor → wall → ceiling.
        /// </summary>
        public void CollectBorderSamples(float spacing, System.Collections.Generic.List<Vector3> into)
        {
            int axis = FaceAxis;
            int a = axis == 0 ? 1 : 0;
            int b = axis == 2 ? 1 : 2;

            Vector3 half = LocalHalf;
            float spanA = Mathf.Max(0.01f, half[a] * 2f);
            float spanB = Mathf.Max(0.01f, half[b] * 2f);
            int stepsA = Mathf.Clamp(Mathf.CeilToInt(spanA / Mathf.Max(0.1f, spacing)), 1, 64);
            int stepsB = Mathf.Clamp(Mathf.CeilToInt(spanB / Mathf.Max(0.1f, spacing)), 1, 64);

            for (int i = 0; i <= stepsA; i++)
            {
                float t = i / (float)stepsA;
                AddSample(into, axis, a, b, half, Mathf.Lerp(-half[a], half[a], t), -half[b]);
                AddSample(into, axis, a, b, half, Mathf.Lerp(-half[a], half[a], t), half[b]);
            }

            for (int i = 1; i < stepsB; i++)
            {
                float t = i / (float)stepsB;
                AddSample(into, axis, a, b, half, -half[a], Mathf.Lerp(-half[b], half[b], t));
                AddSample(into, axis, a, b, half, half[a], Mathf.Lerp(-half[b], half[b], t));
            }
        }

        private void AddSample(System.Collections.Generic.List<Vector3> into, int axis, int a, int b, Vector3 half, float alongA, float alongB)
        {
            Vector3 local = LocalCenter;
            local[a] = LocalCenter[a] + alongA;
            local[b] = LocalCenter[b] + alongB;
            into.Add(transform.TransformPoint(local));
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 center = Center;
            Vector3 normal = Normal;
            Gizmos.color = new Color(0.2f, 0.9f, 0.7f, 0.9f);
            Gizmos.DrawLine(center, center + normal * 0.6f);
            Gizmos.color = new Color(0.2f, 0.9f, 0.7f, 0.25f);
            Gizmos.DrawCube(center + normal * 0.01f, Vector3.one * 0.15f);
        }
    }
}
