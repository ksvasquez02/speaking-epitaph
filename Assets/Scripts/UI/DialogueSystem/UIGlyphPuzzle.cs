using System.Collections;
using UnityEngine;

namespace Epitaph.UI
{
    public class UIGlyphPuzzle : MonoBehaviour
    {
        public enum PuzzleType
        {
            Scribe,
            Translit,
            Translate
        }

        [SerializeField]
        private GameObject glyphInputPrefab;
        [SerializeField]
        private GameObject glyphSlotPrefab;

        [SerializeField]
        private GameObject glyphInputWrapper;
        [SerializeField]
        private GameObject glyphSlotWrapper;

        [SerializeField]
        private PuzzleType type;

        [SerializeField]
        private Glyph[] solution;

        private UIGlyphDisplay[] slots;

        // Use this for initialization
        void Start()
        {
            PopulateSlots();
            PopulateInputs();
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void SetPuzzle(Glyph[] solution, PuzzleType type)
        {
            this.type = type;
            this.solution = solution;
            PopulateSlots();
            PopulateInputs();
        }

        public void PopulateSlots()
        {
            slots = new UIGlyphDisplay[solution.Length];
            for (int i = 0; i < solution.Length; i++)
            {
                GameObject button = SummonButton(i, glyphSlotPrefab, glyphSlotWrapper);
                UIGlyphDisplay display = button.GetComponent<UIGlyphDisplay>();
                display.EmptyGylph();
                slots[i] = display; 
            }
        }

        public void PopulateInputs()
        {
            int i = 0;
            foreach (Glyph g in GlyphSet.Glyphs)
            {
                GameObject button = SummonButton(i, glyphInputPrefab, glyphInputWrapper);
                UIGlyphDisplay display = button.GetComponent<UIGlyphDisplay>();
                display.SetGlyph(g);
                i++;
            }
        }

        public void InsertGlyph(Glyph glyph)
        {
            int index = GetNextIndex();
            if (index >= 0)
            {
                InsertGlyph(index, glyph);
            }
            else
            {
                Debug.Log("Puzzle | No more room!");
            }
        }

        public void InsertGlyph(int index, Glyph glyph)
        {
            UIGlyphDisplay display = slots[index];
            display.SetGlyph(glyph);
        }

        public int GetNextIndex()
        {
            int firstEmpty = -1;

            for (int i = 0; i < slots.Length && firstEmpty < 0; i++)
            {
                Glyph g = slots[i].Glyph;
                if (g == Glyph.None)
                {
                    firstEmpty = i;
                }
            }

            return firstEmpty;
        }

        public bool TestAnswer()
        {
            bool isEqual = true;
            for (int i = 0; i < solution.Length; i++)
            {
                isEqual = isEqual && solution[i] == slots[i].Glyph;
            }
            return isEqual;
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

    }
}