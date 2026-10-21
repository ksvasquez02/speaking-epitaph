using System;
using System.Collections;
using UnityEngine;

namespace Epitaph.UI
{

    [Serializable]
    public class GlyphPuzzle
    {
        public enum Type
        {
            Scribe,
            Translit,
            Translate
        }

        public Glyph[] solution;
        public Type type;
        public bool isSolved = false;

        public GlyphPuzzle(Glyph[] solution, Type type = Type.Scribe)
        {
            this.solution = solution;
            this.type = type;
        }
        public GlyphPuzzle() : this(new Glyph[0], Type.Scribe) { }
    }

    public class UIGlyphPuzzle : EpitaphUIComponent
    {
        [SerializeField]
        private GameObject glyphInputPrefab;
        [SerializeField]
        private GameObject glyphSlotPrefab;

        [SerializeField]
        private GameObject glyphInputWrapper;
        [SerializeField]
        private GameObject glyphSlotWrapper;

        [Header("Loaded")]
        [SerializeField]
        private GlyphPuzzle puzzle;

        public GlyphPuzzle Puzzle { get { return puzzle; } }
        public Glyph[] Solution { get { return puzzle.solution; } }
        public GlyphPuzzle.Type Type { get { return puzzle.type; } }

        private UIGlyphDisplay[] slots;

        public void Init()
        {
            Debug.Log("Puzzle Panel Initialized");
        }

        public void SetPuzzle(GlyphPuzzle data)
        {
            puzzle = data;
            PopulateSlots();
            PopulateInputs();
            Debug.Log("Dialogue Panel Initialized");
        }

        public void PopulateSlots()
        {
            slots = new UIGlyphDisplay[Solution.Length];
            for (int i = 0; i < Solution.Length; i++)
            {
                GameObject button = SummonSlotButton(i);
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
                GameObject button = SummonInputButton(i);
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

        public bool SubmitAnswer()
        {
            bool result = TestAnswer();
            if (result)
            {
                puzzle.isSolved = true;
                // Proceed to correct option node
                Debug.Log("TRUE!");
                return true;
            }
            // Failure option node
            Debug.Log("FALSE!");
            return false;
        }

        public bool TestAnswer()
        {
            bool isEqual = true;
            for (int i = 0; i < Solution.Length; i++)
            {
                isEqual = isEqual && Solution[i] == slots[i].Glyph;
            }
            return isEqual;
        }

        private GameObject SummonSlotButton(int index)
        {
            return SummonChild(index, glyphSlotPrefab, glyphSlotWrapper);
        }
        private GameObject SummonInputButton(int index)
        {
            return SummonChild(index, glyphInputPrefab, glyphInputWrapper);
        }
    }
}