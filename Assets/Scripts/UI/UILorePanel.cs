using Epitaph.UI;
using Epitaph.UI.Dialogue;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UILorePanel : EpitaphUIComponent {
    private enum LoreState
    {
        None,
        Dialogue,
        Puzzle
    }

    [SerializeField]
    private GameObject screen;

    [SerializeField]
    private UIDialoguePanel dialoguePanel;
    [SerializeField]
    private UIGlyphPuzzle puzzlePanel;

    private LoreState state;
    private Dictionary<LoreState, GameObject> panels = new();

    public GameObject Screen { get { return screen; } }
    public UIDialoguePanel Dialogue { get { return dialoguePanel; } }
    public UIGlyphPuzzle Puzzle { get { return puzzlePanel; } }

    void Awake()
    {
        if (screen == null) screen = gameObject;

        if (dialoguePanel != null) {
            dialoguePanel.Init();
            panels.Add(LoreState.Dialogue, dialoguePanel.gameObject);
        }
        if (puzzlePanel != null) {
            puzzlePanel.Init();
            panels.Add(LoreState.Puzzle, puzzlePanel.gameObject);
        }

        screen.SetActive(false);
    }

    public bool StartDialogue(InteractItem item)
    {
        ShowPanel(LoreState.Dialogue);
        return dialoguePanel.PopulateDialogue(item);
    }

    public bool AdvanceDialogue()
    {
        return dialoguePanel.AdvanceDialogue();
    }

    public void StartPuzzle(GlyphPuzzle puzzle)
    {
        ShowPanel(LoreState.Puzzle);
        puzzlePanel.SetPuzzle(puzzle);
    }

    public void SubmitPuzzle()
    {
        bool correct = puzzlePanel.SubmitAnswer();
        ShowPanel(LoreState.Dialogue);

        bool isBranch = dialoguePanel.AdvanceDialogue(correct ? 0 : 1);

        if (!isBranch) HUDManager.current.AdvanceLore();
    }

    public void HidePanels()
    {
        ShowPanel(LoreState.None);
    }

    private void ShowPanel(LoreState state)
    {
        this.state = state;
        foreach(var kvp in panels)
        {
            kvp.Value.SetActive(kvp.Key == state);
        }
    }

    public bool Advance()
    {
        switch (state)
        {
            case LoreState.Dialogue:
                return AdvanceDialogue();
            default: break;
        }
        return true;
    }

    private void OnDisable()
    {
        HidePanels();
    }
}
