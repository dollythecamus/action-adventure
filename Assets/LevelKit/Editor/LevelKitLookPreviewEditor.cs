using UnityEditor;
using UnityEngine;

namespace ActionAdventure.LevelKit
{
    [CustomEditor(typeof(LevelKitLookPreview))]
    internal sealed class LevelKitLookPreviewEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var preview = (LevelKitLookPreview)target;
            bool inPlay = Application.IsPlaying(preview.gameObject);
            bool inEdit = !EditorApplication.isPlayingOrWillChangePlaymode &&
                UnityEditor.SceneManagement.PrefabStageUtility.GetPrefabStage(preview.gameObject) == null &&
                !EditorUtility.IsPersistent(preview.gameObject);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Lighting Preview", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Current", inPlay || preview.IsEditPreviewActive ? preview.CurrentMood.ToString() : "Off (authored lighting)");
            using (new EditorGUI.DisabledScope(!preview.isActiveAndEnabled || !(inPlay || inEdit)))
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Calm")) preview.SetMood(LevelKitLookPreview.Mood.Calm);
                if (GUILayout.Button("Search")) preview.SetMood(LevelKitLookPreview.Mood.Search);
                if (GUILayout.Button("Pursuit")) preview.SetMood(LevelKitLookPreview.Mood.Pursuit);
            }

            if (preview.IsEditPreviewActive && GUILayout.Button("Stop Edit Preview")) preview.StopEditPreview();
            if (inEdit)
                EditorGUILayout.HelpBox("Stop the edit preview before editing fixture light colors or intensities. Preview moods are not saved; Play starts in Calm.", MessageType.Info);
        }
    }
}
