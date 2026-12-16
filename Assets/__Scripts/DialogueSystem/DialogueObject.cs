using System;
using UnityEngine;

namespace Epitaph.DialogueSystem
{
    [Serializable]
    public class DialogueObject : UnityEngine.Object
    {
        [SerializeField]
        public Dialogue dialogue;
    }
}
