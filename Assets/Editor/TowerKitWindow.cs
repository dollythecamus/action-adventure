using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

internal sealed class TowerKitWindow : EditorWindow
{
    const string RootName = "Terrace Bands";
    const string Folder = "Assets/_Project/TowerKit";
    const string Workbench = "Assets/_Project/Scenes/00_TowerKitWorkbench.unity";
    const string UndoPlace = "Place Tower Piece";
    static readonly string[] Names = { "Deck", "Link", "Wall", "Portal" };
    static readonly Vector3[] Sizes = { new(4, .5f, 4), new(2, .5f, 4), new(4, 3, .5f), new(4, 3, .5f) };
    Transform band;
    int piece, rotation;
    float elevation;
    bool placing;

    [MenuItem("Action Adventure/Tower Kit/Open Palette")]
    static void OpenPalette() => GetWindow<TowerKitWindow>("Tower Kit");

    void OnEnable()
    {
        SceneView.duringSceneGui += DrawPlacement;
        Undo.undoRedoPerformed += CancelIfBandInvalid;
    }

    void OnDisable()
    {
        SceneView.duringSceneGui -= DrawPlacement;
        Undo.undoRedoPerformed -= CancelIfBandInvalid;
        placing = false;
        SceneView.RepaintAll();
    }

    void CancelIfBandInvalid()
    {
        if (placing && !ValidBand(band)) StopPlacing();
    }

    void StopPlacing()
    {
        placing = false;
        Repaint();
        SceneView.RepaintAll();
    }

    void OnGUI()
    {
        using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null))
        {
            elevation = EditorGUILayout.FloatField("New band elevation (m)", elevation);
            if (GUILayout.Button("Add and select terrace band") && !float.IsNaN(elevation) && !float.IsInfinity(elevation))
                band = AddBand(SceneManager.GetActiveScene(), elevation, true);
            band = (Transform)EditorGUILayout.ObjectField("Active band", band, typeof(Transform), true);
            CancelIfBandInvalid();
            piece = EditorGUILayout.Popup("Piece", piece, Names);
            rotation = EditorGUILayout.Popup("Yaw", rotation, new[] { "0°", "90°", "180°", "270°" });
            using (new EditorGUI.DisabledScope(!placing && (!ValidBand(band) || !AssetDatabase.LoadAssetAtPath<GameObject>(PathFor(piece)))))
            {
                if (GUILayout.Button(placing ? "Stop placing" : "Place in Scene view"))
                {
                    placing = !placing;
                    SceneView.RepaintAll();
                }
            }
            EditorGUILayout.HelpBox("Click on the band's horizontal plane to place. Esc cancels. Select the band in the Hierarchy and use Scene Visibility to isolate it. Preview snaps to a 0.5 m grid. Keep the band and its parent at scale (1, 1, 1).", MessageType.Info);
        }
    }

    void DrawPlacement(SceneView view)
    {
        if (!placing) return;
        Event e = Event.current;
        if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
        {
            StopPlacing();
            e.Use();
            return;
        }
        if (!ValidBand(band) || EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null)
        {
            StopPlacing();
            return;
        }
        int control = GUIUtility.GetControlID("Tower Kit Placement".GetHashCode(), FocusType.Passive);
        if (e.alt || Tools.viewToolActive || GUIUtility.hotControl != 0) return;
        var plane = new Plane(Vector3.up, band.position);
        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
        if (!plane.Raycast(ray, out float distance)) return;
        Vector3 hit = ray.GetPoint(distance);
        Vector3 p = Snap(hit, band.position);
        Quaternion q = Quaternion.Euler(0, rotation * 90, 0);
        if (e.type == EventType.Layout) HandleUtility.AddDefaultControl(control);
        if (e.type == EventType.MouseMove) view.Repaint();
        using (new Handles.DrawingScope(Color.cyan, Matrix4x4.TRS(p, q, Vector3.one)))
            Handles.DrawWireCube(new Vector3(0, Sizes[piece].y * (piece < 2 ? -.5f : .5f), 0), Sizes[piece]);
        if (e.type != EventType.MouseDown || e.button != 0 || e.shift || e.control || e.command ||
            HandleUtility.nearestControl != control) return;
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PathFor(piece));
        if (prefab)
        {
            Selection.activeGameObject = Place(prefab, band, p, q, true);
            e.Use();
        }
    }

    static bool ValidBand(Transform t) => t && t.parent && !t.parent.parent && t.parent.name == RootName &&
        t.localScale == Vector3.one && t.parent.localScale == Vector3.one &&
        t.gameObject.scene == SceneManager.GetActiveScene();

    internal static Vector3 Snap(Vector3 point, Vector3 origin) => new(
        origin.x + Mathf.Round((point.x - origin.x) * 2f) * .5f, origin.y,
        origin.z + Mathf.Round((point.z - origin.z) * 2f) * .5f);

    internal static Transform AddBand(Scene scene, float y, bool undo)
    {
        if (undo) { Undo.IncrementCurrentGroup(); Undo.SetCurrentGroupName("Add Terrace Band"); }
        int group = Undo.GetCurrentGroup();
        Transform root = System.Array.Find(scene.GetRootGameObjects(), go => go.name == RootName)?.transform;
        if (!root)
        {
            root = new GameObject(RootName).transform;
            SceneManager.MoveGameObjectToScene(root.gameObject, scene);
            if (undo) Undo.RegisterCreatedObjectUndo(root.gameObject, "Add Terrace Band");
        }
        var go = new GameObject(GameObjectUtility.GetUniqueNameForSibling(root, "Band"));
        go.transform.SetParent(root, false);
        go.transform.position = new Vector3(root.position.x, y, root.position.z);
        if (undo)
        {
            Undo.RegisterCreatedObjectUndo(go, "Add Terrace Band");
            Undo.CollapseUndoOperations(group);
            Selection.activeGameObject = go;
            EditorSceneManager.MarkSceneDirty(scene);
        }
        return go.transform;
    }

    internal static GameObject Place(GameObject prefab, Transform parent, Vector3 p, Quaternion q, bool undo)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        go.transform.SetPositionAndRotation(p, q);
        PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
        if (undo)
        {
            Undo.RegisterCreatedObjectUndo(go, UndoPlace);
            EditorSceneManager.MarkSceneDirty(parent.gameObject.scene);
        }
        return go;
    }

    static string PathFor(int index) => $"{Folder}/{Names[index]}.prefab";

    [MenuItem("Action Adventure/Tower Kit/Create Workbench")]
    internal static void CreateWorkbench()
    {
        if (File.Exists(Workbench)) { Debug.Log("Tower Kit workbench already exists; it was not overwritten."); return; }
        if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null) return;
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            var loaded = SceneManager.GetSceneAt(i);
            if (loaded.isDirty || string.IsNullOrEmpty(loaded.path))
            { Debug.LogWarning("Save your open scenes before creating the Tower Kit workbench."); return; }
        }
        Scene previous = SceneManager.GetActiveScene();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Additive);
        try
        {
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/_Project", "TowerKit");
            for (int i = 0; i < Names.Length; i++) EnsurePrefab(i, scene);
            Transform parent = AddBand(scene, 0, false);
            Seed(0, parent, 0, 0); Seed(0, parent, 0, 4); Seed(1, parent, 3, 4);
            Seed(3, parent, 0, 2); Seed(2, parent, 0, 6);
            var camera = System.Array.Find(scene.GetRootGameObjects(), go => go.GetComponent<Camera>());
            if (camera) camera.transform.SetPositionAndRotation(new Vector3(9, 9, -9), Quaternion.LookRotation(new Vector3(-9, -9, 12)));
            if (!EditorSceneManager.SaveScene(scene, Workbench)) Debug.LogError("Could not save the Tower Kit workbench.");
        }
        finally
        {
            EditorSceneManager.CloseScene(scene, true);
            if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
        }
    }

    static void Seed(int index, Transform parent, float x, float z) =>
        Place(AssetDatabase.LoadAssetAtPath<GameObject>(PathFor(index)), parent, new Vector3(x, 0, z), Quaternion.identity, false);

    static void EnsurePrefab(int index, Scene scene)
    {
        string path = PathFor(index);
        if (File.Exists(path)) return;
        var root = new GameObject(Names[index]);
        try
        {
            SceneManager.MoveGameObjectToScene(root, scene);
            if (index == 3)
            {
                Box(root.transform, "Left jamb", new Vector3(-1.5f, 1.5f, 0), new Vector3(1, 3, .5f));
                Box(root.transform, "Right jamb", new Vector3(1.5f, 1.5f, 0), new Vector3(1, 3, .5f));
                Box(root.transform, "Lintel", new Vector3(0, 2.75f, 0), new Vector3(2, .5f, .5f));
            }
            else Box(root.transform, "Blockout", new Vector3(0, Sizes[index].y * (index < 2 ? -.5f : .5f), 0), Sizes[index]);
            if (!PrefabUtility.SaveAsPrefabAsset(root, path)) throw new IOException("Could not save prefab at " + path);
        }
        finally { DestroyImmediate(root); }
    }

    static void Box(Transform parent, string label, Vector3 p, Vector3 size)
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = label;
        if (cube.scene != parent.gameObject.scene) SceneManager.MoveGameObjectToScene(cube, parent.gameObject.scene);
        cube.transform.SetParent(parent, false);
        cube.transform.localPosition = p;
        cube.transform.localScale = size;
    }
}
