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
    [SerializeField]
    private DialogueGO dialogueGO;
    public UnityEvent<LineEventData> exitEvent;

    public Dialogue Entries 
    {
        get
        {
            if (dialogueGO != null) return dialogueGO.dialogue;
            if (dialogue != null) return dialogue.dialogue;
            return null;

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