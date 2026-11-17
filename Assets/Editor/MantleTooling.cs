#if UNITY_EDITOR
using System.Collections.Generic;
using ActionAdventure.Traversal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// The level-side half of the authored mantle (PLAN §10.12): place a point on a selected lip in one action, see what
/// was authored before Play, and catch unreachable exits in the editor instead of in a playtest.
///
/// Menus: Action Adventure → Mantle → Add Point On Selected Edge · Validate Mantle Points.
/// </summary>
public static class MantleTooling
{
    public const string MantleLayerName = "Mantle";
    private const float VolumeThickness = 0.3f;
    private const float DefaultReach = 1.9f;
    private const float DefaultBandLow = -0.2f;
    private const float DefaultBandHigh = 2.6f;
    private const float DefaultDuration = 0.5f;
    private const float ExitInset = 0.45f;

    // ---------- menus ----------

    [MenuItem("Action Adventure/Mantle/Add Point On Selected Edge", false, 10)]
    public static void AddPointOnSelectedEdge()
    {
        GameObject selected = Selection.activeGameObject;
        if (selected == null)
        {
            Debug.LogWarning("[MantleTooling] select the wall or ledge geometry first.");
            return;
        }

        if (!TryDescribe(selected, out Bounds bounds))
        {
            Debug.LogWarning("[MantleTooling] '" + selected.name + "' has no renderer or collider to measure.");
            return;
        }

        Vector3 axis = ThinnestHorizontalAxis(bounds);
        Vector3 pivot = SceneView.lastActiveSceneView != null
            ? SceneView.lastActiveSceneView.pivot
            : bounds.center + Vector3.back * 5f;

        Vector3 positive = bounds.center + axis * AxisExtent(bounds, axis);
        Vector3 negative = bounds.center - axis * AxisExtent(bounds, axis);
        Vector3 normal = (pivot - positive).sqrMagnitude <= (pivot - negative).sqrMagnitude ? axis : -axis;

        MantlePoint point = PlacePoint(selected, normal, DefaultReach, DefaultBandLow, DefaultBandHigh, DefaultDuration,
            MantleStyle.PullUp, MantleSource.Any, true);

        if (point == null) return;

        Selection.activeGameObject = point.gameObject;
        Vector3 exit = point.Exit.position;
        Debug.Log("[MantleTooling] point placed on '" + selected.name + "' — entry " + normal +
                  ", exit y=" + exit.y.ToString("0.00") + " at " + exit +
                  ". Run Validate Mantle Points before playing.");
    }

    [MenuItem("Action Adventure/Mantle/Validate Mantle Points", false, 11)]
    public static void ValidateMenu()
    {
        List<MantleIssue> issues = Validate();
        MantleValidatorWindow.Open(issues);
    }

    // ---------- placement ----------

    /// <summary>
    /// Creates the trigger volume + authored exit on one face of <paramref name="geometry"/> and returns the point.
    /// The volume is parented to the geometry so it moves with it; the exit is placed on the real surface under the
    /// lip by a downward ray, printed so the author can see what was chosen.
    /// </summary>
    public static MantlePoint PlacePoint(GameObject geometry, Vector3 entryNormal, float reach, float bandLow,
        float bandHigh, float duration, MantleStyle style, MantleSource source, bool registerUndo)
    {
        if (geometry == null) return null;
        if (!TryDescribe(geometry, out Bounds bounds))
        {
            Debug.LogWarning("[MantleTooling] '" + geometry.name + "' has no renderer or collider.");
            return null;
        }

        entryNormal.y = 0f;
        if (entryNormal.sqrMagnitude < 0.0001f)
        {
            Debug.LogWarning("[MantleTooling] entry normal must be horizontal.");
            return null;
        }
        entryNormal.Normalize();

        Vector3 lateral = Vector3.Cross(Vector3.up, entryNormal).normalized;
        float depthExtent = AxisExtent(bounds, entryNormal);
        float widthExtent = AxisExtent(bounds, lateral);
        float heightExtent = bounds.extents.y;

        Vector3 faceCentre = bounds.center + entryNormal * depthExtent;

        GameObject previous = geometry.transform.Find("Mantle Volume") != null
            ? geometry.transform.Find("Mantle Volume").gameObject
            : null;
        if (previous != null)
        {
            if (registerUndo) Undo.DestroyObjectImmediate(previous);
            else Object.DestroyImmediate(previous);
            Debug.Log("[MantleTooling] replaced the existing Mantle Volume on '" + geometry.name + "'.");
        }

        GameObject volumeObject = new GameObject("Mantle Volume");
        volumeObject.transform.SetParent(geometry.transform, false);
        volumeObject.transform.rotation = geometry.transform.rotation;
        volumeObject.transform.position = faceCentre;

        int mantleLayer = LayerMask.NameToLayer(MantleLayerName);
        volumeObject.layer = mantleLayer >= 0 ? mantleLayer : geometry.layer;

        BoxCollider volume = volumeObject.AddComponent<BoxCollider>();
        volume.isTrigger = true;
        volume.size = LocalSize(geometry.transform, lateral, entryNormal, widthExtent * 2f, heightExtent * 2f, VolumeThickness);

        GameObject exitObject = new GameObject("Exit");
        exitObject.transform.SetParent(geometry.transform, true);

        Vector3 exitPlanar = new Vector3(
            faceCentre.x - entryNormal.x * ExitInset,
            bounds.max.y + 1.5f,
            faceCentre.z - entryNormal.z * ExitInset);

        // Colliders created or moved this frame are not queryable until the physics scene catches up; without this
        // the exit ray misses and the exit falls back to the wall's own top (i.e. inside the ledge behind it).
        Physics.SyncTransforms();

        float surfaceY = bounds.max.y;
        RaycastHit hit;
        if (Physics.Raycast(exitPlanar, Vector3.down, out hit, heightExtent * 2f + 4f, ~0, QueryTriggerInteraction.Ignore)
            && !hit.collider.transform.IsChildOf(geometry.transform))
        {
            surfaceY = hit.point.y;
        }

        exitObject.transform.position = new Vector3(exitPlanar.x, surfaceY + 0.02f, exitPlanar.z);

        MantlePoint point = volumeObject.AddComponent<MantlePoint>();
        SerializedObject serialized = new SerializedObject(point);
        serialized.FindProperty("exit").objectReferenceValue = exitObject.transform;
        serialized.FindProperty("entryNormal").vector3Value = entryNormal;
        serialized.FindProperty("reach").floatValue = reach;
        serialized.FindProperty("heightBandLow").floatValue = bandLow;
        serialized.FindProperty("heightBandHigh").floatValue = bandHigh;
        serialized.FindProperty("duration").floatValue = duration;
        serialized.FindProperty("style").enumValueIndex = (int)style;
        serialized.FindProperty("usableFrom").enumValueIndex = (int)source;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        if (registerUndo)
        {
            Undo.RegisterCreatedObjectUndo(volumeObject, "Add Mantle Point");
            Undo.RegisterCreatedObjectUndo(exitObject, "Add Mantle Exit");
        }

        EditorSceneManager.MarkSceneDirty(geometry.scene);
        return point;
    }

    private static Vector3 LocalSize(Transform owner, Vector3 lateral, Vector3 normal, float width, float height, float thickness)
    {
        Vector3 worldSize = Vector3.zero;
        worldSize += Abs(lateral) * width;
        worldSize += Vector3.up * height;
        worldSize += Abs(normal) * thickness;

        Vector3 scale = owner.lossyScale;
        return new Vector3(
            worldSize.x / Mathf.Max(0.0001f, Mathf.Abs(scale.x)),
            worldSize.y / Mathf.Max(0.0001f, Mathf.Abs(scale.y)),
            worldSize.z / Mathf.Max(0.0001f, Mathf.Abs(scale.z)));
    }

    private static Vector3 Abs(Vector3 vector)
    {
        return new Vector3(Mathf.Abs(vector.x), Mathf.Abs(vector.y), Mathf.Abs(vector.z));
    }

    // ---------- validation ----------

    public sealed class MantleIssue
    {
        public MantlePoint Point;
        public string Message;
        public bool IsWarning;
    }

    /// <summary>
    /// R8: an unreachable exit is an authoring error, reported here — never discovered by a player.
    /// </summary>
    public static List<MantleIssue> Validate()
    {
        List<MantleIssue> issues = new List<MantleIssue>();
        Physics.SyncTransforms();
        MantlePoint[] points = Object.FindObjectsByType<MantlePoint>(FindObjectsInactive.Exclude);

        foreach (MantlePoint point in points)
        {
            if (point == null) continue;

            if (!point.HasExit)
            {
                Add(issues, point, "no Exit transform — nothing authored to land on", false);
                continue;
            }

            Vector3 exit = point.Exit.position;
            BoxCollider volume = point.Volume;

            if (volume == null)
            {
                Add(issues, point, "no BoxCollider volume", false);
                continue;
            }

            if (volume.bounds.size.y < 0.4f)
                Add(issues, point, "volume is " + volume.bounds.size.y.ToString("0.00") + " m tall — the grab band is unusable", true);

            if (point.HeightBandHigh <= point.HeightBandLow)
                Add(issues, point, "grab band is empty (low " + point.HeightBandLow + " ≥ high " + point.HeightBandHigh + ")", false);

            // Band against the face's own base. Her Q-E answer (2026-11-17) is that a tall face is grabbed from a jump or
            // a higher ledge, so a band starting above the floor is **design, not an error** — but the author should see
            // the number that decides it, because this is the exact arithmetic that made the amber wall feel broken.
            Transform host = point.transform.parent;
            if (host != null)
            {
                Bounds hostBounds = new Bounds(host.position, Vector3.zero);
                bool measured = false;
                Renderer hostRenderer = host.GetComponent<Renderer>();
                Collider hostCollider = host.GetComponent<Collider>();
                if (hostRenderer != null) { hostBounds = hostRenderer.bounds; measured = true; }
                else if (hostCollider != null) { hostBounds = hostCollider.bounds; measured = true; }

                if (measured)
                {
                    float lowestGrabFeet = exit.y - point.HeightBandHigh;
                    float aboveBase = lowestGrabFeet - hostBounds.min.y;
                    if (aboveBase > 0.3f)
                    {
                        Add(issues, point, "grab starts " + aboveBase.ToString("0.0") +
                            " m above the wall base — needs a jump or a higher ledge (her rule, not an error)", true);
                    }
                }
            }

            if (point.Duration <= 0.1f)
                Add(issues, point, "duration is at the floor — the mantle will read as a teleport", true);

            // exit inside geometry
            float radius = 0.3f;
            Vector3 bottom = exit + Vector3.up * (radius + 0.02f);
            Vector3 top = exit + Vector3.up * (1.8f - radius);
            Collider[] overlaps = new Collider[8];
            int count = Physics.OverlapCapsuleNonAlloc(bottom, top, radius, overlaps, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider other = overlaps[i];
                if (other == null) continue;
                if (other.transform == point.transform || other.transform.IsChildOf(point.transform)) continue;
                if (other.transform == point.Exit || other.transform.IsChildOf(point.Exit)) continue;
                Add(issues, point, "exit is inside geometry ('" + other.name + "') — she would land inside a collider", false);
                break;
            }

            // floor under the exit
            RaycastHit floor;
            if (!Physics.Raycast(exit + Vector3.up * 0.1f, Vector3.down, out floor, 1.4f, ~0, QueryTriggerInteraction.Ignore))
                Add(issues, point, "no floor under the exit — she would fall straight through", false);

            // entry side blocked
            Vector3 normal = point.EntryNormal;
            Vector3 probeCentre = volume.bounds.center + normal * 0.6f;
            Vector3 halfExtents = new Vector3(
                Mathf.Max(0.2f, volume.bounds.extents.x * 0.5f),
                Mathf.Max(0.2f, volume.bounds.extents.y * 0.5f),
                Mathf.Max(0.2f, volume.bounds.extents.z * 0.5f));
            Collider[] blockers = Physics.OverlapBox(probeCentre, halfExtents, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
            foreach (Collider blocker in blockers)
            {
                if (blocker == null) continue;
                if (blocker.transform == point.transform || blocker.transform.IsChildOf(point.transform)) continue;
                if (blocker.transform == point.transform.parent) continue;
                Add(issues, point, "entry face is blocked by '" + blocker.name + "' — nothing can stand there to grab", true);
                break;
            }
        }

        // two points on top of each other
        for (int i = 0; i < points.Length; i++)
        {
            for (int j = i + 1; j < points.Length; j++)
            {
                if (points[i] == null || points[j] == null) continue;
                if (Vector3.Distance(points[i].transform.position, points[j].transform.position) < 0.3f)
                    Add(issues, points[j], "another mantle point is within 0.3 m — they will fight", true);
            }
        }

        // climbable-looking faces with no authored point
        Collider[] sceneColliders = Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude);
        foreach (Collider collider in sceneColliders)
        {
            if (collider == null || collider.isTrigger) continue;
            if (collider.GetComponentInParent<MantlePoint>() != null) continue;

            Bounds bounds = collider.bounds;
            if (bounds.size.y < 1.5f) continue;

            float minHorizontal = Mathf.Min(bounds.size.x, bounds.size.z);
            float maxHorizontal = Mathf.Max(bounds.size.x, bounds.size.z);
            if (minHorizontal > 1.0f || maxHorizontal < 1.4f) continue;

            bool covered = false;
            foreach (MantlePoint point in points)
            {
                if (point == null) continue;
                if (Vector3.Distance(point.transform.position, bounds.center) <= 3f)
                {
                    covered = true;
                    break;
                }
            }

            if (!covered)
            {
                string message = "vertical face '" + collider.name + "' looks climbable but has no mantle point within 3 m";
                issues.Add(new MantleIssue { Point = null, Message = message, IsWarning = true });
                Debug.LogWarning("[MantleTooling] " + collider.name + ": " + message);
            }
        }

        int errors = 0;
        int warnings = 0;
        foreach (MantleIssue issue in issues)
        {
            if (issue.IsWarning) warnings++;
            else errors++;
        }

        Debug.Log("[MantleTooling] validate: " + points.Length + " points, " + errors + " errors, " + warnings +
                  " warnings. " + (issues.Count == 0 ? "Sandbox clean." : "See the Mantle Validator window; click a row to select it."));

        return issues;
    }

    public static void Add(List<MantleIssue> issues, MantlePoint point, string message, bool warning)
    {
        issues.Add(new MantleIssue { Point = point, Message = message, IsWarning = warning });
        string name = point != null ? point.name + " @ " + point.transform.position : "(scene)";
        if (warning) Debug.LogWarning("[MantleTooling] " + name + ": " + message);
        else Debug.LogError("[MantleTooling] " + name + ": " + message);
    }

    // ---------- geometry helpers ----------

    public static bool TryDescribe(GameObject target, out Bounds bounds)
    {
        bounds = new Bounds(target.transform.position, Vector3.one);
        bool found = false;

        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer != null)
        {
            bounds = renderer.bounds;
            found = true;
        }
        else
        {
            Collider collider = target.GetComponent<Collider>();
            if (collider != null)
            {
                bounds = collider.bounds;
                found = true;
            }
        }

        return found;
    }

    public static float AxisExtent(Bounds bounds, Vector3 axis)
    {
        axis = axis.normalized;
        return Mathf.Abs(axis.x) * bounds.extents.x + Mathf.Abs(axis.y) * bounds.extents.y + Mathf.Abs(axis.z) * bounds.extents.z;
    }

    private static Vector3 ThinnestHorizontalAxis(Bounds bounds)
    {
        return bounds.size.x <= bounds.size.z ? Vector3.right : Vector3.forward;
    }
}

/// <summary>Lists what the validator found; clicking a row selects the offending point in the Scene view.</summary>
public sealed class MantleValidatorWindow : EditorWindow
{
    private List<MantleTooling.MantleIssue> _issues = new List<MantleTooling.MantleIssue>();
    private Vector2 _scroll;

    public static void Open(List<MantleTooling.MantleIssue> issues)
    {
        MantleValidatorWindow window = GetWindow<MantleValidatorWindow>("Mantle Validator");
        window._issues = issues ?? new List<MantleTooling.MantleIssue>();
        window.Repaint();
    }

    private void OnGUI()
    {
        if (GUILayout.Button("Re-validate this scene")) _issues = MantleTooling.Validate();
        EditorGUILayout.Space();

        if (_issues.Count == 0)
        {
            EditorGUILayout.HelpBox("No issues: every authored mantle point has a reachable exit.", MessageType.Info);
            return;
        }

        _scroll = EditorGUILayout.BeginScrollView(_scroll);
        foreach (MantleTooling.MantleIssue issue in _issues)
        {
            string label = (issue.IsWarning ? "⚠ " : "✖ ") + issue.Message;
            if (issue.Point != null && GUILayout.Button(label, EditorStyles.wordWrappedLabel))
            {
                Selection.activeGameObject = issue.Point.gameObject;
                EditorGUIUtility.PingObject(issue.Point.gameObject);
                SceneView.lastActiveSceneView?.FrameSelected();
            }
            else if (issue.Point == null)
            {
                EditorGUILayout.LabelField(label, EditorStyles.wordWrappedLabel);
            }
        }
        EditorGUILayout.EndScrollView();
    }
}
#endif
