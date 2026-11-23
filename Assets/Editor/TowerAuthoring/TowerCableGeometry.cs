using System;
using System.Collections.Generic;
using UnityEngine;
using ActionAdventure.TowerAuthoring;

namespace ActionAdventure.EditorTools.TowerAuthoring
{
    /// <summary>
    /// Curve and tube geometry for the three authored cable families. Pure maths, no asset writes,
    /// so a validator and a builder sample the exact same path.
    /// </summary>
    internal static class TowerCableGeometry
    {
        internal static Vector3[] ControlPoints(TowerCableProfile profile, Vector3 from, Vector3 to, int seed)
        {
            var span = to - from;
            var length = span.magnitude;
            if (length < 0.001f) return new[] { from, to };
            var direction = span / length;
            var up = Mathf.Abs(direction.y) > 0.9f ? Vector3.forward : Vector3.up;
            var side = Vector3.Cross(direction, up).normalized;
            var rng = new System.Random(seed);
            var jitter = (float)(rng.NextDouble() * 2.0 - 1.0) * profile.lateralJitterM;
            var drop = Mathf.Min(profile.mountDropM, length * 0.2f);

            switch (profile.family)
            {
                case TowerCableFamily.TrayBend:
                {
                    var ceiling = from.y - drop;
                    var bend = new Vector3(to.x, ceiling, from.z);
                    return new[]
                    {
                        from,
                        from + Vector3.down * drop,
                        Vector3.Lerp(from, bend, 0.55f) + side * jitter,
                        bend + side * jitter * 0.5f,
                        to + Vector3.down * drop,
                        to
                    };
                }
                case TowerCableFamily.ReturnLoop:
                {
                    var middle = (from + to) * 0.5f;
                    var loop = Mathf.Max(profile.sag * 0.8f, 0.28f);
                    return new[]
                    {
                        from,
                        from + Vector3.down * drop,
                        middle + Vector3.down * (profile.sag + loop * 0.6f) + side * (jitter + .10f),
                        middle + Vector3.up * (loop * 0.35f) - side * (jitter + .10f),
                        to + Vector3.down * drop,
                        to
                    };
                }
                default:
                {
                    var middle = from + span * 0.42f + Vector3.down * (profile.sag + jitter);
                    var quarter = from + span * 0.18f + Vector3.down * (profile.sag * 0.45f);
                    var threeQuarter = from + span * 0.72f + Vector3.down * (profile.sag * 0.72f);
                    return new[] { from, quarter, middle, threeQuarter, to };
                }
            }
        }

        internal static Vector3[] Sample(TowerCableProfile profile, Vector3 from, Vector3 to, int seed)
        {
            var control = ControlPoints(profile, from, to, seed);
            var samples = Mathf.Clamp(profile.samples, 8, 64);
            var points = new Vector3[samples + 1];
            for (int i = 0; i <= samples; i++)
            {
                var t = i / (float)samples;
                points[i] = CatmullRom(control, t);
            }
            points[0] = from;
            points[samples] = to;
            return points;
        }

        static Vector3 CatmullRom(Vector3[] control, float t)
        {
            if (control.Length == 2) return Vector3.Lerp(control[0], control[1], t);
            var scaled = t * (control.Length - 1);
            int index = Mathf.Clamp(Mathf.FloorToInt(scaled), 0, control.Length - 2);
            var local = scaled - index;
            var p0 = control[Mathf.Max(index - 1, 0)];
            var p1 = control[index];
            var p2 = control[index + 1];
            var p3 = control[Mathf.Min(index + 2, control.Length - 1)];
            var t2 = local * local;
            var t3 = t2 * local;
            return 0.5f * (2f * p1 + (-p0 + p2) * local + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }

        internal static Vector3 PointAt(Vector3[] points, float t)
        {
            var scaled = Mathf.Clamp01(t) * (points.Length - 1);
            int index = Mathf.Clamp(Mathf.FloorToInt(scaled), 0, points.Length - 2);
            return Vector3.Lerp(points[index], points[index + 1], scaled - index);
        }

        internal static Mesh BuildTube(Vector3[] points, float radius, int sides = 8)
        {
            var mesh = new Mesh { name = "Cable" };
            if (points == null || points.Length < 2) return mesh;
            sides = Mathf.Clamp(sides, 4, 16);
            var vertices = new List<Vector3>(points.Length * (sides + 1));
            var normals = new List<Vector3>(vertices.Capacity);
            var uvs = new List<Vector2>(vertices.Capacity);
            var triangles = new List<int>(points.Length * sides * 6);
            var transport = Vector3.zero;

            for (int i = 0; i < points.Length; i++)
            {
                var tangent = Tangents(points, i, out var next);
                var normal = Vector3.Cross(tangent, transport);
                if (normal.sqrMagnitude < 1e-6f) normal = Vector3.Cross(tangent, Mathf.Abs(tangent.y) > 0.9f ? Vector3.forward : Vector3.up);
                normal.Normalize();
                transport = Vector3.Cross(normal, tangent);
                var v = i / (float)(points.Length - 1);
                for (int s = 0; s <= sides; s++)
                {
                    var angle = s / (float)sides * Mathf.PI * 2f;
                    var offset = normal * Mathf.Cos(angle) + transport * Mathf.Sin(angle);
                    vertices.Add(points[i] + offset * radius);
                    normals.Add(offset);
                    uvs.Add(new Vector2(v, s / (float)sides));
                }
            }

            for (int i = 0; i < points.Length - 1; i++)
            {
                for (int s = 0; s < sides; s++)
                {
                    int a = i * (sides + 1) + s;
                    int b = a + sides + 1;
                    triangles.Add(a); triangles.Add(b); triangles.Add(a + 1);
                    triangles.Add(a + 1); triangles.Add(b); triangles.Add(b + 1);
                }
            }

            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        static Vector3 Tangents(Vector3[] points, int index, out Vector3 next)
        {
            var prev = points[Mathf.Max(index - 1, 0)];
            var current = points[index];
            next = points[Mathf.Min(index + 1, points.Length - 1)];
            var tangent = (next - prev).normalized;
            if (tangent.sqrMagnitude < 1e-6f) tangent = (next - current).normalized;
            if (tangent.sqrMagnitude < 1e-6f) tangent = Vector3.forward;
            return tangent;
        }
    }
}
