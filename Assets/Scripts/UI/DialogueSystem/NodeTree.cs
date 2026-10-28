using System;
using System.Collections.Generic;
using UnityEngine;

namespace Epitaph.UI.DialogueSystem
{
    [Serializable]
    public class NodeTree<T> : MonoBehaviour, ISerializationCallbackReceiver where T : new()
    {
        public class Node
        {
            public T data;
            public List<Node> children = new();

            public Node First
            {
                get
                {
                    if (children.Count <= 0) return null;
                    return children[0];
                }
            }

            public Node(T data, List<Node> children)
            {
                this.data = data;
                this.children = children;
            }
            public Node(T data) : this(data, new List<Node>()) { }
            public Node() : this(new T(), new List<Node>()) { }

            public Node Next(int child = 0)
            {
                if (children.Count <= child) return null;
                return children[child];
            }
        }

        [Serializable]
        public struct SerializableNode
        {
            public T data;
            public int childCount;
            public int indexOfFirstChild;

            public SerializableNode(T data, int childCount, int index)
            {
                this.data = data;
                this.childCount = childCount;
                indexOfFirstChild = index;
            }
            public SerializableNode(Node node, int index) :
                this(node.data, node.children.Count, index)
            { }
            public SerializableNode(int index) : this(new T(), 0, index)
            { }
        }

        protected Node root = new();

        [SerializeField] protected List<SerializableNode> nodeList = new();

        public Node Add(Node node, Node parent)
        {
            parent.children.Add(node);
            return node;
        }

        public Node Add(Node node)
        {
            return Add(node, root);
        }

        public void OnBeforeSerialize()
        {
            if (root == null)
            {
                root = new Node();
            }
            nodeList.Clear();
            AddSerializedNode(root);
        }

        public void OnAfterDeserialize()
        {
            if (nodeList != null && nodeList.Count > 0)
            {
                ReadSerializedNode(0, out root);
            }
            else
            {
                root = new Node();
            }
        }

        protected void AddSerializedNode(Node n)
        {
            SerializableNode serialized = new(n, nodeList.Count + 1);
            nodeList.Add(serialized);
            foreach (Node child in n.children)
            {
                AddSerializedNode(child);
            }
        }

        protected int ReadSerializedNode(int index, out Node node)
        {
            SerializableNode serialized = (index < nodeList.Count) ? nodeList[index] : new(index);

            Node newNode = new(serialized.data);

            int currentIndex = index + 1;
            for (int i = 0; i < serialized.childCount; i++)
            {
                currentIndex = ReadSerializedNode(currentIndex, out Node childNode);
                newNode.children.Add(childNode);
            }

            node = newNode;
            return currentIndex;
        }
    }
}