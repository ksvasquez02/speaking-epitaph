using UnityEngine;
using System;
using System.Collections.Generic;

public class Dialoguer : MonoBehaviour
{
    public bool isActive = true;
    public List<ChatterEntryData> entries = new();
}

[Serializable]
public struct ChatterEntryData
{
    public string title;
    public string text;
    public float time;
}
