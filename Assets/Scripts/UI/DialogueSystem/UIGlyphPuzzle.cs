using System.Collections;
using UnityEngine;

namespace Epitaph.UI.DialogueSystem
{
    public class UIGlyphPuzzle : MonoBehaviour
    {
        [SerializeField]
        private GameObject glyphInputPrefab;
        [SerializeField]
        private GameObject glyphSlotPrefab;

        [SerializeField]
        private GameObject glyphInputWrapper;
        [SerializeField]
        private GameObject glyphSlotWrapper;

        [SerializeField]
        private bool isPhonetic = false;

        [SerializeField]
        private int[] solution;

        private int[] slots;

        // Use this for initialization
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        public void SetSlots(int[] slots)
        {
            this.slots = slots;
            PopulateSlots();
        }

        public void PopulateSlots()
        {
            for (int i = 0; i < solution.Length; i++)
            {
                SummonButton(i, glyphSlotPrefab, glyphSlotWrapper);
            }
        }

        public void InsertGlyph(int index, int glyph)
        {
            GameObject slot = transform.GetChild(index).gameObject;
            // set glyph data
            slots[index] = glyph;
        }

        private GameObject SummonButton(int index, GameObject prefab, GameObject parent)
        {
            GameObject childGO;
            if (index < parent.transform.childCount)
            {
                childGO = parent.transform.GetChild(index).gameObject;
            }
            else
            {
                childGO = Instantiate(prefab, parent.transform);
            }
            return childGO;
        }

        public bool TestAnswer()
        {
            bool isEqual = true;
            for (int i = 0; i <solution.Length; i++)
            {
                isEqual = isEqual && solution[i] == slots[i];
            }
            return isEqual;
        }
    }
}