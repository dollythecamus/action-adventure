using System.Collections.Generic;
using ActionAdventure.Player;
using ActionAdventure.Traversal;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ActionAdventure.LevelKit.Editor
{
    internal static class LevelKitGuides
    {
        static readonly Color Open = new Color(1f, .66f, .16f);
        static readonly Color Good = new Color(.30f, 1f, .59f);
        static readonly Color Cyan = new Color(.35f, .84f, 1f);
        const float GrabFrontMargin = .02f;

        internal readonly struct ClimbGuide
        {
            internal readonly Transform Approach, Exit;
            internal readonly BoxCollider Volume;
            internal readonly Vector3 Outward;
            internal readonly float Reach, BandLow, BandHigh;
            internal readonly bool RequiresApproach;

            internal ClimbGuide(LevelKitClimb route) : this(route.Approach, route.Exit, route.Volume, route.Outward,
                route.Reach, route.BandLow, route.BandHigh, true) { }

            internal ClimbGuide(MantlePoint point) : this(null, point.HasExit ? point.Exit : null, point.Volume,
                point.EntryNormal, point.Reach, point.HeightBandLow, point.HeightBandHigh, false) { }

            ClimbGuide(Transform approach, Transform exit, BoxCollider volume, Vector3 outward, float reach,
                float bandLow, float bandHigh, bool requiresApproach)
            {
                Approach = approach; Exit = exit; Volume = volume; Outward = outward;
                Reach = reach; BandLow = bandLow; BandHigh = bandHigh; RequiresApproach = requiresApproach;
            }
        }

        internal static IEnumerable<ClimbGuide> FindClimbs(GameObject piece)
        {
            foreach (var route in piece.GetComponentsInChildren<LevelKitClimb>())
                if (route.enabled && route.GetComponent<MantlePoint>() is not {enabled: true}) yield return new ClimbGuide(route);
            foreach (var point in piece.GetComponentsInChildren<MantlePoint>())
                if (point.enabled) yield return new ClimbGuide(point);
        }


        internal static void Colliders(GameObject piece, Matrix4x4 map, Color color, bool triggers)
        {
            foreach (var box in piece.GetComponentsInChildren<BoxCollider>())
            {
                if (!box.enabled || (!triggers && box.isTrigger)) continue;
                using (new Handles.DrawingScope(box.isTrigger ? Open : color, map * box.transform.localToWorldMatrix))
                    Handles.DrawWireCube(box.center, box.size);
            }
            foreach (var mesh in piece.GetComponentsInChildren<MeshCollider>())
                if (mesh.enabled && (triggers || !mesh.isTrigger))
                    MeshWire(mesh.sharedMesh, map * mesh.transform.localToWorldMatrix, mesh.isTrigger ? Open : color);
        }

        internal static void MeshWire(Mesh mesh, Matrix4x4 matrix, Color color)
        {
            if (mesh == null || !mesh.isReadable) return;
            var vertices = mesh.vertices;
            var triangles = mesh.triangles;
            var edges = new HashSet<(int, int)>();
            using (new Handles.DrawingScope(color, matrix))
                for (int i = 0; i < triangles.Length; i += 3)
                    for (int j = 0; j < 3; j++)
                    {
                        int a = triangles[i + j], b = triangles[i + (j + 1) % 3];
                        if (edges.Add(a < b ? (a, b) : (b, a))) Handles.DrawLine(vertices[a], vertices[b]);
                    }
        }

        internal static void PanelGrid(LevelKitPiece piece)
        {
            foreach (var filter in piece.GetComponentsInChildren<MeshFilter>())
            {
                if (filter.name != "Panels" || filter.sharedMesh == null) continue;
                Bounds mesh = filter.sharedMesh.bounds;
                const float inset = .006f;
                float x0 = mesh.min.x - inset, x1 = mesh.max.x + inset;
                float z0 = mesh.min.z - inset, z1 = mesh.max.z + inset;
                int nx = Mathf.CeilToInt((x1 - x0 - .001f) / LevelKitPiece.Pitch);
                int nz = Mathf.CeilToInt((z1 - z0 - .001f) / LevelKitPiece.Pitch);
                using (new Handles.DrawingScope(new Color(.25f, .77f, 1f, .7f), filter.transform.localToWorldMatrix))
                {
                    for (int i = 0; i <= nx; i++)
                    {
                        float x = Mathf.Min(x0 + i * LevelKitPiece.Pitch, x1);
                        Handles.DrawLine(new Vector3(x, .013f, z0), new Vector3(x, .013f, z1));
                    }
                    for (int i = 0; i <= nz; i++)
                    {
                        float z = Mathf.Min(z0 + i * LevelKitPiece.Pitch, z1);
                        Handles.DrawLine(new Vector3(x0, .013f, z), new Vector3(x1, .013f, z));
                    }
                }
            }
        }

        internal static void Opening(LevelKitPiece dimensions, Transform marker, Pose pose, Vector3 scale, Color color, string label)
        {
            var size = marker.GetComponent<LevelKitOpening>();
            Vector3 p = pose.position, f = pose.rotation * Vector3.forward, r = pose.rotation * Vector3.right;
            float w = (size != null ? size.Width : dimensions.Width) * .5f * scale.x;
            Vector3 h = pose.rotation * Vector3.up * (size != null ? size.Height : dimensions.Height) * scale.y;
            var l0 = p - r * w; var r0 = p + r * w;
            using (new Handles.DrawingScope(color))
            {
                if (dimensions.Uncovered)
                {
                    Handles.DrawAAPolyLine(2.5f, l0, r0);
                    Handles.Label(p + Vector3.up * .1f, label + " · uncovered");
                }
                else
                {
                    Handles.DrawAAPolyLine(2.5f, l0, l0 + h, r0 + h, r0, l0);
                    string name = size != null ? $"{label} · {size.Width:0.##} × {size.Height:0.##} m" : label;
                    Handles.Label(p + h + f * .05f, name);
                }
            }
        }

        internal static void RouteMarkers(LevelKitPiece piece, Matrix4x4 map, MovementProfile profile, bool guides, bool stances)
        {
            var markers = piece.transform.Find("Route Guides");
            if (markers == null) return;
            var center = markers.Find("Arc Center");
            var start = markers.Find("Start Tangent");
            using (new Handles.DrawingScope(Cyan))
            {
                if (guides && center != null && start != null && piece.GuideRadius > 0f)
                {
                    var pivot = map.MultiplyPoint3x4(center.position);
                    var radial = map.MultiplyPoint3x4(start.position) - pivot;
                    var up = map.MultiplyVector(piece.transform.up).normalized;
                    Handles.DrawWireArc(pivot, up, radial, piece.GuideSweep, radial.magnitude);
                    Handles.Label(pivot, $"Arc center · R{piece.GuideRadius:0.##} m · {piece.GuideSweep:0.#}°");
                    foreach (var name in new[] { "Start Tangent", "End Tangent" })
                    {
                        var tangent = markers.Find(name);
                        if (tangent == null) continue;
                        var point = map.MultiplyPoint3x4(tangent.position);
                        var dir = map.MultiplyVector(tangent.forward).normalized;
                        Handles.DrawDottedLine(pivot, point, 4f);
                        Handles.ArrowHandleCap(0, point, Quaternion.LookRotation(dir, up), .75f, EventType.Repaint);
                        Handles.Label(point, name);
                    }
                }
                foreach (Transform marker in markers)
                {
                    if (marker == center || marker == start || marker.name == "End Tangent") continue;
                    var point = map.MultiplyPoint3x4(marker.position);
                    if (guides) Handles.Label(point + Vector3.up * .09f, marker.name);
                    if (stances && profile != null && marker.name.StartsWith("Stance ", System.StringComparison.Ordinal))
                        Stances(point, map.MultiplyVector(marker.forward).normalized, profile);
                }
            }
        }

        internal static void Climb(ClimbGuide route, MovementProfile profile, bool guides, bool stances, Matrix4x4 map)
        {
            if (route.Exit == null || route.Volume == null || !route.Volume.enabled) return;
            var box = route.Volume;
            var transform = map * box.transform.localToWorldMatrix;
            var center = transform.MultiplyPoint3x4(box.center);
            var extents = box.size * .5f;
            var bounds = new Bounds(center, 2f * (Abs(transform.MultiplyVector(Vector3.right * extents.x)) +
                Abs(transform.MultiplyVector(Vector3.up * extents.y)) + Abs(transform.MultiplyVector(Vector3.forward * extents.z))));
            var outward = FlatNormal(map.MultiplyVector(route.Outward));
            var exit = map.MultiplyPoint3x4(route.Exit.position);
            if (guides)
            using (new Handles.DrawingScope(Open))
            {
                float low = exit.y - route.BandHigh, high = exit.y - route.BandLow;
                DrawGrabVolume(bounds, outward, route.Reach, low, high);
                Handles.Label(new Vector3(center.x, high, center.z), "Grab band (feet)");
                Handles.ArrowHandleCap(0, center, Quaternion.LookRotation(outward), Mathf.Max(.15f, route.Reach), EventType.Repaint);
            }
            using (new Handles.DrawingScope(Good))
            {
                if (guides)
                {
                    Handles.Label(exit + Vector3.up * .18f, "Mantle exit");
                    if (profile != null && !stances) Capsule(exit, outward, profile.standHeight, profile.bodyRadius, Good);
                }
                if (stances && profile != null) Stances(exit, outward, profile);
                if (route.Approach != null)
                {
                    var approach = map.MultiplyPoint3x4(route.Approach.position);
                    if (guides)
                    {
                        Handles.DrawDottedLine(approach, exit, 4f);
                        Handles.Label(approach + Vector3.up * .18f, "Approach");
                        if (profile != null && !stances) Capsule(approach, outward, profile.standHeight, profile.bodyRadius, Good);
                    }
                    if (stances && profile != null) Stances(approach, outward, profile);
                }
            }
        }

        static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

        static Vector3 FlatNormal(Vector3 normal)
        {
            normal.y = 0f;
            return normal.sqrMagnitude < .001f ? Vector3.forward : normal.normalized;
        }

        internal static bool WithinGrabFootprint(Bounds bounds, Vector3 outward, float reach, Vector3 feet)
        {
            var fromBounds = feet - bounds.ClosestPoint(feet);
            fromBounds.y = 0f;
            return Vector3.Dot(fromBounds, outward) >= GrabFrontMargin && fromBounds.sqrMagnitude <= reach * reach && reach >= 0f;
        }

        static void DrawGrabVolume(Bounds bounds, Vector3 outward, float reach, float low, float high)
        {
            if (reach <= GrabFrontMargin || high < low) return;
            // MantlePoint uses the nearest point on the world AABB. Along an edge the allowed
            // offsets form a strip; around a corner they form a clipped circular sector.
            var min = bounds.min; var max = bounds.max;
            var corners = new[]{new Vector3(max.x,0,max.z), new Vector3(min.x,0,max.z),
                new Vector3(min.x,0,min.z), new Vector3(max.x,0,min.z)};
            var normals = new[]{Vector3.forward, Vector3.left, Vector3.back, Vector3.right};
            float head = Mathf.Atan2(outward.z, outward.x) * Mathf.Rad2Deg;
            float halfSweep = Mathf.Acos(GrabFrontMargin / reach) * Mathf.Rad2Deg;
            for (int i = 0; i < corners.Length; i++)
            {
                var a = corners[i]; var b = corners[(i + 1) % 4]; var n = normals[i];
                float front = Vector3.Dot(outward, n);
                if (front * reach > GrabFrontMargin)
                {
                    var first = n * (GrabFrontMargin / front);
                    var outer = n * reach;
                    DrawBand(new[]{a + first, b + first, b + outer, a + outer}, low, high);
                }
                float start = i * 90f, mid = start + 45f;
                float localHeading = mid + Mathf.DeltaAngle(mid, head);
                float from = Mathf.Max(start, localHeading - halfSweep);
                float to = Mathf.Min(start + 90f, localHeading + halfSweep);
                if (from >= to) continue;
                const int samples = 9;
                var arc = new Vector3[2 * samples];
                for (int j = 0; j < samples; j++)
                {
                    float angle = Mathf.Lerp(from, to, (float)j / (samples - 1)) * Mathf.Deg2Rad;
                    var d = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
                    arc[j] = a + d * reach;
                    arc[arc.Length - j - 1] = a + d * Mathf.Min(reach, GrabFrontMargin / Vector3.Dot(outward, d));
                }
                DrawBand(arc, low, high);
            }
        }

        static void DrawBand(Vector3[] ring, float low, float high)
        {
            for (int i = 0; i < ring.Length; i++)
            {
                var a = ring[i]; var b = ring[(i + 1) % ring.Length];
                a.y = b.y = low; Handles.DrawLine(a, b);
                a.y = b.y = high; Handles.DrawLine(a, b);
            }
            for (int i = 0; i < ring.Length; i += ring.Length / 2)
            {
                var a = ring[i]; var b = a;
                a.y = low; b.y = high; Handles.DrawLine(a, b);
            }
        }

        internal static void Stances(Vector3 p, Vector3 axis, MovementProfile profile)
        {
            Capsule(p, axis, profile.standHeight, profile.bodyRadius, Good);
            Capsule(p, axis, profile.crouchHeight, profile.bodyRadius, Cyan);
            Capsule(p, axis, profile.proneHeight, profile.bodyRadius, Open);
            using (new Handles.DrawingScope(Good))
                Handles.DrawWireDisc(p + Vector3.up * profile.eyeStand, Vector3.up, .1f);
        }

        static void Capsule(Vector3 feet, Vector3 axis, float height, float radius, Color color)
        {
            Vector3 a = feet + Vector3.up * radius, b = feet + Vector3.up * (height - radius);
            var r = Vector3.Cross(Vector3.up, axis).normalized;
            using (new Handles.DrawingScope(color))
            {
                foreach (Vector3 side in new[] { axis, r })
                {
                    Handles.DrawLine(a + side * radius, b + side * radius);
                    Handles.DrawLine(a - side * radius, b - side * radius);
                    Vector3 normal = Vector3.Cross(side, Vector3.up);
                    Handles.DrawWireArc(b, normal, side, 180, radius);
                    Handles.DrawWireArc(a, -normal, side, 180, radius);
                }
            }
        }

        internal static IEnumerable<string> Clearance(ClimbGuide route, MovementProfile profile, Scene scene)
        {
            if ((route.RequiresApproach && route.Approach == null) || route.Exit == null || route.Volume == null ||
                !route.Volume.isTrigger || !route.Volume.enabled)
            {
                yield return route.RequiresApproach ? "Climb needs an approach, an exit and an enabled trigger." : "Climb needs an authored exit and an enabled trigger.";
                yield break;
            }
            Physics.SyncTransforms();
            var physics = scene.GetPhysicsScene();
            if (!physics.IsValid()) yield break;
            Vector3 exit = route.Exit.position;
            if (route.Approach != null)
            {
                Vector3 approach = route.Approach.position;
                float rise = exit.y - approach.y;
                if (rise < route.BandLow || rise > route.BandHigh || !WithinGrabFootprint(route.Volume.bounds, FlatNormal(route.Outward), route.Reach, approach))
                    yield return "Marked approach is outside the grab side, reach or feet-height band.";
                if (!Supported(physics, approach)) yield return "No walkable surface immediately below the marked approach.";
                if (profile != null && Blocked(physics, approach, profile)) yield return "Standing capsule intersects geometry at the approach.";
            }
            if (!Supported(physics, exit)) yield return "No walkable surface immediately below the mantle exit.";
            if (profile != null && Blocked(physics, exit, profile)) yield return "Standing capsule intersects geometry at the mantle exit.";
        }

        static bool Supported(PhysicsScene physics, Vector3 p) => physics.Raycast(p + Vector3.up * .04f, Vector3.down,
            out var floor, .14f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && floor.normal.y > .9f;

        internal static bool Blocked(PhysicsScene physics, Vector3 p, MovementProfile profile)
        {
            if (!physics.IsValid()) return false;
            float r = profile.bodyRadius;
            p += Vector3.up * .025f;
            Collider[] buffer = new Collider[16];
            int count = physics.OverlapCapsule(p + Vector3.up * r, p + Vector3.up * (profile.standHeight - r), r,
                buffer, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (buffer[i].GetComponentInParent<PlayerMotor>() == null) return true;
            return count == buffer.Length;
        }
    }
}
