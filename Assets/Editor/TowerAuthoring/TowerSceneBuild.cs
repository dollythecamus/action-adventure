using System;
using System.IO;
using System.Linq;
using ActionAdventure.TowerAuthoring;
using ActionAdventure.Traversal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ActionAdventure.EditorTools.TowerAuthoring
{
    internal static class TowerSceneBuild
    {
        internal static void Guard(string path, bool createOnly = false)
        {
            if (!TowerRecipeIO.IsScene(path)) throw new InvalidOperationException("Only registered section scenes are allowed targets.");
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null)
                throw new InvalidOperationException("Exit Play Mode or Prefab Mode before targeting a scene.");
            TowerRecipeIO.CheckLinks(path);
            TowerRecipeIO.CheckLinks(path + ".meta");
            var exists = File.Exists(path);
            var asset = AssetDatabase.LoadMainAssetAtPath(path);
            if (Directory.Exists(path) || exists != (asset is SceneAsset) || !exists && (asset != null || File.Exists(path + ".meta")))
                throw new IOException("Unrecognized file, asset or sidecar at section target.");
            if (createOnly && exists) throw new IOException("Section scene already exists; Create will not overwrite it.");
            var loaded = SceneManager.GetSceneByPath(path);
            if (loaded.IsValid() && loaded.isDirty) throw new InvalidOperationException("Target is dirty. Save or revert it explicitly first.");
        }

        internal static void OpenTarget(string path = null)
        {
            var target = string.IsNullOrEmpty(path) ? TowerRecipeIO.SectionById(TowerRecipeIO.Section) : TowerRecipeIO.SectionForScene(path);
            if (target == null) throw new InvalidOperationException("No registered section scene for that path.");
            Guard(target.scene);
            var active = SceneManager.GetActiveScene();
            if (active.IsValid() && active.isDirty) throw new InvalidOperationException("Save or revert the active scene before switching targets.");
            if (!File.Exists(target.scene)) throw new IOException("Run Create Section first.");
            var scene = SceneManager.GetSceneByPath(target.scene);
            if (!scene.IsValid() || !scene.isLoaded) scene = EditorSceneManager.OpenScene(target.scene, OpenSceneMode.Additive);
            if (!SceneManager.SetActiveScene(scene)) throw new InvalidOperationException("Could not activate section scene.");
        }

        internal static void CheckOrBuild(TowerResolved section, TowerReport report, string path, string recipePath,
            bool createOnly, bool openTarget, bool build)
        {
            Guard(path, createOnly);
            bool exists = File.Exists(path);
            var active = SceneManager.GetActiveScene();
            var target = SceneManager.GetSceneByPath(path);
            bool loaded = target.IsValid() && target.isLoaded;
            bool opened = false;
            bool previewTarget = false;
            bool completed = false;
            var stage = default(Scene);
            if (build && active.IsValid() && active.isDirty) throw new InvalidOperationException("Active scene is dirty; will not publish.");
            if (build && exists && !Application.isBatchMode && active.path != path)
                throw new InvalidOperationException("Activate the validation scene in the palette before rebuilding.");
            if (!exists && !build) throw new IOException("The specified target has not been created.");
            if (!exists && !createOnly && !Application.isBatchMode) throw new IOException("Use Create Validation Section before publishing.");
            try
            {
                if (exists && !loaded)
                {
                    previewTarget = !build;
                    target = previewTarget ? EditorSceneManager.OpenPreviewScene(path) : EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                    opened = true;
                }
                GameObject old = null;
                if (exists) old = CheckOwnership(target, section, report);
                if (!report.ok || !build) return;
                stage = EditorSceneManager.NewPreviewScene();
                var candidate = Stage(section, stage, report.revision, report);
                if (!report.ok) return;
                if (TowerRecipeIO.Load(recipePath).revision != report.revision)
                {
                    report.Error("stale-revision", null, "revision", "Recipe changed during staging.");
                    return;
                }
                Guard(path, createOnly);
                if (!exists && (File.Exists(path) || File.Exists(path + ".meta"))) throw new IOException("Output target appeared during staging.");
                if (!exists)
                {
                    target = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                    opened = true;
                }
                Publish(target, path, old, candidate, exists);
                completed = true;
                report.outputs.Add(path);
                if (openTarget) SceneManager.SetActiveScene(target);
            }
            finally
            {
                if (stage.IsValid()) EditorSceneManager.ClosePreviewScene(stage);
                if (opened && target.IsValid() && (previewTarget || !completed || !openTarget))
                {
                    if (previewTarget) EditorSceneManager.ClosePreviewScene(target);
                    else EditorSceneManager.CloseScene(target, true);
                }
                if (active.IsValid() && active.isLoaded && (!completed || !openTarget)) SceneManager.SetActiveScene(active);
            }
        }

        static GameObject CheckOwnership(Scene scene, TowerResolved section, TowerReport report)
        {
            var roots = scene.GetRootGameObjects();
            var generated = roots.Where(r => r.name == "Generated").ToArray();
            var manual = roots.Where(r => r.name == "Hand Authored").ToArray();
            if (generated.Length != 1 || manual.Length != 1 || generated[0].GetComponent<TowerGeneratedSection>()?.sectionId != section.recipe.sectionId ||
                roots.Count(r => r.GetComponent<TowerGeneratedSection>() != null) != 1)
            {
                report.Error("ownership", null, "target", "Expected one owned Generated root and one Hand Authored root; refusing to replace ambiguous content.");
                return null;
            }
            var old = generated[0];
            var oldIds = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
            foreach (Transform child in old.transform)
            {
                var marker = child.GetComponent<TowerPlacement>();
                if (marker == null)
                {
                    if (child.name == "Cables" || child.name == "Markers") continue;
                    report.Error("ownership", child.name, "Generated", "Expected unique linked generated placements; move hand edits out of Generated before rebuilding.");
                    continue;
                }
                if (!TowerSectionService.IsId(marker.placementId) || !oldIds.Add(marker.placementId) ||
                    !PrefabUtility.IsAnyPrefabInstanceRoot(child.gameObject))
                    report.Error("ownership", child.name, "Generated", "Expected unique linked generated placements; move hand edits out of Generated before rebuilding.");
            }
            foreach (var root in roots.Where(r => r != old))
            {
                foreach (var binding in root.GetComponentsInChildren<TowerStableBinding>(true))
                {
                    if (!TowerSectionService.IsId(binding.placementId) || !section.poses.TryGetValue(binding.placementId, out var pose) ||
                        !string.IsNullOrEmpty(binding.socketId) && !pose.HasSocket(binding.socketId))
                        report.Error("orphan-binding", binding.name, "placementId/socketId", $"Binding {binding.placementId}:{binding.socketId} has no target.");
                }
                foreach (var component in root.GetComponentsInChildren<Component>(true))
                {
                    if (component == null)
                    {
                        report.Error("missing-manual-script", root.name, "Hand Authored", "Cannot inspect references on a missing script.");
                        continue;
                    }
                    if (component is Transform) continue;
                    using (var serialized = new SerializedObject(component))
                    {
                        var property = serialized.GetIterator();
                        while (property.Next(true))
                        {
                            if (property.propertyType != SerializedPropertyType.ObjectReference) continue;
                            var reference = property.objectReferenceValue;
                            var go = reference is GameObject obj ? obj : (reference as Component)?.gameObject;
                            if (go != null && (go == old || go.transform.IsChildOf(old.transform)))
                                report.Error("manual-reference", component.name, property.propertyPath,
                                    "Direct reference to Generated would break on rebuild. Use a TowerStableBinding ID instead.");
                        }
                    }
                }
            }
            return old;
        }

        static void BuildMantle(Transform parent, TowerPose pose, TowerMantle spec)
        {
            var node = new GameObject("Mantle " + spec.id);
            node.transform.SetParent(parent, false);
            node.transform.position = pose.World(spec.volumeCenter);
            node.transform.rotation = pose.Rotation;
            var box = node.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = Vector3.zero;
            box.size = spec.volumeSize;
            var layer = LayerMask.NameToLayer("Mantle");
            if (layer >= 0) node.layer = layer;
            var exit = new GameObject("Exit").transform;
            exit.SetParent(node.transform, false);
            exit.position = pose.World(spec.exitPoint);
            var point = node.AddComponent<MantlePoint>();
            // The catalog normal is local to the part; the builder resolves it into world space here.
            point.Configure(exit, pose.Rotation * spec.localNormal, spec.reach, spec.bandLow, spec.bandHigh,
                spec.duration, spec.style, spec.usableFrom);
        }

        static GameObject Stage(TowerResolved section, Scene stage, string revision, TowerReport report)
        {
            var parent = EditorUtility.CreateGameObjectWithHideFlags("Generated", HideFlags.None);
            SceneManager.MoveGameObjectToScene(parent, stage);
            var owner = parent.AddComponent<TowerGeneratedSection>();
            owner.sectionId = section.recipe.sectionId;
            owner.recipeRevision = revision;
            foreach (var module in section.recipe.modules)
            {
                var pose = section.poses[module.id];
                var child = (GameObject)PrefabUtility.InstantiatePrefab(pose.part.prefab, stage);
                if (child == null || !PrefabUtility.IsAnyPrefabInstanceRoot(child)) throw new InvalidOperationException("Could not stage linked prefab: " + module.id);
                child.transform.SetParent(parent.transform, false);
                child.transform.SetPositionAndRotation(pose.position, pose.Rotation);
                var marker = child.AddComponent<TowerPlacement>();
                marker.placementId = module.id;
                marker.partId = module.part;
                child.name = module.id;
                PrefabUtility.RecordPrefabInstancePropertyModifications(child);
                PrefabUtility.RecordPrefabInstancePropertyModifications(child.transform);
                if (pose.part.mantles != null)
                    foreach (var mantle in pose.part.mantles) BuildMantle(child.transform, pose, mantle);
            }
            TowerCableService.Build(section, section.cablePlans, parent, report);
            var markers = new GameObject("Markers");
            markers.transform.SetParent(parent.transform, false);
            var origin = TowerRecipeIO.Vector(section.recipe.originM);
            var frame = Quaternion.Euler(0, section.recipe.yawDeg, 0);
            foreach (var spec in section.recipe.Markers)
            {
                var node = new GameObject(spec.id);
                node.transform.SetParent(markers.transform, false);
                node.transform.position = origin + frame * TowerRecipeIO.Vector(spec.atM);
                node.transform.rotation = Quaternion.Euler(0, section.recipe.yawDeg + spec.yawDeg, 0);
                var marker = node.AddComponent<TowerSectionMarker>();
                marker.markerId = spec.id;
                marker.kind = (TowerSectionMarkerKind)Enum.Parse(typeof(TowerSectionMarkerKind), spec.kind, false);
                marker.note = spec.note;
            }
            TowerAlertService.Prepare(section, parent, report);
            if (report.ok) TowerAlertService.ValidateScene(parent, report);
            if (report.ok) TowerAlertService.ReportCounts(parent, report);
            return parent;
        }

        static void Publish(Scene target, string path, GameObject old, GameObject candidate, bool exists)
        {
            var previous = exists ? File.ReadAllBytes(path) : null;
            var previousHash = previous == null ? null : TowerRecipeIO.Hash(previous);
            Undo.IncrementCurrentGroup();
            int undo = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Build Tower Section");
            bool saving = false;
            try
            {
                SceneManager.MoveGameObjectToScene(candidate, target);
                Undo.RegisterCreatedObjectUndo(candidate, "Build Tower Section");
                if (old != null) Undo.DestroyObjectImmediate(old);
                else
                {
                    var hand = EditorUtility.CreateGameObjectWithHideFlags("Hand Authored", HideFlags.None);
                    SceneManager.MoveGameObjectToScene(hand, target);
                    Undo.RegisterCreatedObjectUndo(hand, "Create Hand Authored Root");
                }
                if (exists && TowerRecipeIO.Hash(File.ReadAllBytes(path)) != previousHash || !exists && (File.Exists(path) || File.Exists(path + ".meta")))
                    throw new IOException("Scene changed on disk during the publish operation.");
                saving = true;
                if (!EditorSceneManager.SaveScene(target, path)) throw new IOException("Unity refused to save validation scene.");
                Undo.CollapseUndoOperations(undo);
            }
            catch
            {
                Undo.RevertAllDownToGroup(undo);
                if (candidate != null) Object.DestroyImmediate(candidate);
                // A failed Unity save must not evict the last good scene bytes or its GUID.
                if (saving && previous != null && (!File.Exists(path) || TowerRecipeIO.Hash(File.ReadAllBytes(path)) != previousHash))
                {
                    TowerRecipeIO.Replace(Path.GetFullPath(path), previous);
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                }
                else if (saving && !exists && (File.Exists(path) || File.Exists(path + ".meta")))
                {
                    if (!AssetDatabase.DeleteAsset(path))
                    {
                        File.Delete(path);
                        File.Delete(path + ".meta");
                        AssetDatabase.Refresh();
                    }
                }
                throw;
            }
        }
    }
}
