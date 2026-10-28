using Epitaph.UI;
using Epitaph.UI.DialogueSystem;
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
        UIManager.current.Lore.StartPuzzle(puzzle);
    }
}
