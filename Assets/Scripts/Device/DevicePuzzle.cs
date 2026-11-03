using Epitaph.UI;
using Epitaph.DialogueSystem;
using UnityEngine;

[AddComponentMenu("Epitaph/Puzzle Device")]
public class DevicePuzzle : MonoBehaviour
{
    [SerializeField]
    private bool hasTriggered = false;

    [SerializeField]
    private GlyphPuzzle puzzle;

    public void OnActivate(LineEventData eventData)
    {
        Debug.Log($"DeviceEvent: Puzzle {gameObject.name}");
        hasTriggered = true;
        eventData.loreScreen.StartPuzzle(puzzle);

        if (puzzle.isSolved)
        {
            eventData.loreScreen.SolvePuzzle();
        }
    }
}
