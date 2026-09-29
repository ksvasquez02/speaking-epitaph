using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Epitaph.UI.Dialogue
{
    [Serializable]
    public class Dialogue
    {
        [SerializeField]
        private string id;
        [SerializeField]
        private IDialogueLine[] lines;
        [SerializeReference]
        private Dialogue[] subDialogues;

        public IDialogueLine[] Lines { get { return lines; } }
        public Dialogue[] SubDialogues { get { return subDialogues; } }
        public int Length { get { return lines.Length; } }

        public IDialogueLine this[int index]
        {
            get { return lines[index]; }
            set { lines[index] = value; }
        }

        public Dialogue(string id, IDialogueLine[] lines, Dialogue[] sub)
        {
            this.id = id;
            this.lines = lines;
            subDialogues = sub;
        }

        public Dialogue(string id, IDialogueLine[] lines) :
            this(id, lines, new Dialogue[0])
        { }

        public Dialogue() :
            this(null, new IDialogueLine[0], new Dialogue[0])
        { }

        public Dialogue GetSub(int index)
        {
            if (index >= subDialogues.Length) return null;
            return subDialogues[index];
        }
    }

    public interface IDialogueLine
    {
        public abstract string Speaker { get; }
        public abstract string Text { get; }
        public abstract Sprite Image { get; }
    }

    [Serializable]
    public struct DialogueLine : IDialogueLine
    {
        public string speaker;
        public string text;
        public Sprite image;

        public string Speaker { get { return speaker; } }
        public string Text { get { return text; } }
        public Sprite Image { get { return image; } }
    }

    [Serializable]
    public struct DialogueChoiceLine : IDialogueLine
    {
        public string speaker;
        public string text;
        public Sprite image;
        public List<DialogueChoice> choices;

        public string Speaker { get { return speaker; } }
        public string Text { get { return text; } }
        public Sprite Image { get { return image; } }
    }

    [Serializable]
    public struct DialogueChoice
    {
        public string text;
        public int nextIndex;
    }
}