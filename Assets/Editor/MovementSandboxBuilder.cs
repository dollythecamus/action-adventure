#if UNITY_EDITOR
using ActionAdventure.Enemies;
using ActionAdventure.Player;
using ActionAdventure.Systems;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MovementSandboxBuilder
{
    private const string ScenePath = "Assets/_Project/Scenes/99_MovementSandbox.unity";
    private const string ArtFolder = "Assets/_Project/Art/Materials/MovementSandbox";

    [MenuItem("Action Adventure/Build Movement Sandbox")]
    public static void Build()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject root = new GameObject("Movement Sandbox — Climb + Dash + Slice");

        Material floorMat = MakeMaterial("Sandbox Floor", new Color(0.22f, 0.25f, 0.29f));
        Material climbMat = MakeMaterial("Climb Test — Amber", new Color(0.86f, 0.48f, 0.15f));
        Material dashMat = MakeMaterial("Dash Test — Cyan", new Color(0.12f, 0.62f, 0.72f));
        Material markerMat = MakeMaterial("Route Markers", new Color(0.86f, 0.83f, 0.68f));
        Material consoleMat = MakeMaterial("Console — Blue", new Color(0.2f, 0.55f, 0.85f));
        Material doorMat = MakeMaterial("Security Door", new Color(0.35f, 0.37f, 0.42f));
        Material droneMat = MakeMaterial("Sentry Drone", new Color(0.55f, 0.2f, 0.2f));
        Material vaultMat = MakeMaterial("Vault Wall", new Color(0.30f, 0.33f, 0.38f));
        Material goalMat = MakeMaterial("Vault Goal", new Color(0.35f, 0.9f, 0.5f));

        // ---------- movement routes (unchanged from the 2026-11-12 prototype) ----------
        Cube(root.transform, "Ground", new Vector3(0f, -0.5f, 10f), new Vector3(36f, 1f, 38f), floorMat);
        Cube(root.transform, "Climb Wall", new Vector3(-7f, 2.5f, 8f), new Vector3(5f, 5f, 0.7f), climbMat);
        Cube(root.transform, "Climb Landing", new Vector3(-7f, 4.9f, 11f), new Vector3(5f, 0.8f, 6f), climbMat);
        Cube(root.transform, "Climb Approach Marker", new Vector3(-7f, 0.08f, 4.6f), new Vector3(4f, 0.12f, 0.3f), markerMat);
        Cube(root.transform, "Climb Top Marker", new Vector3(-7f, 5.34f, 13.1f), new Vector3(4f, 0.12f, 0.3f), markerMat);

        Cube(root.transform, "Dash Platform 1", new Vector3(5f, 1.2f, 6f), new Vector3(4f, 0.5f, 3f), dashMat);
        Cube(root.transform, "Dash Platform 2", new Vector3(8f, 3.6f, 10f), new Vector3(4f, 0.5f, 3f), dashMat);
        Cube(root.transform, "Dash Platform 3", new Vector3(4f, 6f, 14f), new Vector3(4f, 0.5f, 3f), dashMat);
        Cube(root.transform, "Dash Goal Platform", new Vector3(8f, 8.4f, 18f), new Vector3(5f, 0.5f, 5f), dashMat);
        Cube(root.transform, "Dash Height Marker 1", new Vector3(2.4f, 1.5f, 6f), new Vector3(0.15f, 3f, 0.15f), markerMat);
        Cube(root.transform, "Dash Height Marker 2", new Vector3(5.4f, 4f, 10f), new Vector3(0.15f, 8f, 0.15f), markerMat);
        Cube(root.transform, "Dash Height Marker 3", new Vector3(2.4f, 6.5f, 14f), new Vector3(0.15f, 13f, 0.15f), markerMat);

        // ---------- gameplay slice: hack console → security door → vault ----------
        Cube(root.transform, "Vault Wall West", new Vector3(8.7f, 1.5f, 4f), new Vector3(0.6f, 3f, 6.6f), vaultMat);
        Cube(root.transform, "Vault Wall East", new Vector3(15.3f, 1.5f, 4f), new Vector3(0.6f, 3f, 6.6f), vaultMat);
        Cube(root.transform, "Vault Wall Back", new Vector3(12f, 1.5f, 7.3f), new Vector3(6.6f, 3f, 0.6f), vaultMat);
        Cube(root.transform, "Vault Goal Pad", new Vector3(12f, 0.2f, 5.2f), new Vector3(3f, 0.4f, 3f), goalMat);

        GameObject doorObject = Cube(root.transform, "Security Door", new Vector3(12f, 1.5f, 1f), new Vector3(6f, 3f, 0.7f), doorMat);
        SecurityDoor door = doorObject.AddComponent<SecurityDoor>();

        GameObject consolePillar = Cube(root.transform, "Hack Console", new Vector3(12f, 1.1f, -3f), new Vector3(0.9f, 2.2f, 0.9f), consoleMat);
        GameObject consoleRing = Cylinder(root.transform, "Console Ring", new Vector3(12f, 1.9f, -3f), new Vector3(0.9f, 0.08f, 0.9f), consoleMat);

        GameObject consoleLabelObject = new GameObject("Console Status — world label");
        consoleLabelObject.transform.SetParent(root.transform);
        consoleLabelObject.transform.position = new Vector3(12f, 3.05f, -3f);
        consoleLabelObject.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        TextMesh consoleLabel = consoleLabelObject.AddComponent<TextMesh>();
        consoleLabel.text = "BRAIN INTERFACE\nconsole";
        consoleLabel.characterSize = 0.055f;
        consoleLabel.fontSize = 42;
        consoleLabel.anchor = TextAnchor.MiddleCenter;
        consoleLabel.alignment = TextAlignment.Center;
        consoleLabel.color = new Color(0.85f, 0.93f, 1f);

        GameObject goalLabelObject = new GameObject("Vault Goal — world label");
        goalLabelObject.transform.SetParent(root.transform);
        goalLabelObject.transform.position = new Vector3(12f, 1.1f, 5.2f);
        goalLabelObject.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        TextMesh goalLabel = goalLabelObject.AddComponent<TextMesh>();
        goalLabel.text = "VAULT GOAL";
        goalLabel.characterSize = 0.07f;
        goalLabel.fontSize = 42;
        goalLabel.anchor = TextAnchor.MiddleCenter;
        goalLabel.alignment = TextAlignment.Center;
        goalLabel.color = new Color(0.6f, 1f, 0.75f);

        // ---------- player ----------
        GameObject player = new GameObject("Player — First Person");
        player.transform.SetParent(root.transform);
        player.transform.position = new Vector3(-7f, 0.05f, 0f);
        player.transform.rotation = Quaternion.identity;
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.32f;
        cc.center = new Vector3(0f, 0.9f, 0f);
        cc.stepOffset = 0.3f;
        cc.slopeLimit = 48f;
        SandboxMovementController movement = player.AddComponent<SandboxMovementController>();
        PlayerCombat combat = player.AddComponent<PlayerCombat>();

        GameObject camera = new GameObject("Player Camera");
        camera.transform.SetParent(player.transform);
        camera.transform.localPosition = new Vector3(0f, 1.62f, 0f);
        camera.tag = "MainCamera";
        Camera cam = camera.AddComponent<Camera>();
        cam.fieldOfView = 75f;
        cam.nearClipPlane = 0.08f;
        camera.AddComponent<AudioListener>();

        // ---------- sentries ----------
        SentryDrone sentryOne = BuildSentry(root.transform, "Sentry 1", new Vector3(10.2f, 1.5f, -5.2f),
            new Vector3(10.2f, 1.5f, -5.2f), new Vector3(14.2f, 1.5f, -1.8f), droneMat);
        SentryDrone sentryTwo = BuildSentry(root.transform, "Sentry 2", new Vector3(9.8f, 1.5f, -7.2f),
            new Vector3(9.8f, 1.5f, -7.2f), new Vector3(14.8f, 1.5f, -6.4f), droneMat);

        HackConsole console = consolePillar.AddComponent<HackConsole>();

        // ---------- wiring (AddComponent never fills references) ----------
        Wire(movement, "view", camera.transform);
        Wire(combat, "view", camera.transform);
        Wire(combat, "movement", movement);
        Wire(door, "blocker", doorObject.GetComponent<Collider>());
        Wire(sentryOne, "target", player.transform);
        Wire(sentryTwo, "target", player.transform);
        Wire(console, "player", player.transform);
        Wire(console, "view", camera.transform);
        Wire(console, "door", door);
        Wire(console, "statusLabel", consoleLabel);
        Wire(console, "ringRenderer", consoleRing.GetComponent<Renderer>());
        WireArray(console, "wiredSentries", new Object[] { sentryOne, sentryTwo });

        AssertWired(movement, "view");
        AssertWired(combat, "view", "movement");
        AssertWired(sentryOne, "target", "bodyRenderer");
        AssertWired(sentryTwo, "target", "bodyRenderer");
        AssertWired(console, "player", "view", "door", "statusLabel", "ringRenderer", "wiredSentries");
        AssertWired(door, "blocker");

        // ---------- light, labels, ambience ----------
        GameObject lightObject = new GameObject("Sandbox Directional Light");
        lightObject.transform.SetParent(root.transform);
        lightObject.transform.rotation = Quaternion.Euler(48f, -30f, 0f);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;

        GameObject text = new GameObject("Controls — world label");
        text.transform.SetParent(root.transform);
        text.transform.position = new Vector3(-10.5f, 2.6f, 2.8f);
        TextMesh label = text.AddComponent<TextMesh>();
        label.text = "WASD move  |  Mouse look  |  SPACE jump\n" +
                     "HOLD E at a wall: climb (tops out — keep holding E)\n" +
                     "F: DASH in the look direction  (Space+F = up)\n" +
                     "LMB: data spike   |   Q at the console: hack\n" +
                     "ESC unlocks the mouse";
        label.characterSize = 0.033f;
        label.fontSize = 36;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.color = Color.white;

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.36f, 0.4f, 0.47f);
        RenderSettings.ambientEquatorColor = new Color(0.23f, 0.25f, 0.28f);
        RenderSettings.ambientGroundColor = new Color(0.12f, 0.12f, 0.13f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.42f, 0.46f, 0.52f);
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 35f;
        RenderSettings.fogEndDistance = 90f;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AddToBuildSettings(ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("Movement sandbox built at " + ScenePath + " with climb, dash and the hack/vault slice.");
    }

    private static SentryDrone BuildSentry(Transform parent, string name, Vector3 start, Vector3 patrolA, Vector3 patrolB, Material material)
    {
        GameObject root = new GameObject(name);
        root.transform.SetParent(parent);
        root.transform.position = start;

        GameObject body = Cube(root.transform, name + " Body", Vector3.zero, new Vector3(0.9f, 0.45f, 0.9f), material, worldSpace: false);
        body.AddComponent<SphereCollider>().radius = 0.55f;

        Cube(root.transform, name + " Eye", new Vector3(0f, 0f, 0.48f), new Vector3(0.28f, 0.18f, 0.12f),
            MakeMaterial("Sentry Eye", new Color(1f, 0.35f, 0.3f)), worldSpace: false);

        GameObject anchorA = new GameObject(name + " Patrol A");
        anchorA.transform.SetParent(parent);
        anchorA.transform.position = patrolA;

        GameObject anchorB = new GameObject(name + " Patrol B");
        anchorB.transform.SetParent(parent);
        anchorB.transform.position = patrolB;

        SentryDrone drone = root.AddComponent<SentryDrone>();
        Wire(drone, "pointA", anchorA.transform);
        Wire(drone, "pointB", anchorB.transform);
        Wire(drone, "bodyRenderer", body.GetComponent<Renderer>());
        return drone;
    }

    private static Material MakeMaterial(string name, Color color)
    {
        if (!AssetDatabase.IsValidFolder("Assets/_Project/Art/Materials"))
            AssetDatabase.CreateFolder("Assets/_Project/Art", "Materials");
        if (!AssetDatabase.IsValidFolder(ArtFolder))
            AssetDatabase.CreateFolder("Assets/_Project/Art/Materials", "MovementSandbox");

        string path = ArtFolder + "/" + name.Replace(" ", "_") + ".mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.name = name;
        material.color = color;
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static GameObject Cube(Transform parent, string name, Vector3 position, Vector3 scale, Material material, bool worldSpace = true)
    {
        GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        gameObject.name = name;
        gameObject.transform.SetParent(parent);
        if (worldSpace) gameObject.transform.position = position;
        else gameObject.transform.localPosition = position;
        gameObject.transform.localScale = scale;
        gameObject.GetComponent<Renderer>().sharedMaterial = material;
        return gameObject;
    }

    private static GameObject Cylinder(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        gameObject.name = name;
        gameObject.transform.SetParent(parent);
        gameObject.transform.position = position;
        gameObject.transform.localScale = scale;
        gameObject.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(gameObject.GetComponent<Collider>());
        return gameObject;
    }

    private static void Wire(Object target, string field, Object value)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(field);
        if (property == null)
        {
            Debug.LogError("MovementSandboxBuilder: no serialized field '" + field + "' on " + target.name);
            return;
        }
        property.objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void WireArray(Object target, string field, Object[] values)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(field);
        if (property == null)
        {
            Debug.LogError("MovementSandboxBuilder: no serialized array '" + field + "' on " + target.name);
            return;
        }
        property.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
            property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AssertWired(Object target, params string[] fields)
    {
        SerializedObject serialized = new SerializedObject(target);
        foreach (string field in fields)
        {
            SerializedProperty property = serialized.FindProperty(field);
            if (property == null)
            {
                Debug.LogError("MovementSandboxBuilder: unreachable field '" + field + "' on " + target.name);
                continue;
            }
            bool filled = property.propertyType == SerializedPropertyType.ObjectReference
                ? property.objectReferenceValue != null
                : property.arraySize > 0;
            if (!filled) Debug.LogError("MovementSandboxBuilder: '" + field + "' on " + target.name + " is null after wiring");
        }
    }

    private static void AddToBuildSettings(string path)
    {
        EditorBuildSettingsScene[] oldScenes = EditorBuildSettings.scenes;
        foreach (EditorBuildSettingsScene entry in oldScenes)
            if (entry.path == path) return;
        EditorBuildSettingsScene[] next = new EditorBuildSettingsScene[oldScenes.Length + 1];
        System.Array.Copy(oldScenes, next, oldScenes.Length);
        next[next.Length - 1] = new EditorBuildSettingsScene(path, true);
        EditorBuildSettings.scenes = next;
    }
}
#endif
