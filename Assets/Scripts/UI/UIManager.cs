using Epitaph.UI;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(ControlManager))]
public class UIManager : MonoBehaviour
{
    public static UIManager current;

    public GameObject fullscreen;
    private readonly List<UIMenu> menus = new();

    private readonly List<Interactable> activeTooltips =  new();
    private Sprite tooltipIcon;

    private ControlManager controlManager;
    [SerializeField]
    private UILoreScreen loreManager;
    [SerializeField]
    private HUDCommentary commentManager;
    [SerializeField]
    private GameObject pointerTarget;
    private AnimateDouble pointerTargetAnim;

    private Player player;
    [SerializeField]
    private MenuState state;
    [SerializeField]
    private MenuState previousState = MenuState.None;

    public MenuState State { get { return state; } }
    public UIMenu ActiveMenu { get { return GetMenu(state); } }
    public List<UIMenu> Menus { get { return menus; } }
    public UILoreScreen Lore { get { return loreManager; } }
    public ControlManager Controls { get { return controlManager; } }

    public Player Player { get { return player; } }

    public UIMenu this[MenuState s] { get { return GetMenu(s); } }

    #region Init
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject playerGo = GameObject.FindWithTag("Player");
        if (playerGo != null) player = playerGo.GetComponent<Player>();

        controlManager = GetComponent<ControlManager>();

        if (loreManager != null)
        {
            menus.Insert((int)MenuState.Lore, loreManager);
            loreManager.gameObject.SetActive(true); // Call Awake()
        }

        if (commentManager != null)
        {
            commentManager.gameObject.SetActive(true); // Call Awake()
        }

        if (pointerTarget != null)
        {
            pointerTargetAnim = pointerTarget.GetComponent<AnimateDouble>();
        }

        if (controlManager != null & player != null)
        {
            tooltipIcon = controlManager.GetBindingIcon("Player/Interact");
            controlManager.ActiveDeviceChanged += UpdateTooltipIcon;
        }

        current = this;

        HideMenus();
    }
    #endregion

    #region Menus
    // Global Menu
    public bool ShowMenu(MenuState next, bool isSub = false)
    {
        if ((int)next >= menus.Count) return false;
        if (next == MenuState.None) 
        {
            HideMenus();
            return false;
        }
        bool isAlreadyActive = GetMenuScreen(next).activeSelf;

        state = next;
        previousState = MenuState.None;

        for (int i = 0; i < menus.Count; i++)
        {
            GameObject screen = menus[i].gameObject;
            if (isSub && screen.activeSelf) previousState = (MenuState)i;
            screen.SetActive(false);
        }
        ActiveMenu.gameObject.SetActive(true);
        fullscreen.SetActive(true);

        HideAllTooltips();

        if (player != null)
        {
            player.LockPlayer();
            controlManager.PlayerInput.SwitchCurrentActionMap("UI");
        }

        return !isAlreadyActive;
    }

    public void HideMenu(MenuState state)
    {
        if (previousState > 0 && previousState != state)
            ShowMenu(previousState);
        else if (GetMenuScreen(state) != null && GetMenuScreen(state).activeSelf)
            HideMenus();
    }

    public void HideMenus()
    {
        state = MenuState.None;
        previousState = MenuState.None;
        fullscreen.SetActive(false);

        if (player != null)
        {
            controlManager.PlayerInput.SwitchCurrentActionMap("Player");
            ShowAllTooltips();
        }
    }

    public UIMenu GetMenu(MenuState state)
    {
        int stateId = (int)state;
        if (state == MenuState.None || stateId >= menus.Count) return null;
        return menus[stateId];
    }
    public GameObject GetMenuScreen(MenuState state)
    {
        UIMenu menu = GetMenu(state);
        if (menu == null) return null;
        return menu.gameObject;
    }
    #endregion

    #region Lore
    // Lore Entries
    public void DisplayLore(InteractItem item)
    {
        loreManager.StartDialogue(item);
    }

    public void AdvanceLore()
    {
        loreManager.Submit();
    }
    #endregion

    #region Commentary
    // Dialogue
    public void ShowCommentary(Commentary comm)
    {
        commentManager.ShowDialogue(comm);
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

    #region Pointer
    // Pointer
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
    #endregion

    #region Navigation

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
                loreManager.HandleInput();
                break;
            default: break;
        }
    }

    #endregion
}

public enum MenuState
{
    None = -1,
    Lore = 0,
    Inventory = 1,
}
