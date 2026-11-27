#if UNITY_EDITOR
using ActionAdventure.Traversal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// The level-side half of the authored mantle (PLAN §10.12): place a point on a selected lip in one action, and see
/// what was authored before Play.
///
/// Menu: Action Adventure → Mantle → Add Point On Selected Edge.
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
                  ", exit y=" + exit.y.ToString("0.00") + " at " + exit + ".");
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
#endif
