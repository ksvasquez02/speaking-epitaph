using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.UI;

[RequireComponent(typeof(HUDCommentary))]
[RequireComponent(typeof(ControlManager))]
public class HUDManager : MonoBehaviour
{
    public GameObject menu;
    private readonly List<GameObject> menuPanels = new();

    private readonly List<Interactable> activeTooltips =  new();
    private Sprite tooltipIcon;

    [SerializeField]
    private UILorePanel loreManager;
    private HUDCommentary dialogueManager;
    private ControlManager controlManager;
    [SerializeField]
    private GameObject pointerTarget;
    private AnimateDouble pointerTargetAnim;

    private Player player;
    [SerializeField]
    private MenuState state;
    private int previousState = -1;

    public MenuState State { get { return state; } }
    public List<GameObject> MenuPanels { get { return menuPanels; } }


    #region Init
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<Player>();
        dialogueManager = GetComponent<HUDCommentary>();
        controlManager = GetComponent<ControlManager>();

        if (loreManager != null)
        {
            menuPanels.Insert((int)MenuState.Lore, loreManager.Panel);
            loreManager.Panel.SetActive(true); // Call Awake()
        }

        if (pointerTarget != null)
        {
            pointerTargetAnim = pointerTarget.GetComponent<AnimateDouble>();
        }

        tooltipIcon = controlManager.GetBindingIcon("Player/Interact");
        controlManager.ActiveDeviceChanged += UpdateTooltipIcon;

        HideMenu();
    }
    #endregion

    #region Menu
    // Global Menu
    public bool ShowMenu(MenuState stateId, bool sub = false)
    {
        if ((int)stateId >= menuPanels.Count) return false;
        bool isAlreadyActive = menuPanels[(int)stateId].activeSelf;
        state = stateId;
        previousState = -1;

        foreach (GameObject go in menuPanels)
        {
            if (sub && go.activeInHierarchy) previousState = menuPanels.IndexOf(go);
            go.SetActive(false);
        }
        menuPanels[(int)stateId].SetActive(true);
        menu.SetActive(true);

        player.LockPlayer();
        controlManager.PlayerInput.SwitchCurrentActionMap("UI");

        return !isAlreadyActive;
    }
    public bool ShowMenu(int state, bool sub = false)
    {
        return ShowMenu((MenuState)state, sub);
    }

    public void HideMenu()
    {
        state = MenuState.None;
        previousState = -1;
        menu.SetActive(false);
        controlManager.PlayerInput.SwitchCurrentActionMap("Player");
    }
    public void HideMenu(int stateId)
    {
        if (previousState > 0 && previousState != stateId)
            ShowMenu(previousState);
        else if (menuPanels[stateId].activeSelf)
            HideMenu();
    }
    public void HideMenu(MenuState state)
    {
        HideMenu((int)state);
    }
    #endregion

    #region LoreEntry
    // Lore Entries
    public void DisplayLore(InteractItem item)
    {
        bool hasLore = loreManager.PopulateLore(item);
        if (hasLore)
        {
            ShowMenu(MenuState.Lore, true);
            HideAllTooltips();
            SetSelected(loreManager.gameObject);
        }
    }
    public void AdvanceLore()
    {
        SetSelected(loreManager.gameObject);
        bool hasNext = loreManager.AdvanceLore();
        if (!hasNext)
        {
            HideMenu(MenuState.Lore);
            ShowAllTooltips();
        }
    }
    #endregion

    #region Dialogue
    // Dialogue
    public void ShowDialogue(Dialoguer dia)
    {
        dialogueManager.ShowDialogue(dia);
    }
    #endregion

    #region Tooltips
    // Tooltips
    public void DisplayTooltip(Interactable interactable)
    {
        interactable.ShowTooltip(tooltipIcon);
        if (!activeTooltips.Contains(interactable)) activeTooltips.Add(interactable);
    }

    public void RemoveTooltip(Interactable interactable)
    {
        interactable.HideTooltip();
        activeTooltips.Remove(interactable);
    }

    public void ShowAllTooltips()
    {
        foreach (Interactable inter in activeTooltips)
        {
            inter.ShowTooltip(tooltipIcon);
        }
    }
    public void HideAllTooltips()
    {
        foreach (Interactable inter in activeTooltips)
        {
            inter.HideTooltip();
        }
    }

    public void UpdateTooltipIcon()
    {
        tooltipIcon = controlManager.GetBindingIcon("Player/Interact");
        foreach (Interactable inter in activeTooltips)
        {
            if (inter.IsActive)
                inter.ShowTooltip(tooltipIcon);
        }
    }
    #endregion

    public void MovePointer(Vector2 point)
    {
        MovePointer(point, false);
    }
    public void MovePointer(Vector2 point, bool isHold)
    {
        pointerTarget.transform.position = point;
        pointerTargetAnim.Play();
        if (!isHold)
        {
            pointerTargetAnim.Continue();
        }
    }
    public void ReleasePointer()
    {
        pointerTargetAnim.Continue();
    }
    public void HidePointer()
    {
        pointerTargetAnim.Stop();
    }

    public void SetSelected(GameObject selectable)
    {
        EventSystem.current.SetSelectedGameObject(selectable);
    }
    public void SetFirstSelected(GameObject selectable)
    {
        EventSystem.current.firstSelectedGameObject = selectable;
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        bool isPressed = context.ReadValueAsButton();
        if (isPressed)
        {
            HandleInputClick();
        }
    }
    public void OnSubmit(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        HandleInputClick();
    }
    public void HandleInputClick()
    {
        switch (state)
        {
            case MenuState.Lore:
                AdvanceLore();
                break;
            default: break;
        }
    }
}

public enum MenuState
{
    None = -1,
    Lore = 0,
    Inventory = 1,
}
