using Epitaph.UI;
using Epitaph.DialogueSystem;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UILoreScreen : UIMenuPaneled<UILoreScreen.LoreState> {
    public enum LoreState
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

    private InteractItem source;
    private Dialogue.Node current;

    public GameObject Screen { get { return screen; } }
    public UIDialoguePanel Dialogue { get { return dialoguePanel; } }
    public UIGlyphPuzzle Puzzle { get { return puzzlePanel; } }
    public InteractItem Source { get { return source; } }
    public DialogueLine CurrentLine { get { return current.data; } }

    public override void Init()
    {
        menuId = MenuState.Lore;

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

    public override bool Submit()
    {
        switch (state)
        {
            case LoreState.Dialogue:
                return AdvanceDialogue();
            default: break;
        }
        return true;
    }

    public override void Close()
    {
        base.Close();
        if (source.exitEvent != null)
        {
            InvokeEvent(source);
        }
    }

    public override void HandleInput()
    {
        bool persist = Submit();
        if (!persist) Close();
    }

    #region Lore Chain
    public bool StartDialogue(InteractItem interact)
    {
        if (interact.Entries == null || interact.Entries.Count <= 0)
        {
            if (interact.exitEvent != null) InvokeEvent(interact);
            return false;
        }

        ShowPanel(LoreState.Dialogue);

        source = interact;
        current = interact.Entries.First;
        dialoguePanel.SetupDialogue(interact);
        InvokeEvent(CurrentLine);

        Open();
        return true;
    }

    public bool AdvanceDialogue(int index)
    {
        if (current == null || current.children.Count <= 0)
            return false;

        ShowPanel(LoreState.Dialogue);

        current = current.Next(index);
        dialoguePanel.SetLine(CurrentLine);
        InvokeEvent(CurrentLine);

        return true;
    }

    public bool AdvanceDialogue()
    {
        if (current != null && current.children.Count > 1) return true;
        return AdvanceDialogue(0);
    }

    private void InvokeEvent(DialogueLine line)
    {
        // Invoke event
        LineEventData eventData = new()
        {
            line = line,
            dialogue = source.Entries,
            loreScreen = this
        };
        line.lineEvent?.Invoke(eventData);
    }
    private void InvokeEvent(InteractItem interact)
    {
        // Invoke event
        LineEventData eventData = new()
        {
            dialogue = interact.Entries,
            loreScreen = this
        };
        interact.exitEvent?.Invoke(eventData);
    }
    #endregion

    #region Puzzles
    public void StartPuzzle(GlyphPuzzle puzzle)
    {
        ShowPanel(LoreState.Puzzle);
        puzzlePanel.SetPuzzle(puzzle);
    }

    // Unity Event Callback
    public void SubmitPuzzle()
    {
        bool isCorrect = puzzlePanel.SubmitAnswer();
        bool isBranching = AdvanceDialogue(isCorrect ? 0 : 1);
        if (!isBranching) Submit();
    }
    public void SolvePuzzle()
    {
        bool isBranching = AdvanceDialogue(0);
        if (!isBranching) Submit();
    }
    #endregion

    private void OnDisable()
    {
        HidePanels();
    }
}
