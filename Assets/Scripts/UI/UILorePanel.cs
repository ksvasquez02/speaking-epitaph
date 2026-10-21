using Epitaph.UI;
using Epitaph.UI.Dialogue;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(TextStreamer))]
public class UILorePanel : EpitaphUIComponent {
    [SerializeField]
    private GameObject screen;

    [SerializeField]
    private UIDialoguePanel dialoguePanel;
    [SerializeField]
    private UIGlyphPuzzle puzzlePanel;

    public GameObject Screen { get { return screen; } }
    public UIDialoguePanel DialoguePanel { get { return dialoguePanel; } }
    public UIGlyphPuzzle PuzzlePanel { get { return puzzlePanel; } }

    void Awake()
    {
        if (screen == null) screen = gameObject;

        if (dialoguePanel != null) dialoguePanel.Init();
        if (puzzlePanel != null) puzzlePanel.Init();

        screen.SetActive(false);
    }

    public bool PopulateLore(InteractItem item)
    {
        dialoguePanel.gameObject.SetActive(true);
        return dialoguePanel.PopulateDialogue(item);
    }

    public bool AdvanceLore()
    {
        return dialoguePanel.AdvanceDialogue(0);
    }

    private void OnDisable()
    {
        dialoguePanel.gameObject.SetActive(false);
        puzzlePanel.gameObject.SetActive(false);
    }
}
