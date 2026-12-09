using UnityEngine;
using System;
using System.Collections.Generic;

public class Commentary : MonoBehaviour
{
    public bool isActive = true;
    public List<CommentaryEntry> entries = new();
}

[Serializable]
public struct CommentaryEntry
{
    public string title;
    [TextAreaAttribute(1, 5)]
    public string text;
    public float time;
}
