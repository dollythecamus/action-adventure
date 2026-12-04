using UnityEditor;
using UnityEngine;

namespace ActionAdventure.LevelKit.Editor
{
    [CustomPropertyDrawer(typeof(LevelKitTerminal.TerminalAction))]
    internal sealed class LevelKitTerminalActionDrawer : PropertyDrawer
    {
        private static float Line => EditorGUIUtility.singleLineHeight;
        private static float Gap => EditorGUIUtility.standardVerticalSpacing;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) => Line * 2f + Gap;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            using (new EditorGUI.PropertyScope(position, label, property))
            {
                var kind = property.FindPropertyRelative("kind");
                position.height = Line;
                EditorGUI.PropertyField(position, kind, new GUIContent("Action"));
                position.y += Line + Gap;
                if (kind.hasMultipleDifferentValues) return;
                var field = (LevelKitTerminal.ActionKind)kind.intValue == LevelKitTerminal.ActionKind.DisableSensor
                    ? "sensor" : "passage";
                EditorGUI.PropertyField(position, property.FindPropertyRelative(field), new GUIContent("Target"));
            }
        }
    }
}
