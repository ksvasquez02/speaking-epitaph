using Epitaph.DialogueSystem;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Commentary : MonoBehaviour
{
    public bool isActive = true;
    public List<CommentaryEntry> entries = new();

    public UnityEvent<LineEventData> exitEvent;
}

[Serializable]
public struct CommentaryEntry
{
    public string title;
    [TextAreaAttribute(1, 5)]
    public string text;
    public float time;
}
