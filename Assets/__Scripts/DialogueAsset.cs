using System;
using Epitaph.DialogueSystem;
using NUnit.Framework.Interfaces;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogueAsset", menuName = "Scriptable Objects/DialogueAsset")]
public class DialogueAsset : ScriptableObject
{
    public Dialogue dialogue;

    [Serializable]
    public struct SerializableNode
    {

    }

    public void OnBeforeSerialize()
    {

    }

    public void OnAfterDeserialize()
    {

    }
}
