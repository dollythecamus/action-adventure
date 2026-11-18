#if UNITY_EDITOR
using ActionAdventure.Enemies;
using ActionAdventure.Player;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// The pursuer arena is generated, never hand-edited — the same discipline as the movement sandbox. It authors the
/// walkable faces the pursuer is allowed to stand on (floor, four walls, ceiling, one ledge underside), places the
/// player and the pursuer, and wires every serialized reference, because AddComponent never fills them.
///
/// Menu: Action Adventure → Build Pursuer Arena. Headless: -executeMethod PursuerArenaBuilder.BuildFromCommandLine.
/// </summary>
public static class PursuerArenaBuilder
{
    private const string ScenePath = "Assets/_Project/Scenes/01_PursuerArena.unity";
    private const string ArtFolder = "Assets/_Project/Art/Materials/PursuerArena";
    private const string DataFolder = "Assets/_Project/Data";
    private const string ProbeBuildPath = "Builds/pursuer-probe/PursuerProbe.x86_64";

    public static void BuildFromCommandLine()
    {
        try
        {
            Build();
            EditorApplication.Exit(0);
        }
        catch (System.Exception exception)
        {
            Debug.LogError("[PursuerArenaBuilder] build failed: " + exception);
            EditorApplication.Exit(1);
        }
    }

    [MenuItem("Action Adventure/Build Pursuer Arena")]
    public static void Build()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject root = new GameObject("Pursuer Arena — Authored Surfaces + Radial Five-Leg Pursuer");

        MovementProfile movementProfile = LoadOrCreateAsset<MovementProfile>(DataFolder + "/MovementProfile.asset");
        FeedbackProfile feedbackProfile = LoadOrCreateAsset<FeedbackProfile>(DataFolder + "/FeedbackProfile.asset");

        // Every pursuer number lives in this asset — her tuning surface (2026-11-18).
        PursuerProfile pursuerProfile = LoadOrCreateAsset<PursuerProfile>(DataFolder + "/PursuerProfile.asset");

        Material floorMat = MakeMaterial("Arena Floor", new Color(0.24f, 0.26f, 0.3f));
        Material wallMat = MakeMaterial("Arena Wall", new Color(0.3f, 0.32f, 0.37f));
        Material ceilingMat = MakeMaterial("Arena Ceiling", new Color(0.19f, 0.2f, 0.24f));
        Material ledgeMat = MakeMaterial("Arena Ledge", new Color(0.36f, 0.38f, 0.44f));
        Material markerMat = MakeMaterial("Arena Marker", new Color(0.86f, 0.8f, 0.55f));

        // ---------- authored walkable surfaces: the level decides where the body may stand ----------
        WalkableSurface floor = Surface(root.transform, "Floor", new Vector3(0f, -0.3f, 0f), new Vector3(14f, 0.6f, 14f),
            floorMat, WalkableSurface.Face.PosY, "floor");
        WalkableSurface ceiling = Surface(root.transform, "Ceiling", new Vector3(0f, 5.3f, 0f), new Vector3(14f, 0.6f, 14f),
            ceilingMat, WalkableSurface.Face.NegY, "ceiling");
        WalkableSurface wallNorth = Surface(root.transform, "Wall North", new Vector3(0f, 2.5f, 7.3f), new Vector3(14f, 5f, 0.6f),
            wallMat, WalkableSurface.Face.NegZ, "wall north");
        WalkableSurface wallSouth = Surface(root.transform, "Wall South", new Vector3(0f, 2.5f, -7.3f), new Vector3(14f, 5f, 0.6f),
            wallMat, WalkableSurface.Face.PosZ, "wall south");
        WalkableSurface wallEast = Surface(root.transform, "Wall East", new Vector3(7.3f, 2.5f, 0f), new Vector3(0.6f, 5f, 14f),
            wallMat, WalkableSurface.Face.NegX, "wall east");
        WalkableSurface wallWest = Surface(root.transform, "Wall West", new Vector3(-7.3f, 2.5f, 0f), new Vector3(0.6f, 5f, 14f),
            wallMat, WalkableSurface.Face.PosX, "wall west");
        WalkableSurface ledge = Surface(root.transform, "Ledge Underside", new Vector3(4f, 2.4f, 4f), new Vector3(4.5f, 0.4f, 3.2f),
            ledgeMat, WalkableSurface.Face.NegY, "ledge underside");

        WalkableSurfaceSet surfaces = root.AddComponent<WalkableSurfaceSet>();
        surfaces.SetSurfaces(new[] { floor, ceiling, wallNorth, wallSouth, wallEast, wallWest, ledge });

        Cube(root.transform, "Post Marker", new Vector3(0f, 0.05f, 1.5f), new Vector3(0.6f, 0.1f, 0.6f), markerMat);

        // ---------- player ----------
        GameObject player = new GameObject("Player — First Person");
        player.transform.SetParent(root.transform);
        player.transform.position = new Vector3(0f, 0.05f, -5.5f);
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

        // ---------- the pursuer ----------
        GameObject pursuerObject = new GameObject("Pursuer — Radial Five-Leg");
        pursuerObject.transform.SetParent(root.transform);
        pursuerObject.transform.position = new Vector3(0f, 0f, 1.5f);

        PursuerBody body = pursuerObject.AddComponent<PursuerBody>();
        MeleeSlashAttack slash = pursuerObject.AddComponent<MeleeSlashAttack>();
        PursuerBrain brainObj = pursuerObject.AddComponent<PursuerBrain>();
        brainObj.Configure(body, slash, surfaces, new Vector3(0f, 0f, 1.5f));

        // ---------- her tuning rig: overlay + click-to-walk ----------
        GameObject debugObject = new GameObject("Pursuer Debug");
        debugObject.transform.SetParent(root.transform);
        PursuerDebug debug = debugObject.AddComponent<PursuerDebug>();

        // ---------- probe (self-disables unless the player is started with -pursuerProbe) ----------
        GameObject probeObject = new GameObject("Pursuer Probe");
        probeObject.transform.SetParent(root.transform);
        PursuerProbe probe = probeObject.AddComponent<PursuerProbe>();

        // ---------- wiring ----------
        Wire(motor, "profile", movementProfile);
        Wire(motor, "feedback", feedbackProfile);
        Wire(motor, "rig", rig);
        Wire(feedback, "motor", motor);
        Wire(feedback, "rig", rig);
        Wire(feedback, "profile", feedbackProfile);
        Wire(combat, "view", cameraObject.transform);
        Wire(combat, "movement", motor);

        Wire(body, "surfaceSet", surfaces);
        Wire(body, "profile", pursuerProfile);
        Wire(slash, "body", body);
        Wire(slash, "target", player.transform);
        Wire(brainObj, "target", player.transform);
        Wire(brainObj, "body", body);
        Wire(brainObj, "attack", slash);
        Wire(brainObj, "surfaceSet", surfaces);
        Wire(debug, "body", body);
        Wire(debug, "brain", brainObj);
        Wire(debug, "surfaceSet", surfaces);
        Wire(debug, "view", camera);

        Wire(probe, "body", body);
        Wire(probe, "brain", brainObj);
        Wire(probe, "attack", slash);
        Wire(probe, "player", combat);
        Wire(probe, "motor", motor);
        Wire(probe, "rig", rig);
        Wire(probe, "view", camera);

        AssertWired(motor, "profile", "feedback", "rig");
        AssertWired(rig, "body", "pivot", "view", "profile", "feedback");
        AssertWired(combat, "view", "movement");
        AssertWired(body, "surfaceSet", "profile");
        AssertWired(debug, "body", "brain", "surfaceSet", "view");
        AssertWired(slash, "body", "target");
        AssertWired(brainObj, "target", "body", "attack", "surfaceSet");
        AssertWired(probe, "body", "brain", "attack", "player", "motor", "rig", "view");

        // ---------- light and ambience ----------
        GameObject lightObject = new GameObject("Arena Directional Light");
        lightObject.transform.SetParent(root.transform);
        lightObject.transform.rotation = Quaternion.Euler(52f, -34f, 0f);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;

        WorldLabel(root.transform, "Controls — world label", new Vector3(-5.5f, 2.6f, -6.6f),
            "LMB: data spike   |   WASD move   |   SPACE jump   |   SHIFT dash   |   CTRL crouch / prone\n" +
            "The five-leg body walks on the authored faces: floor, walls, ceiling, ledge underside.\n" +
            "Watch the core light, the rear-up and the limb that folds back — then move during the wind-up.",
            0.032f, Color.white);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.34f, 0.38f, 0.45f);
        RenderSettings.ambientEquatorColor = new Color(0.21f, 0.23f, 0.27f);
        RenderSettings.ambientGroundColor = new Color(0.11f, 0.11f, 0.13f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.4f, 0.44f, 0.5f);
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 30f;
        RenderSettings.fogEndDistance = 80f;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AddToBuildSettings(ScenePath);
        AssetDatabase.SaveAssets();

        Debug.Log("[PursuerArenaBuilder] built " + ScenePath + " — 7 authored surfaces, one radial five-leg pursuer, " +
                  "one player, one probe, one debug rig. Surfaces: " + surfaces.Count +
                  ". Tuning asset: " + AssetDatabase.GetAssetPath(pursuerProfile));
    }

    /// <summary>Builds the headless probe player from the arena scene (no editor window needed).</summary>
    public static void BuildProbePlayer()
    {
        Build();

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = ProbeBuildPath,
            target = BuildTarget.StandaloneLinux64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;
        Debug.Log("[PursuerArenaBuilder] probe build result=" + summary.result + " size=" + summary.totalSize +
                  " errors=" + summary.totalErrors + " output=" + summary.outputPath);

        EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
    }

    private static WalkableSurface Surface(Transform parent, string name, Vector3 position, Vector3 scale,
        Material material, WalkableSurface.Face face, string label)
    {
        GameObject gameObject = Cube(parent, name, position, scale, material);
        WalkableSurface surface = gameObject.AddComponent<WalkableSurface>();
        SerializedObject serialized = new SerializedObject(surface);
        serialized.FindProperty("face").enumValueIndex = (int)face;
        serialized.FindProperty("label").stringValue = label;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return surface;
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

    private static Material MakeMaterial(string name, Color color)
    {
        if (!AssetDatabase.IsValidFolder("Assets/_Project/Art/Materials"))
            AssetDatabase.CreateFolder("Assets/_Project/Art", "Materials");
        if (!AssetDatabase.IsValidFolder(ArtFolder))
            AssetDatabase.CreateFolder("Assets/_Project/Art/Materials", "PursuerArena");

        string path = ArtFolder + "/" + name.Replace(" ", "_") + ".mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.name = name;
        material.color = color;
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static GameObject Cube(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        gameObject.name = name;
        gameObject.transform.SetParent(parent);
        gameObject.transform.position = position;
        gameObject.transform.localScale = scale;
        gameObject.GetComponent<Renderer>().sharedMaterial = material;
        return gameObject;
    }

    private static void WorldLabel(Transform parent, string name, Vector3 position, string text, float characterSize, Color color)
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
    }

    private static void Wire(Object target, string field, Object value)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(field);
        if (property == null)
        {
            Debug.LogError("[PursuerArenaBuilder] no serialized field '" + field + "' on " + target.name);
            return;
        }
        property.objectReferenceValue = value;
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
                Debug.LogError("[PursuerArenaBuilder] missing field '" + field + "' on " + target.name);
                continue;
            }
            if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue == null)
                Debug.LogError("[PursuerArenaBuilder] unwired reference '" + field + "' on " + target.name);
        }
    }

    private static void AddToBuildSettings(string scenePath)
    {
        EditorBuildSettingsScene[] existing = EditorBuildSettings.scenes;
        for (int i = 0; i < existing.Length; i++)
            if (existing[i].path == scenePath) return;

        EditorBuildSettingsScene[] updated = new EditorBuildSettingsScene[existing.Length + 1];
        System.Array.Copy(existing, updated, existing.Length);
        updated[existing.Length] = new EditorBuildSettingsScene(scenePath, true);
        EditorBuildSettings.scenes = updated;
    }
}
#endif
