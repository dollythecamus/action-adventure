using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using ActionAdventure.TowerAuthoring;

namespace ActionAdventure.EditorTools.TowerAuthoring
{
    /// <summary>
    /// Binds the alert layer to a generated section and refuses to publish a section with a light or
    /// emissive slot that the alert cannot drive.
    /// </summary>
    internal static class TowerAlertService
    {
        const string EmissionKeyword = "_EMISSION";
        static readonly TowerFixtureCategory[] Required =
        {
            TowerFixtureCategory.WallBaseStrip, TowerFixtureCategory.Streak,
            TowerFixtureCategory.WorkLamp, TowerFixtureCategory.EmissiveLens,
            TowerFixtureCategory.ServiceIndicator
        };

        internal static TowerAlertProfile Profile(TowerSectionCatalog catalog)
        {
            return catalog == null ? null : catalog.alertProfile;
        }

        internal static void Prepare(TowerResolved section, GameObject generated, TowerReport report)
        {
            if (section.catalog.alertProfile == null)
            {
                report.Error("alert-profile", null, "catalog.alertProfile", "Catalog must reference an alert profile.");
                return;
            }
            var controller = generated.GetComponent<TowerAlertController>();
            if (controller == null) controller = generated.AddComponent<TowerAlertController>();
            controller.profile = section.catalog.alertProfile;
            controller.state = TowerAlertState.Calm;
            controller.reducedFlash = false;

            foreach (var binding in generated.GetComponentsInChildren<TowerFixtureBinding>(true))
            {
                var module = binding.transform.parent == null ? "section" : RootId(binding.transform);
                binding.fixtureId = module + "/" + binding.gameObject.name;
                if (binding.lights == null) binding.lights = new Light[0];
                if (binding.renderers == null) binding.renderers = new Renderer[0];
                if (binding.emissionSlots == null) binding.emissionSlots = new int[0];
                if (binding.category == TowerFixtureCategory.WorkLamp || binding.category == TowerFixtureCategory.EmissiveLens)
                {
                    if (!binding.HasLight)
                        report.Error("alert-light", binding.fixtureId, "fixtures", "A work lamp or lens needs a contributing realtime Light.");
                }
            }

            var fixtures = generated.GetComponentsInChildren<TowerFixtureBinding>(true);
            foreach (var category in Required)
                if (!fixtures.Any(f => f.category == category))
                    report.Error("alert-category", null, "fixtures", "No registered fixture of category " + category + ".");
        }

        static string RootId(Transform node)
        {
            var current = node;
            var marker = current.GetComponentInParent<TowerPlacement>();
            return marker == null ? current.name : marker.placementId;
        }

        /// <summary>Refuses any light or emissive slot the alert layer cannot reach.</summary>
        internal static void ValidateScene(GameObject generated, TowerReport report)
        {
            var bindings = generated.GetComponentsInChildren<TowerFixtureBinding>(true);
            var covered = new HashSet<UnityEngine.Object>();
            foreach (var binding in bindings)
            {
                if (binding == null)
                {
                    report.Error("alert-binding", null, "fixtures", "A fixture binding is missing its script.");
                    continue;
                }
                foreach (var light in binding.lights ?? new Light[0])
                {
                    if (light == null)
                    {
                        report.Error("alert-binding", binding.fixtureId, "fixtures", "A fixture lists a missing Light reference.");
                        continue;
                    }
                    if (light.lightmapBakeType != LightmapBakeType.Realtime)
                        report.Error("alert-baked-light", binding.fixtureId, "fixtures", "A light baked into the lightmap cannot switch to alert red.");
                    covered.Add(light);
                }
                foreach (var renderer in binding.renderers ?? new Renderer[0])
                {
                    if (renderer == null)
                    {
                        report.Error("alert-binding", binding.fixtureId, "fixtures", "A fixture lists a missing renderer reference.");
                        continue;
                    }
                    covered.Add(renderer);
                }
            }

            foreach (var light in generated.GetComponentsInChildren<Light>(true))
                if (!covered.Contains(light))
                    report.Error("alert-unbound-light", Name(light.transform), "fixtures", "Light is not bound to any alert fixture.");

            foreach (var renderer in generated.GetComponentsInChildren<Renderer>(true))
            {
                if (!IsEmissive(renderer) || covered.Contains(renderer)) continue;
                report.Error("alert-unbound-emissive", Name(renderer.transform), "fixtures", "Emissive material is not bound to any alert fixture.");
            }
        }

        internal static bool IsEmissive(Renderer renderer)
        {
            var materials = renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
            {
                var material = materials[i];
                if (material == null) continue;
                if (material.IsKeywordEnabled(EmissionKeyword) && material.HasProperty("_EmissionColor") &&
                    material.GetColor("_EmissionColor").maxColorComponent > 0.001f) return true;
            }
            return false;
        }

        static string Name(Transform node)
        {
            var marker = node.GetComponentInParent<TowerPlacement>();
            return marker == null ? node.name : marker.placementId + "/" + node.name;
        }

        internal static void ReportCounts(GameObject generated, TowerReport report)
        {
            var fixtures = generated.GetComponentsInChildren<TowerFixtureBinding>(true);
            report.fixtureCounts = fixtures.GroupBy(f => f.category).ToDictionary(g => g.Key.ToString(), g => g.Count());
            report.lightCount = generated.GetComponentsInChildren<Light>(true).Length;
            report.emissiveCount = generated.GetComponentsInChildren<Renderer>(true).Count(IsEmissive);
        }

        internal static TowerAlertController Find(Scene scene)
        {
            if (!scene.IsValid()) return null;
            foreach (var root in scene.GetRootGameObjects())
            {
                var controller = root.GetComponentInChildren<TowerAlertController>(true);
                if (controller != null) return controller;
            }
            return null;
        }
    }
}
