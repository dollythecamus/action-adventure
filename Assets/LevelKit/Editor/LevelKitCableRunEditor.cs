using UnityEditor;
using UnityEngine;

namespace ActionAdventure.LevelKit
{
    [CustomEditor(typeof(LevelKitCableRun))]
    sealed class LevelKitCableRunEditor : UnityEditor.Editor
    {
        SerializedProperty start, end, bow;

        void OnEnable()
        {
            start = serializedObject.FindProperty("start");
            end = serializedObject.FindProperty("end");
            bow = serializedObject.FindProperty("bow");
        }

        public override void OnInspectorGUI()
        {
            if (DrawDefaultInspector()) EditorApplication.QueuePlayerLoopUpdate();
            EditorGUILayout.HelpBox(
                "Assign child endpoints to move them with Scene handles. Linked endpoints follow their supports; move the supports themselves to reposition them. The midpoint handle adjusts the bow.",
                MessageType.Info);
        }

        void OnSceneGUI()
        {
            var run = ((LevelKitCableRun)target).transform;
            serializedObject.Update();
            var startPoint = start.objectReferenceValue as Transform;
            var endPoint = end.objectReferenceValue as Transform;
            var rotation = Tools.pivotRotation == PivotRotation.Local ? run.rotation : Quaternion.identity;

            DrawEndpoint(run, startPoint, rotation, "Start");
            DrawEndpoint(run, endPoint, rotation, "End");
            if (!startPoint || !endPoint) return;

            var midpoint = (startPoint.position + endPoint.position) * .5f;
            var center = midpoint + run.TransformVector(bow.vector3Value);
            using (new Handles.DrawingScope(new Color(1f, .72f, .3f)))
            {
                Handles.DrawDottedLine(midpoint, center, 4f);
                Handles.Label(center, "Bow");
                EditorGUI.BeginChangeCheck();
                var moved = Handles.PositionHandle(center, rotation);
                if (!EditorGUI.EndChangeCheck()) return;
                bow.vector3Value = run.InverseTransformVector(moved - midpoint);
                serializedObject.ApplyModifiedProperties();
                EditorApplication.QueuePlayerLoopUpdate();
            }
        }

        static void DrawEndpoint(Transform run, Transform point, Quaternion rotation, string label)
        {
            if (!point) return;
            bool canMove = point != run && point.IsChildOf(run);
            using (new Handles.DrawingScope(new Color(.4f, .85f, 1f)))
            {
                Handles.Label(point.position, canMove ? label : label + " (linked)");
                if (!canMove) return;

                EditorGUI.BeginChangeCheck();
                var moved = Handles.PositionHandle(point.position, rotation);
                if (!EditorGUI.EndChangeCheck()) return;
                Undo.RecordObject(point, "Move Cable " + label);
                point.position = moved;
                PrefabUtility.RecordPrefabInstancePropertyModifications(point);
                EditorApplication.QueuePlayerLoopUpdate();
            }
        }
    }
}
