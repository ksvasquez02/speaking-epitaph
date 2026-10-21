using UnityEngine;

public class UIDialogueChoice : MonoBehaviour
{
    public UILorePanel loreManager;
    public int choiceId = 0;

    void Start()
    {
        if (loreManager == null)
        {
            loreManager = GetComponentInParent<UILorePanel>();
        }
    }

    public void OnClickChoice()
    {
        if (loreManager == null) return;
        loreManager.AdvanceLore(choiceId);
    }
}
