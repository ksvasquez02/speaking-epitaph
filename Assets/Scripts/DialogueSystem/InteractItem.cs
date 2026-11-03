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
    public Dialogue entries;
}

public enum ItemType
{
    Artifact,
    Language,
    Memory,
    Switch
}