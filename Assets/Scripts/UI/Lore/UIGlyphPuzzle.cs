using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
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

        public string GetHintTitle()
        {
            switch (type)
            {
                case Type.Scribe: return "Write";
                case Type.Translit: return "Speak";
                default: return null;
            }
        }

        public string GetHintSolution()
        {
            List<string> chars = new();

            foreach (Glyph gId in solution)
            {
                GlyphData data = GlyphSet.Data[gId];
                switch (type)
                {
                    case Type.Scribe: chars.Add(data.translit); break;
                    case Type.Translit: chars.Add(data.script); break;
                    default: break;
                }

            }

            char sep = type == Type.Scribe ? '-' :' ';
            string text = string.Join(sep, chars.ToArray());
            if (type == Type.Translit)
            {
                return $"<font=\"Keru SDF\">{text}</font>";
            }

            return text;
        }
    }

    public class UIGlyphPuzzle : UIComponent
    {
        [Header("Section Hint")]
        [SerializeField]
        private TextMeshProUGUI hintSpeaker;
        [SerializeField]
        private TextMeshProUGUI hintText;

        [Header("Sections Gylphs")]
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

            hintSpeaker.text = data.GetHintTitle();
            hintText.text = data.GetHintSolution();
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
            PlayerInventory inventory = UIManager.current.Player.Inventory;
            foreach (Glyph g in inventory.Glyphs)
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
            UIGlyphDisplay slot = slots[index];
            slot.SetGlyph(glyph);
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

        public void ClearSlots()
        {
            foreach (UIGlyphDisplay slot in slots)
            {
                slot.EmptyGylph();
            }
        }

        public bool SubmitAnswer()
        {
            bool result = TestAnswer();
            if (result)
            {
                puzzle.isSolved = true;
                // Proceed to correct option node
                //Debug.Log("TRUE!");
                return true;
            }
            // Failure option node
            //Debug.Log("FALSE!");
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