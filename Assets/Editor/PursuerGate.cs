#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Editor-side entry points for the pursuer work: rebuild the arena scene, and run the headless-style gate inside the
/// open editor (the same probe the player build runs, so an open editor does not block verification).
///
/// Menu: Action Adventure → Build Pursuer Arena · Run Pursuer Probe.
/// </summary>
public static class PursuerGate
{
    private const string ScenePath = "Assets/_Project/Scenes/01_PursuerArena.unity";

    [MenuItem("Action Adventure/Run Pursuer Probe (play mode)")]
    public static void RunProbe()
    {
        OpenArenaIfNeeded();
        ActionAdventure.Enemies.PursuerProbe.RequestedOverride = true;
        EditorApplication.EnterPlaymode();
        Debug.Log("[PursuerGate] play mode entered for the pursuer probe — results land in Logs/pursuer-probe.json");
    }

    private static void OpenArenaIfNeeded()
    {
        Scene active = SceneManager.GetActiveScene();
        if (active != null && active.path == ScenePath) return;

        if (System.IO.File.Exists(ScenePath)) EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        else Debug.LogWarning("[PursuerGate] " + ScenePath + " is missing — run Action Adventure → Build Pursuer Arena first");
    }
}
#endif
