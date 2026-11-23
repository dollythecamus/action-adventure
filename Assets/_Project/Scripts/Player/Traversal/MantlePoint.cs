using System.Collections.Generic;
using ActionAdventure.Player;
using UnityEngine;

namespace ActionAdventure.Traversal
{
    public enum MantleStyle
    {
        PullUp,
        ClimbOver,
        Vault
    }

    public enum MantleSource
    {
        Any,
        Climb,
        Air,
        Ground
    }

    /// <summary>
    /// An authored mantle affordance (her decision, 2026-11-13: mantle is "deffined at the level"). This component
    /// sits on a trigger volume parented to the wall geometry; the level says where a mantle exists, where it ends
    /// and what may grab it. The motor contributes only the question "am I in a position to use it" — it never
    /// raycasts for a top surface, never tests clearance, never ranks ledges (PLAN §10.5 R1–R5).
    ///
    /// <see cref="EntryNormal"/> is the outward face normal: to grab, she must face roughly into the wall, i.e.
    /// facing ≈ −EntryNormal.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public sealed class MantlePoint : MonoBehaviour
    {
        private static readonly List<MantlePoint> Points = new List<MantlePoint>();

        [Header("Authored exit — where her feet end up")]
        [SerializeField] private Transform exit;

        [Header("Grab conditions (authored)")]
        [Tooltip("Outward face normal. The player must be on this side, facing into the wall.")]
        [SerializeField] private Vector3 entryNormal = Vector3.forward;
        [Tooltip("Horizontal grab distance from her feet to this volume.")]
        [SerializeField] private float reach = 1.9f;
        [Tooltip("Feet-height range relative to the exit height that may grab.")]
        [SerializeField] private float heightBandLow = -0.2f;
        [SerializeField] private float heightBandHigh = 2.6f;

        [Header("Feel")]
        [SerializeField] private float duration = 0.5f;
        [SerializeField] private MantleStyle style = MantleStyle.PullUp;
        [SerializeField] private MantleSource usableFrom = MantleSource.Any;

        private BoxCollider _volume;

        public Transform Exit { get { return exit != null ? exit : transform; } }
        public float Duration { get { return Mathf.Max(0.1f, duration); } }
        public MantleStyle Style { get { return style; } }
        public MantleSource UsableFrom { get { return usableFrom; } }
        public float Reach { get { return reach; } }
        public float HeightBandLow { get { return heightBandLow; } }
        public float HeightBandHigh { get { return heightBandHigh; } }
        public bool HasExit { get { return exit != null; } }

        /// <summary>
        /// Authoring hook for the section builder: the catalog stores the mantle in the part's local
        /// space, so the builder must pass the already-rotated world normal and world exit. This is
        /// the rotation resolution `TOWER_AUTHORING_ARCHITECTURE.md` calls for; EntryNormal is never
        /// rotated by this component.
        /// </summary>
        public void Configure(Transform exitTransform, Vector3 worldEntryNormal, float grabReach,
            float bandLow, float bandHigh, float moveDuration, MantleStyle mantleStyle, MantleSource source)
        {
            exit = exitTransform;
            var flat = new Vector3(worldEntryNormal.x, 0f, worldEntryNormal.z);
            entryNormal = flat.sqrMagnitude < 0.001f ? Vector3.forward : flat.normalized;
            reach = grabReach;
            heightBandLow = bandLow;
            heightBandHigh = bandHigh;
            duration = moveDuration;
            style = mantleStyle;
            usableFrom = source;
        }

        public Vector3 EntryNormal
        {
            get
            {
                Vector3 normal = entryNormal;
                normal.y = 0f;
                if (normal.sqrMagnitude < 0.001f) return Vector3.forward;
                return normal.normalized;
            }
        }

        public BoxCollider Volume
        {
            get
            {
                if (_volume == null) _volume = GetComponent<BoxCollider>();
                return _volume;
            }
        }

        public Vector3 VolumeCenter
        {
            get
            {
                BoxCollider volume = Volume;
                return volume != null ? volume.bounds.center : transform.position;
            }
        }

        private void OnEnable()
        {
            if (!Points.Contains(this)) Points.Add(this);
        }

        private void OnDisable()
        {
            Points.Remove(this);
        }

        // ---------- queries ----------

        /// <summary>Whether she, standing at <paramref name="feet"/> and facing <paramref name="facing"/>, may grab this point.</summary>
        public bool Covers(Vector3 feet, Vector3 facing, out float distance)
        {
            distance = float.MaxValue;

            BoxCollider volume = Volume;
            if (volume == null || !volume.enabled || !isActiveAndEnabled) return false;
            if (!HasExit) return false;

            float rise = Exit.position.y - feet.y;
            if (rise < heightBandLow || rise > heightBandHigh) return false;

            Vector3 flatFacing = new Vector3(facing.x, 0f, facing.z);
            if (flatFacing.sqrMagnitude < 0.0001f) return false;
            flatFacing.Normalize();

            // Must be on the authored side and facing into the face.
            if (Vector3.Dot(flatFacing, EntryNormal) > -0.5f) return false;

            Vector3 closest = volume.bounds.ClosestPoint(feet);
            Vector3 delta = new Vector3(closest.x - feet.x, 0f, closest.z - feet.z);

            // She must stand in FRONT of the authored face, not on top of it or past it. Facing alone cannot tell
            // "walking into the wall" from "walking away over the ledge": on the landing a mantle ends on, both read as
            // the same yaw, so a Space press there re-grabbed the wall she had just topped out of and the mantle camera
            // then spun her 180° back to the point she had left (her report, 2026-11-18). `delta` points from her feet
            // to the nearest point of the volume, so on the outward side it opposes the normal.
            if (delta.sqrMagnitude < 0.0001f) return false;               // directly above the volume: standing on top
            if (Vector3.Dot(delta, EntryNormal) > -0.02f) return false;   // not out in front of the face

            distance = delta.magnitude;
            return distance <= reach;
        }

        public bool AllowsSource(MotorStateId source)
        {
            switch (usableFrom)
            {
                case MantleSource.Climb: return source == MotorStateId.Climb;
                case MantleSource.Air: return source == MotorStateId.Air || source == MotorStateId.Dash;
                case MantleSource.Ground: return source == MotorStateId.Locomotion;
                default: return true;
            }
        }

        /// <summary>Nearest authored point she may grab from here, or false when the level offers none (R1).</summary>
        public static bool TryFind(Vector3 feet, Vector3 facing, MotorStateId source, out MantlePoint best)
        {
            best = null;
            float bestDistance = float.MaxValue;

            for (int i = 0; i < Points.Count; i++)
            {
                MantlePoint candidate = Points[i];
                if (candidate == null) continue;
                if (!candidate.AllowsSource(source)) continue;

                float distance;
                if (!candidate.Covers(feet, facing, out distance)) continue;
                if (distance >= bestDistance) continue;

                bestDistance = distance;
                best = candidate;
            }

            return best != null;
        }

        public static bool TryFind(Vector3 feet, Vector3 facing, out MantlePoint best)
        {
            return TryFind(feet, facing, MotorStateId.Locomotion, out best);
        }

        public static int Count { get { return Points.Count; } }

        public static IList<MantlePoint> All { get { return Points; } }

        // ---------- authoring view ----------

        private void OnDrawGizmos()
        {
            BoxCollider volume = GetComponent<BoxCollider>();
            if (volume == null) return;

            Gizmos.color = new Color(0.25f, 0.85f, 1f, 0.9f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(volume.center, volume.size);
            Gizmos.matrix = Matrix4x4.identity;

            Vector3 faceCentre = volume.bounds.center;
            Vector3 normal = EntryNormal;

            // grab band, drawn up the face
            Gizmos.color = new Color(1f, 0.85f, 0.3f, 0.9f);
            Gizmos.DrawLine(faceCentre + Vector3.up * heightBandLow, faceCentre + Vector3.up * heightBandHigh);

            // entry direction and reach
            Gizmos.color = new Color(0.4f, 0.7f, 1f, 0.9f);
            Gizmos.DrawRay(faceCentre, normal * reach);

            if (exit == null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(faceCentre + Vector3.up, 0.35f);
                return;
            }

            // the authored exit: where she stands, and how tall she is there
            Vector3 exitPosition = exit.position;
            Gizmos.color = new Color(0.35f, 1f, 0.6f);
            Gizmos.DrawWireSphere(exitPosition, 0.18f);
            Gizmos.DrawLine(faceCentre, exitPosition);
            Gizmos.DrawLine(exitPosition, exitPosition + Vector3.up * 1.8f);
            Gizmos.DrawLine(exitPosition + Vector3.up * 1.8f, exitPosition + Vector3.up * 1.8f + normal * 0.3f);
        }
    }
}
