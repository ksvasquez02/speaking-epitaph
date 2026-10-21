using Epitaph.UI;
using Epitaph.UI.Dialogue;
using UnityEngine;

public class DevicePuzzle : MonoBehaviour
{
    [SerializeField]
    private bool hasTriggered = false;

    [SerializeField]
    private GlyphPuzzle puzzle;

    public void OnActivate(LineEventData eventData)
    {
        if (hasTriggered && puzzle.isSolved) return;

        hasTriggered = true;
        HUDManager.current.Lore.StartPuzzle(puzzle);
    }
}
