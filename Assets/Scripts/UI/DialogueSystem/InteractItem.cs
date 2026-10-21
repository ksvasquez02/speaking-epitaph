using System;
using UnityEngine;
using Epitaph.UI.Dialogue;
using UnityEngine.Events;

[Serializable]
public struct InteractItem
{
    public int id;
    public ItemType type;
    public string name;
    public Dialogue entries;
}

public enum ItemType
{
    Artifact,
    Language,
    Memory,
    Switch
}