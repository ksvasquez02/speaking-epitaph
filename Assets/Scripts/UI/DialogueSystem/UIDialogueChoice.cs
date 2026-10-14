using UnityEngine;

public class UIDialogueChoice : MonoBehaviour
{
    public HUDLorePanel loreManager;
    public int choiceId = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
