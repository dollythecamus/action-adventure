using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using ActionAdventure.TowerAuthoring;

namespace ActionAdventure.EditorTools.TowerAuthoring
{
    internal sealed class TowerReport
    {
        public bool ok => diagnostics.Count == 0;
        public string command, revision, section, catalog;
        public int catalogRevision, builderVersion = 1;
        public int seed;
        public float standHeight, bodyRadius;
        public int cableCount, lightCount, emissiveCount;
        public float cableLength;
        public Dictionary<string, int> fixtureCounts;
        public readonly List<object> placements = new List<object>();
        public readonly List<object> diagnostics = new List<object>();
        public readonly List<string> outputs = new List<string>();
        public object description;
        internal void Error(string code, string id, string field, string message) =>
            diagnostics.Add(new { severity = "error", section, id, field, code, message });
    }

    internal sealed class TowerResolved
    {
        internal TowerRecipe recipe;
        internal TowerSectionCatalog catalog;
        internal readonly Dictionary<string, TowerPose> poses = new Dictionary<string, TowerPose>(StringComparer.Ordinal);
        internal readonly Dictionary<string, TowerEndpoint> ports = new Dictionary<string, TowerEndpoint>(StringComparer.Ordinal);
        internal readonly List<TowerPath> paths = new List<TowerPath>();
        internal readonly List<TowerSocketRef> sockets = new List<TowerSocketRef>();
        internal readonly List<TowerCablePlan> cablePlans = new List<TowerCablePlan>();
    }

    internal sealed class TowerPose
    {
        internal ModuleSpec module;
        internal TowerPartDefinition part;
        internal Vector3 position;
        internal int yaw;
        internal Quaternion Rotation => Quaternion.Euler(0, yaw, 0);
        internal Vector3 World(Vector3 point) => position + Rotation * point;
        internal bool HasSocket(string id) => part.mounts.Any(x => x.id == id) || part.ports.Any(x => x.id == id);
    }

    internal sealed class TowerEndpoint
    {
        internal TowerPose pose;
        internal TowerPort port;
        internal Vector3 position;
        internal int yaw;
    }

    internal sealed class TowerPath
    {
        internal string from, to, role;
        internal Vector3[] points;
    }

    internal static class TowerSectionService
    {
        const float Coincidence = .002f;
        static readonly Regex IdPattern = new Regex("^[a-z][a-z0-9-]{0,63}\\z", RegexOptions.CultureInvariant);
        internal static bool IsId(string id) => id != null && IdPattern.IsMatch(id);
        internal static int NormalYaw(int yaw) => ((yaw % 360) + 360) % 360;
        static bool IsYaw(int yaw) => yaw % 90 == 0;
        static bool Finite(float n) => !float.IsNaN(n) && !float.IsInfinity(n);
        static bool VectorOk(float[] vector, int length) => vector != null && vector.Length == length && vector.All(n => Finite(n) && Mathf.Abs(n) <= 200);
        static bool ValidPoint(Vector3 p) => Finite(p.x) && Finite(p.y) && Finite(p.z) && p.sqrMagnitude <= 160000;
        static bool Close(Vector3 a, Vector3 b) => (a - b).sqrMagnitude < Coincidence * Coincidence;
        static string Key(string instance, string port) => instance + ":" + port;
        internal static bool Address(string key, out string instance, out string socket)
        {
            var bits = (key ?? "").Split(':');
            instance = bits[0]; socket = bits.Length == 2 ? bits[1] : null;
            return bits.Length == 2 && IsId(instance) && IsId(socket);
        }

        internal static TowerSectionCatalog LoadCatalog()
        {
            TowerRecipeIO.CheckLinks(TowerRecipeIO.Catalog);
            return AssetDatabase.LoadAssetAtPath<TowerSectionCatalog>(TowerRecipeIO.Catalog)
                ?? throw new InvalidOperationException("Fixture catalog missing. Use Create Validation Section once.");
        }

        internal static TowerReport Run(string command, string path = null, string expected = null, string target = null,
            string svg = null, bool createOnly = false, bool openTarget = false)
        {
            var report = new TowerReport { command = command };
            try
            {
                if (!(new[] { "describe", "validate", "preview", "build", "export" }).Contains(command))
                    throw new ArgumentException("Expected describe, validate, preview, build or export.");
                if (command == "describe")
                {
                    Describe(LoadCatalog(), report);
                    return report;
                }
                var section = TowerRecipeIO.SectionForRecipe(path);
                if (section == null) throw new IOException("Recipe path is not a registered section recipe.");
                if (target != null && target != section.scene)
                    throw new InvalidOperationException("Target must be " + section.scene);
                var loaded = TowerRecipeIO.Load(path);
                report.revision = loaded.revision;
                if (expected == null || expected != loaded.revision)
                {
                    report.Error("stale-revision", null, "revision", "Expected the SHA-256 of the exact recipe bytes on disk.");
                    return report;
                }
                var resolved = Evaluate(loaded.json, report);
                if (!report.ok) return report;
                if (target != null || command == "build")
                    TowerSceneBuild.CheckOrBuild(resolved, report, target, path, createOnly, openTarget, command == "build");
                if (report.ok && (command == "export" || svg != null && command == "preview"))
                {
                    TowerRecipeIO.Output(svg, ".svg", Blueprint(resolved));
                    report.outputs.Add(svg);
                }
            }
            catch (Exception ex) { report.Error("operation-failed", null, null, ex.Message); }
            return report;
        }

        internal static TowerResolved Evaluate(string json, TowerReport report, HashSet<string> seamStack = null)
        {
            var recipe = TowerRecipeIO.Parse(json);
            report.section = recipe.sectionId;
            report.seed = recipe.seed;
            if (recipe.schemaVersion != 1 && recipe.schemaVersion != 2)
                report.Error("schema-version", null, "schemaVersion", "Only schema versions 1 and 2 are supported.");
            if (TowerRecipeIO.SectionById(recipe.sectionId) == null || !IsId(recipe.bandId) || string.IsNullOrWhiteSpace(recipe.purpose))
                report.Error("section-scope", null, "sectionId/bandId/purpose", "Only registered sections are enabled; band ID and purpose are required.");
            if (!VectorOk(recipe.originM, 3) || !IsYaw(recipe.yawDeg) || !VectorOk(recipe.boundsM, 6)
                || Enumerable.Range(0, 3).Any(i => recipe.boundsM[i] >= recipe.boundsM[i + 3]))
                report.Error("section-pose", null, "originM/yawDeg/boundsM", "Expected bounded metre arrays, increasing bounds and orthogonal yaw.");
            if (recipe.modules.Count == 0 || recipe.modules.Count > 64 || recipe.routes.Count > 128)
                report.Error("section-size", null, "modules/routes", "Expected 1–64 modules and at most 128 routes.");
            if (!report.ok) return null;
            var catalog = LoadCatalog();
            var resolved = new TowerResolved { recipe = recipe, catalog = catalog };
            Describe(catalog, report, false);
            if (catalog.catalogId != recipe.catalogId || catalog.revision != recipe.catalogRevision || catalog.style?.styleId != recipe.styleId)
                report.Error("catalog-pin", null, "catalogId/catalogRevision/styleId", "Recipe does not match the installed catalog and style.");
            if (catalog.movement == null || !Finite(report.standHeight) || !Finite(report.bodyRadius) ||
                report.bodyRadius <= 0 || report.standHeight < report.bodyRadius * 2)
                report.Error("movement-profile", null, "movement", "Missing or invalid standing capsule in MovementProfile.");
            if (catalog.style == null || catalog.style.body == null || catalog.style.panel == null || catalog.style.alternatePanel == null ||
                catalog.style.trim == null || catalog.style.metal == null || !Finite(catalog.style.baselineWidth) || catalog.style.baselineWidth <= 0)
                report.Error("style", null, "styleId", "Catalog style must provide its material family and corridor baseline.");
            if (catalog.alertProfile == null || catalog.cableMaterial == null || catalog.hangingBox == null ||
                (catalog.cableProfiles == null || catalog.cableProfiles.Length == 0))
                report.Error("catalog-content", null, "catalog", "Catalog must provide an alert profile, cable material, hanging box and cable profiles.");
            if (!report.ok) return resolved;
            var definitions = Definitions(catalog, report);
            var modules = new Dictionary<string, ModuleSpec>(StringComparer.Ordinal);
            foreach (var module in recipe.modules)
            {
                if (!IsId(module.id)) report.Error("missing-id", module.id, "id", "Module ID must be a nonempty lowercase identifier.");
                else if (!modules.TryAdd(module.id, module)) report.Error("duplicate-id", module.id, "id", "Module ID is not unique.");
                if (!IsId(module.part) || !definitions.ContainsKey(module.part)) report.Error("unknown-part", module.id, "part", "Unknown catalog ID: " + module.part);
                if (module.attach == null ? !VectorOk(module.atM, 3) || !module.yawDeg.HasValue || !IsYaw(module.yawDeg.Value)
                    : module.atM != null || module.yawDeg.HasValue || !IsId(module.attach.port) || !Address(module.attach.to, out _, out _))
                    report.Error("placement-pose", module.id, "attach/atM/yawDeg", "Use one named attachment or an absolute position and orthogonal yaw.");
            }
            if (!report.ok) return resolved;
            var visiting = new HashSet<string>(StringComparer.Ordinal);
            var failed = new HashSet<string>(StringComparer.Ordinal);
            var origin = TowerRecipeIO.Vector(recipe.originM);
            var frameYaw = NormalYaw(recipe.yawDeg);
            var frame = Quaternion.Euler(0, frameYaw, 0);
            foreach (var module in recipe.modules) Resolve(module);
            foreach (var module in recipe.modules)
            {
                if (!resolved.poses.TryGetValue(module.id, out var pose)) continue;
                var sockets = pose.part.mounts.Select(m =>
                {
                    var t = pose.part.prefab.transform.Find("Mounts/" + m.id);
                    return new { m.id, m.kind, atM = TowerRecipeIO.Array(pose.World(t.position)), normal = TowerRecipeIO.Array(pose.Rotation * t.forward) };
                }).ToArray();
                var ports = pose.part.ports.Select(p =>
                {
                    var end = resolved.ports[Key(module.id, p.id)];
                    return new { p.id, p.kind, p.width, p.height, p.internalOnly, atM = TowerRecipeIO.Array(end.position), yawDeg = end.yaw };
                }).ToArray();
                report.placements.Add(new { module.id, module.part, atM = TowerRecipeIO.Array(pose.position), yawDeg = pose.yaw, ports, sockets });
                var local = Quaternion.Inverse(frame) * (pose.position - origin);
                var occupied = Aabb(pose.part.occupied, Matrix4x4.TRS(local, Quaternion.Euler(0, pose.yaw - frameYaw, 0), Vector3.one));
                if (Enumerable.Range(0, 3).Any(i => occupied.min[i] < recipe.boundsM[i] - Coincidence || occupied.max[i] > recipe.boundsM[i + 3] + Coincidence))
                    report.Error("section-bounds", module.id, "boundsM", "Module exceeds the section bounds.");
            }
            CheckLocks(resolved, report);
            if (report.ok)
            {
                CheckRoutes(resolved, report);
                CheckGeometry(resolved, report);
                CheckMantles(resolved, report);
                if (report.ok)
                {
                    resolved.sockets.AddRange(TowerCableService.Sockets(resolved));
                    resolved.cablePlans.AddRange(TowerCableService.Collect(resolved, report, resolved.sockets));
                    report.cableCount = resolved.cablePlans.Count;
                    report.cableLength = resolved.cablePlans.Sum(p => p.length);
                }
                CheckJoins(resolved, report, seamStack ?? new HashSet<string>(StringComparer.Ordinal));
                CheckMarkers(resolved, report);
            }
            return resolved;

            TowerPose Resolve(ModuleSpec module)
            {
                if (resolved.poses.TryGetValue(module.id, out var existing)) return existing;
                if (failed.Contains(module.id)) return null;
                if (!visiting.Add(module.id))
                {
                    report.Error("attachment-cycle", module.id, "attach.to", "Attachment graph contains a cycle.");
                    return null;
                }
                var part = definitions[module.part];
                var pose = new TowerPose { module = module, part = part };
                if (module.attach == null)
                {
                    pose.position = origin + frame * TowerRecipeIO.Vector(module.atM);
                    pose.yaw = NormalYaw(NormalYaw(module.yawDeg.Value) + frameYaw);
                }
                else
                {
                    Address(module.attach.to, out var otherId, out _);
                    var own = part.ports.FirstOrDefault(x => x.id == module.attach.port && !x.internalOnly);
                    if (own == null || !modules.TryGetValue(otherId, out var other) || Resolve(other) == null ||
                        !resolved.ports.TryGetValue(module.attach.to, out var peer) || peer.port.internalOnly)
                    {
                        report.Error("missing-port", module.id, "attach", "Cannot resolve external named attachment " + module.attach.to);
                        failed.Add(module.id);
                        visiting.Remove(module.id);
                        return null;
                    }
                    var tr = PortTransform(part, own.id);
                    pose.yaw = NormalYaw(peer.yaw + 180 - Yaw(tr));
                    pose.position = peer.position - pose.Rotation * tr.position;
                }
                resolved.poses.Add(module.id, pose);
                foreach (var port in part.ports)
                {
                    var t = PortTransform(part, port.id);
                    resolved.ports.Add(Key(module.id, port.id), new TowerEndpoint { pose = pose, port = port, position = pose.World(t.position), yaw = NormalYaw(pose.yaw + Yaw(t)) });
                }
                visiting.Remove(module.id);
                return pose;
            }
        }

        static Transform PortTransform(TowerPartDefinition part, string port) => part.prefab.transform.Find("Ports/" + port);
        static int Yaw(Transform t) => Mathf.RoundToInt(t.eulerAngles.y / 90f) * 90;

        static Dictionary<string, TowerPartDefinition> Definitions(TowerSectionCatalog catalog, TowerReport report)
        {
            var result = new Dictionary<string, TowerPartDefinition>(StringComparer.Ordinal);
            foreach (var part in catalog.parts ?? Array.Empty<TowerPartDefinition>())
            {
                if (part == null || !IsId(part.id) || !result.TryAdd(part.id, part))
                {
                    report.Error("catalog-id", part?.id, "parts", "Part IDs must be unique lowercase identifiers.");
                    continue;
                }
                var path = AssetDatabase.GetAssetPath(part.prefab);
                if (path != TowerRecipeIO.Base + "/Fixtures/" + part.id + ".prefab" ||
                    !PrefabUtility.IsPartOfPrefabAsset(part.prefab) || AssetDatabase.GetAssetDependencyHash(path).ToString() != part.dependencyHash)
                {
                    report.Error("prefab-pin", part.id, "prefab", "Missing linked prefab or content changed without an updated catalog pin.");
                    continue;
                }
                TowerRecipeIO.CheckLinks(path);
                var root = part.prefab.transform;
                if (!Close(root.position, Vector3.zero) || Quaternion.Angle(root.rotation, Quaternion.identity) > .01f || !Close(root.localScale, Vector3.one)
                    || !ValidPoint(part.occupied.center) || !ValidPoint(part.occupied.size) || part.occupied.size.x <= 0 || part.occupied.size.y <= 0 || part.occupied.size.z <= 0)
                    report.Error("prefab-origin", part.id, "prefab", "Prefabs require identity root and finite occupied bounds.");
                var ids = new HashSet<string>(StringComparer.Ordinal);
                foreach (var port in part.ports ?? Array.Empty<TowerPort>())
                {
                    var t = port != null && IsId(port.id) ? PortTransform(part, port.id) : null;
                    if (t == null || !ids.Add(port.id) || !ValidPoint(t.position) || Quaternion.Angle(t.rotation, Quaternion.Euler(0, Yaw(t), 0)) > .01f ||
                        port.kind != "walk" || !Finite(port.width) || !Finite(port.height) || port.width <= 0 || port.height <= 0)
                        report.Error("catalog-port", part.id, "ports", "Missing, duplicate or invalid walk port: " + port?.id);
                }
                var connected = new HashSet<string>(StringComparer.Ordinal);
                foreach (var lane in part.lanes ?? Array.Empty<TowerLane>())
                {
                    if (lane == null || !ids.Contains(lane.from) || !ids.Contains(lane.to) || lane.from == lane.to || lane.via == null || lane.via.Any(p => !ValidPoint(p)))
                        report.Error("catalog-lane", part.id, "lanes", "A path must name two distinct ports and finite waypoints.");
                    else { connected.Add(lane.from); connected.Add(lane.to); }
                }
                if (ids.Count < 2 || !ids.SetEquals(connected)) report.Error("catalog-lane", part.id, "lanes", "Every port must join an internal path.");
                if (part.mounts == null) report.Error("catalog-mount", part.id, "mounts", "Mount list missing.");
                foreach (var mount in part.mounts ?? Array.Empty<TowerMount>())
                    if (mount == null || !IsId(mount.id) || !ids.Add(mount.id) || root.Find("Mounts/" + mount.id) == null)
                        report.Error("catalog-mount", part.id, "mounts", "Missing, duplicate or invalid mount: " + mount?.id);
            }
            return result;
        }

        static void Describe(TowerSectionCatalog catalog, TowerReport report, bool includeDescription = true)
        {
            report.catalog = catalog.catalogId;
            report.catalogRevision = catalog.revision;
            report.standHeight = catalog.movement == null ? 0 : catalog.movement.standHeight;
            report.bodyRadius = catalog.movement == null ? 0 : catalog.movement.bodyRadius;
            if (!includeDescription) return;
            var parts = Definitions(catalog, report);
            if (!report.ok) return;
            report.description = new
            {
                styleId = catalog.style?.styleId, baselineWidthM = catalog.style?.baselineWidth,
                recipe = TowerRecipeIO.FixtureRecipe, target = TowerRecipeIO.Target,
                recipeRevision = TowerRecipeIO.Load(TowerRecipeIO.FixtureRecipe).revision,
                sections = TowerRecipeIO.Sections.Select(s => new { s.id, s.recipe, s.scene }).ToArray(),
                alertProfile = catalog.alertProfile?.profileId,
                cableProfiles = (catalog.cableProfiles ?? Array.Empty<TowerCableProfile>()).Where(p => p != null)
                    .Select(p => new { p.profileId, family = p.family.ToString(), p.radius, p.sag, p.maxSpanM, p.budgetPerMetre }).ToArray(),
                parts = parts.Values.Select(p => new
                {
                    p.id, prefab = AssetDatabase.GetAssetPath(p.prefab), p.dependencyHash,
                    occupiedMinM = TowerRecipeIO.Array(p.occupied.min), occupiedMaxM = TowerRecipeIO.Array(p.occupied.max),
                    ports = p.ports.Select(q => new { q.id, q.kind, q.width, q.height, q.internalOnly,
                        atM = TowerRecipeIO.Array(PortTransform(p, q.id).position), yawDeg = NormalYaw(Yaw(PortTransform(p, q.id))) }).ToArray(),
                    mounts = p.mounts.Select(m => new { m.id, m.kind }).ToArray(),
                    mantles = (p.mantles ?? Array.Empty<TowerMantle>()).Select(m => new
                    {
                        m.id, volumeCenterM = TowerRecipeIO.Array(m.volumeCenter), volumeSizeM = TowerRecipeIO.Array(m.volumeSize),
                        exitM = TowerRecipeIO.Array(m.exitPoint), normal = TowerRecipeIO.Array(m.localNormal),
                        m.reach, m.bandLow, m.bandHigh, m.duration, style = m.style.ToString(), usableFrom = m.usableFrom.ToString()
                    }).ToArray()
                }).ToArray()
            };
        }

        static void CheckLocks(TowerResolved resolved, TowerReport report)
        {
            var ids = new HashSet<string>();
            foreach (var entry in resolved.recipe.locks)
            {
                var isSocket = Address(entry.target, out var instance, out var socket);
                if (!isSocket) instance = entry.target;
                if (!IsId(instance) || !resolved.poses.TryGetValue(instance, out var pose) || isSocket && !pose.HasSocket(socket))
                    report.Error("orphan-lock", entry.target, "locks.target", "Lock target no longer exists.");
                else if (!VectorOk(entry.atM, 3) || !IsYaw(entry.yawDeg) || pose.part.id != entry.part ||
                    NormalYaw(entry.yawDeg) != pose.yaw || !Close(TowerRecipeIO.Vector(entry.atM), pose.position))
                    report.Error("changed-lock", entry.target, "locks", "Locked part or world pose changed; explicitly unlock before editing.");
                if (!ids.Add(entry.target)) report.Error("duplicate-lock", entry.target, "locks.target", "Lock target appears twice.");
            }
        }

        static void CheckRoutes(TowerResolved resolved, TowerReport report)
        {
            var exits = new HashSet<string>(StringComparer.Ordinal);
            var seams = new HashSet<string>(StringComparer.Ordinal);
            var graph = resolved.ports.Keys.ToDictionary(k => k, _ => new List<string>(), StringComparer.Ordinal);
            foreach (var pose in resolved.poses.Values)
                foreach (var lane in pose.part.lanes)
                {
                    var from = Key(pose.module.id, lane.from);
                    var to = Key(pose.module.id, lane.to);
                    graph[from].Add(to); graph[to].Add(from);
                    var path = new List<Vector3> { resolved.ports[from].position };
                    path.AddRange(lane.via.Select(pose.World));
                    path.Add(resolved.ports[to].position);
                    resolved.paths.Add(new TowerPath { from = from, to = to, points = path.ToArray(), role = "module" });
                }
            foreach (var boundary in resolved.recipe.boundaries)
                if (!resolved.ports.TryGetValue(boundary, out var endpoint) || endpoint.port.internalOnly || !exits.Add(boundary))
                    report.Error("invalid-boundary", boundary, "boundaries", "A boundary must name one unused external port.");
            foreach (var route in resolved.recipe.routes)
            {
                if (!resolved.ports.TryGetValue(route.from, out var a) || !resolved.ports.TryGetValue(route.to, out var b) || route.from == route.to)
                {
                    report.Error("missing-port", route.from, "routes", "Route endpoints must exist and be distinct: " + route.to);
                    continue;
                }
                if (route.verb != "walk" || !(new[] { "critical", "side", "hide" }).Contains(route.role))
                    report.Error("unsupported-route", route.from, "routes.role/verb", "Only critical, side or hide walking routes are supported.");
                if (!seams.Add(Pair(route.from, route.to)))
                    report.Error("duplicate-route", route.from, "routes", "The edge to " + route.to + " is repeated.");
                if (a.pose == b.pose)
                {
                    var lane = resolved.paths.FirstOrDefault(p => Pair(p.from, p.to) == Pair(route.from, route.to));
                    if (lane == null || route.role == "hide" && !b.port.internalOnly)
                        report.Error("disconnected-port", route.from, "routes", "No authored internal route to " + route.to);
                    else lane.role = route.role;
                    continue;
                }
                if (a.port.internalOnly || b.port.internalOnly || route.role == "hide" || !Close(a.position, b.position) ||
                    NormalYaw(a.yaw - b.yaw) != 180 || a.port.kind != b.port.kind ||
                    Mathf.Abs(a.port.width - b.port.width) > Coincidence || Mathf.Abs(a.port.height - b.port.height) > Coincidence)
                    report.Error("disconnected-port", route.from, "routes", "Noncoincident, nonopposed or incompatible route port: " + route.to);
                else if (!exits.Add(route.from) || !exits.Add(route.to))
                    report.Error("occupied-port", route.from, "routes", "A port cannot be used by two seams or a seam and a boundary.");
                else { graph[route.from].Add(route.to); graph[route.to].Add(route.from); }
            }
            foreach (var port in resolved.ports)
            {
                if (!port.Value.port.internalOnly && !exits.Contains(port.Key))
                    report.Error("disconnected-port", port.Key, "routes/boundaries", "External port has neither a seam nor a declared boundary.");
                if (port.Value.port.width < report.bodyRadius * 2 + .04f || port.Value.port.height < report.standHeight + .04f)
                    report.Error("port-clearance", port.Key, "ports", "Port is smaller than standing capsule with 4 cm clearance.");
            }
            foreach (var pose in resolved.poses.Values.Where(x => x.module.attach != null))
                if (!seams.Contains(Pair(Key(pose.module.id, pose.module.attach.port), pose.module.attach.to)))
                    report.Error("unrouted-attachment", pose.module.id, "attach", "Snapping alone does not declare a traversal edge.");
            if (resolved.recipe.boundaries.Count == 0) report.Error("missing-boundary", null, "boundaries", "Declare at least one section boundary.");
            if (graph.Count == 0) return;
            var start = resolved.recipe.boundaries.FirstOrDefault(graph.ContainsKey) ?? graph.Keys.First();
            var queue = new Queue<string>();
            var found = new HashSet<string> { start };
            queue.Enqueue(start);
            while (queue.Count > 0) foreach (var next in graph[queue.Dequeue()]) if (found.Add(next)) queue.Enqueue(next);
            foreach (var unreachable in graph.Keys.Where(k => !found.Contains(k)))
                report.Error("unreachable-port", unreachable, "routes", "Port is not reachable from the section entry.");
        }

        static string Pair(string a, string b) => string.CompareOrdinal(a, b) < 0 ? a + "/" + b : b + "/" + a;

        internal static Bounds Aabb(Bounds box, Matrix4x4 transform)
        {
            var result = new Bounds(transform.MultiplyPoint3x4(box.center), Vector3.zero);
            for (int i = 0; i < 8; i++)
                result.Encapsulate(transform.MultiplyPoint3x4(box.center + Vector3.Scale(box.extents,
                    new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1))));
            return result;
        }

        internal static List<(Bounds box, string source)> Solids(TowerResolved section, TowerReport report = null)
        {
            var solids = new List<(Bounds box, string source)>();
            foreach (var pose in section.poses.Values)
            {
                var structure = pose.part.prefab.transform.Find("Structure");
                if (structure == null)
                {
                    if (report != null) report.Error("missing-structure", pose.module.id, "prefab", "Prefab must expose Structure, separate from Detail.");
                    continue;
                }
                var matrix = Matrix4x4.TRS(pose.position, pose.Rotation, Vector3.one);
                foreach (var collider in pose.part.prefab.GetComponentsInChildren<Collider>(true))
                {
                    if (!collider.enabled || collider.isTrigger || !EnabledInPrefab(collider.transform)) continue;
                    var t = collider.transform;
                    if (!(collider is BoxCollider box) || !t.IsChildOf(structure) ||
                        !Axis(t.right) || !Axis(t.up) || !Axis(t.forward))
                    {
                        if (report != null) report.Error("unsupported-collider", pose.module.id, "prefab", "Only axis-aligned solid BoxColliders under Structure are supported: " + t.name);
                        continue;
                    }
                    if (IsMountGeometry(t.name)) continue;
                    var b = Aabb(new Bounds(box.center, box.size), matrix * t.localToWorldMatrix);
                    if (!ValidPoint(b.size) || b.size.x <= 0 || b.size.y <= 0 || b.size.z <= 0)
                    {
                        if (report != null) report.Error("invalid-collider", pose.module.id, "prefab", "Degenerate structural collider: " + t.name);
                    }
                    else solids.Add((b, pose.module.id + "/" + t.name));
                }
            }
            return solids;
        }

        static void CheckMantles(TowerResolved resolved, TowerReport report)
        {
            var solids = Solids(resolved);
            foreach (var pose in resolved.poses.Values)
            {
                if (pose.part.mantles == null) continue;
                var ids = new HashSet<string>(StringComparer.Ordinal);
                foreach (var mantle in pose.part.mantles)
                {
                    if (mantle == null || !IsId(mantle.id) || !ids.Add(mantle.id))
                    {
                        report.Error("mantle-id", pose.module.id, "mantles.id", "Mantle IDs must be unique lowercase identifiers.");
                        continue;
                    }
                    if (!ValidPoint(mantle.volumeCenter) || !ValidPoint(mantle.volumeSize) || mantle.volumeSize.x <= 0 ||
                        mantle.volumeSize.y <= 0 || mantle.volumeSize.z <= 0)
                    {
                        report.Error("mantle-shape", pose.module.id + "/" + mantle.id, "mantles", "Mantle volume and exit must be finite and non-degenerate.");
                        continue;
                    }
                    if (Mathf.Abs(mantle.localNormal.y) > .01f || new Vector2(mantle.localNormal.x, mantle.localNormal.z).sqrMagnitude < .9f)
                        report.Error("mantle-normal", pose.module.id + "/" + mantle.id, "mantles.localNormal", "A mantle normal must be horizontal and unit length.");
                    var exit = pose.World(mantle.exitPoint);
                    var volume = pose.World(mantle.volumeCenter);
                    var frame = Quaternion.Euler(0, resolved.recipe.yawDeg, 0);
                    var origin = TowerRecipeIO.Vector(resolved.recipe.originM);
                    foreach (var point in new[] { exit, volume })
                    {
                        var local = Quaternion.Inverse(frame) * (point - origin);
                        if (Enumerable.Range(0, 3).Any(i => local[i] < resolved.recipe.boundsM[i] - Coincidence || local[i] > resolved.recipe.boundsM[i + 3] + Coincidence))
                            report.Error("mantle-bounds", pose.module.id + "/" + mantle.id, "mantles", "Mantle lies outside the section bounds.");
                    }
                    var supported = solids.Any(s => Mathf.Abs(s.box.max.y - exit.y) < .02f &&
                        exit.x >= s.box.min.x - .02f && exit.x <= s.box.max.x + .02f &&
                        exit.z >= s.box.min.z - .02f && exit.z <= s.box.max.z + .02f);
                    if (!supported)
                        report.Error("mantle-exit", pose.module.id + "/" + mantle.id, "mantles.exitPoint", "The authored exit has no structural floor under it.");
                }
            }
        }

        static void CheckGeometry(TowerResolved section, TowerReport report)
        {
            var solids = Solids(section, report);
            foreach (var path in section.paths)
            {
                for (int i = 1; i < path.points.Length; i++)
                {
                    var a = path.points[i - 1]; var b = path.points[i];
                    if (Mathf.Abs(a.y - b.y) > Coincidence)
                    {
                        report.Error("unsupported-slope", path.from, "lanes", "This milestone supports level walking routes only.");
                        break;
                    }
                    var obstruction = solids.FirstOrDefault(s => s.box.max.y > a.y + .015f &&
                        s.box.min.y < a.y + report.standHeight + .02f && IntersectsXZ(a, b, s.box, report.bodyRadius + .02f));
                    if (obstruction.source != null)
                    {
                        report.Error("obstructed-path", path.from, "lanes", $"Standing clearance to {path.to} intersects {obstruction.source}.");
                        break;
                    }
                    // Project all coplanar floor slabs onto the route segment; their union must support it continuously.
                    var supports = new List<(float lo, float hi)>();
                    foreach (var solid in solids.Where(s => Mathf.Abs(s.box.max.y - a.y) < .02f))
                        if (SegmentXZ(a, b, solid.box, Coincidence, out var lo, out var hi)) supports.Add((lo, hi));
                    float covered = 0;
                    foreach (var support in supports.OrderBy(s => s.lo))
                    {
                        if (support.lo > covered + .0001f) break;
                        covered = Mathf.Max(covered, support.hi);
                    }
                    if (covered < .9999f)
                    {
                        report.Error("unsupported-path", path.from, "lanes", "Continuous structural floor is missing on path to " + path.to);
                        break;
                    }
                }
                if (path.role == "hide")
                {
                    var eye = Vector3.up * (report.standHeight - .12f);
                    var a = path.points.First() + eye; var b = path.points.Last() + eye;
                    if (!solids.Any(s => s.box.min.y < a.y && s.box.max.y > a.y && IntersectsXZ(a, b, s.box, 0)))
                        report.Error("exposed-recess", path.to, "lanes", "Recess is visible from its declared entry at standing eye height.");
                }
            }
        }

        static bool EnabledInPrefab(Transform node)
        {
            // Persistent prefab assets are not in a scene, so activeInHierarchy is false.
            for (; node != null; node = node.parent)
                if (!node.gameObject.activeSelf) return false;
            return true;
        }

        static bool IsMountGeometry(string name)
        {
            return name.StartsWith("Wall anchor", StringComparison.Ordinal) ||
                   name.StartsWith("Ceiling anchor", StringComparison.Ordinal) ||
                   name.StartsWith("Tray bracket", StringComparison.Ordinal) ||
                   name == "Bolted wall mount" || name == "Ceiling cleat";
        }

        static bool Axis(Vector3 v) => Mathf.Max(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z)) > .99999f;
        static bool IntersectsXZ(Vector3 a, Vector3 b, Bounds box, float pad) => SegmentXZ(a, b, box, pad, out _, out _);
        static bool SegmentXZ(Vector3 a, Vector3 b, Bounds box, float pad, out float lo, out float hi)
        {
            lo = 0; hi = 1;
            for (int axis = 0; axis < 3; axis += 2)
            {
                float delta = b[axis] - a[axis], min = box.min[axis] - pad, max = box.max[axis] + pad;
                if (Mathf.Abs(delta) < .000001f)
                {
                    if (a[axis] < min || a[axis] > max) return false;
                    continue;
                }
                float t0 = (min - a[axis]) / delta, t1 = (max - a[axis]) / delta;
                lo = Mathf.Max(lo, Mathf.Min(t0, t1));
                hi = Mathf.Min(hi, Mathf.Max(t0, t1));
                if (lo > hi) return false;
            }
            return true;
        }

        static void CheckJoins(TowerResolved resolved, TowerReport report, HashSet<string> stack)
        {
            if (!stack.Add(resolved.recipe.sectionId)) return;
            var seams = new HashSet<string>(StringComparer.Ordinal);
            foreach (var join in resolved.recipe.Joins)
            {
                if (join == null || !IsId(join.seam) || !seams.Add(join.seam))
                {
                    report.Error("seam-id", join?.seam, "joins.seam", "Seam IDs must be unique lowercase identifiers.");
                    continue;
                }
                if (!resolved.ports.TryGetValue(join.port ?? "", out var local) || local.port.internalOnly || !resolved.recipe.boundaries.Contains(join.port))
                {
                    report.Error("seam-port", join.seam, "joins.port", "The local side must be one of this section's declared boundaries.");
                    continue;
                }
                var remote = TowerRecipeIO.SectionById(join.remoteSection);
                if (remote == null || remote.id == resolved.recipe.sectionId)
                {
                    report.Error("seam-section", join.seam, "joins.remoteSection", "The remote section must be another registered section.");
                    continue;
                }
                if (!Address(join.remotePort, out _, out _))
                {
                    report.Error("seam-port", join.seam, "joins.remotePort", "Remote port must be module:port.");
                    continue;
                }
                try
                {
                    var loaded = TowerRecipeIO.Load(remote.recipe);
                    if (!string.IsNullOrEmpty(join.remoteRevision) && join.remoteRevision != loaded.revision)
                    {
                        report.Error("stale-seam", join.seam, "joins.remoteRevision", "The remote section changed since this seam was pinned.");
                        continue;
                    }
                    var remoteReport = new TowerReport { command = "seam-check" };
                    var other = Evaluate(loaded.json, remoteReport, stack);
                    if (!remoteReport.ok || other == null || !other.ports.TryGetValue(join.remotePort, out var far))
                    {
                        report.Error("seam-remote", join.seam, "joins.remotePort", "The remote section does not resolve that port: " + join.remotePort);
                        continue;
                    }
                    if (far.port.internalOnly || Mathf.Abs(far.port.width - local.port.width) > Coincidence || Mathf.Abs(far.port.height - local.port.height) > Coincidence)
                        report.Error("seam-mismatch", join.seam, "joins", "Seam ports differ in kind or opening dimensions.");
                }
                catch (Exception ex)
                {
                    report.Error("seam-remote", join.seam, "joins.remoteSection", "Could not read the remote section: " + ex.Message);
                }
            }
        }

        static void CheckMarkers(TowerResolved resolved, TowerReport report)
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var origin = TowerRecipeIO.Vector(resolved.recipe.originM);
            var frame = Quaternion.Euler(0, resolved.recipe.yawDeg, 0);
            foreach (var marker in resolved.recipe.Markers)
            {
                if (marker == null || !IsId(marker.id) || !ids.Add(marker.id))
                {
                    report.Error("marker-id", marker?.id, "markers.id", "Marker IDs must be unique lowercase identifiers.");
                    continue;
                }
                if (!Enum.TryParse<TowerSectionMarkerKind>(marker.kind, false, out var kind) || !Enum.IsDefined(typeof(TowerSectionMarkerKind), kind))
                {
                    report.Error("marker-kind", marker.id, "markers.kind", "Unknown marker kind: " + marker.kind);
                    continue;
                }
                if (!VectorOk(marker.atM, 3) || !IsYaw(marker.yawDeg))
                {
                    report.Error("marker-pose", marker.id, "markers.atM/yawDeg", "Markers need bounded metres and orthogonal yaw.");
                    continue;
                }
                var world = origin + frame * TowerRecipeIO.Vector(marker.atM);
                var local = Quaternion.Inverse(frame) * (world - origin);
                if (Enumerable.Range(0, 3).Any(i => local[i] < resolved.recipe.boundsM[i] - Coincidence || local[i] > resolved.recipe.boundsM[i + 3] + Coincidence))
                    report.Error("marker-bounds", marker.id, "markers.atM", "Marker lies outside the section bounds.");
            }
        }

        internal static string Blueprint(TowerResolved section)
        {
            var parts = section.recipe.modules.Select(m => section.poses[m.id]).ToArray();
            var boxes = parts.Select(p => Aabb(p.part.occupied, Matrix4x4.TRS(p.position, p.Rotation, Vector3.one))).ToArray();
            float x = boxes.Min(b => b.min.x) - .8f, z = -boxes.Max(b => b.max.z) - 1.4f;
            float width = boxes.Max(b => b.max.x) - x + .8f, height = -boxes.Min(b => b.min.z) - z + .7f;
            string N(float n) => n.ToString("0.###", CultureInfo.InvariantCulture);
            string P(Vector3 v) => $"{N(v.x)},{N(-v.z)}";
            var svg = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1000\" height=\"700\" viewBox=\"{N(x)} {N(z)} {N(width)} {N(height)}\">\n");
            svg.AppendLine($"<text x=\"{N(x + .1f)}\" y=\"{N(z + .5f)}\" font-size=\".28\">DRAFT — {section.recipe.sectionId} · {section.recipe.bandId} · metres · +Z up</text>");
            for (int i = 0; i < parts.Length; i++)
            {
                var box = boxes[i];
                svg.AppendLine($"<rect x=\"{N(box.min.x)}\" y=\"{N(-box.max.z)}\" width=\"{N(box.size.x)}\" height=\"{N(box.size.z)}\" fill=\"#e2e8f0\" stroke=\"#475569\" stroke-width=\".025\"/>");
                svg.AppendLine($"<text x=\"{N(box.min.x + .13f)}\" y=\"{N(-box.max.z + .32f)}\" font-size=\".23\">{parts[i].module.id}</text>");
            }
            foreach (var path in section.paths)
                svg.AppendLine($"<polyline fill=\"none\" stroke=\"{(path.role == "hide" ? "#9333ea" : "#15803d")}\" stroke-width=\".065\" points=\"{string.Join(" ", path.points.Select(P))}\"/>");
            foreach (var port in section.ports)
            {
                var p = port.Value.position;
                var tip = p + Quaternion.Euler(0, port.Value.yaw, 0) * Vector3.forward * .28f;
                svg.AppendLine($"<polyline stroke=\"#1e40af\" stroke-width=\".04\" points=\"{P(p)} {P(tip)}\"/><circle cx=\"{N(p.x)}\" cy=\"{N(-p.z)}\" r=\".075\" fill=\"#1e40af\"><title>{port.Key}</title></circle>");
            }
            foreach (var plan in section.cablePlans)
                svg.AppendLine($"<polyline fill=\"none\" stroke=\"#b45309\" stroke-width=\"{N(plan.profile.radius * 3f)}\" points=\"{string.Join(" ", plan.points.Select(P))}\"><title>{plan.spec.id} · {plan.profile.profileId}</title></polyline>");
            foreach (var marker in section.recipe.Markers)
            {
                var world = TowerRecipeIO.Vector(section.recipe.originM) + Quaternion.Euler(0, section.recipe.yawDeg, 0) * TowerRecipeIO.Vector(marker.atM);
                svg.AppendLine($"<circle cx=\"{N(world.x)}\" cy=\"{N(-world.z)}\" r=\".12\" fill=\"#dc2626\"><title>{marker.id} · {marker.kind}</title></circle>");
                svg.AppendLine($"<text x=\"{N(world.x + .16f)}\" y=\"{N(-world.z + .06f)}\" font-size=\".2\">{marker.id}</text>");
            }
            return svg.AppendLine("</svg>").ToString();
        }
    }
}
