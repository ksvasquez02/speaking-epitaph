using Epitaph.UI.Dialogue;
using UnityEngine;

public class UIDialogueChoice : MonoBehaviour
{
    public UIDialoguePanel dialogueManager;
    public int choiceId = 0;

    void Start()
    {
        if (dialogueManager == null)
        {
            dialogueManager = GetComponentInParent<UIDialoguePanel>();
        }
    }

    public void OnClickChoice()
    {
        if (dialogueManager == null) return;
        dialogueManager.AdvanceDialogue(choiceId);
    }
}
