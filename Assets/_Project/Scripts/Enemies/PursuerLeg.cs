using UnityEngine;

namespace ActionAdventure.Enemies
{
    /// <summary>
    /// One of the pursuer's five legs: a hip pivot at the core, then two joints and a claw. The leg owns no
    /// animation — it is solved by analytic two-bone IK from a foot target on an authored surface, which is what
    /// lets the same rule hold on a floor, a wall and a ceiling.
    /// </summary>
    public sealed class PursuerLeg
    {
        public readonly int Index;

        /// <summary>Angle around the body's forward axis, radians. Fixed per leg: the limbs are radially placed.</summary>
        public readonly float Angle;

        /// <summary>Hip attachment point in body-local space.</summary>
        public readonly Vector3 HipLocal;

        /// <summary>Whether this limb carries a melee claw (three of the five do in the arena build).</summary>
        public readonly bool Armed;

        public readonly Transform Thigh;
        public readonly Transform Shin;
        public readonly Transform Claw;
        public readonly Transform KneeMarker;
        public readonly Transform FootMarker;

        /// <summary>Where the foot tip is now, world space.</summary>
        public Vector3 FootTarget;

        public Vector3 StepFrom;
        public Vector3 StepTo;
        public float StepTimer;
        public float StepDuration = 0.18f;
        public float StepLift = 0.11f;
        public bool Stepping;
        public float CooldownLeft;

        /// <summary>Foot off the surface for a reason other than a gait step (wind-up, swing, transition).</summary>
        public bool Lifted;

        /// <summary>Distance between the foot and the pose's rest position — picks the next leg to step.</summary>
        public float RestError;

        /// <summary>True when the foot is on the surface and not travelling.</summary>
        public bool Planted { get { return !Stepping; } }

        public PursuerLeg(int index, float angle, Vector3 hipLocal, bool armed,
            Transform thigh, Transform shin, Transform claw, Transform kneeMarker, Transform footMarker)
        {
            Index = index;
            Angle = angle;
            HipLocal = hipLocal;
            Armed = armed;
            Thigh = thigh;
            Shin = shin;
            Claw = claw;
            KneeMarker = kneeMarker;
            FootMarker = footMarker;
        }

        /// <summary>
        /// Analytic two-bone IK plus the claw segment. <paramref name="outward"/> is the horizontal direction from
        /// the body to the foot: the knee bows that way, so the legs read as spreading rather than knotting.
        /// </summary>
        public void Solve(Vector3 hip, Vector3 tip, Vector3 up, Vector3 outward,
            float thighLength, float shinLength, float clawLength, float thickness)
        {
            Vector3 ankle = tip + up * clawLength;

            float reach = thighLength + shinLength;
            Vector3 toAnkle = ankle - hip;
            float distance = toAnkle.magnitude;
            if (distance < 1e-4f) return;
            distance = Mathf.Min(distance, reach * 0.995f);

            Vector3 direction = toAnkle.normalized;
            float along = (thighLength * thighLength - shinLength * shinLength + distance * distance) / (2f * distance);
            float bow = Mathf.Sqrt(Mathf.Max(0f, thighLength * thighLength - along * along));

            Vector3 bend = Vector3.ProjectOnPlane(outward, direction);
            if (bend.sqrMagnitude < 1e-4f) bend = Vector3.ProjectOnPlane(up, direction);
            if (bend.sqrMagnitude < 1e-4f) bend = Vector3.ProjectOnPlane(Vector3.right, direction);
            bend = bend.normalized;

            Vector3 knee = hip + direction * along + bend * bow;

            SetSegment(Thigh, hip, knee, thickness);
            SetSegment(Shin, knee, ankle, thickness * 0.85f);
            SetSegment(Claw, ankle, tip, thickness * 0.8f);

            if (KneeMarker != null) KneeMarker.position = knee;
            if (FootMarker != null) FootMarker.position = tip;
        }

        private static void SetSegment(Transform segment, Vector3 from, Vector3 to, float thickness)
        {
            if (segment == null) return;
            Vector3 delta = to - from;
            float length = delta.magnitude;
            if (length < 1e-4f)
            {
                segment.position = from;
                return;
            }

            segment.position = from + delta * 0.5f;
            segment.rotation = Quaternion.FromToRotation(Vector3.up, delta / length);
            segment.localScale = new Vector3(thickness, length, thickness);
        }
    }
}
