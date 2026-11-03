using Epitaph.DialogueSystem;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

[CustomPropertyDrawer(typeof(Dialogue.SerializableNode))]
public class DialogueNodeDrawer : PropertyDrawer
{
    public override VisualElement CreatePropertyGUI(SerializedProperty property)
    {
        Foldout root = new Foldout();

        SerializedProperty p_data = property.FindPropertyRelative("data");

        string label = preferredLabel.Split(' ')[^1];
        SerializedProperty p_data_speaker = p_data.FindPropertyRelative("speaker");
        root.text = $"[{label}] {p_data_speaker.stringValue}";

        SerializedProperty p_data_advance = p_data.FindPropertyRelative("advance");
        SerializedProperty p_data_hide = p_data.FindPropertyRelative("hide");

        int depth = p_data.depth;
        foreach (SerializedProperty p in p_data)
        {
            if (p.depth > depth + 1) continue;
            if (SerializedProperty.EqualContents(p, p_data_advance)) continue;
            if (SerializedProperty.EqualContents(p, p_data_hide))
            {
                VisualElement g_advance = new() { style = { flexDirection = FlexDirection.Row, justifyContent = Justify.SpaceBetween } };
                EnumField f_data_advance = new("Advance") { bindingPath = p_data_advance.propertyPath };
                Toggle f_data_hide = new("Hide") { bindingPath = p_data_hide.propertyPath };
                ApplyFlex(g_advance, f_data_advance);
                ApplyFlex(g_advance, f_data_hide, 0);
                root.Add(g_advance);
                continue;
            }

            root.Add(new PropertyField(p));
        }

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
