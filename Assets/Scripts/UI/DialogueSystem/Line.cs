using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Epitaph.UI.Dialogue
{
    [Serializable]
    public class DialogueLine
    {
        public string speaker;

        [TextAreaAttribute(1, 5)]
        public string text;
        public Sprite image;
        public bool auto = false;
        public bool hide = false;
        public List<Choice> choices = new();
        public UnityEvent<LineEventData> lineEvent;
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
    }
}