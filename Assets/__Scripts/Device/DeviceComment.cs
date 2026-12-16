using Epitaph.DialogueSystem;
using System;
using UnityEngine;

public class DeviceComment : MonoBehaviour
{
    [SerializeField]
    private bool hasTriggered = false;

    [SerializeField]
    UIManager ui;
    [SerializeField]
    Commentary commentary;

    public void OnActivate(LineEventData eventData)
    {
        if (hasTriggered) return;
        if (ui == null)  ui = UIManager.current;

        if (ui != null && commentary != null)
        {
            ui.ShowCommentary(commentary);
            hasTriggered = true;
        }
    }
}
