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
