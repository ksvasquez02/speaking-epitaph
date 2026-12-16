using System;
using TMPro;
using UnityEngine;

namespace Epitaph.UI
{
    public class UIGlyphDisplay : MonoBehaviour
    {
        [SerializeField]
        UIGlyphPuzzle puzzle;
        [SerializeField]
        protected TextMeshProUGUI tmpScript;
        [SerializeField]
        protected TextMeshProUGUI tmpLatin;
        [SerializeField]
        protected Glyph glyph;
        public bool isEmpty = true;

        public Glyph Glyph { get { return glyph; } }

        protected virtual void Start()
        {
            if (puzzle == null)
                puzzle = GetComponentInParent<UIGlyphPuzzle>();
            TextMeshProUGUI[] tmps = GetComponentsInChildren<TextMeshProUGUI>();
            tmpScript = tmps[0];
            tmpLatin = tmps.Length > 1 ? tmps[1] : null;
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
            if (tmpScript == null) return;
            if (isEmpty)
            {
                tmpScript.text = "";
                if (tmpLatin != null) tmpLatin.text = "";
                return;
            }

            GlyphData data = GlyphSet.Data[glyph];
            tmpScript.text = data.script;
            if (tmpLatin != null) tmpLatin.text = data.translit;

            switch (puzzle.Type)
            {
                case GlyphPuzzle.Type.Scribe:
                    ShowTextScript();
                    break;
                case GlyphPuzzle.Type.Translit:
                    ShowTextLatin();
                    break;
                default: break;
            }
        }
        protected void ShowTextScript()
        {
            tmpScript.gameObject.SetActive(true);
            if (tmpLatin != null)
                tmpLatin.gameObject.SetActive(false);
        }

        protected void ShowTextLatin()
        {
            if (tmpLatin == null) return;
            tmpLatin.gameObject.SetActive(true);
            tmpScript.gameObject.SetActive(false);
        }

    }

}