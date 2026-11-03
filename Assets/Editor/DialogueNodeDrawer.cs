using Epitaph.DialogueSystem;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

[CustomPropertyDrawer(typeof(Dialogue.SerializableNode))]
public class DialogueNodeDrawer : PropertyDrawer
{
    public override VisualElement CreatePropertyGUI(SerializedProperty property)
    {
        Foldout root = new();

        SerializedProperty p_data = property.FindPropertyRelative("data");
        SerializedProperty p_data_speaker = p_data.FindPropertyRelative("speaker");
        SerializedProperty p_data_text = p_data.FindPropertyRelative("text");
        SerializedProperty p_data_choices = p_data.FindPropertyRelative("choices");

        string label = preferredLabel.Split(' ')[^1];
        root.text = $"[{label}] {p_data_speaker.stringValue}";

        root.Add(new PropertyField(p_data_speaker));
        root.Add(new PropertyField(p_data_text));
        root.Add(new PropertyField(p_data_choices));

        // Extras
        Foldout g_config = new() { text = "Config", value = false };

        List<SerializedProperty> dataProperties = new();
        int depth = p_data.depth;
        foreach (SerializedProperty p in p_data)
        {
            if (p.depth > depth + 1) continue;
            if (SerializedProperty.EqualContents(p, p_data_speaker)) continue;
            if (SerializedProperty.EqualContents(p, p_data_text)) continue;
            if (SerializedProperty.EqualContents(p, p_data_choices)) continue;

            g_config.Add(new PropertyField(p));
        }

        root.Add(g_config);

        // Node Info
        SerializedProperty p_children = property.FindPropertyRelative("childCount");
        SerializedProperty p_firstChild = property.FindPropertyRelative("indexOfFirstChild");

        VisualElement g_children = new() { style = { flexDirection = FlexDirection.Row, justifyContent = Justify.SpaceBetween } };

        IntegerField f_children = new("Children") { bindingPath = p_children.propertyPath };
        IntegerField f_firstChild = new("First Child") { bindingPath = p_firstChild.propertyPath };
        ApplyFlex(g_children, f_children);

        if (p_children.intValue > 0)
        {
            ApplyFlex(g_children, f_firstChild);
        }

        root.Add(g_children);


        root.Bind(property.serializedObject);
        return root;
    }

    private void ApplyFlex(VisualElement parent, VisualElement elem, float grow = 1)
    {
        elem.style.flexGrow = grow;
        elem.style.flexShrink = 1;
        parent.Add(elem);
    }
}
