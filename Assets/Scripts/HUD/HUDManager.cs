using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

[RequireComponent(typeof(HUDDialogue))]
[RequireComponent(typeof(ControlManager))]
public class HUDManager : MonoBehaviour
{
    public GameObject menu;
    private readonly List<GameObject> menuPanels = new();

    private readonly List<Interactable> activeTooltips =  new();
    private Sprite tooltipIcon;

    [SerializeField]
    private HUDLorePanel loreManager;
    private HUDDialogue dialogueManager;
    private ControlManager controlManager;

    private Player player;
    private MenuState state;
    private int previousState = -1;

    public MenuState State { get { return state; } }
    public List<GameObject> MenuPanels { get { return menuPanels; } }

    #region Init
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<Player>();
        dialogueManager = GetComponent<HUDDialogue>();
        controlManager = GetComponent<ControlManager>();

        if (loreManager)
        {
            menuPanels.Insert((int)MenuState.Lore, loreManager.Panel);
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

        return !isAlreadyActive;
    }
    public bool ShowMenu(int state, bool sub = false)
    {
        return ShowMenu((MenuState)state, sub);
    }

    public void HideMenu()
    {
        menu.SetActive(false);
        state = MenuState.None;
        previousState = -1;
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
    public void PopulateLore(ItemData item)
    {
        loreManager.PopulateLore(item);
        ShowMenu(MenuState.Lore, true);
    }
    public bool AdvanceLore()
    {
        return loreManager.AdvanceLore();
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
    public void ShowTooltip(Interactable interactable)
    {
        interactable.ShowTooltip(tooltipIcon);
        if (!activeTooltips.Contains(interactable)) activeTooltips.Add(interactable);
    }
    public void HideTooltip(Interactable interactable)
    {
        interactable.HideTooltip();
        activeTooltips.Remove(interactable);
    }
    public void UpdateTooltipIcon()
    {
        tooltipIcon = controlManager.GetBindingIcon("Player/Interact");
        foreach (Interactable inter in activeTooltips)
        {
            inter.ShowTooltip(tooltipIcon);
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
