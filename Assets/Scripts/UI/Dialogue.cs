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
        public enum Type
        {
            Normal,
            Choice
        }

        [SerializeField]
        private string id;
        [SerializeField]
        private List<DialogueLine> lines;
        [SerializeReference]
        private Dialogue[] subDialogues;

        public List<DialogueLine> Lines { get { return lines; } }
        public Dialogue[] SubDialogues { get { return subDialogues; } }
        public int Length { get { return lines.Count; } }

        public DialogueLine this[int index]
        {
            get { return lines[index]; }
            set { lines[index] = value; }
        }

        public Dialogue(string id, List<DialogueLine> lines, Dialogue[] sub)
        {
            this.id = id;
            this.lines = lines;
            subDialogues = sub;
        }

        public Dialogue(string id, List<DialogueLine> lines) :
            this(id, lines, new Dialogue[0])
        { }

        public Dialogue() :
            this(null, new List<DialogueLine>(), new Dialogue[0])
        { }

        public Dialogue GetSub(int index)
        {
            if (index >= subDialogues.Length) return null;
            return subDialogues[index];
        }
    }

    [Serializable]
    public struct DialogueLine
    {
        public Dialogue.Type type;
        public string speaker;
        public string text;
        public Sprite image;
        public List<DialogueChoice> choices;
    }

    [Serializable]
    public struct DialogueChoice
    {
        public string text;
        public int nextIndex;
    }
}