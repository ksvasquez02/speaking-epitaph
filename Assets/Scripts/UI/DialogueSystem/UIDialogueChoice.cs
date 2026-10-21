using UnityEngine;

public class UIDialogueChoice : MonoBehaviour
{
    public HUDLorePanel loreManager;
    public int choiceId = 0;

    void Start()
    {
        if (loreManager == null)
        {
            loreManager = GetComponentInParent<HUDLorePanel>();
        }
    }

    public void OnClickChoice()
    {
        if (loreManager == null) return;
        loreManager.AdvanceLore(choiceId);
    }
}
