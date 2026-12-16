using System.Collections.Generic;
using Epitaph.DialogueSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("Epitaph/Interactable")]
public class Interactable : MonoBehaviour
{
    [SerializeField]
    private bool isActive = true;
    [SerializeField]
    private List<InteractItem> items = new();
    [SerializeField]
    private int state = 0;
    [SerializeField]
    private bool autoAdvance = false;

    [SerializeField]
    private GameObject tooltip;
    private TextMeshProUGUI tooltipText;
    private Image tooltipImage;
    [SerializeField]
    private Vector2 tooltipOffset = Vector2.zero;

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
    public string TooltipLabel { get { return IsComplete ? "" : GetTypeLabel(CurrentItem.type); } }
    public bool IsActive {  get { return isActive; } }

    private void Awake()
    {
        if (tooltip != null)
        {
            tooltipText = tooltip.GetComponentInChildren<TextMeshProUGUI>();
            Transform keyContainer = tooltip.transform.GetChild(1);
            tooltipImage = keyContainer.GetChild(0).GetComponent<Image>();
            tooltip.SetActive(false);
        }
    }
    void LateUpdate()
    {
        Vector2 worldPos = transform.position + (Vector3)tooltipOffset;
        Vector2 screenPos = Camera.main.WorldToScreenPoint(worldPos);
        tooltip.transform.position = screenPos;
    }

    public void ShowTooltip(Sprite icon = null)
    {
        if (!isActive || tooltip == null) return;

        tooltipText.text = TooltipLabel;
        if (icon != null) tooltipImage.sprite = icon;

        if (tooltipText.text == "") HideTooltip();
        else tooltip.SetActive(true);
    }

    public void HideTooltip()
    {
        if (tooltip == null) return;
        tooltip.SetActive(false);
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

    public void AdvanceState()
    {
        if (IsComplete || autoAdvance) return;
        state++;
    }

    public void SetState(int newState)
    {
        state = newState;
    }
}
