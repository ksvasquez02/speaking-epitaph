using UnityEngine;

public class ButtonItem : MonoBehaviour
{
    public HUDManager hud;
    public InteractItem item;

    public void DisplayItem()
    {
        if (hud == null) return;
        hud.DisplayLore(item);
    }
}
