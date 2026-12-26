using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GameInputManager))]
public class GameInputManagerEditor : Editor
{
    private static readonly string[] Keys = { "W", "A", "S", "D", "SPACE" };

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        int count = 0;
        foreach (string key in Keys)
            if (serializedObject.FindProperty("button" + key).boolValue) count++;

        if (count > GameInputManager.Capacity)
            EditorGUILayout.HelpBox("Too many starting keys. Only the first two in HUD order will be used.", MessageType.Warning);

        foreach (string key in Keys)
        {
            var flag = serializedObject.FindProperty("button" + key);
            using (new EditorGUI.DisabledScope(!flag.boolValue && count >= GameInputManager.Capacity))
                EditorGUILayout.PropertyField(flag, new GUIContent(key));
        }
        serializedObject.ApplyModifiedProperties();
    }
}
