using System;
using Epitaph.DialogueSystem;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogueAsset", menuName = "Scriptable Objects/DialogueAsset")]
[Serializable]
public class DialogueAsset : ScriptableObject
{
    public Dialogue dialogue;
}
