using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Interactable))]
public class InteractDialogue : MonoBehaviour
{
    private Interactable _interact;

    [SerializeField]
    private List<InteractItem> items = new();
    public InteractItem CurrentItem
    {
        get
        {
            if (items == null || _interact.State >= items.Count) return new InteractItem();
            return items[_interact.State];
        }
    }
    public bool IsComplete { get { return _interact.State >= items.Count; } }
    public string TooltipLabel { get { return IsComplete ? "" : GetTypeLabel(CurrentItem.type); } }

    void Awake()
    {
        _interact = GetComponent<Interactable>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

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
}
