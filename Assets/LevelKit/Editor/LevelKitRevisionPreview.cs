using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace ActionAdventure.LevelKit.Editor
{
    /// <summary>Read-only geometry forecast for Unity's by-hierarchy prefab replacement.</summary>
    internal sealed class LevelKitRevisionPreview
    {
        readonly LevelKitPiece placed, target;
        readonly Dictionary<Object, HashSet<string>> properties;
        readonly Dictionary<Transform, Node> nodes = new();

        // Complex hierarchy edits are deliberately not simulated.
        internal bool IsPartial { get; }
        readonly struct Node
        {
            internal readonly Matrix4x4 Matrix;
            internal readonly Quaternion Rotation;
            internal readonly bool Visible;
            internal readonly Transform SceneTransform;
            internal Node(Matrix4x4 matrix, Quaternion rotation, bool visible, Transform sceneTransform)
            { Matrix = matrix; Rotation = rotation; Visible = visible; SceneTransform = sceneTransform; }
        }

        internal LevelKitRevisionPreview(LevelKitPiece placed, LevelKitPiece target)
        {
            this.placed = placed;
            this.target = target;
            properties = (PrefabUtility.GetPropertyModifications(placed.gameObject) ?? System.Array.Empty<PropertyModification>())
                .Where(p => p.target != null).GroupBy(p => p.target)
                .ToDictionary(g => g.Key, g => new HashSet<string>(g.Select(p => p.propertyPath)));
            IsPartial = PrefabUtility.GetAddedGameObjects(placed.gameObject).Count > 0 ||
                PrefabUtility.GetRemovedGameObjects(placed.gameObject).Count > 0 ||
                PrefabUtility.GetAddedComponents(placed.gameObject).Count > 0 ||
                PrefabUtility.GetRemovedComponents(placed.gameObject).Count > 0 ||
                properties.Keys.Any(o => o is LevelKitPiece || o is LevelKitOpening) ||
                properties.Any(kv => kv.Key is GameObject go && go != PrefabUtility.GetCorrespondingObjectFromSource(placed.gameObject) && kv.Value.Contains("m_Name"));
        }

        bool Overridden(Object asset, string path) => asset != null &&
            properties.TryGetValue(asset, out var paths) && paths.Contains(path);

        Vector3 Merge(Vector3 before, Vector3 live, Object asset, string property) => new Vector3(
            Overridden(asset, property + ".x") ? live.x : before.x,
            Overridden(asset, property + ".y") ? live.y : before.y,
            Overridden(asset, property + ".z") ? live.z : before.z);

        Quaternion Merge(Quaternion before, Quaternion live, Object asset) => new Quaternion(
            Overridden(asset, "m_LocalRotation.x") ? live.x : before.x,
            Overridden(asset, "m_LocalRotation.y") ? live.y : before.y,
            Overridden(asset, "m_LocalRotation.z") ? live.z : before.z,
            Overridden(asset, "m_LocalRotation.w") ? live.w : before.w).normalized;

        Node For(Transform t)
        {
            if (nodes.TryGetValue(t, out var node)) return node;
            if (t == target.transform)
                node = new Node(placed.transform.localToWorldMatrix, placed.transform.rotation, placed.gameObject.activeInHierarchy, placed.transform);
            else
            {
                var parent = For(t.parent);
                var live = parent.SceneTransform != null ? parent.SceneTransform.Find(t.name) : null;
                var position = t.localPosition;
                var rotation = t.localRotation;
                var scale = t.localScale;
                bool active = t.gameObject.activeSelf;
                if (live != null)
                {
                    var original = PrefabUtility.GetCorrespondingObjectFromSource(live);
                    position = Merge(position, live.localPosition, original, "m_LocalPosition");
                    rotation = Merge(rotation, live.localRotation, original);
                    scale = Merge(scale, live.localScale, original, "m_LocalScale");
                    if (Overridden(original != null ? original.gameObject : null, "m_IsActive")) active = live.gameObject.activeSelf;
                }
                node = new Node(parent.Matrix * Matrix4x4.TRS(position, rotation, scale), parent.Rotation * rotation, parent.Visible && active, live);
            }
            nodes.Add(t, node);
            return node;
        }

        internal Pose PoseFor(Transform t)
        {
            var node = For(t);
            return new Pose(node.Matrix.MultiplyPoint3x4(Vector3.zero), node.Rotation);
        }

        internal Vector3 ScaleFor(Transform t) => For(t).Matrix.lossyScale;

        internal void DrawWireframe(Color color)
        {
            foreach (var box in target.GetComponentsInChildren<BoxCollider>(true))
            {
                var node = For(box.transform);
                if (!node.Visible) continue;
                var size = box.size;
                var center = box.center;
                bool enabled = box.enabled, trigger = box.isTrigger;
                var live = node.SceneTransform != null ? node.SceneTransform.GetComponent<BoxCollider>() : null;
                if (live != null)
                {
                    var original = PrefabUtility.GetCorrespondingObjectFromSource(live);
                    size = Merge(size, live.size, original, "m_Size");
                    center = Merge(center, live.center, original, "m_Center");
                    if (Overridden(original, "m_Enabled")) enabled = live.enabled;
                    if (Overridden(original, "m_IsTrigger")) trigger = live.isTrigger;
                }
                if (enabled && !trigger)
                    using (new Handles.DrawingScope(color, node.Matrix)) Handles.DrawWireCube(center, size);
            }
            foreach (var mesh in target.GetComponentsInChildren<MeshCollider>(true))
            {
                var node = For(mesh.transform);
                if (!node.Visible) continue;
                bool enabled = mesh.enabled, trigger = mesh.isTrigger;
                var geometry = mesh.sharedMesh;
                var live = node.SceneTransform != null ? node.SceneTransform.GetComponent<MeshCollider>() : null;
                if (live != null)
                {
                    var original = PrefabUtility.GetCorrespondingObjectFromSource(live);
                    if (Overridden(original, "m_Mesh")) geometry = live.sharedMesh;
                    if (Overridden(original, "m_Enabled")) enabled = live.enabled;
                    if (Overridden(original, "m_IsTrigger")) trigger = live.isTrigger;
                }
                if (enabled && !trigger) LevelKitGuides.MeshWire(geometry, node.Matrix, color);
            }
        }
    }
}
