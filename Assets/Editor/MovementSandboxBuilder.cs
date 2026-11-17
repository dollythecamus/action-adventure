#if UNITY_EDITOR
using ActionAdventure.Enemies;
using ActionAdventure.Player;
using ActionAdventure.Systems;
using ActionAdventure.Traversal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// The sandbox is generated, never hand-edited: this menu item rebuilds the whole scene, including the authored
/// mantle points, the profiles and every serialized reference. After any motor change, run it before playing.
/// </summary>
public static class MovementSandboxBuilder
{
    private const string ScenePath = "Assets/_Project/Scenes/99_MovementSandbox.unity";
    private const string ArtFolder = "Assets/_Project/Art/Materials/MovementSandbox";
    private const string DataFolder = "Assets/_Project/Data";

    [MenuItem("Action Adventure/Build Movement Sandbox")]
    public static void Build()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject root = new GameObject("Movement Sandbox — Motor + Authored Traversal + Slice");

        MovementProfile movementProfile = LoadOrCreateAsset<MovementProfile>(DataFolder + "/MovementProfile.asset");
        FeedbackProfile feedbackProfile = LoadOrCreateAsset<FeedbackProfile>(DataFolder + "/FeedbackProfile.asset");

        Material floorMat = MakeMaterial("Sandbox Floor", new Color(0.22f, 0.25f, 0.29f));
        Material climbMat = MakeMaterial("Climb Test — Amber", new Color(0.86f, 0.48f, 0.15f));
        Material dashMat = MakeMaterial("Dash Test — Cyan", new Color(0.12f, 0.62f, 0.72f));
        Material markerMat = MakeMaterial("Route Markers", new Color(0.86f, 0.83f, 0.68f));
        Material consoleMat = MakeMaterial("Console — Blue", new Color(0.2f, 0.55f, 0.85f));
        Material doorMat = MakeMaterial("Security Door", new Color(0.35f, 0.37f, 0.42f));
        Material droneMat = MakeMaterial("Sentry Drone", new Color(0.55f, 0.2f, 0.2f));
        Material vaultMat = MakeMaterial("Vault Wall", new Color(0.30f, 0.33f, 0.38f));
        Material goalMat = MakeMaterial("Vault Goal", new Color(0.35f, 0.9f, 0.5f));
        Material stanceMat = MakeMaterial("Stance Test — Violet", new Color(0.42f, 0.3f, 0.62f));
        Material hangMat = MakeMaterial("Hang Test — Green", new Color(0.24f, 0.6f, 0.44f));
        Material slideMat = MakeMaterial("Slide Test — Warm", new Color(0.8f, 0.7f, 0.45f));

        // ---------- ground and the two traversal routes ----------
        Cube(root.transform, "Ground", new Vector3(0f, -0.5f, 10f), new Vector3(44f, 1f, 44f), floorMat);
        GameObject climbWall = Cube(root.transform, "Climb Wall", new Vector3(-7f, 2.5f, 8f), new Vector3(5f, 5f, 0.7f), climbMat);
        Cube(root.transform, "Climb Landing", new Vector3(-7f, 4.9f, 11f), new Vector3(5f, 0.8f, 6f), climbMat);
        Cube(root.transform, "Climb Approach Marker", new Vector3(-7f, 0.08f, 4.6f), new Vector3(4f, 0.12f, 0.3f), markerMat);
        // Her Q-E answer: a tall face is grabbed from a jump or a higher ledge, not from its floor. The amber wall's
        // authored band starts at feet y 2.12, so it needs somewhere to stand that high. 1.2 m is jumpable from the
        // floor (jump height 1.4); 2.4 m is reached by stepping up, and from it the grab is legal without a jump.
        Cube(root.transform, "Climb Approach Step A", new Vector3(-7f, 0.6f, 5.0f), new Vector3(3.4f, 1.2f, 1.6f), climbMat);
        Cube(root.transform, "Climb Approach Step B", new Vector3(-7f, 1.8f, 6.1f), new Vector3(3.4f, 1.2f, 1.2f), climbMat);
        Cube(root.transform, "Climb Top Marker", new Vector3(-7f, 5.34f, 13.1f), new Vector3(4f, 0.12f, 0.3f), markerMat);

        Cube(root.transform, "Dash Platform 1", new Vector3(5f, 1.2f, 6f), new Vector3(4f, 0.5f, 3f), dashMat);
        Cube(root.transform, "Dash Platform 2", new Vector3(8f, 3.6f, 10f), new Vector3(4f, 0.5f, 3f), dashMat);
        Cube(root.transform, "Dash Platform 3", new Vector3(4f, 6f, 14f), new Vector3(4f, 0.5f, 3f), dashMat);
        Cube(root.transform, "Dash Goal Platform", new Vector3(8f, 8.4f, 18f), new Vector3(5f, 0.5f, 5f), dashMat);
        Cube(root.transform, "Dash Height Marker 1", new Vector3(2.4f, 1.5f, 6f), new Vector3(0.15f, 3f, 0.15f), markerMat);
        Cube(root.transform, "Dash Height Marker 2", new Vector3(5.4f, 4f, 10f), new Vector3(0.15f, 8f, 0.15f), markerMat);
        Cube(root.transform, "Dash Height Marker 3", new Vector3(2.4f, 6.5f, 14f), new Vector3(0.15f, 13f, 0.15f), markerMat);

        // ---------- the slide's slope: her new mode needs something to slide down ----------
        GameObject slideRamp = Cube(root.transform, "Slide Ramp", new Vector3(-7f, 3.35f, 17f),
            new Vector3(3.6f, 0.4f, 7.2f), slideMat);
        slideRamp.transform.rotation = Quaternion.Euler(32.3f, 0f, 0f);
        Cube(root.transform, "Slide Runout", new Vector3(-7f, 0.08f, 24f), new Vector3(3.6f, 0.12f, 5f), markerMat);

        // ---------- stance tests: a duct she must crouch through, a gap she must crawl through ----------
        Cube(root.transform, "Crouch Duct Roof", new Vector3(-14f, 1.65f, 10f), new Vector3(5f, 0.6f, 3.5f), stanceMat);
        Cube(root.transform, "Crouch Duct Wall A", new Vector3(-16.7f, 1.3f, 11.9f), new Vector3(0.6f, 2.6f, 0.6f), stanceMat);
        Cube(root.transform, "Crouch Duct Wall B", new Vector3(-11.3f, 1.3f, 11.9f), new Vector3(0.6f, 2.6f, 0.6f), stanceMat);
        Cube(root.transform, "Crouch Duct Wall C", new Vector3(-16.7f, 1.3f, 8.1f), new Vector3(0.6f, 2.6f, 0.6f), stanceMat);
        Cube(root.transform, "Crouch Duct Wall D", new Vector3(-11.3f, 1.3f, 8.1f), new Vector3(0.6f, 2.6f, 0.6f), stanceMat);

        Cube(root.transform, "Prone Gap Roof", new Vector3(-14f, 1.15f, 16f), new Vector3(5f, 0.6f, 3.5f), stanceMat);
        Cube(root.transform, "Prone Gap Wall A", new Vector3(-16.7f, 1.3f, 17.9f), new Vector3(0.6f, 2.6f, 0.6f), stanceMat);
        Cube(root.transform, "Prone Gap Wall B", new Vector3(-11.3f, 1.3f, 17.9f), new Vector3(0.6f, 2.6f, 0.6f), stanceMat);

        // ---------- hang + wall-jump test: one authored face, no top-out shortcut ----------
        GameObject hangWall = Cube(root.transform, "Hang Wall", new Vector3(2f, 1.6f, 2f), new Vector3(5f, 3.2f, 0.6f), hangMat);
        Cube(root.transform, "Hang Wall Approach", new Vector3(2f, 0.08f, -0.4f), new Vector3(4f, 0.12f, 0.3f), markerMat);

        // ---------- gameplay slice: hack console → security door → vault ----------
        GameObject vaultWest = Cube(root.transform, "Vault Wall West", new Vector3(8.7f, 1.5f, 4f), new Vector3(0.6f, 3f, 6.6f), vaultMat);
        Cube(root.transform, "Vault Wall East", new Vector3(15.3f, 1.5f, 4f), new Vector3(0.6f, 3f, 6.6f), vaultMat);
        Cube(root.transform, "Vault Wall Back", new Vector3(12f, 1.5f, 7.3f), new Vector3(6.6f, 3f, 0.6f), vaultMat);
        Cube(root.transform, "Vault Goal Pad", new Vector3(12f, 0.2f, 5.2f), new Vector3(3f, 0.4f, 3f), goalMat);

        GameObject doorObject = Cube(root.transform, "Security Door", new Vector3(12f, 1.5f, 1f), new Vector3(6f, 3f, 0.7f), doorMat);
        SecurityDoor door = doorObject.AddComponent<SecurityDoor>();

        GameObject consolePillar = Cube(root.transform, "Hack Console", new Vector3(12f, 1.1f, -3f), new Vector3(0.9f, 2.2f, 0.9f), consoleMat);
        GameObject consoleRing = Cylinder(root.transform, "Console Ring", new Vector3(12f, 1.9f, -3f), new Vector3(0.9f, 0.08f, 0.9f), consoleMat);

        TextMesh consoleLabel = WorldLabel(root.transform, "Console Status — world label", new Vector3(12f, 3.05f, -3f),
            "BRAIN INTERFACE\nconsole", 0.055f, new Color(0.85f, 0.93f, 1f));
        TextMesh goalLabel = WorldLabel(root.transform, "Vault Goal — world label", new Vector3(12f, 1.1f, 5.2f),
            "VAULT GOAL", 0.07f, new Color(0.6f, 1f, 0.75f));

        // ---------- player ----------
        GameObject player = new GameObject("Player — First Person");
        player.transform.SetParent(root.transform);
        player.transform.position = new Vector3(-7f, 0.05f, 0f);
        player.transform.rotation = Quaternion.identity;

        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = movementProfile.standHeight;
        controller.radius = movementProfile.bodyRadius;
        controller.center = new Vector3(0f, movementProfile.standHeight * 0.5f, 0f);
        controller.stepOffset = 0.3f;
        controller.slopeLimit = 48f;

        GameObject pivotObject = new GameObject("Camera Pivot");
        pivotObject.transform.SetParent(player.transform);
        pivotObject.transform.localPosition = new Vector3(0f, movementProfile.eyeStand, 0f);

        GameObject cameraObject = new GameObject("Player Camera");
        cameraObject.transform.SetParent(pivotObject.transform);
        cameraObject.transform.localPosition = Vector3.zero;
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = feedbackProfile.baseFov;
        camera.nearClipPlane = 0.08f;
        cameraObject.AddComponent<AudioListener>();

        PlayerCameraRig rig = player.AddComponent<PlayerCameraRig>();
        rig.Configure(player.transform, pivotObject.transform, camera, movementProfile, feedbackProfile);

        PlayerMotor motor = player.AddComponent<PlayerMotor>();
        MotorFeedback feedback = player.AddComponent<MotorFeedback>();
        PlayerCombat combat = player.AddComponent<PlayerCombat>();

        // ---------- sentries ----------
        SentryDrone sentryOne = BuildSentry(root.transform, "Sentry 1", new Vector3(10.2f, 1.5f, -5.2f),
            new Vector3(10.2f, 1.5f, -5.2f), new Vector3(14.2f, 1.5f, -1.8f), droneMat);
        SentryDrone sentryTwo = BuildSentry(root.transform, "Sentry 2", new Vector3(9.8f, 1.5f, -7.2f),
            new Vector3(9.8f, 1.5f, -7.2f), new Vector3(14.8f, 1.5f, -6.4f), droneMat);

        HackConsole console = consolePillar.AddComponent<HackConsole>();

        // ---------- authored mantle points (the level decides where a mantle exists) ----------
        MantlePoint climbPoint = MantleTooling.PlacePoint(climbWall, Vector3.back,
            1.9f, -0.2f, 3.2f, movementProfile.mantleDefaultDuration, MantleStyle.ClimbOver, MantleSource.Any, false);

        MantlePoint hangPoint = MantleTooling.PlacePoint(hangWall, Vector3.back,
            1.9f, -0.3f, 3.4f, movementProfile.mantleDefaultDuration, MantleStyle.PullUp, MantleSource.Any, false);

        MantlePoint vaultPoint = MantleTooling.PlacePoint(vaultWest, Vector3.right,
            1.9f, -0.2f, 2.4f, movementProfile.mantleDefaultDuration, MantleStyle.ClimbOver, MantleSource.Climb, false);

        // ---------- debug HUD: which movement state is active, authored here, filled by MotorDebugHud ----------
        GameObject hudCanvasObject = new GameObject("Debug HUD Canvas");
        hudCanvasObject.transform.SetParent(root.transform, false);
        Canvas hudCanvas = hudCanvasObject.AddComponent<Canvas>();
        hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler hudScaler = hudCanvasObject.AddComponent<CanvasScaler>();
        hudScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        hudScaler.referenceResolution = new Vector2(1920f, 1080f);
        hudScaler.matchWidthOrHeight = 0.5f;

        GameObject hudPanelObject = new GameObject("State Panel", typeof(RectTransform));
        hudPanelObject.transform.SetParent(hudCanvasObject.transform, false);
        RectTransform hudPanel = (RectTransform)hudPanelObject.transform;
        hudPanel.anchorMin = new Vector2(0f, 1f);
        hudPanel.anchorMax = new Vector2(0f, 1f);
        hudPanel.pivot = new Vector2(0f, 1f);
        hudPanel.anchoredPosition = new Vector2(18f, -18f);
        hudPanel.sizeDelta = new Vector2(300f, 150f);
        Image hudBackground = hudPanelObject.AddComponent<Image>();
        hudBackground.color = new Color(0f, 0f, 0f, 0.45f);

        GameObject hudTextObject = new GameObject("State Text", typeof(RectTransform));
        hudTextObject.transform.SetParent(hudPanelObject.transform, false);
        RectTransform hudTextRect = (RectTransform)hudTextObject.transform;
        hudTextRect.anchorMin = Vector2.zero;
        hudTextRect.anchorMax = Vector2.one;
        hudTextRect.offsetMin = new Vector2(12f, 8f);
        hudTextRect.offsetMax = new Vector2(-12f, -8f);
        Text hudText = hudTextObject.AddComponent<Text>();
        hudText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (hudText.font == null) Debug.LogWarning("MovementSandboxBuilder: no builtin font for the debug HUD text.");
        hudText.fontSize = 20;
        hudText.alignment = TextAnchor.UpperLeft;
        hudText.color = Color.white;
        hudText.horizontalOverflow = HorizontalWrapMode.Overflow;
        hudText.verticalOverflow = VerticalWrapMode.Overflow;
        hudText.text = "STATE   —";

        MotorDebugHud debugHud = hudCanvasObject.AddComponent<MotorDebugHud>();

        // ---------- wiring (AddComponent never fills references) ----------
        Wire(motor, "profile", movementProfile);
        Wire(motor, "feedback", feedbackProfile);
        Wire(motor, "rig", rig);
        Wire(feedback, "motor", motor);
        Wire(feedback, "rig", rig);
        Wire(feedback, "profile", feedbackProfile);
        Wire(debugHud, "motor", motor);
        Wire(debugHud, "label", hudText);
        Wire(combat, "view", cameraObject.transform);
        Wire(combat, "movement", motor);
        Wire(door, "blocker", doorObject.GetComponent<Collider>());
        Wire(sentryOne, "target", player.transform);
        Wire(sentryTwo, "target", player.transform);
        Wire(console, "player", player.transform);
        Wire(console, "view", cameraObject.transform);
        Wire(console, "door", door);
        Wire(console, "statusLabel", consoleLabel);
        Wire(console, "ringRenderer", consoleRing.GetComponent<Renderer>());
        WireArray(console, "wiredSentries", new Object[] { sentryOne, sentryTwo });

        AssertWired(motor, "profile", "feedback", "rig");
        AssertWired(feedback, "motor", "rig", "profile");
        AssertWired(debugHud, "motor", "label");
        AssertWired(rig, "body", "pivot", "view", "profile", "feedback");
        AssertWired(combat, "view", "movement");
        AssertWired(sentryOne, "target", "bodyRenderer");
        AssertWired(sentryTwo, "target", "bodyRenderer");
        AssertWired(console, "player", "view", "door", "statusLabel", "ringRenderer", "wiredSentries");
        AssertWired(door, "blocker");

        if (climbPoint == null) Debug.LogError("MovementSandboxBuilder: the climb wall got no mantle point — it cannot be climbed.");
        if (hangPoint == null) Debug.LogError("MovementSandboxBuilder: the hang wall got no mantle point.");
        if (vaultPoint == null) Debug.LogError("MovementSandboxBuilder: the vault west wall got no mantle point.");

        // ---------- light, labels, ambience ----------
        GameObject lightObject = new GameObject("Sandbox Directional Light");
        lightObject.transform.SetParent(root.transform);
        lightObject.transform.rotation = Quaternion.Euler(48f, -30f, 0f);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;

        TextMesh label = WorldLabel(root.transform, "Controls — world label", new Vector3(-10.5f, 2.6f, 2.8f),
            "WASD move   |   SPACE jump   |   SHIFT dash (horizontal, along your input)\n" +
            "At an authored wall: SPACE starts a climb — release keeps you on, SPACE wall-jumps, CTRL drops\n" +
            "CTRL tap: crouch   |   HOLD CTRL: prone (slow) or slide (fast / downhill)\n" +
            "SPACE / SHIFT / CTRL get you up from prone   |   no sprint key: a dash leaves you sprinting\n" +
            "LMB: data spike   |   Q at the console: hack   |   ESC: mouse", 0.031f, Color.white);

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

        System.Collections.Generic.List<MantleTooling.MantleIssue> issues = MantleTooling.Validate();
        Debug.Log("Movement sandbox built at " + ScenePath + " — motor states, authored mantle points, dash marker, " +
                  "stance tests, hang wall and the hack/vault slice. Mantle validator: " +
                  (issues.Count == 0 ? "clean." : issues.Count + " issue(s), see the Mantle Validator window."));
    }

    private static T LoadOrCreateAsset<T>(string path) where T : ScriptableObject
    {
        T existing = AssetDatabase.LoadAssetAtPath<T>(path);
        if (existing != null) return existing;

        if (!AssetDatabase.IsValidFolder("Assets/_Project")) AssetDatabase.CreateFolder("Assets", "_Project");
        if (!AssetDatabase.IsValidFolder(DataFolder)) AssetDatabase.CreateFolder("Assets/_Project", "Data");

        T created = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(created, path);
        return created;
    }

    private static TextMesh WorldLabel(Transform parent, string name, Vector3 position, string text, float characterSize, Color color)
    {
        GameObject labelObject = new GameObject(name);
        labelObject.transform.SetParent(parent);
        labelObject.transform.position = position;
        labelObject.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

        TextMesh mesh = labelObject.AddComponent<TextMesh>();
        mesh.text = text;
        mesh.characterSize = characterSize;
        mesh.fontSize = 36;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = color;
        return mesh;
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
