#if UNITY_EDITOR
using ActionAdventure.Player;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Runs <see cref="MovementProbe"/> inside the open editor: it flags the play session through SessionState (so the
/// probe adds itself at runtime and the scene on disk is never modified) and enters play mode. The probe measures,
/// writes Logs/movement-probe.json and leaves play mode on its own.
///
/// Menu: Action Adventure → Run Movement Probe (Play Mode).
/// </summary>
public static class MovementProbeRunner
{
    [MenuItem("Action Adventure/Run Movement Probe (Play Mode)")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("[MovementProbeRunner] already in play mode — stop it first.");
            return;
        }

        SessionState.SetBool(MovementProbe.SessionKey, true);
        EditorApplication.EnterPlaymode();
    }
}
#endif
