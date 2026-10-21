using System;
using System.Collections.Generic;
using UnityEngine;

namespace Epitaph.UI.DialogueSystem
{
    public enum Glyph { None, A, I, U, N, T, K, S, R }

    [Serializable]
    public struct GlyphData
    {
        public Glyph glyph;
        public string script;
        public string translit;
        public string gloss;
    }

    public class GlyphSet : MonoBehaviour, ISerializationCallbackReceiver
    {
        private static GlyphSet instance;
        public static GlyphSet Instance { get { return instance; } }
        public static Dictionary<Glyph, GlyphData> Data { get { return Instance.set; } }
        public static List<Glyph> Glyphs { get { return new List<Glyph>(Data.Keys); } }

        public Dictionary<Glyph, GlyphData> set = new();
        public List<GlyphData> setList = new();

        public GlyphData this[Glyph glyph]
        {
            get => set.GetValueOrDefault(glyph);
        }

        private void Awake()
        {
            if (instance == null) instance = this;
        }

        public void OnBeforeSerialize()
        {
            setList.Clear();

            string[] eGlyphs = Enum.GetNames(typeof(Glyph));
            foreach (string eGlyph in eGlyphs)
            {
                Glyph glyph = Enum.Parse<Glyph>(eGlyph);
                if (glyph == Glyph.None) continue;

                if (!set.TryGetValue(glyph, out GlyphData gData))
                {
                    gData = new GlyphData();
                    gData.glyph = glyph;
                }

                setList.Add(gData);
            }
        }

        public void OnAfterDeserialize()
        {
            set = new Dictionary<Glyph, GlyphData>();

            for (int i = 0; i < setList.Count; i++)
            {
                GlyphData gData = setList[i];
                set.Add(gData.glyph, gData);
            }
        }
    }
}
