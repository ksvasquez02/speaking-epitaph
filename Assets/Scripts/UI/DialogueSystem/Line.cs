using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Epitaph.UI.DialogueSystem
{
    [Serializable]
    public class DialogueLine
    {
        public enum AdvanceMode { Normal, Auto, Skip };
        public string speaker;

        [TextAreaAttribute(1, 5)]
        public string text;
        public Sprite image;
        public AdvanceMode advance = AdvanceMode.Normal;
        public bool hide = false;
        public List<Choice> choices = new();
        public UnityEvent<LineEventData> lineEvent;
        
        public bool IsAuto { get { return advance == AdvanceMode.Auto; } }
        public bool IsSkip { get { return advance == AdvanceMode.Skip; } }
    }

    [Serializable]
    public struct Choice
    {
        public string text;
        public int nextIndex;
    }

    public struct LineEventData
    {
        public DialogueLine line;
        public Dialogue dialogue;
        public UILoreScreen loreScreen;
    }
}