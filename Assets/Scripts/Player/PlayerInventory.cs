using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField]
    private List<Glyph> glyphs = new();

    public List<Glyph> Glyphs { get { return glyphs; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddGlyph(Glyph glyph)
    {
        glyphs.Add(glyph);
    }
}
