using System;
using UnityEngine;
using Epitaph.DialogueSystem;
using UnityEngine.Events;

[Serializable]
public struct InteractItem
{
    public string name;
    public int id;
    public ItemType type;
    [SerializeField]
    private DialogueAsset dialogue;
    public UnityEvent<LineEventData> exitEvent;

    public Dialogue Entries 
    {
        get
        {
            return dialogue.dialogue;
        }
    }

}

public enum ItemType
{
    Artifact,
    Language,
    Memory,
    Switch
}