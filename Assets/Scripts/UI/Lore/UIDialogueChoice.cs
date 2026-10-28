using Epitaph.UI.DialogueSystem;
using UnityEngine;

public class UIDialogueChoice : MonoBehaviour
{
    public UILoreScreen loreManager;
    public int choiceId = 0;

    void Start()
    {
        if (loreManager == null)
        {
            loreManager = GetComponentInParent<UILoreScreen>();
        }
    }

    public void OnClickChoice()
    {
        if (loreManager == null) return;
        loreManager.AdvanceDialogue(choiceId);
    }
}
