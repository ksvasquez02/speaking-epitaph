using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Epitaph.DialogueSystem
{
    [AddComponentMenu("Epitaph/Dialogue")]
    [Serializable]
    public class Dialogue : NodeTree<DialogueLine>
    {
        //public UnityEvent<LineEventData> exitEvent;

        public int Count { get { return nodeList.Count; } }
        public Node First { get { return root; } }

        public Dialogue(List<DialogueLine> lines)
        {
            LinearFromList(lines);
        }

        public Dialogue() : this(new List<DialogueLine>())
        { }

        public void LinearFromList(List<DialogueLine> lines)
        {
            if (lines == null || lines.Count <= 0) return;

            Node first = new(lines[0]);
            for (int i = 1; i < lines.Count; i++)
            {
                Node prev = new(lines[i-1]);
                Node curr = new(lines[i]);
                Add(curr, prev);
            }

            Add(first);
        }

        public Node Next(Node current, int childIndex = 0)
        {
            if (childIndex >= current.children.Count)
            {
                return null;
            }
            return current.children[childIndex];
        }
    }
}