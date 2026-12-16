using System;
using System.Collections.Generic;
using UnityEngine;

namespace Epitaph.DialogueSystem
{
    [Serializable]
    public class NodeTree<T> : ISerializationCallbackReceiver where T : new()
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
            public int[] childIndices;

            public SerializableNode(T data, int childCount, int index)
            {
                this.data = data;
                this.childCount = childCount;
                indexOfFirstChild = index;
                childIndices = new int[childCount];
            }
            public SerializableNode(Node node, int index) :
                this(node.data, node.children.Count, index)
            { }
            public SerializableNode(int index) : this(new T(), 0, index)
            { }
        }

        protected Node root = new();

        [SerializeField]
        protected List<SerializableNode> nodeList = new();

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
            AddNodeToSerialized(root);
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

        protected int AddNodeToSerialized(Node n)
        {
            int index = nodeList.Count;
            SerializableNode serialized = new(n, index + 1);
            nodeList.Add(serialized);

            for(int i = 0; i < n.children.Count; i++)
            {
                Node child = n.children[i];
                serialized.childIndices[i] = AddNodeToSerialized(child);
            }
            nodeList[index] = serialized;

            return index;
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