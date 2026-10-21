using System;
using TMPro;
using UnityEngine;

namespace Epitaph.UI.DialogueSystem
{
    public class UIGlyphDisplay : MonoBehaviour
    {
        [SerializeField]
        UIGlyphPuzzle puzzle;
        protected TextMeshProUGUI tmp;
        [SerializeField]
        protected Glyph glyph;
        public bool isEmpty = true;

        public Glyph Glyph { get { return glyph; } }

        protected virtual void Start()
        {
            if (puzzle == null)
                puzzle = GetComponentInParent<UIGlyphPuzzle>();
            tmp = GetComponentInChildren<TextMeshProUGUI>();
            RenderGlyph();
        }

        public virtual void EmptyGylph()
        {
            isEmpty = true;
            glyph = Glyph.None;
            RenderGlyph();
        }

        public virtual void SetGlyph(Glyph glyph)
        {
            isEmpty = false;
            this.glyph = glyph;
            RenderGlyph();
        }

        public void InputGlyph()
        {
            puzzle.InsertGlyph(glyph);
        }

        protected virtual void RenderGlyph()
        {
            if (tmp == null) return;
            if (!isEmpty)
            {
                GlyphData data = GlyphSet.Data[glyph];
                tmp.text = data.script;
            }
            else
            {
                tmp.text = "";
            }
        }

    }

}