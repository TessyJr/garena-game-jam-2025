using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(BuildSceneAttribute))]
public class BuildSceneDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        var options = new List<string> { "Select a scene..." };
        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled) options.Add(Path.GetFileNameWithoutExtension(scene.path));
        }

        int selected = options.IndexOf(property.stringValue);
        if (selected < 0 && !string.IsNullOrEmpty(property.stringValue))
            options[0] = $"Missing: {property.stringValue}";

        label = EditorGUI.BeginProperty(position, label, property);
        EditorGUI.BeginChangeCheck();
        int index = EditorGUI.Popup(position, label.text, Mathf.Max(0, selected), options.ToArray());
        if (EditorGUI.EndChangeCheck())
            property.stringValue = index == 0 ? string.Empty : options[index];
        EditorGUI.EndProperty();
    }
}
