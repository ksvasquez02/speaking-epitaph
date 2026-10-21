using System;
using System.Collections;
using UnityEngine;

namespace Epitaph.UI
{

    [Serializable]
    public struct GlyphPuzzleData
    {
        public Glyph[] solution;
        public UIGlyphPuzzle.Type type;
    }

    public class UIGlyphPuzzle : EpitaphUIComponent
    {
        public enum Type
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
        private Type type;

        [SerializeField]
        private Glyph[] solution;

        private UIGlyphDisplay[] slots;

        public void Init()
        {
            Debug.Log("Puzzle Panel Initialized");
        }

        public void SetPuzzle(GlyphPuzzleData data)
        {
            SetPuzzle(data.solution, data.type);
        }

        public void SetPuzzle(Glyph[] solution, Type type)
        {
            this.type = type;
            this.solution = solution;
            PopulateSlots();
            PopulateInputs();
            Debug.Log("Dialogue Panel Initialized");
        }

        public void PopulateSlots()
        {
            slots = new UIGlyphDisplay[solution.Length];
            for (int i = 0; i < solution.Length; i++)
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

        public bool TestAnswer()
        {
            bool isEqual = true;
            for (int i = 0; i < solution.Length; i++)
            {
                isEqual = isEqual && solution[i] == slots[i].Glyph;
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