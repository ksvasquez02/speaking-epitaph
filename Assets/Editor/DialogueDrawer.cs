using Epitaph.DialogueSystem;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

[CustomPropertyDrawer(typeof(Dialogue))]
public class DialogueDrawer : PropertyDrawer
{
    public override VisualElement CreatePropertyGUI(SerializedProperty property)
    {
        SerializedProperty p_nodeList = property.FindPropertyRelative("nodeList");

        PropertyField f_nodeList = new(p_nodeList);

        return f_nodeList;
    }
}