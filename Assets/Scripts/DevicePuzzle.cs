using Epitaph.UI;
using Epitaph.UI.Dialogue;
using UnityEngine;

public class DevicePuzzle : MonoBehaviour
{
    [SerializeField]
    private GlyphPuzzleData puzzle;

    public void OnActivate(LineEventData eventData)
    {
        HUDManager.current.Lore.StartPuzzle(puzzle);
    }
}
