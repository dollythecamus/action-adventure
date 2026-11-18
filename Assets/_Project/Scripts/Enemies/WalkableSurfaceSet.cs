using System.Collections.Generic;
using UnityEngine;

namespace ActionAdventure.Enemies
{
    /// <summary>
    /// The authored set of walkable faces in one level, and the adjacency between them. Two faces are adjacent when
    /// their rectangles share an edge (within <see cref="adjacencyTolerance"/>), which is what lets the pursuer walk
    /// from a floor onto a wall and from a wall onto a ceiling without anything raycasting for a surface.
    ///
    /// Lives on the level root; <see cref="PursuerBody"/> reads it and never searches the scene for surfaces.
    /// </summary>
    public sealed class WalkableSurfaceSet : MonoBehaviour
    {
        [SerializeField] private WalkableSurface[] surfaces = new WalkableSurface[0];

        [Tooltip("How close two face rectangles must come to count as sharing an edge.")]
        [SerializeField] private float adjacencyTolerance = 0.25f;

        private readonly Dictionary<long, bool> _adjacency = new Dictionary<long, bool>();
        private readonly List<Vector3> _samplesA = new List<Vector3>();
        private readonly List<Vector3> _samplesB = new List<Vector3>();

        public WalkableSurface[] Surfaces { get { return surfaces; } }

        public int Count { get { return surfaces != null ? surfaces.Length : 0; } }

        /// <summary>Nearest authored face to a world point (by perpendicular distance to the rectangle).</summary>
        public WalkableSurface Closest(Vector3 world)
        {
            WalkableSurface best = null;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < Count; i++)
            {
                WalkableSurface surface = surfaces[i];
                if (surface == null) continue;
                float distance = surface.DistanceTo(world);
                if (distance >= bestDistance) continue;
                bestDistance = distance;
                best = surface;
            }
            return best;
        }

        /// <summary>Nearest floor-like face (normal mostly up). The pursuer's home surface.</summary>
        public WalkableSurface ClosestFloor(Vector3 world)
        {
            WalkableSurface best = null;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < Count; i++)
            {
                WalkableSurface surface = surfaces[i];
                if (surface == null || !surface.IsFloorLike) continue;
                float distance = surface.DistanceTo(world);
                if (distance >= bestDistance) continue;
                bestDistance = distance;
                best = surface;
            }
            return best;
        }

        /// <summary>
        /// The surface to run to when badly damaged: overhead first (out of her reach), then a wall. Only surfaces
        /// reachable from <paramref name="from"/> by an adjacency chain are considered, capped at two steps.
        /// </summary>
        public WalkableSurface FindEscapeSurface(WalkableSurface from, Vector3 near)
        {
            if (from == null) return null;

            WalkableSurface bestOverhead = null;
            float bestOverheadScore = float.MaxValue;
            WalkableSurface bestWall = null;
            float bestWallScore = float.MaxValue;

            for (int i = 0; i < Count; i++)
            {
                WalkableSurface candidate = surfaces[i];
                if (candidate == null || candidate == from) continue;
                if (!IsReachable(from, candidate, 2)) continue;

                float score = candidate.DistanceTo(near);
                if (candidate.IsOverhead && score < bestOverheadScore)
                {
                    bestOverhead = candidate;
                    bestOverheadScore = score;
                }
                else if (candidate.IsWallLike && score < bestWallScore)
                {
                    bestWall = candidate;
                    bestWallScore = score;
                }
            }

            return bestOverhead != null ? bestOverhead : bestWall;
        }

        /// <summary>Whether two faces share an edge (cached; the samples are only built once per pair).</summary>
        public bool AreAdjacent(WalkableSurface a, WalkableSurface b)
        {
            if (a == null || b == null || a == b) return false;

            long key = Key(a, b);
            bool cached;
            if (_adjacency.TryGetValue(key, out cached)) return cached;

            _samplesA.Clear();
            a.CollectBorderSamples(0.4f, _samplesA);

            bool adjacent = false;
            for (int i = 0; i < _samplesA.Count && !adjacent; i++)
            {
                if (b.DistanceTo(_samplesA[i]) <= adjacencyTolerance) adjacent = true;
            }

            _adjacency[key] = adjacent;
            return adjacent;
        }

        /// <summary>Breadth-first adjacency chain from one face to another, excluding the start.</summary>
        public bool IsReachable(WalkableSurface from, WalkableSurface to, int maxSteps)
        {
            if (from == null || to == null) return false;
            if (from == to) return true;
            if (maxSteps <= 0) return false;

            List<WalkableSurface> frontier = new List<WalkableSurface> { from };
            HashSet<WalkableSurface> seen = new HashSet<WalkableSurface> { from };

            for (int step = 0; step < maxSteps; step++)
            {
                List<WalkableSurface> next = new List<WalkableSurface>();
                for (int i = 0; i < frontier.Count; i++)
                {
                    for (int j = 0; j < Count; j++)
                    {
                        WalkableSurface candidate = surfaces[j];
                        if (candidate == null || seen.Contains(candidate)) continue;
                        if (!AreAdjacent(frontier[i], candidate)) continue;
                        if (candidate == to) return true;
                        seen.Add(candidate);
                        next.Add(candidate);
                    }
                }
                frontier = next;
                if (frontier.Count == 0) break;
            }

            return false;
        }

        /// <summary>Assigns the surfaces in order (the arena builder's wiring entry point).</summary>
        public void SetSurfaces(WalkableSurface[] authored)
        {
            surfaces = authored ?? new WalkableSurface[0];
            _adjacency.Clear();
        }

        private long Key(WalkableSurface a, WalkableSurface b)
        {
            int first = System.Array.IndexOf(surfaces, a);
            int second = System.Array.IndexOf(surfaces, b);
            if (first < 0) first = 0;
            if (second < 0) second = 0;
            if (first > second)
            {
                int swap = first;
                first = second;
                second = swap;
            }
            return ((long)first << 32) ^ (uint)second;
        }
    }
}
