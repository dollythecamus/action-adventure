using System.Linq;
using ActionAdventure.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ActionAdventure.LevelKit.Editor
{
    internal static class LevelKitAssembly
    {
        internal const string Root = "Assets/LevelKit";
        internal const string PlayerPath = "Assets/_Project/Prefabs/Player/PlayerMotor.prefab";
        internal static bool EditingScene => !EditorApplication.isPlayingOrWillChangePlaymode &&
            PrefabStageUtility.GetCurrentPrefabStage() == null && SceneManager.GetActiveScene().isLoaded;

        internal static float Snap(float value, float step) => Mathf.Round(value / step) * step;

        internal static Vector3 Grid(Vector3 v, float step) => new Vector3(Snap(v.x, step), v.y, Snap(v.z, step));

        internal static Pose LocalOpening(Transform root, Transform opening) => opening != null
            ? new Pose(root.InverseTransformPoint(opening.position), Quaternion.Inverse(root.rotation) * opening.rotation)
            : Pose.identity;

        internal static Pose AtPivot(Transform root, Transform opening, Vector3 pivot, Quaternion rotation)
        {
            var local = LocalOpening(root, opening);
            return new Pose(pivot - rotation * local.position, rotation);
        }

        internal static GameObject Place(GameObject prefab, Scene scene, Pose pose)
        {
            if (prefab == null || !scene.IsValid() || !scene.isLoaded) return null;
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Place Level Kit piece");
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            Undo.RegisterCreatedObjectUndo(instance, "Place Level Kit piece");
            Undo.RecordObject(instance.transform, "Place Level Kit piece");
            instance.transform.SetPositionAndRotation(pose.position, pose.rotation);
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
            EditorSceneManager.MarkSceneDirty(scene);
            Undo.CollapseUndoOperations(group);
            return instance;
        }

        internal static bool CanReplace(GameObject instance, GameObject prefab) => instance != null && prefab != null &&
            instance.GetComponent<LevelKitPiece>() != null && prefab.GetComponent<LevelKitPiece>() != null &&
            PrefabUtility.GetOutermostPrefabInstanceRoot(instance) == instance &&
            PrefabUtility.GetCorrespondingObjectFromSource(instance) != prefab;

        internal static bool Replace(GameObject instance, GameObject prefab)
        {
            if (!CanReplace(instance, prefab)) return false;
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Revise Level Kit piece");
            var settings = new PrefabReplacingSettings
            {
                objectMatchMode = ObjectMatchMode.ByHierarchy,
                prefabOverridesOptions = PrefabOverridesOptions.KeepAllPossibleOverrides,
                changeRootNameToAssetName = false
            };
            PrefabUtility.ReplacePrefabAssetOfPrefabInstance(instance, prefab, settings, InteractionMode.UserAction);
            Undo.CollapseUndoOperations(group);
            EditorSceneManager.MarkSceneDirty(instance.scene);
            return PrefabUtility.GetCorrespondingObjectFromSource(instance) == prefab;
        }

        internal static GameObject PlaceOrMovePlayer(GameObject prefab, Scene scene, Pose pose)
        {
            var players = UnityEngine.Object.FindObjectsByType<PlayerMotor>(FindObjectsInactive.Include)
                .Where(p => p.gameObject.scene == scene).ToArray();
            if (players.Length == 0) return Place(prefab, scene, pose);
            if (players.Length != 1) return null;
            var player = players[0];
            Undo.IncrementCurrentGroup();
            Undo.RecordObject(player.transform, "Move Level Kit player start");
            player.transform.SetPositionAndRotation(pose.position, pose.rotation);
            PrefabUtility.RecordPrefabInstancePropertyModifications(player.transform);
            EditorSceneManager.MarkSceneDirty(scene);
            return player.gameObject;
        }
    }
}
