using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using ActionAdventure.TowerAuthoring;

namespace ActionAdventure.EditorTools.TowerAuthoring
{
    internal sealed class TowerCablePlan
    {
        internal CableSpec spec;
        internal TowerCableProfile profile;
        internal string from, to;
        internal Vector3[] points;
        internal float length;
        internal GameObject root;
    }

    internal sealed class TowerSocketRef
    {
        internal string key;
        internal TowerPose pose;
        internal string kind;
        internal Vector3 position;
    }

    /// <summary>
    /// Resolves, validates, proposes and bakes cable runs. Endpoints are socket addresses; the proposal
    /// is seeded from the section seed and each run's own id, so the same inputs give the same layout.
    /// </summary>
    internal static class TowerCableService
    {
        const float SocketTolerance = 0.002f;

        internal static List<TowerSocketRef> Sockets(TowerResolved section)
        {
            var result = new List<TowerSocketRef>();
            foreach (var pose in section.poses.Values)
            {
                foreach (var mount in pose.part.mounts ?? Array.Empty<TowerMount>())
                {
                    var node = pose.part.prefab.transform.Find("Mounts/" + mount.id);
                    if (node == null) continue;
                    result.Add(new TowerSocketRef
                    {
                        key = pose.module.id + ":" + mount.id,
                        pose = pose,
                        kind = mount.kind,
                        position = pose.World(node.position)
                    });
                }
            }
            result.Sort((a, b) => string.CompareOrdinal(a.key, b.key));
            return result;
        }

        internal static bool TrySocket(TowerResolved section, string key, List<TowerSocketRef> sockets, out TowerSocketRef socket)
        {
            socket = sockets.FirstOrDefault(s => s.key == key);
            return socket != null;
        }

        internal static List<TowerCablePlan> Collect(TowerResolved section, TowerReport report, List<TowerSocketRef> sockets = null)
        {
            sockets = sockets ?? Sockets(section);
            var plans = new List<TowerCablePlan>();
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var solids = TowerSectionService.Solids(section);
            var catalog = section.catalog;
            var profiles = (catalog.cableProfiles ?? Array.Empty<TowerCableProfile>()).Where(p => p != null).GroupBy(p => p.profileId).ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
            var usedByModule = new Dictionary<string, float>(StringComparer.Ordinal);

            foreach (var spec in section.recipe.cables ?? new List<CableSpec>())
            {
                if (spec == null || !TowerSectionService.IsId(spec.id) || !ids.Add(spec.id))
                {
                    report.Error("cable-id", spec?.id, "cables.id", "Cable IDs must be unique lowercase identifiers.");
                    continue;
                }
                if (!profiles.TryGetValue(spec.profile ?? "", out var profile))
                {
                    report.Error("unknown-cable-profile", spec.id, "cables.profile", "Unknown cable profile: " + spec.profile);
                    continue;
                }
                var from = spec.from;
                var to = spec.to;
                if (spec.auto && !spec.pinned && (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to)))
                    Propose(section, spec, profile, sockets, ref from, ref to, usedByModule);
                if (!TowerSectionService.Address(from, out _, out _) || !TowerSectionService.Address(to, out _, out _))
                {
                    report.Error("cable-endpoint", spec.id, "cables.from/to", "A run needs two module:socket anchors.");
                    continue;
                }
                if (from == to)
                {
                    report.Error("cable-endpoint", spec.id, "cables.from/to", "A run needs two different anchors.");
                    continue;
                }
                if (!TrySocket(section, from, sockets, out var a) || !TrySocket(section, to, sockets, out var b))
                {
                    var missing = !TrySocket(section, from, sockets, out _) ? from : to;
                    report.Error("broken-cable-anchor", spec.id, "cables.from/to", "Anchor is not an authored socket: " + missing);
                    continue;
                }
                var seed = spec.seed ?? Hash(section.recipe.seed, spec.id);
                var points = TowerCableGeometry.Sample(profile, a.position, b.position, seed);
                var length = PathLength(points);
                if (length > profile.maxSpanM + .001f)
                    report.Error("cable-span", spec.id, "cables.profile", $"Span {length:0.00} m exceeds profile limit {profile.maxSpanM:0.00} m.");
                var plan = new TowerCablePlan { spec = spec, profile = profile, from = from, to = to, points = points, length = length };
                CheckClearance(plan, solids, report);
                CheckAttachments(plan, spec, catalog, report);
                var owner = a.pose.module.id;
                usedByModule.TryGetValue(owner, out var used);
                usedByModule[owner] = used + length;
                plans.Add(plan);
            }

            foreach (var pair in usedByModule)
            {
                if (!section.poses.TryGetValue(pair.Key, out var pose)) continue;
                var span = Mathf.Max(pose.part.occupied.size.x, pose.part.occupied.size.z);
                var profile = plans.FirstOrDefault(p => p.from.StartsWith(pair.Key + ":", StringComparison.Ordinal))?.profile;
                if (profile == null) continue;
                var budget = profile.budgetPerMetre * Mathf.Max(0.5f, span) * 1.2f;
                if (pair.Value > budget)
                    report.Error("cable-density", pair.Key, "cables", $"Visible cable length {pair.Value:0.0} m exceeds the capped density {budget:0.0} m for this module.");
            }
            return plans;
        }

        static void Propose(TowerResolved section, CableSpec spec, TowerCableProfile profile, List<TowerSocketRef> sockets,
            ref string from, ref string to, Dictionary<string, float> usedByModule)
        {
            var candidates = sockets.Where(s => s.kind == "wall" || s.kind == "ceiling" || s.kind == "tray").ToList();
            var groups = candidates.GroupBy(s => s.pose.module.id).ToDictionary(g => g.Key, g => g.ToList(), StringComparer.Ordinal);
            var ordered = groups.Keys.OrderBy(k => Stable(section.recipe.seed, spec.id + k)).ToList();
            foreach (var module in ordered)
            {
                var list = groups[module];
                var pair = PickPair(profile.family, list);
                if (pair == null) continue;
                var length = (pair[0].position - pair[1].position).magnitude;
                usedByModule.TryGetValue(module, out var used);
                if (used + length > profile.budgetPerMetre * Mathf.Max(0.5f, section.poses[module].part.occupied.size.z))
                    continue;
                from = pair[0].key;
                to = pair[1].key;
                return;
            }
        }

        static List<TowerSocketRef> PickPair(TowerCableFamily family, List<TowerSocketRef> list)
        {
            if (family == TowerCableFamily.TrayBend)
            {
                var ceiling = list.Where(s => s.kind == "ceiling").ToList();
                return ceiling.Count >= 2 ? new List<TowerSocketRef> { ceiling[0], ceiling[1] } : null;
            }
            if (family == TowerCableFamily.ReturnLoop)
            {
                var wall = list.Where(s => s.kind == "wall").ToList();
                var left = wall.Where(s => s.position.x < s.pose.position.x - .05f).ToList();
                var sameSide = left.Count >= 2 ? left : wall;
                return sameSide.Count >= 2 ? new List<TowerSocketRef> { sameSide[0], sameSide[1] } : null;
            }
            var all = list.Where(s => s.kind == "wall").ToList();
            if (all.Count < 2) return null;
            var sideA = all.FirstOrDefault(s => s.position.x < s.pose.position.x - .05f);
            var sideB = all.FirstOrDefault(s => s.position.x > s.pose.position.x + .05f);
            if (sideA != null && sideB != null) return new List<TowerSocketRef> { sideA, sideB };
            return new List<TowerSocketRef> { all[0], all[1] };
        }

        static void CheckClearance(TowerCablePlan plan, List<(Bounds box, string source)> solids, TowerReport report)
        {
            var radius = plan.profile.radius;
            var first = plan.points[0];
            var last = plan.points[plan.points.Length - 1];
            for (int i = 1; i < plan.points.Length - 1; i++)
            {
                var point = plan.points[i];
                // Anchors are authored brackets; the cable legitimately meets their geometry.
                if ((point - first).magnitude < .45f || (point - last).magnitude < .45f) continue;
                foreach (var solid in solids)
                {
                    var expanded = new Bounds(solid.box.center, solid.box.size + Vector3.one * radius * 2f);
                    if (expanded.Contains(point))
                    {
                        report.Error("cable-intersects-structure", plan.spec.id, "cables", "Cable passes through " + solid.source + ".");
                        return;
                    }
                }
            }
        }

        static void CheckAttachments(TowerCablePlan plan, CableSpec spec, TowerSectionCatalog catalog, TowerReport report)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var attachment in spec.attachments ?? new List<CableAttachmentSpec>())
            {
                if (attachment == null || !TowerSectionService.IsId(attachment.id) || !seen.Add(attachment.id))
                {
                    report.Error("cable-attachment", spec.id, "cables.attachments.id", "Attachment IDs must be unique lowercase identifiers.");
                    continue;
                }
                if (attachment.t < 0f || attachment.t > 1f)
                    report.Error("cable-attachment", attachment.id, "cables.attachments.t", "Attachment t must be within 0..1.");
                if (attachment.kind != "hanging-box")
                    report.Error("cable-attachment", attachment.id, "cables.attachments.kind", "Only hanging-box attachments are supported.");
                if (catalog.hangingBox == null)
                    report.Error("cable-attachment", attachment.id, "cables.attachments", "Catalog has no hanging-box prefab.");
                else if (catalog.hangingBox.transform.Find("Connector") == null)
                    report.Error("cable-attachment", attachment.id, "cables.attachments", "Hanging box prefab must expose a Connector socket.");
                var point = TowerCableGeometry.PointAt(plan.points, attachment.t);
                if (point.y - 0.36f < catalog.movement.standHeight + 0.04f)
                    report.Error("cable-clearance", attachment.id, "cables.attachments.t", "Hanging box intrudes into standing headroom.");
            }
        }

        internal static void Build(TowerResolved section, List<TowerCablePlan> plans, GameObject parent, TowerReport report)
        {
            if (plans.Count == 0) return;
            var cableRoot = new GameObject("Cables");
            cableRoot.transform.SetParent(parent.transform, false);
            var material = section.catalog.cableMaterial;
            EnsureFolder(TowerRecipeIO.MeshDir(section.recipe.sectionId));
            foreach (var plan in plans)
            {
                var root = new GameObject(plan.spec.id);
                root.transform.SetParent(cableRoot.transform, false);
                var run = root.AddComponent<TowerCableRun>();
                run.runId = plan.spec.id;
                run.profileId = plan.profile.profileId;
                run.fromSocket = plan.from;
                run.toSocket = plan.to;
                run.pinned = plan.spec.pinned;
                run.seed = plan.spec.seed ?? Hash(section.recipe.seed, plan.spec.id);
                run.localPath = plan.points;

                var mesh = TowerCableGeometry.BuildTube(plan.points, plan.profile.radius);
                mesh.name = plan.spec.id;
                var path = TowerRecipeIO.MeshDir(section.recipe.sectionId) + "/" + plan.spec.id + ".asset";
                var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if (existing == null)
                {
                    AssetDatabase.CreateAsset(mesh, path);
                    mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                }
                else
                {
                    existing.Clear();
                    existing.SetVertices(new List<Vector3>(mesh.vertices));
                    existing.SetNormals(new List<Vector3>(mesh.normals));
                    existing.SetUVs(0, new List<Vector2>(mesh.uv));
                    existing.SetTriangles(mesh.triangles, 0);
                    existing.RecalculateBounds();
                    EditorUtility.SetDirty(existing);
                    UnityEngine.Object.DestroyImmediate(mesh);
                    mesh = existing;
                }
                var filter = root.AddComponent<MeshFilter>();
                filter.sharedMesh = mesh;
                var renderer = root.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
#if UNITY_EDITOR
                GameObjectUtility.SetStaticEditorFlags(root, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
#endif

                var attachments = new List<TowerCableAttachment>();
                foreach (var spec in plan.spec.attachments ?? new List<CableAttachmentSpec>())
                {
                    if (section.catalog.hangingBox == null) continue;
                    var instance = (GameObject)PrefabUtility.InstantiatePrefab(section.catalog.hangingBox, root.transform);
                    if (instance == null) continue;
                    var connector = instance.transform.Find("Connector");
                    var offset = connector == null ? Vector3.zero : connector.localPosition;
                    var point = TowerCableGeometry.PointAt(plan.points, spec.t);
                    instance.transform.localPosition = point - offset;
                    instance.transform.localRotation = Quaternion.identity;
                    instance.name = spec.id;
                    attachments.Add(new TowerCableAttachment { id = spec.id, prefab = section.catalog.hangingBox, t = spec.t, instance = instance.transform });
                }
                run.attachments = attachments.ToArray();
                plan.root = root;
            }
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = System.IO.Path.GetDirectoryName(path)?.Replace('\\', '/');
            var leaf = System.IO.Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }

        static float PathLength(Vector3[] points)
        {
            float length = 0f;
            for (int i = 1; i < points.Length; i++) length += Vector3.Distance(points[i - 1], points[i]);
            return length;
        }

        internal static int Hash(int seed, string text)
        {
            unchecked
            {
                var value = seed;
                for (int i = 0; i < text.Length; i++) value = value * 31 + text[i];
                return value;
            }
        }

        static int Stable(int seed, string text) { return Hash(seed, text) & 0x7fffffff; }
    }
}
