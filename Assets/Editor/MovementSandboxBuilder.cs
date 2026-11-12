#if UNITY_EDITOR
using ActionAdventure.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MovementSandboxBuilder
{
    private const string ScenePath = "Assets/_Project/Scenes/99_MovementSandbox.unity";

    [MenuItem("Action Adventure/Build Movement Sandbox")]
    public static void Build()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject root = new GameObject("Movement Sandbox — Climb + Flight");

        Material floorMat = MakeMaterial("Sandbox Floor", new Color(0.22f, 0.25f, 0.29f));
        Material climbMat = MakeMaterial("Climb Test — Amber", new Color(0.86f, 0.48f, 0.15f));
        Material flightMat = MakeMaterial("Flight Test — Cyan", new Color(0.12f, 0.62f, 0.72f));
        Material markerMat = MakeMaterial("Route Markers", new Color(0.86f, 0.83f, 0.68f));

        Cube(root.transform, "Ground", new Vector3(0f, -0.5f, 10f), new Vector3(36f, 1f, 38f), floorMat);
        Cube(root.transform, "Climb Wall", new Vector3(-7f, 2.5f, 8f), new Vector3(5f, 5f, 0.7f), climbMat);
        Cube(root.transform, "Climb Landing", new Vector3(-7f, 4.9f, 11f), new Vector3(5f, 0.8f, 6f), climbMat);
        Cube(root.transform, "Climb Approach Marker", new Vector3(-7f, 0.08f, 4.6f), new Vector3(4f, 0.12f, 0.3f), markerMat);
        Cube(root.transform, "Climb Top Marker", new Vector3(-7f, 5.34f, 13.1f), new Vector3(4f, 0.12f, 0.3f), markerMat);

        Cube(root.transform, "Flight Platform 1", new Vector3(5f, 1.2f, 6f), new Vector3(4f, 0.5f, 3f), flightMat);
        Cube(root.transform, "Flight Platform 2", new Vector3(8f, 3.6f, 10f), new Vector3(4f, 0.5f, 3f), flightMat);
        Cube(root.transform, "Flight Platform 3", new Vector3(4f, 6f, 14f), new Vector3(4f, 0.5f, 3f), flightMat);
        Cube(root.transform, "Flight Goal Platform", new Vector3(8f, 8.4f, 18f), new Vector3(5f, 0.5f, 5f), flightMat);
        Cube(root.transform, "Flight Height Marker 1", new Vector3(2.4f, 1.5f, 6f), new Vector3(0.15f, 3f, 0.15f), markerMat);
        Cube(root.transform, "Flight Height Marker 2", new Vector3(5.4f, 4f, 10f), new Vector3(0.15f, 8f, 0.15f), markerMat);
        Cube(root.transform, "Flight Height Marker 3", new Vector3(2.4f, 6.5f, 14f), new Vector3(0.15f, 13f, 0.15f), markerMat);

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
        player.AddComponent<SandboxMovementController>();

        GameObject camera = new GameObject("Player Camera");
        camera.transform.SetParent(player.transform);
        camera.transform.localPosition = new Vector3(0f, 1.62f, 0f);
        camera.tag = "MainCamera";
        Camera cam = camera.AddComponent<Camera>();
        cam.fieldOfView = 75f;
        cam.nearClipPlane = 0.08f;
        camera.AddComponent<AudioListener>();

        GameObject lightObject = new GameObject("Sandbox Directional Light");
        lightObject.transform.SetParent(root.transform);
        lightObject.transform.rotation = Quaternion.Euler(48f, -30f, 0f);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;

        GameObject text = new GameObject("Controls — world label");
        text.transform.SetParent(root.transform);
        text.transform.position = new Vector3(-9f, 2.4f, 2.8f);
        TextMesh label = text.AddComponent<TextMesh>();
        label.text = "WASD move  |  Mouse look\nSPACE jump\nHOLD E + W/S to climb\nF toggles flight\nSPACE / CTRL: up / down\nESC unlocks mouse";
        label.characterSize = 0.035f;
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
        Debug.Log("Movement sandbox built at " + ScenePath + " with climb and flight comparison routes.");
    }

    private static Material MakeMaterial(string name, Color color)
    {
        const string materialFolder = "Assets/_Project/Art/Materials/MovementSandbox";
        if (!AssetDatabase.IsValidFolder("Assets/_Project/Art/Materials"))
            AssetDatabase.CreateFolder("Assets/_Project/Art", "Materials");
        if (!AssetDatabase.IsValidFolder(materialFolder))
            AssetDatabase.CreateFolder("Assets/_Project/Art/Materials", "MovementSandbox");
        string path = materialFolder + "/" + name.Replace(" ", "_") + ".mat";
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
