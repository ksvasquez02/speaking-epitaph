using System.Collections.Generic;
using Epitaph.DialogueSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("Epitaph/Interactable")]
public class Interactable : MonoBehaviour
{
    [SerializeField]
    private int id = -1;
    [SerializeField]
    private bool isActive = true;
    [SerializeField]
    private List<InteractItem> items = new();
    [SerializeField]
    private int state = 0;
    [SerializeField]
    private bool autoAdvance = false;

    [SerializeField]
    private Vector2 tooltipOffset = Vector2.zero;

    public int ID { get { return id; } }
    public bool IsActive { get { return isActive; } }
    public InteractItem CurrentItem
    {
        get
        {
            if (items == null || state >= items.Count) return new InteractItem();
            return items[state];
        }
    }
    public int State { get { return state; }  set { state = value; } }
    public bool IsComplete { get { return state >= items.Count; } }
    public string TooltipLabel { get { return GetLabel(); } }
    public Vector2 TooltipOffset { get { return tooltipOffset; } }


    public void AdvanceState()
    {
        if (IsComplete || autoAdvance) return;
        state++;
    }

    public void SetState(int newState)
    {
        state = newState;
    }

    public string GetLabel()
    {
        if (IsComplete) return "";
        if (CurrentItem.name != "") return CurrentItem.name;
        return GetTypeLabel(CurrentItem.type);
    }

    private static string GetTypeLabel(ItemType type)
    {
        switch (type)
        {
            case ItemType.Artifact:
                return "Examine";
            case ItemType.Memory:
                return "Recall memory";
            default:
                return "Interact";
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.orange;
        Vector3 pos = transform.position + (Vector3)tooltipOffset;
        Gizmos.DrawWireSphere(pos, 0.5f);
    }
}
