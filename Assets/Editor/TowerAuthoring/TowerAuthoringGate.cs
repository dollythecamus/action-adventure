using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using ActionAdventure.TowerAuthoring;
using ActionAdventure.Traversal;

namespace ActionAdventure.EditorTools.TowerAuthoring
{
    /// <summary>
    /// Self-check for the authoring milestones: three cable families, attachment coincidence, seeded
    /// determinism, a refused bad anchor, a pinned run that survives a reseed, density, and the named
    /// seam between two sections. It reads recipes and the catalog only; it does not publish scenes.
    /// </summary>
    internal static class TowerAuthoringGate
    {
        [MenuItem("Action Adventure/Tower Authoring/Run Authoring Gate")]
        public static void Run()
        {
            try { Debug.Log(Execute()); }
            catch (Exception ex) { Debug.LogError("[TowerGate] " + ex); }
        }

        internal static string Execute()
        {
            var sb = new StringBuilder();
            bool ok = true;
            var section = TowerRecipeIO.SectionById("validation-section");
            var loaded = TowerRecipeIO.Load(section.recipe);
            var report = new TowerReport { command = "gate" };
            var resolved = TowerSectionService.Evaluate(loaded.json, report);
            ok &= report.ok;

            var families = resolved.cablePlans.Select(p => p.profile.family).Distinct().OrderBy(f => f).ToArray();
            var attachments = resolved.cablePlans.Sum(p => p.spec.attachments == null ? 0 : p.spec.attachments.Count);
            sb.AppendLine("families=" + string.Join(",", families.Select(f => f.ToString())));
            sb.AppendLine("runs=" + resolved.cablePlans.Count + " attachments=" + attachments);
            ok &= families.Length == 3 && attachments >= 1;

            float worst = 0f;
            foreach (var plan in resolved.cablePlans)
            {
                var from = resolved.sockets.First(s => s.key == plan.from);
                var to = resolved.sockets.First(s => s.key == plan.to);
                worst = Mathf.Max(worst, (plan.points[0] - from.position).magnitude);
                worst = Mathf.Max(worst, (plan.points[plan.points.Length - 1] - to.position).magnitude);
            }
            sb.AppendLine("worstEndpointOffsetM=" + worst.ToString("0.0000", CultureInfo.InvariantCulture));
            ok &= worst <= .002f;

            var first = Signature(resolved);
            var secondReport = new TowerReport { command = "gate-repeat" };
            var second = TowerSectionService.Evaluate(loaded.json, secondReport);
            var repeat = Signature(second);
            sb.AppendLine("deterministic=" + (first == repeat));
            ok &= first == repeat;

            var bad = TowerRecipeIO.Parse(loaded.json);
            bad.Cables.Add(new CableSpec { id = "bad-anchor", profile = "asymmetric-span", from = "run-a:nope", to = "run-a:wall-left-low" });
            var badReport = new TowerReport { command = "gate-bad-anchor" };
            TowerSectionService.Evaluate(TowerRecipeIO.Format(bad), badReport);
            var rejected = TowerRecipeIO.Format(badReport).Contains("broken-cable-anchor");
            sb.AppendLine("badAnchorRejected=" + rejected);
            ok &= rejected;

            var pinned = TowerRecipeIO.Parse(loaded.json);
            var span = pinned.Cables.First(c => c.id == "span-01");
            var planSpan = resolved.cablePlans.First(p => p.spec.id == "span-01");
            span.from = planSpan.from; span.to = planSpan.to; span.pinned = true; span.seed = 999;
            var pinReport = new TowerReport { command = "gate-pin" };
            var pinResolved = TowerSectionService.Evaluate(TowerRecipeIO.Format(pinned), pinReport);
            var pinPlan = pinResolved.cablePlans.FirstOrDefault(p => p.spec.id == "span-01");
            var pinStable = pinReport.ok && pinPlan != null && pinPlan.from == planSpan.from && pinPlan.to == planSpan.to;
            sb.AppendLine("pinStable=" + pinStable + " (" + (pinPlan == null ? "missing" : pinPlan.from + " -> " + pinPlan.to) + ")");
            ok &= pinStable;

            var orphan = TowerRecipeIO.Parse(loaded.json);
            orphan.locks[0].target = "missing-module:ceiling-bracket";
            var orphanReport = new TowerReport { command = "gate-orphan-lock" };
            TowerSectionService.Evaluate(TowerRecipeIO.Format(orphan), orphanReport);
            var lockRejected = TowerRecipeIO.Format(orphanReport).Contains("orphan-lock");
            sb.AppendLine("orphanLockRejected=" + lockRejected);
            ok &= lockRejected;

            var mantleAccepted = false;
            var mantleOriginalRejected = false;
            if (resolved.poses.TryGetValue("room-a", out var roomPose) && roomPose.part.mantles != null && roomPose.part.mantles.Length > 0)
            {
                var spec = roomPose.part.mantles[0];
                var worldNormal = roomPose.Rotation * spec.localNormal;
                var volume = roomPose.World(spec.volumeCenter);
                var exitWorld = roomPose.World(spec.exitPoint);
                var probe = new GameObject("Gate Mantle Probe");
                probe.transform.position = volume;
                probe.transform.rotation = roomPose.Rotation;
                try
                {
                    var box = probe.AddComponent<BoxCollider>();
                    box.isTrigger = true;
                    box.center = Vector3.zero;
                    box.size = spec.volumeSize;
                    var exit = new GameObject("Exit").transform;
                    exit.SetParent(probe.transform, false);
                    exit.position = exitWorld;
                    var point = probe.AddComponent<MantlePoint>();
                    point.Configure(exit, worldNormal, spec.reach, spec.bandLow, spec.bandHigh, spec.duration, spec.style, spec.usableFrom);
                    var feet = volume + worldNormal * .8f;
                    feet.y = exitWorld.y - .6f;
                    mantleAccepted = point.Covers(feet, -worldNormal, out _);
                    mantleOriginalRejected = !point.Covers(feet, spec.localNormal, out _);
                }
                finally { UnityEngine.Object.DestroyImmediate(probe); }
            }
            sb.AppendLine("mantleRotatedAccepted=" + mantleAccepted + " mantleOriginalRejected=" + mantleOriginalRejected);
            ok &= mantleAccepted && mantleOriginalRejected;

            var corridor = resolved.poses.Values.Sum(p => Mathf.Max(p.part.occupied.size.x, p.part.occupied.size.z));
            var perMetre = corridor <= 0f ? 0f : resolved.cablePlans.Sum(p => p.length) / corridor;
            sb.AppendLine("cableLengthM=" + resolved.cablePlans.Sum(p => p.length).ToString("0.00", CultureInfo.InvariantCulture) +
                " corridorM=" + corridor.ToString("0.00", CultureInfo.InvariantCulture) +
                " perMetre=" + perMetre.ToString("0.00", CultureInfo.InvariantCulture));
            ok &= perMetre <= 1.5f;

            var entry = TowerRecipeIO.SectionById("entry-blockout");
            var entryLoaded = TowerRecipeIO.Load(entry.recipe);
            var entryReport = new TowerReport { command = "gate-seam" };
            var entryResolved = TowerSectionService.Evaluate(entryLoaded.json, entryReport);
            var seams = entryResolved == null ? -1 : entryResolved.recipe.Joins.Count;
            sb.AppendLine("entryOk=" + entryReport.ok + " seams=" + seams);
            ok &= entryReport.ok && seams == 1;

            var service = TowerRecipeIO.SectionById("service-bend");
            var serviceReport = new TowerReport { command = "gate-service" };
            var serviceResolved = TowerSectionService.Evaluate(TowerRecipeIO.Load(service.recipe).json, serviceReport);
            sb.AppendLine("serviceOk=" + serviceReport.ok + " runs=" + (serviceResolved == null ? -1 : serviceResolved.cablePlans.Count));
            ok &= serviceReport.ok;

            sb.AppendLine("ok=" + ok);
            var json = new
            {
                ok,
                families = families.Select(f => f.ToString()).ToArray(),
                runs = resolved.cablePlans.Count,
                attachments,
                worstEndpointOffsetM = worst,
                deterministic = first == repeat,
                badAnchorRejected = rejected,
                pinStable,
                orphanLockRejected = lockRejected,
                mantleRotatedAccepted = mantleAccepted,
                mantleOriginalRejected = mantleOriginalRejected,
                cableLengthM = resolved.cablePlans.Sum(p => p.length),
                corridorM = corridor,
                perMetre,
                seams,
                entryOk = entryReport.ok,
                serviceOk = serviceReport.ok
            };
            TowerRecipeIO.Output(TowerRecipeIO.OutputDir + "authoring-gate.json", ".json", TowerRecipeIO.Format(json));
            return sb.ToString();
        }

        static string Signature(TowerResolved resolved)
        {
            var sb = new StringBuilder();
            foreach (var plan in resolved.cablePlans.OrderBy(p => p.spec.id, StringComparer.Ordinal))
            {
                sb.Append(plan.spec.id).Append('|').Append(plan.from).Append('|').Append(plan.to).Append('|');
                foreach (var point in plan.points)
                    sb.Append(point.x.ToString("0.0000", CultureInfo.InvariantCulture)).Append(',')
                      .Append(point.y.ToString("0.0000", CultureInfo.InvariantCulture)).Append(',')
                      .Append(point.z.ToString("0.0000", CultureInfo.InvariantCulture)).Append(';');
                sb.Append('\n');
            }
            return sb.ToString();
        }
    }
}
